using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200037D")]
public class BundleShopItem : MonoBehaviour
{
	[Token(Token = "0x200037E")]
	public enum Tag
	{
		[Token(Token = "0x4001568")]
		Credits,
		[Token(Token = "0x4001569")]
		Freebies,
		[Token(Token = "0x400156A")]
		EventEffect
	}

	[Token(Token = "0x4001561")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Image _icon;

	[Token(Token = "0x4001562")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Text _description;

	[Token(Token = "0x4001563")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Text _secondaryDescription;

	[Token(Token = "0x4001564")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Text _loyaltyPoints;

	[Token(Token = "0x4001565")]
	[FieldOffset(Offset = "0x38")]
	public List<Tag> Tags;

	[Token(Token = "0x4001566")]
	[FieldOffset(Offset = "0x40")]
	[HideInInspector]
	public bool SetupDone;

	[Token(Token = "0x600164A")]
	[Address(RVA = "0xA5E8A0", Offset = "0xA5E8A0", VA = "0xA5E8A0")]
	public BundleShopItem()
	{
	}

	[Token(Token = "0x600164B")]
	[Address(RVA = "0xA5E8A8", Offset = "0xA5E8A8", VA = "0xA5E8A8")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x600164C")]
	[Address(RVA = "0xA5D354", Offset = "0xA5D354", VA = "0xA5D354")]
	public void Setup(Sprite icon, string description, string secondaryDescription = "")
	{
	}

	[Token(Token = "0x600164D")]
	[Address(RVA = "0xA5D4F4", Offset = "0xA5D4F4", VA = "0xA5D4F4")]
	public void SetLoyaltyPoints(long loyaltyPoints)
	{
	}
}
