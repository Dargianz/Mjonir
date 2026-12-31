using System.Collections.Generic;

namespace Mjonir.Generators.Common.Domain;

internal interface ICodeGenerator
{
    string GenerateCode(string className, string nameSpace, IEnumerable<ResolvedName> names);
}
