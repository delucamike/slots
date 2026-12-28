using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Token(Token = "0x20004D8")]
public class WinWindow : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20004D9")]
	public class WinAnimSettings
	{
		[Token(Token = "0x4001D9A")]
		[FieldOffset(Offset = "0x10")]
		public float Duration;

		[Token(Token = "0x4001D9B")]
		[FieldOffset(Offset = "0x14")]
		public int PayoutBetMultiplier;

		[Token(Token = "0x4001D9C")]
		[FieldOffset(Offset = "0x18")]
		public AnimationCurve Acceleration;

		[Token(Token = "0x6001E50")]
		[Address(RVA = "0x9F05DC", Offset = "0x9F05DC", VA = "0x9F05DC")]
		public WinAnimSettings()
		{
		}
	}

	[Token(Token = "0x2000D9C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8418BC", Offset = "0x8418BC")]
	private sealed class _003CRunWinUpdateAnimation_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400443D")]
		[FieldOffset(Offset = "0x10")]
		internal int _003Cmultiplier_003E__0;

		[Token(Token = "0x400443E")]
		[FieldOffset(Offset = "0x14")]
		internal int _003Ccount_003E__0;

		[Token(Token = "0x400443F")]
		[FieldOffset(Offset = "0x18")]
		internal long _003CstartValue_003E__0;

		[Token(Token = "0x4004440")]
		[FieldOffset(Offset = "0x20")]
		internal long _003CaddedValue_003E__0;

		[Token(Token = "0x4004441")]
		[FieldOffset(Offset = "0x28")]
		internal float _003Cfraction_003E__1;

		[Token(Token = "0x4004442")]
		[FieldOffset(Offset = "0x2C")]
		internal float _003Cprogress_003E__1;

		[Token(Token = "0x4004443")]
		[FieldOffset(Offset = "0x30")]
		internal WinWindow _0024this;

		[Token(Token = "0x4004444")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4004445")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4004446")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000D31")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600584D")]
			[Address(RVA = "0x9F0554", Offset = "0x9F0554", VA = "0x9F0554", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D32")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600584E")]
			[Address(RVA = "0x9F055C", Offset = "0x9F055C", VA = "0x9F055C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600584B")]
		[Address(RVA = "0x9EFE6C", Offset = "0x9EFE6C", VA = "0x9EFE6C")]
		[DebuggerHidden]
		public _003CRunWinUpdateAnimation_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600584C")]
		[Address(RVA = "0x9EFF04", Offset = "0x9EFF04", VA = "0x9EFF04", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600584F")]
		[Address(RVA = "0x9F0564", Offset = "0x9F0564", VA = "0x9F0564", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005850")]
		[Address(RVA = "0x9F0578", Offset = "0x9F0578", VA = "0x9F0578", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001D8E")]
	[FieldOffset(Offset = "0x18")]
	public UnityEvent OnWinAnimationStart;

	[Token(Token = "0x4001D8F")]
	[FieldOffset(Offset = "0x20")]
	public UnityEvent OnWinAnimationEnd;

	[Token(Token = "0x4001D90")]
	[FieldOffset(Offset = "0x28")]
	public List<WinAnimSettings> AnimSettings;

	[Token(Token = "0x4001D92")]
	[FieldOffset(Offset = "0x38")]
	private Text _winText;

	[Token(Token = "0x4001D93")]
	[FieldOffset(Offset = "0x40")]
	private long _currentWinAmount;

	[Token(Token = "0x4001D94")]
	[FieldOffset(Offset = "0x48")]
	private long _targetWinAmount;

	[Token(Token = "0x4001D95")]
	[FieldOffset(Offset = "0x50")]
	private float _timerTick;

	[Token(Token = "0x4001D96")]
	[FieldOffset(Offset = "0x58")]
	private long _currentBet;

	[Token(Token = "0x4001D97")]
	[FieldOffset(Offset = "0x60")]
	private WinAnimSettings _selectedRange;

	[Token(Token = "0x4001D98")]
	[FieldOffset(Offset = "0x68")]
	private SimpleRoutine _routine;

	[Token(Token = "0x4001D99")]
	[FieldOffset(Offset = "0x70")]
	private bool _isWinAnimPlaying;

	[Token(Token = "0x170002B2")]
	[field: Token(Token = "0x4001D91")]
	[field: FieldOffset(Offset = "0x30")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x841850", Offset = "0x841850")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x841850", Offset = "0x841850")]
	public SlotMachine SlotMachine
	{
		[Token(Token = "0x6001E42")]
		[Address(RVA = "0x9EF874", Offset = "0x9EF874", VA = "0x9EF874")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84188C", Offset = "0x84188C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001E43")]
		[Address(RVA = "0x9EF87C", Offset = "0x9EF87C", VA = "0x9EF87C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84189C", Offset = "0x84189C")]
		set
		{
		}
	}

	[Token(Token = "0x170002B3")]
	public bool AnimationStarted
	{
		[Token(Token = "0x6001E44")]
		[Address(RVA = "0x9EF884", Offset = "0x9EF884", VA = "0x9EF884")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170002B4")]
	public long WinAmount
	{
		[Token(Token = "0x6001E45")]
		[Address(RVA = "0x9EF89C", Offset = "0x9EF89C", VA = "0x9EF89C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170002B5")]
	public bool IsWinAnimPlaying
	{
		[Token(Token = "0x6001E46")]
		[Address(RVA = "0x9ED668", Offset = "0x9ED668", VA = "0x9ED668")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170002B6")]
	public string WinText
	{
		[Token(Token = "0x6001E47")]
		[Address(RVA = "0x9EF8A4", Offset = "0x9EF8A4", VA = "0x9EF8A4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001E48")]
		[Address(RVA = "0x9EF960", Offset = "0x9EF960", VA = "0x9EF960")]
		set
		{
		}
	}

	[Token(Token = "0x6001E41")]
	[Address(RVA = "0x9EF804", Offset = "0x9EF804", VA = "0x9EF804")]
	public WinWindow()
	{
	}

	[Token(Token = "0x6001E49")]
	[Address(RVA = "0x9EFA2C", Offset = "0x9EFA2C", VA = "0x9EFA2C")]
	private void Start()
	{
	}

	[Token(Token = "0x6001E4A")]
	[Address(RVA = "0x9EFA88", Offset = "0x9EFA88", VA = "0x9EFA88")]
	public void Reset()
	{
	}

	[Token(Token = "0x6001E4B")]
	[Address(RVA = "0x9D05A8", Offset = "0x9D05A8", VA = "0x9D05A8")]
	public void AddToValue(long value, bool rollUp)
	{
	}

	[Token(Token = "0x6001E4C")]
	[Address(RVA = "0x9EFBC0", Offset = "0x9EFBC0", VA = "0x9EFBC0")]
	public void SetValue(long value, bool rollUp)
	{
	}

	[Token(Token = "0x6001E4D")]
	[Address(RVA = "0x9EFE00", Offset = "0x9EFE00", VA = "0x9EFE00")]
	[DebuggerHidden]
	private IEnumerator RunWinUpdateAnimation()
	{
		return null;
	}

	[Token(Token = "0x6001E4E")]
	[Address(RVA = "0x9EFE74", Offset = "0x9EFE74", VA = "0x9EFE74")]
	public void OnBetUsedHandler()
	{
	}

	[Token(Token = "0x6001E4F")]
	[Address(RVA = "0x9ED670", Offset = "0x9ED670", VA = "0x9ED670")]
	public void FinishWinUpdateAnimation()
	{
	}
}
