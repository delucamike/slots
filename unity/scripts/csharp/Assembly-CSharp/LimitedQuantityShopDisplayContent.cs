using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000380")]
public class LimitedQuantityShopDisplayContent : ShopDisplayContent
{
	[Token(Token = "0x2000CCA")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83634C", Offset = "0x83634C")]
	private sealed class _003CInitializeContent_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003FDA")]
		[FieldOffset(Offset = "0x10")]
		internal BackendManager.LimitedQuantityBackendManager _003ClimitedQtyOfferManager_003E__0;

		[Token(Token = "0x4003FDB")]
		[FieldOffset(Offset = "0x18")]
		internal int _003CquantityLeft_003E__0;

		[Token(Token = "0x4003FDC")]
		[FieldOffset(Offset = "0x20")]
		internal LimitedQuantityShopDisplayContent _0024this;

		[Token(Token = "0x4003FDD")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003FDE")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003FDF")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000BF9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005414")]
			[Address(RVA = "0x913FC8", Offset = "0x913FC8", VA = "0x913FC8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BFA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005415")]
			[Address(RVA = "0x913FD0", Offset = "0x913FD0", VA = "0x913FD0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005412")]
		[Address(RVA = "0x913784", Offset = "0x913784", VA = "0x913784")]
		[DebuggerHidden]
		public _003CInitializeContent_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005413")]
		[Address(RVA = "0x913D6C", Offset = "0x913D6C", VA = "0x913D6C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005416")]
		[Address(RVA = "0x913FD8", Offset = "0x913FD8", VA = "0x913FD8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005417")]
		[Address(RVA = "0x913FEC", Offset = "0x913FEC", VA = "0x913FEC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000CCB")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8363AC", Offset = "0x8363AC")]
	private sealed class _003CShowQuantityAnim_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003FE0")]
		[FieldOffset(Offset = "0x10")]
		internal int quantity;

		[Token(Token = "0x4003FE1")]
		[FieldOffset(Offset = "0x14")]
		internal int _003CdeltaQuantity_003E__0;

		[Token(Token = "0x4003FE2")]
		[FieldOffset(Offset = "0x18")]
		internal float _003Ctimer_003E__0;

		[Token(Token = "0x4003FE3")]
		[FieldOffset(Offset = "0x1C")]
		internal float _003CcounterAnimTime_003E__0;

		[Token(Token = "0x4003FE4")]
		[FieldOffset(Offset = "0x20")]
		internal int _003CquantityToShow_003E__1;

		[Token(Token = "0x4003FE5")]
		[FieldOffset(Offset = "0x28")]
		internal LimitedQuantityShopDisplayContent _0024this;

		[Token(Token = "0x4003FE6")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4003FE7")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4003FE8")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000BFB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600541A")]
			[Address(RVA = "0x914344", Offset = "0x914344", VA = "0x914344", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BFC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600541B")]
			[Address(RVA = "0x91434C", Offset = "0x91434C", VA = "0x91434C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005418")]
		[Address(RVA = "0x913D64", Offset = "0x913D64", VA = "0x913D64")]
		[DebuggerHidden]
		public _003CShowQuantityAnim_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005419")]
		[Address(RVA = "0x914050", Offset = "0x914050", VA = "0x914050", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600541C")]
		[Address(RVA = "0x914354", Offset = "0x914354", VA = "0x914354", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600541D")]
		[Address(RVA = "0x914368", Offset = "0x914368", VA = "0x914368", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x600541E")]
		[Address(RVA = "0x9143CC", Offset = "0x9143CC", VA = "0x9143CC")]
		internal bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x4001578")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	private GameObject _soldOutTag;

	[Token(Token = "0x4001579")]
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	private Text[] _quantityLeftTexts;

	[Token(Token = "0x400157A")]
	[FieldOffset(Offset = "0xF8")]
	[SerializeField]
	private GameObject _counterTag;

	[Token(Token = "0x400157B")]
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	private string _contentAnimIdleState;

	[Token(Token = "0x400157C")]
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	private float _maxAnimTime;

	[Token(Token = "0x400157D")]
	[FieldOffset(Offset = "0x110")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8362B4", Offset = "0x8362B4")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8362B4", Offset = "0x8362B4")]
	private Action m_OnPurchaseInitiated;

	[Token(Token = "0x400157E")]
	[FieldOffset(Offset = "0x118")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8362F0", Offset = "0x8362F0")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8362F0", Offset = "0x8362F0")]
	private Action<bool> m_OnPurchaseResponseReceived;

	[Token(Token = "0x400157F")]
	[FieldOffset(Offset = "0x120")]
	private Animator _contentAnimator;

	[Token(Token = "0x4001580")]
	private const int _kInactiveQuantity = 0;

	[Token(Token = "0x4001581")]
	[FieldOffset(Offset = "0x128")]
	private float _singleCounterAnimTime;

	[Token(Token = "0x4001582")]
	[FieldOffset(Offset = "0x130")]
	private string _itemId;

	[Token(Token = "0x4001583")]
	[FieldOffset(Offset = "0x138")]
	private int _currentQuantity;

	[Token(Token = "0x4001584")]
	[FieldOffset(Offset = "0x13C")]
	private bool _isRoutineRunning;

	[Token(Token = "0x140000A3")]
	public event Action OnPurchaseInitiated
	{
		[Token(Token = "0x600165A")]
		[Address(RVA = "0x91224C", Offset = "0x91224C", VA = "0x91224C")]
		add
		{
		}
		[Token(Token = "0x600165B")]
		[Address(RVA = "0x9128A4", Offset = "0x9128A4", VA = "0x9128A4")]
		remove
		{
		}
	}

	[Token(Token = "0x140000A4")]
	public event Action<bool> OnPurchaseResponseReceived
	{
		[Token(Token = "0x600165C")]
		[Address(RVA = "0x912160", Offset = "0x912160", VA = "0x912160")]
		add
		{
		}
		[Token(Token = "0x600165D")]
		[Address(RVA = "0x912990", Offset = "0x912990", VA = "0x912990")]
		remove
		{
		}
	}

	[Token(Token = "0x6001659")]
	[Address(RVA = "0x912AB4", Offset = "0x912AB4", VA = "0x912AB4")]
	public LimitedQuantityShopDisplayContent()
	{
	}

	[Token(Token = "0x600165E")]
	[Address(RVA = "0x912B14", Offset = "0x912B14", VA = "0x912B14")]
	private void Awake()
	{
	}

	[Token(Token = "0x600165F")]
	[Address(RVA = "0x912F78", Offset = "0x912F78", VA = "0x912F78", Slot = "4")]
	public override void Setup(ShopManager.ShopItemInfo info)
	{
	}

	[Token(Token = "0x6001660")]
	[Address(RVA = "0x912FB0", Offset = "0x912FB0", VA = "0x912FB0")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001661")]
	[Address(RVA = "0x91344C", Offset = "0x91344C", VA = "0x91344C")]
	private void InitiatePurchase()
	{
	}

	[Token(Token = "0x6001662")]
	[Address(RVA = "0x9134BC", Offset = "0x9134BC", VA = "0x9134BC")]
	private void PurchasedLimitedQuantityItem(string productId)
	{
	}

	[Token(Token = "0x6001663")]
	[Address(RVA = "0x9135EC", Offset = "0x9135EC", VA = "0x9135EC")]
	private void PurchaseFailed(string productId)
	{
	}

	[Token(Token = "0x6001664")]
	[Address(RVA = "0x9136B8", Offset = "0x9136B8", VA = "0x9136B8")]
	private void PurchaseCancelled(string productId)
	{
	}

	[Token(Token = "0x6001665")]
	[Address(RVA = "0x912F0C", Offset = "0x912F0C", VA = "0x912F0C")]
	[DebuggerHidden]
	private IEnumerator InitializeContent()
	{
		return null;
	}

	[Token(Token = "0x6001666")]
	[Address(RVA = "0x91378C", Offset = "0x91378C", VA = "0x91378C")]
	private void OnQuantityReceived(bool success)
	{
	}

	[Token(Token = "0x6001667")]
	[Address(RVA = "0x913A10", Offset = "0x913A10", VA = "0x913A10")]
	private void Fallback()
	{
	}

	[Token(Token = "0x6001668")]
	[Address(RVA = "0x913ADC", Offset = "0x913ADC", VA = "0x913ADC")]
	private void SetUpItem(int quantity)
	{
	}

	[Token(Token = "0x6001669")]
	[Address(RVA = "0x913CD8", Offset = "0x913CD8", VA = "0x913CD8")]
	[DebuggerHidden]
	private IEnumerator ShowQuantityAnim(int quantity)
	{
		return null;
	}

	[Token(Token = "0x600166A")]
	[Address(RVA = "0x913BA8", Offset = "0x913BA8", VA = "0x913BA8")]
	private void ShowQuantityLeft(int quantity)
	{
	}

	[Token(Token = "0x600166B")]
	[Address(RVA = "0x913A68", Offset = "0x913A68", VA = "0x913A68")]
	private void DisplaySoldOutTag()
	{
	}
}
