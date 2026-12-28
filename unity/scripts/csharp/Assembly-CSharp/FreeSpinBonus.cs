using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200022F")]
public class FreeSpinBonus : BonusGame
{
	[Token(Token = "0x2000230")]
	public class FreeSpinBonusOutcome : ExtraSpinOutcome
	{
		[Token(Token = "0x4000C73")]
		[FieldOffset(Offset = "0x44")]
		public int InitialFreeSpins;

		[Token(Token = "0x4000C74")]
		[FieldOffset(Offset = "0x48")]
		public int TotalFreeSpins;

		[Token(Token = "0x4000C75")]
		[FieldOffset(Offset = "0x4C")]
		public int Retriggers;

		[Token(Token = "0x6000DE9")]
		[Address(RVA = "0xA165A8", Offset = "0xA165A8", VA = "0xA165A8")]
		public FreeSpinBonusOutcome()
		{
		}

		[Token(Token = "0x6000DEA")]
		[Address(RVA = "0xA165B0", Offset = "0xA165B0", VA = "0xA165B0", Slot = "5")]
		protected override string OutcomeToString()
		{
			return null;
		}
	}

	[Token(Token = "0x2000231")]
	public class FreeSpinRetriggerBonusOutcome : ExtraSpinOutcome
	{
		[Token(Token = "0x6000DEB")]
		[Address(RVA = "0xA1684C", Offset = "0xA1684C", VA = "0xA1684C")]
		public FreeSpinRetriggerBonusOutcome()
		{
		}
	}

	[Token(Token = "0x2000B50")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x827C04", Offset = "0x827C04")]
	private sealed class _003CInitialize_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40037FE")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x40037FF")]
		[FieldOffset(Offset = "0x18")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003800")]
		[FieldOffset(Offset = "0x20")]
		internal FreeSpinBonus _0024this;

		[Token(Token = "0x4003801")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003802")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003803")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000A01")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004D05")]
			[Address(RVA = "0xA15E58", Offset = "0xA15E58", VA = "0xA15E58", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A02")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004D06")]
			[Address(RVA = "0xA15E60", Offset = "0xA15E60", VA = "0xA15E60", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004D03")]
		[Address(RVA = "0xA14FD0", Offset = "0xA14FD0", VA = "0xA14FD0")]
		[DebuggerHidden]
		public _003CInitialize_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004D04")]
		[Address(RVA = "0xA15D04", Offset = "0xA15D04", VA = "0xA15D04", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004D07")]
		[Address(RVA = "0xA15E68", Offset = "0xA15E68", VA = "0xA15E68", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004D08")]
		[Address(RVA = "0xA15E7C", Offset = "0xA15E7C", VA = "0xA15E7C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B51")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x827C64", Offset = "0x827C64")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003804")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003805")]
		[FieldOffset(Offset = "0x18")]
		internal bool _003Cautoplay_003E__0;

		[Token(Token = "0x4003806")]
		[FieldOffset(Offset = "0x20")]
		internal SlotHUDPanel _003CslotHUD_003E__0;

		[Token(Token = "0x4003807")]
		[FieldOffset(Offset = "0x28")]
		internal SpinButton _003CspinButton_003E__0;

		[Token(Token = "0x4003808")]
		[FieldOffset(Offset = "0x30")]
		internal bool _003CwasButtonFreeSpin_003E__0;

		[Token(Token = "0x4003809")]
		[FieldOffset(Offset = "0x38")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x400380A")]
		[FieldOffset(Offset = "0x40")]
		internal FreeSpinBonusOutcome _003CfreeSpinBonusOutcome_003E__0;

		[Token(Token = "0x400380B")]
		[FieldOffset(Offset = "0x48")]
		internal CurrencyLoggingCategory _003CoriginalCategory_003E__0;

		[Token(Token = "0x400380C")]
		[FieldOffset(Offset = "0x4C")]
		internal int _003CcurrentSpin_003E__1;

		[Token(Token = "0x400380D")]
		[FieldOffset(Offset = "0x50")]
		internal SpinOutcome _003CspinResult_003E__2;

		[Token(Token = "0x400380E")]
		[FieldOffset(Offset = "0x58")]
		internal FreeSpinBonus _0024this;

		[Token(Token = "0x400380F")]
		[FieldOffset(Offset = "0x60")]
		internal object _0024current;

		[Token(Token = "0x4003810")]
		[FieldOffset(Offset = "0x68")]
		internal bool _0024disposing;

		[Token(Token = "0x4003811")]
		[FieldOffset(Offset = "0x6C")]
		internal int _0024PC;

		[Token(Token = "0x17000A03")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004D0B")]
			[Address(RVA = "0xA15C7C", Offset = "0xA15C7C", VA = "0xA15C7C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A04")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004D0C")]
			[Address(RVA = "0xA15C84", Offset = "0xA15C84", VA = "0xA15C84", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004D09")]
		[Address(RVA = "0xA15078", Offset = "0xA15078", VA = "0xA15078")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004D0A")]
		[Address(RVA = "0xA15200", Offset = "0xA15200", VA = "0xA15200", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004D0D")]
		[Address(RVA = "0xA15C8C", Offset = "0xA15C8C", VA = "0xA15C8C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004D0E")]
		[Address(RVA = "0xA15CA0", Offset = "0xA15CA0", VA = "0xA15CA0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B52")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x827CC4", Offset = "0x827CC4")]
	private sealed class _003CRetrigger_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003812")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003813")]
		[FieldOffset(Offset = "0x18")]
		internal int _003CretriggerAmount_003E__0;

		[Token(Token = "0x4003814")]
		[FieldOffset(Offset = "0x1C")]
		internal bool _003CshouldDisplayMaxRetriggerToaster_003E__0;

		[Token(Token = "0x4003815")]
		[FieldOffset(Offset = "0x1D")]
		internal bool _003Cautoplay_003E__0;

		[Token(Token = "0x4003816")]
		[FieldOffset(Offset = "0x20")]
		internal SlotHUDPanel _003CslotHUD_003E__0;

		[Token(Token = "0x4003817")]
		[FieldOffset(Offset = "0x28")]
		internal SpinButton _003CspinButton_003E__0;

		[Token(Token = "0x4003818")]
		[FieldOffset(Offset = "0x30")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003819")]
		[FieldOffset(Offset = "0x38")]
		internal FreeSpinBonus _0024this;

		[Token(Token = "0x400381A")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x400381B")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x400381C")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x17000A05")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004D11")]
			[Address(RVA = "0xA16520", Offset = "0xA16520", VA = "0xA16520", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A06")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004D12")]
			[Address(RVA = "0xA16528", Offset = "0xA16528", VA = "0xA16528", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004D0F")]
		[Address(RVA = "0xA15184", Offset = "0xA15184", VA = "0xA15184")]
		[DebuggerHidden]
		public _003CRetrigger_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004D10")]
		[Address(RVA = "0xA15EE0", Offset = "0xA15EE0", VA = "0xA15EE0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004D13")]
		[Address(RVA = "0xA16530", Offset = "0xA16530", VA = "0xA16530", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004D14")]
		[Address(RVA = "0xA16544", Offset = "0xA16544", VA = "0xA16544", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000C61")]
	[FieldOffset(Offset = "0x90")]
	public UnityEventInt OnSpinStart;

	[Token(Token = "0x4000C62")]
	[FieldOffset(Offset = "0x98")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x827B5C", Offset = "0x827B5C")]
	public int FreeSpinsAmount;

	[Token(Token = "0x4000C63")]
	[FieldOffset(Offset = "0xA0")]
	public SpinController SpinController;

	[Token(Token = "0x4000C64")]
	[FieldOffset(Offset = "0xA8")]
	public bool RefreshCellsOnEnter;

	[Token(Token = "0x4000C65")]
	[FieldOffset(Offset = "0xA9")]
	public bool SaveStateOnExit;

	[Token(Token = "0x4000C66")]
	[FieldOffset(Offset = "0xAC")]
	public CurrencyLoggingCategory LoggingCategory;

	[Token(Token = "0x4000C67")]
	[FieldOffset(Offset = "0xB0")]
	[SerializeField]
	private SchedulerEvent OnRetriggerAnim;

	[Token(Token = "0x4000C68")]
	[FieldOffset(Offset = "0xB8")]
	[SerializeField]
	private float _delayBetweenSpins;

	[Token(Token = "0x4000C69")]
	[FieldOffset(Offset = "0xBC")]
	[SerializeField]
	private bool _showFreeSpinsPanelOnLaunch;

	[Token(Token = "0x4000C6A")]
	[FieldOffset(Offset = "0xBD")]
	[SerializeField]
	private bool _showRemainingSpinsOfUnknownTotalSpins;

	[Token(Token = "0x4000C6B")]
	[FieldOffset(Offset = "0xC0")]
	private MoreFreeSpinsPanel _freeSpinsPanel;

	[Token(Token = "0x4000C6C")]
	[FieldOffset(Offset = "0x0")]
	public static string sUnknownNumberOfRemainingSpins;

	[Token(Token = "0x4000C6D")]
	[FieldOffset(Offset = "0x8")]
	public static string _sMultiplierBonusLocalizationKey;

	[Token(Token = "0x4000C6E")]
	[FieldOffset(Offset = "0xC8")]
	private int _totalSpinAmount;

	[Token(Token = "0x4000C6F")]
	[FieldOffset(Offset = "0xCC")]
	private int _spinsLeft;

	[Token(Token = "0x4000C70")]
	[FieldOffset(Offset = "0xD0")]
	private bool _spinning;

	[Token(Token = "0x4000C71")]
	[FieldOffset(Offset = "0xD1")]
	private bool _previousAutospinStatus;

	[Token(Token = "0x4000C72")]
	[FieldOffset(Offset = "0xD4")]
	private int _retriggerCount;

	[Token(Token = "0x17000195")]
	private MoreFreeSpinsPanel FreeSpinsPanel
	{
		[Token(Token = "0x6000DE2")]
		[Address(RVA = "0xA14E4C", Offset = "0xA14E4C", VA = "0xA14E4C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000DE1")]
	[Address(RVA = "0xA14E28", Offset = "0xA14E28", VA = "0xA14E28")]
	public FreeSpinBonus()
	{
	}

	[Token(Token = "0x6000DE3")]
	[Address(RVA = "0xA14F2C", Offset = "0xA14F2C", VA = "0xA14F2C", Slot = "7")]
	public override CurrencyLoggingCategory GetLoggingCategory()
	{
		return default;
	}

	[Token(Token = "0x6000DE4")]
	[Address(RVA = "0xA14F34", Offset = "0xA14F34", VA = "0xA14F34", Slot = "4")]
	[DebuggerHidden]
	protected override IEnumerator Initialize(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000DE5")]
	[Address(RVA = "0xA14FD8", Offset = "0xA14FD8", VA = "0xA14FD8", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000DE6")]
	[Address(RVA = "0xA15080", Offset = "0xA15080", VA = "0xA15080", Slot = "6")]
	protected override void CleanUp(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
	}

	[Token(Token = "0x6000DE7")]
	[Address(RVA = "0xA150E4", Offset = "0xA150E4", VA = "0xA150E4")]
	[DebuggerHidden]
	public IEnumerator Retrigger(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}
}
