using Il2CppDummyDll;
using UnityEngine;

namespace DeltaDNA;

[Token(Token = "0x200080F")]
public static class Logger
{
	[Token(Token = "0x2000810")]
	public enum Level
	{
		[Token(Token = "0x400294D")]
		DEBUG,
		[Token(Token = "0x400294E")]
		INFO,
		[Token(Token = "0x400294F")]
		WARNING,
		[Token(Token = "0x4002950")]
		ERROR
	}

	[Token(Token = "0x400294A")]
	public const string PREFIX = "[DDSDK] ";

	[Token(Token = "0x400294B")]
	[FieldOffset(Offset = "0x0")]
	private static Level sLogLevel;

	[Token(Token = "0x17000505")]
	internal static Level LogLevel
	{
		[Token(Token = "0x6002F5C")]
		[Address(RVA = "0xC93480", Offset = "0xC93480", VA = "0xC93480")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6002F5B")]
	[Address(RVA = "0xC77718", Offset = "0xC77718", VA = "0xC77718")]
	public static void SetLogLevel(Level logLevel)
	{
	}

	[Token(Token = "0x6002F5D")]
	[Address(RVA = "0xC7A0D8", Offset = "0xC7A0D8", VA = "0xC7A0D8")]
	internal static void LogDebug(string msg)
	{
	}

	[Token(Token = "0x6002F5E")]
	[Address(RVA = "0xC7693C", Offset = "0xC7693C", VA = "0xC7693C")]
	internal static void LogInfo(string msg)
	{
	}

	[Token(Token = "0x6002F5F")]
	[Address(RVA = "0xC761D0", Offset = "0xC761D0", VA = "0xC761D0")]
	internal static void LogWarning(string msg)
	{
	}

	[Token(Token = "0x6002F60")]
	[Address(RVA = "0xC7B96C", Offset = "0xC7B96C", VA = "0xC7B96C")]
	internal static void LogError(string msg)
	{
	}

	[Token(Token = "0x6002F61")]
	[Address(RVA = "0xC934E8", Offset = "0xC934E8", VA = "0xC934E8")]
	private static void Log(string msg, Level level)
	{
	}

	[Token(Token = "0x6002F62")]
	[Address(RVA = "0xC936F8", Offset = "0xC936F8", VA = "0xC936F8")]
	internal static void HandleLog(string logString, string stackTrace, LogType type)
	{
	}
}
