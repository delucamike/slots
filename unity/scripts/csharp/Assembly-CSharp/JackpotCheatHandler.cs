using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000216")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x826800", Offset = "0x826800")]
public class JackpotCheatHandler : MonoBehaviour, IVirtualStopsHandler, ISpinHandler
{
	[Token(Token = "0x2000B2D")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x826934", Offset = "0x826934")]
	private sealed class _003CDeactivateCheats_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400374F")]
		[FieldOffset(Offset = "0x10")]
		internal JackpotCheatHandler _0024this;

		[Token(Token = "0x4003750")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003751")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003752")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x170009C9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004C4C")]
			[Address(RVA = "0x9054A4", Offset = "0x9054A4", VA = "0x9054A4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009CA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004C4D")]
			[Address(RVA = "0x9054AC", Offset = "0x9054AC", VA = "0x9054AC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004C4A")]
		[Address(RVA = "0x9047BC", Offset = "0x9047BC", VA = "0x9047BC")]
		[DebuggerHidden]
		public _003CDeactivateCheats_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004C4B")]
		[Address(RVA = "0x905424", Offset = "0x905424", VA = "0x905424", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004C4E")]
		[Address(RVA = "0x9054B4", Offset = "0x9054B4", VA = "0x9054B4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004C4F")]
		[Address(RVA = "0x9054B8", Offset = "0x9054B8", VA = "0x9054B8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B2E")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x826994", Offset = "0x826994")]
	private sealed class _003CHandleVirtualStops_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003753")]
		[FieldOffset(Offset = "0x10")]
		internal List<int> stops;

		[Token(Token = "0x4003754")]
		[FieldOffset(Offset = "0x18")]
		internal JackpotCheatHandler _0024this;

		[Token(Token = "0x4003755")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003756")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003757")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x170009CB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004C52")]
			[Address(RVA = "0x905D8C", Offset = "0x905D8C", VA = "0x905D8C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009CC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004C53")]
			[Address(RVA = "0x905D94", Offset = "0x905D94", VA = "0x905D94", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004C50")]
		[Address(RVA = "0x9048E0", Offset = "0x9048E0", VA = "0x9048E0")]
		[DebuggerHidden]
		public _003CHandleVirtualStops_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004C51")]
		[Address(RVA = "0x90551C", Offset = "0x90551C", VA = "0x90551C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004C54")]
		[Address(RVA = "0x905D9C", Offset = "0x905D9C", VA = "0x905D9C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004C55")]
		[Address(RVA = "0x905DA0", Offset = "0x905DA0", VA = "0x905DA0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000BA1")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _jackpotTrigger;

	[Token(Token = "0x4000BA2")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _leftTrigger;

	[Token(Token = "0x4000BA3")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private string _middleTrigger;

	[Token(Token = "0x4000BA4")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private string _rightTrigger;

	[Token(Token = "0x4000BA5")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private string _multiplierTrigger;

	[Token(Token = "0x4000BA6")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private string _endTrigger;

	[Token(Token = "0x4000BA7")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private Cheat _jackpotCheat;

	[Token(Token = "0x4000BA8")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private Cheat _gemCheat;

	[Token(Token = "0x4000BA9")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private Cheat _exitGemCheat;

	[Token(Token = "0x4000BAA")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private Cheat _multiplierX2Cheat;

	[Token(Token = "0x4000BAB")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private Cheat _multiplierX3Cheat;

	[Token(Token = "0x4000BAC")]
	[FieldOffset(Offset = "0x70")]
	private SpinController _spinController;

	[Token(Token = "0x4000BAD")]
	[FieldOffset(Offset = "0x78")]
	private List<string> _nonEndJackpotSymbols;

	[Token(Token = "0x4000BAE")]
	[FieldOffset(Offset = "0x80")]
	private List<string> _endJackpotSymbols;

	[Token(Token = "0x4000BAF")]
	[FieldOffset(Offset = "0x88")]
	private List<string> _shiftLeftSymbols;

	[Token(Token = "0x4000BB0")]
	[FieldOffset(Offset = "0x90")]
	private List<string> _shiftRightSymbols;

	[Token(Token = "0x4000BB1")]
	[FieldOffset(Offset = "0x98")]
	private List<string> _multiplier2Symbols;

	[Token(Token = "0x4000BB2")]
	[FieldOffset(Offset = "0xA0")]
	private List<string> _multiplier3Symbols;

	[Token(Token = "0x6000D4A")]
	[Address(RVA = "0x9044B8", Offset = "0x9044B8", VA = "0x9044B8")]
	public JackpotCheatHandler()
	{
	}

	[Token(Token = "0x6000D4B")]
	[Address(RVA = "0x904608", Offset = "0x904608", VA = "0x904608")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000D4C")]
	[Address(RVA = "0x904750", Offset = "0x904750", VA = "0x904750")]
	[DebuggerHidden]
	private IEnumerator DeactivateCheats(SpinSequenceOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000D4D")]
	[Address(RVA = "0x9047C4", Offset = "0x9047C4", VA = "0x9047C4")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000D4E")]
	[Address(RVA = "0x904854", Offset = "0x904854", VA = "0x904854", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleVirtualStops(List<int> stops)
	{
		return null;
	}

	[Token(Token = "0x6000D4F")]
	[Address(RVA = "0x9048E8", Offset = "0x9048E8", VA = "0x9048E8")]
	private void FindSymbols()
	{
	}

	[Token(Token = "0x6000D50")]
	[Address(RVA = "0x90541C", Offset = "0x90541C", VA = "0x90541C", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
