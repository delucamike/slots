using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20003F9")]
[Attribute(Name = "RequireComponent", RVA = "0x838A98", Offset = "0x838A98")]
public class LevelLockFeatureComponent : LevelLockFeatureBaseComponent
{
	[Token(Token = "0x400179E")]
	[FieldOffset(Offset = "0x38")]
	private Button _featureButton;

	[Token(Token = "0x400179F")]
	[FieldOffset(Offset = "0x40")]
	private Animator _animator;

	[Token(Token = "0x40017A0")]
	private const string _kLevelLockedParamName = "LevelLocked";

	[Token(Token = "0x40017A1")]
	private const string _kLockedClickParamName = "LockedClick";

	[Token(Token = "0x40017A2")]
	private const string _kShowPopupName = "ShowPopup";

	[Token(Token = "0x40017A3")]
	[FieldOffset(Offset = "0x48")]
	private bool _currentlyShowingPopup;

	[Token(Token = "0x600189E")]
	[Address(RVA = "0x90DFDC", Offset = "0x90DFDC", VA = "0x90DFDC")]
	public LevelLockFeatureComponent()
	{
	}

	[Token(Token = "0x600189F")]
	[Address(RVA = "0x90DFE4", Offset = "0x90DFE4", VA = "0x90DFE4", Slot = "4")]
	public override void Start()
	{
	}

	[Token(Token = "0x60018A0")]
	[Address(RVA = "0x90E1FC", Offset = "0x90E1FC", VA = "0x90E1FC", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x60018A1")]
	[Address(RVA = "0x90E420", Offset = "0x90E420", VA = "0x90E420")]
	public void CloseLevelPreview()
	{
	}

	[Token(Token = "0x60018A2")]
	[Address(RVA = "0x90E4CC", Offset = "0x90E4CC", VA = "0x90E4CC")]
	private void CloseLevelPreviewOnSpin(string location)
	{
	}

	[Token(Token = "0x60018A3")]
	[Address(RVA = "0x90E4E0", Offset = "0x90E4E0", VA = "0x90E4E0")]
	public void ShowPopup()
	{
	}

	[Token(Token = "0x60018A4")]
	[Address(RVA = "0x90E434", Offset = "0x90E434", VA = "0x90E434")]
	public void ShowPopup(bool shouldShow)
	{
	}

	[Token(Token = "0x60018A5")]
	[Address(RVA = "0x90E4F0", Offset = "0x90E4F0", VA = "0x90E4F0", Slot = "6")]
	protected override void Lock()
	{
	}

	[Token(Token = "0x60018A6")]
	[Address(RVA = "0x90E5F8", Offset = "0x90E5F8", VA = "0x90E5F8", Slot = "7")]
	protected override void Unlock()
	{
	}
}
