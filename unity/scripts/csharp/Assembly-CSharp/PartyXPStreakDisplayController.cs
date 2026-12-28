using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001D9")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x822498", Offset = "0x822498")]
public class PartyXPStreakDisplayController : MonoBehaviour
{
	[Token(Token = "0x2000B0B")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8225B4", Offset = "0x8225B4")]
	private sealed class _003CSetStreakAnimationTrigger_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000B0C")]
		private sealed class _003CSetStreakAnimationTrigger_003Ec__AnonStorey1
		{
			[Token(Token = "0x40036D4")]
			[FieldOffset(Offset = "0x10")]
			internal Animator animator;

			[Token(Token = "0x40036D5")]
			[FieldOffset(Offset = "0x18")]
			internal _003CSetStreakAnimationTrigger_003Ec__Iterator0 _003C_003Ef__ref_00240;

			[Token(Token = "0x6004BC0")]
			[Address(RVA = "0x186B368", Offset = "0x186B368", VA = "0x186B368")]
			public _003CSetStreakAnimationTrigger_003Ec__AnonStorey1()
			{
			}

			[Token(Token = "0x6004BC1")]
			[Address(RVA = "0x186B3F8", Offset = "0x186B3F8", VA = "0x186B3F8")]
			internal bool _003C_003Em__0()
			{
				return default;
			}
		}

		[Token(Token = "0x40036CD")]
		[FieldOffset(Offset = "0x10")]
		internal int _003CcurrentIndex_003E__0;

		[Token(Token = "0x40036CE")]
		[FieldOffset(Offset = "0x14")]
		internal int cellIndex;

		[Token(Token = "0x40036CF")]
		[FieldOffset(Offset = "0x18")]
		internal PartyXPStreakDisplayController _0024this;

		[Token(Token = "0x40036D0")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40036D1")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40036D2")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x40036D3")]
		[FieldOffset(Offset = "0x30")]
		private _003CSetStreakAnimationTrigger_003Ec__AnonStorey1 _0024locvar0;

		[Token(Token = "0x170009A5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004BBC")]
			[Address(RVA = "0x186B370", Offset = "0x186B370", VA = "0x186B370", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009A6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004BBD")]
			[Address(RVA = "0x186B378", Offset = "0x186B378", VA = "0x186B378", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004BBA")]
		[Address(RVA = "0x186B0F4", Offset = "0x186B0F4", VA = "0x186B0F4")]
		[DebuggerHidden]
		public _003CSetStreakAnimationTrigger_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004BBB")]
		[Address(RVA = "0x186B0FC", Offset = "0x186B0FC", VA = "0x186B0FC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004BBE")]
		[Address(RVA = "0x186B380", Offset = "0x186B380", VA = "0x186B380", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004BBF")]
		[Address(RVA = "0x186B394", Offset = "0x186B394", VA = "0x186B394", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40009E9")]
	[FieldOffset(Offset = "0x18")]
	[ReadOnly]
	[SerializeField]
	private string _pastTriggerAnimName;

	[Token(Token = "0x40009EA")]
	[FieldOffset(Offset = "0x20")]
	[ReadOnly]
	[SerializeField]
	private string _presentTriggerAnimName;

	[Token(Token = "0x40009EB")]
	[FieldOffset(Offset = "0x28")]
	[ReadOnly]
	[SerializeField]
	private string _futureTriggerAnimName;

	[Token(Token = "0x6000A49")]
	[Address(RVA = "0x186AFF4", Offset = "0x186AFF4", VA = "0x186AFF4")]
	public PartyXPStreakDisplayController()
	{
	}

	[Token(Token = "0x6000A4A")]
	[Address(RVA = "0x186B06C", Offset = "0x186B06C", VA = "0x186B06C")]
	[DebuggerHidden]
	public IEnumerator SetStreakAnimationTrigger(int cellIndex)
	{
		return null;
	}
}
