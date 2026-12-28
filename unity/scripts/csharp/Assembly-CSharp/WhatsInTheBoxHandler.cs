using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000276")]
public class WhatsInTheBoxHandler : MetaFeature
{
	[Token(Token = "0x2000277")]
	public class WhatsInTheBoxOutcome : MetaFeatureOutcome
	{
		[Token(Token = "0x6000F6A")]
		[Address(RVA = "0x9DBD70", Offset = "0x9DBD70", VA = "0x9DBD70")]
		public WhatsInTheBoxOutcome()
		{
		}
	}

	[Token(Token = "0x2000B95")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82A318", Offset = "0x82A318")]
	private sealed class _003COnHandleSpinStarted_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400398D")]
		[FieldOffset(Offset = "0x10")]
		internal Pick _003CtriggerResult_003E__0;

		[Token(Token = "0x400398E")]
		[FieldOffset(Offset = "0x18")]
		internal List<Trigger> _003Ctriggers_003E__0;

		[Token(Token = "0x400398F")]
		[FieldOffset(Offset = "0x20")]
		internal PickPaytableSection _003Csection_003E__1;

		[Token(Token = "0x4003990")]
		[FieldOffset(Offset = "0x28")]
		internal int _003CpickIndex_003E__1;

		[Token(Token = "0x4003991")]
		[FieldOffset(Offset = "0x30")]
		internal Pick _003Cresult_003E__1;

		[Token(Token = "0x4003992")]
		[FieldOffset(Offset = "0x38")]
		internal long _003CwinValue_003E__1;

		[Token(Token = "0x4003993")]
		[FieldOffset(Offset = "0x40")]
		internal SpinSequenceOutcome outcome;

		[Token(Token = "0x4003994")]
		[FieldOffset(Offset = "0x48")]
		internal WhatsInTheBoxOutcome _003CmetaOutcome_003E__1;

		[Token(Token = "0x4003995")]
		[FieldOffset(Offset = "0x50")]
		internal BigWinController _003CbigWinController_003E__1;

		[Token(Token = "0x4003996")]
		[FieldOffset(Offset = "0x58")]
		internal float _003CbigWinMultiplierValue_003E__1;

		[Token(Token = "0x4003997")]
		[FieldOffset(Offset = "0x60")]
		internal long _003Cbet_003E__1;

		[Token(Token = "0x4003998")]
		[FieldOffset(Offset = "0x68")]
		internal int _003CbigWinSmallestThreshold_003E__1;

		[Token(Token = "0x4003999")]
		[FieldOffset(Offset = "0x6C")]
		internal bool _003ChasBigWin_003E__1;

		[Token(Token = "0x400399A")]
		[FieldOffset(Offset = "0x70")]
		internal WhatsInTheBoxHandler _0024this;

		[Token(Token = "0x400399B")]
		[FieldOffset(Offset = "0x78")]
		internal object _0024current;

		[Token(Token = "0x400399C")]
		[FieldOffset(Offset = "0x80")]
		internal bool _0024disposing;

		[Token(Token = "0x400399D")]
		[FieldOffset(Offset = "0x84")]
		internal int _0024PC;

		[Token(Token = "0x17000A71")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004E76")]
			[Address(RVA = "0x9DBCE8", Offset = "0x9DBCE8", VA = "0x9DBCE8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A72")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004E77")]
			[Address(RVA = "0x9DBCF0", Offset = "0x9DBCF0", VA = "0x9DBCF0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004E74")]
		[Address(RVA = "0x9DAB70", Offset = "0x9DAB70", VA = "0x9DAB70")]
		[DebuggerHidden]
		public _003COnHandleSpinStarted_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004E75")]
		[Address(RVA = "0x9DB4CC", Offset = "0x9DB4CC", VA = "0x9DB4CC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004E78")]
		[Address(RVA = "0x9DBCF8", Offset = "0x9DBCF8", VA = "0x9DBCF8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004E79")]
		[Address(RVA = "0x9DBD0C", Offset = "0x9DBD0C", VA = "0x9DBD0C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B96")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82A378", Offset = "0x82A378")]
	private sealed class _003CCreateAndWaitForFeaturePanel_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400399E")]
		[FieldOffset(Offset = "0x10")]
		internal TemplatePanelManager _003CtemplatePanelManager_003E__0;

		[Token(Token = "0x400399F")]
		[FieldOffset(Offset = "0x18")]
		internal WhatsInTheBoxScreenPanel _003Cpanel_003E__0;

		[Token(Token = "0x40039A0")]
		[FieldOffset(Offset = "0x20")]
		internal long[] _003CremainingPicks_003E__0;

		[Token(Token = "0x40039A1")]
		[FieldOffset(Offset = "0x28")]
		internal PickPaytableSection _003CwitbSection_003E__0;

		[Token(Token = "0x40039A2")]
		[FieldOffset(Offset = "0x30")]
		internal long winValue;

		[Token(Token = "0x40039A3")]
		[FieldOffset(Offset = "0x38")]
		internal WinsPanel _003CwinsRoot_003E__0;

		[Token(Token = "0x40039A4")]
		[FieldOffset(Offset = "0x40")]
		internal float _003CbigWinMultiplierValue_003E__0;

		[Token(Token = "0x40039A5")]
		[FieldOffset(Offset = "0x48")]
		internal WhatsInTheBoxHandler _0024this;

		[Token(Token = "0x40039A6")]
		[FieldOffset(Offset = "0x50")]
		internal object _0024current;

		[Token(Token = "0x40039A7")]
		[FieldOffset(Offset = "0x58")]
		internal bool _0024disposing;

		[Token(Token = "0x40039A8")]
		[FieldOffset(Offset = "0x5C")]
		internal int _0024PC;

		[Token(Token = "0x17000A73")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004E7C")]
			[Address(RVA = "0x9DB444", Offset = "0x9DB444", VA = "0x9DB444", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A74")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004E7D")]
			[Address(RVA = "0x9DB44C", Offset = "0x9DB44C", VA = "0x9DB44C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004E7A")]
		[Address(RVA = "0x9DAC04", Offset = "0x9DAC04", VA = "0x9DAC04")]
		[DebuggerHidden]
		public _003CCreateAndWaitForFeaturePanel_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004E7B")]
		[Address(RVA = "0x9DAC0C", Offset = "0x9DAC0C", VA = "0x9DAC0C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004E7E")]
		[Address(RVA = "0x9DB454", Offset = "0x9DB454", VA = "0x9DB454", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004E7F")]
		[Address(RVA = "0x9DB468", Offset = "0x9DB468", VA = "0x9DB468", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000E04")]
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	private string _triggerSection;

	[Token(Token = "0x4000E05")]
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	private string _resultSection;

	[Token(Token = "0x4000E06")]
	[FieldOffset(Offset = "0x90")]
	private List<uint> _alreadyPicked;

	[Token(Token = "0x4000E07")]
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	[AttributeAttribute(Name = "SpaceAttribute", RVA = "0x82A2BC", Offset = "0x82A2BC")]
	private WhatsInTheBoxPanel _panel;

	[Token(Token = "0x170001AD")]
	protected override MetaFeaturePanel Panel
	{
		[Token(Token = "0x6000F63")]
		[Address(RVA = "0x9DA828", Offset = "0x9DA828", VA = "0x9DA828", Slot = "4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170001AE")]
	public override Type FeatureType
	{
		[Token(Token = "0x6000F64")]
		[Address(RVA = "0x9DA830", Offset = "0x9DA830", VA = "0x9DA830", Slot = "5")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000F62")]
	[Address(RVA = "0x9DA798", Offset = "0x9DA798", VA = "0x9DA798")]
	public WhatsInTheBoxHandler()
	{
	}

	[Token(Token = "0x6000F65")]
	[Address(RVA = "0x9DA838", Offset = "0x9DA838", VA = "0x9DA838", Slot = "6")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6000F66")]
	[Address(RVA = "0x9DA840", Offset = "0x9DA840", VA = "0x9DA840", Slot = "7")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6000F67")]
	[Address(RVA = "0x9DA9B8", Offset = "0x9DA9B8", VA = "0x9DA9B8", Slot = "8")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6000F68")]
	[Address(RVA = "0x9DAAE4", Offset = "0x9DAAE4", VA = "0x9DAAE4", Slot = "9")]
	[DebuggerHidden]
	protected override IEnumerator OnHandleSpinStarted(SpinSequenceOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000F69")]
	[Address(RVA = "0x9DAB78", Offset = "0x9DAB78", VA = "0x9DAB78")]
	[DebuggerHidden]
	private IEnumerator CreateAndWaitForFeaturePanel(long winValue)
	{
		return null;
	}
}
