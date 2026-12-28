using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000285")]
public class OverrideVirtualStopsHandler : MonoBehaviour, IVirtualStopsHandler, ISpinHandler
{
	[Token(Token = "0x2000BA5")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82AF94", Offset = "0x82AF94")]
	private sealed class _003CHandleVirtualStops_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003A24")]
		[FieldOffset(Offset = "0x10")]
		internal List<int> stops;

		[Token(Token = "0x4003A25")]
		[FieldOffset(Offset = "0x18")]
		internal OverrideVirtualStopsHandler _0024this;

		[Token(Token = "0x4003A26")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003A27")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003A28")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000A8F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004ED2")]
			[Address(RVA = "0x1863F84", Offset = "0x1863F84", VA = "0x1863F84", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A90")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004ED3")]
			[Address(RVA = "0x1863F8C", Offset = "0x1863F8C", VA = "0x1863F8C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004ED0")]
		[Address(RVA = "0x1863E30", Offset = "0x1863E30", VA = "0x1863E30")]
		[DebuggerHidden]
		public _003CHandleVirtualStops_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004ED1")]
		[Address(RVA = "0x1863E40", Offset = "0x1863E40", VA = "0x1863E40", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004ED4")]
		[Address(RVA = "0x1863F94", Offset = "0x1863F94", VA = "0x1863F94", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004ED5")]
		[Address(RVA = "0x1863F98", Offset = "0x1863F98", VA = "0x1863F98", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000E5B")]
	[FieldOffset(Offset = "0x18")]
	public List<int> VirtualStops;

	[Token(Token = "0x6000FCE")]
	[Address(RVA = "0x1863D9C", Offset = "0x1863D9C", VA = "0x1863D9C")]
	public OverrideVirtualStopsHandler()
	{
	}

	[Token(Token = "0x6000FCF")]
	[Address(RVA = "0x1863DA4", Offset = "0x1863DA4", VA = "0x1863DA4", Slot = "4")]
	[DebuggerHidden]
	public IEnumerator HandleVirtualStops(List<int> stops)
	{
		return null;
	}

	[Token(Token = "0x6000FD0")]
	[Address(RVA = "0x1863E38", Offset = "0x1863E38", VA = "0x1863E38", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
