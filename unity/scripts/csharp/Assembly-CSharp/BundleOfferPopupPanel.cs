using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000412")]
public class BundleOfferPopupPanel : BaseShopPanel
{
	[Serializable]
	[Token(Token = "0x2000413")]
	public struct LocalizationPerTag
	{
		[Token(Token = "0x4001845")]
		[FieldOffset(Offset = "0x0")]
		public BundleShopItem.Tag Tag;

		[Token(Token = "0x4001846")]
		[FieldOffset(Offset = "0x8")]
		public string LocalizationKey;
	}

	[Token(Token = "0x2000CFA")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x839A64", Offset = "0x839A64")]
	private sealed class _003CWaitAndDeletePanel_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40040C3")]
		[FieldOffset(Offset = "0x10")]
		internal BundleOfferPopupPanel _0024this;

		[Token(Token = "0x40040C4")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40040C5")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40040C6")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000C37")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60054F6")]
			[Address(RVA = "0xA5E790", Offset = "0xA5E790", VA = "0xA5E790", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C38")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60054F7")]
			[Address(RVA = "0xA5E798", Offset = "0xA5E798", VA = "0xA5E798", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60054F4")]
		[Address(RVA = "0xA5BCB4", Offset = "0xA5BCB4", VA = "0xA5BCB4")]
		[DebuggerHidden]
		public _003CWaitAndDeletePanel_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60054F5")]
		[Address(RVA = "0xA5E628", Offset = "0xA5E628", VA = "0xA5E628", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60054F8")]
		[Address(RVA = "0xA5E7A0", Offset = "0xA5E7A0", VA = "0xA5E7A0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60054F9")]
		[Address(RVA = "0xA5E7B4", Offset = "0xA5E7B4", VA = "0xA5E7B4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000CFC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x839AD4", Offset = "0x839AD4")]
	private sealed class _003CCreateBundleItems_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40040C8")]
		[FieldOffset(Offset = "0x10")]
		internal List<BundleShopItem>.Enumerator _0024locvar0;

		[Token(Token = "0x40040C9")]
		[FieldOffset(Offset = "0x28")]
		internal RewardsData.RewardDefinition _003Creward_003E__0;

		[Token(Token = "0x40040CA")]
		[FieldOffset(Offset = "0x30")]
		internal SpecialEventsData _003CeventsData_003E__0;

		[Token(Token = "0x40040CB")]
		[FieldOffset(Offset = "0x38")]
		internal PopupData _003CpopupsData_003E__0;

		[Token(Token = "0x40040CC")]
		[FieldOffset(Offset = "0x40")]
		internal string[] _0024locvar1;

		[Token(Token = "0x40040CD")]
		[FieldOffset(Offset = "0x48")]
		internal int _0024locvar2;

		[Token(Token = "0x40040CE")]
		[FieldOffset(Offset = "0x50")]
		internal string _003CeventId_003E__1;

		[Token(Token = "0x40040CF")]
		[FieldOffset(Offset = "0x58")]
		internal SpecialEventsData.SpecialEventDefinition _003CeventDef_003E__2;

		[Token(Token = "0x40040D0")]
		[FieldOffset(Offset = "0x60")]
		internal PopupData.PopupDefinition _003CpopupDef_003E__3;

		[Token(Token = "0x40040D1")]
		[FieldOffset(Offset = "0xA0")]
		internal BundleOfferPopupPanel _0024this;

		[Token(Token = "0x40040D2")]
		[FieldOffset(Offset = "0xA8")]
		internal object _0024current;

		[Token(Token = "0x40040D3")]
		[FieldOffset(Offset = "0xB0")]
		internal bool _0024disposing;

		[Token(Token = "0x40040D4")]
		[FieldOffset(Offset = "0xB4")]
		internal int _0024PC;

		[Token(Token = "0x17000C39")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60054FE")]
			[Address(RVA = "0xA5CB64", Offset = "0xA5CB64", VA = "0xA5CB64", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C3A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60054FF")]
			[Address(RVA = "0xA5CB6C", Offset = "0xA5CB6C", VA = "0xA5CB6C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60054FC")]
		[Address(RVA = "0xA5C2E8", Offset = "0xA5C2E8", VA = "0xA5C2E8")]
		[DebuggerHidden]
		public _003CCreateBundleItems_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60054FD")]
		[Address(RVA = "0xA5C69C", Offset = "0xA5C69C", VA = "0xA5C69C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005500")]
		[Address(RVA = "0xA5CB74", Offset = "0xA5CB74", VA = "0xA5CB74", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005501")]
		[Address(RVA = "0xA5CB88", Offset = "0xA5CB88", VA = "0xA5CB88", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000CFD")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x839B34", Offset = "0x839B34")]
	private sealed class _003CCreateCreditsBundleItem_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40040D5")]
		[FieldOffset(Offset = "0x10")]
		internal BundleShopItem _003Citem_003E__0;

		[Token(Token = "0x40040D6")]
		[FieldOffset(Offset = "0x18")]
		internal Sprite _003Cicon_003E__0;

		[Token(Token = "0x40040D7")]
		[FieldOffset(Offset = "0x20")]
		internal int _003Ci_003E__1;

		[Token(Token = "0x40040D8")]
		[FieldOffset(Offset = "0x28")]
		internal IAPData.ProductInfo productInfo;

		[Token(Token = "0x40040D9")]
		[FieldOffset(Offset = "0x30")]
		internal SoftReference.ResourceAsyncRequest _003Crequest_003E__2;

		[Token(Token = "0x40040DA")]
		[FieldOffset(Offset = "0x38")]
		internal float _003Cdiscount_003E__0;

		[Token(Token = "0x40040DB")]
		[FieldOffset(Offset = "0x40")]
		internal string _003CdiscountText_003E__0;

		[Token(Token = "0x40040DC")]
		[FieldOffset(Offset = "0x48")]
		internal long baseCredits;

		[Token(Token = "0x40040DD")]
		[FieldOffset(Offset = "0x50")]
		internal long loyaltyPoints;

		[Token(Token = "0x40040DE")]
		[FieldOffset(Offset = "0x58")]
		internal BundleOfferPopupPanel _0024this;

		[Token(Token = "0x40040DF")]
		[FieldOffset(Offset = "0x60")]
		internal object _0024current;

		[Token(Token = "0x40040E0")]
		[FieldOffset(Offset = "0x68")]
		internal bool _0024disposing;

		[Token(Token = "0x40040E1")]
		[FieldOffset(Offset = "0x6C")]
		internal int _0024PC;

		[Token(Token = "0x40040E2")]
		[FieldOffset(Offset = "0x0")]
		private static Predicate<BundleShopItem> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x17000C3B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005504")]
			[Address(RVA = "0xA5D604", Offset = "0xA5D604", VA = "0xA5D604", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C3C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005505")]
			[Address(RVA = "0xA5D60C", Offset = "0xA5D60C", VA = "0xA5D60C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005502")]
		[Address(RVA = "0xA5C3A8", Offset = "0xA5C3A8", VA = "0xA5C3A8")]
		[DebuggerHidden]
		public _003CCreateCreditsBundleItem_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6005503")]
		[Address(RVA = "0xA5CBEC", Offset = "0xA5CBEC", VA = "0xA5CBEC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005506")]
		[Address(RVA = "0xA5D614", Offset = "0xA5D614", VA = "0xA5D614", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005507")]
		[Address(RVA = "0xA5D628", Offset = "0xA5D628", VA = "0xA5D628", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005508")]
		[Address(RVA = "0xA5D68C", Offset = "0xA5D68C", VA = "0xA5D68C")]
		private static bool _003C_003Em__0(BundleShopItem i)
		{
			return default;
		}
	}

	[Token(Token = "0x2000CFE")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x839B94", Offset = "0x839B94")]
	private sealed class _003CCreateFreebiesBundleItem_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40040E3")]
		[FieldOffset(Offset = "0x10")]
		internal BundleShopItem _003Citem_003E__0;

		[Token(Token = "0x40040E4")]
		[FieldOffset(Offset = "0x18")]
		internal FreebiesPackData _003CfreebiesData_003E__0;

		[Token(Token = "0x40040E5")]
		[FieldOffset(Offset = "0x20")]
		internal string freebiesPackId;

		[Token(Token = "0x40040E6")]
		[FieldOffset(Offset = "0x28")]
		internal string _003Clocation_003E__0;

		[Token(Token = "0x40040E7")]
		[FieldOffset(Offset = "0x30")]
		internal SoftReference _003CslotIconRef_003E__0;

		[Token(Token = "0x40040E8")]
		[FieldOffset(Offset = "0x38")]
		internal SoftReference.ResourceAsyncRequest _003Crequest_003E__0;

		[Token(Token = "0x40040E9")]
		[FieldOffset(Offset = "0x40")]
		internal Sprite _003CslotIcon_003E__0;

		[Token(Token = "0x40040EA")]
		[FieldOffset(Offset = "0x48")]
		internal LocalizationPerTag? _003ClocalizationFreebies_003E__0;

		[Token(Token = "0x40040EB")]
		[FieldOffset(Offset = "0x60")]
		internal int _003CnbSpins_003E__0;

		[Token(Token = "0x40040EC")]
		[FieldOffset(Offset = "0x68")]
		internal BetTables _003CbetsData_003E__0;

		[Token(Token = "0x40040ED")]
		[FieldOffset(Offset = "0x70")]
		internal long _003CbetFreebies_003E__0;

		[Token(Token = "0x40040EE")]
		[FieldOffset(Offset = "0x78")]
		internal string _003Cdesc_003E__0;

		[Token(Token = "0x40040EF")]
		[FieldOffset(Offset = "0x80")]
		internal BundleOfferPopupPanel _0024this;

		[Token(Token = "0x40040F0")]
		[FieldOffset(Offset = "0x88")]
		internal object _0024current;

		[Token(Token = "0x40040F1")]
		[FieldOffset(Offset = "0x90")]
		internal bool _0024disposing;

		[Token(Token = "0x40040F2")]
		[FieldOffset(Offset = "0x94")]
		internal int _0024PC;

		[Token(Token = "0x40040F3")]
		[FieldOffset(Offset = "0x0")]
		private static Predicate<BundleShopItem> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x40040F4")]
		[FieldOffset(Offset = "0x8")]
		private static Predicate<LocalizationPerTag> _003C_003Ef__am_0024cache1;

		[Token(Token = "0x17000C3D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600550B")]
			[Address(RVA = "0xA5E488", Offset = "0xA5E488", VA = "0xA5E488", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C3E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600550C")]
			[Address(RVA = "0xA5E490", Offset = "0xA5E490", VA = "0xA5E490", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005509")]
		[Address(RVA = "0xA5C43C", Offset = "0xA5C43C", VA = "0xA5C43C")]
		[DebuggerHidden]
		public _003CCreateFreebiesBundleItem_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x600550A")]
		[Address(RVA = "0xA5DDB0", Offset = "0xA5DDB0", VA = "0xA5DDB0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600550D")]
		[Address(RVA = "0xA5E498", Offset = "0xA5E498", VA = "0xA5E498", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600550E")]
		[Address(RVA = "0xA5E4AC", Offset = "0xA5E4AC", VA = "0xA5E4AC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x600550F")]
		[Address(RVA = "0xA5E510", Offset = "0xA5E510", VA = "0xA5E510")]
		private static bool _003C_003Em__0(BundleShopItem i)
		{
			return default;
		}

		[Token(Token = "0x6005510")]
		[Address(RVA = "0xA5E590", Offset = "0xA5E590", VA = "0xA5E590")]
		private static bool _003C_003Em__1(LocalizationPerTag l)
		{
			return default;
		}
	}

	[Token(Token = "0x2000CFF")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x839BF4", Offset = "0x839BF4")]
	private sealed class _003CCreateEventEffectBundleItem_003Ec__Iterator4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000D00")]
		private sealed class _003CCreateEventEffectBundleItem_003Ec__AnonStorey6
		{
			[Token(Token = "0x4004103")]
			[FieldOffset(Offset = "0x10")]
			internal PopupData.PopupDefinition popupDef;

			[Token(Token = "0x4004104")]
			[FieldOffset(Offset = "0x50")]
			internal _003CCreateEventEffectBundleItem_003Ec__Iterator4 _003C_003Ef__ref_00244;

			[Token(Token = "0x6005518")]
			[Address(RVA = "0xA5DC14", Offset = "0xA5DC14", VA = "0xA5DC14")]
			public _003CCreateEventEffectBundleItem_003Ec__AnonStorey6()
			{
			}

			[Token(Token = "0x6005519")]
			[Address(RVA = "0xA5DD24", Offset = "0xA5DD24", VA = "0xA5DD24")]
			internal bool _003C_003Em__0(DynamicEventIconAsset e)
			{
				return default;
			}
		}

		[Token(Token = "0x40040F5")]
		[FieldOffset(Offset = "0x10")]
		internal BundleShopItem _003Citem_003E__0;

		[Token(Token = "0x40040F6")]
		[FieldOffset(Offset = "0x18")]
		internal PopupData.PopupDefinition popupDef;

		[Token(Token = "0x40040F7")]
		[FieldOffset(Offset = "0x58")]
		internal DynamicEventIconAsset _003CeventIconData_003E__0;

		[Token(Token = "0x40040F8")]
		[FieldOffset(Offset = "0x60")]
		internal Sprite _003CeventIcon_003E__0;

		[Token(Token = "0x40040F9")]
		[FieldOffset(Offset = "0x68")]
		internal SoftReference.ResourceAsyncRequest _003Crequest_003E__1;

		[Token(Token = "0x40040FA")]
		[FieldOffset(Offset = "0x70")]
		internal SpecialEventsData.SpecialEventDefinition eventDef;

		[Token(Token = "0x40040FB")]
		[FieldOffset(Offset = "0x78")]
		internal float _003CdurationInHours_003E__0;

		[Token(Token = "0x40040FC")]
		[FieldOffset(Offset = "0x80")]
		internal string _003Cdesc_003E__0;

		[Token(Token = "0x40040FD")]
		[FieldOffset(Offset = "0x88")]
		internal BundleOfferPopupPanel _0024this;

		[Token(Token = "0x40040FE")]
		[FieldOffset(Offset = "0x90")]
		internal object _0024current;

		[Token(Token = "0x40040FF")]
		[FieldOffset(Offset = "0x98")]
		internal bool _0024disposing;

		[Token(Token = "0x4004100")]
		[FieldOffset(Offset = "0x9C")]
		internal int _0024PC;

		[Token(Token = "0x4004101")]
		[FieldOffset(Offset = "0xA0")]
		private _003CCreateEventEffectBundleItem_003Ec__AnonStorey6 _0024locvar0;

		[Token(Token = "0x4004102")]
		[FieldOffset(Offset = "0x0")]
		private static Predicate<BundleShopItem> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x17000C3F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005513")]
			[Address(RVA = "0xA5DC1C", Offset = "0xA5DC1C", VA = "0xA5DC1C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C40")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005514")]
			[Address(RVA = "0xA5DC24", Offset = "0xA5DC24", VA = "0xA5DC24", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005511")]
		[Address(RVA = "0xA5C550", Offset = "0xA5C550", VA = "0xA5C550")]
		[DebuggerHidden]
		public _003CCreateEventEffectBundleItem_003Ec__Iterator4()
		{
		}

		[Token(Token = "0x6005512")]
		[Address(RVA = "0xA5D70C", Offset = "0xA5D70C", VA = "0xA5D70C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005515")]
		[Address(RVA = "0xA5DC2C", Offset = "0xA5DC2C", VA = "0xA5DC2C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005516")]
		[Address(RVA = "0xA5DC40", Offset = "0xA5DC40", VA = "0xA5DC40", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005517")]
		[Address(RVA = "0xA5DCA4", Offset = "0xA5DCA4", VA = "0xA5DCA4")]
		private static bool _003C_003Em__0(BundleShopItem i)
		{
			return default;
		}
	}

	[Token(Token = "0x4001837")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	private Text _title;

	[Token(Token = "0x4001838")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	private Text _desc;

	[Token(Token = "0x4001839")]
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	private Text _price;

	[Token(Token = "0x400183A")]
	[FieldOffset(Offset = "0xF8")]
	[SerializeField]
	private Text _timer;

	[Token(Token = "0x400183B")]
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	private CreditsUpdateVfxData _creditsVfxData;

	[Token(Token = "0x400183C")]
	[FieldOffset(Offset = "0x120")]
	[SerializeField]
	private List<BundleShopItem> _items;

	[Token(Token = "0x400183D")]
	[FieldOffset(Offset = "0x128")]
	[SerializeField]
	private List<LocalizationPerTag> _localizationKeys;

	[Token(Token = "0x400183E")]
	private const float _kDelayBetweenTimerUpdates = 1f;

	[Token(Token = "0x400183F")]
	private const string _kSaleCreditsLocalizationKey = "Shop_Free_Credits";

	[Token(Token = "0x4001840")]
	[FieldOffset(Offset = "0x130")]
	private float _elapsedTime;

	[Token(Token = "0x4001841")]
	[FieldOffset(Offset = "0x138")]
	private SpecialEvent.SpecialEventPopupDefinition _eventDef;

	[Token(Token = "0x4001842")]
	[FieldOffset(Offset = "0x140")]
	private IAPData.ProductInfo _productInfo;

	[Token(Token = "0x4001843")]
	[FieldOffset(Offset = "0x148")]
	private SimpleRoutine _closeRoutine;

	[Token(Token = "0x4001844")]
	[FieldOffset(Offset = "0x150")]
	private SimpleRoutine _creationRoutine;

	[Token(Token = "0x6001932")]
	[Address(RVA = "0xA5B774", Offset = "0xA5B774", VA = "0xA5B774")]
	public BundleOfferPopupPanel()
	{
	}

	[Token(Token = "0x6001933")]
	[Address(RVA = "0xA5B77C", Offset = "0xA5B77C", VA = "0xA5B77C", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6001934")]
	[Address(RVA = "0xA5B878", Offset = "0xA5B878", VA = "0xA5B878", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001935")]
	[Address(RVA = "0xA5B9C4", Offset = "0xA5B9C4", VA = "0xA5B9C4")]
	private void Update()
	{
	}

	[Token(Token = "0x6001936")]
	[Address(RVA = "0xA5BB18", Offset = "0xA5BB18", VA = "0xA5BB18", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001937")]
	[Address(RVA = "0xA5BBB0", Offset = "0xA5BBB0", VA = "0xA5BBB0", Slot = "11")]
	protected override void OnDeactivate()
	{
	}

	[Token(Token = "0x6001938")]
	[Address(RVA = "0xA5B890", Offset = "0xA5B890", VA = "0xA5B890")]
	public void Close()
	{
	}

	[Token(Token = "0x6001939")]
	[Address(RVA = "0xA5BC48", Offset = "0xA5BC48", VA = "0xA5BC48")]
	[DebuggerHidden]
	private IEnumerator WaitAndDeletePanel()
	{
		return null;
	}

	[Token(Token = "0x600193A")]
	[Address(RVA = "0xA5BCBC", Offset = "0xA5BCBC", VA = "0xA5BCBC", Slot = "22")]
	public override void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition populationInfo)
	{
	}

	[Token(Token = "0x600193B")]
	[Address(RVA = "0xA5BA24", Offset = "0xA5BA24", VA = "0xA5BA24")]
	private void UpdateTimer()
	{
	}

	[Token(Token = "0x600193C")]
	[Address(RVA = "0xA5C0A0", Offset = "0xA5C0A0", VA = "0xA5C0A0")]
	private void SetTitleAndDescription(PopupData.PopupDefinition popupDef)
	{
	}

	[Token(Token = "0x600193D")]
	[Address(RVA = "0xA5C27C", Offset = "0xA5C27C", VA = "0xA5C27C")]
	[DebuggerHidden]
	private IEnumerator CreateBundleItems()
	{
		return null;
	}

	[Token(Token = "0x600193E")]
	[Address(RVA = "0xA5C2F0", Offset = "0xA5C2F0", VA = "0xA5C2F0")]
	[DebuggerHidden]
	private IEnumerator CreateCreditsBundleItem(IAPData.ProductInfo productInfo, long baseCredits, long loyaltyPoints)
	{
		return null;
	}

	[Token(Token = "0x600193F")]
	[Address(RVA = "0xA5C3B0", Offset = "0xA5C3B0", VA = "0xA5C3B0")]
	[DebuggerHidden]
	private IEnumerator CreateFreebiesBundleItem(string freebiesPackId)
	{
		return null;
	}

	[Token(Token = "0x6001940")]
	[Address(RVA = "0xA5C444", Offset = "0xA5C444", VA = "0xA5C444")]
	[DebuggerHidden]
	private IEnumerator CreateEventEffectBundleItem(SpecialEventsData.SpecialEventDefinition eventDef, PopupData.PopupDefinition popupDef)
	{
		return null;
	}

	[Token(Token = "0x6001941")]
	[Address(RVA = "0xA5C558", Offset = "0xA5C558", VA = "0xA5C558")]
	public void Purchase()
	{
	}

	[Token(Token = "0x6001942")]
	[Address(RVA = "0xA5C58C", Offset = "0xA5C58C", VA = "0xA5C58C", Slot = "23")]
	protected override void OnPurchase(UnityIAPManager.PurchaseResult result)
	{
	}
}
