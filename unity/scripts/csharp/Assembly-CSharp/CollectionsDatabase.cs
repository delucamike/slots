using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr.ResourceManager;
using Il2CppDummyDll;

[Token(Token = "0x2000080")]
public class CollectionsDatabase : BaseDatabase
{
	[Token(Token = "0x2000A8E")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81CBA4", Offset = "0x81CBA4")]
	private sealed class _003CDownloadAsync_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400349B")]
		[FieldOffset(Offset = "0x10")]
		internal CollectionsDatabase _0024this;

		[Token(Token = "0x400349C")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x400349D")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x400349E")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x1700091D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60049A0")]
			[Address(RVA = "0x940384", Offset = "0x940384", VA = "0x940384", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700091E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60049A1")]
			[Address(RVA = "0x94038C", Offset = "0x94038C", VA = "0x94038C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600499E")]
		[Address(RVA = "0x94022C", Offset = "0x94022C", VA = "0x94022C")]
		[DebuggerHidden]
		public _003CDownloadAsync_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600499F")]
		[Address(RVA = "0x940234", Offset = "0x940234", VA = "0x940234", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60049A2")]
		[Address(RVA = "0x940394", Offset = "0x940394", VA = "0x940394", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60049A3")]
		[Address(RVA = "0x9403A8", Offset = "0x9403A8", VA = "0x9403A8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000325")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x81CA04", Offset = "0x81CA04")]
	public SoftReference BadgeSprite;

	[Token(Token = "0x4000326")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x81CA68", Offset = "0x81CA68")]
	public SoftReference PuzzleRevealSpriteTier1;

	[Token(Token = "0x4000327")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x81CACC", Offset = "0x81CACC")]
	public SoftReference PuzzleRevealSpriteTier2;

	[Token(Token = "0x4000328")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x81CB30", Offset = "0x81CB30")]
	public SoftReference PuzzleRevealSpriteTier3;

	[Token(Token = "0x6000455")]
	[Address(RVA = "0x9401B8", Offset = "0x9401B8", VA = "0x9401B8")]
	public CollectionsDatabase()
	{
	}

	[Token(Token = "0x6000456")]
	[Address(RVA = "0x9401C0", Offset = "0x9401C0", VA = "0x9401C0")]
	[DebuggerHidden]
	public IEnumerator DownloadAsync()
	{
		return null;
	}
}
