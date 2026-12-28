using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000264")]
public class MegaSymbolDivisionHandler : MonoBehaviour, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x2000B87")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829BB4", Offset = "0x829BB4")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003944")]
		[FieldOffset(Offset = "0x10")]
		internal MegaSymbolController _003CmegaSymbolController_003E__0;

		[Token(Token = "0x4003945")]
		[FieldOffset(Offset = "0x18")]
		internal HashSet<MegaSymbol> _003CmegaSymbolsToDivide_003E__1;

		[Token(Token = "0x4003946")]
		[FieldOffset(Offset = "0x20")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x4003947")]
		[FieldOffset(Offset = "0x28")]
		internal List<IGT.Game.Core.Logic.Evaluator.Schemas.WinOutcomeItem>.Enumerator _0024locvar0;

		[Token(Token = "0x4003948")]
		[FieldOffset(Offset = "0x40")]
		internal HashSet<MegaSymbol>.Enumerator _0024locvar3;

		[Token(Token = "0x4003949")]
		[FieldOffset(Offset = "0x58")]
		internal MegaSymbol _003Cmsc_003E__2;

		[Token(Token = "0x400394A")]
		[FieldOffset(Offset = "0x60")]
		internal MegaSymbolDivisionHandler _0024this;

		[Token(Token = "0x400394B")]
		[FieldOffset(Offset = "0x68")]
		internal object _0024current;

		[Token(Token = "0x400394C")]
		[FieldOffset(Offset = "0x70")]
		internal bool _0024disposing;

		[Token(Token = "0x400394D")]
		[FieldOffset(Offset = "0x74")]
		internal int _0024PC;

		[Token(Token = "0x17000A5D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004E30")]
			[Address(RVA = "0x195043C", Offset = "0x195043C", VA = "0x195043C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A5E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004E31")]
			[Address(RVA = "0x1950444", Offset = "0x1950444", VA = "0x1950444", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004E2E")]
		[Address(RVA = "0x194FD28", Offset = "0x194FD28", VA = "0x194FD28")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004E2F")]
		[Address(RVA = "0x194FD38", Offset = "0x194FD38", VA = "0x194FD38", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004E32")]
		[Address(RVA = "0x195044C", Offset = "0x195044C", VA = "0x195044C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004E33")]
		[Address(RVA = "0x19504C4", Offset = "0x19504C4", VA = "0x19504C4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x6000EFC")]
	[Address(RVA = "0x194FC94", Offset = "0x194FC94", VA = "0x194FC94")]
	public MegaSymbolDivisionHandler()
	{
	}

	[Token(Token = "0x6000EFD")]
	[Address(RVA = "0x194FC9C", Offset = "0x194FC9C", VA = "0x194FC9C", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000EFE")]
	[Address(RVA = "0x194FD30", Offset = "0x194FD30", VA = "0x194FD30", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
