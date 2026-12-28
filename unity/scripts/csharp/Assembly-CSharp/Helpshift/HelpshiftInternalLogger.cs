using Il2CppDummyDll;
using UnityEngine;

namespace Helpshift;

[Token(Token = "0x2000841")]
public class HelpshiftInternalLogger
{
	[Token(Token = "0x4002A1F")]
	[FieldOffset(Offset = "0x0")]
	private static string TAG;

	[Token(Token = "0x4002A20")]
	[FieldOffset(Offset = "0x8")]
	private static AndroidJavaClass hsInternalLogger;

	[Token(Token = "0x60030FE")]
	[Address(RVA = "0x9B5AA4", Offset = "0x9B5AA4", VA = "0x9B5AA4")]
	public HelpshiftInternalLogger()
	{
	}

	[Token(Token = "0x60030FF")]
	[Address(RVA = "0x9B37AC", Offset = "0x9B37AC", VA = "0x9B37AC")]
	public static void d(string message)
	{
	}

	[Token(Token = "0x6003100")]
	[Address(RVA = "0x9B5AAC", Offset = "0x9B5AAC", VA = "0x9B5AAC")]
	public static void e(string message)
	{
	}

	[Token(Token = "0x6003101")]
	[Address(RVA = "0x9B5BF4", Offset = "0x9B5BF4", VA = "0x9B5BF4")]
	public static void w(string message)
	{
	}

	[Token(Token = "0x6003102")]
	[Address(RVA = "0x9B5D3C", Offset = "0x9B5D3C", VA = "0x9B5D3C")]
	public static void f(string message)
	{
	}
}
