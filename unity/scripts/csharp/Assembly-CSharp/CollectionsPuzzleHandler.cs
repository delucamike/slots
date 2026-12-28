using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200005F")]
public class CollectionsPuzzleHandler : MonoBehaviour
{
	[Token(Token = "0x2000A6F")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B4C4", Offset = "0x81B4C4")]
	private sealed class _003CUnlockPiece_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003406")]
		[FieldOffset(Offset = "0x10")]
		internal int pieceIndex;

		[Token(Token = "0x4003407")]
		[FieldOffset(Offset = "0x18")]
		internal Image _003CpuzzlePiece_003E__0;

		[Token(Token = "0x4003408")]
		[FieldOffset(Offset = "0x20")]
		internal Animator _003Canimator_003E__0;

		[Token(Token = "0x4003409")]
		[FieldOffset(Offset = "0x28")]
		internal CollectionsPuzzleHandler _0024this;

		[Token(Token = "0x400340A")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x400340B")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x400340C")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x170008F5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600490B")]
			[Address(RVA = "0x94232C", Offset = "0x94232C", VA = "0x94232C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170008F6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600490C")]
			[Address(RVA = "0x942334", Offset = "0x942334", VA = "0x942334", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004909")]
		[Address(RVA = "0x942044", Offset = "0x942044", VA = "0x942044")]
		[DebuggerHidden]
		public _003CUnlockPiece_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600490A")]
		[Address(RVA = "0x9420C0", Offset = "0x9420C0", VA = "0x9420C0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600490D")]
		[Address(RVA = "0x94233C", Offset = "0x94233C", VA = "0x94233C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600490E")]
		[Address(RVA = "0x942350", Offset = "0x942350", VA = "0x942350", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400023F")]
	[FieldOffset(Offset = "0x18")]
	public List<Image> PuzzlePieces;

	[Token(Token = "0x4000240")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Color _unlockedPieceColor;

	[Token(Token = "0x4000241")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Color _lockedPieceColor;

	[Token(Token = "0x4000242")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private Color _ownedPieceColor;

	[Token(Token = "0x4000243")]
	private const string _kUnlockPieceTriggerName = "PieceUnlocked";

	[Token(Token = "0x4000244")]
	private const string _kCompletedPieceStateName = "Collections_Puzzle_Complete";

	[Token(Token = "0x4000245")]
	[FieldOffset(Offset = "0x50")]
	private int _completedPieceStateHash;

	[Token(Token = "0x4000246")]
	[FieldOffset(Offset = "0x54")]
	private bool _skipUnlockSequence;

	[Token(Token = "0x4000247")]
	[FieldOffset(Offset = "0x0")]
	public static Dictionary<string, List<int>> sNewPieceIndices;

	[Token(Token = "0x4000248")]
	[FieldOffset(Offset = "0x58")]
	private TieredCollectionsData _collectionsData;

	[Token(Token = "0x17000041")]
	private TieredCollectionsData CollectionsData
	{
		[Token(Token = "0x6000363")]
		[Address(RVA = "0x941A14", Offset = "0x941A14", VA = "0x941A14")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000362")]
	[Address(RVA = "0x9419DC", Offset = "0x9419DC", VA = "0x9419DC")]
	public CollectionsPuzzleHandler()
	{
	}

	[Token(Token = "0x6000364")]
	[Address(RVA = "0x941AF4", Offset = "0x941AF4", VA = "0x941AF4")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000365")]
	[Address(RVA = "0x941B50", Offset = "0x941B50", VA = "0x941B50")]
	public void UpdateStatus(string slotId, bool unlocked, bool isUnlockingPuzzlePiece)
	{
	}

	[Token(Token = "0x6000366")]
	[Address(RVA = "0x941EF8", Offset = "0x941EF8", VA = "0x941EF8")]
	public void SkipUnlockSequence()
	{
	}

	[Token(Token = "0x6000367")]
	[Address(RVA = "0x941F04", Offset = "0x941F04", VA = "0x941F04")]
	public void LockPiece(int pieceIndex)
	{
	}

	[Token(Token = "0x6000368")]
	[Address(RVA = "0x941FB8", Offset = "0x941FB8", VA = "0x941FB8")]
	[DebuggerHidden]
	public IEnumerator UnlockPiece(string slotId, int pieceIndex)
	{
		return null;
	}
}
