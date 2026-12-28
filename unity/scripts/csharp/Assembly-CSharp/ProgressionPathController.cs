using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Token(Token = "0x200002C")]
public class ProgressionPathController : MonoBehaviour
{
	[Token(Token = "0x40000CA")]
	[FieldOffset(Offset = "0x18")]
	public float YOffset;

	[Token(Token = "0x40000CB")]
	[FieldOffset(Offset = "0x20")]
	public GameObject FriendIconPrefab;

	[Token(Token = "0x40000CC")]
	[FieldOffset(Offset = "0x28")]
	public GameObject RateAppBadge;

	[Token(Token = "0x40000CD")]
	[FieldOffset(Offset = "0x30")]
	public GameObject LikeUsBadge;

	[Token(Token = "0x40000CE")]
	[FieldOffset(Offset = "0x38")]
	private Button _badgeButton;

	[Token(Token = "0x40000CF")]
	[FieldOffset(Offset = "0x40")]
	public int LightGroup;

	[Token(Token = "0x40000D0")]
	[FieldOffset(Offset = "0x44")]
	public int LightNumber;

	[Token(Token = "0x40000D1")]
	[FieldOffset(Offset = "0x48")]
	public int BadgeYOffset;

	[Token(Token = "0x40000D2")]
	[FieldOffset(Offset = "0x50")]
	private SlotDatabase _slotDataBase;

	[Token(Token = "0x40000D3")]
	[FieldOffset(Offset = "0x58")]
	private string _currentWorld;

	[Token(Token = "0x40000D4")]
	[FieldOffset(Offset = "0x60")]
	private SlotDatabase.WorldData _worldData;

	[Token(Token = "0x40000D5")]
	[FieldOffset(Offset = "0x68")]
	private SlotDatabase.WorldData _nextWorldData;

	[Token(Token = "0x40000D6")]
	[FieldOffset(Offset = "0x70")]
	private int _currentLevel;

	[Token(Token = "0x40000D7")]
	[FieldOffset(Offset = "0x78")]
	private List<List<Animator>> _lightSwitches;

	[Token(Token = "0x40000D8")]
	[FieldOffset(Offset = "0x80")]
	private List<Animator> _usedLightSwitches;

	[Token(Token = "0x40000D9")]
	[FieldOffset(Offset = "0x88")]
	private int _lowestLevel;

	[Token(Token = "0x40000DA")]
	[FieldOffset(Offset = "0x8C")]
	private int _highestLevel;

	[Token(Token = "0x40000DB")]
	[FieldOffset(Offset = "0x90")]
	private bool _friendsShown;

	[Token(Token = "0x40000DC")]
	[FieldOffset(Offset = "0x98")]
	private List<FriendIconComponent> _activeFriendIcons;

	[Token(Token = "0x40000DD")]
	[FieldOffset(Offset = "0xA0")]
	private bool _canLikeAppOriginalValue;

	[Token(Token = "0x40000DE")]
	[FieldOffset(Offset = "0xA4")]
	[SerializeField]
	private SlotDatabase.UnlockType _unlockType;

	[Token(Token = "0x40000DF")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x818DB4", Offset = "0x818DB4")]
	private static UnityAction _003C_003Ef__mg_0024cache0;

	[Token(Token = "0x40000E0")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x818DC4", Offset = "0x818DC4")]
	private static Func<KeyValuePair<string, SlotDatabase.SlotData>, string> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x60000EC")]
	[Address(RVA = "0x98FD48", Offset = "0x98FD48", VA = "0x98FD48")]
	public ProgressionPathController()
	{
	}

	[Token(Token = "0x60000ED")]
	[Address(RVA = "0x98FDE0", Offset = "0x98FDE0", VA = "0x98FDE0")]
	public void LightProgressionLights(int currentLevel)
	{
	}

	[Token(Token = "0x60000EE")]
	[Address(RVA = "0x9902C4", Offset = "0x9902C4", VA = "0x9902C4")]
	private void PlaceProgressIcons()
	{
	}

	[Token(Token = "0x60000EF")]
	[Address(RVA = "0x990C28", Offset = "0x990C28", VA = "0x990C28")]
	public void UpdateFriendIcons(List<string> selectedIDs)
	{
	}

	[Token(Token = "0x60000F0")]
	[Address(RVA = "0x990F3C", Offset = "0x990F3C", VA = "0x990F3C")]
	private void RemoveFriendsIcons()
	{
	}

	[Token(Token = "0x60000F1")]
	[Address(RVA = "0x990848", Offset = "0x990848", VA = "0x990848")]
	private FriendIconComponent SpawnProgressIcon(int level, List<string> friends, bool isDoubleLevel, int highestLevel = 0)
	{
		return null;
	}

	[Token(Token = "0x60000F2")]
	[Address(RVA = "0x9910A8", Offset = "0x9910A8", VA = "0x9910A8")]
	private GameObject GetLevelIndicatorObject(int level)
	{
		return null;
	}

	[Token(Token = "0x60000F3")]
	[Address(RVA = "0x9912D4", Offset = "0x9912D4", VA = "0x9912D4")]
	public void OnLevelUp(int levelsGained)
	{
	}

	[Token(Token = "0x60000F4")]
	[Address(RVA = "0x99132C", Offset = "0x99132C", VA = "0x99132C")]
	public void ShowRateAppBadge(bool shouldShow)
	{
	}

	[Token(Token = "0x60000F5")]
	[Address(RVA = "0x9913E0", Offset = "0x9913E0", VA = "0x9913E0")]
	private void ShowRateAppPanel()
	{
	}

	[Token(Token = "0x60000F6")]
	[Address(RVA = "0x991514", Offset = "0x991514", VA = "0x991514")]
	public void HideRateAppBadge()
	{
	}

	[Token(Token = "0x60000F7")]
	[Address(RVA = "0x9915B4", Offset = "0x9915B4", VA = "0x9915B4")]
	private void Awake()
	{
	}

	[Token(Token = "0x60000F8")]
	[Address(RVA = "0x991C60", Offset = "0x991C60", VA = "0x991C60")]
	private void Start()
	{
	}

	[Token(Token = "0x60000F9")]
	[Address(RVA = "0x991C64", Offset = "0x991C64", VA = "0x991C64")]
	private void CheckFriends()
	{
	}

	[Token(Token = "0x60000FA")]
	[Address(RVA = "0x991E20", Offset = "0x991E20", VA = "0x991E20")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60000FB")]
	[Address(RVA = "0x9900C4", Offset = "0x9900C4", VA = "0x9900C4")]
	private void CheckUnlockedLevelRange()
	{
	}

	[Token(Token = "0x60000FC")]
	[Address(RVA = "0x992038", Offset = "0x992038", VA = "0x992038")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x818DD4", Offset = "0x818DD4")]
	private static string _003CCheckUnlockedLevelRange_003Em__0(KeyValuePair<string, SlotDatabase.SlotData> k)
	{
		return null;
	}
}
