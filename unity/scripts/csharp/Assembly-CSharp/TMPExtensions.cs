using Il2CppDummyDll;

[Token(Token = "0x200054F")]
public static class TMPExtensions
{
	[Token(Token = "0x4001EFE")]
	private const string _kBaseString1 = "<sprite index={0}>";

	[Token(Token = "0x4001EFF")]
	private const string _kBaseString2 = "<sprite name=\"{0}\">";

	[Token(Token = "0x4001F00")]
	private const string _kBaseString3 = "<sprite=\"{0}\" index={1}>";

	[Token(Token = "0x4001F01")]
	private const string _kBaseString4 = "<sprite=\"{0}\" name=\"{1}\">";

	[Token(Token = "0x600200A")]
	[Address(RVA = "0xAE9B70", Offset = "0xAE9B70", VA = "0xAE9B70")]
	public static string GetSpriteText(int index)
	{
		return null;
	}

	[Token(Token = "0x600200B")]
	[Address(RVA = "0xAE9C14", Offset = "0xAE9C14", VA = "0xAE9C14")]
	public static string GetSpriteText(string spriteName)
	{
		return null;
	}

	[Token(Token = "0x600200C")]
	[Address(RVA = "0xAE9CC8", Offset = "0xAE9CC8", VA = "0xAE9CC8")]
	public static string GetSpriteText(string assetName, int index)
	{
		return null;
	}

	[Token(Token = "0x600200D")]
	[Address(RVA = "0xAE9DC0", Offset = "0xAE9DC0", VA = "0xAE9DC0")]
	public static string GetSpriteText(string assetName, string spriteName)
	{
		return null;
	}
}
