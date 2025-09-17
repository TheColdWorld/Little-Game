using Mono.Cecil;
using Mono.Cecil.Cil;
using Mono.Cecil.Rocks;

namespace TheColdWorld.LittleGame.Core.Modding;

internal static class ILModder
{
    internal static byte[] Modify(MemoryStream ms)
    {
        AssemblyDefinition assemblyDefinition = AssemblyDefinition.ReadAssembly(ms);
        foreach (var module in assemblyDefinition.Modules)
        {
            foreach (var type in module.Types)
            {
                RewriteType(type);
            }
        }
        using MemoryStream ms2 = new();
        assemblyDefinition.Write(ms2);
        return ms.ToArray();
    }
    private static void RewriteType(TypeDefinition type)
    {
        var typeEnvironment = GetEnvironmentAttribute(type.CustomAttributes);

        foreach (var field in type.Fields)
        {
            var fieldEnvironment = GetEnvironmentAttribute(field.CustomAttributes);
            if (fieldEnvironment != null)
            {
                CreatePropertyWrapper(type, field, fieldEnvironment);
            }
        }

        foreach (var method in type.Methods)
        {
            if (method.IsConstructor || method.IsGetter || method.IsSetter ||
                method.Name.StartsWith('<') || method.IsAbstract)
                continue;

            var methodEnvironment = GetEnvironmentAttribute(method.CustomAttributes) ?? typeEnvironment;

            if (methodEnvironment != null)
            {
                RewriteMethod(method, methodEnvironment);
            }
        }

        foreach (var nestedType in type.NestedTypes)
        {
            RewriteType(nestedType);
        }
    }
    private static void RewriteMethod(MethodDefinition method, Environment environment)
    {
        var processor = method.Body.GetILProcessor();
        List<Instruction> instructions = [.. method.Body.Instructions];
        method.Body.Instructions.Clear();

        AddEnvironmentCheck(processor, environment);

        foreach (var instruction in instructions)
        {
            processor.Append(instruction);
        }

        method.Body.Optimize();
    }

    private static void AddEnvironmentCheck(ILProcessor processor, Environment environment)
    {
        processor.Emit(OpCodes.Call,
            processor.Body.Method.Module.ImportReference(
                typeof(Environment).GetProperty("CurrentEnvironment")!.GetGetMethod()));

        var targetEnvironment = environment.Value switch
        {
            "CLIENT" => typeof(Environment).GetField("CLIENT"),
            "SERVER" => typeof(Environment).GetField("SERVER"),
            _ => throw new InvalidProgramException($"Unexcepted Type{environment.Value}")
        };

        processor.Emit(OpCodes.Ldsfld,
            processor.Body.Method.Module.ImportReference(targetEnvironment));

        processor.Emit(OpCodes.Call,
            processor.Body.Method.Module.ImportReference(
                typeof(Environment).GetMethod("op_Equality")));

        var validLabel = processor.Create(OpCodes.Nop);
        processor.Emit(OpCodes.Brtrue, validLabel);
        processor.Emit(OpCodes.Ldstr,
            $"Method cannot be executed in current environment. Expected: {environment.Value}");
        processor.Emit(OpCodes.Newobj,
            processor.Body.Method.Module.ImportReference(
                typeof(InvalidOperationException).GetConstructor([typeof(string)])));
        processor.Emit(OpCodes.Throw);
        processor.Append(validLabel);
    }
    private static void CreatePropertyWrapper(TypeDefinition type, FieldDefinition field, Environment environment)
    {
        MethodDefinition getter = new(
            $"get_{field.Name}",
            MethodAttributes.Public | MethodAttributes.HideBySig | MethodAttributes.SpecialName,
            field.FieldType);

        getter.CustomAttributes.Add(new CustomAttribute(
            type.Module.ImportReference(typeof(EnvironmentAttribute).GetConstructor([typeof(Environment)]))));
        getter.CustomAttributes[0].ConstructorArguments.Add(
            new CustomAttributeArgument(
                type.Module.ImportReference(typeof(Environment)),
                environment));

        var getterProcessor = getter.Body.GetILProcessor();
        AddEnvironmentCheck(getterProcessor, environment);
        getterProcessor.Emit(OpCodes.Ldarg_0);
        getterProcessor.Emit(OpCodes.Ldfld, field);
        getterProcessor.Emit(OpCodes.Ret);

        MethodDefinition setter = new(
            $"set_{field.Name}",
            MethodAttributes.Public | MethodAttributes.HideBySig | MethodAttributes.SpecialName,
            type.Module.ImportReference(typeof(void)));

        setter.Parameters.Add(new ParameterDefinition(field.FieldType));
        setter.CustomAttributes.Add(new CustomAttribute(
            type.Module.ImportReference(typeof(EnvironmentAttribute).GetConstructor(new[] { typeof(Environment) }))));
        setter.CustomAttributes[0].ConstructorArguments.Add(
            new CustomAttributeArgument(
                type.Module.ImportReference(typeof(Environment)),
                environment));

        var setterProcessor = setter.Body.GetILProcessor();
        AddEnvironmentCheck(setterProcessor, environment);
        setterProcessor.Emit(OpCodes.Ldarg_0);
        setterProcessor.Emit(OpCodes.Ldarg_1);
        setterProcessor.Emit(OpCodes.Stfld, field);
        setterProcessor.Emit(OpCodes.Ret);

        PropertyDefinition property = new(field.Name, PropertyAttributes.None, field.FieldType)
        {
            GetMethod = getter,
            SetMethod = setter
        };

        field.Attributes = FieldAttributes.Private;

        type.Methods.Add(getter);
        type.Methods.Add(setter);
        type.Properties.Add(property);
    }
    private static Environment? GetEnvironmentAttribute(IEnumerable<CustomAttribute> attributes)
    {
        var envAttr = attributes.FirstOrDefault(a => a.AttributeType.FullName == typeof(EnvironmentAttribute).FullName);
        if (envAttr != null)
        {
            if (envAttr.ConstructorArguments.Count == 1)
            {
                var arg = envAttr.ConstructorArguments[0];
                if (arg.Type.FullName == typeof(Environment).FullName)
                {
                    return (Environment)arg.Value;
                }
                else if (arg.Type.FullName == typeof(string).FullName)
                {
                    string envName = (string)arg.Value;
                    return envName switch
                    {
                        "CLIENT" => Environment.CLIENT,
                        "SERVER" => Environment.SERVER,
                        _ => throw new InvalidProgramException($"Unexcepted Type{envName}")
                    };
                }
            }
        }
        return null;
    }
}
