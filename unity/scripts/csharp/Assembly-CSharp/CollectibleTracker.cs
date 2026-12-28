using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x2000396")]
public class CollectibleTracker : TrackerBase
{
	[Token(Token = "0x40015E5")]
	[FieldOffset(Offset = "0x0")]
	public static readonly int sMaxCollectibleTrackers;

	[Token(Token = "0x40015E6")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x836AC0", Offset = "0x836AC0")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x836AC0", Offset = "0x836AC0")]
	private static Action<CollectiblesData.CollectiblesDictionaryEntry, int> m_OnCollectiblesCollected;

	[Token(Token = "0x40015E7")]
	[FieldOffset(Offset = "0x10")]
	private SlotMachine _currentSlot;

	[Token(Token = "0x40015E8")]
	[FieldOffset(Offset = "0x18")]
	private CollectiblesData _collectiblesData;

	[Token(Token = "0x40015E9")]
	[FieldOffset(Offset = "0x20")]
	private List<string> _specifiers;

	[Token(Token = "0x17000259")]
	protected override List<Dictionary<string, TrackerProgression>> TrackerProgressions
	{
		[Token(Token = "0x60016F6")]
		[Address(RVA = "0xA7517C", Offset = "0xA7517C", VA = "0xA7517C", Slot = "4")]
		get
		{
			return null;
		}
		[Token(Token = "0x60016F7")]
		[Address(RVA = "0xA751DC", Offset = "0xA751DC", VA = "0xA751DC", Slot = "5")]
		set
		{
		}
	}

	[Token(Token = "0x140000A7")]
	public static event Action<CollectiblesData.CollectiblesDictionaryEntry, int> OnCollectiblesCollected
	{
		[Token(Token = "0x60016F4")]
		[Address(RVA = "0xA74F04", Offset = "0xA74F04", VA = "0xA74F04")]
		add
		{
		}
		[Token(Token = "0x60016F5")]
		[Address(RVA = "0xA75040", Offset = "0xA75040", VA = "0xA75040")]
		remove
		{
		}
	}

	[Token(Token = "0x60016F3")]
	[Address(RVA = "0xA74EFC", Offset = "0xA74EFC", VA = "0xA74EFC")]
	public CollectibleTracker()
	{
	}

	[Token(Token = "0x60016F8")]
	[Address(RVA = "0xA75240", Offset = "0xA75240", VA = "0xA75240", Slot = "7")]
	protected override void SetDirty()
	{
	}

	[Token(Token = "0x60016F9")]
	[Address(RVA = "0xA752A4", Offset = "0xA752A4", VA = "0xA752A4", Slot = "12")]
	protected override Type GetEnumType()
	{
		return null;
	}

	[Token(Token = "0x60016FA")]
	[Address(RVA = "0xA752AC", Offset = "0xA752AC", VA = "0xA752AC", Slot = "10")]
	protected override int GetSpecifierIndex(string specifier)
	{
		return default;
	}

	[Token(Token = "0x60016FB")]
	[Address(RVA = "0xA753C0", Offset = "0xA753C0", VA = "0xA753C0", Slot = "8")]
	public override void EnableTracker()
	{
	}

	[Token(Token = "0x60016FC")]
	[Address(RVA = "0xA756BC", Offset = "0xA756BC", VA = "0xA756BC", Slot = "9")]
	public override void DisableTracker()
	{
	}

	[Token(Token = "0x60016FD")]
	[Address(RVA = "0xA75904", Offset = "0xA75904", VA = "0xA75904")]
	private void OnSlotLoaded(SlotMachine slotMachine)
	{
	}

	[Token(Token = "0x60016FE")]
	[Address(RVA = "0xA7590C", Offset = "0xA7590C", VA = "0xA7590C")]
	private void OnSpin(string location)
	{
	}

	[Token(Token = "0x60016FF")]
	[Address(RVA = "0xA75E34", Offset = "0xA75E34", VA = "0xA75E34")]
	private bool VerifyChallenge(Challenge challenge, string location)
	{
		return default;
	}
}
