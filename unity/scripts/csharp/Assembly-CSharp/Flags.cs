using Il2CppDummyDll;

[Token(Token = "0x2000667")]
public class Flags
{
	[Token(Token = "0x40024CF")]
	[FieldOffset(Offset = "0x10")]
	private uint _flags;

	[Token(Token = "0x17000352")]
	public uint FlagValue
	{
		[Token(Token = "0x60024D7")]
		[Address(RVA = "0xA13FEC", Offset = "0xA13FEC", VA = "0xA13FEC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60024D6")]
	[Address(RVA = "0xA13FC4", Offset = "0xA13FC4", VA = "0xA13FC4")]
	public Flags()
	{
	}

	[Token(Token = "0x60024D8")]
	[Address(RVA = "0xA13FF4", Offset = "0xA13FF4", VA = "0xA13FF4")]
	public bool GetFlag(int value)
	{
		return default;
	}

	[Token(Token = "0x60024D9")]
	[Address(RVA = "0x9FC740", Offset = "0x9FC740", VA = "0x9FC740")]
	public void SetFlag(int value)
	{
	}

	[Token(Token = "0x60024DA")]
	[Address(RVA = "0xA14080", Offset = "0xA14080", VA = "0xA14080")]
	public void ClearFlag(int value)
	{
	}

	[Token(Token = "0x60024DB")]
	[Address(RVA = "0xA1409C", Offset = "0xA1409C", VA = "0xA1409C")]
	public void ClearAllFlags()
	{
	}
}
