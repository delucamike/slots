using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

[Token(Token = "0x200001A")]
[AttributeAttribute(Name = "AddComponentMenu", RVA = "0x810A40", Offset = "0x810A40")]
internal class MoolahStoreImpl : MonoBehaviour, IStore, IMoolahExtension, IStoreExtension, IMoolahConfiguration, IStoreConfiguration
{
	[Token(Token = "0x200001B")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x810AB8", Offset = "0x810AB8")]
	private sealed class _003CVaildateProduct_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000034")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000035")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000036")]
		[FieldOffset(Offset = "0x20")]
		public string appkey;

		[Token(Token = "0x4000037")]
		[FieldOffset(Offset = "0x28")]
		public string productInfo;

		[Token(Token = "0x4000038")]
		[FieldOffset(Offset = "0x30")]
		public Action<bool, string> result;

		[Token(Token = "0x4000039")]
		[FieldOffset(Offset = "0x38")]
		public MoolahStoreImpl _003C_003E4__this;

		[Token(Token = "0x400003A")]
		[FieldOffset(Offset = "0x40")]
		private string _003Csign_003E5__1;

		[Token(Token = "0x400003B")]
		[FieldOffset(Offset = "0x48")]
		private WWWForm _003Cwf_003E5__2;

		[Token(Token = "0x400003C")]
		[FieldOffset(Offset = "0x50")]
		private WWW _003Cw_003E5__3;

		[Token(Token = "0x17000008")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000062")]
			[Address(RVA = "0x19A74F0", Offset = "0x19A74F0", VA = "0x19A74F0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000009")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000064")]
			[Address(RVA = "0x19A755C", Offset = "0x19A755C", VA = "0x19A755C", Slot = "5")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600005F")]
		[Address(RVA = "0x19A2A24", Offset = "0x19A2A24", VA = "0x19A2A24")]
		[DebuggerHidden]
		public _003CVaildateProduct_003Ed__13(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000060")]
		[Address(RVA = "0x19A7128", Offset = "0x19A7128", VA = "0x19A7128", Slot = "8")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000061")]
		[Address(RVA = "0x19A712C", Offset = "0x19A712C", VA = "0x19A712C", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000063")]
		[Address(RVA = "0x19A74F8", Offset = "0x19A74F8", VA = "0x19A74F8", Slot = "7")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x200001D")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x810B28", Offset = "0x810B28")]
	private sealed class _003CRequestAuthCode_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000040")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000041")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000042")]
		[FieldOffset(Offset = "0x20")]
		public WWWForm wf;

		[Token(Token = "0x4000043")]
		[FieldOffset(Offset = "0x28")]
		public string productID;

		[Token(Token = "0x4000044")]
		[FieldOffset(Offset = "0x30")]
		public string transactionId;

		[Token(Token = "0x4000045")]
		[FieldOffset(Offset = "0x38")]
		public Action<string, string, string> succeed;

		[Token(Token = "0x4000046")]
		[FieldOffset(Offset = "0x40")]
		public Action<string, string> failed;

		[Token(Token = "0x4000047")]
		[FieldOffset(Offset = "0x48")]
		public MoolahStoreImpl _003C_003E4__this;

		[Token(Token = "0x4000048")]
		[FieldOffset(Offset = "0x50")]
		private WWW _003Cw_003E5__1;

		[Token(Token = "0x4000049")]
		[FieldOffset(Offset = "0x58")]
		private Dictionary<string, object> _003CauthCodeResult_003E5__2;

		[Token(Token = "0x400004A")]
		[FieldOffset(Offset = "0x60")]
		private Dictionary<string, object> _003CauthCodeValues_003E5__3;

		[Token(Token = "0x400004B")]
		[FieldOffset(Offset = "0x68")]
		private string _003CauthCode_003E5__4;

		[Token(Token = "0x400004C")]
		[FieldOffset(Offset = "0x70")]
		private string _003CpaymentURL_003E5__5;

		[Token(Token = "0x1700000A")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x600006A")]
			[Address(RVA = "0x19A5B90", Offset = "0x19A5B90", VA = "0x19A5B90", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700000B")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600006C")]
			[Address(RVA = "0x19A5BFC", Offset = "0x19A5BFC", VA = "0x19A5BFC", Slot = "5")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000067")]
		[Address(RVA = "0x19A46F4", Offset = "0x19A46F4", VA = "0x19A46F4")]
		[DebuggerHidden]
		public _003CRequestAuthCode_003Ed__22(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000068")]
		[Address(RVA = "0x19A5664", Offset = "0x19A5664", VA = "0x19A5664", Slot = "8")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000069")]
		[Address(RVA = "0x19A5668", Offset = "0x19A5668", VA = "0x19A5668", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600006B")]
		[Address(RVA = "0x19A5B98", Offset = "0x19A5B98", VA = "0x19A5B98", Slot = "7")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x200001E")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x810B88", Offset = "0x810B88")]
	private sealed class _003CStartPurchasePolling_003Ed__23 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400004D")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x400004E")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x400004F")]
		[FieldOffset(Offset = "0x20")]
		public string authGlobal;

		[Token(Token = "0x4000050")]
		[FieldOffset(Offset = "0x28")]
		public string transactionId;

		[Token(Token = "0x4000051")]
		[FieldOffset(Offset = "0x30")]
		public Action<string, string, string> purchaseSucceed;

		[Token(Token = "0x4000052")]
		[FieldOffset(Offset = "0x38")]
		public Action<string, PurchaseFailureReason, string> purchaseFailed;

		[Token(Token = "0x4000053")]
		[FieldOffset(Offset = "0x40")]
		public MoolahStoreImpl _003C_003E4__this;

		[Token(Token = "0x4000054")]
		[FieldOffset(Offset = "0x48")]
		private string _003CorderSuccess_003E5__1;

		[Token(Token = "0x4000055")]
		[FieldOffset(Offset = "0x50")]
		private string _003Csignstr_003E5__2;

		[Token(Token = "0x4000056")]
		[FieldOffset(Offset = "0x58")]
		private string _003Csign_003E5__3;

		[Token(Token = "0x4000057")]
		[FieldOffset(Offset = "0x60")]
		private string _003Cparam_003E5__4;

		[Token(Token = "0x4000058")]
		[FieldOffset(Offset = "0x68")]
		private string _003Curl_003E5__5;

		[Token(Token = "0x4000059")]
		[FieldOffset(Offset = "0x70")]
		private WWW _003Cpollingstr_003E5__6;

		[Token(Token = "0x400005A")]
		[FieldOffset(Offset = "0x78")]
		private Dictionary<string, object> _003CjsonPollingObjects_003E5__7;

		[Token(Token = "0x400005B")]
		[FieldOffset(Offset = "0x80")]
		private string _003Ccode_003E5__8;

		[Token(Token = "0x400005C")]
		[FieldOffset(Offset = "0x88")]
		private Dictionary<string, object> _003CpollingValues_003E5__9;

		[Token(Token = "0x400005D")]
		[FieldOffset(Offset = "0x90")]
		private string _003CtradeSeq_003E5__10;

		[Token(Token = "0x400005E")]
		[FieldOffset(Offset = "0x98")]
		private string _003CtradeState_003E5__11;

		[Token(Token = "0x400005F")]
		[FieldOffset(Offset = "0xA0")]
		private string _003CproductId_003E5__12;

		[Token(Token = "0x4000060")]
		[FieldOffset(Offset = "0xA8")]
		private string _003CMsg_003E5__13;

		[Token(Token = "0x4000061")]
		[FieldOffset(Offset = "0xB0")]
		private string _003Creceipt_003E5__14;

		[Token(Token = "0x1700000C")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000070")]
			[Address(RVA = "0x19A70B4", Offset = "0x19A70B4", VA = "0x19A70B4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700000D")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000072")]
			[Address(RVA = "0x19A7120", Offset = "0x19A7120", VA = "0x19A7120", Slot = "5")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600006D")]
		[Address(RVA = "0x19A47F0", Offset = "0x19A47F0", VA = "0x19A47F0")]
		[DebuggerHidden]
		public _003CStartPurchasePolling_003Ed__23(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x600006E")]
		[Address(RVA = "0x19A657C", Offset = "0x19A657C", VA = "0x19A657C", Slot = "8")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x600006F")]
		[Address(RVA = "0x19A6580", Offset = "0x19A6580", VA = "0x19A6580", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000071")]
		[Address(RVA = "0x19A70BC", Offset = "0x19A70BC", VA = "0x19A70BC", Slot = "7")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x200001F")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x810BE8", Offset = "0x810BE8")]
	private sealed class _003CRestoreTransactionIDProcess_003Ed__45 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000062")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000063")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000064")]
		[FieldOffset(Offset = "0x20")]
		public Action<RestoreTransactionIDState> result;

		[Token(Token = "0x4000065")]
		[FieldOffset(Offset = "0x28")]
		public MoolahStoreImpl _003C_003E4__this;

		[Token(Token = "0x4000066")]
		[FieldOffset(Offset = "0x30")]
		private string _003CcustomID_003E5__1;

		[Token(Token = "0x4000067")]
		[FieldOffset(Offset = "0x38")]
		private WWWForm _003Cwf_003E5__2;

		[Token(Token = "0x4000068")]
		[FieldOffset(Offset = "0x40")]
		private DateTime _003Cnow_003E5__3;

		[Token(Token = "0x4000069")]
		[FieldOffset(Offset = "0x50")]
		private string _003CendDate_003E5__4;

		[Token(Token = "0x400006A")]
		[FieldOffset(Offset = "0x58")]
		private DateTime _003CupperWeek_003E5__5;

		[Token(Token = "0x400006B")]
		[FieldOffset(Offset = "0x68")]
		private string _003CstartDate_003E5__6;

		[Token(Token = "0x400006C")]
		[FieldOffset(Offset = "0x70")]
		private string _003Csign_003E5__7;

		[Token(Token = "0x400006D")]
		[FieldOffset(Offset = "0x78")]
		private WWW _003Cw_003E5__8;

		[Token(Token = "0x400006E")]
		[FieldOffset(Offset = "0x80")]
		private Dictionary<string, object> _003CrestoreObjects_003E5__9;

		[Token(Token = "0x400006F")]
		[FieldOffset(Offset = "0x88")]
		private string _003Ccode_003E5__10;

		[Token(Token = "0x4000070")]
		[FieldOffset(Offset = "0x90")]
		private List<object> _003CrestoreValues_003E5__11;

		[Token(Token = "0x4000071")]
		[FieldOffset(Offset = "0x98")]
		private List<object>.Enumerator _003C_003Es__12;

		[Token(Token = "0x4000072")]
		[FieldOffset(Offset = "0xB0")]
		private Dictionary<string, object> _003CrestoreObjectElem_003E5__13;

		[Token(Token = "0x4000073")]
		[FieldOffset(Offset = "0xB8")]
		private string _003CproductId_003E5__14;

		[Token(Token = "0x4000074")]
		[FieldOffset(Offset = "0xC0")]
		private string _003CtradeSeq_003E5__15;

		[Token(Token = "0x4000075")]
		[FieldOffset(Offset = "0xC8")]
		private string _003Creceipt_003E5__16;

		[Token(Token = "0x1700000E")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000076")]
			[Address(RVA = "0x19A6508", Offset = "0x19A6508", VA = "0x19A6508", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700000F")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000078")]
			[Address(RVA = "0x19A6574", Offset = "0x19A6574", VA = "0x19A6574", Slot = "5")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000073")]
		[Address(RVA = "0x19A4A0C", Offset = "0x19A4A0C", VA = "0x19A4A0C")]
		[DebuggerHidden]
		public _003CRestoreTransactionIDProcess_003Ed__45(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000074")]
		[Address(RVA = "0x19A5C04", Offset = "0x19A5C04", VA = "0x19A5C04", Slot = "8")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000075")]
		[Address(RVA = "0x19A5C08", Offset = "0x19A5C08", VA = "0x19A5C08", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000077")]
		[Address(RVA = "0x19A6510", Offset = "0x19A6510", VA = "0x19A6510", Slot = "7")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x2000020")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x810C48", Offset = "0x810C48")]
	private sealed class _003CValidateReceiptProcess_003Ed__47 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000076")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000077")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000078")]
		[FieldOffset(Offset = "0x20")]
		public string transactionId;

		[Token(Token = "0x4000079")]
		[FieldOffset(Offset = "0x28")]
		public string receipt;

		[Token(Token = "0x400007A")]
		[FieldOffset(Offset = "0x30")]
		public Action<string, ValidateReceiptState, string> result;

		[Token(Token = "0x400007B")]
		[FieldOffset(Offset = "0x38")]
		public MoolahStoreImpl _003C_003E4__this;

		[Token(Token = "0x400007C")]
		[FieldOffset(Offset = "0x40")]
		private Dictionary<string, object> _003CtempJson_003E5__1;

		[Token(Token = "0x400007D")]
		[FieldOffset(Offset = "0x48")]
		private WWWForm _003Cwf_003E5__2;

		[Token(Token = "0x400007E")]
		[FieldOffset(Offset = "0x50")]
		private string _003Csign_003E5__3;

		[Token(Token = "0x400007F")]
		[FieldOffset(Offset = "0x58")]
		private WWW _003Cw_003E5__4;

		[Token(Token = "0x4000080")]
		[FieldOffset(Offset = "0x60")]
		private Dictionary<string, object> _003CjsonObjects_003E5__5;

		[Token(Token = "0x4000081")]
		[FieldOffset(Offset = "0x68")]
		private string _003Ccode_003E5__6;

		[Token(Token = "0x4000082")]
		[FieldOffset(Offset = "0x70")]
		private string _003Cmsg_003E5__7;

		[Token(Token = "0x17000010")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x600007C")]
			[Address(RVA = "0x19A7B4C", Offset = "0x19A7B4C", VA = "0x19A7B4C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000011")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600007E")]
			[Address(RVA = "0x19A7BB8", Offset = "0x19A7BB8", VA = "0x19A7BB8", Slot = "5")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000079")]
		[Address(RVA = "0x19A4C64", Offset = "0x19A4C64", VA = "0x19A4C64")]
		[DebuggerHidden]
		public _003CValidateReceiptProcess_003Ed__47(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x600007A")]
		[Address(RVA = "0x19A7564", Offset = "0x19A7564", VA = "0x19A7564", Slot = "8")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x600007B")]
		[Address(RVA = "0x19A7568", Offset = "0x19A7568", VA = "0x19A7568", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600007D")]
		[Address(RVA = "0x19A7B54", Offset = "0x19A7B54", VA = "0x19A7B54", Slot = "7")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x4000026")]
	[FieldOffset(Offset = "0x0")]
	private static readonly string pollingPath;

	[Token(Token = "0x4000027")]
	[FieldOffset(Offset = "0x8")]
	private static readonly string requestAuthCodePath;

	[Token(Token = "0x4000028")]
	[FieldOffset(Offset = "0x10")]
	private static readonly string requestRestoreTransactionUrl;

	[Token(Token = "0x4000029")]
	[FieldOffset(Offset = "0x18")]
	private static readonly string requestValidateReceiptUrl;

	[Token(Token = "0x400002A")]
	[FieldOffset(Offset = "0x20")]
	private static readonly string requestProductValidateUrl;

	[Token(Token = "0x400002B")]
	[FieldOffset(Offset = "0x18")]
	private IStoreCallback m_callback;

	[Token(Token = "0x400002C")]
	[FieldOffset(Offset = "0x20")]
	private bool isNeedPolling;

	[Token(Token = "0x400002D")]
	[FieldOffset(Offset = "0x28")]
	private string m_CurrentStoreProductID;

	[Token(Token = "0x400002E")]
	[FieldOffset(Offset = "0x30")]
	private bool isRequestAuthCodeing;

	[Token(Token = "0x400002F")]
	[FieldOffset(Offset = "0x38")]
	private string m_appKey;

	[Token(Token = "0x4000030")]
	[FieldOffset(Offset = "0x40")]
	private string m_hashKey;

	[Token(Token = "0x4000031")]
	[FieldOffset(Offset = "0x48")]
	private string m_notificationURL;

	[Token(Token = "0x4000032")]
	[FieldOffset(Offset = "0x50")]
	private CloudMoolahMode m_mode;

	[Token(Token = "0x4000033")]
	[FieldOffset(Offset = "0x58")]
	private string m_CustomerID;

	[Token(Token = "0x17000005")]
	public string appKey
	{
		[Token(Token = "0x600004D")]
		[Address(RVA = "0x19A488C", Offset = "0x19A488C", VA = "0x19A488C", Slot = "12")]
		get
		{
			return null;
		}
		[Token(Token = "0x600004E")]
		[Address(RVA = "0x19A4894", Offset = "0x19A4894", VA = "0x19A4894", Slot = "9")]
		set
		{
		}
	}

	[Token(Token = "0x17000006")]
	public string hashKey
	{
		[Token(Token = "0x600004F")]
		[Address(RVA = "0x19A489C", Offset = "0x19A489C", VA = "0x19A489C", Slot = "13")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000050")]
		[Address(RVA = "0x19A48A4", Offset = "0x19A48A4", VA = "0x19A48A4", Slot = "10")]
		set
		{
		}
	}

	[Token(Token = "0x17000007")]
	public string notificationURL
	{
		[Token(Token = "0x6000051")]
		[Address(RVA = "0x19A4604", Offset = "0x19A4604", VA = "0x19A4604", Slot = "14")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000052")]
		[Address(RVA = "0x19A48AC", Offset = "0x19A48AC", VA = "0x19A48AC", Slot = "15")]
		set
		{
		}
	}

	[Token(Token = "0x600003A")]
	[Address(RVA = "0x19A188C", Offset = "0x19A188C", VA = "0x19A188C", Slot = "4")]
	public void Initialize(IStoreCallback m_callback)
	{
	}

	[Token(Token = "0x600003B")]
	[Address(RVA = "0x19A19D8", Offset = "0x19A19D8", VA = "0x19A19D8", Slot = "5")]
	public void RetrieveProducts(ReadOnlyCollection<ProductDefinition> productDefinitions)
	{
	}

	[Token(Token = "0x600003C")]
	[Address(RVA = "0x19A2188", Offset = "0x19A2188", VA = "0x19A2188")]
	private int GetProductTypeIndex(ProductType type)
	{
		return default;
	}

	[Token(Token = "0x600003D")]
	[Address(RVA = "0x19A2278", Offset = "0x19A2278", VA = "0x19A2278")]
	private void VaildateProductProcess(bool state, string result)
	{
	}

	[Token(Token = "0x600003E")]
	[Address(RVA = "0x19A2944", Offset = "0x19A2944", VA = "0x19A2944")]
	private string GetCurrentString(object obj)
	{
		return null;
	}

	[Token(Token = "0x600003F")]
	[Address(RVA = "0x19A21BC", Offset = "0x19A21BC", VA = "0x19A21BC")]
	private IEnumerator VaildateProduct(string appkey, string productInfo, Action<bool, string> result)
	{
		return null;
	}

	[Token(Token = "0x6000040")]
	[Address(RVA = "0x19A20C4", Offset = "0x19A20C4", VA = "0x19A20C4")]
	private void RetrieveProductsSucceeded(List<ProductDescription> products)
	{
	}

	[Token(Token = "0x6000041")]
	[Address(RVA = "0x19A2960", Offset = "0x19A2960", VA = "0x19A2960")]
	private void RetrieveProductsFailed(InitializationFailureReason reason)
	{
	}

	[Token(Token = "0x6000042")]
	[Address(RVA = "0x19A2A50", Offset = "0x19A2A50", VA = "0x19A2A50")]
	public void ClosePayWebView(string result)
	{
	}

	[Token(Token = "0x6000043")]
	[Address(RVA = "0x19A2BF4", Offset = "0x19A2BF4", VA = "0x19A2BF4")]
	private void PurchaseRusult(string resultJson)
	{
	}

	[Token(Token = "0x6000044")]
	[Address(RVA = "0x19A32DC", Offset = "0x19A32DC", VA = "0x19A32DC", Slot = "6")]
	public void Purchase(ProductDefinition product, string developerPayload)
	{
	}

	[Token(Token = "0x6000045")]
	[Address(RVA = "0x19A419C", Offset = "0x19A419C", VA = "0x19A419C")]
	private string DeviceUniqueIdentifier()
	{
		return null;
	}

	[Token(Token = "0x6000046")]
	[Address(RVA = "0x19A364C", Offset = "0x19A364C", VA = "0x19A364C")]
	private void RequestAuthCode(string productID, string payload, Action<string, string, string> succeed, Action<string, string> failed)
	{
	}

	[Token(Token = "0x6000047")]
	[Address(RVA = "0x19A460C", Offset = "0x19A460C", VA = "0x19A460C")]
	private IEnumerator RequestAuthCode(WWWForm wf, string productID, string transactionId, Action<string, string, string> succeed, Action<string, string> failed)
	{
		return null;
	}

	[Token(Token = "0x6000048")]
	[Address(RVA = "0x19A4720", Offset = "0x19A4720", VA = "0x19A4720")]
	private IEnumerator StartPurchasePolling(string authGlobal, string transactionId, Action<string, string, string> purchaseSucceed, Action<string, PurchaseFailureReason, string> purchaseFailed)
	{
		return null;
	}

	[Token(Token = "0x6000049")]
	[Address(RVA = "0x19A31C8", Offset = "0x19A31C8", VA = "0x19A31C8")]
	public void PurchaseSucceed(string storeSpecificId, string receipt, string transactionId)
	{
	}

	[Token(Token = "0x600004A")]
	[Address(RVA = "0x19A2AF8", Offset = "0x19A2AF8", VA = "0x19A2AF8")]
	public void PurchaseFailed(string storeSpecificId, PurchaseFailureReason reason, string msg)
	{
	}

	[Token(Token = "0x600004B")]
	[Address(RVA = "0x19A481C", Offset = "0x19A481C", VA = "0x19A481C", Slot = "7")]
	public void FinishTransaction(ProductDefinition product, string transactionId)
	{
	}

	[Token(Token = "0x600004C")]
	[Address(RVA = "0x19A442C", Offset = "0x19A442C", VA = "0x19A442C")]
	private string GetStringMD5(string md5String)
	{
		return null;
	}

	[Token(Token = "0x6000053")]
	[Address(RVA = "0x19A48B4", Offset = "0x19A48B4", VA = "0x19A48B4", Slot = "11")]
	public void SetMode(CloudMoolahMode mode)
	{
	}

	[Token(Token = "0x6000054")]
	[Address(RVA = "0x19A20BC", Offset = "0x19A20BC", VA = "0x19A20BC")]
	private CloudMoolahMode GetMode()
	{
		return default;
	}

	[Token(Token = "0x6000055")]
	[Address(RVA = "0x19A48BC", Offset = "0x19A48BC", VA = "0x19A48BC", Slot = "8")]
	public void RestoreTransactionID(Action<RestoreTransactionIDState> result)
	{
	}

	[Token(Token = "0x6000056")]
	[Address(RVA = "0x19A497C", Offset = "0x19A497C", VA = "0x19A497C")]
	private IEnumerator RestoreTransactionIDProcess(Action<RestoreTransactionIDState> result)
	{
		return null;
	}

	[Token(Token = "0x6000057")]
	[Address(RVA = "0x19A4A38", Offset = "0x19A4A38", VA = "0x19A4A38", Slot = "16")]
	public void ValidateReceipt(string transactionId, string receipt, Action<string, ValidateReceiptState, string> result)
	{
	}

	[Token(Token = "0x6000058")]
	[Address(RVA = "0x19A4BA8", Offset = "0x19A4BA8", VA = "0x19A4BA8")]
	private IEnumerator ValidateReceiptProcess(string transactionId, string receipt, Action<string, ValidateReceiptState, string> result)
	{
		return null;
	}

	[Token(Token = "0x6000059")]
	[Address(RVA = "0x19A4C90", Offset = "0x19A4C90", VA = "0x19A4C90")]
	public MoolahStoreImpl()
	{
	}

	[Token(Token = "0x600005B")]
	[Address(RVA = "0x19A4DB0", Offset = "0x19A4DB0", VA = "0x19A4DB0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x810A78", Offset = "0x810A78")]
	private void _003CRetrieveProducts_003Eb__9_0(bool state, string result)
	{
	}

	[Token(Token = "0x600005C")]
	[Address(RVA = "0x19A4EA4", Offset = "0x19A4EA4", VA = "0x19A4EA4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x810A88", Offset = "0x810A88")]
	private void _003CPurchase_003Eb__18_0(string productid, string receipt, string transactionId)
	{
	}

	[Token(Token = "0x600005D")]
	[Address(RVA = "0x19A4EA8", Offset = "0x19A4EA8", VA = "0x19A4EA8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x810A98", Offset = "0x810A98")]
	private void _003CPurchase_003Eb__18_1(string storeSpecificId, PurchaseFailureReason failureReason, string msg)
	{
	}

	[Token(Token = "0x600005E")]
	[Address(RVA = "0x19A5014", Offset = "0x19A5014", VA = "0x19A5014")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x810AA8", Offset = "0x810AA8")]
	private void _003CPurchase_003Eb__18_3(string productID, string msg)
	{
	}
}
