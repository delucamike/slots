using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Token(Token = "0x20001B6")]
public class MinigameAnimScheduler : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20001B7")]
	public class MinigameAnimSchedulerEvent
	{
		[Serializable]
		[Token(Token = "0x20001B8")]
		public class AnimationPhase
		{
			[Token(Token = "0x4000864")]
			[FieldOffset(Offset = "0x10")]
			public List<AnimatorSchedulerData> AnimatorData;

			[Token(Token = "0x60009D0")]
			[Address(RVA = "0x18B32A0", Offset = "0x18B32A0", VA = "0x18B32A0")]
			public AnimationPhase()
			{
			}
		}

		[Serializable]
		[Token(Token = "0x20001B9")]
		public class AnimatorSchedulerData
		{
			[Token(Token = "0x4000865")]
			[FieldOffset(Offset = "0x10")]
			public AnimatorParameter Parameter;

			[Token(Token = "0x4000866")]
			[FieldOffset(Offset = "0x18")]
			public string EndStateId;

			[Token(Token = "0x4000867")]
			[FieldOffset(Offset = "0x20")]
			public int EndStateLayer;

			[Token(Token = "0x4000868")]
			[FieldOffset(Offset = "0x24")]
			public bool WaitForEnd;

			[Token(Token = "0x4000869")]
			[FieldOffset(Offset = "0x28")]
			public Animator Animator;

			[Token(Token = "0x60009D1")]
			[Address(RVA = "0x18B32A8", Offset = "0x18B32A8", VA = "0x18B32A8")]
			public AnimatorSchedulerData()
			{
			}
		}

		[Token(Token = "0x4000862")]
		[FieldOffset(Offset = "0x10")]
		public string Id;

		[Token(Token = "0x4000863")]
		[FieldOffset(Offset = "0x18")]
		public List<AnimationPhase> AnimationPhases;

		[Token(Token = "0x60009CF")]
		[Address(RVA = "0x18B3298", Offset = "0x18B3298", VA = "0x18B3298")]
		public MinigameAnimSchedulerEvent()
		{
		}
	}

	[Token(Token = "0x2000B00")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821B5C", Offset = "0x821B5C")]
	private sealed class _003CSetParameter_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003682")]
		[FieldOffset(Offset = "0x10")]
		internal AnimatorParameter parameter;

		[Token(Token = "0x4003683")]
		[FieldOffset(Offset = "0x18")]
		internal Animator animator;

		[Token(Token = "0x4003684")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003685")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003686")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000991")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004B7C")]
			[Address(RVA = "0x18B2FE4", Offset = "0x18B2FE4", VA = "0x18B2FE4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000992")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004B7D")]
			[Address(RVA = "0x18B2FEC", Offset = "0x18B2FEC", VA = "0x18B2FEC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004B7A")]
		[Address(RVA = "0x18B248C", Offset = "0x18B248C", VA = "0x18B248C")]
		[DebuggerHidden]
		public _003CSetParameter_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004B7B")]
		[Address(RVA = "0x18B2F4C", Offset = "0x18B2F4C", VA = "0x18B2F4C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004B7E")]
		[Address(RVA = "0x18B2FF4", Offset = "0x18B2FF4", VA = "0x18B2FF4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004B7F")]
		[Address(RVA = "0x18B3008", Offset = "0x18B3008", VA = "0x18B3008", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B01")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821BBC", Offset = "0x821BBC")]
	private sealed class _003CWaitForAnim_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003687")]
		[FieldOffset(Offset = "0x10")]
		internal AnimatorParameter parameter;

		[Token(Token = "0x4003688")]
		[FieldOffset(Offset = "0x18")]
		internal Animator animator;

		[Token(Token = "0x4003689")]
		[FieldOffset(Offset = "0x20")]
		internal string endState;

		[Token(Token = "0x400368A")]
		[FieldOffset(Offset = "0x28")]
		internal int endStateLayer;

		[Token(Token = "0x400368B")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x400368C")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x400368D")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000993")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004B82")]
			[Address(RVA = "0x18B3210", Offset = "0x18B3210", VA = "0x18B3210", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000994")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004B83")]
			[Address(RVA = "0x18B3218", Offset = "0x18B3218", VA = "0x18B3218", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004B80")]
		[Address(RVA = "0x18B2494", Offset = "0x18B2494", VA = "0x18B2494")]
		[DebuggerHidden]
		public _003CWaitForAnim_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004B81")]
		[Address(RVA = "0x18B306C", Offset = "0x18B306C", VA = "0x18B306C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004B84")]
		[Address(RVA = "0x18B3220", Offset = "0x18B3220", VA = "0x18B3220", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004B85")]
		[Address(RVA = "0x18B3234", Offset = "0x18B3234", VA = "0x18B3234", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B02")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821C1C", Offset = "0x821C1C")]
	private sealed class _003CCreditRollingUpWithSound_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400368E")]
		[FieldOffset(Offset = "0x10")]
		internal long initialAmount;

		[Token(Token = "0x400368F")]
		[FieldOffset(Offset = "0x18")]
		internal long winAmount;

		[Token(Token = "0x4003690")]
		[FieldOffset(Offset = "0x20")]
		internal float time;

		[Token(Token = "0x4003691")]
		[FieldOffset(Offset = "0x28")]
		internal Text text;

		[Token(Token = "0x4003692")]
		[FieldOffset(Offset = "0x30")]
		internal MinigameAnimScheduler _0024this;

		[Token(Token = "0x4003693")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4003694")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003695")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000995")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004B88")]
			[Address(RVA = "0x18B2914", Offset = "0x18B2914", VA = "0x18B2914", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000996")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004B89")]
			[Address(RVA = "0x18B291C", Offset = "0x18B291C", VA = "0x18B291C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004B86")]
		[Address(RVA = "0x18B2570", Offset = "0x18B2570", VA = "0x18B2570")]
		[DebuggerHidden]
		public _003CCreditRollingUpWithSound_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004B87")]
		[Address(RVA = "0x18B27C0", Offset = "0x18B27C0", VA = "0x18B27C0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004B8A")]
		[Address(RVA = "0x18B2924", Offset = "0x18B2924", VA = "0x18B2924", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004B8B")]
		[Address(RVA = "0x18B2938", Offset = "0x18B2938", VA = "0x18B2938", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B03")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821C7C", Offset = "0x821C7C")]
	private sealed class _003CRollUpJackpot_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003696")]
		[FieldOffset(Offset = "0x10")]
		internal long startAmount;

		[Token(Token = "0x4003697")]
		[FieldOffset(Offset = "0x18")]
		internal long endAmount;

		[Token(Token = "0x4003698")]
		[FieldOffset(Offset = "0x20")]
		internal float rollingTime;

		[Token(Token = "0x4003699")]
		[FieldOffset(Offset = "0x28")]
		internal MinigameAnimScheduler _0024this;

		[Token(Token = "0x400369A")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x400369B")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x400369C")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000997")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004B8E")]
			[Address(RVA = "0x18B2EC4", Offset = "0x18B2EC4", VA = "0x18B2EC4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000998")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004B8F")]
			[Address(RVA = "0x18B2ECC", Offset = "0x18B2ECC", VA = "0x18B2ECC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004B8C")]
		[Address(RVA = "0x18B2654", Offset = "0x18B2654", VA = "0x18B2654")]
		[DebuggerHidden]
		public _003CRollUpJackpot_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6004B8D")]
		[Address(RVA = "0x18B2E04", Offset = "0x18B2E04", VA = "0x18B2E04", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004B90")]
		[Address(RVA = "0x18B2ED4", Offset = "0x18B2ED4", VA = "0x18B2ED4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004B91")]
		[Address(RVA = "0x18B2EE8", Offset = "0x18B2EE8", VA = "0x18B2EE8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B04")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821CDC", Offset = "0x821CDC")]
	private sealed class _003CPlayAmountRollingUpAnimation_003Ec__Iterator4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400369D")]
		[FieldOffset(Offset = "0x10")]
		internal long startAmount;

		[Token(Token = "0x400369E")]
		[FieldOffset(Offset = "0x18")]
		internal Text text;

		[Token(Token = "0x400369F")]
		[FieldOffset(Offset = "0x20")]
		internal long endAmount;

		[Token(Token = "0x40036A0")]
		[FieldOffset(Offset = "0x28")]
		internal long _003CdeltaAmount_003E__0;

		[Token(Token = "0x40036A1")]
		[FieldOffset(Offset = "0x30")]
		internal long _003CcurrentAmount_003E__0;

		[Token(Token = "0x40036A2")]
		[FieldOffset(Offset = "0x38")]
		internal float _003Ctimer_003E__0;

		[Token(Token = "0x40036A3")]
		[FieldOffset(Offset = "0x3C")]
		internal float rollingTime;

		[Token(Token = "0x40036A4")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x40036A5")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x40036A6")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x17000999")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004B94")]
			[Address(RVA = "0x18B2B28", Offset = "0x18B2B28", VA = "0x18B2B28", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700099A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004B95")]
			[Address(RVA = "0x18B2B30", Offset = "0x18B2B30", VA = "0x18B2B30", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004B92")]
		[Address(RVA = "0x18B2714", Offset = "0x18B2714", VA = "0x18B2714")]
		[DebuggerHidden]
		public _003CPlayAmountRollingUpAnimation_003Ec__Iterator4()
		{
		}

		[Token(Token = "0x6004B93")]
		[Address(RVA = "0x18B299C", Offset = "0x18B299C", VA = "0x18B299C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004B96")]
		[Address(RVA = "0x18B2B38", Offset = "0x18B2B38", VA = "0x18B2B38", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004B97")]
		[Address(RVA = "0x18B2B4C", Offset = "0x18B2B4C", VA = "0x18B2B4C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B05")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821D3C", Offset = "0x821D3C")]
	private sealed class _003CPlayGrantTotalRollingAnim_003Ec__Iterator5 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40036A7")]
		[FieldOffset(Offset = "0x10")]
		internal long currentAmount;

		[Token(Token = "0x40036A8")]
		[FieldOffset(Offset = "0x18")]
		internal long winAmount;

		[Token(Token = "0x40036A9")]
		[FieldOffset(Offset = "0x20")]
		internal MinigameAnimScheduler _0024this;

		[Token(Token = "0x40036AA")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x40036AB")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x40036AC")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x1700099B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004B9A")]
			[Address(RVA = "0x18B2D7C", Offset = "0x18B2D7C", VA = "0x18B2D7C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700099C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004B9B")]
			[Address(RVA = "0x18B2D84", Offset = "0x18B2D84", VA = "0x18B2D84", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004B98")]
		[Address(RVA = "0x18B27B8", Offset = "0x18B27B8", VA = "0x18B27B8")]
		[DebuggerHidden]
		public _003CPlayGrantTotalRollingAnim_003Ec__Iterator5()
		{
		}

		[Token(Token = "0x6004B99")]
		[Address(RVA = "0x18B2C3C", Offset = "0x18B2C3C", VA = "0x18B2C3C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004B9C")]
		[Address(RVA = "0x18B2D8C", Offset = "0x18B2D8C", VA = "0x18B2D8C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004B9D")]
		[Address(RVA = "0x18B2DA0", Offset = "0x18B2DA0", VA = "0x18B2DA0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000857")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[AttributeAttribute(Name = "FormerlySerializedAsAttribute", RVA = "0x821988", Offset = "0x821988")]
	private List<MinigameAnimSchedulerEvent> _schedulerEvents;

	[Token(Token = "0x4000858")]
	[FieldOffset(Offset = "0x20")]
	private List<SimpleRoutine> _animsToWait;

	[Token(Token = "0x4000859")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	protected UnityEvent _onCreditsRollingUp;

	[Token(Token = "0x400085A")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	protected UnityEvent _onCreditsRollingUpStop;

	[Token(Token = "0x400085B")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x8219F4", Offset = "0x8219F4")]
	[SerializeField]
	private float _maxAnimationTime;

	[Token(Token = "0x400085C")]
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	private float _minAnimationTime;

	[Token(Token = "0x400085D")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private Text _inGameWinsText;

	[Token(Token = "0x400085E")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private Text _jackpotText;

	[Token(Token = "0x400085F")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private string _startRollupAnimEvent;

	[Token(Token = "0x4000860")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private string _stopRollupAnimEvent;

	[Token(Token = "0x170000ED")]
	[field: Token(Token = "0x4000861")]
	[field: FieldOffset(Offset = "0x60")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821A90", Offset = "0x821A90")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x821A90", Offset = "0x821A90")]
	public long MinMaxWinDifference
	{
		[Token(Token = "0x60009C4")]
		[Address(RVA = "0x18B1EDC", Offset = "0x18B1EDC", VA = "0x18B1EDC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821ACC", Offset = "0x821ACC")]
		get
		{
			return default;
		}
		[Token(Token = "0x60009C5")]
		[Address(RVA = "0x18B1EE4", Offset = "0x18B1EE4", VA = "0x18B1EE4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821ADC", Offset = "0x821ADC")]
		set
		{
		}
	}

	[Token(Token = "0x60009C3")]
	[Address(RVA = "0x18B1E40", Offset = "0x18B1E40", VA = "0x18B1E40")]
	public MinigameAnimScheduler()
	{
	}

	[Token(Token = "0x60009C6")]
	[Address(RVA = "0x18B1EEC", Offset = "0x18B1EEC", VA = "0x18B1EEC")]
	public Routine PlayEvent(string id)
	{
		return null;
	}

	[Token(Token = "0x60009C7")]
	[Address(RVA = "0x18B20FC", Offset = "0x18B20FC", VA = "0x18B20FC")]
	private IEnumerator PlayPhase(MinigameAnimSchedulerEvent.AnimationPhase phase)
	{
		return null;
	}

	[Token(Token = "0x60009C8")]
	[Address(RVA = "0x18B2400", Offset = "0x18B2400", VA = "0x18B2400")]
	[DebuggerHidden]
	private IEnumerator SetParameter(Animator animator, AnimatorParameter parameter)
	{
		return null;
	}

	[Token(Token = "0x60009C9")]
	[Address(RVA = "0x18B2348", Offset = "0x18B2348", VA = "0x18B2348")]
	[DebuggerHidden]
	private IEnumerator WaitForAnim(Animator animator, AnimatorParameter parameter, string endState = "", int endStateLayer = 0)
	{
		return null;
	}

	[Token(Token = "0x60009CA")]
	[Address(RVA = "0x18B249C", Offset = "0x18B249C", VA = "0x18B249C")]
	[DebuggerHidden]
	public IEnumerator CreditRollingUpWithSound(long initialAmount, long winAmount, float time, Text text)
	{
		return null;
	}

	[Token(Token = "0x60009CB")]
	[Address(RVA = "0x18B2578", Offset = "0x18B2578", VA = "0x18B2578")]
	protected float GetCreditsRollingUpTime(long winAmount)
	{
		return default;
	}

	[Token(Token = "0x60009CC")]
	[Address(RVA = "0x18B259C", Offset = "0x18B259C", VA = "0x18B259C")]
	[DebuggerHidden]
	public IEnumerator RollUpJackpot(long startAmount, long endAmount, float rollingTime)
	{
		return null;
	}

	[Token(Token = "0x60009CD")]
	[Address(RVA = "0x18B265C", Offset = "0x18B265C", VA = "0x18B265C")]
	[DebuggerHidden]
	public IEnumerator PlayAmountRollingUpAnimation(long startAmount, long endAmount, float rollingTime, Text text)
	{
		return null;
	}

	[Token(Token = "0x60009CE")]
	[Address(RVA = "0x18B271C", Offset = "0x18B271C", VA = "0x18B271C")]
	[DebuggerHidden]
	public IEnumerator PlayGrantTotalRollingAnim(long currentAmount, long winAmount)
	{
		return null;
	}
}
