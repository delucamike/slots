using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;

namespace Bhvr;

[Token(Token = "0x2000752")]
public class ManagersManager : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000787")]
	public class AsynchronousData
	{
		[Token(Token = "0x400276F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		[AttributeAttribute(Name = "ListAttribute", RVA = "0x847F60", Offset = "0x847F60")]
		[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x847F60", Offset = "0x847F60")]
		public List<SoftReference> Managers;

		[Token(Token = "0x6002AB2")]
		[Address(RVA = "0x1924810", Offset = "0x1924810", VA = "0x1924810")]
		public AsynchronousData()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20007B5")]
	public class SynchronousData
	{
		[Token(Token = "0x4002822")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		[AttributeAttribute(Name = "ListAttribute", RVA = "0x847FFC", Offset = "0x847FFC")]
		public List<MonoBehaviour> Managers;

		[Token(Token = "0x6002C45")]
		[Address(RVA = "0x1924880", Offset = "0x1924880", VA = "0x1924880")]
		public SynchronousData()
		{
		}
	}

	[Token(Token = "0x20007B6")]
	public class LoadingMutex
	{
		[Token(Token = "0x4002823")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		private static LoadingMutex _curInstance;

		[Token(Token = "0x4002824")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private int _currentSimultaneousDownload;

		[Token(Token = "0x4002825")]
		private const int _simultaneousDownloadLimit = 50;

		[Token(Token = "0x17000491")]
		public static LoadingMutex Instance
		{
			[Token(Token = "0x6002C47")]
			[Address(RVA = "0x1924CB4", Offset = "0x1924CB4", VA = "0x1924CB4")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6002C46")]
		[Address(RVA = "0x1925804", Offset = "0x1925804", VA = "0x1925804")]
		public LoadingMutex()
		{
		}

		[Token(Token = "0x6002C48")]
		[Address(RVA = "0x1924D34", Offset = "0x1924D34", VA = "0x1924D34")]
		public void Init()
		{
		}

		[Token(Token = "0x6002C49")]
		[Address(RVA = "0x192580C", Offset = "0x192580C", VA = "0x192580C")]
		public void StartDownload()
		{
		}

		[Token(Token = "0x6002C4A")]
		[Address(RVA = "0x192582C", Offset = "0x192582C", VA = "0x192582C")]
		public void StopDownload()
		{
		}

		[Token(Token = "0x6002C4B")]
		[Address(RVA = "0x192581C", Offset = "0x192581C", VA = "0x192581C")]
		public bool CanDownload()
		{
			return default;
		}

		[Token(Token = "0x6002C4C")]
		[Address(RVA = "0x1924E98", Offset = "0x1924E98", VA = "0x1924E98")]
		public void Destroy()
		{
		}
	}

	[Token(Token = "0x2000DF2")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x848010", Offset = "0x848010")]
	private sealed class _003CInitAsyncGameSpecific_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004574")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal object _0024current;

		[Token(Token = "0x4004575")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal bool _0024disposing;

		[Token(Token = "0x4004576")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
		internal int _0024PC;

		[Token(Token = "0x17000D7F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60059A1")]
			[Address(RVA = "0x19251C8", Offset = "0x19251C8", VA = "0x19251C8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D80")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60059A2")]
			[Address(RVA = "0x19251D0", Offset = "0x19251D0", VA = "0x19251D0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600599F")]
		[Address(RVA = "0x192494C", Offset = "0x192494C", VA = "0x192494C")]
		[DebuggerHidden]
		public _003CInitAsyncGameSpecific_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60059A0")]
		[Address(RVA = "0x1925168", Offset = "0x1925168", VA = "0x1925168", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60059A3")]
		[Address(RVA = "0x19251D8", Offset = "0x19251D8", VA = "0x19251D8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60059A4")]
		[Address(RVA = "0x19251EC", Offset = "0x19251EC", VA = "0x19251EC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000DF3")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x848070", Offset = "0x848070")]
	private sealed class _003CInitAsync_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004577")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal ManagersManager _0024this;

		[Token(Token = "0x4004578")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4004579")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x400457A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000D81")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60059A7")]
			[Address(RVA = "0x19250E0", Offset = "0x19250E0", VA = "0x19250E0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D82")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60059A8")]
			[Address(RVA = "0x19250E8", Offset = "0x19250E8", VA = "0x19250E8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60059A5")]
		[Address(RVA = "0x19249F4", Offset = "0x19249F4", VA = "0x19249F4")]
		[DebuggerHidden]
		public _003CInitAsync_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60059A6")]
		[Address(RVA = "0x1924FF4", Offset = "0x1924FF4", VA = "0x1924FF4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60059A9")]
		[Address(RVA = "0x19250F0", Offset = "0x19250F0", VA = "0x19250F0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60059AA")]
		[Address(RVA = "0x1925104", Offset = "0x1925104", VA = "0x1925104", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000DF4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8480D0", Offset = "0x8480D0")]
	private sealed class _003CInstantiateManagers_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400457B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal int _003Ci_003E__1;

		[Token(Token = "0x400457C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
		internal int _003Cicount_003E__1;

		[Token(Token = "0x400457D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal MonoBehaviour _003Cmanager_003E__2;

		[Token(Token = "0x400457E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal Action<MonoBehaviour> preInstantiateCallback;

		[Token(Token = "0x400457F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal GameObject _003CnewObject_003E__2;

		[Token(Token = "0x4004580")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal Action<MonoBehaviour> postInstantiateCallback;

		[Token(Token = "0x4004581")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		internal ManagersManager _0024this;

		[Token(Token = "0x4004582")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x4004583")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x4004584")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x17000D83")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60059AD")]
			[Address(RVA = "0x192577C", Offset = "0x192577C", VA = "0x192577C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D84")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60059AE")]
			[Address(RVA = "0x1925784", Offset = "0x1925784", VA = "0x1925784", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60059AB")]
		[Address(RVA = "0x1924DDC", Offset = "0x1924DDC", VA = "0x1924DDC")]
		[DebuggerHidden]
		public _003CInstantiateManagers_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x60059AC")]
		[Address(RVA = "0x1925250", Offset = "0x1925250", VA = "0x1925250", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60059AF")]
		[Address(RVA = "0x192578C", Offset = "0x192578C", VA = "0x192578C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60059B0")]
		[Address(RVA = "0x19257A0", Offset = "0x19257A0", VA = "0x19257A0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40026BB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "VisibilityAttribute", RVA = "0x847DE0", Offset = "0x847DE0")]
	public AsynchronousData AsynchronousManagers;

	[Token(Token = "0x40026BC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	public static HashSet<Type> sInstantiatingManager;

	[Token(Token = "0x40026BD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	public static ManagersManager sManagersManager;

	[Token(Token = "0x40026BE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	public bool AsyncLoading;

	[Token(Token = "0x40026BF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "VisibilityAttribute", RVA = "0x847E2C", Offset = "0x847E2C")]
	public SynchronousData SynchronousManagers;

	[Token(Token = "0x40026C0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	private List<MonoBehaviour> _managers;

	[Token(Token = "0x40026C3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	public List<GameObject> _forResourceManager;

	[Token(Token = "0x40026C4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	public List<ScriptableObject> _forResourceManagerAsset;

	[Token(Token = "0x17000408")]
	[field: Token(Token = "0x40026C1")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x847E78", Offset = "0x847E78")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x847E78", Offset = "0x847E78")]
	public bool AreManagersLoaded
	{
		[Token(Token = "0x6002974")]
		[Address(RVA = "0x1924A00", Offset = "0x1924A00", VA = "0x1924A00")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x847F10", Offset = "0x847F10")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002975")]
		[Address(RVA = "0x1924A08", Offset = "0x1924A08", VA = "0x1924A08")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x847F20", Offset = "0x847F20")]
		private set
		{
		}
	}

	[Token(Token = "0x17000409")]
	[field: Token(Token = "0x40026C2")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x39")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x847EB4", Offset = "0x847EB4")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x847EB4", Offset = "0x847EB4")]
	public bool AreManagersInstantiated
	{
		[Token(Token = "0x6002976")]
		[Address(RVA = "0x192032C", Offset = "0x192032C", VA = "0x192032C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x847F30", Offset = "0x847F30")]
		get
		{
			return default;
		}
		[Token(Token = "0x6002977")]
		[Address(RVA = "0x1924A14", Offset = "0x1924A14", VA = "0x1924A14")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x847F40", Offset = "0x847F40")]
		private set
		{
		}
	}

	[Token(Token = "0x1700040A")]
	public static bool Exists
	{
		[Token(Token = "0x6002978")]
		[Address(RVA = "0x1924A20", Offset = "0x1924A20", VA = "0x1924A20")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x600296F")]
	[Address(RVA = "0x1924718", Offset = "0x1924718", VA = "0x1924718")]
	public ManagersManager()
	{
	}

	[Token(Token = "0x6002970")]
	[Address(RVA = "0x19248F0", Offset = "0x19248F0", VA = "0x19248F0")]
	[DebuggerHidden]
	private IEnumerator InitAsyncGameSpecific()
	{
		return null;
	}

	[Token(Token = "0x6002971")]
	[Address(RVA = "0x1924954", Offset = "0x1924954", VA = "0x1924954")]
	private void LoadAsync()
	{
	}

	[Token(Token = "0x6002972")]
	[Address(RVA = "0x1924988", Offset = "0x1924988", VA = "0x1924988")]
	[DebuggerHidden]
	private IEnumerator InitAsync()
	{
		return null;
	}

	[Token(Token = "0x6002973")]
	[Address(RVA = "0x19249FC", Offset = "0x19249FC", VA = "0x19249FC")]
	public void EditorLoad()
	{
	}

	[Token(Token = "0x6002979")]
	[Address(RVA = "0x1924AB8", Offset = "0x1924AB8", VA = "0x1924AB8")]
	private void Awake()
	{
	}

	[Token(Token = "0x600297A")]
	[Address(RVA = "0x1924D3C", Offset = "0x1924D3C", VA = "0x1924D3C")]
	[DebuggerHidden]
	public IEnumerator InstantiateManagers([Optional] Action<MonoBehaviour> preInstantiateCallback, [Optional] Action<MonoBehaviour> postInstantiateCallback)
	{
		return null;
	}

	[Token(Token = "0x600297B")]
	[Address(RVA = "0x1924DE4", Offset = "0x1924DE4", VA = "0x1924DE4")]
	protected void OnDestroy()
	{
	}

	[Token(Token = "0x600297C")]
	[Address(RVA = "0x1924EF0", Offset = "0x1924EF0", VA = "0x1924EF0")]
	public void Destroy()
	{
	}
}
