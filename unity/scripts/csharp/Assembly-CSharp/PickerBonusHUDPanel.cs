using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000452")]
public class PickerBonusHUDPanel : BaseAnimatedPanel<PickerBonusHUDPanel>, IUIAnimationStartListener, IUIAnimationEndListener
{
	[Token(Token = "0x2000D2E")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83BF08", Offset = "0x83BF08")]
	private sealed class _003COnAnimationEventStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40041DA")]
		[FieldOffset(Offset = "0x10")]
		internal string name;

		[Token(Token = "0x40041DB")]
		[FieldOffset(Offset = "0x18")]
		internal PickerBonusHUDPanel _0024this;

		[Token(Token = "0x40041DC")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40041DD")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40041DE")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000C81")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60055FC")]
			[Address(RVA = "0x1872184", Offset = "0x1872184", VA = "0x1872184", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C82")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60055FD")]
			[Address(RVA = "0x187218C", Offset = "0x187218C", VA = "0x187218C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60055FA")]
		[Address(RVA = "0x1871D48", Offset = "0x1871D48", VA = "0x1871D48")]
		[DebuggerHidden]
		public _003COnAnimationEventStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60055FB")]
		[Address(RVA = "0x1871FF8", Offset = "0x1871FF8", VA = "0x1871FF8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60055FE")]
		[Address(RVA = "0x1872194", Offset = "0x1872194", VA = "0x1872194", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60055FF")]
		[Address(RVA = "0x18721A8", Offset = "0x18721A8", VA = "0x18721A8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D2F")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83BF68", Offset = "0x83BF68")]
	private sealed class _003COnAnimationEventEnd_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40041DF")]
		[FieldOffset(Offset = "0x10")]
		internal string name;

		[Token(Token = "0x40041E0")]
		[FieldOffset(Offset = "0x18")]
		internal PickerBonusHUDPanel _0024this;

		[Token(Token = "0x40041E1")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40041E2")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40041E3")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000C83")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005602")]
			[Address(RVA = "0x1871F70", Offset = "0x1871F70", VA = "0x1871F70", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C84")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005603")]
			[Address(RVA = "0x1871F78", Offset = "0x1871F78", VA = "0x1871F78", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005600")]
		[Address(RVA = "0x1871DDC", Offset = "0x1871DDC", VA = "0x1871DDC")]
		[DebuggerHidden]
		public _003COnAnimationEventEnd_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005601")]
		[Address(RVA = "0x1871DE4", Offset = "0x1871DE4", VA = "0x1871DE4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005604")]
		[Address(RVA = "0x1871F80", Offset = "0x1871F80", VA = "0x1871F80", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005605")]
		[Address(RVA = "0x1871F94", Offset = "0x1871F94", VA = "0x1871F94", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001A0A")]
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	private BonusGameUIHandler _bonusUI;

	[Token(Token = "0x4001A0B")]
	private const string _kHiddenAnimatorState = "BonusHud_Hidden";

	[Token(Token = "0x4001A0C")]
	private const string _kIdleAnimatorState = "BonusHud_Idle";

	[Token(Token = "0x4001A0D")]
	[FieldOffset(Offset = "0xF8")]
	private int _hiddenStateHash;

	[Token(Token = "0x4001A0E")]
	[FieldOffset(Offset = "0xFC")]
	private int _idleStateHash;

	[Token(Token = "0x17000280")]
	public BonusGameUIHandler BonusUI
	{
		[Token(Token = "0x6001AF0")]
		[Address(RVA = "0x1871C30", Offset = "0x1871C30", VA = "0x1871C30")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001AEF")]
	[Address(RVA = "0x1871BE0", Offset = "0x1871BE0", VA = "0x1871BE0")]
	public PickerBonusHUDPanel()
	{
	}

	[Token(Token = "0x6001AF1")]
	[Address(RVA = "0x1871C38", Offset = "0x1871C38", VA = "0x1871C38", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001AF2")]
	[Address(RVA = "0x1871CBC", Offset = "0x1871CBC", VA = "0x1871CBC", Slot = "20")]
	[DebuggerHidden]
	public IEnumerator OnAnimationEventStart(string name)
	{
		return null;
	}

	[Token(Token = "0x6001AF3")]
	[Address(RVA = "0x1871D50", Offset = "0x1871D50", VA = "0x1871D50", Slot = "21")]
	[DebuggerHidden]
	public IEnumerator OnAnimationEventEnd(string name)
	{
		return null;
	}
}
