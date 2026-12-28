using Il2CppDummyDll;

namespace Hsm;

[Token(Token = "0x2000388")]
public static class Client
{
	[Token(Token = "0x600168F")]
	[Address(RVA = "0x9C3A40", Offset = "0x9C3A40", VA = "0x9C3A40")]
	public static void Log(StateMachine aStateMachine, string aMessage)
	{
	}

	[Token(Token = "0x6001690")]
	[Address(RVA = "0x9C3A44", Offset = "0x9C3A44", VA = "0x9C3A44")]
	public static void LogError(StateMachine aStateMachine, string aMessage)
	{
	}

	[Token(Token = "0x6001691")]
	[Address(RVA = "0x9C3A48", Offset = "0x9C3A48", VA = "0x9C3A48")]
	public static void Fail(string failMessage)
	{
	}
}
