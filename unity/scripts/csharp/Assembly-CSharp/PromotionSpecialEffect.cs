using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x2000370")]
public class PromotionSpecialEffect : SpecialEventEffectBase
{
	[Token(Token = "0x2000371")]
	public enum Targets
	{
		[Token(Token = "0x4001512")]
		MetaFeatures,
		[Token(Token = "0x4001513")]
		Slots
	}

	[Token(Token = "0x2000372")]
	public enum PromotionMetaFeatures
	{
		[Token(Token = "0x4001515")]
		MultiJackpot,
		[Token(Token = "0x4001516")]
		WheelOfRiches,
		[Token(Token = "0x4001517")]
		WhatsInTheBox
	}

	[Token(Token = "0x400150E")]
	[FieldOffset(Offset = "0x18")]
	private List<Dictionary<string, int>> _activeEvents;

	[Token(Token = "0x400150F")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x835DD8", Offset = "0x835DD8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x835DD8", Offset = "0x835DD8")]
	private static Action m_sOnEffectActivated;

	[Token(Token = "0x4001510")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x835E14", Offset = "0x835E14")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x835E14", Offset = "0x835E14")]
	private static Action m_sOnEffectDeactivated;

	[Token(Token = "0x1400009D")]
	public static event Action sOnEffectActivated
	{
		[Token(Token = "0x60015F9")]
		[Address(RVA = "0x993D18", Offset = "0x993D18", VA = "0x993D18")]
		add
		{
		}
		[Token(Token = "0x60015FA")]
		[Address(RVA = "0x993E1C", Offset = "0x993E1C", VA = "0x993E1C")]
		remove
		{
		}
	}

	[Token(Token = "0x1400009E")]
	public static event Action sOnEffectDeactivated
	{
		[Token(Token = "0x60015FB")]
		[Address(RVA = "0x993F20", Offset = "0x993F20", VA = "0x993F20")]
		add
		{
		}
		[Token(Token = "0x60015FC")]
		[Address(RVA = "0x994024", Offset = "0x994024", VA = "0x994024")]
		remove
		{
		}
	}

	[Token(Token = "0x60015F8")]
	[Address(RVA = "0x993BA8", Offset = "0x993BA8", VA = "0x993BA8")]
	public PromotionSpecialEffect()
	{
	}

	[Token(Token = "0x60015FD")]
	[Address(RVA = "0x994128", Offset = "0x994128", VA = "0x994128")]
	public bool IsSlotPromoted(string slotId)
	{
		return default;
	}

	[Token(Token = "0x60015FE")]
	[Address(RVA = "0x9941B8", Offset = "0x9941B8", VA = "0x9941B8")]
	public bool IsMegaFeaturePromoted(string feature)
	{
		return default;
	}

	[Token(Token = "0x60015FF")]
	[Address(RVA = "0x994248", Offset = "0x994248", VA = "0x994248", Slot = "4")]
	protected override void ActivateEffect(string effectId, string target, string value, DateTime startTime, Dictionary<string, string> customData)
	{
	}

	[Token(Token = "0x6001600")]
	[Address(RVA = "0x9943EC", Offset = "0x9943EC", VA = "0x9943EC", Slot = "5")]
	protected override void DeactivateEffect(string effectId)
	{
	}
}
