using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000357")]
public class HotMegaFeaturesEventIcon : SpecialEventIcon
{
	[Token(Token = "0x4001465")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private MetaFeature.Type _metaFeatureType;

	[Token(Token = "0x4001466")]
	private const string _kHotTarget = "MetaFeatures";

	[Token(Token = "0x4001467")]
	[FieldOffset(Offset = "0x44")]
	private bool _isActiveEffect;

	[Token(Token = "0x6001550")]
	[Address(RVA = "0x9C30A4", Offset = "0x9C30A4", VA = "0x9C30A4")]
	public HotMegaFeaturesEventIcon()
	{
	}

	[Token(Token = "0x6001551")]
	[Address(RVA = "0x9C30AC", Offset = "0x9C30AC", VA = "0x9C30AC")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6001552")]
	[Address(RVA = "0x9C3420", Offset = "0x9C3420", VA = "0x9C3420")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6001553")]
	[Address(RVA = "0x9C3180", Offset = "0x9C3180", VA = "0x9C3180")]
	private void CheckForSpecialEffectActivation()
	{
	}

	[Token(Token = "0x6001554")]
	[Address(RVA = "0x9C34DC", Offset = "0x9C34DC", VA = "0x9C34DC", Slot = "7")]
	protected override bool CheckEventLocation(SpecialEvent specialEvent)
	{
		return default;
	}

	[Token(Token = "0x6001555")]
	[Address(RVA = "0x9C38D4", Offset = "0x9C38D4", VA = "0x9C38D4", Slot = "8")]
	protected override void ShowFeedback(string eventId)
	{
	}

	[Token(Token = "0x6001556")]
	[Address(RVA = "0x9C3524", Offset = "0x9C3524", VA = "0x9C3524")]
	private SerializedSpecialEventsData.StackedSpecialEventEffect GetHotMegaFeaturesEffect(SpecialEvent specialEvent)
	{
		return null;
	}
}
