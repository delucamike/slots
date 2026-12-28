using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000155")]
[Attribute(Name = "RequireComponent", RVA = "0x81EC94", Offset = "0x81EC94")]
public class LobbySlotButton : MonoBehaviour
{
	[Token(Token = "0x40005F9")]
	[FieldOffset(Offset = "0x18")]
	public GameObject LockIcon;

	[Token(Token = "0x40005FA")]
	[FieldOffset(Offset = "0x20")]
	public Button PlayButton;

	[Token(Token = "0x40005FB")]
	[FieldOffset(Offset = "0x28")]
	public Button DownloadButton;

	[Token(Token = "0x40005FC")]
	[FieldOffset(Offset = "0x30")]
	public ProgressBar ProgressBar;

	[Token(Token = "0x40005FD")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private GameObject _unlockNowButton;

	[Token(Token = "0x40005FE")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private Transform _buttonsRoot;

	[Token(Token = "0x40005FF")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private Animator _playButtonAnimator;

	[Token(Token = "0x4000600")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private LobbyPathLightsController _lightController;

	[Token(Token = "0x4000601")]
	[FieldOffset(Offset = "0x58")]
	private bool _isUnlocked;

	[Token(Token = "0x4000602")]
	[FieldOffset(Offset = "0x59")]
	private bool _downloading;

	[Token(Token = "0x4000603")]
	[FieldOffset(Offset = "0x60")]
	private string _slotId;

	[Token(Token = "0x4000604")]
	[FieldOffset(Offset = "0x68")]
	private Animator _animator;

	[Token(Token = "0x4000605")]
	[FieldOffset(Offset = "0x70")]
	private UnlockSlotNowController _unlockButtonController;

	[Token(Token = "0x4000606")]
	private const string _kLabelUnlockLoc = "Label_Unlock_Requirement";

	[Token(Token = "0x4000607")]
	private const string _kLabelUnlockLoyaltyLoc = "Label_Unlock_Requirement_Loyalty";

	[Token(Token = "0x4000608")]
	private const string _kLockedLoyaltyWorldLoc = "Worlds_ComingSoon_title";

	[Token(Token = "0x4000609")]
	private const string _kLockedEllenPointsLoc = "Label_EllenPoints_value";

	[Token(Token = "0x600069E")]
	[Address(RVA = "0x917C14", Offset = "0x917C14", VA = "0x917C14")]
	public LobbySlotButton()
	{
	}

	[Token(Token = "0x600069F")]
	[Address(RVA = "0x917C1C", Offset = "0x917C1C", VA = "0x917C1C")]
	private void Awake()
	{
	}

	[Token(Token = "0x60006A0")]
	[Address(RVA = "0x917CA0", Offset = "0x917CA0", VA = "0x917CA0")]
	private void Start()
	{
	}

	[Token(Token = "0x60006A1")]
	[Address(RVA = "0x9181F4", Offset = "0x9181F4", VA = "0x9181F4")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60006A2")]
	[Address(RVA = "0x918330", Offset = "0x918330", VA = "0x918330")]
	public void RemoveListeners()
	{
	}

	[Token(Token = "0x60006A3")]
	[Address(RVA = "0x917CD0", Offset = "0x917CD0", VA = "0x917CD0")]
	public void AddListeners()
	{
	}

	[Token(Token = "0x60006A4")]
	[Address(RVA = "0x917168", Offset = "0x917168", VA = "0x917168")]
	public void Refresh()
	{
	}

	[Token(Token = "0x60006A5")]
	[Address(RVA = "0x918FF0", Offset = "0x918FF0", VA = "0x918FF0")]
	private void Download()
	{
	}

	[Token(Token = "0x60006A6")]
	[Address(RVA = "0x919264", Offset = "0x919264", VA = "0x919264")]
	private void OnStartDownload()
	{
	}

	[Token(Token = "0x60006A7")]
	[Address(RVA = "0x9192E8", Offset = "0x9192E8", VA = "0x9192E8")]
	private void OnInterrupedDownload()
	{
	}

	[Token(Token = "0x60006A8")]
	[Address(RVA = "0x91937C", Offset = "0x91937C", VA = "0x91937C")]
	private void OnEndDownload()
	{
	}

	[Token(Token = "0x60006A9")]
	[Address(RVA = "0x919410", Offset = "0x919410", VA = "0x919410")]
	private void Load()
	{
	}

	[Token(Token = "0x60006AA")]
	[Address(RVA = "0x919568", Offset = "0x919568", VA = "0x919568")]
	public void ForceLock()
	{
	}

	[Token(Token = "0x60006AB")]
	[Address(RVA = "0x918494", Offset = "0x918494", VA = "0x918494")]
	private void EnableOutOfOrderSlot()
	{
	}

	[Token(Token = "0x60006AC")]
	[Address(RVA = "0x9186BC", Offset = "0x9186BC", VA = "0x9186BC")]
	private void LockSlot()
	{
	}

	[Token(Token = "0x60006AD")]
	[Address(RVA = "0x918514", Offset = "0x918514", VA = "0x918514")]
	private void UnlockSlot()
	{
	}

	[Token(Token = "0x60006AE")]
	[Address(RVA = "0x91956C", Offset = "0x91956C", VA = "0x91956C")]
	private void OnSlotUnlocked(List<string> toBeUnlocked)
	{
	}

	[Token(Token = "0x60006AF")]
	[Address(RVA = "0x917E34", Offset = "0x917E34", VA = "0x917E34")]
	private void SetUnlockNowButton()
	{
	}
}
