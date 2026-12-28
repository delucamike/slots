using Il2CppDummyDll;

[Token(Token = "0x200012F")]
public class DPIncreasedParameters : IDynamicPaytableParameters
{
	[Token(Token = "0x1700009A")]
	[field: Token(Token = "0x400053C")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E0E4", Offset = "0x81E0E4")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81E0E4", Offset = "0x81E0E4")]
	public long LostSpins
	{
		[Token(Token = "0x60005EB")]
		[Address(RVA = "0x930ECC", Offset = "0x930ECC", VA = "0x930ECC")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E120", Offset = "0x81E120")]
		get
		{
			return default;
		}
		[Token(Token = "0x60005EC")]
		[Address(RVA = "0x930F40", Offset = "0x930F40", VA = "0x930F40")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E130", Offset = "0x81E130")]
		private set
		{
		}
	}

	[Token(Token = "0x60005EA")]
	[Address(RVA = "0x930F14", Offset = "0x930F14", VA = "0x930F14")]
	public DPIncreasedParameters(long lostSpins)
	{
	}
}
