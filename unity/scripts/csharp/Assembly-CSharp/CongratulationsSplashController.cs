using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;
using _DDI.Animation;

[Token(Token = "0x20003CB")]
public class CongratulationsSplashController : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20003CC")]
	public class WinThreshold
	{
		[Token(Token = "0x40016A6")]
		[FieldOffset(Offset = "0x10")]
		public string IntroAnimTriggerName;

		[Token(Token = "0x40016A7")]
		[FieldOffset(Offset = "0x18")]
		public string OutroAnimTriggerName;

		[Token(Token = "0x40016A8")]
		[FieldOffset(Offset = "0x20")]
		public string IntroAnimStateName;

		[Token(Token = "0x40016A9")]
		[FieldOffset(Offset = "0x28")]
		public string OutroAnimStateName;

		[Token(Token = "0x40016AA")]
		[FieldOffset(Offset = "0x30")]
		public string WinAnimStateName;

		[Token(Token = "0x40016AB")]
		[FieldOffset(Offset = "0x38")]
		public string VoiceOverName;

		[Token(Token = "0x40016AC")]
		[FieldOffset(Offset = "0x40")]
		public float DurationCounter;

		[Token(Token = "0x40016AD")]
		[FieldOffset(Offset = "0x48")]
		public BigWinThresholdData Data;

		[NonSerialized]
		[Token(Token = "0x40016AE")]
		[FieldOffset(Offset = "0x50")]
		public long Amount;

		[NonSerialized]
		[Token(Token = "0x40016AF")]
		[FieldOffset(Offset = "0x58")]
		public bool Activated;

		[Token(Token = "0x60017F1")]
		[Address(RVA = "0x94AEE4", Offset = "0x94AEE4", VA = "0x94AEE4")]
		public WinThreshold()
		{
		}
	}

	[Token(Token = "0x2000CD4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x837698", Offset = "0x837698")]
	private sealed class _003CStartSequence_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400401B")]
		[FieldOffset(Offset = "0x10")]
		internal WinThreshold _003CpreviousThreshold_003E__0;

		[Token(Token = "0x400401C")]
		[FieldOffset(Offset = "0x18")]
		internal int _003Ci_003E__1;

		[Token(Token = "0x400401D")]
		[FieldOffset(Offset = "0x20")]
		internal WinThreshold _003Cthreshold_003E__2;

		[Token(Token = "0x400401E")]
		[FieldOffset(Offset = "0x28")]
		internal CongratulationsSplashController _0024this;

		[Token(Token = "0x400401F")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4004020")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4004021")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000C0D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005454")]
			[Address(RVA = "0x94AE5C", Offset = "0x94AE5C", VA = "0x94AE5C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C0E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005455")]
			[Address(RVA = "0x94AE64", Offset = "0x94AE64", VA = "0x94AE64", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005452")]
		[Address(RVA = "0x94A1DC", Offset = "0x94A1DC", VA = "0x94A1DC")]
		[DebuggerHidden]
		public _003CStartSequence_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005453")]
		[Address(RVA = "0x94A270", Offset = "0x94A270", VA = "0x94A270", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005456")]
		[Address(RVA = "0x94AE6C", Offset = "0x94AE6C", VA = "0x94AE6C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005457")]
		[Address(RVA = "0x94AE80", Offset = "0x94AE80", VA = "0x94AE80", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001690")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private UICounter _counter;

	[Token(Token = "0x4001691")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Animator _splashAnimator;

	[Token(Token = "0x4001692")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Text _winText;

	[Token(Token = "0x4001693")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Text _noWinText;

	[Token(Token = "0x4001694")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private float _noWinPopupDuration;

	[Token(Token = "0x4001695")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private string _winLocalizationKey;

	[Token(Token = "0x4001696")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private string _betterLuckLocalizationKey;

	[Token(Token = "0x4001697")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private WinThreshold[] _thresholds;

	[Token(Token = "0x4001698")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private string _rootName;

	[Token(Token = "0x4001699")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private float _durationNormalCongrats;

	[Token(Token = "0x400169A")]
	[FieldOffset(Offset = "0x64")]
	[SerializeField]
	private float _durationWaitOnTotal;

	[Token(Token = "0x400169B")]
	[FieldOffset(Offset = "0x68")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x8375D0", Offset = "0x8375D0")]
	[SerializeField]
	private string _splashWinOutro;

	[Token(Token = "0x400169C")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private string _splashWinOutroState;

	[Token(Token = "0x400169D")]
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	private string _endStateBool;

	[Token(Token = "0x400169E")]
	private const string _kWonCreditsVO = "Play_VO_Tally_Commentary";

	[Token(Token = "0x400169F")]
	private const string _kWonNothingVO = "Play_VO_FreeSpins_ZeroWins";

	[Token(Token = "0x40016A0")]
	private const string _kCounterPlaySFX = "Play_SplashScreen_ValueUp";

	[Token(Token = "0x40016A1")]
	private const string _kCounterStopSFX = "Stop_SplashScreen_ValueUp";

	[Token(Token = "0x40016A2")]
	[FieldOffset(Offset = "0x0")]
	private static long _sTotalCredits;

	[Token(Token = "0x40016A3")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83763C", Offset = "0x83763C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83763C", Offset = "0x83763C")]
	private static Action<long> m_OnCongratulationsScreenAmountUpdated;

	[Token(Token = "0x40016A4")]
	[FieldOffset(Offset = "0x80")]
	private SimpleRoutine _sequenceRoutine;

	[Token(Token = "0x40016A5")]
	[FieldOffset(Offset = "0x88")]
	private Animator _rootAnimator;

	[Token(Token = "0x140000AA")]
	public static event Action<long> OnCongratulationsScreenAmountUpdated
	{
		[Token(Token = "0x60017E9")]
		[Address(RVA = "0x949A2C", Offset = "0x949A2C", VA = "0x949A2C")]
		add
		{
		}
		[Token(Token = "0x60017EA")]
		[Address(RVA = "0x949B68", Offset = "0x949B68", VA = "0x949B68")]
		remove
		{
		}
	}

	[Token(Token = "0x60017E8")]
	[Address(RVA = "0x949978", Offset = "0x949978", VA = "0x949978")]
	public CongratulationsSplashController()
	{
	}

	[Token(Token = "0x60017EB")]
	[Address(RVA = "0x949CA4", Offset = "0x949CA4", VA = "0x949CA4")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60017EC")]
	[Address(RVA = "0x94A108", Offset = "0x94A108", VA = "0x94A108")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x60017ED")]
	[Address(RVA = "0x94A148", Offset = "0x94A148", VA = "0x94A148")]
	public static void SetTotalCreditsAmount(long amount)
	{
	}

	[Token(Token = "0x60017EE")]
	[Address(RVA = "0x94A09C", Offset = "0x94A09C", VA = "0x94A09C")]
	[DebuggerHidden]
	private IEnumerator StartSequence()
	{
		return null;
	}

	[Token(Token = "0x60017F0")]
	[Address(RVA = "0x94A26C", Offset = "0x94A26C", VA = "0x94A26C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x837688", Offset = "0x837688")]
	private static void _003COnCongratulationsScreenAmountUpdated_003Em__0(long P_0)
	{
	}
}
