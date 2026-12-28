using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002B9")]
public class WheelSpinOnSelected : MonoBehaviour
{
	[Token(Token = "0x20002BA")]
	public enum TriggerType
	{
		[Token(Token = "0x400106F")]
		PickName,
		[Token(Token = "0x4001070")]
		WinValue
	}

	[Token(Token = "0x2000BF1")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82E0F4", Offset = "0x82E0F4")]
	private sealed class _003COnPick_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003BEA")]
		[FieldOffset(Offset = "0x10")]
		internal bool autoPlay;

		[Token(Token = "0x4003BEB")]
		[FieldOffset(Offset = "0x18")]
		internal string _003CresulTrigger_003E__0;

		[Token(Token = "0x4003BEC")]
		[FieldOffset(Offset = "0x20")]
		internal Pick selectedTrigger;

		[Token(Token = "0x4003BED")]
		[FieldOffset(Offset = "0x28")]
		internal List<WheelController>.Enumerator _0024locvar0;

		[Token(Token = "0x4003BEE")]
		[FieldOffset(Offset = "0x40")]
		internal List<WheelController>.Enumerator _0024locvar1;

		[Token(Token = "0x4003BEF")]
		[FieldOffset(Offset = "0x58")]
		internal WheelSpinOnSelected _0024this;

		[Token(Token = "0x4003BF0")]
		[FieldOffset(Offset = "0x60")]
		internal object _0024current;

		[Token(Token = "0x4003BF1")]
		[FieldOffset(Offset = "0x68")]
		internal bool _0024disposing;

		[Token(Token = "0x4003BF2")]
		[FieldOffset(Offset = "0x6C")]
		internal int _0024PC;

		[Token(Token = "0x4003BF3")]
		[FieldOffset(Offset = "0x0")]
		private static Func<WheelController, bool> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x17000AEF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600502D")]
			[Address(RVA = "0x9E0198", Offset = "0x9E0198", VA = "0x9E0198", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AF0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600502E")]
			[Address(RVA = "0x9E01A0", Offset = "0x9E01A0", VA = "0x9E01A0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600502B")]
		[Address(RVA = "0x9DFDDC", Offset = "0x9DFDDC", VA = "0x9DFDDC")]
		[DebuggerHidden]
		public _003COnPick_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600502C")]
		[Address(RVA = "0x9DFDE4", Offset = "0x9DFDE4", VA = "0x9DFDE4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600502F")]
		[Address(RVA = "0x9E01A8", Offset = "0x9E01A8", VA = "0x9E01A8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005030")]
		[Address(RVA = "0x9E01BC", Offset = "0x9E01BC", VA = "0x9E01BC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005031")]
		[Address(RVA = "0x9E0220", Offset = "0x9E0220", VA = "0x9E0220")]
		internal bool _003C_003Em__0()
		{
			return default;
		}

		[Token(Token = "0x6005032")]
		[Address(RVA = "0x9E02F4", Offset = "0x9E02F4", VA = "0x9E02F4")]
		private static bool _003C_003Em__1(WheelController WheelToStop)
		{
			return default;
		}
	}

	[Token(Token = "0x400106A")]
	[FieldOffset(Offset = "0x18")]
	public TriggerType AnimatorTriggerType;

	[Token(Token = "0x400106B")]
	[FieldOffset(Offset = "0x20")]
	public List<WheelController> WheelsToStart;

	[Token(Token = "0x400106C")]
	[FieldOffset(Offset = "0x28")]
	public List<WheelController> WheelsToStop;

	[Token(Token = "0x400106D")]
	[FieldOffset(Offset = "0x30")]
	private IPickSelector _pickSelector;

	[Token(Token = "0x60010E7")]
	[Address(RVA = "0x9DFC20", Offset = "0x9DFC20", VA = "0x9DFC20")]
	public WheelSpinOnSelected()
	{
	}

	[Token(Token = "0x60010E8")]
	[Address(RVA = "0x9DFC28", Offset = "0x9DFC28", VA = "0x9DFC28")]
	private void Awake()
	{
	}

	[Token(Token = "0x60010E9")]
	[Address(RVA = "0x9DFD34", Offset = "0x9DFD34", VA = "0x9DFD34")]
	[DebuggerHidden]
	private IEnumerator OnPick(Pick selectedTrigger, bool autoPlay)
	{
		return null;
	}
}
