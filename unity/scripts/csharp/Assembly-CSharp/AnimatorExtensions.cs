using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004EA")]
public static class AnimatorExtensions
{
	[Token(Token = "0x2000DA0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x842260", Offset = "0x842260")]
	private sealed class _003CWaitForAnimEnd_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004454")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal Animator animator;

		[Token(Token = "0x4004455")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal int layerIndex;

		[Token(Token = "0x4004456")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
		internal int endStateHash;

		[Token(Token = "0x4004457")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4004458")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4004459")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000D37")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005861")]
			[Address(RVA = "0x18D53E0", Offset = "0x18D53E0", VA = "0x18D53E0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D38")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005862")]
			[Address(RVA = "0x18D53E8", Offset = "0x18D53E8", VA = "0x18D53E8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600585F")]
		[Address(RVA = "0x18D384C", Offset = "0x18D384C", VA = "0x18D384C")]
		[DebuggerHidden]
		public _003CWaitForAnimEnd_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005860")]
		[Address(RVA = "0x18D51E0", Offset = "0x18D51E0", VA = "0x18D51E0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005863")]
		[Address(RVA = "0x18D53F0", Offset = "0x18D53F0", VA = "0x18D53F0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005864")]
		[Address(RVA = "0x18D5404", Offset = "0x18D5404", VA = "0x18D5404", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000DA1")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8422C0", Offset = "0x8422C0")]
	private sealed class _003CWaitForAnimEnd_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400445A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal Animator animator;

		[Token(Token = "0x400445B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal string endState;

		[Token(Token = "0x400445C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal int layerIndex;

		[Token(Token = "0x400445D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x400445E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x400445F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000D39")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005867")]
			[Address(RVA = "0x18D5544", Offset = "0x18D5544", VA = "0x18D5544", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D3A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005868")]
			[Address(RVA = "0x18D554C", Offset = "0x18D554C", VA = "0x18D554C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005865")]
		[Address(RVA = "0x18D38F0", Offset = "0x18D38F0", VA = "0x18D38F0")]
		[DebuggerHidden]
		public _003CWaitForAnimEnd_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005866")]
		[Address(RVA = "0x18D5468", Offset = "0x18D5468", VA = "0x18D5468", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005869")]
		[Address(RVA = "0x18D5554", Offset = "0x18D5554", VA = "0x18D5554", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600586A")]
		[Address(RVA = "0x18D5568", Offset = "0x18D5568", VA = "0x18D5568", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000DA2")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x842320", Offset = "0x842320")]
	private sealed class _003CWaitForCurrentAnimToEnd_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004460")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal Animator animator;

		[Token(Token = "0x4004461")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal GameObject _003CanimatorGO_003E__0;

		[Token(Token = "0x4004462")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal Func<bool> conditionFunc;

		[Token(Token = "0x4004463")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal int layerIndex;

		[Token(Token = "0x4004464")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
		internal int currentStateHash;

		[Token(Token = "0x4004465")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4004466")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4004467")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000D3B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600586D")]
			[Address(RVA = "0x18D5A50", Offset = "0x18D5A50", VA = "0x18D5A50", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D3C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600586E")]
			[Address(RVA = "0x18D5A58", Offset = "0x18D5A58", VA = "0x18D5A58", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600586B")]
		[Address(RVA = "0x18D39B4", Offset = "0x18D39B4", VA = "0x18D39B4")]
		[DebuggerHidden]
		public _003CWaitForCurrentAnimToEnd_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x600586C")]
		[Address(RVA = "0x18D582C", Offset = "0x18D582C", VA = "0x18D582C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600586F")]
		[Address(RVA = "0x18D5A60", Offset = "0x18D5A60", VA = "0x18D5A60", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005870")]
		[Address(RVA = "0x18D5A74", Offset = "0x18D5A74", VA = "0x18D5A74", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000DA3")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x842380", Offset = "0x842380")]
	private sealed class _003CWaitForCurrentAnimToEnd_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004468")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal Animator animator;

		[Token(Token = "0x4004469")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal string currentStateName;

		[Token(Token = "0x400446A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal int layerIndex;

		[Token(Token = "0x400446B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x400446C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x400446D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000D3D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005873")]
			[Address(RVA = "0x18D5BB8", Offset = "0x18D5BB8", VA = "0x18D5BB8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D3E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005874")]
			[Address(RVA = "0x18D5BC0", Offset = "0x18D5BC0", VA = "0x18D5BC0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005871")]
		[Address(RVA = "0x18D3A58", Offset = "0x18D3A58", VA = "0x18D3A58")]
		[DebuggerHidden]
		public _003CWaitForCurrentAnimToEnd_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6005872")]
		[Address(RVA = "0x18D5AD8", Offset = "0x18D5AD8", VA = "0x18D5AD8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005875")]
		[Address(RVA = "0x18D5BC8", Offset = "0x18D5BC8", VA = "0x18D5BC8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005876")]
		[Address(RVA = "0x18D5BDC", Offset = "0x18D5BDC", VA = "0x18D5BDC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000DA4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8423E0", Offset = "0x8423E0")]
	private sealed class _003CWaitForCurrentAnimToEnd_003Ec__Iterator4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400446E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal Animator animator;

		[Token(Token = "0x400446F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal int layerIndex;

		[Token(Token = "0x4004470")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4004471")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4004472")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000D3F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005879")]
			[Address(RVA = "0x18D5D78", Offset = "0x18D5D78", VA = "0x18D5D78", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D40")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600587A")]
			[Address(RVA = "0x18D5D80", Offset = "0x18D5D80", VA = "0x18D5D80", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005877")]
		[Address(RVA = "0x18D3AEC", Offset = "0x18D3AEC", VA = "0x18D3AEC")]
		[DebuggerHidden]
		public _003CWaitForCurrentAnimToEnd_003Ec__Iterator4()
		{
		}

		[Token(Token = "0x6005878")]
		[Address(RVA = "0x18D5C40", Offset = "0x18D5C40", VA = "0x18D5C40", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600587B")]
		[Address(RVA = "0x18D5D88", Offset = "0x18D5D88", VA = "0x18D5D88", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600587C")]
		[Address(RVA = "0x18D5D9C", Offset = "0x18D5D9C", VA = "0x18D5D9C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000DA5")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x842440", Offset = "0x842440")]
	private sealed class _003CWaitForCurrentAnimToEndOrConditionToBeMet_003Ec__Iterator5 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004473")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal Animator animator;

		[Token(Token = "0x4004474")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal string currentStateName;

		[Token(Token = "0x4004475")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal int layerIndex;

		[Token(Token = "0x4004476")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal Func<bool> conditionFunc;

		[Token(Token = "0x4004477")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4004478")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4004479")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000D41")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600587F")]
			[Address(RVA = "0x18D5EE0", Offset = "0x18D5EE0", VA = "0x18D5EE0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D42")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005880")]
			[Address(RVA = "0x18D5EE8", Offset = "0x18D5EE8", VA = "0x18D5EE8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600587D")]
		[Address(RVA = "0x18D3BAC", Offset = "0x18D3BAC", VA = "0x18D3BAC")]
		[DebuggerHidden]
		public _003CWaitForCurrentAnimToEndOrConditionToBeMet_003Ec__Iterator5()
		{
		}

		[Token(Token = "0x600587E")]
		[Address(RVA = "0x18D5E00", Offset = "0x18D5E00", VA = "0x18D5E00", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005881")]
		[Address(RVA = "0x18D5EF0", Offset = "0x18D5EF0", VA = "0x18D5EF0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005882")]
		[Address(RVA = "0x18D5F04", Offset = "0x18D5F04", VA = "0x18D5F04", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000DA6")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8424A0", Offset = "0x8424A0")]
	private sealed class _003CWaitForCurrentAnimLength_003Ec__Iterator6 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400447A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal Animator animator;

		[Token(Token = "0x400447B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal int layerIndex;

		[Token(Token = "0x400447C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x400447D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x400447E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000D43")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005885")]
			[Address(RVA = "0x18D57A4", Offset = "0x18D57A4", VA = "0x18D57A4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D44")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005886")]
			[Address(RVA = "0x18D57AC", Offset = "0x18D57AC", VA = "0x18D57AC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005883")]
		[Address(RVA = "0x18D3C40", Offset = "0x18D3C40", VA = "0x18D3C40")]
		[DebuggerHidden]
		public _003CWaitForCurrentAnimLength_003Ec__Iterator6()
		{
		}

		[Token(Token = "0x6005884")]
		[Address(RVA = "0x18D55CC", Offset = "0x18D55CC", VA = "0x18D55CC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005887")]
		[Address(RVA = "0x18D57B4", Offset = "0x18D57B4", VA = "0x18D57B4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005888")]
		[Address(RVA = "0x18D57C8", Offset = "0x18D57C8", VA = "0x18D57C8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000DA7")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x842500", Offset = "0x842500")]
	private sealed class _003CSetTriggerAndWait_003Ec__Iterator7 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400447F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal Animator animator;

		[Token(Token = "0x4004480")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal string trigger;

		[Token(Token = "0x4004481")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4004482")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4004483")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000D45")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600588B")]
			[Address(RVA = "0x18D5158", Offset = "0x18D5158", VA = "0x18D5158", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D46")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600588C")]
			[Address(RVA = "0x18D5160", Offset = "0x18D5160", VA = "0x18D5160", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005889")]
		[Address(RVA = "0x18D3CD4", Offset = "0x18D3CD4", VA = "0x18D3CD4")]
		[DebuggerHidden]
		public _003CSetTriggerAndWait_003Ec__Iterator7()
		{
		}

		[Token(Token = "0x600588A")]
		[Address(RVA = "0x18D4F4C", Offset = "0x18D4F4C", VA = "0x18D4F4C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600588D")]
		[Address(RVA = "0x18D5168", Offset = "0x18D5168", VA = "0x18D5168", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600588E")]
		[Address(RVA = "0x18D517C", Offset = "0x18D517C", VA = "0x18D517C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000DA8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x842560", Offset = "0x842560")]
	private sealed class _003CWaitToBeInitialized_003Ec__Iterator8 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004484")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal Animator animator;

		[Token(Token = "0x4004485")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4004486")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4004487")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000D47")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005891")]
			[Address(RVA = "0x18D5FE4", Offset = "0x18D5FE4", VA = "0x18D5FE4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D48")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005892")]
			[Address(RVA = "0x18D5FEC", Offset = "0x18D5FEC", VA = "0x18D5FEC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600588F")]
		[Address(RVA = "0x18D3E60", Offset = "0x18D3E60", VA = "0x18D3E60")]
		[DebuggerHidden]
		public _003CWaitToBeInitialized_003Ec__Iterator8()
		{
		}

		[Token(Token = "0x6005890")]
		[Address(RVA = "0x18D5F68", Offset = "0x18D5F68", VA = "0x18D5F68", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005893")]
		[Address(RVA = "0x18D5FF4", Offset = "0x18D5FF4", VA = "0x18D5FF4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005894")]
		[Address(RVA = "0x18D6008", Offset = "0x18D6008", VA = "0x18D6008", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001DEA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private static Dictionary<string, int> _cachedHash;

	[Token(Token = "0x6001E9A")]
	[Address(RVA = "0x18D3348", Offset = "0x18D3348", VA = "0x18D3348")]
	public static bool HasParameter(this Animator animator, string parameterName)
	{
		return default;
	}

	[Token(Token = "0x6001E9B")]
	[Address(RVA = "0x18D3520", Offset = "0x18D3520", VA = "0x18D3520")]
	public static bool HasParameter(this Animator animator, int parameterNameHash)
	{
		return default;
	}

	[Token(Token = "0x6001E9C")]
	[Address(RVA = "0x18D36F4", Offset = "0x18D36F4", VA = "0x18D36F4")]
	public static bool HasParameter(this Animator animator, string parameterName, AnimatorControllerParameterType type)
	{
		return default;
	}

	[Token(Token = "0x6001E9D")]
	[Address(RVA = "0x18D1F40", Offset = "0x18D1F40", VA = "0x18D1F40")]
	[DebuggerHidden]
	public static IEnumerator WaitForAnimEnd(this Animator animator, int endStateHash, int layerIndex = 0)
	{
		return null;
	}

	[Token(Token = "0x6001E9E")]
	[Address(RVA = "0x18D3854", Offset = "0x18D3854", VA = "0x18D3854")]
	[DebuggerHidden]
	public static IEnumerator WaitForAnimEnd(this Animator animator, string endState, int layerIndex = 0)
	{
		return null;
	}

	[Token(Token = "0x6001E9F")]
	[Address(RVA = "0x18D38F8", Offset = "0x18D38F8", VA = "0x18D38F8")]
	[DebuggerHidden]
	public static IEnumerator WaitForCurrentAnimToEnd(this Animator animator, int currentStateHash, int layerIndex, [Optional] Func<bool> conditionFunc)
	{
		return null;
	}

	[Token(Token = "0x6001EA0")]
	[Address(RVA = "0x18D39BC", Offset = "0x18D39BC", VA = "0x18D39BC")]
	[DebuggerHidden]
	public static IEnumerator WaitForCurrentAnimToEnd(this Animator animator, string currentStateName, int layerIndex = 0)
	{
		return null;
	}

	[Token(Token = "0x6001EA1")]
	[Address(RVA = "0x18D3A60", Offset = "0x18D3A60", VA = "0x18D3A60")]
	[DebuggerHidden]
	public static IEnumerator WaitForCurrentAnimToEnd(this Animator animator, int layerIndex)
	{
		return null;
	}

	[Token(Token = "0x6001EA2")]
	[Address(RVA = "0x18D3AF4", Offset = "0x18D3AF4", VA = "0x18D3AF4")]
	[DebuggerHidden]
	public static IEnumerator WaitForCurrentAnimToEndOrConditionToBeMet(this Animator animator, string currentStateName, [Optional][DefaultParameterValue(0)] int layerIndex, [Optional] Func<bool> conditionFunc)
	{
		return null;
	}

	[Token(Token = "0x6001EA3")]
	[Address(RVA = "0x18D3BB4", Offset = "0x18D3BB4", VA = "0x18D3BB4")]
	[DebuggerHidden]
	public static IEnumerator WaitForCurrentAnimLength(this Animator animator, int layerIndex)
	{
		return null;
	}

	[Token(Token = "0x6001EA4")]
	[Address(RVA = "0x18D3C48", Offset = "0x18D3C48", VA = "0x18D3C48")]
	[DebuggerHidden]
	public static IEnumerator SetTriggerAndWait(this Animator animator, string trigger)
	{
		return null;
	}

	[Token(Token = "0x6001EA5")]
	[Address(RVA = "0x18D3CDC", Offset = "0x18D3CDC", VA = "0x18D3CDC")]
	public static bool IsInState(this Animator animator, string currentStateName)
	{
		return default;
	}

	[Token(Token = "0x6001EA6")]
	[Address(RVA = "0x18D3614", Offset = "0x18D3614", VA = "0x18D3614")]
	public static bool CanPlay(this Animator animator)
	{
		return default;
	}

	[Token(Token = "0x6001EA7")]
	[Address(RVA = "0x18D3DF4", Offset = "0x18D3DF4", VA = "0x18D3DF4")]
	[DebuggerHidden]
	public static IEnumerator WaitToBeInitialized(this Animator animator)
	{
		return null;
	}

	[Token(Token = "0x6001EA8")]
	[Address(RVA = "0x18D3E68", Offset = "0x18D3E68", VA = "0x18D3E68")]
	public static void PlaySafe(this Animator animator, string state)
	{
	}

	[Token(Token = "0x6001EA9")]
	[Address(RVA = "0x18D3FE4", Offset = "0x18D3FE4", VA = "0x18D3FE4")]
	public static void PlaySafe(this Animator animator, string state, int layer)
	{
	}

	[Token(Token = "0x6001EAA")]
	[Address(RVA = "0x18D4070", Offset = "0x18D4070", VA = "0x18D4070")]
	public static void PlaySafe(this Animator animator, int hashState, int layer)
	{
	}

	[Token(Token = "0x6001EAB")]
	[Address(RVA = "0x18D40F4", Offset = "0x18D40F4", VA = "0x18D40F4")]
	public static void PlaySafe(this Animator animator, int hashState)
	{
	}

	[Token(Token = "0x6001EAC")]
	[Address(RVA = "0x18D4174", Offset = "0x18D4174", VA = "0x18D4174")]
	public static void PlaySafe(this Animator animator, string state, int layer, float frameRate)
	{
	}

	[Token(Token = "0x6001EAD")]
	[Address(RVA = "0x18D3EF0", Offset = "0x18D3EF0", VA = "0x18D3EF0")]
	private static void PlaySafeInner(this Animator animator, int stateHash, int layer, float frameRate, string debugState)
	{
	}

	[Token(Token = "0x6001EAE")]
	[Address(RVA = "0x18D30E4", Offset = "0x18D30E4", VA = "0x18D30E4")]
	public static void SetTriggerSafe(this Animator animator, string trigger)
	{
	}

	[Token(Token = "0x6001EAF")]
	[Address(RVA = "0x18D0E44", Offset = "0x18D0E44", VA = "0x18D0E44")]
	public static void SetTriggerSafe(this Animator animator, int triggerHash)
	{
	}

	[Token(Token = "0x6001EB0")]
	[Address(RVA = "0x18D42A8", Offset = "0x18D42A8", VA = "0x18D42A8")]
	public static void ResetTriggerSafe(this Animator animator, string trigger)
	{
	}

	[Token(Token = "0x6001EB1")]
	[Address(RVA = "0x18D43C8", Offset = "0x18D43C8", VA = "0x18D43C8")]
	public static void ResetTriggerSafe(this Animator animator, int triggerHash)
	{
	}

	[Token(Token = "0x6001EB2")]
	[Address(RVA = "0x18D4208", Offset = "0x18D4208", VA = "0x18D4208")]
	private static void SetTriggerSafeInner(this Animator animator, int triggerHash, string debugHash)
	{
	}

	[Token(Token = "0x6001EB3")]
	[Address(RVA = "0x18D4328", Offset = "0x18D4328", VA = "0x18D4328")]
	private static void ResetTriggerSafeInner(this Animator animator, int triggerHash, string debugHash)
	{
	}

	[Token(Token = "0x6001EB4")]
	[Address(RVA = "0x18D3248", Offset = "0x18D3248", VA = "0x18D3248")]
	public static void SetBoolSafe(this Animator animator, string trigger, bool val)
	{
	}

	[Token(Token = "0x6001EB5")]
	[Address(RVA = "0x18D4608", Offset = "0x18D4608", VA = "0x18D4608")]
	public static void SetBoolSafe(this Animator animator, int triggerHash, bool val)
	{
	}

	[Token(Token = "0x6001EB6")]
	[Address(RVA = "0x18D4684", Offset = "0x18D4684", VA = "0x18D4684")]
	public static bool GetBoolSafe(this Animator animator, string trigger)
	{
		return default;
	}

	[Token(Token = "0x6001EB7")]
	[Address(RVA = "0x18D47A4", Offset = "0x18D47A4", VA = "0x18D47A4")]
	public static bool GetBoolSafe(this Animator animator, int triggerHash)
	{
		return default;
	}

	[Token(Token = "0x6001EB8")]
	[Address(RVA = "0x18D4560", Offset = "0x18D4560", VA = "0x18D4560")]
	private static void SetBoolSafeInner(this Animator animator, int triggerHash, bool val, string debugHash)
	{
	}

	[Token(Token = "0x6001EB9")]
	[Address(RVA = "0x18D4700", Offset = "0x18D4700", VA = "0x18D4700")]
	private static bool GetBoolSafeInner(this Animator animator, int triggerHash, string debugHash)
	{
		return default;
	}

	[Token(Token = "0x6001EBA")]
	[Address(RVA = "0x18D4818", Offset = "0x18D4818", VA = "0x18D4818")]
	public static void SetFloatSafe(this Animator animator, string trigger, float val)
	{
	}

	[Token(Token = "0x6001EBB")]
	[Address(RVA = "0x18D4958", Offset = "0x18D4958", VA = "0x18D4958")]
	public static void SetFloatSafe(this Animator animator, int triggerHash, float val)
	{
	}

	[Token(Token = "0x6001EBC")]
	[Address(RVA = "0x18D49DC", Offset = "0x18D49DC", VA = "0x18D49DC")]
	public static float GetFloatSafe(this Animator animator, string trigger)
	{
		return default;
	}

	[Token(Token = "0x6001EBD")]
	[Address(RVA = "0x18D4AFC", Offset = "0x18D4AFC", VA = "0x18D4AFC")]
	public static float GetFloatSafe(this Animator animator, int triggerHash)
	{
		return default;
	}

	[Token(Token = "0x6001EBE")]
	[Address(RVA = "0x18D4A58", Offset = "0x18D4A58", VA = "0x18D4A58")]
	private static float GetFloatSafeInner(this Animator animator, int triggerHash, string debugHash)
	{
		return default;
	}

	[Token(Token = "0x6001EBF")]
	[Address(RVA = "0x18D48A4", Offset = "0x18D48A4", VA = "0x18D48A4")]
	private static void SetFloatSafeInner(this Animator animator, int triggerHash, float val, string debugHash)
	{
	}

	[Token(Token = "0x6001EC0")]
	[Address(RVA = "0x18D4B70", Offset = "0x18D4B70", VA = "0x18D4B70")]
	public static void SetIntegerSafe(this Animator animator, string trigger, int val)
	{
	}

	[Token(Token = "0x6001EC1")]
	[Address(RVA = "0x18D4C9C", Offset = "0x18D4C9C", VA = "0x18D4C9C")]
	public static void SetIntegerSafe(this Animator animator, int triggerHash, int val)
	{
	}

	[Token(Token = "0x6001EC2")]
	[Address(RVA = "0x18D4D18", Offset = "0x18D4D18", VA = "0x18D4D18")]
	public static int GetIntegerSafe(this Animator animator, string trigger)
	{
		return default;
	}

	[Token(Token = "0x6001EC3")]
	[Address(RVA = "0x18D4E38", Offset = "0x18D4E38", VA = "0x18D4E38")]
	public static int GetIntegerSafe(this Animator animator, int triggerHash)
	{
		return default;
	}

	[Token(Token = "0x6001EC4")]
	[Address(RVA = "0x18D4D94", Offset = "0x18D4D94", VA = "0x18D4D94")]
	private static int GetIntegerSafeInner(this Animator animator, int triggerHash, string debugHash)
	{
		return default;
	}

	[Token(Token = "0x6001EC5")]
	[Address(RVA = "0x18D4BF4", Offset = "0x18D4BF4", VA = "0x18D4BF4")]
	private static void SetIntegerSafeInner(this Animator animator, int triggerHash, int val, string debugHash)
	{
	}

	[Token(Token = "0x6001EC6")]
	[Address(RVA = "0x18D33C4", Offset = "0x18D33C4", VA = "0x18D33C4")]
	private static int GetHash(string toHash)
	{
		return default;
	}

	[Token(Token = "0x6001EC7")]
	[Address(RVA = "0x18D4EAC", Offset = "0x18D4EAC", VA = "0x18D4EAC")]
	private static string GetReverseDebugHash(int hash)
	{
		return null;
	}

	[Token(Token = "0x6001EC8")]
	[Address(RVA = "0x18D4440", Offset = "0x18D4440", VA = "0x18D4440")]
	private static bool ValidateParameter(Animator animator, int triggerHash, string debugHash)
	{
		return default;
	}
}
