using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002DC")]
public class RespinLockedReelsHandler : MonoBehaviour, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x2000C04")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82F2BC", Offset = "0x82F2BC")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003C65")]
		[FieldOffset(Offset = "0x10")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x4003C66")]
		[FieldOffset(Offset = "0x18")]
		internal SpinOutcome _003CcurrentSpinOutcome_003E__0;

		[Token(Token = "0x4003C67")]
		[FieldOffset(Offset = "0x20")]
		internal bool _003CnewLockedReel_003E__1;

		[Token(Token = "0x4003C68")]
		[FieldOffset(Offset = "0x28")]
		internal List<PopulationEntry> _003Creels_003E__1;

		[Token(Token = "0x4003C69")]
		[FieldOffset(Offset = "0x30")]
		internal int[] _0024locvar0;

		[Token(Token = "0x4003C6A")]
		[FieldOffset(Offset = "0x38")]
		internal int _0024locvar1;

		[Token(Token = "0x4003C6B")]
		[FieldOffset(Offset = "0x40")]
		internal ExtraSpinOutcome _003CextraSpin_003E__2;

		[Token(Token = "0x4003C6C")]
		[FieldOffset(Offset = "0x48")]
		internal SpinOutcome _003CextraSpinResults_003E__2;

		[Token(Token = "0x4003C6D")]
		[FieldOffset(Offset = "0x50")]
		internal RespinLockedReelsHandler _0024this;

		[Token(Token = "0x4003C6E")]
		[FieldOffset(Offset = "0x58")]
		internal object _0024current;

		[Token(Token = "0x4003C6F")]
		[FieldOffset(Offset = "0x60")]
		internal bool _0024disposing;

		[Token(Token = "0x4003C70")]
		[FieldOffset(Offset = "0x64")]
		internal int _0024PC;

		[Token(Token = "0x17000B0D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005092")]
			[Address(RVA = "0xA23B10", Offset = "0xA23B10", VA = "0xA23B10", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B0E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005093")]
			[Address(RVA = "0xA23B18", Offset = "0xA23B18", VA = "0xA23B18", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005090")]
		[Address(RVA = "0xA23664", Offset = "0xA23664", VA = "0xA23664")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005091")]
		[Address(RVA = "0xA23674", Offset = "0xA23674", VA = "0xA23674", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005094")]
		[Address(RVA = "0xA23B20", Offset = "0xA23B20", VA = "0xA23B20", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005095")]
		[Address(RVA = "0xA23B34", Offset = "0xA23B34", VA = "0xA23B34", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400111B")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _stackedSymbol;

	[Token(Token = "0x400111C")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private int[] _lockedReelsIndices;

	[Token(Token = "0x400111D")]
	[FieldOffset(Offset = "0x28")]
	private List<int> _lockedReels;

	[Token(Token = "0x400111E")]
	[FieldOffset(Offset = "0x30")]
	private SpinController _spinController;

	[Token(Token = "0x60011DD")]
	[Address(RVA = "0xA23500", Offset = "0xA23500", VA = "0xA23500")]
	public RespinLockedReelsHandler()
	{
	}

	[Token(Token = "0x60011DE")]
	[Address(RVA = "0xA23580", Offset = "0xA23580", VA = "0xA23580")]
	private void Awake()
	{
	}

	[Token(Token = "0x60011DF")]
	[Address(RVA = "0xA235D8", Offset = "0xA235D8", VA = "0xA235D8", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x60011E0")]
	[Address(RVA = "0xA2366C", Offset = "0xA2366C", VA = "0xA2366C", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
