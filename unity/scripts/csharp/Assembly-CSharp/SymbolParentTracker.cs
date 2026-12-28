using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003A9")]
public abstract class SymbolParentTracker : SlotParentTracker
{
	[Token(Token = "0x40015FC")]
	[FieldOffset(Offset = "0x10")]
	protected SymbolsTrackerData _symbolsData;

	[Token(Token = "0x600174D")]
	[Address(RVA = "0xA4DCD0", Offset = "0xA4DCD0", VA = "0xA4DCD0")]
	protected SymbolParentTracker()
	{
	}

	[Token(Token = "0x600174E")]
	[Address(RVA = "0xA4DCD8", Offset = "0xA4DCD8", VA = "0xA4DCD8", Slot = "13")]
	protected override void SetListeners(GameObject container)
	{
	}

	[Token(Token = "0x600174F")]
	protected abstract void OnSpinResult(SpinOutcome outcome);
}
