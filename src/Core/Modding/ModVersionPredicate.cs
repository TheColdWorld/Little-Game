using System.Text;

namespace TheColdWorld.LittleGame.Core.Modding;

public sealed class ModVersionPredicate
{
    public override string ToString()
    {
        StringBuilder sb = new();
        for (int i = 0; i < _conditions.Count; i++)
        {
            var condition = _conditions[i];
            switch (condition)
            {
                case ExactVersionCondition exact:
                    sb.Append(exact._version.ToString());
                    break;
                case ComparisonCondition comp:
                    sb.Append(comp._operator);
                    sb.Append(comp._version.ToString());
                    break;
                case RangeCondition range:
                    sb.Append(range._lowerInclusive ? '[' : '(');
                    sb.Append(range._lower.ToString());
                    sb.Append(',');
                    sb.Append(range._upper.ToString());
                    sb.Append(range._upperInclusive ? ']' : ')');
                    break;
                case OrCondition or:
                    sb.Append(new ModVersionPredicate(or._leftConditions).ToString());
                    sb.Append(" || ");
                    sb.Append(new ModVersionPredicate(or._rightConditions).ToString());
                    break;
                default:
                    throw new InvalidOperationException("Unknown condition type");
            }
            if (i < _conditions.Count - 1 && condition is not OrCondition)
            {
                sb.Append(' ');
            }
        }
        return sb.ToString();
    }
    private readonly List<IVersionCondition> _conditions;
    private ModVersionPredicate(List<IVersionCondition> conditions) => _conditions = conditions;
    public static ModVersionPredicate Parse(string predicateString)
    {
        if (string.IsNullOrWhiteSpace(predicateString)) throw new FormatException("Version predicate cannot be null or empty");
        List<IVersionCondition> conditions = [];
        var tokens = Tokenize(predicateString);
        int position = 0;
        while (position < tokens.Count)
        {
            var token = tokens[position];
            if (token.Type == TokenType.Operator)
            {
                if (position + 1 >= tokens.Count) throw new FormatException($"Unexpected end of predicate after operator '{token.Value}'");
                var nextToken = tokens[position + 1];
                if (nextToken.Type != TokenType.Version) throw new FormatException($"Expected version after operator '{token.Value}', got '{nextToken.Value}'");
                ModVersion version = new(nextToken.Value);
                conditions.Add(new ComparisonCondition(token.Value, version));
                position += 2;
            }
            else if (token.Type == TokenType.Version)
            {
                ModVersion version = new(token.Value);
                conditions.Add(new ExactVersionCondition(version));
                position++;
            }
            else if (token.Type == TokenType.RangeStart)
            {
                position++;
                if (position >= tokens.Count) throw new FormatException("Unclosed range bracket");
                var lowerToken = tokens[position];
                if (lowerToken.Type != TokenType.Version) throw new FormatException($"Expected version in range, got '{lowerToken.Value}'");
                ModVersion lowerVersion = new(lowerToken.Value);
                position++;
                if (position >= tokens.Count || tokens[position].Type != TokenType.Comma) throw new FormatException("Expected comma in range");
                position++;
                if (position >= tokens.Count) throw new FormatException("Unclosed range bracket");
                var upperToken = tokens[position];
                if (upperToken.Type != TokenType.Version) throw new FormatException($"Expected version in range, got '{upperToken.Value}'");
                ModVersion upperVersion = new(upperToken.Value);
                position++;
                if (position >= tokens.Count || tokens[position].Type != TokenType.RangeEnd) throw new FormatException("Unclosed range bracket");
                conditions.Add(new RangeCondition(lowerVersion, upperVersion, token.Value == "[", tokens[position].Value == "]"));
                position++;
            }
            else if (token.Type == TokenType.Or)
            {
                if (conditions.Count == 0) throw new FormatException("OR operator without preceding condition");
                position++;
                if (position >= tokens.Count) throw new FormatException("Unexpected end of predicate after OR operator");
                List<Token> remainingTokens = [.. tokens.Skip(position)];
                var orPredicate = Parse(string.Join("", remainingTokens.Select(t => t.Value)));
                return new ModVersionPredicate([
                    new OrCondition([.. conditions], orPredicate._conditions)
                ]);
            }
            else throw new FormatException($"Unexpected token '{token.Value}'");
            if (position < tokens.Count && tokens[position].Type == TokenType.And) position++;
        }
        return new ModVersionPredicate(conditions);
    }
    public bool Test(ModVersion version) => _conditions.All(condition => condition.Test(version));
    public ModVersion? GetLatestVersion(IEnumerable<ModVersion> versions)
    {
        return versions
            .Where(Test)
            .OrderByDescending(v => v)
            .FirstOrDefault();
    }
    private static List<Token> Tokenize(string predicateString)
    {
        List<Token> tokens = [];
        int i = 0;
        while (i < predicateString.Length)
        {
            if (char.IsWhiteSpace(predicateString[i]))
            {
                i++;
                continue;
            }
            if (i + 1 < predicateString.Length)
            {
                string twoCharOp = predicateString.Substring(i, 2);
                if (twoCharOp is ">=" or "<=" or "==" or "||")
                {
                    tokens.Add(new Token(TokenType.Operator, twoCharOp));
                    i += 2;
                    continue;
                }
            }
            string oneChar = predicateString[i].ToString();
            if (oneChar is ">" or "<" or "=" or "!")
            {
                tokens.Add(new Token(TokenType.Operator, oneChar));
                i++;
                continue;
            }
            if (oneChar is "[" or "(" or "]" or ")")
            {
                tokens.Add(new Token(
                    oneChar is "[" or "(" ? TokenType.RangeStart : TokenType.RangeEnd,
                    oneChar));
                i++;
                continue;
            }
            if (oneChar == ",")
            {
                tokens.Add(new Token(TokenType.Comma, oneChar));
                i++;
                continue;
            }
            int versionStart = i;
            while (i < predicateString.Length &&
                  !char.IsWhiteSpace(predicateString[i]) &&
                  predicateString[i] != '|' &&
                  predicateString[i] != '[' &&
                  predicateString[i] != ']' &&
                  predicateString[i] != '(' &&
                  predicateString[i] != ')' &&
                  predicateString[i] != ',')
            {
                i++;
            }
            string versionStr = predicateString[versionStart..i];
            tokens.Add(new Token(TokenType.Version, versionStr));
        }
        return tokens;
    }
    private enum TokenType
    {
        Operator,
        Version,
        RangeStart,
        RangeEnd,
        Comma,
        And,
        Or
    }
    private class Token(ModVersionPredicate.TokenType type, string value)
    {
        public TokenType Type { get; } = type;
        public string Value { get; } = value;
    }
    private interface IVersionCondition
    {
        bool Test(ModVersion version);
    }
    private class ExactVersionCondition(ModVersion version) : IVersionCondition
    {
        public readonly ModVersion _version = version;

        public bool Test(ModVersion version) => version == _version;
    }
    private class ComparisonCondition(string op, ModVersion version) : IVersionCondition
    {
        public readonly string _operator = op;
        public readonly ModVersion _version = version;

        public bool Test(ModVersion version)
        {
            return _operator switch
            {
                ">" => version > _version,
                ">=" => version >= _version,
                "<" => version < _version,
                "<=" => version <= _version,
                "=" or "==" => version == _version,
                "!=" => version != _version,
                _ => throw new InvalidOperationException($"Unknown operator: {_operator}")
            };
        }
    }
    private class RangeCondition(ModVersion lower, ModVersion upper, bool lowerInclusive, bool upperInclusive) : IVersionCondition
    {
        public readonly ModVersion _lower = lower;
        public readonly ModVersion _upper = upper;
        public readonly bool _lowerInclusive = lowerInclusive;
        public readonly bool _upperInclusive = upperInclusive;

        public bool Test(ModVersion version) => _lowerInclusive ? version >= _lower : version > _lower && _upperInclusive ? version <= _upper : version < _upper;
    }
    private class OrCondition(List<ModVersionPredicate.IVersionCondition> leftConditions, List<ModVersionPredicate.IVersionCondition> rightConditions) : IVersionCondition
    {
        public readonly List<IVersionCondition> _leftConditions = leftConditions;
        public readonly List<IVersionCondition> _rightConditions = rightConditions;

        public bool Test(ModVersion version)
        {
            ModVersionPredicate leftPredicate = new(_leftConditions);
            ModVersionPredicate rightPredicate = new(_rightConditions);
            return leftPredicate.Test(version) || rightPredicate.Test(version);
        }
    }
}
