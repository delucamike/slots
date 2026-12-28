using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004D2")]
public class UnlockSlotNowController : MonoBehaviour
{
	[Token(Token = "0x4001D70")]
	[FieldOffset(Offset = "0x18")]
	[HideInInspector]
	public LobbySlotButton LobbySlotButton;

	[Token(Token = "0x4001D71")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private UILoyaltyTierController _loyaltyTierIcon;

	[Token(Token = "0x4001D72")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private GameObject _ellenPointsIcon;

	[Token(Token = "0x4001D73")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private float _delayBetweenTwoRequests;

	[Token(Token = "0x4001D74")]
	private const string _kSlotIDDeltaDNAParam = "slotID";

	[Token(Token = "0x4001D75")]
	[FieldOffset(Offset = "0x38")]
	private string _slotId;

	[Token(Token = "0x4001D76")]
	[FieldOffset(Offset = "0x40")]
	private float _delayBeforeClickingAgain;

	[Token(Token = "0x4001D77")]
	[FieldOffset(Offset = "0x48")]
	private long _ellenPointsRequired;

	[Token(Token = "0x6001E2D")]
	[Address(RVA = "0x8EA5BC", Offset = "0x8EA5BC", VA = "0x8EA5BC")]
	public UnlockSlotNowController()
	{
	}

	[Token(Token = "0x6001E2E")]
	[Address(RVA = "0x8EA5CC", Offset = "0x8EA5CC", VA = "0x8EA5CC")]
	private void Update()
	{
	}

	[Token(Token = "0x6001E2F")]
	[Address(RVA = "0x8EA610", Offset = "0x8EA610", VA = "0x8EA610")]
	public void Setup(string slotId, int loyaltyLevelUnlock, long ellenPointsUnlock = 0L)
	{
	}

	[Token(Token = "0x6001E30")]
	[Address(RVA = "0x8EA6E0", Offset = "0x8EA6E0", VA = "0x8EA6E0")]
	public void OnUnlockNowPressed()
	{
	}
}
