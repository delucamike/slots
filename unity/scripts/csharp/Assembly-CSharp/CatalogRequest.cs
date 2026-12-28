using Il2CppDummyDll;

[Token(Token = "0x20001BD")]
public class CatalogRequest : BaseRequest<CatalogRequest>
{
	[Token(Token = "0x170000F1")]
	[field: Token(Token = "0x4000884")]
	[field: FieldOffset(Offset = "0xC0")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x82205C", Offset = "0x82205C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82205C", Offset = "0x82205C")]
	public string CatalogId
	{
		[Token(Token = "0x60009F6")]
		[Address(RVA = "0xA63578", Offset = "0xA63578", VA = "0xA63578")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x822098", Offset = "0x822098")]
		get
		{
			return null;
		}
		[Token(Token = "0x60009F7")]
		[Address(RVA = "0xA63580", Offset = "0xA63580", VA = "0xA63580")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8220A8", Offset = "0x8220A8")]
		private set
		{
		}
	}

	[Token(Token = "0x60009F5")]
	[Address(RVA = "0xA63528", Offset = "0xA63528", VA = "0xA63528")]
	public CatalogRequest()
	{
	}

	[Token(Token = "0x60009F8")]
	[Address(RVA = "0xA63588", Offset = "0xA63588", VA = "0xA63588")]
	public void SetupRequest(string catalogId)
	{
	}
}
