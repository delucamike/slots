using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x200072B")]
public interface ISetting<T>
{
	[Token(Token = "0x600282C")]
	string GetName();

	[Token(Token = "0x600282D")]
	List<T> GetPlatformConfigList();
}
