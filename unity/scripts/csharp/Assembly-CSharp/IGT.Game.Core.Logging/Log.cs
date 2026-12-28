using Il2CppDummyDll;

namespace IGT.Game.Core.Logging;

[Token(Token = "0x2000856")]
public static class Log
{
	[Token(Token = "0x2000857")]
	public delegate void LogHandler(LogType logType, string message);

	[Token(Token = "0x17000546")]
	[field: Token(Token = "0x4002AAF")]
	[field: FieldOffset(Offset = "0x0")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F6A4", Offset = "0x84F6A4")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84F6A4", Offset = "0x84F6A4")]
	public static LogHandler LogHandlers
	{
		[Token(Token = "0x60031AE")]
		[Address(RVA = "0xCAFF2C", Offset = "0xCAFF2C", VA = "0xCAFF2C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F6E0", Offset = "0x84F6E0")]
		get
		{
			return null;
		}
		[Token(Token = "0x60031AF")]
		[Address(RVA = "0xCAFF7C", Offset = "0xCAFF7C", VA = "0xCAFF7C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x84F6F0", Offset = "0x84F6F0")]
		set
		{
		}
	}

	[Token(Token = "0x60031B0")]
	[Address(RVA = "0xCAFFD0", Offset = "0xCAFFD0", VA = "0xCAFFD0")]
	public static void Write(string message)
	{
	}

	[Token(Token = "0x60031B1")]
	[Address(RVA = "0xCB0060", Offset = "0xCB0060", VA = "0xCB0060")]
	public static void Write(string format, params object[] args)
	{
	}

	[Token(Token = "0x60031B2")]
	[Address(RVA = "0xCB00E8", Offset = "0xCB00E8", VA = "0xCB00E8")]
	public static void WriteWarning(string message)
	{
	}

	[Token(Token = "0x60031B3")]
	[Address(RVA = "0xCB00F8", Offset = "0xCB00F8", VA = "0xCB00F8")]
	public static void WriteWarning(string format, params object[] args)
	{
	}

	[Token(Token = "0x60031B4")]
	[Address(RVA = "0xCB0180", Offset = "0xCB0180", VA = "0xCB0180")]
	public static void WriteError(string message)
	{
	}

	[Token(Token = "0x60031B5")]
	[Address(RVA = "0xCB0190", Offset = "0xCB0190", VA = "0xCB0190")]
	public static void WriteError(string format, params object[] args)
	{
	}

	[Token(Token = "0x60031B6")]
	[Address(RVA = "0xCAFFE0", Offset = "0xCAFFE0", VA = "0xCAFFE0")]
	private static void WriteLog(LogType logType, string message)
	{
	}
}
