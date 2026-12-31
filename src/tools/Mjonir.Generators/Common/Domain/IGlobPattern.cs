using System;

namespace Mjonir.Generators.Common.Domain;

internal interface IGlobPattern : IEquatable<IGlobPattern>
{
    bool Matches(string str);
}
