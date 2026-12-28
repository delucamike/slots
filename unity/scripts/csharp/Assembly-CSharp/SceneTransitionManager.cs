using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Bhvr;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200019F")]
public class SceneTransitionManager : ManagerSingleton<SceneTransitionManager>
{
	[Token(Token = "0x2000AEC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820DEC", Offset = "0x820DEC")]
	private sealed class _003CLoadSceneAsync_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003622")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal int _003CnormalUploadTimeSlice_003E__0;

		[Token(Token = "0x4003623")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal IEnumerator preLoadTask;

		[Token(Token = "0x4003624")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal string sceneId;

		[Token(Token = "0x4003625")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal SoftReference _003CsceneSoftRef_003E__1;

		[Token(Token = "0x4003626")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal SoftReference.ResourceAsyncRequest _003Crequest_003E__0;

		[Token(Token = "0x4003627")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		internal SceneAssetReference _003CsceneRef_003E__0;

		[Token(Token = "0x4003628")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		internal AsyncOperation _003CsceneLoadAsyncOp_003E__0;

		[Token(Token = "0x4003629")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		internal SceneTransitionManager _0024this;

		[Token(Token = "0x400362A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		internal object _0024current;

		[Token(Token = "0x400362B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		internal bool _0024disposing;

		[Token(Token = "0x400362C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
		internal int _0024PC;

		[Token(Token = "0x17000979")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004B23")]
			[Address(RVA = "0x967208", Offset = "0x967208", VA = "0x967208", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700097A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004B24")]
			[Address(RVA = "0x967210", Offset = "0x967210", VA = "0x967210", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004B21")]
		[Address(RVA = "0x966290", Offset = "0x966290", VA = "0x966290")]
		[DebuggerHidden]
		public _003CLoadSceneAsync_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004B22")]
		[Address(RVA = "0x966AE8", Offset = "0x966AE8", VA = "0x966AE8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004B25")]
		[Address(RVA = "0x967218", Offset = "0x967218", VA = "0x967218", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004B26")]
		[Address(RVA = "0x96722C", Offset = "0x96722C", VA = "0x96722C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000AED")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820E4C", Offset = "0x820E4C")]
	private sealed class _003CUnloadPreviousScene_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400362D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal SceneTransitionManager _0024this;

		[Token(Token = "0x400362E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x400362F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003630")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x1700097B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004B29")]
			[Address(RVA = "0x967FC0", Offset = "0x967FC0", VA = "0x967FC0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700097C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004B2A")]
			[Address(RVA = "0x967FC8", Offset = "0x967FC8", VA = "0x967FC8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004B27")]
		[Address(RVA = "0x966304", Offset = "0x966304", VA = "0x966304")]
		[DebuggerHidden]
		public _003CUnloadPreviousScene_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004B28")]
		[Address(RVA = "0x967DC8", Offset = "0x967DC8", VA = "0x967DC8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004B2B")]
		[Address(RVA = "0x967FD0", Offset = "0x967FD0", VA = "0x967FD0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004B2C")]
		[Address(RVA = "0x967FE4", Offset = "0x967FE4", VA = "0x967FE4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000AEE")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820EAC", Offset = "0x820EAC")]
	private sealed class _003CTransitionToSceneCo_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003631")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal string sceneID;

		[Token(Token = "0x4003632")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal List<SoftReference> _003CsceneReferences_003E__0;

		[Token(Token = "0x4003633")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal AssetsDownloadManager _003CdownloadManager_003E__0;

		[Token(Token = "0x4003634")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal bool _003CisDownloaded_003E__0;

		[Token(Token = "0x4003635")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal Reference<AssetsDownloadManager.VerificationResult> _003Cresult_003E__1;

		[Token(Token = "0x4003636")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		internal bool necessaryDownload;

		[Token(Token = "0x4003637")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		internal SceneTransition transition;

		[Token(Token = "0x4003638")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		internal Action OnStartDownload;

		[Token(Token = "0x4003639")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		internal Action<float> OnDownloadProgress;

		[Token(Token = "0x400363A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		internal Action OnEndDownload;

		[Token(Token = "0x400363B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
		internal Action OnCancelDownload;

		[Token(Token = "0x400363C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
		internal SceneTransitionManager _0024this;

		[Token(Token = "0x400363D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
		internal object _0024current;

		[Token(Token = "0x400363E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
		internal bool _0024disposing;

		[Token(Token = "0x400363F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
		internal int _0024PC;

		[Token(Token = "0x1700097D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004B2F")]
			[Address(RVA = "0x967D40", Offset = "0x967D40", VA = "0x967D40", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700097E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004B30")]
			[Address(RVA = "0x967D48", Offset = "0x967D48", VA = "0x967D48", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004B2D")]
		[Address(RVA = "0x966990", Offset = "0x966990", VA = "0x966990")]
		[DebuggerHidden]
		public _003CTransitionToSceneCo_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004B2E")]
		[Address(RVA = "0x967744", Offset = "0x967744", VA = "0x967744", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004B31")]
		[Address(RVA = "0x967D50", Offset = "0x967D50", VA = "0x967D50", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004B32")]
		[Address(RVA = "0x967D64", Offset = "0x967D64", VA = "0x967D64", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000AEF")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820F0C", Offset = "0x820F0C")]
	private sealed class _003CShowTransition_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000AF0")]
		private sealed class _003CShowTransition_003Ec__AnonStorey4
		{
			[Token(Token = "0x4003646")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal bool transitionInDone;

			[Token(Token = "0x4003647")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			internal _003CShowTransition_003Ec__Iterator3 _003C_003Ef__ref_00243;

			[Token(Token = "0x6004B39")]
			[Address(RVA = "0x9676A8", Offset = "0x9676A8", VA = "0x9676A8")]
			public _003CShowTransition_003Ec__AnonStorey4()
			{
			}

			[Token(Token = "0x6004B3A")]
			[Address(RVA = "0x967738", Offset = "0x967738", VA = "0x967738")]
			internal void _003C_003Em__0()
			{
			}
		}

		[Token(Token = "0x4003640")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal SceneTransition transition;

		[Token(Token = "0x4003641")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal SceneTransitionManager _0024this;

		[Token(Token = "0x4003642")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003643")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003644")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x4003645")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		private _003CShowTransition_003Ec__AnonStorey4 _0024locvar0;

		[Token(Token = "0x1700097F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004B35")]
			[Address(RVA = "0x9676B0", Offset = "0x9676B0", VA = "0x9676B0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000980")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004B36")]
			[Address(RVA = "0x9676B8", Offset = "0x9676B8", VA = "0x9676B8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004B33")]
		[Address(RVA = "0x966AD4", Offset = "0x966AD4", VA = "0x966AD4")]
		[DebuggerHidden]
		public _003CShowTransition_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6004B34")]
		[Address(RVA = "0x967290", Offset = "0x967290", VA = "0x967290", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004B37")]
		[Address(RVA = "0x9676C0", Offset = "0x9676C0", VA = "0x9676C0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004B38")]
		[Address(RVA = "0x9676D4", Offset = "0x9676D4", VA = "0x9676D4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400079F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820BA8", Offset = "0x820BA8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x820BA8", Offset = "0x820BA8")]
	private Action<string> m_OnGoToLobby;

	[Token(Token = "0x40007A0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820BE4", Offset = "0x820BE4")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x820BE4", Offset = "0x820BE4")]
	private Action<string> m_OnGoToSlot;

	[Token(Token = "0x40007A1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820C20", Offset = "0x820C20")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x820C20", Offset = "0x820C20")]
	private Action m_OnTransitionStart;

	[Token(Token = "0x40007A2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820C5C", Offset = "0x820C5C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x820C5C", Offset = "0x820C5C")]
	private Action<string> m_OnLeavingScene;

	[Token(Token = "0x40007A3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820C98", Offset = "0x820C98")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x820C98", Offset = "0x820C98")]
	private Action<string> m_OnInterruptedSceneChange;

	[Token(Token = "0x40007A4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820CD4", Offset = "0x820CD4")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x820CD4", Offset = "0x820CD4")]
	private Action<string> m_OnEnteringScene;

	[Token(Token = "0x40007A5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820D10", Offset = "0x820D10")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x820D10", Offset = "0x820D10")]
	private Action m_OnTransitionFinished;

	[Token(Token = "0x40007A6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	private bool _isInTransition;

	[Token(Token = "0x40007A7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x51")]
	private bool _isInLoading;

	[Token(Token = "0x40007A8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	private SlotDatabase _slotDatabase;

	[Token(Token = "0x40007A9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	public SceneTransition TransitionPrefab;

	[Token(Token = "0x40007AA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
	public SceneTransition TransitionPrefabExpiredApp;

	[Token(Token = "0x40007AB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
	protected SceneTransition _currentTransition;

	[Token(Token = "0x40007AC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
	private LoadProgressionTransition _loadProgressionTransition;

	[Token(Token = "0x40007AD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
	public int TransitionUploadTimeSlice;

	[Token(Token = "0x40007AE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820D4C", Offset = "0x820D4C")]
	private static Action _003C_003Ef__am_0024cache0;

	[Token(Token = "0x40007AF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820D5C", Offset = "0x820D5C")]
	private static Action<string> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x40007B0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820D6C", Offset = "0x820D6C")]
	private static Action _003C_003Ef__am_0024cache2;

	[Token(Token = "0x170000D7")]
	public bool IsInTransition
	{
		[Token(Token = "0x600087B")]
		[Address(RVA = "0x9656B0", Offset = "0x9656B0", VA = "0x9656B0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000D8")]
	private SlotDatabase SlotDatabase
	{
		[Token(Token = "0x600087C")]
		[Address(RVA = "0x9656CC", Offset = "0x9656CC", VA = "0x9656CC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x14000053")]
	public event Action<string> OnGoToLobby
	{
		[Token(Token = "0x600086D")]
		[Address(RVA = "0x964A00", Offset = "0x964A00", VA = "0x964A00")]
		add
		{
		}
		[Token(Token = "0x600086E")]
		[Address(RVA = "0x964AE8", Offset = "0x964AE8", VA = "0x964AE8")]
		remove
		{
		}
	}

	[Token(Token = "0x14000054")]
	public event Action<string> OnGoToSlot
	{
		[Token(Token = "0x600086F")]
		[Address(RVA = "0x964BD0", Offset = "0x964BD0", VA = "0x964BD0")]
		add
		{
		}
		[Token(Token = "0x6000870")]
		[Address(RVA = "0x964CB8", Offset = "0x964CB8", VA = "0x964CB8")]
		remove
		{
		}
	}

	[Token(Token = "0x14000055")]
	public event Action OnTransitionStart
	{
		[Token(Token = "0x6000871")]
		[Address(RVA = "0x964DA0", Offset = "0x964DA0", VA = "0x964DA0")]
		add
		{
		}
		[Token(Token = "0x6000872")]
		[Address(RVA = "0x964E88", Offset = "0x964E88", VA = "0x964E88")]
		remove
		{
		}
	}

	[Token(Token = "0x14000056")]
	public event Action<string> OnLeavingScene
	{
		[Token(Token = "0x6000873")]
		[Address(RVA = "0x964F70", Offset = "0x964F70", VA = "0x964F70")]
		add
		{
		}
		[Token(Token = "0x6000874")]
		[Address(RVA = "0x965058", Offset = "0x965058", VA = "0x965058")]
		remove
		{
		}
	}

	[Token(Token = "0x14000057")]
	public event Action<string> OnInterruptedSceneChange
	{
		[Token(Token = "0x6000875")]
		[Address(RVA = "0x965140", Offset = "0x965140", VA = "0x965140")]
		add
		{
		}
		[Token(Token = "0x6000876")]
		[Address(RVA = "0x965228", Offset = "0x965228", VA = "0x965228")]
		remove
		{
		}
	}

	[Token(Token = "0x14000058")]
	public event Action<string> OnEnteringScene
	{
		[Token(Token = "0x6000877")]
		[Address(RVA = "0x965310", Offset = "0x965310", VA = "0x965310")]
		add
		{
		}
		[Token(Token = "0x6000878")]
		[Address(RVA = "0x9653F8", Offset = "0x9653F8", VA = "0x9653F8")]
		remove
		{
		}
	}

	[Token(Token = "0x14000059")]
	public event Action OnTransitionFinished
	{
		[Token(Token = "0x6000879")]
		[Address(RVA = "0x9654E0", Offset = "0x9654E0", VA = "0x9654E0")]
		add
		{
		}
		[Token(Token = "0x600087A")]
		[Address(RVA = "0x9655C8", Offset = "0x9655C8", VA = "0x9655C8")]
		remove
		{
		}
	}

	[Token(Token = "0x600086C")]
	[Address(RVA = "0x964854", Offset = "0x964854", VA = "0x964854")]
	public SceneTransitionManager()
	{
	}

	[Token(Token = "0x600087D")]
	[Address(RVA = "0x9657A4", Offset = "0x9657A4", VA = "0x9657A4")]
	public float GetSceneLoadProgress()
	{
		return default;
	}

	[Token(Token = "0x600087E")]
	[Address(RVA = "0x965848", Offset = "0x965848", VA = "0x965848", Slot = "4")]
	protected override void Start()
	{
	}

	[Token(Token = "0x600087F")]
	[Address(RVA = "0x965924", Offset = "0x965924", VA = "0x965924")]
	public bool IsDownloaded(string sceneID)
	{
		return default;
	}

	[Token(Token = "0x6000880")]
	[Address(RVA = "0x965F58", Offset = "0x965F58", VA = "0x965F58")]
	public bool IsDownloading(string sceneID)
	{
		return default;
	}

	[Token(Token = "0x6000881")]
	[Address(RVA = "0x966018", Offset = "0x966018", VA = "0x966018")]
	public void Download(string sceneID, [Optional] Action onStart, [Optional] Action<float> onProgress, [Optional] Action onEnd, [Optional] Action onCancel, bool necessaryDownload = false)
	{
	}

	[Token(Token = "0x6000882")]
	[Address(RVA = "0x966114", Offset = "0x966114", VA = "0x966114")]
	private void LoadScene(string sceneId, IEnumerator preLoadTask)
	{
	}

	[Token(Token = "0x6000883")]
	[Address(RVA = "0x9661F4", Offset = "0x9661F4", VA = "0x9661F4")]
	[DebuggerHidden]
	private IEnumerator LoadSceneAsync(string sceneId, IEnumerator preLoadTask)
	{
		return null;
	}

	[Token(Token = "0x6000884")]
	[Address(RVA = "0x966298", Offset = "0x966298", VA = "0x966298")]
	[DebuggerHidden]
	private IEnumerator UnloadPreviousScene()
	{
		return null;
	}

	[Token(Token = "0x6000885")]
	[Address(RVA = "0x96630C", Offset = "0x96630C", VA = "0x96630C")]
	private void UnloadCamera()
	{
	}

	[Token(Token = "0x6000886")]
	[Address(RVA = "0x966464", Offset = "0x966464", VA = "0x966464")]
	public void ClearTransition()
	{
	}

	[Token(Token = "0x6000887")]
	[Address(RVA = "0x9665AC", Offset = "0x9665AC", VA = "0x9665AC")]
	public SimpleRoutine TransitionToScene(string sceneID, [Optional] SceneTransition transition, [Optional] Action onStartDownload, [Optional] Action<float> onDownloadProgress, [Optional] Action onEndDownload, [Optional] Action onCancelDownload, bool necessaryDownload = false)
	{
		return null;
	}

	[Token(Token = "0x6000888")]
	[Address(RVA = "0x966874", Offset = "0x966874", VA = "0x966874")]
	[DebuggerHidden]
	private IEnumerator TransitionToSceneCo(string sceneID, Action OnStartDownload, Action<float> OnDownloadProgress, Action OnEndDownload, Action OnCancelDownload, SceneTransition transition, bool necessaryDownload)
	{
		return null;
	}

	[Token(Token = "0x6000889")]
	[Address(RVA = "0x966834", Offset = "0x966834", VA = "0x966834")]
	public bool CheckSceneDisabled(string sceneId)
	{
		return default;
	}

	[Token(Token = "0x600088A")]
	[Address(RVA = "0x9659E4", Offset = "0x9659E4", VA = "0x9659E4")]
	public List<SoftReference> GetSceneReferences(string sceneID)
	{
		return null;
	}

	[Token(Token = "0x600088B")]
	[Address(RVA = "0x966998", Offset = "0x966998", VA = "0x966998")]
	private void UpdateDownloadProgress(float progress)
	{
	}

	[Token(Token = "0x600088C")]
	[Address(RVA = "0x966A48", Offset = "0x966A48", VA = "0x966A48")]
	[DebuggerHidden]
	public IEnumerator ShowTransition([Optional] SceneTransition transition)
	{
		return null;
	}

	[Token(Token = "0x600088D")]
	[Address(RVA = "0x966ADC", Offset = "0x966ADC", VA = "0x966ADC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820DBC", Offset = "0x820DBC")]
	private static void _003COnTransitionStart_003Em__0()
	{
	}

	[Token(Token = "0x600088E")]
	[Address(RVA = "0x966AE0", Offset = "0x966AE0", VA = "0x966AE0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820DCC", Offset = "0x820DCC")]
	private static void _003COnInterruptedSceneChange_003Em__1(string P_0)
	{
	}

	[Token(Token = "0x600088F")]
	[Address(RVA = "0x966AE4", Offset = "0x966AE4", VA = "0x966AE4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x820DDC", Offset = "0x820DDC")]
	private static void _003COnTransitionFinished_003Em__2()
	{
	}
}
