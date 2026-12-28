using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20004CC")]
[Attribute(Name = "RequireComponent", RVA = "0x8410C4", Offset = "0x8410C4")]
public class UILoyaltyTierController : MonoBehaviour
{
	[Token(Token = "0x4001D44")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private LoyaltySpritePerTierData _loyaltySpritePerTierData;

	[Token(Token = "0x4001D45")]
	[FieldOffset(Offset = "0x20")]
	[HideInInspector]
	public bool DisplayExplicitLoyaltyLevel;

	[Token(Token = "0x4001D46")]
	[FieldOffset(Offset = "0x24")]
	[HideInInspector]
	[SerializeField]
	private int _referenceLoyaltyLevel;

	[Token(Token = "0x4001D47")]
	[FieldOffset(Offset = "0x28")]
	private Image _tierImage;

	[Token(Token = "0x170002AC")]
	public LoyaltySpritePerTierData LoyaltySpritePerTierData
	{
		[Token(Token = "0x6001DFC")]
		[Address(RVA = "0x8DB780", Offset = "0x8DB780", VA = "0x8DB780")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001DFD")]
		[Address(RVA = "0x8DB788", Offset = "0x8DB788", VA = "0x8DB788")]
		set
		{
		}
	}

	[Token(Token = "0x170002AD")]
	public int ReferenceLoyaltyLevel
	{
		[Token(Token = "0x6001DFE")]
		[Address(RVA = "0x8DB790", Offset = "0x8DB790", VA = "0x8DB790")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001DFF")]
		[Address(RVA = "0x8DB798", Offset = "0x8DB798", VA = "0x8DB798")]
		set
		{
		}
	}

	[Token(Token = "0x170002AE")]
	private Image TierImage
	{
		[Token(Token = "0x6001E00")]
		[Address(RVA = "0x8DB87C", Offset = "0x8DB87C", VA = "0x8DB87C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001DFB")]
	[Address(RVA = "0x8DB778", Offset = "0x8DB778", VA = "0x8DB778")]
	public UILoyaltyTierController()
	{
	}

	[Token(Token = "0x6001E01")]
	[Address(RVA = "0x8DB91C", Offset = "0x8DB91C", VA = "0x8DB91C")]
	private void Start()
	{
	}

	[Token(Token = "0x6001E02")]
	[Address(RVA = "0x8DBB00", Offset = "0x8DBB00", VA = "0x8DBB00")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001E03")]
	[Address(RVA = "0x8DB9E4", Offset = "0x8DB9E4", VA = "0x8DB9E4")]
	private void UpdateForCurrentLevel(int tierDiff = 0)
	{
	}

	[Token(Token = "0x6001E04")]
	[Address(RVA = "0x8DB7A0", Offset = "0x8DB7A0", VA = "0x8DB7A0")]
	private void UpdateTierImage(int levelIndex)
	{
	}
}
