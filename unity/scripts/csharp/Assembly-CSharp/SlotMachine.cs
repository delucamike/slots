using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x20002FC")]
public class SlotMachine : MonoBehaviour
{
	[Token(Token = "0x20002FD")]
	private class TaskComparer : IComparer<KeyValuePair<Func<SpinSequenceOutcome, IEnumerator>, int>>
	{
		[Token(Token = "0x600128A")]
		[Address(RVA = "0x1899504", Offset = "0x1899504", VA = "0x1899504")]
		public TaskComparer()
		{
		}

		[Token(Token = "0x600128B")]
		[Address(RVA = "0x189ABA4", Offset = "0x189ABA4", VA = "0x189ABA4", Slot = "4")]
		public int Compare(KeyValuePair<Func<SpinSequenceOutcome, IEnumerator>, int> a, KeyValuePair<Func<SpinSequenceOutcome, IEnumerator>, int> b)
		{
			return default;
		}
	}

	[Token(Token = "0x2000C21")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82FFF0", Offset = "0x82FFF0")]
	private sealed class _003CRequestSpinCoroutine_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003CB3")]
		[FieldOffset(Offset = "0x10")]
		internal SlotMachine _0024this;

		[Token(Token = "0x4003CB4")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003CB5")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003CB6")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000B1F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60050F0")]
			[Address(RVA = "0x189A2F0", Offset = "0x189A2F0", VA = "0x189A2F0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B20")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60050F1")]
			[Address(RVA = "0x189A2F8", Offset = "0x189A2F8", VA = "0x189A2F8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60050EE")]
		[Address(RVA = "0x1899DE0", Offset = "0x1899DE0", VA = "0x1899DE0")]
		[DebuggerHidden]
		public _003CRequestSpinCoroutine_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60050EF")]
		[Address(RVA = "0x189A250", Offset = "0x189A250", VA = "0x189A250", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60050F2")]
		[Address(RVA = "0x189A300", Offset = "0x189A300", VA = "0x189A300", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60050F3")]
		[Address(RVA = "0x189A314", Offset = "0x189A314", VA = "0x189A314", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C22")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x830050", Offset = "0x830050")]
	private sealed class _003CVerifySpinRequest_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003CB7")]
		[FieldOffset(Offset = "0x10")]
		internal List<KeyValuePair<Func<SpinSequenceOutcome, IEnumerator>, int>>.Enumerator _0024locvar0;

		[Token(Token = "0x4003CB8")]
		[FieldOffset(Offset = "0x30")]
		internal KeyValuePair<Func<SpinSequenceOutcome, IEnumerator>, int> _003Ctask_003E__1;

		[Token(Token = "0x4003CB9")]
		[FieldOffset(Offset = "0x40")]
		internal List<KeyValuePair<Func<SpinSequenceOutcome, IEnumerator>, int>>.Enumerator _0024locvar1;

		[Token(Token = "0x4003CBA")]
		[FieldOffset(Offset = "0x60")]
		internal KeyValuePair<Func<SpinSequenceOutcome, IEnumerator>, int> _003Ctask_003E__2;

		[Token(Token = "0x4003CBB")]
		[FieldOffset(Offset = "0x70")]
		internal long _003CtotalAmount_003E__0;

		[Token(Token = "0x4003CBC")]
		[FieldOffset(Offset = "0x78")]
		internal SlotMachine _0024this;

		[Token(Token = "0x4003CBD")]
		[FieldOffset(Offset = "0x80")]
		internal object _0024current;

		[Token(Token = "0x4003CBE")]
		[FieldOffset(Offset = "0x88")]
		internal bool _0024disposing;

		[Token(Token = "0x4003CBF")]
		[FieldOffset(Offset = "0x8C")]
		internal int _0024PC;

		[Token(Token = "0x17000B21")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60050F6")]
			[Address(RVA = "0x189AA88", Offset = "0x189AA88", VA = "0x189AA88", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B22")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60050F7")]
			[Address(RVA = "0x189AA90", Offset = "0x189AA90", VA = "0x189AA90", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60050F4")]
		[Address(RVA = "0x1899DE8", Offset = "0x1899DE8", VA = "0x1899DE8")]
		[DebuggerHidden]
		public _003CVerifySpinRequest_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60050F5")]
		[Address(RVA = "0x189A378", Offset = "0x189A378", VA = "0x189A378", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60050F8")]
		[Address(RVA = "0x189AA98", Offset = "0x189AA98", VA = "0x189AA98", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60050F9")]
		[Address(RVA = "0x189AB40", Offset = "0x189AB40", VA = "0x189AB40", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C23")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8300B0", Offset = "0x8300B0")]
	private sealed class _003CPerformSpin_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003CC0")]
		[FieldOffset(Offset = "0x10")]
		internal SpinSequenceOutcome outcome;

		[Token(Token = "0x4003CC1")]
		[FieldOffset(Offset = "0x18")]
		internal SpinOutcome _003Cresult_003E__0;

		[Token(Token = "0x4003CC2")]
		[FieldOffset(Offset = "0x20")]
		internal SlotMachine _0024this;

		[Token(Token = "0x4003CC3")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003CC4")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003CC5")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000B23")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60050FC")]
			[Address(RVA = "0x189A0E0", Offset = "0x189A0E0", VA = "0x189A0E0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B24")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60050FD")]
			[Address(RVA = "0x189A0E8", Offset = "0x189A0E8", VA = "0x189A0E8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60050FA")]
		[Address(RVA = "0x1899E7C", Offset = "0x1899E7C", VA = "0x1899E7C")]
		[DebuggerHidden]
		public _003CPerformSpin_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x60050FB")]
		[Address(RVA = "0x1899F6C", Offset = "0x1899F6C", VA = "0x1899F6C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60050FE")]
		[Address(RVA = "0x189A0F0", Offset = "0x189A0F0", VA = "0x189A0F0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60050FF")]
		[Address(RVA = "0x189A104", Offset = "0x189A104", VA = "0x189A104", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001194")]
	[FieldOffset(Offset = "0x18")]
	public bool LogSequenceResult;

	[Token(Token = "0x4001195")]
	[FieldOffset(Offset = "0x19")]
	private bool _autoPlay;

	[Token(Token = "0x4001196")]
	[FieldOffset(Offset = "0x20")]
	public SpinController MainSpinController;

	[Token(Token = "0x4001197")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private PaytableAsset _paytableAsset;

	[Token(Token = "0x4001198")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private string _costToCoverTableName;

	[Token(Token = "0x4001199")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private float _autospinDelay;

	[Token(Token = "0x400119A")]
	[FieldOffset(Offset = "0x40")]
	public long TotalBet;

	[Token(Token = "0x400119B")]
	[FieldOffset(Offset = "0x48")]
	public int NumLines;

	[Token(Token = "0x400119C")]
	[FieldOffset(Offset = "0x4C")]
	public int CostToCover;

	[Token(Token = "0x400119D")]
	[FieldOffset(Offset = "0x50")]
	public long MaxBet;

	[Token(Token = "0x400119E")]
	[FieldOffset(Offset = "0x58")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82FC58", Offset = "0x82FC58")]
	public UnityEvent OnInsufficientFunds;

	[Token(Token = "0x400119F")]
	[FieldOffset(Offset = "0x60")]
	[AttributeAttribute(Name = "FormerlySerializedAsAttribute", RVA = "0x82FC90", Offset = "0x82FC90")]
	public UnityEvent OnSpinStarted;

	[Token(Token = "0x40011A0")]
	[FieldOffset(Offset = "0x68")]
	[AttributeAttribute(Name = "FormerlySerializedAsAttribute", RVA = "0x82FCC8", Offset = "0x82FCC8")]
	public UnityEvent OnSpinEnded;

	[Token(Token = "0x40011A1")]
	[FieldOffset(Offset = "0x70")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82FD00", Offset = "0x82FD00")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82FD00", Offset = "0x82FD00")]
	private Action<SpinSequenceOutcome> m_OnSequenceStart;

	[Token(Token = "0x40011A2")]
	[FieldOffset(Offset = "0x78")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82FD3C", Offset = "0x82FD3C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82FD3C", Offset = "0x82FD3C")]
	private Action<SpinSequenceOutcome> m_OnSequenceResult;

	[Token(Token = "0x40011A3")]
	[FieldOffset(Offset = "0x80")]
	public UnityEventBool OnAutospinToggled;

	[Token(Token = "0x40011A4")]
	[FieldOffset(Offset = "0x88")]
	public UnityEvent OnAutoSpin;

	[Token(Token = "0x40011A5")]
	[FieldOffset(Offset = "0x90")]
	public UnityEvent OnNormalSpin;

	[Token(Token = "0x40011A6")]
	[FieldOffset(Offset = "0x98")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82FD78", Offset = "0x82FD78")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82FD78", Offset = "0x82FD78")]
	private Action m_OnPaytableChange;

	[Token(Token = "0x40011AA")]
	[FieldOffset(Offset = "0xB8")]
	private bool _isInSpin;

	[Token(Token = "0x40011AB")]
	[FieldOffset(Offset = "0xB9")]
	private bool _isAutospin;

	[Token(Token = "0x40011AC")]
	[FieldOffset(Offset = "0xC0")]
	private SpinSequenceOutcome _currentSpinSequenceOutcome;

	[Token(Token = "0x40011AD")]
	[FieldOffset(Offset = "0xC8")]
	private List<KeyValuePair<Func<SpinSequenceOutcome, IEnumerator>, int>> _preSpinTasks;

	[Token(Token = "0x40011AE")]
	[FieldOffset(Offset = "0xD0")]
	private List<KeyValuePair<Func<SpinSequenceOutcome, IEnumerator>, int>> _postSpinTasks;

	[Token(Token = "0x40011AF")]
	[FieldOffset(Offset = "0xD8")]
	private TaskComparer _taskComparer;

	[Token(Token = "0x170001F4")]
	public bool AutoPlay
	{
		[Token(Token = "0x6001261")]
		[Address(RVA = "0x188305C", Offset = "0x188305C", VA = "0x188305C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001262")]
		[Address(RVA = "0x1898BA0", Offset = "0x1898BA0", VA = "0x1898BA0")]
		set
		{
		}
	}

	[Token(Token = "0x170001F5")]
	public PaytableAsset PaytableAsset
	{
		[Token(Token = "0x6001263")]
		[Address(RVA = "0x1898BAC", Offset = "0x1898BAC", VA = "0x1898BAC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001264")]
		[Address(RVA = "0x189796C", Offset = "0x189796C", VA = "0x189796C")]
		set
		{
		}
	}

	[Token(Token = "0x170001F6")]
	public Paytable Paytable
	{
		[Token(Token = "0x6001265")]
		[Address(RVA = "0x1897BA4", Offset = "0x1897BA4", VA = "0x1897BA4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170001F7")]
	public ulong MaxBetPerItem
	{
		[Token(Token = "0x6001266")]
		[Address(RVA = "0x1898C90", Offset = "0x1898C90", VA = "0x1898C90")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170001F8")]
	public long BetPerLine
	{
		[Token(Token = "0x6001267")]
		[Address(RVA = "0x1898CC0", Offset = "0x1898CC0", VA = "0x1898CC0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170001F9")]
	public double AdjustedBet
	{
		[Token(Token = "0x6001268")]
		[Address(RVA = "0x1898CDC", Offset = "0x1898CDC", VA = "0x1898CDC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170001FA")]
	[field: Token(Token = "0x40011A7")]
	[field: FieldOffset(Offset = "0xA0")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82FDB4", Offset = "0x82FDB4")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82FDB4", Offset = "0x82FDB4")]
	public bool IsInSpinSequence
	{
		[Token(Token = "0x600126F")]
		[Address(RVA = "0x1898090", Offset = "0x1898090", VA = "0x1898090")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82FEE0", Offset = "0x82FEE0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001270")]
		[Address(RVA = "0x1899288", Offset = "0x1899288", VA = "0x1899288")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82FEF0", Offset = "0x82FEF0")]
		private set
		{
		}
	}

	[Token(Token = "0x170001FB")]
	[field: Token(Token = "0x40011A8")]
	[field: FieldOffset(Offset = "0xA8")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82FDF0", Offset = "0x82FDF0")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82FDF0", Offset = "0x82FDF0")]
	public Action OnSkipRequested
	{
		[Token(Token = "0x6001271")]
		[Address(RVA = "0x1899294", Offset = "0x1899294", VA = "0x1899294")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82FF00", Offset = "0x82FF00")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001272")]
		[Address(RVA = "0x189929C", Offset = "0x189929C", VA = "0x189929C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82FF10", Offset = "0x82FF10")]
		set
		{
		}
	}

	[Token(Token = "0x170001FC")]
	[field: Token(Token = "0x40011A9")]
	[field: FieldOffset(Offset = "0xB0")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82FE2C", Offset = "0x82FE2C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82FE2C", Offset = "0x82FE2C")]
	public Action OnForceStopRequested
	{
		[Token(Token = "0x6001273")]
		[Address(RVA = "0x18992A4", Offset = "0x18992A4", VA = "0x18992A4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82FF20", Offset = "0x82FF20")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001274")]
		[Address(RVA = "0x18992AC", Offset = "0x18992AC", VA = "0x18992AC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82FF30", Offset = "0x82FF30")]
		set
		{
		}
	}

	[Token(Token = "0x170001FD")]
	public bool IsAutoSpin
	{
		[Token(Token = "0x6001275")]
		[Address(RVA = "0x18992B4", Offset = "0x18992B4", VA = "0x18992B4")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001276")]
		[Address(RVA = "0x18992BC", Offset = "0x18992BC", VA = "0x18992BC")]
		set
		{
		}
	}

	[Token(Token = "0x170001FE")]
	[field: Token(Token = "0x40011B0")]
	[field: FieldOffset(Offset = "0xE0")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82FE68", Offset = "0x82FE68")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82FE68", Offset = "0x82FE68")]
	public Func<long, bool> AttemptPaymentMethod
	{
		[Token(Token = "0x6001277")]
		[Address(RVA = "0x1899448", Offset = "0x1899448", VA = "0x1899448")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82FF40", Offset = "0x82FF40")]
		private get
		{
			return null;
		}
		[Token(Token = "0x6001278")]
		[Address(RVA = "0x18975E8", Offset = "0x18975E8", VA = "0x18975E8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82FF50", Offset = "0x82FF50")]
		set
		{
		}
	}

	[Token(Token = "0x170001FF")]
	[field: Token(Token = "0x40011B1")]
	[field: FieldOffset(Offset = "0xE8")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82FEA4", Offset = "0x82FEA4")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82FEA4", Offset = "0x82FEA4")]
	public Action<long, BaseOutcome, CurrencyLoggingCategory, bool> AddCurrencyMethod
	{
		[Token(Token = "0x6001279")]
		[Address(RVA = "0x1899450", Offset = "0x1899450", VA = "0x1899450")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82FF60", Offset = "0x82FF60")]
		private get
		{
			return null;
		}
		[Token(Token = "0x600127A")]
		[Address(RVA = "0x18975F0", Offset = "0x18975F0", VA = "0x18975F0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82FF70", Offset = "0x82FF70")]
		set
		{
		}
	}

	[Token(Token = "0x14000092")]
	public event Action<SpinSequenceOutcome> OnSequenceStart
	{
		[Token(Token = "0x6001269")]
		[Address(RVA = "0x1898D18", Offset = "0x1898D18", VA = "0x1898D18")]
		add
		{
		}
		[Token(Token = "0x600126A")]
		[Address(RVA = "0x1898E00", Offset = "0x1898E00", VA = "0x1898E00")]
		remove
		{
		}
	}

	[Token(Token = "0x14000093")]
	public event Action<SpinSequenceOutcome> OnSequenceResult
	{
		[Token(Token = "0x600126B")]
		[Address(RVA = "0x1898EE8", Offset = "0x1898EE8", VA = "0x1898EE8")]
		add
		{
		}
		[Token(Token = "0x600126C")]
		[Address(RVA = "0x1898FD0", Offset = "0x1898FD0", VA = "0x1898FD0")]
		remove
		{
		}
	}

	[Token(Token = "0x14000094")]
	public event Action OnPaytableChange
	{
		[Token(Token = "0x600126D")]
		[Address(RVA = "0x18990B8", Offset = "0x18990B8", VA = "0x18990B8")]
		add
		{
		}
		[Token(Token = "0x600126E")]
		[Address(RVA = "0x18991A0", Offset = "0x18991A0", VA = "0x18991A0")]
		remove
		{
		}
	}

	[Token(Token = "0x6001260")]
	[Address(RVA = "0x1898B40", Offset = "0x1898B40", VA = "0x1898B40")]
	public SlotMachine()
	{
	}

	[Token(Token = "0x600127B")]
	[Address(RVA = "0x1899458", Offset = "0x1899458", VA = "0x1899458")]
	private void Awake()
	{
	}

	[Token(Token = "0x600127C")]
	[Address(RVA = "0x189950C", Offset = "0x189950C", VA = "0x189950C")]
	private void Start()
	{
	}

	[Token(Token = "0x600127D")]
	[Address(RVA = "0x18995F4", Offset = "0x18995F4", VA = "0x18995F4")]
	public void AddPostSpinTask(Func<SpinSequenceOutcome, IEnumerator> task, int priority = 0)
	{
	}

	[Token(Token = "0x600127E")]
	[Address(RVA = "0x18997C8", Offset = "0x18997C8", VA = "0x18997C8")]
	public void RemovePostSpinTask(Func<SpinSequenceOutcome, IEnumerator> task)
	{
	}

	[Token(Token = "0x600127F")]
	[Address(RVA = "0x1899958", Offset = "0x1899958", VA = "0x1899958")]
	public void AddPreSpinTask(Func<SpinSequenceOutcome, IEnumerator> task, int priority = 0)
	{
	}

	[Token(Token = "0x6001280")]
	[Address(RVA = "0x1899B30", Offset = "0x1899B30", VA = "0x1899B30")]
	public void RemovePreSpinTask(Func<SpinSequenceOutcome, IEnumerator> task)
	{
	}

	[Token(Token = "0x6001281")]
	[Address(RVA = "0x1899CC0", Offset = "0x1899CC0", VA = "0x1899CC0")]
	public void ToggleAutospin()
	{
	}

	[Token(Token = "0x6001282")]
	[Address(RVA = "0x1897254", Offset = "0x1897254", VA = "0x1897254")]
	public void RequestSpin()
	{
	}

	[Token(Token = "0x6001283")]
	[Address(RVA = "0x1899D74", Offset = "0x1899D74", VA = "0x1899D74")]
	[DebuggerHidden]
	public IEnumerator RequestSpinCoroutine()
	{
		return null;
	}

	[Token(Token = "0x6001284")]
	[Address(RVA = "0x18993DC", Offset = "0x18993DC", VA = "0x18993DC")]
	[DebuggerHidden]
	private IEnumerator VerifySpinRequest()
	{
		return null;
	}

	[Token(Token = "0x6001285")]
	[Address(RVA = "0x1898BB4", Offset = "0x1898BB4", VA = "0x1898BB4")]
	private void RefreshCostToCover()
	{
	}

	[Token(Token = "0x6001286")]
	[Address(RVA = "0x1899D04", Offset = "0x1899D04", VA = "0x1899D04")]
	private void SlamStop()
	{
	}

	[Token(Token = "0x6001287")]
	[Address(RVA = "0x1897FBC", Offset = "0x1897FBC", VA = "0x1897FBC")]
	public void ForceSpinSequenceStop()
	{
	}

	[Token(Token = "0x6001288")]
	[Address(RVA = "0x1899DF0", Offset = "0x1899DF0", VA = "0x1899DF0")]
	[DebuggerHidden]
	private IEnumerator PerformSpin(SpinSequenceOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6001289")]
	[Address(RVA = "0x188023C", Offset = "0x188023C", VA = "0x188023C")]
	public void AddCurrency(BaseOutcome outcome, CurrencyLoggingCategory loggingCategory, bool display = true)
	{
	}
}
