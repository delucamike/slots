using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;
using _DDI.Animation;

[Token(Token = "0x2000482")]
public class WinsPanel : BaseTemplatePanel
{
	[Serializable]
	[Token(Token = "0x2000483")]
	public class WinThreshold
	{
		[Token(Token = "0x4001BC7")]
		[FieldOffset(Offset = "0x10")]
		public string IntroAnimTriggerName;

		[Token(Token = "0x4001BC8")]
		[FieldOffset(Offset = "0x18")]
		public string OutroAnimTriggerName;

		[Token(Token = "0x4001BC9")]
		[FieldOffset(Offset = "0x20")]
		public string IntroAnimStateName;

		[Token(Token = "0x4001BCA")]
		[FieldOffset(Offset = "0x28")]
		public string OutroAnimStateName;

		[Token(Token = "0x4001BCB")]
		[FieldOffset(Offset = "0x30")]
		public string WinAnimStateName;

		[Token(Token = "0x4001BCC")]
		[FieldOffset(Offset = "0x38")]
		public string VoiceOverName;

		[Token(Token = "0x4001BCD")]
		[FieldOffset(Offset = "0x40")]
		public float DurationCounter;

		[Token(Token = "0x4001BCE")]
		[FieldOffset(Offset = "0x48")]
		public BigWinThresholdData Data;

		[NonSerialized]
		[Token(Token = "0x4001BCF")]
		[FieldOffset(Offset = "0x50")]
		public long Amount;

		[NonSerialized]
		[Token(Token = "0x4001BD0")]
		[FieldOffset(Offset = "0x58")]
		public bool Activated;

		[Token(Token = "0x6001C74")]
		[Address(RVA = "0x9EF0D4", Offset = "0x9EF0D4", VA = "0x9EF0D4")]
		public WinThreshold()
		{
		}
	}

	[Token(Token = "0x2000D6B")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83EBA8", Offset = "0x83EBA8")]
	private sealed class _003CStartSequence_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400430B")]
		[FieldOffset(Offset = "0x10")]
		internal bool showGrandTotal;

		[Token(Token = "0x400430C")]
		[FieldOffset(Offset = "0x18")]
		internal BetsController _003CbetsController_003E__0;

		[Token(Token = "0x400430D")]
		[FieldOffset(Offset = "0x20")]
		internal long _003Cbet_003E__0;

		[Token(Token = "0x400430E")]
		[FieldOffset(Offset = "0x28")]
		internal WinThreshold[] _0024locvar0;

		[Token(Token = "0x400430F")]
		[FieldOffset(Offset = "0x30")]
		internal int _0024locvar1;

		[Token(Token = "0x4004310")]
		[FieldOffset(Offset = "0x38")]
		internal WinsPanel _0024this;

		[Token(Token = "0x4004311")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x4004312")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x4004313")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x17000CE9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005755")]
			[Address(RVA = "0x9EF04C", Offset = "0x9EF04C", VA = "0x9EF04C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CEA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005756")]
			[Address(RVA = "0x9EF054", Offset = "0x9EF054", VA = "0x9EF054", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005753")]
		[Address(RVA = "0x9ED5EC", Offset = "0x9ED5EC", VA = "0x9ED5EC")]
		[DebuggerHidden]
		public _003CStartSequence_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005754")]
		[Address(RVA = "0x9EEC44", Offset = "0x9EEC44", VA = "0x9EEC44", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005757")]
		[Address(RVA = "0x9EF05C", Offset = "0x9EF05C", VA = "0x9EF05C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005758")]
		[Address(RVA = "0x9EF070", Offset = "0x9EF070", VA = "0x9EF070", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D6C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83EC08", Offset = "0x83EC08")]
	private sealed class _003CStartRollUp_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004314")]
		[FieldOffset(Offset = "0x10")]
		internal WinThreshold _003CpreviousThreshold_003E__0;

		[Token(Token = "0x4004315")]
		[FieldOffset(Offset = "0x18")]
		internal bool _003ChasBigWin_003E__0;

		[Token(Token = "0x4004316")]
		[FieldOffset(Offset = "0x20")]
		internal List<WinThreshold> _003CextraThresholdsFromMultipliedWin_003E__1;

		[Token(Token = "0x4004317")]
		[FieldOffset(Offset = "0x28")]
		internal long _003CtotalCreditsWithMultiplier_003E__1;

		[Token(Token = "0x4004318")]
		[FieldOffset(Offset = "0x30")]
		internal WinThreshold[] _0024locvar0;

		[Token(Token = "0x4004319")]
		[FieldOffset(Offset = "0x38")]
		internal int _0024locvar1;

		[Token(Token = "0x400431A")]
		[FieldOffset(Offset = "0x3C")]
		internal int _003Ci_003E__2;

		[Token(Token = "0x400431B")]
		[FieldOffset(Offset = "0x40")]
		internal WinThreshold _003Cthreshold_003E__3;

		[Token(Token = "0x400431C")]
		[FieldOffset(Offset = "0x48")]
		internal Animator _003Canimator_003E__4;

		[Token(Token = "0x400431D")]
		[FieldOffset(Offset = "0x50")]
		internal WinThreshold[] _0024locvar2;

		[Token(Token = "0x400431E")]
		[FieldOffset(Offset = "0x58")]
		internal int _0024locvar3;

		[Token(Token = "0x400431F")]
		[FieldOffset(Offset = "0x5C")]
		internal int _003CextraThresholdIndex_003E__5;

		[Token(Token = "0x4004320")]
		[FieldOffset(Offset = "0x60")]
		internal WinThreshold _003CextraThreshold_003E__6;

		[Token(Token = "0x4004321")]
		[FieldOffset(Offset = "0x68")]
		internal long _003CstartAmount_003E__7;

		[Token(Token = "0x4004322")]
		[FieldOffset(Offset = "0x70")]
		internal WinThreshold _003ClastStep_003E__8;

		[Token(Token = "0x4004323")]
		[FieldOffset(Offset = "0x78")]
		internal WinsPanel _0024this;

		[Token(Token = "0x4004324")]
		[FieldOffset(Offset = "0x80")]
		internal object _0024current;

		[Token(Token = "0x4004325")]
		[FieldOffset(Offset = "0x88")]
		internal bool _0024disposing;

		[Token(Token = "0x4004326")]
		[FieldOffset(Offset = "0x8C")]
		internal int _0024PC;

		[Token(Token = "0x4004327")]
		[FieldOffset(Offset = "0x0")]
		private static Predicate<WinThreshold> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x17000CEB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600575B")]
			[Address(RVA = "0x9EEB94", Offset = "0x9EEB94", VA = "0x9EEB94", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CEC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600575C")]
			[Address(RVA = "0x9EEB9C", Offset = "0x9EEB9C", VA = "0x9EEB9C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005759")]
		[Address(RVA = "0x9ED660", Offset = "0x9ED660", VA = "0x9ED660")]
		[DebuggerHidden]
		public _003CStartRollUp_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x600575A")]
		[Address(RVA = "0x9ED744", Offset = "0x9ED744", VA = "0x9ED744", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600575D")]
		[Address(RVA = "0x9EEBA4", Offset = "0x9EEBA4", VA = "0x9EEBA4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600575E")]
		[Address(RVA = "0x9EEBB8", Offset = "0x9EEBB8", VA = "0x9EEBB8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x600575F")]
		[Address(RVA = "0x9EEC1C", Offset = "0x9EEC1C", VA = "0x9EEC1C")]
		private static bool _003C_003Em__0(WinThreshold t)
		{
			return default;
		}
	}

	[Token(Token = "0x4001BAF")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private UICounter _counterBigWin;

	[Token(Token = "0x4001BB0")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private UICounter _counterNoBigWin;

	[Token(Token = "0x4001BB1")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private Animator _splashAnimator;

	[Token(Token = "0x4001BB2")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	private Text _winText;

	[Token(Token = "0x4001BB3")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	private GameObject _grandTotal;

	[Token(Token = "0x4001BB4")]
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	private float _noWinPopupDuration;

	[Token(Token = "0x4001BB5")]
	[FieldOffset(Offset = "0xF8")]
	[SerializeField]
	private string _winLocalizationKey;

	[Token(Token = "0x4001BB6")]
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	private WinThreshold[] _thresholds;

	[Token(Token = "0x4001BB7")]
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	private float _durationNormalCongrats;

	[Token(Token = "0x4001BB8")]
	[FieldOffset(Offset = "0x10C")]
	[SerializeField]
	private float _durationWaitOnTotal;

	[Token(Token = "0x4001BB9")]
	[FieldOffset(Offset = "0x110")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x83EAFC", Offset = "0x83EAFC")]
	[SerializeField]
	private string _skipTrigger;

	[Token(Token = "0x4001BBA")]
	[FieldOffset(Offset = "0x118")]
	[SerializeField]
	private string _splashWinOutro;

	[Token(Token = "0x4001BBB")]
	[FieldOffset(Offset = "0x120")]
	[SerializeField]
	private string _endStateBool;

	[Token(Token = "0x4001BBC")]
	[FieldOffset(Offset = "0x128")]
	[SerializeField]
	private string _bigWinMultiplierAnimTrigger;

	[Token(Token = "0x4001BBD")]
	[FieldOffset(Offset = "0x130")]
	[SerializeField]
	private float _bigWinMultiplierPauseDuration;

	[Token(Token = "0x4001BBE")]
	[FieldOffset(Offset = "0x138")]
	public string WonCreditsVO;

	[Token(Token = "0x4001BBF")]
	[FieldOffset(Offset = "0x140")]
	public string WonNothingVO;

	[Token(Token = "0x4001BC0")]
	private const string _kCounterPlaySFX = "Play_SplashScreen_ValueUp";

	[Token(Token = "0x4001BC1")]
	private const string _kCounterStopSFX = "Stop_SplashScreen_ValueUp";

	[Token(Token = "0x4001BC2")]
	[FieldOffset(Offset = "0x148")]
	private bool _skipped;

	[Token(Token = "0x4001BC3")]
	[FieldOffset(Offset = "0x0")]
	private static long _sTotalCredits;

	[Token(Token = "0x4001BC4")]
	[FieldOffset(Offset = "0x8")]
	private static double _sBigWinMultiplierValue;

	[Token(Token = "0x4001BC5")]
	[FieldOffset(Offset = "0x150")]
	private KeyboardMapping _keyboardMapping;

	[Token(Token = "0x4001BC6")]
	[FieldOffset(Offset = "0x158")]
	private KeyboardManager.Action _spaceAction;

	[Token(Token = "0x1700029B")]
	public WinThreshold[] Thresholds
	{
		[Token(Token = "0x6001C68")]
		[Address(RVA = "0x9ED1BC", Offset = "0x9ED1BC", VA = "0x9ED1BC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001C67")]
	[Address(RVA = "0x9ED0EC", Offset = "0x9ED0EC", VA = "0x9ED0EC")]
	public WinsPanel()
	{
	}

	[Token(Token = "0x6001C69")]
	[Address(RVA = "0x9ED1C4", Offset = "0x9ED1C4", VA = "0x9ED1C4")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6001C6A")]
	[Address(RVA = "0x9ED32C", Offset = "0x9ED32C", VA = "0x9ED32C")]
	private void Update()
	{
	}

	[Token(Token = "0x6001C6B")]
	[Address(RVA = "0x9ED538", Offset = "0x9ED538", VA = "0x9ED538")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6001C6C")]
	[Address(RVA = "0x9ED5D4", Offset = "0x9ED5D4", VA = "0x9ED5D4", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001C6D")]
	[Address(RVA = "0x9DB2D0", Offset = "0x9DB2D0", VA = "0x9DB2D0")]
	public static void SetTotalCreditsAmount(long amount)
	{
	}

	[Token(Token = "0x6001C6E")]
	[Address(RVA = "0x9DB33C", Offset = "0x9DB33C", VA = "0x9DB33C")]
	public static void SetBigWinMultiplierValue(double multiplier)
	{
	}

	[Token(Token = "0x6001C6F")]
	[Address(RVA = "0x9DB3B0", Offset = "0x9DB3B0", VA = "0x9DB3B0")]
	[DebuggerHidden]
	public IEnumerator StartSequence(bool showGrandTotal)
	{
		return null;
	}

	[Token(Token = "0x6001C70")]
	[Address(RVA = "0x9ED5F4", Offset = "0x9ED5F4", VA = "0x9ED5F4")]
	[DebuggerHidden]
	private IEnumerator StartRollUp()
	{
		return null;
	}

	[Token(Token = "0x6001C71")]
	[Address(RVA = "0x9ED3B0", Offset = "0x9ED3B0", VA = "0x9ED3B0")]
	private void SkipAnimation()
	{
	}

	[Token(Token = "0x6001C72")]
	[Address(RVA = "0x9ED684", Offset = "0x9ED684", VA = "0x9ED684")]
	private void ResetBigWinMultiplier()
	{
	}
}
