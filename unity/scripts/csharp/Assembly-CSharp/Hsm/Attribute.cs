using Il2CppDummyDll;

namespace Hsm;

[Token(Token = "0x200038B")]
public class Attribute<T>
{
	[Token(Token = "0x40015C0")]
	[FieldOffset(Offset = "0x0")]
	internal T __ValueToBeAccessedByStateMachineOnly;

	[Token(Token = "0x17000253")]
	public T Value
	{
		[Token(Token = "0x60016A8")]
		get
		{
			//IL_0002: Expected VT, but got Obj
			return (T)null;
		}
	}

	[Token(Token = "0x60016A7")]
	public Attribute(T aInitialValue)
	{
	}

	[Token(Token = "0x60016A9")]
	public static implicit operator T(Attribute<T> aAttribute)
	{
		//IL_0002: Expected VT, but got Obj
		return (T)null;
	}
}
