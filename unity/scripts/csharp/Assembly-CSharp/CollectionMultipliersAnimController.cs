using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x2000024")]
public class CollectionMultipliersAnimController : MonoBehaviour
{
	[Token(Token = "0x400009E")]
	[FieldOffset(Offset = "0x18")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x8187D0", Offset = "0x8187D0")]
	[SerializeField]
	private string _paramName;

	[Token(Token = "0x400009F")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Animator _containerAnimator;

	[Token(Token = "0x40000A0")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private int[] _maxCountPerLevel;

	[Token(Token = "0x40000A1")]
	[FieldOffset(Offset = "0x30")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x81883C", Offset = "0x81883C")]
	[SerializeField]
	private ReelSpaceVFXTarget _collectionMultiplierTarget;

	[Token(Token = "0x40000A2")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private BonusGame _bonusGame;

	[Token(Token = "0x40000A3")]
	[FieldOffset(Offset = "0x40")]
	[Attribute(Name = "SpaceAttribute", RVA = "0x818898", Offset = "0x818898")]
	public UnityEvent OnMultiplierCollect;

	[Token(Token = "0x1700001C")]
	private int CollectionTriggerCount
	{
		[Token(Token = "0x60000C4")]
		[Address(RVA = "0xA76108", Offset = "0xA76108", VA = "0xA76108")]
		get
		{
			return default;
		}
		[Token(Token = "0x60000C5")]
		[Address(RVA = "0xA761C4", Offset = "0xA761C4", VA = "0xA761C4")]
		set
		{
		}
	}

	[Token(Token = "0x60000C3")]
	[Address(RVA = "0xA76090", Offset = "0xA76090", VA = "0xA76090")]
	public CollectionMultipliersAnimController()
	{
	}

	[Token(Token = "0x60000C6")]
	[Address(RVA = "0xA76290", Offset = "0xA76290", VA = "0xA76290")]
	private void Start()
	{
	}

	[Token(Token = "0x60000C7")]
	[Address(RVA = "0xA76498", Offset = "0xA76498", VA = "0xA76498")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60000C8")]
	[Address(RVA = "0xA76408", Offset = "0xA76408", VA = "0xA76408")]
	private void UpdateTriggerCount()
	{
	}

	[Token(Token = "0x60000C9")]
	[Address(RVA = "0xA7667C", Offset = "0xA7667C", VA = "0xA7667C")]
	private void OnMultiplierCollected()
	{
	}

	[Token(Token = "0x60000CA")]
	[Address(RVA = "0xA76608", Offset = "0xA76608", VA = "0xA76608")]
	private void SetAnimInteger(int animValue)
	{
	}

	[Token(Token = "0x60000CB")]
	[Address(RVA = "0xA766C0", Offset = "0xA766C0", VA = "0xA766C0")]
	private void OnBonusStartHandler(BonusGame bonus)
	{
	}

	[Token(Token = "0x60000CC")]
	[Address(RVA = "0xA766C8", Offset = "0xA766C8", VA = "0xA766C8")]
	private void ResetValues()
	{
	}
}
