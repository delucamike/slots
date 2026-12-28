using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006EB")]
public class RevisionCheck
{
	[Token(Token = "0x20006EC")]
	public enum Status
	{
		[Token(Token = "0x40025A4")]
		OK,
		[Token(Token = "0x40025A5")]
		DEPRECATED,
		[Token(Token = "0x40025A6")]
		INVALID
	}

	[Token(Token = "0x40025A2")]
	[FieldOffset(Offset = "0x10")]
	public Status RevisionStatus;

	[Token(Token = "0x6002715")]
	[Address(RVA = "0xAAA340", Offset = "0xAAA340", VA = "0xAAA340")]
	public RevisionCheck()
	{
	}
}
