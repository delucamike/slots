using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004F2")]
public abstract class ChainLinker : MonoBehaviour
{
	[Token(Token = "0x2000DA9")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8426F0", Offset = "0x8426F0")]
	private sealed class _003CProcessRoutines_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004488")]
		[FieldOffset(Offset = "0x10")]
		internal ChainLinker _0024this;

		[Token(Token = "0x4004489")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x400448A")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x400448B")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x400448C")]
		[FieldOffset(Offset = "0x0")]
		private static Func<ChainLinker, IEnumerator> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x17000D49")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005897")]
			[Address(RVA = "0xA64B1C", Offset = "0xA64B1C", VA = "0xA64B1C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D4A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005898")]
			[Address(RVA = "0xA64B24", Offset = "0xA64B24", VA = "0xA64B24", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005895")]
		[Address(RVA = "0xA64678", Offset = "0xA64678", VA = "0xA64678")]
		[DebuggerHidden]
		public _003CProcessRoutines_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005896")]
		[Address(RVA = "0xA64840", Offset = "0xA64840", VA = "0xA64840", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005899")]
		[Address(RVA = "0xA64B2C", Offset = "0xA64B2C", VA = "0xA64B2C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600589A")]
		[Address(RVA = "0xA64B40", Offset = "0xA64B40", VA = "0xA64B40", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x600589B")]
		[Address(RVA = "0xA64BA4", Offset = "0xA64BA4", VA = "0xA64BA4")]
		private static IEnumerator _003C_003Em__0(ChainLinker x)
		{
			return null;
		}
	}

	[Token(Token = "0x4001DFE")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private ChainLinker[] _nextChainLinkers;

	[Token(Token = "0x4001DFF")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private ChainLinker _finalChainLinker;

	[Token(Token = "0x4001E00")]
	[FieldOffset(Offset = "0x28")]
	private ParallelRoutine _nextRoutines;

	[Token(Token = "0x4001E01")]
	[FieldOffset(Offset = "0x30")]
	private IEnumerator[] _nextIEnumerators;

	[Token(Token = "0x4001E02")]
	[FieldOffset(Offset = "0x38")]
	private bool _cancelled;

	[Token(Token = "0x6001EDD")]
	[Address(RVA = "0xA64604", Offset = "0xA64604", VA = "0xA64604")]
	protected ChainLinker()
	{
	}

	[Token(Token = "0x6001EDE")]
	public abstract IEnumerator ExecuteChainLinker();

	[Token(Token = "0x6001EDF")]
	[Address(RVA = "0xA6460C", Offset = "0xA6460C", VA = "0xA6460C")]
	[DebuggerHidden]
	public IEnumerator ProcessRoutines()
	{
		return null;
	}

	[Token(Token = "0x6001EE0")]
	public abstract void CancelChainLinker();

	[Token(Token = "0x6001EE1")]
	[Address(RVA = "0xA64680", Offset = "0xA64680", VA = "0xA64680")]
	public void Reset()
	{
	}

	[Token(Token = "0x6001EE2")]
	[Address(RVA = "0xA64708", Offset = "0xA64708", VA = "0xA64708")]
	public void CancelRoutines()
	{
	}
}
