using System.Collections.Generic;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

[Token(Token = "0x2000548")]
public class SymbolsSectionLine : MonoBehaviour
{
	[Token(Token = "0x4001EEC")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private CommonSectionAttributesItem _referenceItem;

	[Token(Token = "0x4001EED")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private bool _isTall;

	[Token(Token = "0x4001EEE")]
	[FieldOffset(Offset = "0x28")]
	private List<CommonSectionAttributesItem> _symbolPool;

	[Token(Token = "0x170002DA")]
	public bool IsTall
	{
		[Token(Token = "0x6001FF0")]
		[Address(RVA = "0xA4E578", Offset = "0xA4E578", VA = "0xA4E578")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170002DB")]
	private List<CommonSectionAttributesItem> SymbolPool
	{
		[Token(Token = "0x6001FF1")]
		[Address(RVA = "0xA4E580", Offset = "0xA4E580", VA = "0xA4E580")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001FEF")]
	[Address(RVA = "0xA4E570", Offset = "0xA4E570", VA = "0xA4E570")]
	public SymbolsSectionLine()
	{
	}

	[Token(Token = "0x6001FF2")]
	[Address(RVA = "0xA4E5F4", Offset = "0xA4E5F4", VA = "0xA4E5F4")]
	public void CreateSymbolItem(SlotPaytableUtility.PaytableSectionData.CommonSectionAttributes data, TMP_SpriteAsset tmpSpriteAsset)
	{
	}

	[Token(Token = "0x6001FF3")]
	[Address(RVA = "0xA4E63C", Offset = "0xA4E63C", VA = "0xA4E63C")]
	private CommonSectionAttributesItem UnpoolSymbol()
	{
		return null;
	}

	[Token(Token = "0x6001FF4")]
	[Address(RVA = "0xA4E8CC", Offset = "0xA4E8CC", VA = "0xA4E8CC")]
	private void PoolSymbol(CommonSectionAttributesItem symbol)
	{
	}

	[Token(Token = "0x6001FF5")]
	[Address(RVA = "0xA4E914", Offset = "0xA4E914", VA = "0xA4E914")]
	public void HandlePoolRequest()
	{
	}
}
