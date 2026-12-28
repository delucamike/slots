using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20003C3")]
public class MetaFeatureStatus : MonoBehaviour
{
	[Token(Token = "0x4001652")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private GameObject _increaseBetRoot;

	[Token(Token = "0x4001653")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private GameObject _activatedRoot;

	[Token(Token = "0x4001654")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Text _activatedText;

	[Token(Token = "0x4001655")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[ReadOnly]
	private string _betMessageTrigger;

	[Token(Token = "0x4001656")]
	[FieldOffset(Offset = "0x38")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x8370C0", Offset = "0x8370C0")]
	[SerializeField]
	[ReadOnly]
	private string _activatedLocalizationKey;

	[Token(Token = "0x4001657")]
	[FieldOffset(Offset = "0x40")]
	private bool _init;

	[Token(Token = "0x4001658")]
	[FieldOffset(Offset = "0x41")]
	private bool _isActivated;

	[Token(Token = "0x4001659")]
	[FieldOffset(Offset = "0x48")]
	private Animator _activatedTextAnimator;

	[Token(Token = "0x400165A")]
	[FieldOffset(Offset = "0x50")]
	private Animator _increaseBetTextAnimator;

	[Token(Token = "0x60017BE")]
	[Address(RVA = "0x18A5F64", Offset = "0x18A5F64", VA = "0x18A5F64")]
	public MetaFeatureStatus()
	{
	}

	[Token(Token = "0x60017BF")]
	[Address(RVA = "0x18A5FCC", Offset = "0x18A5FCC", VA = "0x18A5FCC")]
	private void Awake()
	{
	}

	[Token(Token = "0x60017C0")]
	[Address(RVA = "0x18A53F8", Offset = "0x18A53F8", VA = "0x18A53F8")]
	public void SetStatus(bool activate)
	{
	}

	[Token(Token = "0x60017C1")]
	[Address(RVA = "0x18A530C", Offset = "0x18A530C", VA = "0x18A530C")]
	public bool GetStatus()
	{
		return default;
	}

	[Token(Token = "0x60017C2")]
	[Address(RVA = "0x18A5FD0", Offset = "0x18A5FD0", VA = "0x18A5FD0")]
	private void LazyInitialize()
	{
	}
}
