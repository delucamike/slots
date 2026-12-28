using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001A5")]
public class SubscriptionManager : MonoBehaviour
{
	[Token(Token = "0x2000AF2")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821284", Offset = "0x821284")]
	private sealed class _003CDisplayForceSubscriptionTrialAfterLevelUp_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400364A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal SubscriptionManager _0024this;

		[Token(Token = "0x400364B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x400364C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x400364D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000981")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004B3F")]
			[Address(RVA = "0xA42394", Offset = "0xA42394", VA = "0xA42394", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000982")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004B40")]
			[Address(RVA = "0xA4239C", Offset = "0xA4239C", VA = "0xA4239C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004B3D")]
		[Address(RVA = "0xA40E8C", Offset = "0xA40E8C", VA = "0xA40E8C")]
		[DebuggerHidden]
		public _003CDisplayForceSubscriptionTrialAfterLevelUp_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004B3E")]
		[Address(RVA = "0xA42128", Offset = "0xA42128", VA = "0xA42128", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004B41")]
		[Address(RVA = "0xA423A4", Offset = "0xA423A4", VA = "0xA423A4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004B42")]
		[Address(RVA = "0xA423B8", Offset = "0xA423B8", VA = "0xA423B8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000AF3")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8212E4", Offset = "0x8212E4")]
	private sealed class _003CPlayAutoIncreaseAnim_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400364E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal SubscriptionManager _0024this;

		[Token(Token = "0x400364F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003650")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003651")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000983")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004B45")]
			[Address(RVA = "0xA42520", Offset = "0xA42520", VA = "0xA42520", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000984")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004B46")]
			[Address(RVA = "0xA42528", Offset = "0xA42528", VA = "0xA42528", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004B43")]
		[Address(RVA = "0xA41754", Offset = "0xA41754", VA = "0xA41754")]
		[DebuggerHidden]
		public _003CPlayAutoIncreaseAnim_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004B44")]
		[Address(RVA = "0xA4241C", Offset = "0xA4241C", VA = "0xA4241C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004B47")]
		[Address(RVA = "0xA42530", Offset = "0xA42530", VA = "0xA42530", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004B48")]
		[Address(RVA = "0xA42544", Offset = "0xA42544", VA = "0xA42544", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000AF4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821344", Offset = "0x821344")]
	private sealed class _003CAnimateLongValue_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003652")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal long increase;

		[Token(Token = "0x4003653")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal float duration;

		[Token(Token = "0x4003654")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
		internal float _003Cspeed_003E__0;

		[Token(Token = "0x4003655")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal float _003Ctime_003E__0;

		[Token(Token = "0x4003656")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal long _003Cdelta_003E__0;

		[Token(Token = "0x4003657")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal float _003CdeltaTime_003E__0;

		[Token(Token = "0x4003658")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		internal Reference<long> valueToMove;

		[Token(Token = "0x4003659")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		internal Action<long> onUpdate;

		[Token(Token = "0x400365A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		internal object _0024current;

		[Token(Token = "0x400365B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		internal bool _0024disposing;

		[Token(Token = "0x400365C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x54")]
		internal int _0024PC;

		[Token(Token = "0x17000985")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004B4B")]
			[Address(RVA = "0xA420A0", Offset = "0xA420A0", VA = "0xA420A0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000986")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004B4C")]
			[Address(RVA = "0xA420A8", Offset = "0xA420A8", VA = "0xA420A8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004B49")]
		[Address(RVA = "0xA41CCC", Offset = "0xA41CCC", VA = "0xA41CCC")]
		[DebuggerHidden]
		public _003CAnimateLongValue_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004B4A")]
		[Address(RVA = "0xA41EA8", Offset = "0xA41EA8", VA = "0xA41EA8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004B4D")]
		[Address(RVA = "0xA420B0", Offset = "0xA420B0", VA = "0xA420B0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004B4E")]
		[Address(RVA = "0xA420C4", Offset = "0xA420C4", VA = "0xA420C4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40007D3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	public static Bhvr.Debug.ToggleLogStyle SubscriptionLog;

	[Token(Token = "0x40007D4")]
	public const int kSubscriptionTimeStampDefaultValue = 0;

	[Token(Token = "0x40007D5")]
	public const int kSubscriptionTimeStampResetValue = 1;

	[Token(Token = "0x40007D6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	private DateTime _subscriptionDateTimeDefault;

	[Token(Token = "0x40007D7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	private DateTime _subscriptionDateTimeReset;

	[Token(Token = "0x40007D8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	private static SubscriptionManager _kInstance;

	[Token(Token = "0x40007D9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8211A0", Offset = "0x8211A0")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8211A0", Offset = "0x8211A0")]
	private Action m_OnSubscriptionActivated;

	[Token(Token = "0x40007DA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8211DC", Offset = "0x8211DC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8211DC", Offset = "0x8211DC")]
	private Action m_OnTrialStarted;

	[Token(Token = "0x40007DB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821218", Offset = "0x821218")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x821218", Offset = "0x821218")]
	private Action m_OnTrialEnded;

	[Token(Token = "0x40007DC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	public Reference<long> DisplayedValue;

	[Token(Token = "0x40007DD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	private float _autoIncreaseAnimDuration;

	[Token(Token = "0x40007DE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
	private float _autoIncreaseAnimInterval;

	[Token(Token = "0x40007DF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	private float _coinsUpdateTimer;

	[Token(Token = "0x40007E0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
	private SimpleRoutine _autoIncreaseRoutine;

	[Token(Token = "0x40007E1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
	private bool _hasShownOfflinePopup;

	[Token(Token = "0x40007E2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x71")]
	private bool _trialPopupShown;

	[Token(Token = "0x40007E3")]
	private const string _kFreeTrialPopup = "Popup_Piggy_Trial";

	[Token(Token = "0x40007E4")]
	private const string _kPiggyConnectPopup = "Popup_Piggy_Connect";

	[Token(Token = "0x40007E5")]
	private const string _kPiggyExpiredPopup = "Popup_Piggy_Expired";

	[Token(Token = "0x40007E6")]
	private const string _kPiggyPlatformExpiredPopup = "Popup_Piggy_Expired_Platform";

	[Token(Token = "0x40007E7")]
	private const string _kPiggyTrialExpiredPopup = "Popup_Piggy_Expired_Trial";

	[Token(Token = "0x170000DD")]
	public DateTime SubscriptionDateTimeDefault
	{
		[Token(Token = "0x60008BA")]
		[Address(RVA = "0xA3FCDC", Offset = "0xA3FCDC", VA = "0xA3FCDC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000DE")]
	public DateTime SubscriptionDateTimeReset
	{
		[Token(Token = "0x60008BB")]
		[Address(RVA = "0xA40154", Offset = "0xA40154", VA = "0xA40154")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000DF")]
	public static SubscriptionManager Instance
	{
		[Token(Token = "0x60008BC")]
		[Address(RVA = "0xA3FB64", Offset = "0xA3FB64", VA = "0xA3FB64")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1400005F")]
	public event Action OnSubscriptionActivated
	{
		[Token(Token = "0x60008BD")]
		[Address(RVA = "0xA3FCE8", Offset = "0xA3FCE8", VA = "0xA3FCE8")]
		add
		{
		}
		[Token(Token = "0x60008BE")]
		[Address(RVA = "0xA3FFA8", Offset = "0xA3FFA8", VA = "0xA3FFA8")]
		remove
		{
		}
	}

	[Token(Token = "0x14000060")]
	public event Action OnTrialStarted
	{
		[Token(Token = "0x60008BF")]
		[Address(RVA = "0xA40160", Offset = "0xA40160", VA = "0xA40160")]
		add
		{
		}
		[Token(Token = "0x60008C0")]
		[Address(RVA = "0xA40248", Offset = "0xA40248", VA = "0xA40248")]
		remove
		{
		}
	}

	[Token(Token = "0x14000061")]
	public event Action OnTrialEnded
	{
		[Token(Token = "0x60008C1")]
		[Address(RVA = "0xA40330", Offset = "0xA40330", VA = "0xA40330")]
		add
		{
		}
		[Token(Token = "0x60008C2")]
		[Address(RVA = "0xA40418", Offset = "0xA40418", VA = "0xA40418")]
		remove
		{
		}
	}

	[Token(Token = "0x60008B9")]
	[Address(RVA = "0xA40090", Offset = "0xA40090", VA = "0xA40090")]
	public SubscriptionManager()
	{
	}

	[Token(Token = "0x60008C3")]
	[Address(RVA = "0xA40500", Offset = "0xA40500", VA = "0xA40500")]
	public void Subscribe(bool forceSubscribe = false)
	{
	}

	[Token(Token = "0x60008C4")]
	[Address(RVA = "0xA406B8", Offset = "0xA406B8", VA = "0xA406B8")]
	public void CheckSubscriptionDate(int level)
	{
	}

	[Token(Token = "0x60008C5")]
	[Address(RVA = "0xA408B0", Offset = "0xA408B0", VA = "0xA408B0")]
	public void CheatSubscriptionDate(int level)
	{
	}

	[Token(Token = "0x60008C6")]
	[Address(RVA = "0xA406C0", Offset = "0xA406C0", VA = "0xA406C0")]
	public void CheckSubscriptionDate(bool onLevelChange = false)
	{
	}

	[Token(Token = "0x60008C7")]
	[Address(RVA = "0xA40DD8", Offset = "0xA40DD8", VA = "0xA40DD8")]
	[DebuggerHidden]
	private IEnumerator DisplayForceSubscriptionTrialAfterLevelUp()
	{
		return null;
	}

	[Token(Token = "0x60008C8")]
	[Address(RVA = "0xA40E94", Offset = "0xA40E94", VA = "0xA40E94")]
	private void OnSubscriptionPurchased(UnityIAPManager.PurchaseResult result)
	{
	}

	[Token(Token = "0x60008C9")]
	[Address(RVA = "0xA40F10", Offset = "0xA40F10", VA = "0xA40F10")]
	public void BreakPiggyBank()
	{
	}

	[Token(Token = "0x60008CA")]
	[Address(RVA = "0xA41200", Offset = "0xA41200", VA = "0xA41200")]
	public static string GetSubscriptionPlatform()
	{
		return null;
	}

	[Token(Token = "0x60008CB")]
	[Address(RVA = "0xA41248", Offset = "0xA41248", VA = "0xA41248")]
	public void OnSubscriptionRefreshed(string id, DateTime newEndDate)
	{
	}

	[Token(Token = "0x60008CC")]
	[Address(RVA = "0xA408B8", Offset = "0xA408B8", VA = "0xA408B8")]
	public void DeactivateSubscription()
	{
	}

	[Token(Token = "0x60008CD")]
	[Address(RVA = "0xA40E44", Offset = "0xA40E44", VA = "0xA40E44")]
	public void ShowFreeTrialPopup()
	{
	}

	[Token(Token = "0x60008CE")]
	[Address(RVA = "0xA41070", Offset = "0xA41070", VA = "0xA41070")]
	private void ShowSubscriptionPopup(string popupID)
	{
	}

	[Token(Token = "0x60008CF")]
	[Address(RVA = "0xA416E8", Offset = "0xA416E8", VA = "0xA416E8")]
	[DebuggerHidden]
	private IEnumerator PlayAutoIncreaseAnim()
	{
		return null;
	}

	[Token(Token = "0x60008D0")]
	[Address(RVA = "0xA4175C", Offset = "0xA4175C", VA = "0xA4175C")]
	public void Update()
	{
	}

	[Token(Token = "0x60008D1")]
	[Address(RVA = "0xA4191C", Offset = "0xA4191C", VA = "0xA4191C")]
	private void OnApplicationPause(bool pause)
	{
	}

	[Token(Token = "0x60008D2")]
	[Address(RVA = "0xA41A4C", Offset = "0xA41A4C", VA = "0xA41A4C")]
	private void OnApplicationFocus(bool hasFocus)
	{
	}

	[Token(Token = "0x60008D3")]
	[Address(RVA = "0xA419F8", Offset = "0xA419F8", VA = "0xA419F8")]
	public void ResetPiggyAnimation()
	{
	}

	[Token(Token = "0x60008D4")]
	[Address(RVA = "0xA41C10", Offset = "0xA41C10", VA = "0xA41C10")]
	[DebuggerHidden]
	public IEnumerator AnimateLongValue(Reference<long> valueToMove, long increase, float duration, [Optional] Action<long> onUpdate)
	{
		return null;
	}

	[Token(Token = "0x60008D5")]
	[Address(RVA = "0xA41B1C", Offset = "0xA41B1C", VA = "0xA41B1C")]
	public long GetTotalCreditsGain()
	{
		return default;
	}

	[Token(Token = "0x60008D6")]
	[Address(RVA = "0xA41CD4", Offset = "0xA41CD4", VA = "0xA41CD4")]
	public float GetCreditsIncreaseRate()
	{
		return default;
	}
}
