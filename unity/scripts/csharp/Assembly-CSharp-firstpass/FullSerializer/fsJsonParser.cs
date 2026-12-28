using System.Text;
using Il2CppDummyDll;

namespace FullSerializer;

[Token(Token = "0x2000031")]
public class fsJsonParser
{
	[Token(Token = "0x400003C")]
	[FieldOffset(Offset = "0x10")]
	private int _start;

	[Token(Token = "0x400003D")]
	[FieldOffset(Offset = "0x18")]
	private string _input;

	[Token(Token = "0x400003E")]
	[FieldOffset(Offset = "0x20")]
	private readonly StringBuilder _cachedStringBuilder;

	[Token(Token = "0x60000EF")]
	[Address(RVA = "0xD22FD0", Offset = "0xD22FD0", VA = "0xD22FD0")]
	private fsJsonParser(string input)
	{
	}

	[Token(Token = "0x60000F0")]
	[Address(RVA = "0xD23054", Offset = "0xD23054", VA = "0xD23054")]
	private fsResult MakeFailure(string message)
	{
		return default;
	}

	[Token(Token = "0x60000F1")]
	[Address(RVA = "0xD23300", Offset = "0xD23300", VA = "0xD23300")]
	private bool TryMoveNext()
	{
		return default;
	}

	[Token(Token = "0x60000F2")]
	[Address(RVA = "0xD23360", Offset = "0xD23360", VA = "0xD23360")]
	private bool HasValue()
	{
		return default;
	}

	[Token(Token = "0x60000F3")]
	[Address(RVA = "0xD23368", Offset = "0xD23368", VA = "0xD23368")]
	private bool HasValue(int offset)
	{
		return default;
	}

	[Token(Token = "0x60000F4")]
	[Address(RVA = "0xD233B4", Offset = "0xD233B4", VA = "0xD233B4")]
	private char Character()
	{
		return default;
	}

	[Token(Token = "0x60000F5")]
	[Address(RVA = "0xD233BC", Offset = "0xD233BC", VA = "0xD233BC")]
	private char Character(int offset)
	{
		return default;
	}

	[Token(Token = "0x60000F6")]
	[Address(RVA = "0xD233FC", Offset = "0xD233FC", VA = "0xD233FC")]
	private void SkipSpace()
	{
	}

	[Token(Token = "0x60000F7")]
	[Address(RVA = "0xD23668", Offset = "0xD23668", VA = "0xD23668")]
	private bool IsHex(char c)
	{
		return default;
	}

	[Token(Token = "0x60000F8")]
	[Address(RVA = "0xD236A4", Offset = "0xD236A4", VA = "0xD236A4")]
	private uint ParseSingleChar(char c1, uint multipliyer)
	{
		return default;
	}

	[Token(Token = "0x60000F9")]
	[Address(RVA = "0xD236FC", Offset = "0xD236FC", VA = "0xD236FC")]
	private uint ParseUnicode(char c1, char c2, char c3, char c4)
	{
		return default;
	}

	[Token(Token = "0x60000FA")]
	[Address(RVA = "0xD23868", Offset = "0xD23868", VA = "0xD23868")]
	private fsResult TryUnescapeChar(out char escaped)
	{
		return default;
	}

	[Token(Token = "0x60000FB")]
	[Address(RVA = "0xD23E68", Offset = "0xD23E68", VA = "0xD23E68")]
	private fsResult TryParseExact(string content)
	{
		return default;
	}

	[Token(Token = "0x60000FC")]
	[Address(RVA = "0xD2401C", Offset = "0xD2401C", VA = "0xD2401C")]
	private fsResult TryParseTrue(out fsData data)
	{
		return default;
	}

	[Token(Token = "0x60000FD")]
	[Address(RVA = "0xD240E0", Offset = "0xD240E0", VA = "0xD240E0")]
	private fsResult TryParseFalse(out fsData data)
	{
		return default;
	}

	[Token(Token = "0x60000FE")]
	[Address(RVA = "0xD2419C", Offset = "0xD2419C", VA = "0xD2419C")]
	private fsResult TryParseNull(out fsData data)
	{
		return default;
	}

	[Token(Token = "0x60000FF")]
	[Address(RVA = "0xD2425C", Offset = "0xD2425C", VA = "0xD2425C")]
	private bool IsSeparator(char c)
	{
		return default;
	}

	[Token(Token = "0x6000100")]
	[Address(RVA = "0xD242F4", Offset = "0xD242F4", VA = "0xD242F4")]
	private fsResult TryParseNumber(out fsData data)
	{
		return default;
	}

	[Token(Token = "0x6000101")]
	[Address(RVA = "0xD24680", Offset = "0xD24680", VA = "0xD24680")]
	private fsResult TryParseString(out string str)
	{
		return default;
	}

	[Token(Token = "0x6000102")]
	[Address(RVA = "0xD24964", Offset = "0xD24964", VA = "0xD24964")]
	private fsResult TryParseArray(out fsData arr)
	{
		return default;
	}

	[Token(Token = "0x6000103")]
	[Address(RVA = "0xD24E14", Offset = "0xD24E14", VA = "0xD24E14")]
	private fsResult TryParseObject(out fsData obj)
	{
		return default;
	}

	[Token(Token = "0x6000104")]
	[Address(RVA = "0xD24B98", Offset = "0xD24B98", VA = "0xD24B98")]
	private fsResult RunParse(out fsData data)
	{
		return default;
	}

	[Token(Token = "0x6000105")]
	[Address(RVA = "0xD2519C", Offset = "0xD2519C", VA = "0xD2519C")]
	public static fsResult Parse(string input, out fsData data)
	{
		return default;
	}

	[Token(Token = "0x6000106")]
	[Address(RVA = "0xD25288", Offset = "0xD25288", VA = "0xD25288")]
	public static fsData Parse(string input)
	{
		return null;
	}
}
