using Il2CppDummyDll;
using UnityEngine;

namespace Helpshift;

[Token(Token = "0x2000840")]
public class HelpshiftAndroidLog
{
	[Token(Token = "0x4002A1E")]
	[FieldOffset(Offset = "0x0")]
	private static AndroidJavaClass logger;

	[Token(Token = "0x60030F7")]
	[Address(RVA = "0x9B53BC", Offset = "0x9B53BC", VA = "0x9B53BC")]
	private HelpshiftAndroidLog()
	{
	}

	[Token(Token = "0x60030F8")]
	[Address(RVA = "0x9B53C4", Offset = "0x9B53C4", VA = "0x9B53C4")]
	public static int v(string tag, string log)
	{
		return default;
	}

	[Token(Token = "0x60030F9")]
	[Address(RVA = "0x9B550C", Offset = "0x9B550C", VA = "0x9B550C")]
	public static int d(string tag, string log)
	{
		return default;
	}

	[Token(Token = "0x60030FA")]
	[Address(RVA = "0x9B5654", Offset = "0x9B5654", VA = "0x9B5654")]
	public static int i(string tag, string log)
	{
		return default;
	}

	[Token(Token = "0x60030FB")]
	[Address(RVA = "0x9B579C", Offset = "0x9B579C", VA = "0x9B579C")]
	public static int w(string tag, string log)
	{
		return default;
	}

	[Token(Token = "0x60030FC")]
	[Address(RVA = "0x9B58E4", Offset = "0x9B58E4", VA = "0x9B58E4")]
	public static int e(string tag, string log)
	{
		return default;
	}
}
