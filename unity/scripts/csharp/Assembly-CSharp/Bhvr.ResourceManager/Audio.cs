using System;
using Il2CppDummyDll;

namespace Bhvr.ResourceManager;

[Serializable]
[Token(Token = "0x2000783")]
public class Audio : ResourcesDatabase.Owner
{
	[Token(Token = "0x400276E")]
	public const string kDatabaseKey = "database";

	[Token(Token = "0x1700045C")]
	public ResourcesDefinition Database
	{
		[Token(Token = "0x6002AAB")]
		[Address(RVA = "0x1926060", Offset = "0x1926060", VA = "0x1926060")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002AAA")]
	[Address(RVA = "0x1926058", Offset = "0x1926058", VA = "0x1926058")]
	public Audio()
	{
	}
}
