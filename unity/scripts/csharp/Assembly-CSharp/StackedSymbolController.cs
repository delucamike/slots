using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002D9")]
public class StackedSymbolController : MonoBehaviour
{
	[Token(Token = "0x20002DA")]
	public class StackedSymbolInfo
	{
		[Token(Token = "0x4001117")]
		[FieldOffset(Offset = "0x10")]
		public StackedSymbol Symbol;

		[Token(Token = "0x4001118")]
		[FieldOffset(Offset = "0x18")]
		public string SymbolName;

		[Token(Token = "0x60011DB")]
		[Address(RVA = "0xA3A344", Offset = "0xA3A344", VA = "0xA3A344")]
		public StackedSymbolInfo(StackedSymbol symbol, string symbolName)
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20002DB")]
	public class StackedSymbolInitDef
	{
		[Token(Token = "0x4001119")]
		[FieldOffset(Offset = "0x10")]
		public string SymbolName;

		[Token(Token = "0x400111A")]
		[FieldOffset(Offset = "0x18")]
		public int[] NumbersToBeInit;

		[Token(Token = "0x60011DC")]
		[Address(RVA = "0xA3B188", Offset = "0xA3B188", VA = "0xA3B188")]
		public StackedSymbolInitDef()
		{
		}
	}

	[Token(Token = "0x2000C03")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82F22C", Offset = "0x82F22C")]
	private sealed class _003CWaitForAnimationToFinish_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003C61")]
		[FieldOffset(Offset = "0x10")]
		internal StackedSymbolController _0024this;

		[Token(Token = "0x4003C62")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003C63")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003C64")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000B0B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600508C")]
			[Address(RVA = "0xA3B100", Offset = "0xA3B100", VA = "0xA3B100", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B0C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600508D")]
			[Address(RVA = "0xA3B108", Offset = "0xA3B108", VA = "0xA3B108", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600508A")]
		[Address(RVA = "0xA3AEB0", Offset = "0xA3AEB0", VA = "0xA3AEB0")]
		[DebuggerHidden]
		public _003CWaitForAnimationToFinish_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600508B")]
		[Address(RVA = "0xA3B068", Offset = "0xA3B068", VA = "0xA3B068", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600508E")]
		[Address(RVA = "0xA3B110", Offset = "0xA3B110", VA = "0xA3B110", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600508F")]
		[Address(RVA = "0xA3B124", Offset = "0xA3B124", VA = "0xA3B124", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001110")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private SymbolMap _stackedSymbolDefinition;

	[Token(Token = "0x4001111")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82F190", Offset = "0x82F190")]
	[SerializeField]
	private List<StackedSymbolInitDef> _stackedSymbolInitDefs;

	[Token(Token = "0x4001112")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Vector3 _stackedSymbolLocalOffset;

	[Token(Token = "0x4001113")]
	[FieldOffset(Offset = "0x38")]
	private Reel[] _reels;

	[Token(Token = "0x4001114")]
	[FieldOffset(Offset = "0x40")]
	private ReelsController _reelController;

	[Token(Token = "0x4001115")]
	[FieldOffset(Offset = "0x48")]
	private List<List<StackedSymbolInfo>> _stackedSymbolOnReelLists;

	[Token(Token = "0x4001116")]
	[FieldOffset(Offset = "0x50")]
	private StackedSymbol _currentLongestStackedSymbol;

	[Token(Token = "0x60011D4")]
	[Address(RVA = "0xA39E48", Offset = "0xA39E48", VA = "0xA39E48")]
	public StackedSymbolController()
	{
	}

	[Token(Token = "0x60011D5")]
	[Address(RVA = "0xA39EA8", Offset = "0xA39EA8", VA = "0xA39EA8")]
	private void Awake()
	{
	}

	[Token(Token = "0x60011D6")]
	[Address(RVA = "0xA3A37C", Offset = "0xA3A37C", VA = "0xA3A37C")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60011D7")]
	[Address(RVA = "0xA3A4DC", Offset = "0xA3A4DC", VA = "0xA3A4DC")]
	private void OnSwapOut(CellController cell)
	{
	}

	[Token(Token = "0x60011D8")]
	[Address(RVA = "0xA3A720", Offset = "0xA3A720", VA = "0xA3A720")]
	public void ActivateStackSymbol(string symbolName, int reelIndex, int cellIndex, int stackLength, bool waitForAnim = true)
	{
	}

	[Token(Token = "0x60011D9")]
	[Address(RVA = "0xA3AC24", Offset = "0xA3AC24", VA = "0xA3AC24")]
	public void DeactivateAllPartSymbols()
	{
	}

	[Token(Token = "0x60011DA")]
	[Address(RVA = "0xA3AE44", Offset = "0xA3AE44", VA = "0xA3AE44")]
	[DebuggerHidden]
	public IEnumerator WaitForAnimationToFinish()
	{
		return null;
	}
}
