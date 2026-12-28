using Il2CppDummyDll;

[Token(Token = "0x20006AA")]
public class ServiceStatusRequest : BaseRequest<ServiceStatusRequest>
{
	[Token(Token = "0x1700037D")]
	[field: Token(Token = "0x400251E")]
	[field: FieldOffset(Offset = "0xC0")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8461C8", Offset = "0x8461C8")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8461C8", Offset = "0x8461C8")]
	public bool IsUp
	{
		[Token(Token = "0x600260D")]
		[Address(RVA = "0x97D490", Offset = "0x97D490", VA = "0x97D490")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x846204", Offset = "0x846204")]
		get
		{
			return default;
		}
		[Token(Token = "0x600260E")]
		[Address(RVA = "0x97D498", Offset = "0x97D498", VA = "0x97D498")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x846214", Offset = "0x846214")]
		protected set
		{
		}
	}

	[Token(Token = "0x600260C")]
	[Address(RVA = "0x97D440", Offset = "0x97D440", VA = "0x97D440")]
	public ServiceStatusRequest()
	{
	}

	[Token(Token = "0x600260F")]
	[Address(RVA = "0x97D4A4", Offset = "0x97D4A4", VA = "0x97D4A4")]
	public void SetupRequest()
	{
	}

	[Token(Token = "0x6002610")]
	[Address(RVA = "0x97D52C", Offset = "0x97D52C", VA = "0x97D52C", Slot = "23")]
	protected override RequestResult OnSucceeded()
	{
		return default;
	}

	[Token(Token = "0x6002611")]
	[Address(RVA = "0x97D618", Offset = "0x97D618", VA = "0x97D618", Slot = "26")]
	public override bool IsReady()
	{
		return default;
	}
}
