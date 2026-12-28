using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000427")]
public class GateawayPickerHUDPanel : BaseAnimatedPanel<GateawayPickerHUDPanel>, IUIAnimationStartListener, IUIAnimationEndListener
{
	[Token(Token = "0x2000D17")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83AA44", Offset = "0x83AA44")]
	private sealed class _003COnAnimationEventStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004182")]
		[FieldOffset(Offset = "0x10")]
		internal string name;

		[Token(Token = "0x4004183")]
		[FieldOffset(Offset = "0x18")]
		internal GateawayPickerHUDPanel _0024this;

		[Token(Token = "0x4004184")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4004185")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4004186")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000C61")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600558D")]
			[Address(RVA = "0x1906C74", Offset = "0x1906C74", VA = "0x1906C74", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C62")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600558E")]
			[Address(RVA = "0x1906C7C", Offset = "0x1906C7C", VA = "0x1906C7C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600558B")]
		[Address(RVA = "0x1906838", Offset = "0x1906838", VA = "0x1906838")]
		[DebuggerHidden]
		public _003COnAnimationEventStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600558C")]
		[Address(RVA = "0x1906AE8", Offset = "0x1906AE8", VA = "0x1906AE8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600558F")]
		[Address(RVA = "0x1906C84", Offset = "0x1906C84", VA = "0x1906C84", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005590")]
		[Address(RVA = "0x1906C98", Offset = "0x1906C98", VA = "0x1906C98", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83AAA4", Offset = "0x83AAA4")]
	private sealed class _003COnAnimationEventEnd_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004187")]
		[FieldOffset(Offset = "0x10")]
		internal string name;

		[Token(Token = "0x4004188")]
		[FieldOffset(Offset = "0x18")]
		internal GateawayPickerHUDPanel _0024this;

		[Token(Token = "0x4004189")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x400418A")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x400418B")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000C63")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005593")]
			[Address(RVA = "0x1906A60", Offset = "0x1906A60", VA = "0x1906A60", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C64")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005594")]
			[Address(RVA = "0x1906A68", Offset = "0x1906A68", VA = "0x1906A68", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005591")]
		[Address(RVA = "0x19068CC", Offset = "0x19068CC", VA = "0x19068CC")]
		[DebuggerHidden]
		public _003COnAnimationEventEnd_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005592")]
		[Address(RVA = "0x19068D4", Offset = "0x19068D4", VA = "0x19068D4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005595")]
		[Address(RVA = "0x1906A70", Offset = "0x1906A70", VA = "0x1906A70", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005596")]
		[Address(RVA = "0x1906A84", Offset = "0x1906A84", VA = "0x1906A84", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40018EA")]
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	private GateawayPickerUIHandler _gateawayPickerUI;

	[Token(Token = "0x40018EB")]
	private const string _kHiddenAnimatorState = "BonusHud_Hidden";

	[Token(Token = "0x40018EC")]
	private const string _kIdleAnimatorState = "BonusHud_Idle";

	[Token(Token = "0x40018ED")]
	[FieldOffset(Offset = "0xF8")]
	private int _hiddenStateHash;

	[Token(Token = "0x40018EE")]
	[FieldOffset(Offset = "0xFC")]
	private int _idleStateHash;

	[Token(Token = "0x17000277")]
	public GateawayPickerUIHandler GatewayPickerUI
	{
		[Token(Token = "0x60019CB")]
		[Address(RVA = "0x1904B60", Offset = "0x1904B60", VA = "0x1904B60")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60019CA")]
	[Address(RVA = "0x19066D8", Offset = "0x19066D8", VA = "0x19066D8")]
	public GateawayPickerHUDPanel()
	{
	}

	[Token(Token = "0x60019CC")]
	[Address(RVA = "0x1906728", Offset = "0x1906728", VA = "0x1906728", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x60019CD")]
	[Address(RVA = "0x19067AC", Offset = "0x19067AC", VA = "0x19067AC", Slot = "20")]
	[DebuggerHidden]
	public IEnumerator OnAnimationEventStart(string name)
	{
		return null;
	}

	[Token(Token = "0x60019CE")]
	[Address(RVA = "0x1906840", Offset = "0x1906840", VA = "0x1906840", Slot = "21")]
	[DebuggerHidden]
	public IEnumerator OnAnimationEventEnd(string name)
	{
		return null;
	}
}
