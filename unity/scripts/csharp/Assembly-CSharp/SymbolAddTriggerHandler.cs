using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000314")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x8311F8", Offset = "0x8311F8")]
public class SymbolAddTriggerHandler : MonoBehaviour, IEvaluationResultHandler, ISpinHandler
{
	[Token(Token = "0x2000C42")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83126C", Offset = "0x83126C")]
	private sealed class _003CHandleEvaluationResult_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003D6E")]
		[FieldOffset(Offset = "0x10")]
		internal EvaluationResult evalResult;

		[Token(Token = "0x4003D6F")]
		[FieldOffset(Offset = "0x18")]
		internal SymbolAddTriggerHandler _0024this;

		[Token(Token = "0x4003D70")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003D71")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003D72")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000B4D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600518E")]
			[Address(RVA = "0xA47ECC", Offset = "0xA47ECC", VA = "0xA47ECC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B4E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600518F")]
			[Address(RVA = "0xA47ED4", Offset = "0xA47ED4", VA = "0xA47ED4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600518C")]
		[Address(RVA = "0xA47A84", Offset = "0xA47A84", VA = "0xA47A84")]
		[DebuggerHidden]
		public _003CHandleEvaluationResult_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600518D")]
		[Address(RVA = "0xA47A94", Offset = "0xA47A94", VA = "0xA47A94", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005190")]
		[Address(RVA = "0xA47EDC", Offset = "0xA47EDC", VA = "0xA47EDC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005191")]
		[Address(RVA = "0xA47EE0", Offset = "0xA47EE0", VA = "0xA47EE0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400120C")]
	[FieldOffset(Offset = "0x18")]
	public List<string> Symbols;

	[Token(Token = "0x400120D")]
	[FieldOffset(Offset = "0x20")]
	public string Trigger;

	[Token(Token = "0x400120E")]
	[FieldOffset(Offset = "0x28")]
	private SpinController _spinController;

	[Token(Token = "0x400120F")]
	[FieldOffset(Offset = "0x30")]
	private TriggerHandler _triggerHandler;

	[Token(Token = "0x600130B")]
	[Address(RVA = "0xA47980", Offset = "0xA47980", VA = "0xA47980")]
	public SymbolAddTriggerHandler()
	{
	}

	[Token(Token = "0x600130C")]
	[Address(RVA = "0xA47988", Offset = "0xA47988", VA = "0xA47988")]
	private void Awake()
	{
	}

	[Token(Token = "0x600130D")]
	[Address(RVA = "0xA479F8", Offset = "0xA479F8", VA = "0xA479F8", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleEvaluationResult(EvaluationResult evalResult)
	{
		return null;
	}

	[Token(Token = "0x600130E")]
	[Address(RVA = "0xA47A8C", Offset = "0xA47A8C", VA = "0xA47A8C", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
