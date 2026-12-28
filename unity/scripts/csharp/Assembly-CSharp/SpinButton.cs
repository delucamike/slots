using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20004B1")]
[Attribute(Name = "RequireComponent", RVA = "0x840580", Offset = "0x840580")]
public class SpinButton : MonoBehaviour
{
	[Token(Token = "0x4001CD2")]
	[FieldOffset(Offset = "0x18")]
	public Text FreeSpinsText;

	[Token(Token = "0x4001CD3")]
	[FieldOffset(Offset = "0x20")]
	public Text FreebiesSpinsText;

	[Token(Token = "0x4001CD4")]
	[FieldOffset(Offset = "0x28")]
	public string AutoSpinParamName;

	[Token(Token = "0x4001CD5")]
	[FieldOffset(Offset = "0x30")]
	public string FreeSpinParamName;

	[Token(Token = "0x4001CD6")]
	[FieldOffset(Offset = "0x38")]
	public string SpinPressedParamName;

	[Token(Token = "0x4001CD7")]
	[FieldOffset(Offset = "0x40")]
	public string FreebieSpinParamName;

	[Token(Token = "0x4001CD8")]
	[FieldOffset(Offset = "0x48")]
	private Animator _animator;

	[Token(Token = "0x4001CD9")]
	[FieldOffset(Offset = "0x50")]
	private int _spinPressedHash;

	[Token(Token = "0x4001CDA")]
	[FieldOffset(Offset = "0x54")]
	private bool _isAutospin;

	[Token(Token = "0x4001CDB")]
	[FieldOffset(Offset = "0x55")]
	private bool _isFreeSpin;

	[Token(Token = "0x4001CDC")]
	[FieldOffset(Offset = "0x56")]
	private bool _isFreebieSpin;

	[Token(Token = "0x6001D69")]
	[Address(RVA = "0xA93390", Offset = "0xA93390", VA = "0xA93390")]
	public SpinButton()
	{
	}

	[Token(Token = "0x6001D6A")]
	[Address(RVA = "0xA93418", Offset = "0xA93418", VA = "0xA93418")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001D6B")]
	[Address(RVA = "0xA934D8", Offset = "0xA934D8", VA = "0xA934D8")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6001D6C")]
	[Address(RVA = "0xA93590", Offset = "0xA93590", VA = "0xA93590")]
	public void SetAutospin(bool value)
	{
	}

	[Token(Token = "0x6001D6D")]
	[Address(RVA = "0xA93674", Offset = "0xA93674", VA = "0xA93674")]
	public void SetFreeSpinsRemaining(int remaining)
	{
	}

	[Token(Token = "0x6001D6E")]
	[Address(RVA = "0xA936CC", Offset = "0xA936CC", VA = "0xA936CC")]
	public void SetFreeSpinButtonText(string buttonText)
	{
	}

	[Token(Token = "0x6001D6F")]
	[Address(RVA = "0xA93708", Offset = "0xA93708", VA = "0xA93708")]
	public void SetFreebieSpinsRemaining(string remaining)
	{
	}

	[Token(Token = "0x6001D70")]
	[Address(RVA = "0xA937C0", Offset = "0xA937C0", VA = "0xA937C0")]
	public void SetFreeSpin(bool isFreeSpin)
	{
	}

	[Token(Token = "0x6001D71")]
	[Address(RVA = "0xA938EC", Offset = "0xA938EC", VA = "0xA938EC")]
	public bool IsFreeSpin()
	{
		return default;
	}

	[Token(Token = "0x6001D72")]
	[Address(RVA = "0xA938F4", Offset = "0xA938F4", VA = "0xA938F4")]
	public void SetFreebieSpin(bool value)
	{
	}

	[Token(Token = "0x6001D73")]
	[Address(RVA = "0xA939BC", Offset = "0xA939BC", VA = "0xA939BC")]
	public void SetSpin()
	{
	}

	[Token(Token = "0x6001D74")]
	[Address(RVA = "0xA93A34", Offset = "0xA93A34", VA = "0xA93A34")]
	public void SetInteractable(bool isInteractable)
	{
	}
}
