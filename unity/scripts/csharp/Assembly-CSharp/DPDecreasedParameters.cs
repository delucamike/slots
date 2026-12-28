using Il2CppDummyDll;

[Token(Token = "0x2000130")]
public class DPDecreasedParameters : IDynamicPaytableParameters
{
	[Token(Token = "0x1700009B")]
	[field: Token(Token = "0x400053D")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E140", Offset = "0x81E140")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81E140", Offset = "0x81E140")]
	public long BankAccount
	{
		[Token(Token = "0x60005EE")]
		[Address(RVA = "0x930AA0", Offset = "0x930AA0", VA = "0x930AA0")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E17C", Offset = "0x81E17C")]
		get
		{
			return default;
		}
		[Token(Token = "0x60005EF")]
		[Address(RVA = "0x930B38", Offset = "0x930B38", VA = "0x930B38")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E18C", Offset = "0x81E18C")]
		private set
		{
		}
	}

	[Token(Token = "0x60005ED")]
	[Address(RVA = "0x930B0C", Offset = "0x930B0C", VA = "0x930B0C")]
	public DPDecreasedParameters(long bankAccount)
	{
	}
}
