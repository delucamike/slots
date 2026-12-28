using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200024B")]
public class HighlightPrizeHandler : MonoBehaviour, IEnterSectionHandler, IExitSectionHandler, IEvaluationResultHandler, ISpinHandler
{
	[Token(Token = "0x2000B6D")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x828D2C", Offset = "0x828D2C")]
	private sealed class _003CHandleEvaluationResult_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400389C")]
		[FieldOffset(Offset = "0x10")]
		internal EvaluationResult evalResult;

		[Token(Token = "0x400389D")]
		[FieldOffset(Offset = "0x18")]
		internal HighlightPrizeHandler _0024this;

		[Token(Token = "0x400389E")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x400389F")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40038A0")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000A2F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004D9C")]
			[Address(RVA = "0x9C00A4", Offset = "0x9C00A4", VA = "0x9C00A4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A30")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004D9D")]
			[Address(RVA = "0x9C00AC", Offset = "0x9C00AC", VA = "0x9C00AC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004D9A")]
		[Address(RVA = "0x9BF6DC", Offset = "0x9BF6DC", VA = "0x9BF6DC")]
		[DebuggerHidden]
		public _003CHandleEvaluationResult_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004D9B")]
		[Address(RVA = "0x9BF6EC", Offset = "0x9BF6EC", VA = "0x9BF6EC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004D9E")]
		[Address(RVA = "0x9C00B4", Offset = "0x9C00B4", VA = "0x9C00B4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004D9F")]
		[Address(RVA = "0x9C00B8", Offset = "0x9C00B8", VA = "0x9C00B8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000D0B")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _highlightTrigger;

	[Token(Token = "0x4000D0C")]
	[FieldOffset(Offset = "0x20")]
	private int _highlightTriggerHash;

	[Token(Token = "0x4000D0D")]
	[FieldOffset(Offset = "0x28")]
	private SpinController _spinController;

	[Token(Token = "0x4000D0E")]
	[FieldOffset(Offset = "0x30")]
	private List<List<Cell>> _cellsToHighlightPerReel;

	[Token(Token = "0x6000E76")]
	[Address(RVA = "0x9BF048", Offset = "0x9BF048", VA = "0x9BF048")]
	public HighlightPrizeHandler()
	{
	}

	[Token(Token = "0x6000E77")]
	[Address(RVA = "0x9BF0C8", Offset = "0x9BF0C8", VA = "0x9BF0C8")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000E78")]
	[Address(RVA = "0x9BF0F8", Offset = "0x9BF0F8", VA = "0x9BF0F8", Slot = "4")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6000E79")]
	[Address(RVA = "0x9BF288", Offset = "0x9BF288", VA = "0x9BF288", Slot = "6")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x6000E7A")]
	[Address(RVA = "0x9BF3D4", Offset = "0x9BF3D4", VA = "0x9BF3D4")]
	private void OnStop(int reelId)
	{
	}

	[Token(Token = "0x6000E7B")]
	[Address(RVA = "0x9BF650", Offset = "0x9BF650", VA = "0x9BF650", Slot = "7")]
	[DebuggerHidden]
	public IEnumerator HandleEvaluationResult(EvaluationResult evalResult)
	{
		return null;
	}

	[Token(Token = "0x6000E7C")]
	[Address(RVA = "0x9BF6E4", Offset = "0x9BF6E4", VA = "0x9BF6E4", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
