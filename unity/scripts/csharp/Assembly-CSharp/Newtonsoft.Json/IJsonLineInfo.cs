using Il2CppDummyDll;

namespace Newtonsoft.Json;

[Token(Token = "0x20008D5")]
public interface IJsonLineInfo
{
	[Token(Token = "0x17000659")]
	int LineNumber
	{
		[Token(Token = "0x60035D5")]
		get;
	}

	[Token(Token = "0x1700065A")]
	int LinePosition
	{
		[Token(Token = "0x60035D6")]
		get;
	}

	[Token(Token = "0x60035D4")]
	bool HasLineInfo();
}
