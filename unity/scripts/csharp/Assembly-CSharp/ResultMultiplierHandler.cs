using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002DD")]
public class ResultMultiplierHandler : MonoBehaviour, IEnterSectionHandler, IStopSpinHandler, IEvaluationResultHandler, IExitSectionHandler, ISpinHandler
{
	[Serializable]
	[Token(Token = "0x20002DE")]
	public class ResultMultiplierCheat : Cheat
	{
		[Token(Token = "0x4001124")]
		[FieldOffset(Offset = "0x1C")]
		public int MultiplierValue;

		[Token(Token = "0x60011E7")]
		[Address(RVA = "0xA24210", Offset = "0xA24210", VA = "0xA24210")]
		public ResultMultiplierCheat()
		{
		}
	}

	[Token(Token = "0x2000C05")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82F33C", Offset = "0x82F33C")]
	private sealed class _003CHandleEvaluationResult_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003C71")]
		[FieldOffset(Offset = "0x10")]
		internal ResultMultiplierHandler _0024this;

		[Token(Token = "0x4003C72")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003C73")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003C74")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000B0F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005098")]
			[Address(RVA = "0xA240A4", Offset = "0xA240A4", VA = "0xA240A4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B10")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005099")]
			[Address(RVA = "0xA240AC", Offset = "0xA240AC", VA = "0xA240AC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005096")]
		[Address(RVA = "0xA23D98", Offset = "0xA23D98", VA = "0xA23D98")]
		[DebuggerHidden]
		public _003CHandleEvaluationResult_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005097")]
		[Address(RVA = "0xA23E40", Offset = "0xA23E40", VA = "0xA23E40", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600509A")]
		[Address(RVA = "0xA240B4", Offset = "0xA240B4", VA = "0xA240B4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600509B")]
		[Address(RVA = "0xA240B8", Offset = "0xA240B8", VA = "0xA240B8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C06")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82F39C", Offset = "0x82F39C")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003C75")]
		[FieldOffset(Offset = "0x10")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x4003C76")]
		[FieldOffset(Offset = "0x18")]
		internal ResultMultiplierHandler _0024this;

		[Token(Token = "0x4003C77")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003C78")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003C79")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000B11")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600509E")]
			[Address(RVA = "0xA24198", Offset = "0xA24198", VA = "0xA24198", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B12")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600509F")]
			[Address(RVA = "0xA241A0", Offset = "0xA241A0", VA = "0xA241A0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600509C")]
		[Address(RVA = "0xA23E2C", Offset = "0xA23E2C", VA = "0xA23E2C")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x600509D")]
		[Address(RVA = "0xA2411C", Offset = "0xA2411C", VA = "0xA2411C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60050A0")]
		[Address(RVA = "0xA241A8", Offset = "0xA241A8", VA = "0xA241A8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60050A1")]
		[Address(RVA = "0xA241AC", Offset = "0xA241AC", VA = "0xA241AC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400111F")]
	[FieldOffset(Offset = "0x18")]
	public int SpinMultiplier;

	[Token(Token = "0x4001120")]
	[FieldOffset(Offset = "0x20")]
	public Animator MultiplierDisplayer;

	[Token(Token = "0x4001121")]
	[FieldOffset(Offset = "0x28")]
	public string PickerSection;

	[Token(Token = "0x4001122")]
	[FieldOffset(Offset = "0x30")]
	public string AnimatorIntParameterName;

	[Token(Token = "0x4001123")]
	[FieldOffset(Offset = "0x38")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x60011E1")]
	[Address(RVA = "0xA23B98", Offset = "0xA23B98", VA = "0xA23B98")]
	public ResultMultiplierHandler()
	{
	}

	[Token(Token = "0x60011E2")]
	[Address(RVA = "0xA23C08", Offset = "0xA23C08", VA = "0xA23C08", Slot = "4")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x60011E3")]
	[Address(RVA = "0xA23D2C", Offset = "0xA23D2C", VA = "0xA23D2C", Slot = "7")]
	[DebuggerHidden]
	public IEnumerator HandleEvaluationResult(EvaluationResult evalResult)
	{
		return null;
	}

	[Token(Token = "0x60011E4")]
	[Address(RVA = "0xA23DA0", Offset = "0xA23DA0", VA = "0xA23DA0", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x60011E5")]
	[Address(RVA = "0xA23E34", Offset = "0xA23E34", VA = "0xA23E34", Slot = "8")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x60011E6")]
	[Address(RVA = "0xA23E38", Offset = "0xA23E38", VA = "0xA23E38", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
