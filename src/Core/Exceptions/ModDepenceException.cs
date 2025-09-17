using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheColdWorld.LittleGame.Core.Modding;

namespace TheColdWorld.LittleGame.Core.Exceptions;

public class ModDepenceMissingException(ModContainer mod, string requiredModid, ModVersionPredicate version) : Exception($"mod {mod.Metadata.Modid} required mod {requiredModid}{version},but currently not given ") { }


public class ModDepenceWrongVersionException(ModContainer mod, ModVersionPredicate requiredVersion, ModContainer wromgMod) : Exception($"mod {mod.Metadata.Modid} required mod {wromgMod.Metadata.Modid}{requiredVersion},but given version is {wromgMod.Metadata.Version}"){
}
