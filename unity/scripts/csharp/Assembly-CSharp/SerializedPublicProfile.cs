using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001F9")]
public class SerializedPublicProfile : SerializedParent<SerializedPublicProfile>
{
	[Token(Token = "0x4000AAA")]
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x823A58", Offset = "0x823A58")]
	private int _level;

	[Token(Token = "0x17000121")]
	public int Level
	{
		[Token(Token = "0x6000B6B")]
		[Address(RVA = "0x972C90", Offset = "0x972C90", VA = "0x972C90")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000B6C")]
		[Address(RVA = "0x972C98", Offset = "0x972C98", VA = "0x972C98")]
		set
		{
		}
	}

	[Token(Token = "0x6000B6A")]
	[Address(RVA = "0x972C38", Offset = "0x972C38", VA = "0x972C38")]
	public SerializedPublicProfile()
	{
	}

	[Token(Token = "0x6000B6D")]
	[Address(RVA = "0x972CA8", Offset = "0x972CA8", VA = "0x972CA8", Slot = "9")]
	protected override void CreateDefault()
	{
	}
}
