using System;
using Il2CppDummyDll;

namespace FullSerializer;

[Token(Token = "0x2000008")]
public interface fsIAotConverter
{
	[Token(Token = "0x17000001")]
	Type ModelType
	{
		[Token(Token = "0x6000014")]
		get;
	}

	[Token(Token = "0x17000002")]
	fsAotVersionInfo VersionInfo
	{
		[Token(Token = "0x6000015")]
		get;
	}
}
