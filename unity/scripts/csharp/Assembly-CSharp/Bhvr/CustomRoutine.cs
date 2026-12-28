using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace Bhvr;

[Token(Token = "0x20005DA")]
public abstract class CustomRoutine : Routine
{
	[Token(Token = "0x60021A6")]
	[Address(RVA = "0x19162B0", Offset = "0x19162B0", VA = "0x19162B0")]
	protected CustomRoutine([Optional] string name)
	{
	}

	[Token(Token = "0x60021A7")]
	[Address(RVA = "0x19178EC", Offset = "0x19178EC", VA = "0x19178EC", Slot = "9")]
	public sealed override void Cancel()
	{
	}

	[Token(Token = "0x60021A8")]
	[Address(RVA = "0x19178F4", Offset = "0x19178F4", VA = "0x19178F4", Slot = "8")]
	public sealed override void Pause(bool pause = true)
	{
	}

	[Token(Token = "0x60021A9")]
	[Address(RVA = "0x1917900", Offset = "0x1917900", VA = "0x1917900", Slot = "10")]
	public sealed override void Start()
	{
	}
}
