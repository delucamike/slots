using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Bhvr;
using DeltaDNA;
using Il2CppDummyDll;
using MirrorsPlayer;
using UnityEngine.Events;

[Token(Token = "0x200004E")]
public class BackendManager : ManagerSingleton<BackendManager>
{
	[Token(Token = "0x200004F")]
	public static class CloudSaveService
	{
		[Token(Token = "0x4000167")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		private static List<Type> _localSaveTypes;

		[Token(Token = "0x4000168")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819848", Offset = "0x819848")]
		private static Predicate<State> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x4000169")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819858", Offset = "0x819858")]
		private static Predicate<State> _003C_003Ef__am_0024cache1;

		[Token(Token = "0x6000196")]
		[Address(RVA = "0x18E2110", Offset = "0x18E2110", VA = "0x18E2110")]
		private static bool ShouldSaveToCloud(Type saveType)
		{
			return default;
		}

		[Token(Token = "0x6000197")]
		[Address(RVA = "0x18E21A4", Offset = "0x18E21A4", VA = "0x18E21A4")]
		public static void SaveToCloud([Optional] Action<bool, RequestErrorCode> onSaveComplete)
		{
		}

		[Token(Token = "0x6000198")]
		[Address(RVA = "0x18E2858", Offset = "0x18E2858", VA = "0x18E2858")]
		private static void OnCloudSaveLogin(bool loginSuccess, RequestErrorCode loginErrorCode, [Optional] Action<bool, RequestErrorCode> onSaveComplete)
		{
		}

		[Token(Token = "0x6000199")]
		[Address(RVA = "0x18E2CB8", Offset = "0x18E2CB8", VA = "0x18E2CB8")]
		public static void GetStatesToSave(out List<State> statesToSave)
		{
		}

		[Token(Token = "0x600019A")]
		[Address(RVA = "0x18E3040", Offset = "0x18E3040", VA = "0x18E3040")]
		public static void DirtyCloudSave()
		{
		}

		[Token(Token = "0x600019B")]
		[Address(RVA = "0x18E31B4", Offset = "0x18E31B4", VA = "0x18E31B4")]
		private static void OnSaveStatesDone(bool success, RequestErrorCode errorCode, List<State> states, [Optional] Action<bool, RequestErrorCode> onSaveComplete)
		{
		}

		[Token(Token = "0x600019C")]
		[Address(RVA = "0x18E2640", Offset = "0x18E2640", VA = "0x18E2640")]
		public static void LoadFromCloud([Optional][DefaultParameterValue(true)] bool resolveConflicts, [Optional] Action<bool, RequestErrorCode> onLoadComplete)
		{
		}

		[Token(Token = "0x600019D")]
		[Address(RVA = "0x18E3670", Offset = "0x18E3670", VA = "0x18E3670")]
		public static void SyncFromCloud([Optional][DefaultParameterValue(true)] bool resolveConflicts, [Optional] Action<bool, List<State>, RequestErrorCode> onLoadComplete)
		{
		}

		[Token(Token = "0x600019E")]
		[Address(RVA = "0x18E37A0", Offset = "0x18E37A0", VA = "0x18E37A0")]
		private static void OnCloudLoadLogin(bool loginSuccess, RequestErrorCode loginErrorCode, bool resolveConflicts, [Optional] Action<bool, RequestErrorCode> onLoadComplete)
		{
		}

		[Token(Token = "0x600019F")]
		[Address(RVA = "0x18E3B40", Offset = "0x18E3B40", VA = "0x18E3B40")]
		private static void OnLoadStatesDone(bool success, List<State> states, RequestErrorCode errorCode, Action<bool, RequestErrorCode> onLoadComplete, bool resolveConflicts = true)
		{
		}

		[Token(Token = "0x60001A0")]
		[Address(RVA = "0x18E4998", Offset = "0x18E4998", VA = "0x18E4998")]
		private static void BumpStatesVersion(List<State> states)
		{
		}

		[Token(Token = "0x60001A1")]
		[Address(RVA = "0x18E2434", Offset = "0x18E2434", VA = "0x18E2434")]
		private static bool IsKeyChainAndSaveCompatible()
		{
			return default;
		}

		[Token(Token = "0x60001A2")]
		[Address(RVA = "0x18E42E8", Offset = "0x18E42E8", VA = "0x18E42E8")]
		private static bool IsCloudSaveMoreAdvanced(List<State> states)
		{
			return default;
		}

		[Token(Token = "0x60001A3")]
		[Address(RVA = "0x18E4C3C", Offset = "0x18E4C3C", VA = "0x18E4C3C")]
		public static void ClearCloudSave(bool saveGame, [Optional] Action<bool, RequestErrorCode> onClearComplete)
		{
		}

		[Token(Token = "0x60001A5")]
		[Address(RVA = "0x18E4E64", Offset = "0x18E4E64", VA = "0x18E4E64")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819868", Offset = "0x819868")]
		private static bool _003CIsCloudSaveMoreAdvanced_003Em__0(State x)
		{
			return default;
		}

		[Token(Token = "0x60001A6")]
		[Address(RVA = "0x18E4F2C", Offset = "0x18E4F2C", VA = "0x18E4F2C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819878", Offset = "0x819878")]
		private static bool _003CIsCloudSaveMoreAdvanced_003Em__1(State x)
		{
			return default;
		}
	}

	[Token(Token = "0x2000050")]
	public static class LoginFlowService
	{
		[Token(Token = "0x400016A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819918", Offset = "0x819918")]
		private static Action<bool, RequestErrorCode> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x400016B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819928", Offset = "0x819928")]
		private static Action<bool, RequestErrorCode> _003C_003Ef__am_0024cache1;

		[Token(Token = "0x400016C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819938", Offset = "0x819938")]
		private static Action<MessageBoxPanel> _003C_003Ef__am_0024cache2;

		[Token(Token = "0x60001A7")]
		[Address(RVA = "0x190A6BC", Offset = "0x190A6BC", VA = "0x190A6BC")]
		public static void HandleLoginExpired()
		{
		}

		[Token(Token = "0x60001A8")]
		[Address(RVA = "0x190A944", Offset = "0x190A944", VA = "0x190A944")]
		public static void LogoutAndResetGame()
		{
		}

		[Token(Token = "0x60001A9")]
		[Address(RVA = "0x190AB00", Offset = "0x190AB00", VA = "0x190AB00")]
		public static void LogoutSocialAndResetGame()
		{
		}

		[Token(Token = "0x60001AA")]
		[Address(RVA = "0x190A9E0", Offset = "0x190A9E0", VA = "0x190A9E0")]
		public static void LogoutGuestAndResetGame()
		{
		}

		[Token(Token = "0x60001AB")]
		[Address(RVA = "0x190ACC0", Offset = "0x190ACC0", VA = "0x190ACC0")]
		public static void UISocialLogin([Optional] Action<bool> onLoginFinished)
		{
		}

		[Token(Token = "0x60001AC")]
		[Address(RVA = "0x190ADF4", Offset = "0x190ADF4", VA = "0x190ADF4")]
		public static void LinkGuestAndSocialAccount([Optional] Action<bool, RequestErrorCode> onLinkComplete)
		{
		}

		[Token(Token = "0x60001AD")]
		[Address(RVA = "0x190AF9C", Offset = "0x190AF9C", VA = "0x190AF9C")]
		public static void LoginFailForceReload()
		{
		}

		[Token(Token = "0x60001AE")]
		[Address(RVA = "0x190B094", Offset = "0x190B094", VA = "0x190B094")]
		public static void OnFriendsListEvent(bool success, List<Friend> friendList, RequestErrorCode errorCode)
		{
		}

		[Token(Token = "0x60001AF")]
		[Address(RVA = "0x190B6C8", Offset = "0x190B6C8", VA = "0x190B6C8")]
		private static void LoginSocialAndLoadGame(Action<bool, RequestErrorCode> onLoginDone)
		{
		}

		[Token(Token = "0x60001B0")]
		[Address(RVA = "0x190B7EC", Offset = "0x190B7EC", VA = "0x190B7EC")]
		public static bool IsLoggedIn()
		{
			return default;
		}

		[Token(Token = "0x60001B1")]
		[Address(RVA = "0x190B824", Offset = "0x190B824", VA = "0x190B824")]
		private static void OnSocialLoginSuccess(bool success, RequestErrorCode errorCode, Action<bool, RequestErrorCode> onLinkComplete)
		{
		}

		[Token(Token = "0x60001B2")]
		[Address(RVA = "0x190B914", Offset = "0x190B914", VA = "0x190B914")]
		private static void OnSocialLoginFail(Action<bool, RequestErrorCode> onLinkComplete)
		{
		}

		[Token(Token = "0x60001B3")]
		[Address(RVA = "0x190B9EC", Offset = "0x190B9EC", VA = "0x190B9EC")]
		private static void PostUISocialLogin()
		{
		}

		[Token(Token = "0x60001B4")]
		[Address(RVA = "0x190B3C0", Offset = "0x190B3C0", VA = "0x190B3C0")]
		private static void UpdateFriendList(Friend friend)
		{
		}

		[Token(Token = "0x60001B5")]
		[Address(RVA = "0x190BAB8", Offset = "0x190BAB8", VA = "0x190BAB8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819948", Offset = "0x819948")]
		private static void _003CLogoutSocialAndResetGame_003Em__0(bool logoutSucces, RequestErrorCode errorCode)
		{
		}

		[Token(Token = "0x60001B6")]
		[Address(RVA = "0x190BC3C", Offset = "0x190BC3C", VA = "0x190BC3C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819958", Offset = "0x819958")]
		private static void _003CLogoutGuestAndResetGame_003Em__1(bool logoutSucces, RequestErrorCode errorCode)
		{
		}

		[Token(Token = "0x60001B7")]
		[Address(RVA = "0x190BD10", Offset = "0x190BD10", VA = "0x190BD10")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819968", Offset = "0x819968")]
		private static void _003CLoginFailForceReload_003Em__2(MessageBoxPanel panel)
		{
		}
	}

	[Token(Token = "0x2000051")]
	public static class MessagingService
	{
		[Token(Token = "0x400016D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8199C8", Offset = "0x8199C8")]
		private static MirrorsSdk.OnBasicCallback _003C_003Ef__mg_0024cache0;

		[Token(Token = "0x400016E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8199D8", Offset = "0x8199D8")]
		private static MirrorsSdk.OnBasicCallback _003C_003Ef__mg_0024cache1;

		[Token(Token = "0x60001B8")]
		[Address(RVA = "0x190DC4C", Offset = "0x190DC4C", VA = "0x190DC4C")]
		public static void SendGift(List<string> socialIDs, List<string> mirrorsIDs, string giftItemID, string giftSubject, [Optional] Action<bool> callbackResult)
		{
		}

		[Token(Token = "0x60001B9")]
		[Address(RVA = "0x190DEA0", Offset = "0x190DEA0", VA = "0x190DEA0")]
		public static void OnPostMessageDone(bool success, RequestErrorCode errorCode)
		{
		}

		[Token(Token = "0x60001BA")]
		[Address(RVA = "0x190E0EC", Offset = "0x190E0EC", VA = "0x190E0EC")]
		public static bool CheckGiftCooldown(string mirrorsId)
		{
			return default;
		}
	}

	[Token(Token = "0x2000052")]
	public class LimitedQuantityBackendManager : IDeltaDNAListener
	{
		[Token(Token = "0x2000A60")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819A80", Offset = "0x819A80")]
		private sealed class _003CStartLimitedQuantityCounterRequest_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
		{
			[Token(Token = "0x40033E5")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal LimitedQuantityBackendManager _0024this;

			[Token(Token = "0x40033E6")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			internal object _0024current;

			[Token(Token = "0x40033E7")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
			internal bool _0024disposing;

			[Token(Token = "0x40033E8")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
			internal int _0024PC;

			[Token(Token = "0x170008EB")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
			{
				[Token(Token = "0x60048D4")]
				[Address(RVA = "0x190A634", Offset = "0x190A634", VA = "0x190A634", Slot = "8")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x170008EC")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x60048D5")]
				[Address(RVA = "0x190A63C", Offset = "0x190A63C", VA = "0x190A63C", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x60048D2")]
			[Address(RVA = "0x1909ABC", Offset = "0x1909ABC", VA = "0x1909ABC")]
			[DebuggerHidden]
			public _003CStartLimitedQuantityCounterRequest_003Ec__Iterator0()
			{
			}

			[Token(Token = "0x60048D3")]
			[Address(RVA = "0x190A46C", Offset = "0x190A46C", VA = "0x190A46C", Slot = "5")]
			public bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x60048D6")]
			[Address(RVA = "0x190A644", Offset = "0x190A644", VA = "0x190A644", Slot = "7")]
			[DebuggerHidden]
			public void Dispose()
			{
			}

			[Token(Token = "0x60048D7")]
			[Address(RVA = "0x190A658", Offset = "0x190A658", VA = "0x190A658", Slot = "6")]
			[DebuggerHidden]
			public void Reset()
			{
			}
		}

		[Token(Token = "0x400016F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8199F8", Offset = "0x8199F8")]
		[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8199F8", Offset = "0x8199F8")]
		private Action<bool> m_OnLimitedQuantityReceived;

		[Token(Token = "0x4000170")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819A34", Offset = "0x819A34")]
		[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x819A34", Offset = "0x819A34")]
		private Action m_OnQuantityDecreased;

		[Token(Token = "0x4000171")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public int CurrentCounterMaximum;

		[Token(Token = "0x4000172")]
		public const int kErrorQuantity = 404;

		[Token(Token = "0x4000173")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		private string _currentLimitedOfferCounterId;

		[Token(Token = "0x4000174")]
		private const string _kEventIDParameter = "specialEventID";

		[Token(Token = "0x4000175")]
		private const string _kSaleEventName = "IAP";

		[Token(Token = "0x4000176")]
		private const string _kLimitedSaleEventName = "LIMITED";

		[Token(Token = "0x4000177")]
		private const string _kCounterId = "counterId";

		[Token(Token = "0x4000178")]
		private const string _kParameter = "parameters";

		[Token(Token = "0x4000179")]
		private const string _kCounterMaxValue = "counterMaxValue";

		[Token(Token = "0x400017A")]
		private const string _kDisableDateKey = "eventInactiveDate";

		[Token(Token = "0x400017B")]
		private const string _kEndDateKey = "endTime";

		[Token(Token = "0x400017C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		private int _cachedQuantityLeft;

		[Token(Token = "0x400017D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x34")]
		private int _cachedMaxQuantity;

		[Token(Token = "0x400017E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		private DateTime _disableDate;

		[Token(Token = "0x400017F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		private DateTime _endDate;

		[Token(Token = "0x4000180")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		private bool _eventReceived;

		[Token(Token = "0x4000181")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x59")]
		private bool _lastGetQuantityRequestSucceeded;

		[Token(Token = "0x4000182")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
		private SimpleRoutine _limitedQuantityRequestRoutine;

		[Token(Token = "0x17000029")]
		public int CachedQuantityLeft
		{
			[Token(Token = "0x60001C0")]
			[Address(RVA = "0x1909A0C", Offset = "0x1909A0C", VA = "0x1909A0C")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x1700002A")]
		public int CachedMaxQuantity
		{
			[Token(Token = "0x60001C1")]
			[Address(RVA = "0x1909A14", Offset = "0x1909A14", VA = "0x1909A14")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x1700002B")]
		public DateTime DisableDate
		{
			[Token(Token = "0x60001C2")]
			[Address(RVA = "0x1909A1C", Offset = "0x1909A1C", VA = "0x1909A1C")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x1700002C")]
		public DateTime EndDate
		{
			[Token(Token = "0x60001C3")]
			[Address(RVA = "0x1909A28", Offset = "0x1909A28", VA = "0x1909A28")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x1700002D")]
		public bool CanDisplayCounter
		{
			[Token(Token = "0x60001C4")]
			[Address(RVA = "0x1909A34", Offset = "0x1909A34", VA = "0x1909A34")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x14000004")]
		public event Action<bool> OnLimitedQuantityReceived
		{
			[Token(Token = "0x60001BC")]
			[Address(RVA = "0x190966C", Offset = "0x190966C", VA = "0x190966C")]
			add
			{
			}
			[Token(Token = "0x60001BD")]
			[Address(RVA = "0x1909754", Offset = "0x1909754", VA = "0x1909754")]
			remove
			{
			}
		}

		[Token(Token = "0x14000005")]
		public event Action OnQuantityDecreased
		{
			[Token(Token = "0x60001BE")]
			[Address(RVA = "0x190983C", Offset = "0x190983C", VA = "0x190983C")]
			add
			{
			}
			[Token(Token = "0x60001BF")]
			[Address(RVA = "0x1909924", Offset = "0x1909924", VA = "0x1909924")]
			remove
			{
			}
		}

		[Token(Token = "0x60001BB")]
		[Address(RVA = "0x190965C", Offset = "0x190965C", VA = "0x190965C")]
		public LimitedQuantityBackendManager()
		{
		}

		[Token(Token = "0x60001C5")]
		[Address(RVA = "0x1909A50", Offset = "0x1909A50", VA = "0x1909A50")]
		[DebuggerHidden]
		private IEnumerator StartLimitedQuantityCounterRequest()
		{
			return null;
		}

		[Token(Token = "0x60001C6")]
		[Address(RVA = "0x1909AC4", Offset = "0x1909AC4", VA = "0x1909AC4")]
		private void GetQuantityLeft()
		{
		}

		[Token(Token = "0x60001C7")]
		[Address(RVA = "0x1909BEC", Offset = "0x1909BEC", VA = "0x1909BEC")]
		private void OnQuantityLeftRequestFinished(RequestResult result, LimitedQuantityRequests.GetQuantityLeftRequest request)
		{
		}

		[Token(Token = "0x60001C8")]
		[Address(RVA = "0x1909D88", Offset = "0x1909D88", VA = "0x1909D88")]
		public void DecreaseQuantityLeftRequest()
		{
		}

		[Token(Token = "0x60001C9")]
		[Address(RVA = "0x1909EB0", Offset = "0x1909EB0", VA = "0x1909EB0")]
		private void OnDecreaseQuantityRequestFinished(RequestResult result, LimitedQuantityRequests.DecreaseQuantityLeftRequest request)
		{
		}

		[Token(Token = "0x60001CA")]
		[Address(RVA = "0x1909EF8", Offset = "0x1909EF8", VA = "0x1909EF8")]
		public void StopLimitedQuantityCounterRequestCoroutine()
		{
		}

		[Token(Token = "0x60001CB")]
		[Address(RVA = "0x1909F28", Offset = "0x1909F28", VA = "0x1909F28", Slot = "4")]
		public void OnEngagementRequestSucceeded(Engagement response)
		{
		}

		[Token(Token = "0x60001CC")]
		[Address(RVA = "0x190A468", Offset = "0x190A468", VA = "0x190A468", Slot = "5")]
		public void OnEngagementRequestFailed(Exception e)
		{
		}
	}

	[Token(Token = "0x2000054")]
	public static class VersionCheckingService
	{
		[Token(Token = "0x2000A61")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819B10", Offset = "0x819B10")]
		private sealed class _003CCheckApplicationVersionAsync_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
		{
			[Token(Token = "0x2000A65")]
			private sealed class _003CCheckApplicationVersionAsync_003Ec__AnonStorey1
			{
				[Token(Token = "0x40033F1")]
				[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
				internal bool isDone;

				[Token(Token = "0x60048E7")]
				[Address(RVA = "0x190FCC4", Offset = "0x190FCC4", VA = "0x190FCC4")]
				public _003CCheckApplicationVersionAsync_003Ec__AnonStorey1()
				{
				}

				[Token(Token = "0x60048E8")]
				[Address(RVA = "0x190FD54", Offset = "0x190FD54", VA = "0x190FD54")]
				internal void _003C_003Em__0()
				{
				}
			}

			[Token(Token = "0x40033E9")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal object _0024current;

			[Token(Token = "0x40033EA")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			internal bool _0024disposing;

			[Token(Token = "0x40033EB")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
			internal int _0024PC;

			[Token(Token = "0x40033EC")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
			private _003CCheckApplicationVersionAsync_003Ec__AnonStorey1 _0024locvar0;

			[Token(Token = "0x170008ED")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
			{
				[Token(Token = "0x60048DA")]
				[Address(RVA = "0x190FCCC", Offset = "0x190FCCC", VA = "0x190FCCC", Slot = "8")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x170008EE")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x60048DB")]
				[Address(RVA = "0x190FCD4", Offset = "0x190FCD4", VA = "0x190FCD4", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x60048D8")]
			[Address(RVA = "0x190E830", Offset = "0x190E830", VA = "0x190E830")]
			[DebuggerHidden]
			public _003CCheckApplicationVersionAsync_003Ec__Iterator0()
			{
			}

			[Token(Token = "0x60048D9")]
			[Address(RVA = "0x190FB90", Offset = "0x190FB90", VA = "0x190FB90", Slot = "5")]
			public bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x60048DC")]
			[Address(RVA = "0x190FCDC", Offset = "0x190FCDC", VA = "0x190FCDC", Slot = "7")]
			[DebuggerHidden]
			public void Dispose()
			{
			}

			[Token(Token = "0x60048DD")]
			[Address(RVA = "0x190FCF0", Offset = "0x190FCF0", VA = "0x190FCF0", Slot = "6")]
			[DebuggerHidden]
			public void Reset()
			{
			}
		}

		[Token(Token = "0x4000187")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819AE0", Offset = "0x819AE0")]
		private static UnityAction _003C_003Ef__am_0024cache0;

		[Token(Token = "0x60001CD")]
		[Address(RVA = "0x190E7D4", Offset = "0x190E7D4", VA = "0x190E7D4")]
		[DebuggerHidden]
		public static IEnumerator CheckApplicationVersionAsync()
		{
			return null;
		}

		[Token(Token = "0x60001CE")]
		[Address(RVA = "0x190E838", Offset = "0x190E838", VA = "0x190E838")]
		public static void CheckApplicationVersion([Optional] Action onComplete)
		{
		}

		[Token(Token = "0x60001CF")]
		[Address(RVA = "0x190E950", Offset = "0x190E950", VA = "0x190E950")]
		public static void GetVersionState(Action<bool, bool, ApplicationVersionState> onComplete)
		{
		}

		[Token(Token = "0x60001D0")]
		[Address(RVA = "0x190EABC", Offset = "0x190EABC", VA = "0x190EABC")]
		private static void OnVersionConfigReceive(bool success, string latestVersion, string minimalVersion, Action<bool, bool, ApplicationVersionState> onComplete)
		{
		}

		[Token(Token = "0x60001D1")]
		[Address(RVA = "0x190F030", Offset = "0x190F030", VA = "0x190F030")]
		public static void GoToStore()
		{
		}

		[Token(Token = "0x60001D2")]
		[Address(RVA = "0x190F034", Offset = "0x190F034", VA = "0x190F034")]
		private static void ShowMinimumApplicationVersionNotMetPopup()
		{
		}

		[Token(Token = "0x60001D3")]
		[Address(RVA = "0x190F40C", Offset = "0x190F40C", VA = "0x190F40C")]
		private static void ShowLatestApplicationVersionNotMetPopup([Optional] Action onComplete)
		{
		}

		[Token(Token = "0x60001D4")]
		[Address(RVA = "0x190EDAC", Offset = "0x190EDAC", VA = "0x190EDAC")]
		public static int CompareVersion(string firstVersion, string secondVersion, bool checkLength = true)
		{
			return default;
		}

		[Token(Token = "0x60001D5")]
		[Address(RVA = "0x190F92C", Offset = "0x190F92C", VA = "0x190F92C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819B00", Offset = "0x819B00")]
		private static void _003CShowMinimumApplicationVersionNotMetPopup_003Em__0()
		{
		}
	}

	[Token(Token = "0x2000A4D")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819BE0", Offset = "0x819BE0")]
	private sealed class _003CResetKillSwitchCoroutine_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40033BF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal Action onResetDone;

		[Token(Token = "0x40033C0")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40033C1")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40033C2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x170008E9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60048A2")]
			[Address(RVA = "0x18E1D60", Offset = "0x18E1D60", VA = "0x18E1D60", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170008EA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60048A3")]
			[Address(RVA = "0x18E1D68", Offset = "0x18E1D68", VA = "0x18E1D68", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60048A0")]
		[Address(RVA = "0x18E159C", Offset = "0x18E159C", VA = "0x18E159C")]
		[DebuggerHidden]
		public _003CResetKillSwitchCoroutine_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60048A1")]
		[Address(RVA = "0x18E1C4C", Offset = "0x18E1C4C", VA = "0x18E1C4C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60048A4")]
		[Address(RVA = "0x18E1D70", Offset = "0x18E1D70", VA = "0x18E1D70", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60048A5")]
		[Address(RVA = "0x18E1D84", Offset = "0x18E1D84", VA = "0x18E1D84", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000152")]
	public const float kResetKillSwitchDelay = 3f;

	[Token(Token = "0x4000155")]
	public const string kGuestUsernameKey = "FB_GuestLogin_name";

	[Token(Token = "0x4000156")]
	private const string _kPopupResolveLoginKey = "Popup_Resolve_Login_title";

	[Token(Token = "0x4000157")]
	private const string _kPopupLoginTextKey = "Popup_Resolve_Login_desc";

	[Token(Token = "0x4000158")]
	private const string _kPopupFirstLoginTitleKey = "Popup_FB_FirstLogin_title";

	[Token(Token = "0x4000159")]
	private const string _kPopupFirstLoginDescKey = "Popup_FB_FirstLogin_desc";

	[Token(Token = "0x400015A")]
	private const string _kBtnYesKey = "btn_yes";

	[Token(Token = "0x400015B")]
	private const string _kBtNoKey = "btn_no";

	[Token(Token = "0x400015C")]
	private const string _kBtnOkKey = "btn_ok";

	[Token(Token = "0x400015E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819700", Offset = "0x819700")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x819700", Offset = "0x819700")]
	private static Action m_OnFacebookLogin;

	[Token(Token = "0x400015F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81973C", Offset = "0x81973C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81973C", Offset = "0x81973C")]
	private static Action m_OnFacebookLogout;

	[Token(Token = "0x4000160")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	private LimitedQuantityBackendManager _limitedQuantityOfferBackendManager;

	[Token(Token = "0x4000161")]
	private const string kLatestVersionKey = "LatestApplicationVersion";

	[Token(Token = "0x4000162")]
	private const string kMinimalVersionKey = "MinimalApplicationVersion";

	[Token(Token = "0x4000163")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	private static bool _isShowingVersionPopup;

	[Token(Token = "0x4000164")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819778", Offset = "0x819778")]
	private static Action _003C_003Ef__am_0024cache0;

	[Token(Token = "0x4000165")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819788", Offset = "0x819788")]
	private static MirrorsSdk.OnFriendsListCallback _003C_003Ef__mg_0024cache0;

	[Token(Token = "0x4000166")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819798", Offset = "0x819798")]
	private static MirrorsSdk.OnFriendsListCallback _003C_003Ef__mg_0024cache1;

	[Token(Token = "0x17000022")]
	[field: Token(Token = "0x4000153")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81964C", Offset = "0x81964C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81964C", Offset = "0x81964C")]
	public bool IsHandlingCloudSave
	{
		[Token(Token = "0x6000169")]
		[Address(RVA = "0x18DF828", Offset = "0x18DF828", VA = "0x18DF828")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8197A8", Offset = "0x8197A8")]
		get
		{
			return default;
		}
		[Token(Token = "0x600016A")]
		[Address(RVA = "0x18DF830", Offset = "0x18DF830", VA = "0x18DF830")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8197B8", Offset = "0x8197B8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000023")]
	[field: Token(Token = "0x4000154")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x19")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819688", Offset = "0x819688")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x819688", Offset = "0x819688")]
	public bool IsLoggingIn
	{
		[Token(Token = "0x600016B")]
		[Address(RVA = "0x18DF83C", Offset = "0x18DF83C", VA = "0x18DF83C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8197C8", Offset = "0x8197C8")]
		get
		{
			return default;
		}
		[Token(Token = "0x600016C")]
		[Address(RVA = "0x18DF844", Offset = "0x18DF844", VA = "0x18DF844")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8197D8", Offset = "0x8197D8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000024")]
	public bool IsBusy
	{
		[Token(Token = "0x600016D")]
		[Address(RVA = "0x18DF850", Offset = "0x18DF850", VA = "0x18DF850")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000025")]
	public static MirrorsConst.GamePlatforms PlatformKey
	{
		[Token(Token = "0x600016E")]
		[Address(RVA = "0x18DF86C", Offset = "0x18DF86C", VA = "0x18DF86C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000026")]
	public LoginMode CurrentLoginMode
	{
		[Token(Token = "0x6000182")]
		[Address(RVA = "0x18E15A4", Offset = "0x18E15A4", VA = "0x18E15A4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000027")]
	[field: Token(Token = "0x400015D")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8196C4", Offset = "0x8196C4")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8196C4", Offset = "0x8196C4")]
	public string ExpiredMirrorsId
	{
		[Token(Token = "0x6000183")]
		[Address(RVA = "0x18E15DC", Offset = "0x18E15DC", VA = "0x18E15DC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8197F8", Offset = "0x8197F8")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000184")]
		[Address(RVA = "0x18E15E4", Offset = "0x18E15E4", VA = "0x18E15E4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819808", Offset = "0x819808")]
		private set
		{
		}
	}

	[Token(Token = "0x17000028")]
	public LimitedQuantityBackendManager LimitedQuantityOfferBackendManager
	{
		[Token(Token = "0x600018D")]
		[Address(RVA = "0x18E1ADC", Offset = "0x18E1ADC", VA = "0x18E1ADC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x14000002")]
	public static event Action OnFacebookLogin
	{
		[Token(Token = "0x6000185")]
		[Address(RVA = "0x18E15EC", Offset = "0x18E15EC", VA = "0x18E15EC")]
		add
		{
		}
		[Token(Token = "0x6000186")]
		[Address(RVA = "0x18E1728", Offset = "0x18E1728", VA = "0x18E1728")]
		remove
		{
		}
	}

	[Token(Token = "0x14000003")]
	public static event Action OnFacebookLogout
	{
		[Token(Token = "0x6000187")]
		[Address(RVA = "0x18E1864", Offset = "0x18E1864", VA = "0x18E1864")]
		add
		{
		}
		[Token(Token = "0x6000188")]
		[Address(RVA = "0x18E19A0", Offset = "0x18E19A0", VA = "0x18E19A0")]
		remove
		{
		}
	}

	[Token(Token = "0x6000168")]
	[Address(RVA = "0x18DF7B8", Offset = "0x18DF7B8", VA = "0x18DF7B8")]
	public BackendManager()
	{
	}

	[Token(Token = "0x600016F")]
	[Address(RVA = "0x18DF874", Offset = "0x18DF874", VA = "0x18DF874")]
	public void ShowAccountResetPopup()
	{
	}

	[Token(Token = "0x6000170")]
	[Address(RVA = "0x18DFBEC", Offset = "0x18DFBEC", VA = "0x18DFBEC")]
	public void ShowOfflineLogoutPopup()
	{
	}

	[Token(Token = "0x6000171")]
	[Address(RVA = "0x18E00C0", Offset = "0x18E00C0", VA = "0x18E00C0")]
	public void ShowGoOnlineToPlayPopup([Optional] Action onGoOnline)
	{
	}

	[Token(Token = "0x6000172")]
	[Address(RVA = "0x18E0248", Offset = "0x18E0248", VA = "0x18E0248")]
	public void ShowCantLoginPopup(Action<MessageBoxPanel> onProceed)
	{
	}

	[Token(Token = "0x6000173")]
	[Address(RVA = "0x18E05D4", Offset = "0x18E05D4", VA = "0x18E05D4")]
	public void ShowMustGoOnlineToClaimBoxesPopup([Optional] Action onGoOnline, [Optional] Action onCancel)
	{
	}

	[Token(Token = "0x6000174")]
	[Address(RVA = "0x18E0798", Offset = "0x18E0798", VA = "0x18E0798")]
	public void ShowMustGoOnlineToSpendHardCurrency([Optional] Action onGoOnline, [Optional] Action onCancel)
	{
	}

	[Token(Token = "0x6000175")]
	[Address(RVA = "0x18E095C", Offset = "0x18E095C", VA = "0x18E095C")]
	public void ShowMustGoOnlineToCompleteAPurchase([Optional] Action onGoOnline, [Optional] Action onCancel)
	{
	}

	[Token(Token = "0x6000176")]
	[Address(RVA = "0x18E0B20", Offset = "0x18E0B20", VA = "0x18E0B20")]
	public void ShowMustGoOnlineToRedeemCoupon([Optional] Action onGoOnline, [Optional] Action onCancel)
	{
	}

	[Token(Token = "0x6000177")]
	[Address(RVA = "0x18E0CE4", Offset = "0x18E0CE4", VA = "0x18E0CE4")]
	public void ShowServiceUnavailablePopup(string messageLocKey, [Optional] Action onRetry, [Optional] Action onCancel)
	{
	}

	[Token(Token = "0x6000178")]
	[Address(RVA = "0x18E0F20", Offset = "0x18E0F20", VA = "0x18E0F20")]
	public void ShowUncancellableServiceUnavailablePopup(string messageLocKey, [Optional] Action onRetry)
	{
	}

	[Token(Token = "0x6000179")]
	[Address(RVA = "0x18DD448", Offset = "0x18DD448", VA = "0x18DD448")]
	public static void CheckInternetAvailability(Action<bool> callback)
	{
	}

	[Token(Token = "0x600017A")]
	[Address(RVA = "0x18E0F2C", Offset = "0x18E0F2C", VA = "0x18E0F2C", Slot = "4")]
	protected override void Start()
	{
	}

	[Token(Token = "0x600017B")]
	[Address(RVA = "0x18E117C", Offset = "0x18E117C", VA = "0x18E117C", Slot = "7")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x600017C")]
	[Address(RVA = "0x18E1420", Offset = "0x18E1420", VA = "0x18E1420")]
	protected void OnApplicationPause(bool paused)
	{
	}

	[Token(Token = "0x600017D")]
	[Address(RVA = "0x18E14FC", Offset = "0x18E14FC", VA = "0x18E14FC")]
	private void TimedResetKillSwitch([Optional] Action onResetDone)
	{
	}

	[Token(Token = "0x600017E")]
	[Address(RVA = "0x18E1530", Offset = "0x18E1530", VA = "0x18E1530")]
	[DebuggerHidden]
	private IEnumerator ResetKillSwitchCoroutine([Optional] Action onResetDone)
	{
		return null;
	}

	[Token(Token = "0x600017F")]
	[Address(RVA = "0x18E1494", Offset = "0x18E1494", VA = "0x18E1494")]
	private static void ResetKillSwitch()
	{
	}

	[Token(Token = "0x6000180")]
	[Address(RVA = "0x18E103C", Offset = "0x18E103C", VA = "0x18E103C")]
	public void BindCloudSaveService()
	{
	}

	[Token(Token = "0x6000181")]
	[Address(RVA = "0x18E12A8", Offset = "0x18E12A8", VA = "0x18E12A8")]
	public void UnBindCloudSaveService()
	{
	}

	[Token(Token = "0x6000189")]
	[Address(RVA = "0x18E1040", Offset = "0x18E1040", VA = "0x18E1040")]
	public void BindLoginFlowService()
	{
	}

	[Token(Token = "0x600018A")]
	[Address(RVA = "0x18E12AC", Offset = "0x18E12AC", VA = "0x18E12AC")]
	public void UnBindLoginFlowService()
	{
	}

	[Token(Token = "0x600018B")]
	[Address(RVA = "0x18E1038", Offset = "0x18E1038", VA = "0x18E1038")]
	public void BindMessagingService()
	{
	}

	[Token(Token = "0x600018C")]
	[Address(RVA = "0x18E12A4", Offset = "0x18E12A4", VA = "0x18E12A4")]
	public void UnBindMessagingService()
	{
	}

	[Token(Token = "0x600018E")]
	[Address(RVA = "0x18E0F88", Offset = "0x18E0F88", VA = "0x18E0F88")]
	public void BindRequestService()
	{
	}

	[Token(Token = "0x600018F")]
	[Address(RVA = "0x18E11D8", Offset = "0x18E11D8", VA = "0x18E11D8")]
	public void UnBindRequestService()
	{
	}

	[Token(Token = "0x6000190")]
	[Address(RVA = "0x18E1178", Offset = "0x18E1178", VA = "0x18E1178")]
	public void BindVersionCheckingService()
	{
	}

	[Token(Token = "0x6000191")]
	[Address(RVA = "0x18E141C", Offset = "0x18E141C", VA = "0x18E141C")]
	public void UnBindVersionCheckingService()
	{
	}

	[Token(Token = "0x6000193")]
	[Address(RVA = "0x18E1BAC", Offset = "0x18E1BAC", VA = "0x18E1BAC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819818", Offset = "0x819818")]
	private static void _003CShowGoOnlineToPlayPopup_003Em__0()
	{
	}

	[Token(Token = "0x6000194")]
	[Address(RVA = "0x18E1BB8", Offset = "0x18E1BB8", VA = "0x18E1BB8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819828", Offset = "0x819828")]
	private static void _003COnFacebookLogin_003Em__1()
	{
	}

	[Token(Token = "0x6000195")]
	[Address(RVA = "0x18E1BBC", Offset = "0x18E1BBC", VA = "0x18E1BBC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x819838", Offset = "0x819838")]
	private static void _003COnFacebookLogout_003Em__2()
	{
	}
}
