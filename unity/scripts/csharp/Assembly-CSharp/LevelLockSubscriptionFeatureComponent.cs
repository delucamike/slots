using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20003FA")]
public class LevelLockSubscriptionFeatureComponent : LevelLockFeatureBaseComponent
{
	[Token(Token = "0x40017A4")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private Button _lockedButton;

	[Token(Token = "0x40017A5")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private Animator _animator;

	[Token(Token = "0x40017A6")]
	private const string _kOnClickTrigger = "OnClick";

	[Token(Token = "0x40017A7")]
	[FieldOffset(Offset = "0x48")]
	private bool _isTooltipVisible;

	[Token(Token = "0x60018A7")]
	[Address(RVA = "0x90E74C", Offset = "0x90E74C", VA = "0x90E74C")]
	public LevelLockSubscriptionFeatureComponent()
	{
	}

	[Token(Token = "0x60018A8")]
	[Address(RVA = "0x90E754", Offset = "0x90E754", VA = "0x90E754")]
	private void CloseLevelPreviewOnSpin(string location)
	{
	}

	[Token(Token = "0x60018A9")]
	[Address(RVA = "0x90E764", Offset = "0x90E764", VA = "0x90E764")]
	public void ToggleTooltip()
	{
	}

	[Token(Token = "0x60018AA")]
	[Address(RVA = "0x90E82C", Offset = "0x90E82C", VA = "0x90E82C", Slot = "6")]
	protected override void Lock()
	{
	}

	[Token(Token = "0x60018AB")]
	[Address(RVA = "0x90EA9C", Offset = "0x90EA9C", VA = "0x90EA9C", Slot = "7")]
	protected override void Unlock()
	{
	}
}
