using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003A3")]
public abstract class SlotParentTracker : TrackerBase
{
	[Token(Token = "0x6001733")]
	[Address(RVA = "0x189B3EC", Offset = "0x189B3EC", VA = "0x189B3EC")]
	protected SlotParentTracker()
	{
	}

	[Token(Token = "0x6001734")]
	[Address(RVA = "0x189B3F4", Offset = "0x189B3F4", VA = "0x189B3F4", Slot = "8")]
	public override void EnableTracker()
	{
	}

	[Token(Token = "0x6001735")]
	[Address(RVA = "0x189B56C", Offset = "0x189B56C", VA = "0x189B56C", Slot = "9")]
	public override void DisableTracker()
	{
	}

	[Token(Token = "0x6001736")]
	[Address(RVA = "0x189B6E4", Offset = "0x189B6E4", VA = "0x189B6E4")]
	protected void OnSlotLoaded(SlotMachine slotMachine)
	{
	}

	[Token(Token = "0x6001737")]
	protected abstract void SetListeners(GameObject container);
}
