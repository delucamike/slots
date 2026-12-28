using System.Collections.Generic;
using System.Reflection;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x2000893")]
public static class ResourceNameProvider
{
	[Token(Token = "0x60033C2")]
	[Address(RVA = "0xCC618C", Offset = "0xCC618C", VA = "0xCC618C")]
	public static IEnumerable<string> GetMatchingResourceNames(this Assembly resourceAssembly, string resourceNamePattern)
	{
		return null;
	}
}
