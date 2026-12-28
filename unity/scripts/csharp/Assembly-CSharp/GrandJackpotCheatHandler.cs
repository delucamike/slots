using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000215")]
public class GrandJackpotCheatHandler : MonoBehaviour, ICellPopulationOutcomeHandler, IEnterSectionHandler, IExitSectionHandler, ISpinHandler
{
	[Token(Token = "0x2000B2C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8267A0", Offset = "0x8267A0")]
	private sealed class _003CHandleCellPopulationOutcome_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400374C")]
		[FieldOffset(Offset = "0x10")]
		internal object _0024current;

		[Token(Token = "0x400374D")]
		[FieldOffset(Offset = "0x18")]
		internal bool _0024disposing;

		[Token(Token = "0x400374E")]
		[FieldOffset(Offset = "0x1C")]
		internal int _0024PC;

		[Token(Token = "0x170009C7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004C46")]
			[Address(RVA = "0x9ACB08", Offset = "0x9ACB08", VA = "0x9ACB08", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009C8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004C47")]
			[Address(RVA = "0x9ACB10", Offset = "0x9ACB10", VA = "0x9ACB10", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004C44")]
		[Address(RVA = "0x9ACAE0", Offset = "0x9ACAE0", VA = "0x9ACAE0")]
		[DebuggerHidden]
		public _003CHandleCellPopulationOutcome_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004C45")]
		[Address(RVA = "0x9ACAF8", Offset = "0x9ACAF8", VA = "0x9ACAF8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004C48")]
		[Address(RVA = "0x9ACB18", Offset = "0x9ACB18", VA = "0x9ACB18", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004C49")]
		[Address(RVA = "0x9ACB1C", Offset = "0x9ACB1C", VA = "0x9ACB1C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x6000D45")]
	[Address(RVA = "0x9ACA7C", Offset = "0x9ACA7C", VA = "0x9ACA7C")]
	public GrandJackpotCheatHandler()
	{
	}

	[Token(Token = "0x6000D46")]
	[Address(RVA = "0x9ACA84", Offset = "0x9ACA84", VA = "0x9ACA84", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleCellPopulationOutcome(CellPopulationOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000D47")]
	[Address(RVA = "0x9ACAE8", Offset = "0x9ACAE8", VA = "0x9ACAE8", Slot = "6")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6000D48")]
	[Address(RVA = "0x9ACAEC", Offset = "0x9ACAEC", VA = "0x9ACAEC", Slot = "7")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x6000D49")]
	[Address(RVA = "0x9ACAF0", Offset = "0x9ACAF0", VA = "0x9ACAF0", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
