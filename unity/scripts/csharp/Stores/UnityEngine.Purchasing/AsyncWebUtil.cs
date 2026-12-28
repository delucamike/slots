using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000055")]
[AttributeAttribute(Name = "AddComponentMenu", RVA = "0x811000", Offset = "0x811000")]
internal class AsyncWebUtil : MonoBehaviour, IAsyncWebUtil
{
	[Token(Token = "0x2000056")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x811038", Offset = "0x811038")]
	private sealed class _003CDoInvoke_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40000E6")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40000E7")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40000E8")]
		[FieldOffset(Offset = "0x20")]
		public Action a;

		[Token(Token = "0x40000E9")]
		[FieldOffset(Offset = "0x28")]
		public int delayInSeconds;

		[Token(Token = "0x40000EA")]
		[FieldOffset(Offset = "0x30")]
		public AsyncWebUtil _003C_003E4__this;

		[Token(Token = "0x17000017")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x600012B")]
			[Address(RVA = "0x199AB6C", Offset = "0x199AB6C", VA = "0x199AB6C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000018")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600012D")]
			[Address(RVA = "0x199ABD8", Offset = "0x199ABD8", VA = "0x199ABD8", Slot = "5")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000128")]
		[Address(RVA = "0x199AA4C", Offset = "0x199AA4C", VA = "0x199AA4C")]
		[DebuggerHidden]
		public _003CDoInvoke_003Ed__2(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000129")]
		[Address(RVA = "0x199AAAC", Offset = "0x199AAAC", VA = "0x199AAAC", Slot = "8")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x600012A")]
		[Address(RVA = "0x199AAB0", Offset = "0x199AAB0", VA = "0x199AAB0", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600012C")]
		[Address(RVA = "0x199AB74", Offset = "0x199AB74", VA = "0x199AB74", Slot = "7")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x2000057")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x811098", Offset = "0x811098")]
	private sealed class _003CProcess_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40000EB")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40000EC")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40000ED")]
		[FieldOffset(Offset = "0x20")]
		public WWW request;

		[Token(Token = "0x40000EE")]
		[FieldOffset(Offset = "0x28")]
		public Action<string> responseHandler;

		[Token(Token = "0x40000EF")]
		[FieldOffset(Offset = "0x30")]
		public Action<string> errorHandler;

		[Token(Token = "0x40000F0")]
		[FieldOffset(Offset = "0x38")]
		public AsyncWebUtil _003C_003E4__this;

		[Token(Token = "0x17000019")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000131")]
			[Address(RVA = "0x199AD2C", Offset = "0x199AD2C", VA = "0x199AD2C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700001A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000133")]
			[Address(RVA = "0x199AD98", Offset = "0x199AD98", VA = "0x199AD98", Slot = "5")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600012E")]
		[Address(RVA = "0x199AA78", Offset = "0x199AA78", VA = "0x199AA78")]
		[DebuggerHidden]
		public _003CProcess_003Ed__3(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x600012F")]
		[Address(RVA = "0x199ABE0", Offset = "0x199ABE0", VA = "0x199ABE0", Slot = "8")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000130")]
		[Address(RVA = "0x199ABE4", Offset = "0x199ABE4", VA = "0x199ABE4", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000132")]
		[Address(RVA = "0x199AD34", Offset = "0x199AD34", VA = "0x199AD34", Slot = "7")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x6000123")]
	[Address(RVA = "0x199A824", Offset = "0x199A824", VA = "0x199A824", Slot = "4")]
	public void Get(string url, Action<string> responseHandler, Action<string> errorHandler)
	{
	}

	[Token(Token = "0x6000124")]
	[Address(RVA = "0x199A97C", Offset = "0x199A97C", VA = "0x199A97C", Slot = "5")]
	public void Schedule(Action a, int delayInSeconds)
	{
	}

	[Token(Token = "0x6000125")]
	[Address(RVA = "0x199A9A8", Offset = "0x199A9A8", VA = "0x199A9A8")]
	private IEnumerator DoInvoke(Action a, int delayInSeconds)
	{
		return null;
	}

	[Token(Token = "0x6000126")]
	[Address(RVA = "0x199A8C0", Offset = "0x199A8C0", VA = "0x199A8C0")]
	private IEnumerator Process(WWW request, Action<string> responseHandler, Action<string> errorHandler)
	{
		return null;
	}

	[Token(Token = "0x6000127")]
	[Address(RVA = "0x199AAA4", Offset = "0x199AAA4", VA = "0x199AAA4")]
	public AsyncWebUtil()
	{
	}
}
