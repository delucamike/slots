using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Analytics;
using Il2CppDummyDll;
using UnityEngine.Purchasing;

namespace Bhvr;

[Token(Token = "0x20005E8")]
public class UnityIAPManager : ManagerSingleton<UnityIAPManager>
{
	[Token(Token = "0x20005E9")]
	public enum FailedDeliveryHandling
	{
		[Token(Token = "0x400221E")]
		Abort,
		[Token(Token = "0x400221F")]
		Continue
	}

	[Token(Token = "0x20005EA")]
	public enum ProductsLoadingResult
	{
		[Token(Token = "0x4002221")]
		AlreadyLoaded,
		[Token(Token = "0x4002222")]
		Failure,
		[Token(Token = "0x4002223")]
		Success
	}

	[Token(Token = "0x20005EB")]
	public enum ErrorDescription
	{
		[Token(Token = "0x4002225")]
		AlreadyInProgress,
		[Token(Token = "0x4002226")]
		ProductsNotLoaded,
		[Token(Token = "0x4002227")]
		NotAvailableForPurchase
	}

	[Token(Token = "0x20005EC")]
	public enum PurchaseResult
	{
		[Token(Token = "0x4002229")]
		Cancellation,
		[Token(Token = "0x400222A")]
		Failure,
		[Token(Token = "0x400222B")]
		Deferral,
		[Token(Token = "0x400222C")]
		UnsuccessfulDelivery,
		[Token(Token = "0x400222D")]
		SuccessfulDelivery
	}

	[Token(Token = "0x20005ED")]
	private class PurchaseManagerStoreListener : IStoreListener
	{
		[Token(Token = "0x400222E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private UnityIAPManager _manager;

		[Token(Token = "0x600223F")]
		[Address(RVA = "0x195FE38", Offset = "0x195FE38", VA = "0x195FE38")]
		public PurchaseManagerStoreListener(UnityIAPManager manager)
		{
		}

		[Token(Token = "0x6002240")]
		[Address(RVA = "0x19633C8", Offset = "0x19633C8", VA = "0x19633C8", Slot = "4")]
		public void OnInitializeFailed(InitializationFailureReason error)
		{
		}

		[Token(Token = "0x6002241")]
		[Address(RVA = "0x19633F0", Offset = "0x19633F0", VA = "0x19633F0", Slot = "7")]
		public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
		{
		}

		[Token(Token = "0x6002242")]
		[Address(RVA = "0x196343C", Offset = "0x196343C", VA = "0x196343C", Slot = "6")]
		public void OnPurchaseFailed(Product unityProduct, PurchaseFailureReason failureReason)
		{
		}

		[Token(Token = "0x6002243")]
		[Address(RVA = "0x196347C", Offset = "0x196347C", VA = "0x196347C", Slot = "5")]
		public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
		{
			return default;
		}
	}

	[Token(Token = "0x2000DC5")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x845124", Offset = "0x845124")]
	private sealed class _003CInitiateProductsLoadingCoroutine_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40044EE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal UnityIAPManager _0024this;

		[Token(Token = "0x40044EF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40044F0")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40044F1")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000D63")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005904")]
			[Address(RVA = "0x1962A28", Offset = "0x1962A28", VA = "0x1962A28", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D64")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005905")]
			[Address(RVA = "0x1962A30", Offset = "0x1962A30", VA = "0x1962A30", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005902")]
		[Address(RVA = "0x1960278", Offset = "0x1960278", VA = "0x1960278")]
		[DebuggerHidden]
		public _003CInitiateProductsLoadingCoroutine_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005903")]
		[Address(RVA = "0x196295C", Offset = "0x196295C", VA = "0x196295C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005906")]
		[Address(RVA = "0x1962A38", Offset = "0x1962A38", VA = "0x1962A38", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005907")]
		[Address(RVA = "0x1962A4C", Offset = "0x1962A4C", VA = "0x1962A4C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000DC6")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x845184", Offset = "0x845184")]
	private sealed class _003CAddAndRefreshProductsCoroutine_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40044F2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal UnityIAPManager _0024this;

		[Token(Token = "0x40044F3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40044F4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40044F5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000D65")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600590A")]
			[Address(RVA = "0x1962668", Offset = "0x1962668", VA = "0x1962668", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D66")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600590B")]
			[Address(RVA = "0x1962670", Offset = "0x1962670", VA = "0x1962670", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005908")]
		[Address(RVA = "0x19604E8", Offset = "0x19604E8", VA = "0x19604E8")]
		[DebuggerHidden]
		public _003CAddAndRefreshProductsCoroutine_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005909")]
		[Address(RVA = "0x196259C", Offset = "0x196259C", VA = "0x196259C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600590C")]
		[Address(RVA = "0x1962678", Offset = "0x1962678", VA = "0x1962678", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600590D")]
		[Address(RVA = "0x196268C", Offset = "0x196268C", VA = "0x196268C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000DC7")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8451E4", Offset = "0x8451E4")]
	private sealed class _003CUpdatePurchasingSafeCoroutine_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40044F6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal UnityIAPManager _0024this;

		[Token(Token = "0x40044F7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40044F8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40044F9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000D67")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005910")]
			[Address(RVA = "0x1963340", Offset = "0x1963340", VA = "0x1963340", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D68")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005911")]
			[Address(RVA = "0x1963348", Offset = "0x1963348", VA = "0x1963348", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600590E")]
		[Address(RVA = "0x19608CC", Offset = "0x19608CC", VA = "0x19608CC")]
		[DebuggerHidden]
		public _003CUpdatePurchasingSafeCoroutine_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x600590F")]
		[Address(RVA = "0x1963270", Offset = "0x1963270", VA = "0x1963270", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005912")]
		[Address(RVA = "0x1963350", Offset = "0x1963350", VA = "0x1963350", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005913")]
		[Address(RVA = "0x1963364", Offset = "0x1963364", VA = "0x1963364", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000DC9")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x845254", Offset = "0x845254")]
	private sealed class _003CInitiatePurchaseCoroutine_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000DCB")]
		private sealed class _003CInitiatePurchaseCoroutine_003Ec__AnonStorey6
		{
			[Token(Token = "0x4004509")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal Product unityProduct;

			[Token(Token = "0x400450A")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			internal _003CInitiatePurchaseCoroutine_003Ec__Iterator3 _003C_003Ef__ref_00243;

			[Token(Token = "0x6005922")]
			[Address(RVA = "0x1963058", Offset = "0x1963058", VA = "0x1963058")]
			public _003CInitiatePurchaseCoroutine_003Ec__AnonStorey6()
			{
			}

			[Token(Token = "0x6005923")]
			[Address(RVA = "0x19630E8", Offset = "0x19630E8", VA = "0x19630E8")]
			internal bool _003C_003Em__0()
			{
				return default;
			}

			[Token(Token = "0x6005924")]
			[Address(RVA = "0x1963124", Offset = "0x1963124", VA = "0x1963124")]
			internal bool _003C_003Em__1(IAPData.ProductInfo x)
			{
				return default;
			}
		}

		[Token(Token = "0x40044FB")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal Product unityProduct;

		[Token(Token = "0x40044FC")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal PurchaseBeginEvent _003CpurchaseBeginEvent_003E__0;

		[Token(Token = "0x40044FD")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal IAPData.ProductInfo _003CproductInfo_003E__0;

		[Token(Token = "0x40044FE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal UnityIAPManager _0024this;

		[Token(Token = "0x40044FF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4004500")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4004501")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x4004502")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		private _003CInitiatePurchaseCoroutine_003Ec__AnonStorey6 _0024locvar0;

		[Token(Token = "0x17000D69")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005918")]
			[Address(RVA = "0x1963060", Offset = "0x1963060", VA = "0x1963060", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D6A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005919")]
			[Address(RVA = "0x1963068", Offset = "0x1963068", VA = "0x1963068", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005916")]
		[Address(RVA = "0x196122C", Offset = "0x196122C", VA = "0x196122C")]
		[DebuggerHidden]
		public _003CInitiatePurchaseCoroutine_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6005917")]
		[Address(RVA = "0x1962AB0", Offset = "0x1962AB0", VA = "0x1962AB0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600591A")]
		[Address(RVA = "0x1963070", Offset = "0x1963070", VA = "0x1963070", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600591B")]
		[Address(RVA = "0x1963084", Offset = "0x1963084", VA = "0x1963084", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000DCA")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8452B4", Offset = "0x8452B4")]
	private sealed class _003CBypassProductValidation_003Ec__Iterator4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004503")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal string storeSpecificId;

		[Token(Token = "0x4004504")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal Product _003Cproduct_003E__0;

		[Token(Token = "0x4004505")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal UnityIAPManager _0024this;

		[Token(Token = "0x4004506")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4004507")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4004508")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000D6B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600591E")]
			[Address(RVA = "0x19628D4", Offset = "0x19628D4", VA = "0x19628D4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D6C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600591F")]
			[Address(RVA = "0x19628DC", Offset = "0x19628DC", VA = "0x19628DC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600591C")]
		[Address(RVA = "0x1961DD0", Offset = "0x1961DD0", VA = "0x1961DD0")]
		[DebuggerHidden]
		public _003CBypassProductValidation_003Ec__Iterator4()
		{
		}

		[Token(Token = "0x600591D")]
		[Address(RVA = "0x19626F0", Offset = "0x19626F0", VA = "0x19626F0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005920")]
		[Address(RVA = "0x19628E4", Offset = "0x19628E4", VA = "0x19628E4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005921")]
		[Address(RVA = "0x19628F8", Offset = "0x19628F8", VA = "0x19628F8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400220B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	public static Debug.ToggleLogStyle IAPLog;

	[Token(Token = "0x400220C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	private GameSpecificInAppPurchaseDelegate _gameSpecificDelegate;

	[Token(Token = "0x400220D")]
	private const float mkSafePurchaseDelay = 2f;

	[Token(Token = "0x400220E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84505C", Offset = "0x84505C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84505C", Offset = "0x84505C")]
	private Action<ProductsLoadingResult> m_OnProductsLoaded;

	[Token(Token = "0x400220F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x845098", Offset = "0x845098")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x845098", Offset = "0x845098")]
	private Action<string, DateTime> m_OnSubscriptionRefreshed;

	[Token(Token = "0x4002210")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	private ConfigurationBuilder _configurationBuilder;

	[Token(Token = "0x4002211")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	private PurchaseManagerStoreListener _listener;

	[Token(Token = "0x4002212")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	private bool _productsAreInitialized;

	[Token(Token = "0x4002213")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	private IStoreController _storeController;

	[Token(Token = "0x4002214")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	private IExtensionProvider _storeExtensionProvider;

	[Token(Token = "0x4002215")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	private bool _productsLoading;

	[Token(Token = "0x4002216")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	private Dictionary<string, object> _customValidationPerAnalyticsData;

	[Token(Token = "0x4002217")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
	private int _nbInitAttempt;

	[Token(Token = "0x4002218")]
	private const int _kNbMaxInitAttempt = 100;

	[Token(Token = "0x4002219")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
	private bool _isPurchasingSafe;

	[Token(Token = "0x400221A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
	private string _currentPurchaseProductId;

	[Token(Token = "0x400221B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
	private Action<PurchaseResult> _currentPurchaseCallback;

	[Token(Token = "0x400221C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
	private bool _isRestoring;

	[Token(Token = "0x17000302")]
	public GameSpecificInAppPurchaseDelegate GameSpecificDelegate
	{
		[Token(Token = "0x6002220")]
		[Address(RVA = "0x195F8B8", Offset = "0x195F8B8", VA = "0x195F8B8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000303")]
	public IExtensionProvider StoreExtensionProvider
	{
		[Token(Token = "0x6002225")]
		[Address(RVA = "0x195FC60", Offset = "0x195FC60", VA = "0x195FC60")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x140000DD")]
	public event Action<ProductsLoadingResult> OnProductsLoaded
	{
		[Token(Token = "0x6002221")]
		[Address(RVA = "0x195F8C0", Offset = "0x195F8C0", VA = "0x195F8C0")]
		add
		{
		}
		[Token(Token = "0x6002222")]
		[Address(RVA = "0x195F9A8", Offset = "0x195F9A8", VA = "0x195F9A8")]
		remove
		{
		}
	}

	[Token(Token = "0x140000DE")]
	public event Action<string, DateTime> OnSubscriptionRefreshed
	{
		[Token(Token = "0x6002223")]
		[Address(RVA = "0x195FA90", Offset = "0x195FA90", VA = "0x195FA90")]
		add
		{
		}
		[Token(Token = "0x6002224")]
		[Address(RVA = "0x195FB78", Offset = "0x195FB78", VA = "0x195FB78")]
		remove
		{
		}
	}

	[Token(Token = "0x600221F")]
	[Address(RVA = "0x195F820", Offset = "0x195F820", VA = "0x195F820")]
	public UnityIAPManager()
	{
	}

	[Token(Token = "0x6002226")]
	[Address(RVA = "0x195FC68", Offset = "0x195FC68", VA = "0x195FC68", Slot = "5")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6002227")]
	[Address(RVA = "0x195FE64", Offset = "0x195FE64", VA = "0x195FE64", Slot = "7")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6002228")]
	[Address(RVA = "0x1960028", Offset = "0x1960028", VA = "0x1960028")]
	public void LoadProducts()
	{
	}

	[Token(Token = "0x6002229")]
	[Address(RVA = "0x19601A0", Offset = "0x19601A0", VA = "0x19601A0")]
	[DebuggerHidden]
	private IEnumerator InitiateProductsLoadingCoroutine()
	{
		return null;
	}

	[Token(Token = "0x600222A")]
	[Address(RVA = "0x1960280", Offset = "0x1960280", VA = "0x1960280")]
	private void InitiateProductsLoading()
	{
	}

	[Token(Token = "0x600222B")]
	[Address(RVA = "0x196037C", Offset = "0x196037C", VA = "0x196037C")]
	private void OnInitialized(IStoreController controller, IExtensionProvider extensions)
	{
	}

	[Token(Token = "0x600222C")]
	[Address(RVA = "0x1960494", Offset = "0x1960494", VA = "0x1960494")]
	private void OnInitializeFailed(InitializationFailureReason error)
	{
	}

	[Token(Token = "0x600222D")]
	[Address(RVA = "0x196020C", Offset = "0x196020C", VA = "0x196020C")]
	[DebuggerHidden]
	private IEnumerator AddAndRefreshProductsCoroutine()
	{
		return null;
	}

	[Token(Token = "0x600222E")]
	[Address(RVA = "0x19604F0", Offset = "0x19604F0", VA = "0x19604F0")]
	private void AddAndRefreshProducts()
	{
	}

	[Token(Token = "0x600222F")]
	[Address(RVA = "0x1960834", Offset = "0x1960834", VA = "0x1960834")]
	private void OnProductRefreshed()
	{
	}

	[Token(Token = "0x6002230")]
	[Address(RVA = "0x19600F4", Offset = "0x19600F4", VA = "0x19600F4")]
	private void ConcludeProductsLoading(ProductsLoadingResult result)
	{
	}

	[Token(Token = "0x6002231")]
	[Address(RVA = "0x1960860", Offset = "0x1960860", VA = "0x1960860")]
	[DebuggerHidden]
	private IEnumerator UpdatePurchasingSafeCoroutine()
	{
		return null;
	}

	[Token(Token = "0x6002232")]
	[Address(RVA = "0x19608D4", Offset = "0x19608D4", VA = "0x19608D4")]
	public Product GetUnityProduct(string productStoreSpecificId)
	{
		return null;
	}

	[Token(Token = "0x6002233")]
	[Address(RVA = "0x19609BC", Offset = "0x19609BC", VA = "0x19609BC")]
	public void RestorePurchases([Optional] Action<bool> callback)
	{
	}

	[Token(Token = "0x6002234")]
	[Address(RVA = "0x1960A60", Offset = "0x1960A60", VA = "0x1960A60")]
	public void Purchase(string productId, [Optional] Action<PurchaseResult> callback)
	{
	}

	[Token(Token = "0x6002235")]
	[Address(RVA = "0x19611A0", Offset = "0x19611A0", VA = "0x19611A0")]
	[DebuggerHidden]
	private IEnumerator InitiatePurchaseCoroutine(Product unityProduct)
	{
		return null;
	}

	[Token(Token = "0x6002236")]
	[Address(RVA = "0x1961234", Offset = "0x1961234", VA = "0x1961234")]
	private PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
	{
		return default;
	}

	[Token(Token = "0x6002237")]
	[Address(RVA = "0x1961D44", Offset = "0x1961D44", VA = "0x1961D44")]
	[DebuggerHidden]
	private IEnumerator BypassProductValidation(string storeSpecificId)
	{
		return null;
	}

	[Token(Token = "0x6002238")]
	[Address(RVA = "0x1961DD8", Offset = "0x1961DD8", VA = "0x1961DD8")]
	private void OnPurchaseValidated(bool requestSent, object purchaseItem, RequestErrorCode err)
	{
	}

	[Token(Token = "0x6002239")]
	[Address(RVA = "0x196215C", Offset = "0x196215C", VA = "0x196215C")]
	private void OnRefreshSubscription(object purchaseItem, DateTime newExpirationDate)
	{
	}

	[Token(Token = "0x600223A")]
	[Address(RVA = "0x1962260", Offset = "0x1962260", VA = "0x1962260")]
	private void OnPurchaseInvalidated(bool success, object purchaseItem, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x600223B")]
	[Address(RVA = "0x19623D4", Offset = "0x19623D4", VA = "0x19623D4")]
	private void OnPurchaseFailed(Product unityProduct, PurchaseFailureReason failureReason)
	{
	}

	[Token(Token = "0x600223C")]
	[Address(RVA = "0x19610F0", Offset = "0x19610F0", VA = "0x19610F0")]
	private void ConcludePurchase(string productId, PurchaseResult result)
	{
	}

	[Token(Token = "0x600223D")]
	[Address(RVA = "0x19603AC", Offset = "0x19603AC", VA = "0x19603AC")]
	private void RegisterIAPList(bool LoadingSuccess = true)
	{
	}
}
