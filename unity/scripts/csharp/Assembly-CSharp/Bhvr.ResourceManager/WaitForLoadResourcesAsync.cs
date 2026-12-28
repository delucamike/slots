using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace Bhvr.ResourceManager;

[Token(Token = "0x200076E")]
internal abstract class WaitForLoadResourcesAsync<T, U> : ResourcesDatabase.WaitForLoadResourcesAsync where T : ResourcesAsyncRequest<U> where U : Resources<U>
{
	[Token(Token = "0x2000E03")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849488", Offset = "0x849488")]
	private sealed class _003CWaitForAllResourcesPackagesLoaded_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004615")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		internal float _003Cduration_003E__0;

		[Token(Token = "0x4004616")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		internal HashSet<ResourceAccess> _003CresourceAccesses_003E__0;

		[Token(Token = "0x4004617")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		internal IEnumerator[] _003CallRoutines_003E__0;

		[Token(Token = "0x4004618")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		internal ResourceAccess[] _003CresourceAccessesArray_003E__0;

		[Token(Token = "0x4004619")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		internal WaitForLoadResourcesAsync<T, U> _0024this;

		[Token(Token = "0x400461A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		internal object _0024current;

		[Token(Token = "0x400461B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		internal bool _0024disposing;

		[Token(Token = "0x400461C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		internal int _0024PC;

		[Token(Token = "0x17000DA1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005A07")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DA2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005A08")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005A05")]
		[DebuggerHidden]
		public _003CWaitForAllResourcesPackagesLoaded_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005A06")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005A09")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005A0A")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4002742")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	public T Result;

	[Token(Token = "0x4002743")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private ResourcesDefinition _definition;

	[Token(Token = "0x4002744")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private SimpleRoutine _routine;

	[Token(Token = "0x17000446")]
	protected override bool MustFinish
	{
		[Token(Token = "0x6002A44")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6002A3F")]
	public WaitForLoadResourcesAsync(ResourcesDefinition definition, [Optional] T asyncResult)
	{
	}

	[Token(Token = "0x6002A40")]
	protected override void OnStarted()
	{
	}

	[Token(Token = "0x6002A41")]
	[DebuggerHidden]
	private IEnumerator WaitForAllResourcesPackagesLoaded()
	{
		return null;
	}

	[Token(Token = "0x6002A42")]
	protected override void OnFinished()
	{
	}

	[Token(Token = "0x6002A43")]
	protected override void OnCanceled()
	{
	}
}
