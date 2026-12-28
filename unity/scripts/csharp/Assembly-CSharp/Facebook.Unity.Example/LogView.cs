using System.Collections.Generic;
using Il2CppDummyDll;

namespace Facebook.Unity.Example;

[Token(Token = "0x2000834")]
internal class LogView : ConsoleBase
{
	[Token(Token = "0x40029FE")]
	[FieldOffset(Offset = "0x0")]
	private static string datePatt;

	[Token(Token = "0x40029FF")]
	[FieldOffset(Offset = "0x8")]
	private static IList<string> events;

	[Token(Token = "0x6003095")]
	[Address(RVA = "0xA003A8", Offset = "0xA003A8", VA = "0xA003A8")]
	public LogView()
	{
	}

	[Token(Token = "0x6003096")]
	[Address(RVA = "0x9FCBAC", Offset = "0x9FCBAC", VA = "0x9FCBAC")]
	public static void AddLog(string log)
	{
	}

	[Token(Token = "0x6003097")]
	[Address(RVA = "0xA0040C", Offset = "0xA0040C", VA = "0xA0040C")]
	protected void OnGUI()
	{
	}
}
