using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine.Events;

[Token(Token = "0x2000142")]
public static class GDPR
{
	[Serializable]
	[Token(Token = "0x2000143")]
	public class Consent
	{
		[Token(Token = "0x40005A1")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public string ConsentId;

		[Token(Token = "0x40005A2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public bool Accepted;

		[NonSerialized]
		[Token(Token = "0x40005A3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x19")]
		public bool IsCloudDirty;

		[Token(Token = "0x6000660")]
		[Address(RVA = "0x1908E90", Offset = "0x1908E90", VA = "0x1908E90")]
		public Consent()
		{
		}
	}

	[Token(Token = "0x2000144")]
	public enum Status
	{
		[Token(Token = "0x40005A5")]
		WaitingForCheck,
		[Token(Token = "0x40005A6")]
		WaitingForServerResponse,
		[Token(Token = "0x40005A7")]
		CheckFailed,
		[Token(Token = "0x40005A8")]
		CheckSucceeded
	}

	[Token(Token = "0x20001C1")]
	public class GetConsentsRequest : BaseRequest<GetConsentsRequest>
	{
		[Token(Token = "0x60009FE")]
		[Address(RVA = "0x1907394", Offset = "0x1907394", VA = "0x1907394")]
		public GetConsentsRequest()
		{
		}

		[Token(Token = "0x60009FF")]
		[Address(RVA = "0x19073E4", Offset = "0x19073E4", VA = "0x19073E4")]
		public void SetupRequest(bool onlyAttentionNeeded)
		{
		}
	}

	[Token(Token = "0x20001C2")]
	public class PutConsentRequest : BaseRequest<PutConsentRequest>
	{
		[Token(Token = "0x170000F2")]
		[field: Token(Token = "0x4000887")]
		[field: Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E8BC", Offset = "0x81E8BC")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81E8BC", Offset = "0x81E8BC")]
		public string ConsentId
		{
			[Token(Token = "0x6000A01")]
			[Address(RVA = "0x19088A4", Offset = "0x19088A4", VA = "0x19088A4")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E8F8", Offset = "0x81E8F8")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000A02")]
			[Address(RVA = "0x1908E98", Offset = "0x1908E98", VA = "0x1908E98")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E908", Offset = "0x81E908")]
			private set
			{
			}
		}

		[Token(Token = "0x6000A00")]
		[Address(RVA = "0x1908484", Offset = "0x1908484", VA = "0x1908484")]
		public PutConsentRequest()
		{
		}

		[Token(Token = "0x6000A03")]
		[Address(RVA = "0x19084D4", Offset = "0x19084D4", VA = "0x19084D4")]
		public void SetupRequest(bool consent, string consentId)
		{
		}
	}

	[Token(Token = "0x2000AA5")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E918", Offset = "0x81E918")]
	private sealed class _003CShowEmailMarketingPopupCoroutine_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40034DA")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal PopupData.PopupDefinition _003CpopupDef_003E__0;

		[Token(Token = "0x40034DB")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		internal object _0024current;

		[Token(Token = "0x40034DC")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		internal bool _0024disposing;

		[Token(Token = "0x40034DD")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
		internal int _0024PC;

		[Token(Token = "0x40034DE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		private static Func<bool> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x40034DF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		private static UnityAction _003C_003Ef__am_0024cache1;

		[Token(Token = "0x1700092F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60049F1")]
			[Address(RVA = "0x1908CC8", Offset = "0x1908CC8", VA = "0x1908CC8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000930")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60049F2")]
			[Address(RVA = "0x1908CD0", Offset = "0x1908CD0", VA = "0x1908CD0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60049EF")]
		[Address(RVA = "0x19082A0", Offset = "0x19082A0", VA = "0x19082A0")]
		[DebuggerHidden]
		public _003CShowEmailMarketingPopupCoroutine_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60049F0")]
		[Address(RVA = "0x1908998", Offset = "0x1908998", VA = "0x1908998", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60049F3")]
		[Address(RVA = "0x1908CD8", Offset = "0x1908CD8", VA = "0x1908CD8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60049F4")]
		[Address(RVA = "0x1908CEC", Offset = "0x1908CEC", VA = "0x1908CEC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x60049F5")]
		[Address(RVA = "0x1908D50", Offset = "0x1908D50", VA = "0x1908D50")]
		private static bool _003C_003Em__0()
		{
			return default;
		}

		[Token(Token = "0x60049F6")]
		[Address(RVA = "0x1908E28", Offset = "0x1908E28", VA = "0x1908E28")]
		private static void _003C_003Em__1()
		{
		}
	}

	[Token(Token = "0x400058D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private static Status _status;

	[Token(Token = "0x400058E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x4")]
	private static bool _sHasSkippedCheck;

	[Token(Token = "0x400058F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x5")]
	public static bool sCheckInNextTransition;

	[Token(Token = "0x4000590")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E810", Offset = "0x81E810")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81E810", Offset = "0x81E810")]
	private static Action m_sOnGDPRCheckDone;

	[Token(Token = "0x4000591")]
	private const string _kGDPRPopupUp = "Popup_GDPR_Main";

	[Token(Token = "0x4000592")]
	private const string _kEmailMarketingPopupId = "Popup_GDPR_EmailAndMarketing";

	[Token(Token = "0x4000593")]
	private const string _kOnDemandAdsPopupId = "Popup_GDPR_OnDemandAds";

	[Token(Token = "0x4000594")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	public static readonly string kConsentIDParameter;

	[Token(Token = "0x4000595")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	public static readonly string kConsentListParameter;

	[Token(Token = "0x4000596")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	public static readonly string kIsGivenParameter;

	[Token(Token = "0x4000597")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	public static readonly string kAttentionNeededParameter;

	[Token(Token = "0x4000598")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	public static readonly string kUpdatedDateParameter;

	[Token(Token = "0x4000599")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	public static readonly string kLatestVersionParameter;

	[Token(Token = "0x400059A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	public static readonly string kEntryDateParameter;

	[Token(Token = "0x400059B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E84C", Offset = "0x81E84C")]
	private static BaseRequest<GetLocationRequest>.OnCompletedHandler _003C_003Ef__mg_0024cache0;

	[Token(Token = "0x400059C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E85C", Offset = "0x81E85C")]
	private static BaseRequest<GetLocationRequest>.OnCompletedHandler _003C_003Ef__mg_0024cache1;

	[Token(Token = "0x400059D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E86C", Offset = "0x81E86C")]
	private static BaseRequest<GetConsentsRequest>.OnCompletedHandler _003C_003Ef__mg_0024cache2;

	[Token(Token = "0x400059E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E87C", Offset = "0x81E87C")]
	private static BaseRequest<GetConsentsRequest>.OnCompletedHandler _003C_003Ef__mg_0024cache3;

	[Token(Token = "0x400059F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E88C", Offset = "0x81E88C")]
	private static BaseRequest<PutConsentRequest>.OnCompletedHandler _003C_003Ef__mg_0024cache4;

	[Token(Token = "0x40005A0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81E89C", Offset = "0x81E89C")]
	private static BaseRequest<PutConsentRequest>.OnCompletedHandler _003C_003Ef__mg_0024cache5;

	[Token(Token = "0x170000AE")]
	public static Status CurrentStatus
	{
		[Token(Token = "0x600064F")]
		[Address(RVA = "0x18F1660", Offset = "0x18F1660", VA = "0x18F1660")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000650")]
		[Address(RVA = "0x1906E78", Offset = "0x1906E78", VA = "0x1906E78")]
		set
		{
		}
	}

	[Token(Token = "0x170000AF")]
	public static bool HasSkippedCheck
	{
		[Token(Token = "0x6000651")]
		[Address(RVA = "0x18F16C8", Offset = "0x18F16C8", VA = "0x18F16C8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1400004E")]
	public static event Action sOnGDPRCheckDone
	{
		[Token(Token = "0x6000652")]
		[Address(RVA = "0x18F39BC", Offset = "0x18F39BC", VA = "0x18F39BC")]
		add
		{
		}
		[Token(Token = "0x6000653")]
		[Address(RVA = "0x18F3BA0", Offset = "0x18F3BA0", VA = "0x18F3BA0")]
		remove
		{
		}
	}

	[Token(Token = "0x6000654")]
	[Address(RVA = "0x18EAB6C", Offset = "0x18EAB6C", VA = "0x18EAB6C")]
	public static void Reset()
	{
	}

	[Token(Token = "0x6000655")]
	[Address(RVA = "0x1906F4C", Offset = "0x1906F4C", VA = "0x1906F4C")]
	private static void SendStatusEvent()
	{
	}

	[Token(Token = "0x6000656")]
	[Address(RVA = "0x18EF788", Offset = "0x18EF788", VA = "0x18EF788")]
	public static bool CheckGDPR()
	{
		return default;
	}

	[Token(Token = "0x6000657")]
	[Address(RVA = "0x1906FD0", Offset = "0x1906FD0", VA = "0x1906FD0")]
	private static void OnGetLocation(RequestResult result, GetLocationRequest request)
	{
	}

	[Token(Token = "0x6000658")]
	[Address(RVA = "0x1907504", Offset = "0x1907504", VA = "0x1907504")]
	private static void OnGetGDPRConsents(RequestResult result, GetConsentsRequest request)
	{
	}

	[Token(Token = "0x6000659")]
	[Address(RVA = "0x19081AC", Offset = "0x19081AC", VA = "0x19081AC")]
	public static void ShowEmailMarketingPopup()
	{
	}

	[Token(Token = "0x600065A")]
	[Address(RVA = "0x1908244", Offset = "0x1908244", VA = "0x1908244")]
	[DebuggerHidden]
	private static IEnumerator ShowEmailMarketingPopupCoroutine()
	{
		return null;
	}

	[Token(Token = "0x600065B")]
	[Address(RVA = "0x19082A8", Offset = "0x19082A8", VA = "0x19082A8")]
	public static void ShowOnDemandAdsPopup([Optional] UnityAction onHideListener)
	{
	}

	[Token(Token = "0x600065C")]
	[Address(RVA = "0x1907FA4", Offset = "0x1907FA4", VA = "0x1907FA4")]
	private static void ShowGDPRPopup()
	{
	}

	[Token(Token = "0x600065D")]
	[Address(RVA = "0x1907DB0", Offset = "0x1907DB0", VA = "0x1907DB0")]
	public static void SendSavedConsent(Consent consent)
	{
	}

	[Token(Token = "0x600065E")]
	[Address(RVA = "0x190867C", Offset = "0x190867C", VA = "0x190867C")]
	private static void OnPutGDPRConsent(RequestResult result, PutConsentRequest request)
	{
	}
}
