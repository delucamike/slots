using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20001BC")]
public class SlotLikeMinigame : MinigameBase
{
	[Token(Token = "0x2000B07")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821F9C", Offset = "0x821F9C")]
	private sealed class _003CPlayDemo_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40036B1")]
		[FieldOffset(Offset = "0x10")]
		internal ScriptedDemoHandler[] _0024locvar0;

		[Token(Token = "0x40036B2")]
		[FieldOffset(Offset = "0x18")]
		internal int _0024locvar1;

		[Token(Token = "0x40036B3")]
		[FieldOffset(Offset = "0x20")]
		internal ScriptedDemoHandler[] _0024locvar2;

		[Token(Token = "0x40036B4")]
		[FieldOffset(Offset = "0x28")]
		internal int _0024locvar3;

		[Token(Token = "0x40036B5")]
		[FieldOffset(Offset = "0x30")]
		internal ScriptedDemoHandler[] _0024locvar4;

		[Token(Token = "0x40036B6")]
		[FieldOffset(Offset = "0x38")]
		internal int _0024locvar5;

		[Token(Token = "0x40036B7")]
		[FieldOffset(Offset = "0x40")]
		internal SlotLikeMinigame _0024this;

		[Token(Token = "0x40036B8")]
		[FieldOffset(Offset = "0x48")]
		internal object _0024current;

		[Token(Token = "0x40036B9")]
		[FieldOffset(Offset = "0x50")]
		internal bool _0024disposing;

		[Token(Token = "0x40036BA")]
		[FieldOffset(Offset = "0x54")]
		internal int _0024PC;

		[Token(Token = "0x1700099F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004BA6")]
			[Address(RVA = "0x1898784", Offset = "0x1898784", VA = "0x1898784", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009A0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004BA7")]
			[Address(RVA = "0x189878C", Offset = "0x189878C", VA = "0x189878C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004BA4")]
		[Address(RVA = "0x1897218", Offset = "0x1897218", VA = "0x1897218")]
		[DebuggerHidden]
		public _003CPlayDemo_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004BA5")]
		[Address(RVA = "0x18980B4", Offset = "0x18980B4", VA = "0x18980B4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004BA8")]
		[Address(RVA = "0x1898794", Offset = "0x1898794", VA = "0x1898794", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004BA9")]
		[Address(RVA = "0x18987A8", Offset = "0x18987A8", VA = "0x18987A8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6004BAA")]
		[Address(RVA = "0x189880C", Offset = "0x189880C", VA = "0x189880C")]
		internal bool _003C_003Em__0()
		{
			return default;
		}

		[Token(Token = "0x6004BAB")]
		[Address(RVA = "0x1898848", Offset = "0x1898848", VA = "0x1898848")]
		internal bool _003C_003Em__1()
		{
			return default;
		}
	}

	[Token(Token = "0x2000B08")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821FFC", Offset = "0x821FFC")]
	private sealed class _003CPlayIntro_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40036BB")]
		[FieldOffset(Offset = "0x10")]
		internal bool saved;

		[Token(Token = "0x40036BC")]
		[FieldOffset(Offset = "0x18")]
		internal SlotLikeMinigame _0024this;

		[Token(Token = "0x40036BD")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40036BE")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40036BF")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x170009A1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004BAE")]
			[Address(RVA = "0x1898AB8", Offset = "0x1898AB8", VA = "0x1898AB8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009A2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004BAF")]
			[Address(RVA = "0x1898AC0", Offset = "0x1898AC0", VA = "0x1898AC0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004BAC")]
		[Address(RVA = "0x189768C", Offset = "0x189768C", VA = "0x189768C")]
		[DebuggerHidden]
		public _003CPlayIntro_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004BAD")]
		[Address(RVA = "0x1898884", Offset = "0x1898884", VA = "0x1898884", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004BB0")]
		[Address(RVA = "0x1898AC8", Offset = "0x1898AC8", VA = "0x1898AC8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004BB1")]
		[Address(RVA = "0x1898ADC", Offset = "0x1898ADC", VA = "0x1898ADC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000876")]
	[FieldOffset(Offset = "0x48")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x4000877")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private RawImage _slotQuadImage;

	[Token(Token = "0x4000878")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private MeshRenderer[] _meshRenderers;

	[Token(Token = "0x4000879")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private string _savedAnimEvent;

	[Token(Token = "0x400087A")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private string _gameInAnimEvent;

	[Token(Token = "0x400087B")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private string _gemAnimEventRoot;

	[Token(Token = "0x400087C")]
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	private string _setupAnimEventRoot;

	[Token(Token = "0x400087E")]
	[FieldOffset(Offset = "0x88")]
	public IEnumerator OnMachineInitialized;

	[Token(Token = "0x400087F")]
	[FieldOffset(Offset = "0x90")]
	private ScriptedDemoHandler[] _demoHandlers;

	[Token(Token = "0x4000880")]
	private const string _kRewardID = "{0}_Result";

	[Token(Token = "0x4000881")]
	[FieldOffset(Offset = "0x98")]
	private bool _needActivation;

	[Token(Token = "0x4000882")]
	[FieldOffset(Offset = "0xA0")]
	private string _activationId;

	[Token(Token = "0x4000883")]
	[FieldOffset(Offset = "0xA8")]
	private bool _isResumedActivation;

	[Token(Token = "0x170000EF")]
	[field: Token(Token = "0x400087D")]
	[field: FieldOffset(Offset = "0x80")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821EE8", Offset = "0x821EE8")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x821EE8", Offset = "0x821EE8")]
	public GRWTSpinStatusSerializer MinigameSerializer
	{
		[Token(Token = "0x60009DF")]
		[Address(RVA = "0x1896BDC", Offset = "0x1896BDC", VA = "0x1896BDC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821F24", Offset = "0x821F24")]
		get
		{
			return null;
		}
		[Token(Token = "0x60009E0")]
		[Address(RVA = "0x1896BE4", Offset = "0x1896BE4", VA = "0x1896BE4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821F34", Offset = "0x821F34")]
		private set
		{
		}
	}

	[Token(Token = "0x170000F0")]
	public SlotMachine SlotMachine
	{
		[Token(Token = "0x60009F3")]
		[Address(RVA = "0x18980A4", Offset = "0x18980A4", VA = "0x18980A4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60009DE")]
	[Address(RVA = "0x1896B54", Offset = "0x1896B54", VA = "0x1896B54")]
	public SlotLikeMinigame()
	{
	}

	[Token(Token = "0x60009E1")]
	[Address(RVA = "0x1896BEC", Offset = "0x1896BEC", VA = "0x1896BEC", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x60009E2")]
	[Address(RVA = "0x1896EC0", Offset = "0x1896EC0", VA = "0x1896EC0")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60009E3")]
	[Address(RVA = "0x189700C", Offset = "0x189700C", VA = "0x189700C")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x60009E4")]
	[Address(RVA = "0x18970D4", Offset = "0x18970D4", VA = "0x18970D4")]
	protected void OnDestroy()
	{
	}

	[Token(Token = "0x60009E5")]
	[Address(RVA = "0x18971AC", Offset = "0x18971AC", VA = "0x18971AC", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator PlayDemo()
	{
		return null;
	}

	[Token(Token = "0x60009E6")]
	[Address(RVA = "0x1897220", Offset = "0x1897220", VA = "0x1897220", Slot = "6")]
	public override void StartMinigame()
	{
	}

	[Token(Token = "0x60009E7")]
	[Address(RVA = "0x189728C", Offset = "0x189728C", VA = "0x189728C", Slot = "8")]
	public override void ActivateMinigame(string eventId, bool saved)
	{
	}

	[Token(Token = "0x60009E8")]
	[Address(RVA = "0x18975F8", Offset = "0x18975F8", VA = "0x18975F8")]
	[DebuggerHidden]
	private IEnumerator PlayIntro(bool saved)
	{
		return null;
	}

	[Token(Token = "0x60009E9")]
	[Address(RVA = "0x1897694", Offset = "0x1897694", VA = "0x1897694")]
	public void FinishMinigame()
	{
	}

	[Token(Token = "0x60009EA")]
	[Address(RVA = "0x18978C8", Offset = "0x18978C8", VA = "0x18978C8", Slot = "9")]
	public override void SwitchPaytable(PaytableAsset paytable, ScriptedDemoStops demoCheatData)
	{
	}

	[Token(Token = "0x60009EB")]
	[Address(RVA = "0x1897A8C", Offset = "0x1897A8C", VA = "0x1897A8C")]
	public long GetMaximumWin()
	{
		return default;
	}

	[Token(Token = "0x60009EC")]
	[Address(RVA = "0x1897C48", Offset = "0x1897C48", VA = "0x1897C48")]
	public long GetMinimumWin()
	{
		return default;
	}

	[Token(Token = "0x60009ED")]
	[Address(RVA = "0x1897D60", Offset = "0x1897D60", VA = "0x1897D60")]
	public long GetJackpotAmount()
	{
		return default;
	}

	[Token(Token = "0x60009EE")]
	[Address(RVA = "0x1897E08", Offset = "0x1897E08", VA = "0x1897E08")]
	public JackpotCollectionBonus GetJackpotBonus()
	{
		return null;
	}

	[Token(Token = "0x60009EF")]
	[Address(RVA = "0x1897E64", Offset = "0x1897E64", VA = "0x1897E64", Slot = "7")]
	public override void StopDemo()
	{
	}

	[Token(Token = "0x60009F0")]
	[Address(RVA = "0x1898044", Offset = "0x1898044", VA = "0x1898044")]
	private bool CheckPayment(long amount)
	{
		return default;
	}

	[Token(Token = "0x60009F1")]
	[Address(RVA = "0x1898098", Offset = "0x1898098", VA = "0x1898098")]
	private bool CheckPaymentDemo(long amount)
	{
		return default;
	}

	[Token(Token = "0x60009F2")]
	[Address(RVA = "0x18980A0", Offset = "0x18980A0", VA = "0x18980A0")]
	private void AddCurrency(long amount, BaseOutcome addedOutcome, CurrencyLoggingCategory loggingCategory, bool display)
	{
	}

	[Token(Token = "0x60009F4")]
	[Address(RVA = "0x18980AC", Offset = "0x18980AC", VA = "0x18980AC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821F64", Offset = "0x821F64")]
	[DebuggerHidden]
	private IEnumerator _003CPlayDemo_003E__BaseCallProxy0()
	{
		return null;
	}
}
