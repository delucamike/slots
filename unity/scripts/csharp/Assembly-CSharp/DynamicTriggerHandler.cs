using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000229")]
public class DynamicTriggerHandler : MonoBehaviour, IStartSpinHandler, IStopSpinHandler, ISpinHandler
{
	[Token(Token = "0x2000B46")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8276E4", Offset = "0x8276E4")]
	private sealed class _003CHandleSpinStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40037CF")]
		[FieldOffset(Offset = "0x10")]
		internal List<Animator>.Enumerator _0024locvar0;

		[Token(Token = "0x40037D0")]
		[FieldOffset(Offset = "0x28")]
		internal DynamicTriggerHandler _0024this;

		[Token(Token = "0x40037D1")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x40037D2")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x40037D3")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x170009F3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004CD4")]
			[Address(RVA = "0x936478", Offset = "0x936478", VA = "0x936478", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009F4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004CD5")]
			[Address(RVA = "0x936480", Offset = "0x936480", VA = "0x936480", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004CD2")]
		[Address(RVA = "0x9361AC", Offset = "0x9361AC", VA = "0x9361AC")]
		[DebuggerHidden]
		public _003CHandleSpinStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004CD3")]
		[Address(RVA = "0x936250", Offset = "0x936250", VA = "0x936250", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004CD6")]
		[Address(RVA = "0x936488", Offset = "0x936488", VA = "0x936488", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004CD7")]
		[Address(RVA = "0x93649C", Offset = "0x93649C", VA = "0x93649C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B47")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x827744", Offset = "0x827744")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40037D4")]
		[FieldOffset(Offset = "0x10")]
		internal bool _003ChasRestrictedReels_003E__0;

		[Token(Token = "0x40037D5")]
		[FieldOffset(Offset = "0x18")]
		internal SpinOutcome spinResult;

		[Token(Token = "0x40037D6")]
		[FieldOffset(Offset = "0x20")]
		internal List<PopulationEntry> _003CpopulationEntryList_003E__0;

		[Token(Token = "0x40037D7")]
		[FieldOffset(Offset = "0x28")]
		internal int _003CtotalReels_003E__0;

		[Token(Token = "0x40037D8")]
		[FieldOffset(Offset = "0x30")]
		internal DynamicTriggerHandler _0024this;

		[Token(Token = "0x40037D9")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x40037DA")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x40037DB")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x170009F5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004CDA")]
			[Address(RVA = "0x936A8C", Offset = "0x936A8C", VA = "0x936A8C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009F6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004CDB")]
			[Address(RVA = "0x936A94", Offset = "0x936A94", VA = "0x936A94", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004CD8")]
		[Address(RVA = "0x936240", Offset = "0x936240", VA = "0x936240")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004CD9")]
		[Address(RVA = "0x936500", Offset = "0x936500", VA = "0x936500", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004CDC")]
		[Address(RVA = "0x936A9C", Offset = "0x936A9C", VA = "0x936A9C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004CDD")]
		[Address(RVA = "0x936AB0", Offset = "0x936AB0", VA = "0x936AB0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000C2E")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private List<string> _affectedSymbols;

	[Token(Token = "0x4000C2F")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private int[] _restrictedReels;

	[Token(Token = "0x4000C30")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private string _triggerName;

	[Token(Token = "0x4000C31")]
	[FieldOffset(Offset = "0x30")]
	[ReadOnly]
	[SerializeField]
	private string _resetTriggerName;

	[Token(Token = "0x4000C32")]
	[FieldOffset(Offset = "0x38")]
	private Reel[] _reels;

	[Token(Token = "0x4000C33")]
	[FieldOffset(Offset = "0x40")]
	private List<Animator> _triggeredAnimators;

	[Token(Token = "0x6000DBE")]
	[Address(RVA = "0x93600C", Offset = "0x93600C", VA = "0x93600C")]
	public DynamicTriggerHandler()
	{
	}

	[Token(Token = "0x6000DBF")]
	[Address(RVA = "0x936064", Offset = "0x936064", VA = "0x936064")]
	private void Start()
	{
	}

	[Token(Token = "0x6000DC0")]
	[Address(RVA = "0x936140", Offset = "0x936140", VA = "0x936140", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStart(SpinOutcome spinOutcome)
	{
		return null;
	}

	[Token(Token = "0x6000DC1")]
	[Address(RVA = "0x9361B4", Offset = "0x9361B4", VA = "0x9361B4", Slot = "6")]
	[DebuggerHidden]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000DC2")]
	[Address(RVA = "0x936248", Offset = "0x936248", VA = "0x936248", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
