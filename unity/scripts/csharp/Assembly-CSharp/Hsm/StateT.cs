using Il2CppDummyDll;

namespace Hsm;

[Token(Token = "0x200038A")]
public class StateT<OwnerType, StateDataType> : State
{
	[Token(Token = "0x40015BE")]
	[FieldOffset(Offset = "0x0")]
	private OwnerType mOwner;

	[Token(Token = "0x40015BF")]
	[FieldOffset(Offset = "0x0")]
	private StateDataType mStateData;

	[Token(Token = "0x17000251")]
	public OwnerType Owner
	{
		[Token(Token = "0x60016A5")]
		get
		{
			//IL_0002: Expected VT, but got Obj
			return (OwnerType)null;
		}
	}

	[Token(Token = "0x17000252")]
	public StateDataType Data
	{
		[Token(Token = "0x60016A6")]
		get
		{
			//IL_0002: Expected VT, but got Obj
			return (StateDataType)null;
		}
	}

	[Token(Token = "0x60016A4")]
	public StateT()
	{
	}
}
