using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x200020C")]
public abstract class BonusGame : MonoBehaviour
{
	[Token(Token = "0x2000B22")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x826044", Offset = "0x826044")]
	private sealed class _003CLaunchBonusGame_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003712")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003713")]
		[FieldOffset(Offset = "0x18")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003714")]
		[FieldOffset(Offset = "0x20")]
		internal BonusGame _0024this;

		[Token(Token = "0x4003715")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003716")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003717")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x170009B5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004C0E")]
			[Address(RVA = "0x196DEF8", Offset = "0x196DEF8", VA = "0x196DEF8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009B6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004C0F")]
			[Address(RVA = "0x196DF00", Offset = "0x196DF00", VA = "0x196DF00", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004C0C")]
		[Address(RVA = "0x196D120", Offset = "0x196D120", VA = "0x196D120")]
		[DebuggerHidden]
		public _003CLaunchBonusGame_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004C0D")]
		[Address(RVA = "0x196D970", Offset = "0x196D970", VA = "0x196D970", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004C10")]
		[Address(RVA = "0x196DF08", Offset = "0x196DF08", VA = "0x196DF08", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004C11")]
		[Address(RVA = "0x196DF1C", Offset = "0x196DF1C", VA = "0x196DF1C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B23")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8260A4", Offset = "0x8260A4")]
	private sealed class _003CInitialize_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003718")]
		[FieldOffset(Offset = "0x10")]
		internal object _0024current;

		[Token(Token = "0x4003719")]
		[FieldOffset(Offset = "0x18")]
		internal bool _0024disposing;

		[Token(Token = "0x400371A")]
		[FieldOffset(Offset = "0x1C")]
		internal int _0024PC;

		[Token(Token = "0x170009B7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004C14")]
			[Address(RVA = "0x196D8F8", Offset = "0x196D8F8", VA = "0x196D8F8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009B8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004C15")]
			[Address(RVA = "0x196D900", Offset = "0x196D900", VA = "0x196D900", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004C12")]
		[Address(RVA = "0x196D184", Offset = "0x196D184", VA = "0x196D184")]
		[DebuggerHidden]
		public _003CInitialize_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004C13")]
		[Address(RVA = "0x196D8E8", Offset = "0x196D8E8", VA = "0x196D8E8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004C16")]
		[Address(RVA = "0x196D908", Offset = "0x196D908", VA = "0x196D908", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004C17")]
		[Address(RVA = "0x196D90C", Offset = "0x196D90C", VA = "0x196D90C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B24")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x826104", Offset = "0x826104")]
	private sealed class _003CPlayBonusStartAnim_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400371B")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x400371C")]
		[FieldOffset(Offset = "0x18")]
		internal BonusGame _0024this;

		[Token(Token = "0x400371D")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x400371E")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x400371F")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x170009B9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004C1A")]
			[Address(RVA = "0x196E5DC", Offset = "0x196E5DC", VA = "0x196E5DC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009BA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004C1B")]
			[Address(RVA = "0x196E5E4", Offset = "0x196E5E4", VA = "0x196E5E4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004C18")]
		[Address(RVA = "0x196D218", Offset = "0x196D218", VA = "0x196D218")]
		[DebuggerHidden]
		public _003CPlayBonusStartAnim_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004C19")]
		[Address(RVA = "0x196E3A4", Offset = "0x196E3A4", VA = "0x196E3A4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004C1C")]
		[Address(RVA = "0x196E5EC", Offset = "0x196E5EC", VA = "0x196E5EC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004C1D")]
		[Address(RVA = "0x196E600", Offset = "0x196E600", VA = "0x196E600", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B25")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x826164", Offset = "0x826164")]
	private sealed class _003CPlayBonusEndAnim_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003720")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003721")]
		[FieldOffset(Offset = "0x18")]
		internal Coroutine _003Ccoroutine_003E__1;

		[Token(Token = "0x4003722")]
		[FieldOffset(Offset = "0x20")]
		internal long _003CoriginalValue_003E__1;

		[Token(Token = "0x4003723")]
		[FieldOffset(Offset = "0x28")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003724")]
		[FieldOffset(Offset = "0x30")]
		internal BonusGame _0024this;

		[Token(Token = "0x4003725")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4003726")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003727")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x170009BB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004C20")]
			[Address(RVA = "0x196E31C", Offset = "0x196E31C", VA = "0x196E31C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009BC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004C21")]
			[Address(RVA = "0x196E324", Offset = "0x196E324", VA = "0x196E324", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004C1E")]
		[Address(RVA = "0x196D2C0", Offset = "0x196D2C0", VA = "0x196D2C0")]
		[DebuggerHidden]
		public _003CPlayBonusEndAnim_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6004C1F")]
		[Address(RVA = "0x196DF80", Offset = "0x196DF80", VA = "0x196DF80", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004C22")]
		[Address(RVA = "0x196E32C", Offset = "0x196E32C", VA = "0x196E32C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004C23")]
		[Address(RVA = "0x196E340", Offset = "0x196E340", VA = "0x196E340", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B26")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8261C4", Offset = "0x8261C4")]
	private sealed class _003CUpdateWinWindow_003Ec__Iterator4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003728")]
		[FieldOffset(Offset = "0x10")]
		internal float delay;

		[Token(Token = "0x4003729")]
		[FieldOffset(Offset = "0x18")]
		internal long value;

		[Token(Token = "0x400372A")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x400372B")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x400372C")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x170009BD")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004C26")]
			[Address(RVA = "0x196E78C", Offset = "0x196E78C", VA = "0x196E78C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009BE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004C27")]
			[Address(RVA = "0x196E794", Offset = "0x196E794", VA = "0x196E794", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004C24")]
		[Address(RVA = "0x196D358", Offset = "0x196D358", VA = "0x196D358")]
		[DebuggerHidden]
		public _003CUpdateWinWindow_003Ec__Iterator4()
		{
		}

		[Token(Token = "0x6004C25")]
		[Address(RVA = "0x196E664", Offset = "0x196E664", VA = "0x196E664", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004C28")]
		[Address(RVA = "0x196E79C", Offset = "0x196E79C", VA = "0x196E79C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004C29")]
		[Address(RVA = "0x196E7B0", Offset = "0x196E7B0", VA = "0x196E7B0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000B64")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[AttributeAttribute(Name = "FormerlySerializedAsAttribute", RVA = "0x825D88", Offset = "0x825D88")]
	private UnityEventBonus _onBonusStart;

	[Token(Token = "0x4000B65")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825DD4", Offset = "0x825DD4")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x825DD4", Offset = "0x825DD4")]
	private Action<BonusGame> m_OnBonusStarted;

	[Token(Token = "0x4000B66")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[AttributeAttribute(Name = "FormerlySerializedAsAttribute", RVA = "0x825E10", Offset = "0x825E10")]
	private UnityEventBonus _beforeAnimStarted;

	[Token(Token = "0x4000B67")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[AttributeAttribute(Name = "FormerlySerializedAsAttribute", RVA = "0x825E5C", Offset = "0x825E5C")]
	private SchedulerEvent _onBonusStartAnim;

	[Token(Token = "0x4000B68")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[AttributeAttribute(Name = "FormerlySerializedAsAttribute", RVA = "0x825EA8", Offset = "0x825EA8")]
	private UnityEventBonus _onBonusEnd;

	[Token(Token = "0x4000B69")]
	[FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825EF4", Offset = "0x825EF4")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x825EF4", Offset = "0x825EF4")]
	private Action<BonusGame> m_OnBonusEnded;

	[Token(Token = "0x4000B6A")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[AttributeAttribute(Name = "FormerlySerializedAsAttribute", RVA = "0x825F30", Offset = "0x825F30")]
	private SchedulerEvent _onBonusEndAnim;

	[Token(Token = "0x4000B6B")]
	[FieldOffset(Offset = "0x50")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825F7C", Offset = "0x825F7C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x825F7C", Offset = "0x825F7C")]
	private Action<BonusGameOutcome> m_OnBonusOutcome;

	[Token(Token = "0x4000B6C")]
	[FieldOffset(Offset = "0x58")]
	public float StartWinWindowUpdateDelay;

	[Token(Token = "0x4000B6D")]
	[FieldOffset(Offset = "0x5C")]
	public float EndWinWindowUpdateDelay;

	[Token(Token = "0x4000B6E")]
	[FieldOffset(Offset = "0x60")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825FB8", Offset = "0x825FB8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x825FB8", Offset = "0x825FB8")]
	private Action<BonusGameParameters> m_OnParameterize;

	[Token(Token = "0x4000B6F")]
	[FieldOffset(Offset = "0x68")]
	public UnityEvent OnIdle;

	[Token(Token = "0x4000B70")]
	[FieldOffset(Offset = "0x70")]
	public bool UseBigWinMultiplier;

	[Token(Token = "0x4000B71")]
	[FieldOffset(Offset = "0x71")]
	public bool ResetWinWindow;

	[Token(Token = "0x4000B72")]
	[FieldOffset(Offset = "0x72")]
	public bool TrackBonus;

	[Token(Token = "0x4000B73")]
	[FieldOffset(Offset = "0x78")]
	private DateTime _idleTimeStamp;

	[Token(Token = "0x4000B74")]
	private const int _kSecondsUntilIdle = 5;

	[Token(Token = "0x4000B75")]
	[FieldOffset(Offset = "0x88")]
	private Stack<long> _originalValues;

	[Token(Token = "0x17000190")]
	public SchedulerEvent OnBonusEndAnimation
	{
		[Token(Token = "0x6000D0C")]
		[Address(RVA = "0x196CCDC", Offset = "0x196CCDC", VA = "0x196CCDC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1400007D")]
	public event Action<BonusGame> OnBonusStarted
	{
		[Token(Token = "0x6000D08")]
		[Address(RVA = "0x196C93C", Offset = "0x196C93C", VA = "0x196C93C")]
		add
		{
		}
		[Token(Token = "0x6000D09")]
		[Address(RVA = "0x196CA24", Offset = "0x196CA24", VA = "0x196CA24")]
		remove
		{
		}
	}

	[Token(Token = "0x1400007E")]
	public event Action<BonusGame> OnBonusEnded
	{
		[Token(Token = "0x6000D0A")]
		[Address(RVA = "0x196CB0C", Offset = "0x196CB0C", VA = "0x196CB0C")]
		add
		{
		}
		[Token(Token = "0x6000D0B")]
		[Address(RVA = "0x196CBF4", Offset = "0x196CBF4", VA = "0x196CBF4")]
		remove
		{
		}
	}

	[Token(Token = "0x1400007F")]
	public event Action<BonusGameOutcome> OnBonusOutcome
	{
		[Token(Token = "0x6000D0D")]
		[Address(RVA = "0x196CCE4", Offset = "0x196CCE4", VA = "0x196CCE4")]
		add
		{
		}
		[Token(Token = "0x6000D0E")]
		[Address(RVA = "0x196CDCC", Offset = "0x196CDCC", VA = "0x196CDCC")]
		remove
		{
		}
	}

	[Token(Token = "0x14000080")]
	public event Action<BonusGameParameters> OnParameterize
	{
		[Token(Token = "0x6000D0F")]
		[Address(RVA = "0x196CEB4", Offset = "0x196CEB4", VA = "0x196CEB4")]
		add
		{
		}
		[Token(Token = "0x6000D10")]
		[Address(RVA = "0x196CF9C", Offset = "0x196CF9C", VA = "0x196CF9C")]
		remove
		{
		}
	}

	[Token(Token = "0x6000D07")]
	[Address(RVA = "0x196C8B4", Offset = "0x196C8B4", VA = "0x196C8B4")]
	protected BonusGame()
	{
	}

	[Token(Token = "0x6000D11")]
	[Address(RVA = "0x196D084", Offset = "0x196D084", VA = "0x196D084")]
	[DebuggerHidden]
	public IEnumerator LaunchBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000D12")]
	[Address(RVA = "0x196D128", Offset = "0x196D128", VA = "0x196D128", Slot = "4")]
	[DebuggerHidden]
	protected virtual IEnumerator Initialize(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000D13")]
	[Address(RVA = "0x196D18C", Offset = "0x196D18C", VA = "0x196D18C")]
	[DebuggerHidden]
	private IEnumerator PlayBonusStartAnim(BonusGameParameters parameters)
	{
		return null;
	}

	[Token(Token = "0x6000D14")]
	protected abstract IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome);

	[Token(Token = "0x6000D15")]
	[Address(RVA = "0x196D220", Offset = "0x196D220", VA = "0x196D220")]
	[DebuggerHidden]
	private IEnumerator PlayBonusEndAnim(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000D16")]
	[Address(RVA = "0x196D2C8", Offset = "0x196D2C8", VA = "0x196D2C8", Slot = "6")]
	protected virtual void CleanUp(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
	}

	[Token(Token = "0x6000D17")]
	[Address(RVA = "0x196D2CC", Offset = "0x196D2CC", VA = "0x196D2CC")]
	[DebuggerHidden]
	private IEnumerator UpdateWinWindow(long value, float delay)
	{
		return null;
	}

	[Token(Token = "0x6000D18")]
	[Address(RVA = "0x196D360", Offset = "0x196D360", VA = "0x196D360", Slot = "7")]
	public virtual CurrencyLoggingCategory GetLoggingCategory()
	{
		return default;
	}

	[Token(Token = "0x6000D19")]
	[Address(RVA = "0x196D368", Offset = "0x196D368", VA = "0x196D368")]
	protected void StartIdleTimer()
	{
	}

	[Token(Token = "0x6000D1A")]
	[Address(RVA = "0x196D3F0", Offset = "0x196D3F0", VA = "0x196D3F0")]
	private void AddBigWinOutcome(BonusGameOutcome bonusOutcome, SlotMachine slotMachine)
	{
	}

	[Token(Token = "0x6000D1B")]
	[Address(RVA = "0x196D7D0", Offset = "0x196D7D0", VA = "0x196D7D0")]
	protected bool IsIdle()
	{
		return default;
	}

	[Token(Token = "0x6000D1C")]
	[Address(RVA = "0x196D890", Offset = "0x196D890", VA = "0x196D890")]
	public void SetOnBonusStartAnimName(string name)
	{
	}

	[Token(Token = "0x6000D1D")]
	[Address(RVA = "0x196D8BC", Offset = "0x196D8BC", VA = "0x196D8BC")]
	public void SetOnBonusEndAnimName(string name)
	{
	}
}
