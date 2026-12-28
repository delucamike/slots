using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000061")]
[DisallowMultipleComponent]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x81B534", Offset = "0x81B534")]
public class CollectionsUnlockHandler : MonoBehaviour
{
	[Token(Token = "0x2000A70")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81B5B8", Offset = "0x81B5B8")]
	private sealed class _003CCheckPuzzlePieceUnlock_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400340D")]
		[FieldOffset(Offset = "0x10")]
		internal int _003CcollectionLevel_003E__0;

		[Token(Token = "0x400340E")]
		[FieldOffset(Offset = "0x14")]
		internal int _003CpreviousCollectionLevel_003E__0;

		[Token(Token = "0x400340F")]
		[FieldOffset(Offset = "0x18")]
		internal TieredCollectionsData _003CcollectionsDatabase_003E__0;

		[Token(Token = "0x4003410")]
		[FieldOffset(Offset = "0x20")]
		internal int _003CpuzzlePieceIndexToUnlock_003E__0;

		[Token(Token = "0x4003411")]
		[FieldOffset(Offset = "0x28")]
		internal CollectionsUnlockHandler _0024this;

		[Token(Token = "0x4003412")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4003413")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4003414")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x170008F7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004911")]
			[Address(RVA = "0x942F94", Offset = "0x942F94", VA = "0x942F94", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170008F8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004912")]
			[Address(RVA = "0x942F9C", Offset = "0x942F9C", VA = "0x942F9C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600490F")]
		[Address(RVA = "0x9428DC", Offset = "0x9428DC", VA = "0x9428DC")]
		[DebuggerHidden]
		public _003CCheckPuzzlePieceUnlock_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004910")]
		[Address(RVA = "0x942B18", Offset = "0x942B18", VA = "0x942B18", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004913")]
		[Address(RVA = "0x942FA4", Offset = "0x942FA4", VA = "0x942FA4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004914")]
		[Address(RVA = "0x942FB8", Offset = "0x942FB8", VA = "0x942FB8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400024B")]
	[FieldOffset(Offset = "0x0")]
	public static bool kShouldUnlockPiece;

	[Token(Token = "0x400024C")]
	[FieldOffset(Offset = "0x18")]
	private bool _isChallengeCompleted;

	[Token(Token = "0x400024D")]
	[FieldOffset(Offset = "0x20")]
	private string _slotId;

	[Token(Token = "0x400024E")]
	[FieldOffset(Offset = "0x28")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x400024F")]
	[FieldOffset(Offset = "0x30")]
	private IEnumerator _checkPuzzlePieceUnlock;

	[Token(Token = "0x4000250")]
	[FieldOffset(Offset = "0x38")]
	private CollectionsPanel _collectionsPanel;

	[Token(Token = "0x600036C")]
	[Address(RVA = "0x94246C", Offset = "0x94246C", VA = "0x94246C")]
	public CollectionsUnlockHandler()
	{
	}

	[Token(Token = "0x600036D")]
	[Address(RVA = "0x942474", Offset = "0x942474", VA = "0x942474")]
	private void Start()
	{
	}

	[Token(Token = "0x600036E")]
	[Address(RVA = "0x94268C", Offset = "0x94268C", VA = "0x94268C")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x600036F")]
	[Address(RVA = "0x942870", Offset = "0x942870", VA = "0x942870")]
	[DebuggerHidden]
	public IEnumerator CheckPuzzlePieceUnlock(SpinSequenceOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000370")]
	[Address(RVA = "0x9428E4", Offset = "0x9428E4", VA = "0x9428E4")]
	private void StopPuzzlePieceUnlock()
	{
	}

	[Token(Token = "0x6000371")]
	[Address(RVA = "0x942A58", Offset = "0x942A58", VA = "0x942A58")]
	private void OnChallengeComplete(string slotId)
	{
	}
}
