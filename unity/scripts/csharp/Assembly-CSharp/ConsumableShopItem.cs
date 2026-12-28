using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200037F")]
public class ConsumableShopItem : ShopItem
{
	[Token(Token = "0x2000CC9")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x836204", Offset = "0x836204")]
	private sealed class _003CWaitAndDeleteToolTip_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003FD4")]
		[FieldOffset(Offset = "0x10")]
		internal Animator _003Canimator_003E__0;

		[Token(Token = "0x4003FD5")]
		[FieldOffset(Offset = "0x18")]
		internal string AnimStateName;

		[Token(Token = "0x4003FD6")]
		[FieldOffset(Offset = "0x20")]
		internal ConsumableShopItem _0024this;

		[Token(Token = "0x4003FD7")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003FD8")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003FD9")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000BF7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600540E")]
			[Address(RVA = "0x94DDF0", Offset = "0x94DDF0", VA = "0x94DDF0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BF8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600540F")]
			[Address(RVA = "0x94DDF8", Offset = "0x94DDF8", VA = "0x94DDF8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600540C")]
		[Address(RVA = "0x94DC98", Offset = "0x94DC98", VA = "0x94DC98")]
		[DebuggerHidden]
		public _003CWaitAndDeleteToolTip_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600540D")]
		[Address(RVA = "0x94DCA0", Offset = "0x94DCA0", VA = "0x94DCA0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005410")]
		[Address(RVA = "0x94DE00", Offset = "0x94DE00", VA = "0x94DE00", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005411")]
		[Address(RVA = "0x94DE14", Offset = "0x94DE14", VA = "0x94DE14", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400156B")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private CreditsUpdateVfxData _creditsVfxData;

	[Token(Token = "0x400156C")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private GameObject _freeFooter;

	[Token(Token = "0x400156D")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private GameObject _paidFooter;

	[Token(Token = "0x400156E")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private GameObject _ellenPointsToolTip;

	[Token(Token = "0x400156F")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private GameObject _purchaseConfirmationObject;

	[Token(Token = "0x4001570")]
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	private Text _freeText;

	[Token(Token = "0x4001571")]
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	private Button[] _purchaseButtons;

	[Token(Token = "0x4001572")]
	[FieldOffset(Offset = "0x88")]
	private string _productId;

	[Token(Token = "0x4001573")]
	private const string _kFreeLocalization = "btn_free";

	[Token(Token = "0x4001574")]
	private const string _kCollectedLocalization = "btn_free_collected";

	[Token(Token = "0x4001575")]
	[FieldOffset(Offset = "0x90")]
	private string _openTrigger;

	[Token(Token = "0x4001576")]
	private const string _kCloseStateName = "Close";

	[Token(Token = "0x1700024C")]
	[field: Token(Token = "0x4001577")]
	[field: FieldOffset(Offset = "0x98")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x836198", Offset = "0x836198")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x836198", Offset = "0x836198")]
	public IAPData.ProductInfo ProductInfo
	{
		[Token(Token = "0x600164F")]
		[Address(RVA = "0x94C810", Offset = "0x94C810", VA = "0x94C810")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8361D4", Offset = "0x8361D4")]
		private get
		{
			return null;
		}
		[Token(Token = "0x6001650")]
		[Address(RVA = "0x94C818", Offset = "0x94C818", VA = "0x94C818")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8361E4", Offset = "0x8361E4")]
		set
		{
		}
	}

	[Token(Token = "0x600164E")]
	[Address(RVA = "0x94C7B8", Offset = "0x94C7B8", VA = "0x94C7B8")]
	public ConsumableShopItem()
	{
	}

	[Token(Token = "0x6001651")]
	[Address(RVA = "0x94C820", Offset = "0x94C820", VA = "0x94C820", Slot = "4")]
	public override void Setup(ShopManager.ShopItemInfo info)
	{
	}

	[Token(Token = "0x6001652")]
	[Address(RVA = "0x94D244", Offset = "0x94D244", VA = "0x94D244")]
	public void PlayCreditsVFX(string productId)
	{
	}

	[Token(Token = "0x6001653")]
	[Address(RVA = "0x94D320", Offset = "0x94D320", VA = "0x94D320")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001654")]
	[Address(RVA = "0x94D5CC", Offset = "0x94D5CC", VA = "0x94D5CC")]
	public void CheckEnoughPointsAndPurchase()
	{
	}

	[Token(Token = "0x6001655")]
	[Address(RVA = "0x94D930", Offset = "0x94D930", VA = "0x94D930")]
	public void CollectFreePack()
	{
	}

	[Token(Token = "0x6001656")]
	[Address(RVA = "0x94D118", Offset = "0x94D118", VA = "0x94D118")]
	private void DisableFreePack()
	{
	}

	[Token(Token = "0x6001657")]
	[Address(RVA = "0x94DBAC", Offset = "0x94DBAC", VA = "0x94DBAC")]
	public void CloseToolTip()
	{
	}

	[Token(Token = "0x6001658")]
	[Address(RVA = "0x94DC0C", Offset = "0x94DC0C", VA = "0x94DC0C")]
	[DebuggerHidden]
	private IEnumerator WaitAndDeleteToolTip(string AnimStateName)
	{
		return null;
	}
}
