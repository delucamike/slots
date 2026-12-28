using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Bhvr;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000793")]
public class UIManager : ManagerSingleton<UIManager>
{
	[Token(Token = "0x2000794")]
	public enum SafeAreaType
	{
		[Token(Token = "0x40027BC")]
		Default,
		[Token(Token = "0x40027BD")]
		iPhoneX
	}

	[Serializable]
	[Token(Token = "0x2000795")]
	public class SafeAreaOffset
	{
		[Token(Token = "0x40027BE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public SafeAreaType type;

		[Token(Token = "0x40027BF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
		public int leftOffset;

		[Token(Token = "0x40027C0")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public int rightOffset;

		[Token(Token = "0x40027C1")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
		public int topOffset;

		[Token(Token = "0x40027C2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public int bottomOffset;

		[Token(Token = "0x6002B47")]
		[Address(RVA = "0x8DBF30", Offset = "0x8DBF30", VA = "0x8DBF30")]
		public SafeAreaOffset()
		{
		}
	}

	[Token(Token = "0x2000796")]
	public class RequestPanelAsync : IEnumerator
	{
		[Token(Token = "0x1700046F")]
		[field: Token(Token = "0x40027C3")]
		[field: Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A488", Offset = "0x84A488")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84A488", Offset = "0x84A488")]
		public BasePanel Panel
		{
			[Token(Token = "0x6002B49")]
			[Address(RVA = "0x8DD210", Offset = "0x8DD210", VA = "0x8DD210")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A500", Offset = "0x84A500")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002B4A")]
			[Address(RVA = "0x8DC7C0", Offset = "0x8DC7C0", VA = "0x8DC7C0")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A510", Offset = "0x84A510")]
			internal set
			{
			}
		}

		[Token(Token = "0x17000470")]
		[field: Token(Token = "0x40027C4")]
		[field: Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A4C4", Offset = "0x84A4C4")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84A4C4", Offset = "0x84A4C4")]
		public bool IsDone
		{
			[Token(Token = "0x6002B4B")]
			[Address(RVA = "0x8E2388", Offset = "0x8E2388", VA = "0x8E2388")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A520", Offset = "0x84A520")]
			get
			{
				return default;
			}
			[Token(Token = "0x6002B4C")]
			[Address(RVA = "0x8DC7C8", Offset = "0x8DC7C8", VA = "0x8DC7C8")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A530", Offset = "0x84A530")]
			internal set
			{
			}
		}

		[Token(Token = "0x17000471")]
		public object Current
		{
			[Token(Token = "0x6002B4D")]
			[Address(RVA = "0x8E2390", Offset = "0x8E2390", VA = "0x8E2390", Slot = "4")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6002B48")]
		[Address(RVA = "0x8DC7B8", Offset = "0x8DC7B8", VA = "0x8DC7B8")]
		public RequestPanelAsync()
		{
		}

		[Token(Token = "0x6002B4E")]
		[Address(RVA = "0x8E2398", Offset = "0x8E2398", VA = "0x8E2398", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6002B4F")]
		[Address(RVA = "0x8E23A8", Offset = "0x8E23A8", VA = "0x8E23A8", Slot = "6")]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000E14")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A540", Offset = "0x84A540")]
	private sealed class _003CWaitForLoadPanelAsync_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004693")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal SoftReference reference;

		[Token(Token = "0x4004694")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal Context context;

		[Token(Token = "0x4004695")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal SoftReference.ResourceAsyncRequest _003CressourceRequest_003E__0;

		[Token(Token = "0x4004696")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal string panelId;

		[Token(Token = "0x4004697")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal BasePanel _003CpanelPrefab_003E__0;

		[Token(Token = "0x4004698")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		internal RequestPanelAsync request;

		[Token(Token = "0x4004699")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		internal UIManager _0024this;

		[Token(Token = "0x400469A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		internal object _0024current;

		[Token(Token = "0x400469B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		internal bool _0024disposing;

		[Token(Token = "0x400469C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x54")]
		internal int _0024PC;

		[Token(Token = "0x17000DBF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005A67")]
			[Address(RVA = "0x8E20E0", Offset = "0x8E20E0", VA = "0x8E20E0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DC0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005A68")]
			[Address(RVA = "0x8E20E8", Offset = "0x8E20E8", VA = "0x8E20E8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005A65")]
		[Address(RVA = "0x8DC8A0", Offset = "0x8DC8A0", VA = "0x8DC8A0")]
		[DebuggerHidden]
		public _003CWaitForLoadPanelAsync_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005A66")]
		[Address(RVA = "0x8E1F28", Offset = "0x8E1F28", VA = "0x8E1F28", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005A69")]
		[Address(RVA = "0x8E20F0", Offset = "0x8E20F0", VA = "0x8E20F0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005A6A")]
		[Address(RVA = "0x8E2104", Offset = "0x8E2104", VA = "0x8E2104", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000E15")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A5A0", Offset = "0x84A5A0")]
	private sealed class _003CWaitForPanelVisibility_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400469D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal string panelId;

		[Token(Token = "0x400469E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal RequestPanelAsync _003CgetPanelRequest_003E__0;

		[Token(Token = "0x400469F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal BasePanel _003Cpanel_003E__0;

		[Token(Token = "0x40046A0")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal RequestPanelAsync request;

		[Token(Token = "0x40046A1")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal UIManager _0024this;

		[Token(Token = "0x40046A2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x40046A3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x40046A4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000DC1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005A6D")]
			[Address(RVA = "0x8E2300", Offset = "0x8E2300", VA = "0x8E2300", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DC2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005A6E")]
			[Address(RVA = "0x8E2308", Offset = "0x8E2308", VA = "0x8E2308", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005A6B")]
		[Address(RVA = "0x8DD0E4", Offset = "0x8DD0E4", VA = "0x8DD0E4")]
		[DebuggerHidden]
		public _003CWaitForPanelVisibility_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005A6C")]
		[Address(RVA = "0x8E2168", Offset = "0x8E2168", VA = "0x8E2168", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005A6F")]
		[Address(RVA = "0x8E2310", Offset = "0x8E2310", VA = "0x8E2310", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005A70")]
		[Address(RVA = "0x8E2324", Offset = "0x8E2324", VA = "0x8E2324", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000E16")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A600", Offset = "0x84A600")]
	private sealed class _003CPlayAnimationAndActivatePanel_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40046A5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal BasePanel basePanel;

		[Token(Token = "0x40046A6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal bool _003CplayAnimation_003E__0;

		[Token(Token = "0x40046A7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal UIManager _0024this;

		[Token(Token = "0x40046A8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x40046A9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x40046AA")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000DC3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005A73")]
			[Address(RVA = "0x8E1B74", Offset = "0x8E1B74", VA = "0x8E1B74", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DC4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005A74")]
			[Address(RVA = "0x8E1B7C", Offset = "0x8E1B7C", VA = "0x8E1B7C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005A71")]
		[Address(RVA = "0x8E0250", Offset = "0x8E0250", VA = "0x8E0250")]
		[DebuggerHidden]
		public _003CPlayAnimationAndActivatePanel_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6005A72")]
		[Address(RVA = "0x8E16DC", Offset = "0x8E16DC", VA = "0x8E16DC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005A75")]
		[Address(RVA = "0x8E1B84", Offset = "0x8E1B84", VA = "0x8E1B84", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005A76")]
		[Address(RVA = "0x8E1B98", Offset = "0x8E1B98", VA = "0x8E1B98", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000E17")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A660", Offset = "0x84A660")]
	private sealed class _003CPlayAnimationAndDeactivatePanel_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40046AB")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal BasePanel basePanel;

		[Token(Token = "0x40046AC")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal bool _003CplayAnimation_003E__0;

		[Token(Token = "0x40046AD")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal UIManager _0024this;

		[Token(Token = "0x40046AE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x40046AF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x40046B0")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000DC5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005A79")]
			[Address(RVA = "0x8E1EA0", Offset = "0x8E1EA0", VA = "0x8E1EA0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DC6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005A7A")]
			[Address(RVA = "0x8E1EA8", Offset = "0x8E1EA8", VA = "0x8E1EA8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005A77")]
		[Address(RVA = "0x8E03B4", Offset = "0x8E03B4", VA = "0x8E03B4")]
		[DebuggerHidden]
		public _003CPlayAnimationAndDeactivatePanel_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6005A78")]
		[Address(RVA = "0x8E1BFC", Offset = "0x8E1BFC", VA = "0x8E1BFC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005A7B")]
		[Address(RVA = "0x8E1EB0", Offset = "0x8E1EB0", VA = "0x8E1EB0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005A7C")]
		[Address(RVA = "0x8E1EC4", Offset = "0x8E1EC4", VA = "0x8E1EC4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4002796")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	public static readonly List<string> kiPhoneXWhiteList;

	[Token(Token = "0x4002797")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "ListAttribute", RVA = "0x84A2A0", Offset = "0x84A2A0")]
	public List<SafeAreaOffset> SafeAreaOffsets;

	[Token(Token = "0x4002798")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	public DelegatesTable DelegatesTable;

	[Token(Token = "0x4002799")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	private Dictionary<SafeAreaType, SafeAreaOffset> _safeAreaOffsets;

	[Token(Token = "0x400279A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	private SafeAreaOffset _defaultSafeAreaOffsets;

	[Token(Token = "0x400279B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	private Dictionary<string, BasePanel> _cachedPrefabPanels;

	[Token(Token = "0x400279C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	private Dictionary<string, BasePanel> _panelsByName;

	[Token(Token = "0x400279D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	private Dictionary<string, SimpleRoutine> _loadedRoutines;

	[Token(Token = "0x400279E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	private Dictionary<string, SimpleRoutine> _visibilityRoutines;

	[Token(Token = "0x40027A0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	public static readonly string sDefaultLayer;

	[Token(Token = "0x40027A1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	public static readonly string sHighPriorityLayer;

	[Token(Token = "0x40027A2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	public static readonly string sTemplateLayer;

	[Token(Token = "0x40027A3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	public static readonly string sHeaderLayer;

	[Token(Token = "0x40027A4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	public static readonly string sFullScreenLayer;

	[Token(Token = "0x40027A5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	public static readonly string sTutorialLayer;

	[Token(Token = "0x40027A6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	public static readonly string sTransitionLayer;

	[Token(Token = "0x40027A7")]
	public const string kUILayerName = "UI";

	[Token(Token = "0x40027A8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	public string PanelPrefabDirectory;

	[Token(Token = "0x40027A9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
	public string PanelScriptDirectory;

	[Token(Token = "0x40027AA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
	public RectTransform Root;

	[Token(Token = "0x40027AB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
	public Camera Camera;

	[Token(Token = "0x40027AC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
	public List<GameObject> PanelPrefabs;

	[Token(Token = "0x40027AD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x88")]
	[AttributeAttribute(Name = "ListAttribute", RVA = "0x84A2F0", Offset = "0x84A2F0")]
	public List<GameObject> DialogPrefabs;

	[Token(Token = "0x40027AE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x90")]
	private List<BasePanel> _allUniquePanels;

	[Token(Token = "0x40027AF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x98")]
	private List<BasePanel> _allActivePanels;

	[Token(Token = "0x40027B0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
	private Dictionary<Type, BasePanel> _panelsByType;

	[Token(Token = "0x40027B1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
	[SerializeField]
	[AttributeAttribute(Name = "AllowSceneObjectAttribute", RVA = "0x84A304", Offset = "0x84A304")]
	private TemplatePanelManager _templatePanelManager;

	[Token(Token = "0x40027B2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
	[SerializeField]
	private GameObject _layerPrefab;

	[Token(Token = "0x40027B4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
	private BasePanel _lastFocusedPanel;

	[Token(Token = "0x40027B5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
	private Dictionary<string, GameObject> _layerDictionnary;

	[Token(Token = "0x40027B6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
	private bool _interactionDisabled;

	[Token(Token = "0x40027B7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A38C", Offset = "0x84A38C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84A38C", Offset = "0x84A38C")]
	private Action m_FinalPanelClosed;

	[Token(Token = "0x40027B8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
	public bool ReturnKeyEnabled;

	[Token(Token = "0x40027B9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A3C8", Offset = "0x84A3C8")]
	private static Func<BasePanel, int> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x40027BA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A3D8", Offset = "0x84A3D8")]
	private static Action _003C_003Ef__am_0024cache1;

	[Token(Token = "0x1700046B")]
	[field: Token(Token = "0x400279F")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A2B4", Offset = "0x84A2B4")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84A2B4", Offset = "0x84A2B4")]
	public string DeviceModel
	{
		[Token(Token = "0x6002B07")]
		[Address(RVA = "0x8DBF40", Offset = "0x8DBF40", VA = "0x8DBF40")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A3F8", Offset = "0x84A3F8")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002B06")]
		[Address(RVA = "0x8DBF38", Offset = "0x8DBF38", VA = "0x8DBF38")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A3E8", Offset = "0x84A3E8")]
		private set
		{
		}
	}

	[Token(Token = "0x1700046C")]
	[field: Token(Token = "0x40027B3")]
	[field: Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A350", Offset = "0x84A350")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84A350", Offset = "0x84A350")]
	public TemplatePanelManager TemplatePanelManager
	{
		[Token(Token = "0x6002B17")]
		[Address(RVA = "0x8DD894", Offset = "0x8DD894", VA = "0x8DD894")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A428", Offset = "0x84A428")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002B18")]
		[Address(RVA = "0x8DD89C", Offset = "0x8DD89C", VA = "0x8DD89C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A438", Offset = "0x84A438")]
		private set
		{
		}
	}

	[Token(Token = "0x1700046D")]
	public BasePanel LastFocusedPanel
	{
		[Token(Token = "0x6002B19")]
		[Address(RVA = "0x8DD8A4", Offset = "0x8DD8A4", VA = "0x8DD8A4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700046E")]
	public bool IsInteractionDisabled
	{
		[Token(Token = "0x6002B24")]
		[Address(RVA = "0x8DFCCC", Offset = "0x8DFCCC", VA = "0x8DFCCC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x140000F4")]
	public event Action FinalPanelClosed
	{
		[Token(Token = "0x6002B1A")]
		[Address(RVA = "0x8DD8AC", Offset = "0x8DD8AC", VA = "0x8DD8AC")]
		add
		{
		}
		[Token(Token = "0x6002B1B")]
		[Address(RVA = "0x8DD994", Offset = "0x8DD994", VA = "0x8DD994")]
		remove
		{
		}
	}

	[Token(Token = "0x6002B05")]
	[Address(RVA = "0x8DBCA4", Offset = "0x8DBCA4", VA = "0x8DBCA4")]
	public UIManager()
	{
	}

	[Token(Token = "0x6002B08")]
	[Address(RVA = "0x8DBF48", Offset = "0x8DBF48", VA = "0x8DBF48")]
	private void AwakeGameSpecific()
	{
	}

	[Token(Token = "0x6002B09")]
	[Address(RVA = "0x8DC1FC", Offset = "0x8DC1FC", VA = "0x8DC1FC")]
	private BasePanel InstantiateBasePanel(string panelId, BasePanel panelPrefab)
	{
		return null;
	}

	[Token(Token = "0x6002B0A")]
	[Address(RVA = "0x8DC5C4", Offset = "0x8DC5C4", VA = "0x8DC5C4")]
	public RequestPanelAsync LoadPanel(string panelId, SoftReference reference, Context context)
	{
		return null;
	}

	[Token(Token = "0x6002B0B")]
	[Address(RVA = "0x8DC7D4", Offset = "0x8DC7D4", VA = "0x8DC7D4")]
	[DebuggerHidden]
	private IEnumerator WaitForLoadPanelAsync(string panelId, SoftReference reference, Context context, RequestPanelAsync request)
	{
		return null;
	}

	[Token(Token = "0x6002B0C")]
	[Address(RVA = "0x8DC8A8", Offset = "0x8DC8A8", VA = "0x8DC8A8")]
	public void UnloadPanel(string panelId)
	{
	}

	[Token(Token = "0x6002B0D")]
	[Address(RVA = "0x8DCB14", Offset = "0x8DCB14", VA = "0x8DCB14")]
	public RequestPanelAsync GetPanel(string panelId)
	{
		return null;
	}

	[Token(Token = "0x6002B0E")]
	[Address(RVA = "0x8DCB88", Offset = "0x8DCB88", VA = "0x8DCB88")]
	private RequestPanelAsync GetPanel(string panelId, Context context)
	{
		return null;
	}

	[Token(Token = "0x6002B0F")]
	[Address(RVA = "0x8DCCD4", Offset = "0x8DCCD4", VA = "0x8DCCD4")]
	public bool IsPanelLoaded(string panelId)
	{
		return default;
	}

	[Token(Token = "0x6002B10")]
	[Address(RVA = "0x8DCD58", Offset = "0x8DCD58", VA = "0x8DCD58")]
	public RequestPanelAsync ShowPanel(string panelId)
	{
		return null;
	}

	[Token(Token = "0x6002B11")]
	[Address(RVA = "0x8DD044", Offset = "0x8DD044", VA = "0x8DD044")]
	[DebuggerHidden]
	private IEnumerator WaitForPanelVisibility(string panelId, RequestPanelAsync request)
	{
		return null;
	}

	[Token(Token = "0x6002B12")]
	[Address(RVA = "0x8DD0EC", Offset = "0x8DD0EC", VA = "0x8DD0EC")]
	public void HidePanel(string panelId)
	{
	}

	[Token(Token = "0x6002B13")]
	[Address(RVA = "0x8DD390", Offset = "0x8DD390", VA = "0x8DD390")]
	public void ClearAllBlockableElements(BasePanel basePanel)
	{
	}

	[Token(Token = "0x6002B14")]
	[Address(RVA = "0x8DD414", Offset = "0x8DD414", VA = "0x8DD414")]
	public static SafeAreaType GetSafeAreaType()
	{
		return default;
	}

	[Token(Token = "0x6002B15")]
	[Address(RVA = "0x8DD4E4", Offset = "0x8DD4E4", VA = "0x8DD4E4")]
	private SafeAreaOffset GetSafeAreaOffset()
	{
		return null;
	}

	[Token(Token = "0x6002B16")]
	[Address(RVA = "0x8DD6D4", Offset = "0x8DD6D4", VA = "0x8DD6D4")]
	public void UpdateSafeArea(RectTransform transform, bool cancelOffsets)
	{
	}

	[Token(Token = "0x6002B1C")]
	[Address(RVA = "0x8DDA7C", Offset = "0x8DDA7C", VA = "0x8DDA7C", Slot = "5")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6002B1D")]
	[Address(RVA = "0x8DC4C8", Offset = "0x8DC4C8", VA = "0x8DC4C8")]
	public Transform FindLayer(string name)
	{
		return null;
	}

	[Token(Token = "0x6002B1E")]
	[Address(RVA = "0x8DF044", Offset = "0x8DF044", VA = "0x8DF044")]
	private void AddCanvasGroupToAllPanels()
	{
	}

	[Token(Token = "0x6002B1F")]
	[Address(RVA = "0x8DE7C4", Offset = "0x8DE7C4", VA = "0x8DE7C4")]
	private void AddCanvasToLayer(GameObject layer, int orderInLayer, string sortingLayer, bool overrideSorting)
	{
	}

	[Token(Token = "0x6002B20")]
	[Address(RVA = "0x8DF17C", Offset = "0x8DF17C", VA = "0x8DF17C")]
	public void DisableInteraction()
	{
	}

	[Token(Token = "0x6002B21")]
	[Address(RVA = "0x8DF430", Offset = "0x8DF430", VA = "0x8DF430")]
	public void EnableInteraction()
	{
	}

	[Token(Token = "0x6002B22")]
	[Address(RVA = "0x8DF6DC", Offset = "0x8DF6DC", VA = "0x8DF6DC")]
	public void DisableInteractionWithExceptions(BasePanel panel)
	{
	}

	[Token(Token = "0x6002B23")]
	[Address(RVA = "0x8DF9D8", Offset = "0x8DF9D8", VA = "0x8DF9D8")]
	public void EnableInteractionWithExceptions(BasePanel panel)
	{
	}

	[Token(Token = "0x6002B25")]
	[Address(RVA = "0x8DFCD4", Offset = "0x8DFCD4", VA = "0x8DFCD4")]
	public BasePanel GetPanel(Type type)
	{
		return null;
	}

	[Token(Token = "0x6002B26")]
	public T GetPanel<T>() where T : BasePanel
	{
		return null;
	}

	[Token(Token = "0x6002B27")]
	public void ShowPanel<T>() where T : BasePanel
	{
	}

	[Token(Token = "0x6002B28")]
	public void HidePanel<T>() where T : BasePanel
	{
	}

	[Token(Token = "0x6002B29")]
	public void RefreshPanel<T>() where T : BasePanel
	{
	}

	[Token(Token = "0x6002B2A")]
	public void TogglePanel<T>() where T : BasePanel
	{
	}

	[Token(Token = "0x6002B2B")]
	[Address(RVA = "0x8DCF68", Offset = "0x8DCF68", VA = "0x8DCF68")]
	public void ShowPanel(BasePanel basePanel)
	{
	}

	[Token(Token = "0x6002B2C")]
	[Address(RVA = "0x8DFD74", Offset = "0x8DFD74", VA = "0x8DFD74")]
	public void RefreshBlockableElements(BasePanel basePanel)
	{
	}

	[Token(Token = "0x6002B2D")]
	[Address(RVA = "0x8E0108", Offset = "0x8E0108", VA = "0x8E0108")]
	private void ActivatePanel(BasePanel basePanel)
	{
	}

	[Token(Token = "0x6002B2E")]
	[Address(RVA = "0x8E01C4", Offset = "0x8E01C4", VA = "0x8E01C4")]
	[DebuggerHidden]
	private IEnumerator PlayAnimationAndActivatePanel(BasePanel basePanel)
	{
		return null;
	}

	[Token(Token = "0x6002B2F")]
	[Address(RVA = "0x8DD218", Offset = "0x8DD218", VA = "0x8DD218")]
	public void HidePanel(BasePanel basePanel)
	{
	}

	[Token(Token = "0x6002B30")]
	[Address(RVA = "0x8E0258", Offset = "0x8E0258", VA = "0x8E0258")]
	[DebuggerHidden]
	private IEnumerator PlayAnimationAndDeactivatePanel(BasePanel basePanel)
	{
		return null;
	}

	[Token(Token = "0x6002B31")]
	[Address(RVA = "0x8E02E4", Offset = "0x8E02E4", VA = "0x8E02E4")]
	private void DeactivatePanel(BasePanel basePanel, bool changeFocus = true)
	{
	}

	[Token(Token = "0x6002B32")]
	[Address(RVA = "0x8E0784", Offset = "0x8E0784", VA = "0x8E0784")]
	public void RefreshPanel(BasePanel basePanel)
	{
	}

	[Token(Token = "0x6002B33")]
	[Address(RVA = "0x8E080C", Offset = "0x8E080C", VA = "0x8E080C")]
	public void HideAll()
	{
	}

	[Token(Token = "0x6002B34")]
	[Address(RVA = "0x8E0920", Offset = "0x8E0920", VA = "0x8E0920")]
	private bool IsPanelTransitionActive()
	{
		return default;
	}

	[Token(Token = "0x6002B35")]
	[Address(RVA = "0x8E03BC", Offset = "0x8E03BC", VA = "0x8E03BC")]
	private void OnFocusPanelChange()
	{
	}

	[Token(Token = "0x6002B36")]
	[Address(RVA = "0x8DE8D4", Offset = "0x8DE8D4", VA = "0x8DE8D4")]
	private void SortLayer(string layer)
	{
	}

	[Token(Token = "0x6002B37")]
	[Address(RVA = "0x8E09E4", Offset = "0x8E09E4", VA = "0x8E09E4")]
	public void DisableLayer(string layer)
	{
	}

	[Token(Token = "0x6002B38")]
	[Address(RVA = "0x8E0A30", Offset = "0x8E0A30", VA = "0x8E0A30")]
	public void EnableLayer(string layer)
	{
	}

	[Token(Token = "0x6002B39")]
	public void ChangeLayer<T>(string layer) where T : BasePanel
	{
	}

	[Token(Token = "0x6002B3A")]
	[Address(RVA = "0x8E0A7C", Offset = "0x8E0A7C", VA = "0x8E0A7C")]
	public void ChangeLayer(BasePanel panel, string layer)
	{
	}

	[Token(Token = "0x6002B3B")]
	public void SetLayer<T>() where T : BasePanel
	{
	}

	[Token(Token = "0x6002B3C")]
	[Address(RVA = "0x8E0B38", Offset = "0x8E0B38", VA = "0x8E0B38")]
	public void SetLayer(BasePanel panel)
	{
	}

	[Token(Token = "0x6002B3D")]
	public void SetOrdering<T>(int order) where T : BasePanel
	{
	}

	[Token(Token = "0x6002B3E")]
	[Address(RVA = "0x8E0BE4", Offset = "0x8E0BE4", VA = "0x8E0BE4")]
	public void SetOrdering(BasePanel panel, int order)
	{
	}

	[Token(Token = "0x6002B3F")]
	[Address(RVA = "0x8E0CB4", Offset = "0x8E0CB4", VA = "0x8E0CB4")]
	public void AddTemplatePanelInSceneGraph(BasePanel panel)
	{
	}

	[Token(Token = "0x6002B40")]
	[Address(RVA = "0x8E0D4C", Offset = "0x8E0D4C", VA = "0x8E0D4C")]
	public void HideActivePanels([Optional] BasePanel exceptions, bool changeFocus = false)
	{
	}

	[Token(Token = "0x6002B41")]
	[Address(RVA = "0x8E0F28", Offset = "0x8E0F28", VA = "0x8E0F28")]
	public void ClosedFinalPanel()
	{
	}

	[Token(Token = "0x6002B42")]
	[Address(RVA = "0x8E0F54", Offset = "0x8E0F54", VA = "0x8E0F54")]
	public bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6002B43")]
	[Address(RVA = "0x8E121C", Offset = "0x8E121C", VA = "0x8E121C")]
	public void PrepareDestroy()
	{
	}

	[Token(Token = "0x6002B45")]
	[Address(RVA = "0x8E16B0", Offset = "0x8E16B0", VA = "0x8E16B0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A468", Offset = "0x84A468")]
	private static int _003CSortLayer_003Em__0(BasePanel panel)
	{
		return default;
	}

	[Token(Token = "0x6002B46")]
	[Address(RVA = "0x8E16D8", Offset = "0x8E16D8", VA = "0x8E16D8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A478", Offset = "0x84A478")]
	private static void _003CFinalPanelClosed_003Em__1()
	{
	}
}
