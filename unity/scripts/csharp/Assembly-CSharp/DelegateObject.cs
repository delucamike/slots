using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000097")]
public abstract class DelegateObject : ScriptableObject
{
	[Token(Token = "0x4000384")]
	[FieldOffset(Offset = "0x18")]
	public bool CloseOnClick;

	[Token(Token = "0x4000385")]
	[FieldOffset(Offset = "0x19")]
	public bool PerformActionAfterClose;

	[Token(Token = "0x4000386")]
	[FieldOffset(Offset = "0x1A")]
	public bool PerformActionOnPress;

	[Token(Token = "0x6000495")]
	[Address(RVA = "0x95D1D0", Offset = "0x95D1D0", VA = "0x95D1D0")]
	protected DelegateObject()
	{
	}

	[Token(Token = "0x6000496")]
	public abstract void PerformAction(string parameter);
}
