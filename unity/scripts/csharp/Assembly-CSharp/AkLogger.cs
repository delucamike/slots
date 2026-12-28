using Il2CppDummyDll;

[Token(Token = "0x20009DE")]
public class AkLogger
{
	[Token(Token = "0x20009DF")]
	[Attribute(Name = "UnmanagedFunctionPointerAttribute", RVA = "0x85A904", Offset = "0x85A904")]
	public delegate void ErrorLoggerInteropDelegate(string message);

	[Token(Token = "0x400324D")]
	[FieldOffset(Offset = "0x0")]
	private static AkLogger ms_Instance;

	[Token(Token = "0x400324E")]
	[FieldOffset(Offset = "0x10")]
	private ErrorLoggerInteropDelegate errorLoggerDelegate;

	[Token(Token = "0x400324F")]
	[FieldOffset(Offset = "0x8")]
	[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A890", Offset = "0x85A890")]
	private static ErrorLoggerInteropDelegate _003C_003Ef__mg_0024cache0;

	[Token(Token = "0x170008B7")]
	public static AkLogger Instance
	{
		[Token(Token = "0x60046A4")]
		[Address(RVA = "0x1992AB4", Offset = "0x1992AB4", VA = "0x1992AB4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60046A3")]
	[Address(RVA = "0x1992930", Offset = "0x1992930", VA = "0x1992930")]
	private AkLogger()
	{
	}

	[Token(Token = "0x60046A5")]
	[Address(RVA = "0x1992B1C", Offset = "0x1992B1C", VA = "0x1992B1C", Slot = "1")]
	~AkLogger()
	{
	}

	[Token(Token = "0x60046A6")]
	[Address(RVA = "0x1992C30", Offset = "0x1992C30", VA = "0x1992C30")]
	public void Init()
	{
	}

	[Token(Token = "0x60046A7")]
	[Address(RVA = "0x1992880", Offset = "0x1992880", VA = "0x1992880")]
	[Attribute(Name = "MonoPInvokeCallbackAttribute", RVA = "0x85A8A0", Offset = "0x85A8A0")]
	public static void WwiseInternalLogError(string message)
	{
	}

	[Token(Token = "0x60046A8")]
	[Address(RVA = "0x1992C34", Offset = "0x1992C34", VA = "0x1992C34")]
	public static void Message(string message)
	{
	}

	[Token(Token = "0x60046A9")]
	[Address(RVA = "0x1992CE4", Offset = "0x1992CE4", VA = "0x1992CE4")]
	public static void Warning(string message)
	{
	}

	[Token(Token = "0x60046AA")]
	[Address(RVA = "0x1992D94", Offset = "0x1992D94", VA = "0x1992D94")]
	public static void Error(string message)
	{
	}
}
