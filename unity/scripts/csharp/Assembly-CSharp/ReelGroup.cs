using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x20002D4")]
public class ReelGroup
{
	[Token(Token = "0x2000BFB")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82EF50", Offset = "0x82EF50")]
	private sealed class _003CStopSpin_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003C23")]
		[FieldOffset(Offset = "0x10")]
		internal float _003CanticipationTime_003E__0;

		[Token(Token = "0x4003C24")]
		[FieldOffset(Offset = "0x14")]
		internal bool _003CsuccessfulAnticipation_003E__0;

		[Token(Token = "0x4003C25")]
		[FieldOffset(Offset = "0x18")]
		internal List<Reel>.Enumerator _0024locvar0;

		[Token(Token = "0x4003C26")]
		[FieldOffset(Offset = "0x30")]
		internal Reference<bool> slamStop;

		[Token(Token = "0x4003C27")]
		[FieldOffset(Offset = "0x38")]
		internal List<Reel>.Enumerator _0024locvar2;

		[Token(Token = "0x4003C28")]
		[FieldOffset(Offset = "0x50")]
		internal CellPopulationOutcome resultOutcome;

		[Token(Token = "0x4003C29")]
		[FieldOffset(Offset = "0x58")]
		internal bool waitForStop;

		[Token(Token = "0x4003C2A")]
		[FieldOffset(Offset = "0x60")]
		internal List<Reel>.Enumerator _0024locvar3;

		[Token(Token = "0x4003C2B")]
		[FieldOffset(Offset = "0x78")]
		internal ReelGroup _0024this;

		[Token(Token = "0x4003C2C")]
		[FieldOffset(Offset = "0x80")]
		internal object _0024current;

		[Token(Token = "0x4003C2D")]
		[FieldOffset(Offset = "0x88")]
		internal bool _0024disposing;

		[Token(Token = "0x4003C2E")]
		[FieldOffset(Offset = "0x8C")]
		internal int _0024PC;

		[Token(Token = "0x17000B01")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005067")]
			[Address(RVA = "0x9A7658", Offset = "0x9A7658", VA = "0x9A7658", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B02")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005068")]
			[Address(RVA = "0x9A7660", Offset = "0x9A7660", VA = "0x9A7660", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005065")]
		[Address(RVA = "0x9A6EBC", Offset = "0x9A6EBC", VA = "0x9A6EBC")]
		[DebuggerHidden]
		public _003CStopSpin_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005066")]
		[Address(RVA = "0x9A70AC", Offset = "0x9A70AC", VA = "0x9A70AC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005069")]
		[Address(RVA = "0x9A7668", Offset = "0x9A7668", VA = "0x9A7668", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600506A")]
		[Address(RVA = "0x9A767C", Offset = "0x9A767C", VA = "0x9A767C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BFC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82EFB0", Offset = "0x82EFB0")]
	private sealed class _003CWaitAndHide_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003C2F")]
		[FieldOffset(Offset = "0x10")]
		internal List<Reel>.Enumerator _0024locvar0;

		[Token(Token = "0x4003C30")]
		[FieldOffset(Offset = "0x28")]
		internal ReelGroup _0024this;

		[Token(Token = "0x4003C31")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4003C32")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4003C33")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000B03")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600506D")]
			[Address(RVA = "0xA174F4", Offset = "0xA174F4", VA = "0xA174F4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B04")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600506E")]
			[Address(RVA = "0xA174FC", Offset = "0xA174FC", VA = "0xA174FC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600506B")]
		[Address(RVA = "0xA1734C", Offset = "0xA1734C", VA = "0xA1734C")]
		[DebuggerHidden]
		public _003CWaitAndHide_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x600506C")]
		[Address(RVA = "0xA17354", Offset = "0xA17354", VA = "0xA17354", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600506F")]
		[Address(RVA = "0xA17504", Offset = "0xA17504", VA = "0xA17504", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005070")]
		[Address(RVA = "0xA17518", Offset = "0xA17518", VA = "0xA17518", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BFD")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82F010", Offset = "0x82F010")]
	private sealed class _003CWaitForReelsStop_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003C34")]
		[FieldOffset(Offset = "0x10")]
		internal List<Reel>.Enumerator _0024locvar0;

		[Token(Token = "0x4003C35")]
		[FieldOffset(Offset = "0x28")]
		internal Reel _003Creel_003E__1;

		[Token(Token = "0x4003C36")]
		[FieldOffset(Offset = "0x30")]
		internal ReelGroup _0024this;

		[Token(Token = "0x4003C37")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4003C38")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003C39")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000B05")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005073")]
			[Address(RVA = "0xA177F0", Offset = "0xA177F0", VA = "0xA177F0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B06")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005074")]
			[Address(RVA = "0xA177F8", Offset = "0xA177F8", VA = "0xA177F8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005071")]
		[Address(RVA = "0xA1757C", Offset = "0xA1757C", VA = "0xA1757C")]
		[DebuggerHidden]
		public _003CWaitForReelsStop_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6005072")]
		[Address(RVA = "0xA17584", Offset = "0xA17584", VA = "0xA17584", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005075")]
		[Address(RVA = "0xA17800", Offset = "0xA17800", VA = "0xA17800", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005076")]
		[Address(RVA = "0xA17878", Offset = "0xA17878", VA = "0xA17878", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40010F8")]
	[FieldOffset(Offset = "0x10")]
	public List<Reel> Reels;

	[Token(Token = "0x170001ED")]
	public bool Locked
	{
		[Token(Token = "0x60011AB")]
		[Address(RVA = "0x9A6958", Offset = "0x9A6958", VA = "0x9A6958")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60011AA")]
	[Address(RVA = "0x9A6950", Offset = "0x9A6950", VA = "0x9A6950")]
	public ReelGroup()
	{
	}

	[Token(Token = "0x60011AC")]
	[Address(RVA = "0x9A6A80", Offset = "0x9A6A80", VA = "0x9A6A80")]
	public void PreSpin()
	{
	}

	[Token(Token = "0x60011AD")]
	[Address(RVA = "0x9A6B90", Offset = "0x9A6B90", VA = "0x9A6B90")]
	public void StartSpin()
	{
	}

	[Token(Token = "0x60011AE")]
	[Address(RVA = "0x9A6CD0", Offset = "0x9A6CD0", VA = "0x9A6CD0")]
	public bool HasAnticipation()
	{
		return default;
	}

	[Token(Token = "0x60011AF")]
	[Address(RVA = "0x9A6DF8", Offset = "0x9A6DF8", VA = "0x9A6DF8")]
	[DebuggerHidden]
	public IEnumerator StopSpin(CellPopulationOutcome resultOutcome, Reference<bool> slamStop, bool waitForStop = true)
	{
		return null;
	}

	[Token(Token = "0x60011B0")]
	[Address(RVA = "0x9A6EC4", Offset = "0x9A6EC4", VA = "0x9A6EC4")]
	[DebuggerHidden]
	private IEnumerator WaitAndHide()
	{
		return null;
	}

	[Token(Token = "0x60011B1")]
	[Address(RVA = "0x9A6F30", Offset = "0x9A6F30", VA = "0x9A6F30")]
	[DebuggerHidden]
	private IEnumerator WaitForReelsStop()
	{
		return null;
	}

	[Token(Token = "0x60011B2")]
	[Address(RVA = "0x9A6F9C", Offset = "0x9A6F9C", VA = "0x9A6F9C")]
	public void PostSpin()
	{
	}
}
