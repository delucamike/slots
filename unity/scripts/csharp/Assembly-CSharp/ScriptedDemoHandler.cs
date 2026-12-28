using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200023F")]
public class ScriptedDemoHandler : MonoBehaviour, IVirtualStopsHandler, ISpinHandler
{
	[Token(Token = "0x2000B61")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x828630", Offset = "0x828630")]
	private sealed class _003CHandleVirtualStops_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003864")]
		[FieldOffset(Offset = "0x10")]
		internal List<int> stops;

		[Token(Token = "0x4003865")]
		[FieldOffset(Offset = "0x18")]
		internal ScriptedDemoHandler _0024this;

		[Token(Token = "0x4003866")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003867")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003868")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000A1B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004D5C")]
			[Address(RVA = "0x9686A0", Offset = "0x9686A0", VA = "0x9686A0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A1C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004D5D")]
			[Address(RVA = "0x9686A8", Offset = "0x9686A8", VA = "0x9686A8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004D5A")]
		[Address(RVA = "0x968470", Offset = "0x968470", VA = "0x968470")]
		[DebuggerHidden]
		public _003CHandleVirtualStops_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004D5B")]
		[Address(RVA = "0x968480", Offset = "0x968480", VA = "0x968480", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004D5E")]
		[Address(RVA = "0x9686B0", Offset = "0x9686B0", VA = "0x9686B0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004D5F")]
		[Address(RVA = "0x9686B4", Offset = "0x9686B4", VA = "0x9686B4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000CBB")]
	[FieldOffset(Offset = "0x18")]
	private SlotUpgradeHandler _upgradeHandler;

	[Token(Token = "0x4000CBC")]
	[FieldOffset(Offset = "0x20")]
	private SpinController _spinController;

	[Token(Token = "0x4000CBD")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private string _demoSectionName;

	[Token(Token = "0x1700019D")]
	[field: Token(Token = "0x4000CBE")]
	[field: FieldOffset(Offset = "0x30")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8285C4", Offset = "0x8285C4")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8285C4", Offset = "0x8285C4")]
	public ScriptedDemoStops DemoStops
	{
		[Token(Token = "0x6000E34")]
		[Address(RVA = "0x968264", Offset = "0x968264", VA = "0x968264")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x828600", Offset = "0x828600")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000E35")]
		[Address(RVA = "0x96826C", Offset = "0x96826C", VA = "0x96826C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x828610", Offset = "0x828610")]
		set
		{
		}
	}

	[Token(Token = "0x6000E33")]
	[Address(RVA = "0x96820C", Offset = "0x96820C", VA = "0x96820C")]
	public ScriptedDemoHandler()
	{
	}

	[Token(Token = "0x6000E36")]
	[Address(RVA = "0x968274", Offset = "0x968274", VA = "0x968274")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000E37")]
	[Address(RVA = "0x9682E4", Offset = "0x9682E4", VA = "0x9682E4")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000E38")]
	[Address(RVA = "0x968334", Offset = "0x968334", VA = "0x968334")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000E39")]
	[Address(RVA = "0x9683E4", Offset = "0x9683E4", VA = "0x9683E4", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleVirtualStops(List<int> stops)
	{
		return null;
	}

	[Token(Token = "0x6000E3A")]
	[Address(RVA = "0x968478", Offset = "0x968478", VA = "0x968478", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
