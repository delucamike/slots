using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000385")]
public class ShopDisplayContent : MonoBehaviour
{
	[Token(Token = "0x2000CCC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8367C0", Offset = "0x8367C0")]
	private sealed class _003CTryLoadSprites_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003FE9")]
		[FieldOffset(Offset = "0x10")]
		internal string targetName;

		[Token(Token = "0x4003FEA")]
		[FieldOffset(Offset = "0x18")]
		internal int _003Ci_003E__1;

		[Token(Token = "0x4003FEB")]
		[FieldOffset(Offset = "0x20")]
		internal SoftReference.ResourceAsyncRequest _003Crequest_003E__2;

		[Token(Token = "0x4003FEC")]
		[FieldOffset(Offset = "0x28")]
		internal ShopDisplayContent _0024this;

		[Token(Token = "0x4003FED")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4003FEE")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4003FEF")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000BFD")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005421")]
			[Address(RVA = "0x982630", Offset = "0x982630", VA = "0x982630", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BFE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005422")]
			[Address(RVA = "0x982638", Offset = "0x982638", VA = "0x982638", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600541F")]
		[Address(RVA = "0x981CA0", Offset = "0x981CA0", VA = "0x981CA0")]
		[DebuggerHidden]
		public _003CTryLoadSprites_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005420")]
		[Address(RVA = "0x98200C", Offset = "0x98200C", VA = "0x98200C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005423")]
		[Address(RVA = "0x982640", Offset = "0x982640", VA = "0x982640", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005424")]
		[Address(RVA = "0x982654", Offset = "0x982654", VA = "0x982654", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400159A")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	protected Text _priceText;

	[Token(Token = "0x400159B")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	protected GameObject _strikethroughGroup;

	[Token(Token = "0x400159C")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	protected Text _originalPriceStrikethroughText;

	[Token(Token = "0x400159D")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	protected Button _buyButton;

	[Token(Token = "0x400159E")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private Text _baseCreditsText;

	[Token(Token = "0x400159F")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private Text _finalCreditsText;

	[Token(Token = "0x40015A0")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private Text _descriptionText;

	[Token(Token = "0x40015A1")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private Text _tagFirstLine;

	[Token(Token = "0x40015A2")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private Text _tagSecondLine;

	[Token(Token = "0x40015A3")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private GameObject _tagBox;

	[Token(Token = "0x40015A4")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private Image _tagBackground;

	[Token(Token = "0x40015A5")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private Text _discountText;

	[Token(Token = "0x40015A6")]
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	private GameObject _discountBox;

	[Token(Token = "0x40015A7")]
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	private Text _discountStrikethroughText;

	[Token(Token = "0x40015A8")]
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	private GameObject _discountStrikethroughBox;

	[Token(Token = "0x40015A9")]
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	private GameObject _loyaltyBox;

	[Token(Token = "0x40015AA")]
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	private Image _icon;

	[Token(Token = "0x40015AB")]
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	private GameObject[] _subscriberOnlyTags;

	[Token(Token = "0x40015AC")]
	[FieldOffset(Offset = "0xA8")]
	[AttributeAttribute(Name = "SpaceAttribute", RVA = "0x836690", Offset = "0x836690")]
	[SerializeField]
	private Text _loyaltyPointsText;

	[Token(Token = "0x40015AD")]
	[FieldOffset(Offset = "0xB0")]
	[SerializeField]
	[ReadOnly]
	private string _saleCreditsLocalizationKey;

	[Token(Token = "0x40015AE")]
	[FieldOffset(Offset = "0xB8")]
	[SerializeField]
	[ReadOnly]
	private string _tagFirstLineLocalizationKey;

	[Token(Token = "0x40015AF")]
	[FieldOffset(Offset = "0xC0")]
	[SerializeField]
	[ReadOnly]
	private string _tagSecondLineLocalizationKey;

	[Token(Token = "0x40015B0")]
	[FieldOffset(Offset = "0xC8")]
	[AttributeAttribute(Name = "SpaceAttribute", RVA = "0x836774", Offset = "0x836774")]
	[SerializeField]
	private Image _ellenPointsPurchaseConfirmationImage;

	[Token(Token = "0x40015B1")]
	private const string _kLoadingTitle = "Loading_title";

	[Token(Token = "0x40015B2")]
	private const string _kLayerName = "TopLayerDisplay";

	[Token(Token = "0x40015B3")]
	[FieldOffset(Offset = "0xD0")]
	private string _productId;

	[Token(Token = "0x40015B4")]
	[FieldOffset(Offset = "0xD8")]
	private Color _initialTextColor;

	[Token(Token = "0x1700024E")]
	public string ProductId
	{
		[Token(Token = "0x6001679")]
		[Address(RVA = "0x980C7C", Offset = "0x980C7C", VA = "0x980C7C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001678")]
	[Address(RVA = "0x980C04", Offset = "0x980C04", VA = "0x980C04")]
	public ShopDisplayContent()
	{
	}

	[Token(Token = "0x600167A")]
	[Address(RVA = "0x980C84", Offset = "0x980C84", VA = "0x980C84", Slot = "4")]
	public virtual void Setup(ShopManager.ShopItemInfo info)
	{
	}

	[Token(Token = "0x600167B")]
	[Address(RVA = "0x981B90", Offset = "0x981B90", VA = "0x981B90")]
	[DebuggerHidden]
	private IEnumerator TryLoadSprites(string targetName)
	{
		return null;
	}

	[Token(Token = "0x600167C")]
	[Address(RVA = "0x981CA8", Offset = "0x981CA8", VA = "0x981CA8")]
	public void SetPriceText(string text)
	{
	}

	[Token(Token = "0x600167D")]
	[Address(RVA = "0x9816D4", Offset = "0x9816D4", VA = "0x9816D4")]
	public void SetLoyaltyText(string text)
	{
	}

	[Token(Token = "0x600167E")]
	[Address(RVA = "0x98178C", Offset = "0x98178C", VA = "0x98178C")]
	public void AddTag(string tag, Color tagColor)
	{
	}

	[Token(Token = "0x600167F")]
	[Address(RVA = "0x981C1C", Offset = "0x981C1C", VA = "0x981C1C")]
	private void SetupSubscribersOnly(bool activate)
	{
	}

	[Token(Token = "0x6001680")]
	[Address(RVA = "0x981CE4", Offset = "0x981CE4", VA = "0x981CE4")]
	public void ShowLoadingVisual(bool shouldShow, bool isMainItem)
	{
	}
}
