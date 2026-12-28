using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002E4")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x82F520", Offset = "0x82F520")]
public class ScatterCashHandler : MonoBehaviour, IEnterSectionHandler, IStopSpinHandler, IExitSectionHandler, ISpinHandler
{
	[Token(Token = "0x20002E5")]
	public class ScatterCashOutcome : BaseOutcome
	{
		[Token(Token = "0x6001201")]
		[Address(RVA = "0x963EE4", Offset = "0x963EE4", VA = "0x963EE4")]
		public ScatterCashOutcome()
		{
		}
	}

	[Token(Token = "0x2000C0B")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82F614", Offset = "0x82F614")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003C83")]
		[FieldOffset(Offset = "0x10")]
		internal Pick _003CoddsPick_003E__0;

		[Token(Token = "0x4003C84")]
		[FieldOffset(Offset = "0x18")]
		internal long _003CtotalPayout_003E__0;

		[Token(Token = "0x4003C85")]
		[FieldOffset(Offset = "0x20")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x4003C86")]
		[FieldOffset(Offset = "0x28")]
		internal List<PopulationEntry>.Enumerator _0024locvar0;

		[Token(Token = "0x4003C87")]
		[FieldOffset(Offset = "0x40")]
		internal List<CellController>.Enumerator _0024locvar2;

		[Token(Token = "0x4003C88")]
		[FieldOffset(Offset = "0x58")]
		internal ScatterCashOutcome _003CscatterCashOutcome_003E__1;

		[Token(Token = "0x4003C89")]
		[FieldOffset(Offset = "0x60")]
		internal ScatterCashHandler _0024this;

		[Token(Token = "0x4003C8A")]
		[FieldOffset(Offset = "0x68")]
		internal object _0024current;

		[Token(Token = "0x4003C8B")]
		[FieldOffset(Offset = "0x70")]
		internal bool _0024disposing;

		[Token(Token = "0x4003C8C")]
		[FieldOffset(Offset = "0x74")]
		internal int _0024PC;

		[Token(Token = "0x17000B15")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60050B0")]
			[Address(RVA = "0x963E5C", Offset = "0x963E5C", VA = "0x963E5C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B16")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60050B1")]
			[Address(RVA = "0x963E64", Offset = "0x963E64", VA = "0x963E64", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60050AE")]
		[Address(RVA = "0x9631CC", Offset = "0x9631CC", VA = "0x9631CC")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60050AF")]
		[Address(RVA = "0x9631DC", Offset = "0x9631DC", VA = "0x9631DC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60050B2")]
		[Address(RVA = "0x963E6C", Offset = "0x963E6C", VA = "0x963E6C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60050B3")]
		[Address(RVA = "0x963E80", Offset = "0x963E80", VA = "0x963E80", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001140")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private ReelMaskController _reelMaskElement;

	[Token(Token = "0x4001141")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private float _scatterTime;

	[Token(Token = "0x4001142")]
	[FieldOffset(Offset = "0x28")]
	public string HitTrigger;

	[Token(Token = "0x4001143")]
	[FieldOffset(Offset = "0x30")]
	[SortingLayer]
	public int OverMaskLayer;

	[Token(Token = "0x4001144")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private List<string> _scatterCashSymbols;

	[Token(Token = "0x4001145")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private string _oddsPaytableSectionName;

	[Token(Token = "0x4001146")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private string _activationPickName;

	[Token(Token = "0x4001147")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private string _payoutPaytableSectionName;

	[Token(Token = "0x4001148")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private ReelsWinPattern.ScatterPayPool _scatterCashPool;

	[Token(Token = "0x4001149")]
	[FieldOffset(Offset = "0x60")]
	private Reel[] _reels;

	[Token(Token = "0x400114A")]
	[FieldOffset(Offset = "0x68")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x400114B")]
	[FieldOffset(Offset = "0x70")]
	private PickPaytableSection _oddsPaytableSection;

	[Token(Token = "0x400114C")]
	[FieldOffset(Offset = "0x78")]
	private PickPaytableSection _payoutPaytableSection;

	[Token(Token = "0x400114D")]
	[FieldOffset(Offset = "0x80")]
	private List<CellController> _hitCells;

	[Token(Token = "0x60011F9")]
	[Address(RVA = "0x962DCC", Offset = "0x962DCC", VA = "0x962DCC")]
	public ScatterCashHandler()
	{
	}

	[Token(Token = "0x60011FA")]
	[Address(RVA = "0x962E74", Offset = "0x962E74", VA = "0x962E74")]
	private void Start()
	{
	}

	[Token(Token = "0x60011FB")]
	[Address(RVA = "0x962EB0", Offset = "0x962EB0", VA = "0x962EB0")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60011FC")]
	[Address(RVA = "0x962EB4", Offset = "0x962EB4", VA = "0x962EB4")]
	private void OnPaytableChange()
	{
	}

	[Token(Token = "0x60011FD")]
	[Address(RVA = "0x962F7C", Offset = "0x962F7C", VA = "0x962F7C", Slot = "4")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x60011FE")]
	[Address(RVA = "0x9630B0", Offset = "0x9630B0", VA = "0x9630B0", Slot = "7")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x60011FF")]
	[Address(RVA = "0x963140", Offset = "0x963140", VA = "0x963140", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6001200")]
	[Address(RVA = "0x9631D4", Offset = "0x9631D4", VA = "0x9631D4", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
