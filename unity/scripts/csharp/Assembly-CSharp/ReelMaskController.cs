using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002D5")]
public class ReelMaskController : MonoBehaviour
{
	[Token(Token = "0x40010F9")]
	[FieldOffset(Offset = "0x18")]
	public int HideFrameDelay;

	[Token(Token = "0x40010FA")]
	[FieldOffset(Offset = "0x1C")]
	public float DefaultOpacity;

	[Token(Token = "0x40010FB")]
	[FieldOffset(Offset = "0x20")]
	private SpriteRenderer[] _screens;

	[Token(Token = "0x40010FC")]
	[FieldOffset(Offset = "0x28")]
	private bool _requireHide;

	[Token(Token = "0x40010FD")]
	[FieldOffset(Offset = "0x2C")]
	private int _hideTimer;

	[Token(Token = "0x60011B3")]
	[Address(RVA = "0xA1846C", Offset = "0xA1846C", VA = "0xA1846C")]
	public ReelMaskController()
	{
	}

	[Token(Token = "0x60011B4")]
	[Address(RVA = "0xA18480", Offset = "0xA18480", VA = "0xA18480")]
	private void Start()
	{
	}

	[Token(Token = "0x60011B5")]
	[Address(RVA = "0xA184E0", Offset = "0xA184E0", VA = "0xA184E0")]
	public void ShowAllMasks()
	{
	}

	[Token(Token = "0x60011B6")]
	[Address(RVA = "0xA184E8", Offset = "0xA184E8", VA = "0xA184E8")]
	public void ShowAllMasks(float opacity)
	{
	}

	[Token(Token = "0x60011B7")]
	[Address(RVA = "0xA186AC", Offset = "0xA186AC", VA = "0xA186AC")]
	private void Update()
	{
	}

	[Token(Token = "0x60011B8")]
	[Address(RVA = "0xA18770", Offset = "0xA18770", VA = "0xA18770")]
	public void HideAllMasks()
	{
	}

	[Token(Token = "0x60011B9")]
	[Address(RVA = "0xA18780", Offset = "0xA18780", VA = "0xA18780")]
	public void ShowColumn(uint index)
	{
	}

	[Token(Token = "0x60011BA")]
	[Address(RVA = "0xA18554", Offset = "0xA18554", VA = "0xA18554")]
	public void ShowColumn(uint index, float opacity)
	{
	}
}
