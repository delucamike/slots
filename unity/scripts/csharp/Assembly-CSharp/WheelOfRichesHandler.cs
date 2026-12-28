using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x2000279")]
public class WheelOfRichesHandler : MetaFeature
{
	[Token(Token = "0x200027A")]
	public class WheelOfRichesOutcome : MetaFeatureOutcome
	{
		[Token(Token = "0x6000F78")]
		[Address(RVA = "0x9DECF8", Offset = "0x9DECF8", VA = "0x9DECF8")]
		public WheelOfRichesOutcome()
		{
		}
	}

	[Token(Token = "0x2000B99")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82A624", Offset = "0x82A624")]
	private sealed class _003COnHandleSpinStarted_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40039BA")]
		[FieldOffset(Offset = "0x10")]
		internal int _003Cindex_003E__0;

		[Token(Token = "0x40039BB")]
		[FieldOffset(Offset = "0x18")]
		internal Pick _003CtriggerResult_003E__0;

		[Token(Token = "0x40039BC")]
		[FieldOffset(Offset = "0x20")]
		internal PickPaytableSection _003Csection_003E__1;

		[Token(Token = "0x40039BD")]
		[FieldOffset(Offset = "0x28")]
		internal Pick _003Cresult_003E__1;

		[Token(Token = "0x40039BE")]
		[FieldOffset(Offset = "0x30")]
		internal long _003CwinValue_003E__1;

		[Token(Token = "0x40039BF")]
		[FieldOffset(Offset = "0x38")]
		internal float _003CbigWinMultiplierValue_003E__1;

		[Token(Token = "0x40039C0")]
		[FieldOffset(Offset = "0x40")]
		internal TemplatePanelManager _003CtemplatePanelManager_003E__2;

		[Token(Token = "0x40039C1")]
		[FieldOffset(Offset = "0x48")]
		internal WheelOfRichesScreenPanel _003Cpanel_003E__2;

		[Token(Token = "0x40039C2")]
		[FieldOffset(Offset = "0x50")]
		internal BigWinController _003CbigWinController_003E__1;

		[Token(Token = "0x40039C3")]
		[FieldOffset(Offset = "0x58")]
		internal long _003Cbet_003E__1;

		[Token(Token = "0x40039C4")]
		[FieldOffset(Offset = "0x60")]
		internal int _003CbigWinSmallestThreshold_003E__1;

		[Token(Token = "0x40039C5")]
		[FieldOffset(Offset = "0x64")]
		internal bool _003ChasBigWin_003E__1;

		[Token(Token = "0x40039C6")]
		[FieldOffset(Offset = "0x68")]
		internal SpinSequenceOutcome outcome;

		[Token(Token = "0x40039C7")]
		[FieldOffset(Offset = "0x70")]
		internal WheelOfRichesOutcome _003CmetaOutcome_003E__1;

		[Token(Token = "0x40039C8")]
		[FieldOffset(Offset = "0x78")]
		internal WheelOfRichesHandler _0024this;

		[Token(Token = "0x40039C9")]
		[FieldOffset(Offset = "0x80")]
		internal object _0024current;

		[Token(Token = "0x40039CA")]
		[FieldOffset(Offset = "0x88")]
		internal bool _0024disposing;

		[Token(Token = "0x40039CB")]
		[FieldOffset(Offset = "0x8C")]
		internal int _0024PC;

		[Token(Token = "0x17000A77")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004E8A")]
			[Address(RVA = "0x9DEC70", Offset = "0x9DEC70", VA = "0x9DEC70", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A78")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004E8B")]
			[Address(RVA = "0x9DEC78", Offset = "0x9DEC78", VA = "0x9DEC78", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004E88")]
		[Address(RVA = "0x9DDD1C", Offset = "0x9DDD1C", VA = "0x9DDD1C")]
		[DebuggerHidden]
		public _003COnHandleSpinStarted_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004E89")]
		[Address(RVA = "0x9DDFBC", Offset = "0x9DDFBC", VA = "0x9DDFBC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004E8C")]
		[Address(RVA = "0x9DEC80", Offset = "0x9DEC80", VA = "0x9DEC80", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004E8D")]
		[Address(RVA = "0x9DEC94", Offset = "0x9DEC94", VA = "0x9DEC94", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000E14")]
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	private string _triggerSection;

	[Token(Token = "0x4000E15")]
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	private string _resultSection;

	[Token(Token = "0x4000E16")]
	[FieldOffset(Offset = "0x90")]
	public UnityEvent OnWheelStart;

	[Token(Token = "0x4000E17")]
	[FieldOffset(Offset = "0x98")]
	public SchedulerEvent OnStartAnim;

	[Token(Token = "0x4000E18")]
	[FieldOffset(Offset = "0xA0")]
	public UnityEvent OnWheelEnd;

	[Token(Token = "0x4000E19")]
	[FieldOffset(Offset = "0xA8")]
	public SchedulerEvent OnEndAnim;

	[Token(Token = "0x4000E1A")]
	[FieldOffset(Offset = "0xB0")]
	private WheelOfRichesPanel _panel;

	[Token(Token = "0x4000E1B")]
	[FieldOffset(Offset = "0xB8")]
	private long[] _wheelNumbers;

	[Token(Token = "0x170001B0")]
	public override Type FeatureType
	{
		[Token(Token = "0x6000F70")]
		[Address(RVA = "0x9DD770", Offset = "0x9DD770", VA = "0x9DD770", Slot = "5")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170001B1")]
	protected override MetaFeaturePanel Panel
	{
		[Token(Token = "0x6000F71")]
		[Address(RVA = "0x9DD778", Offset = "0x9DD778", VA = "0x9DD778", Slot = "4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000F6F")]
	[Address(RVA = "0x9DD708", Offset = "0x9DD708", VA = "0x9DD708")]
	public WheelOfRichesHandler()
	{
	}

	[Token(Token = "0x6000F72")]
	[Address(RVA = "0x9DD780", Offset = "0x9DD780", VA = "0x9DD780", Slot = "6")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6000F73")]
	[Address(RVA = "0x9DD788", Offset = "0x9DD788", VA = "0x9DD788", Slot = "8")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6000F74")]
	[Address(RVA = "0x9DD8B4", Offset = "0x9DD8B4", VA = "0x9DD8B4", Slot = "7")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6000F75")]
	[Address(RVA = "0x9DDC90", Offset = "0x9DDC90", VA = "0x9DDC90", Slot = "9")]
	[DebuggerHidden]
	protected override IEnumerator OnHandleSpinStarted(SpinSequenceOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000F76")]
	[Address(RVA = "0x9DDAAC", Offset = "0x9DDAAC", VA = "0x9DDAAC")]
	private void CreateWheelNumbers()
	{
	}

	[Token(Token = "0x6000F77")]
	[Address(RVA = "0x9DDD24", Offset = "0x9DDD24", VA = "0x9DDD24")]
	private void AssignWheelNumbers(WheelOfRichesScreenPanel panel)
	{
	}
}
