using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using DeltaDNA;
using Il2CppDummyDll;

[Token(Token = "0x2000195")]
public class OutOfCreditsManager : IDeltaDNAListener, IDisposable
{
	[Token(Token = "0x2000AE3")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820688", Offset = "0x820688")]
	private sealed class _003CTryShowCustomPacks_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40035F6")]
		[FieldOffset(Offset = "0x10")]
		internal WaitForResponsePanel _003Cpanel_003E__1;

		[Token(Token = "0x40035F7")]
		[FieldOffset(Offset = "0x18")]
		internal OutOfCreditsManager _0024this;

		[Token(Token = "0x40035F8")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40035F9")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40035FA")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x40035FB")]
		[FieldOffset(Offset = "0x0")]
		private static Func<bool> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x1700096D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004AF8")]
			[Address(RVA = "0x18636EC", Offset = "0x18636EC", VA = "0x18636EC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700096E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004AF9")]
			[Address(RVA = "0x18636F4", Offset = "0x18636F4", VA = "0x18636F4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004AF6")]
		[Address(RVA = "0x1862724", Offset = "0x1862724", VA = "0x1862724")]
		[DebuggerHidden]
		public _003CTryShowCustomPacks_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004AF7")]
		[Address(RVA = "0x1863388", Offset = "0x1863388", VA = "0x1863388", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004AFA")]
		[Address(RVA = "0x18636FC", Offset = "0x18636FC", VA = "0x18636FC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004AFB")]
		[Address(RVA = "0x1863710", Offset = "0x1863710", VA = "0x1863710", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6004AFC")]
		[Address(RVA = "0x1863774", Offset = "0x1863774", VA = "0x1863774")]
		private static bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x2000AE4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8206E8", Offset = "0x8206E8")]
	private sealed class _003CCheckSalesCampaigns_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40035FC")]
		[FieldOffset(Offset = "0x10")]
		internal bool _003CtimeOut_003E__0;

		[Token(Token = "0x40035FD")]
		[FieldOffset(Offset = "0x18")]
		internal OutOfCreditsManager _0024this;

		[Token(Token = "0x40035FE")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40035FF")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003600")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x1700096F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004AFF")]
			[Address(RVA = "0x18630A0", Offset = "0x18630A0", VA = "0x18630A0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000970")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004B00")]
			[Address(RVA = "0x18630A8", Offset = "0x18630A8", VA = "0x18630A8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004AFD")]
		[Address(RVA = "0x1862798", Offset = "0x1862798", VA = "0x1862798")]
		[DebuggerHidden]
		public _003CCheckSalesCampaigns_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004AFE")]
		[Address(RVA = "0x1862E84", Offset = "0x1862E84", VA = "0x1862E84", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004B01")]
		[Address(RVA = "0x18630B0", Offset = "0x18630B0", VA = "0x18630B0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004B02")]
		[Address(RVA = "0x18630C4", Offset = "0x18630C4", VA = "0x18630C4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000AE5")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820748", Offset = "0x820748")]
	private sealed class _003CFallbackOnCheckSales_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003601")]
		[FieldOffset(Offset = "0x10")]
		internal OutOfCreditsManager _0024this;

		[Token(Token = "0x4003602")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003603")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003604")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000971")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004B05")]
			[Address(RVA = "0x1863300", Offset = "0x1863300", VA = "0x1863300", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000972")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004B06")]
			[Address(RVA = "0x1863308", Offset = "0x1863308", VA = "0x1863308", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004B03")]
		[Address(RVA = "0x186280C", Offset = "0x186280C", VA = "0x186280C")]
		[DebuggerHidden]
		public _003CFallbackOnCheckSales_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004B04")]
		[Address(RVA = "0x1863128", Offset = "0x1863128", VA = "0x1863128", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004B07")]
		[Address(RVA = "0x1863310", Offset = "0x1863310", VA = "0x1863310", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004B08")]
		[Address(RVA = "0x1863324", Offset = "0x1863324", VA = "0x1863324", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400075D")]
	private const string _kDDNAParameters = "parameters";

	[Token(Token = "0x400075E")]
	private const string _kEventIDParameter = "specialEventID";

	[Token(Token = "0x400075F")]
	private const string _kPopupOutOfCreditsOffline = "Popup_OutOfCoins_Offline_Collect";

	[Token(Token = "0x4000760")]
	private const string _kPopupOutOfCreditsOfflineCooldown = "Popup_OutOfCoins_Offline_CollectCooldown";

	[Token(Token = "0x4000761")]
	private const string _kPopupOutOfCreditsAdsTitle = "Popup_OutOfCoins_Ads_title";

	[Token(Token = "0x4000762")]
	private const string _kPopupOutOfCreditsAdsDesc = "Popup_OutOfCoins_Ads_desc";

	[Token(Token = "0x4000763")]
	private const float _kTimeOutRequest = 1f;

	[Token(Token = "0x4000764")]
	[FieldOffset(Offset = "0x0")]
	private static OutOfCreditsManager _sInstance;

	[Token(Token = "0x4000765")]
	[FieldOffset(Offset = "0x10")]
	private bool _waitForDDNAResponse;

	[Token(Token = "0x4000766")]
	[FieldOffset(Offset = "0x14")]
	private float _elaspedTimeSinceRequest;

	[Token(Token = "0x4000767")]
	[FieldOffset(Offset = "0x18")]
	private SimpleRoutine _showPacksRoutine;

	[Token(Token = "0x4000768")]
	[FieldOffset(Offset = "0x20")]
	private SimpleRoutine _fallbackCheckSalesRoutine;

	[Token(Token = "0x170000D4")]
	public static OutOfCreditsManager Instance
	{
		[Token(Token = "0x6000840")]
		[Address(RVA = "0x1862280", Offset = "0x1862280", VA = "0x1862280")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600083F")]
	[Address(RVA = "0x1862278", Offset = "0x1862278", VA = "0x1862278")]
	public OutOfCreditsManager()
	{
	}

	[Token(Token = "0x6000841")]
	[Address(RVA = "0x1862344", Offset = "0x1862344", VA = "0x1862344", Slot = "6")]
	public void Dispose()
	{
	}

	[Token(Token = "0x6000842")]
	[Address(RVA = "0x186237C", Offset = "0x186237C", VA = "0x186237C")]
	public void LaunchOutOfCreditsSequence()
	{
	}

	[Token(Token = "0x6000843")]
	[Address(RVA = "0x18626B8", Offset = "0x18626B8", VA = "0x18626B8")]
	[DebuggerHidden]
	private IEnumerator TryShowCustomPacks()
	{
		return null;
	}

	[Token(Token = "0x6000844")]
	[Address(RVA = "0x186272C", Offset = "0x186272C", VA = "0x186272C")]
	[DebuggerHidden]
	private IEnumerator CheckSalesCampaigns()
	{
		return null;
	}

	[Token(Token = "0x6000845")]
	[Address(RVA = "0x18627A0", Offset = "0x18627A0", VA = "0x18627A0")]
	[DebuggerHidden]
	private IEnumerator FallbackOnCheckSales()
	{
		return null;
	}

	[Token(Token = "0x6000846")]
	[Address(RVA = "0x1862814", Offset = "0x1862814", VA = "0x1862814")]
	private void FallbackNoSales()
	{
	}

	[Token(Token = "0x6000847")]
	[Address(RVA = "0x1862A3C", Offset = "0x1862A3C", VA = "0x1862A3C", Slot = "4")]
	public void OnEngagementRequestSucceeded(Engagement response)
	{
	}

	[Token(Token = "0x6000848")]
	[Address(RVA = "0x1862DE0", Offset = "0x1862DE0", VA = "0x1862DE0", Slot = "5")]
	public void OnEngagementRequestFailed(Exception e)
	{
	}
}
