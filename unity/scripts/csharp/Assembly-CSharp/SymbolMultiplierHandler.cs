using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000319")]
public class SymbolMultiplierHandler : MonoBehaviour, IEvaluationResultHandler, IStartSpinHandler, IStopSpinHandler, IEnterSectionHandler, IExitSectionHandler, ISpinHandler
{
	[Token(Token = "0x200031A")]
	public enum MultiplierType
	{
		[Token(Token = "0x4001231")]
		Fixed,
		[Token(Token = "0x4001232")]
		RandomPick
	}

	[Serializable]
	[Token(Token = "0x200031B")]
	public class MultiplierSymbol
	{
		[Token(Token = "0x4001233")]
		[FieldOffset(Offset = "0x10")]
		public List<string> Ids;

		[Token(Token = "0x4001234")]
		[FieldOffset(Offset = "0x18")]
		public MultiplierType Type;

		[Token(Token = "0x4001235")]
		[FieldOffset(Offset = "0x1C")]
		public int value;

		[Token(Token = "0x4001236")]
		[FieldOffset(Offset = "0x20")]
		public string ValuePickTableName;

		[Token(Token = "0x6001339")]
		[Address(RVA = "0xA4DCC8", Offset = "0xA4DCC8", VA = "0xA4DCC8")]
		public MultiplierSymbol()
		{
		}
	}

	[Token(Token = "0x2000C4A")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x831714", Offset = "0x831714")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003D8D")]
		[FieldOffset(Offset = "0x10")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x4003D8E")]
		[FieldOffset(Offset = "0x18")]
		internal SymbolMultiplierHandler _0024this;

		[Token(Token = "0x4003D8F")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003D90")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003D91")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000B59")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60051B9")]
			[Address(RVA = "0xA4DBB0", Offset = "0xA4DBB0", VA = "0xA4DBB0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B5A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60051BA")]
			[Address(RVA = "0xA4DBB8", Offset = "0xA4DBB8", VA = "0xA4DBB8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60051B7")]
		[Address(RVA = "0xA4CAF4", Offset = "0xA4CAF4", VA = "0xA4CAF4")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60051B8")]
		[Address(RVA = "0xA4D6AC", Offset = "0xA4D6AC", VA = "0xA4D6AC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60051BB")]
		[Address(RVA = "0xA4DBC0", Offset = "0xA4DBC0", VA = "0xA4DBC0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60051BC")]
		[Address(RVA = "0xA4DBD4", Offset = "0xA4DBD4", VA = "0xA4DBD4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001229")]
	[FieldOffset(Offset = "0x18")]
	public bool RerollMultipliersOnStartSpin;

	[Token(Token = "0x400122A")]
	[FieldOffset(Offset = "0x19")]
	public bool RedrawPickForEachSymbol;

	[Token(Token = "0x400122B")]
	[FieldOffset(Offset = "0x1A")]
	public bool RemoveMultiplierTextOnSymbolAfterSpin;

	[Token(Token = "0x400122C")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x83167C", Offset = "0x83167C")]
	public List<MultiplierSymbol> Multipliers;

	[Token(Token = "0x400122D")]
	[FieldOffset(Offset = "0x28")]
	private SpinController _spinController;

	[Token(Token = "0x400122E")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8316B4", Offset = "0x8316B4")]
	private static Func<WinOutcomeItem, bool> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x400122F")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8316C4", Offset = "0x8316C4")]
	private static Func<MultiplierSymbol, bool> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x600132A")]
	[Address(RVA = "0xA4C088", Offset = "0xA4C088", VA = "0xA4C088")]
	public SymbolMultiplierHandler()
	{
	}

	[Token(Token = "0x600132B")]
	[Address(RVA = "0xA4C098", Offset = "0xA4C098", VA = "0xA4C098")]
	private void Awake()
	{
	}

	[Token(Token = "0x600132C")]
	[Address(RVA = "0xA4C0F0", Offset = "0xA4C0F0", VA = "0xA4C0F0")]
	private void Start()
	{
	}

	[Token(Token = "0x600132D")]
	[Address(RVA = "0xA4C518", Offset = "0xA4C518", VA = "0xA4C518", Slot = "6")]
	public IEnumerator HandleSpinStart(SpinOutcome spinOutcome)
	{
		return null;
	}

	[Token(Token = "0x600132E")]
	[Address(RVA = "0xA4C538", Offset = "0xA4C538", VA = "0xA4C538", Slot = "4")]
	public IEnumerator HandleEvaluationResult(EvaluationResult spinResult)
	{
		return null;
	}

	[Token(Token = "0x600132F")]
	[Address(RVA = "0xA4C0F4", Offset = "0xA4C0F4", VA = "0xA4C0F4")]
	public void RerollMultipliers()
	{
	}

	[Token(Token = "0x6001330")]
	[Address(RVA = "0xA4CA68", Offset = "0xA4CA68", VA = "0xA4CA68", Slot = "7")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6001331")]
	[Address(RVA = "0xA4CAFC", Offset = "0xA4CAFC", VA = "0xA4CAFC", Slot = "8")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6001332")]
	[Address(RVA = "0xA4CCE8", Offset = "0xA4CCE8", VA = "0xA4CCE8", Slot = "9")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x6001333")]
	[Address(RVA = "0xA4CED4", Offset = "0xA4CED4", VA = "0xA4CED4")]
	private void CellSwappedIn(CellController cc)
	{
	}

	[Token(Token = "0x6001334")]
	[Address(RVA = "0xA4D234", Offset = "0xA4D234", VA = "0xA4D234")]
	private void CellSwappedOut(CellController cc)
	{
	}

	[Token(Token = "0x6001335")]
	[Address(RVA = "0xA4D38C", Offset = "0xA4D38C", VA = "0xA4D38C")]
	private void OnSkip(ClassicReel reel)
	{
	}

	[Token(Token = "0x6001336")]
	[Address(RVA = "0xA4D4A4", Offset = "0xA4D4A4", VA = "0xA4D4A4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8316E4", Offset = "0x8316E4")]
	private static bool _003CHandleEvaluationResult_003Em__0(WinOutcomeItem i)
	{
		return default;
	}

	[Token(Token = "0x6001337")]
	[Address(RVA = "0xA4D4F4", Offset = "0xA4D4F4", VA = "0xA4D4F4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8316F4", Offset = "0x8316F4")]
	private static bool _003CRerollMultipliers_003Em__1(MultiplierSymbol s)
	{
		return default;
	}

	[Token(Token = "0x6001338")]
	[Address(RVA = "0xA4D524", Offset = "0xA4D524", VA = "0xA4D524", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
