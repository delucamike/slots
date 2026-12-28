using System;
using System.Collections.Generic;
using System.Reflection;
using Il2CppDummyDll;

namespace IO.Swagger.Client;

[Token(Token = "0x20007ED")]
public class Configuration
{
	[Token(Token = "0x400287A")]
	public const string Version = "1.0.0";

	[Token(Token = "0x400287B")]
	[FieldOffset(Offset = "0x0")]
	public static ApiClient DefaultApiClient;

	[Token(Token = "0x400287E")]
	[FieldOffset(Offset = "0x18")]
	public static Dictionary<string, string> ApiKey;

	[Token(Token = "0x400287F")]
	[FieldOffset(Offset = "0x20")]
	public static Dictionary<string, string> ApiKeyPrefix;

	[Token(Token = "0x4002880")]
	[FieldOffset(Offset = "0x28")]
	private static string _tempFolderPath;

	[Token(Token = "0x4002881")]
	private const string ISO8601_DATETIME_FORMAT = "o";

	[Token(Token = "0x4002882")]
	[FieldOffset(Offset = "0x30")]
	private static string _dateTimeFormat;

	[Token(Token = "0x4002883")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84BC1C", Offset = "0x84BC1C")]
	private static Func<AssemblyName, bool> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x170004AB")]
	[field: Token(Token = "0x400287C")]
	[field: FieldOffset(Offset = "0x8")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84BBA4", Offset = "0x84BBA4")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84BBA4", Offset = "0x84BBA4")]
	public static string Username
	{
		[Token(Token = "0x6002D0C")]
		[Address(RVA = "0x9028FC", Offset = "0x9028FC", VA = "0x9028FC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84BC2C", Offset = "0x84BC2C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002D0D")]
		[Address(RVA = "0x902964", Offset = "0x902964", VA = "0x902964")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84BC3C", Offset = "0x84BC3C")]
		set
		{
		}
	}

	[Token(Token = "0x170004AC")]
	[field: Token(Token = "0x400287D")]
	[field: FieldOffset(Offset = "0x10")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84BBE0", Offset = "0x84BBE0")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84BBE0", Offset = "0x84BBE0")]
	public static string Password
	{
		[Token(Token = "0x6002D0E")]
		[Address(RVA = "0x9029D0", Offset = "0x9029D0", VA = "0x9029D0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84BC4C", Offset = "0x84BC4C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002D0F")]
		[Address(RVA = "0x902A38", Offset = "0x902A38", VA = "0x902A38")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84BC5C", Offset = "0x84BC5C")]
		set
		{
		}
	}

	[Token(Token = "0x170004AD")]
	public static string TempFolderPath
	{
		[Token(Token = "0x6002D10")]
		[Address(RVA = "0x90244C", Offset = "0x90244C", VA = "0x90244C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002D11")]
		[Address(RVA = "0x902AA4", Offset = "0x902AA4", VA = "0x902AA4")]
		set
		{
		}
	}

	[Token(Token = "0x170004AE")]
	public static string DateTimeFormat
	{
		[Token(Token = "0x6002D12")]
		[Address(RVA = "0x9023E4", Offset = "0x9023E4", VA = "0x9023E4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002D13")]
		[Address(RVA = "0x902CA0", Offset = "0x902CA0", VA = "0x902CA0")]
		set
		{
		}
	}

	[Token(Token = "0x6002D0B")]
	[Address(RVA = "0x9028F4", Offset = "0x9028F4", VA = "0x9028F4")]
	public Configuration()
	{
	}

	[Token(Token = "0x6002D14")]
	[Address(RVA = "0x902D80", Offset = "0x902D80", VA = "0x902D80")]
	public static string ToDebugReport()
	{
		return null;
	}

	[Token(Token = "0x6002D16")]
	[Address(RVA = "0x903258", Offset = "0x903258", VA = "0x903258")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84BC6C", Offset = "0x84BC6C")]
	private static bool _003CToDebugReport_003Em__0(AssemblyName x)
	{
		return default;
	}
}
