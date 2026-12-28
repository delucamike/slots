using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000484")]
public class WorldNavigationPanel : BasePanel
{
	[Token(Token = "0x2000D6D")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83EDE4", Offset = "0x83EDE4")]
	private sealed class _003CSetupPanel_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004328")]
		[FieldOffset(Offset = "0x10")]
		internal Dictionary<string, SlotDatabase.WorldData> _003CworldData_003E__0;

		[Token(Token = "0x4004329")]
		[FieldOffset(Offset = "0x18")]
		internal Dictionary<string, SlotDatabase.WorldData>.ValueCollection.Enumerator _0024locvar0;

		[Token(Token = "0x400432A")]
		[FieldOffset(Offset = "0x38")]
		internal SlotDatabase.WorldData _003Cworld_003E__1;

		[Token(Token = "0x400432B")]
		[FieldOffset(Offset = "0x40")]
		internal GameObject _003CworldGrp_003E__2;

		[Token(Token = "0x400432C")]
		[FieldOffset(Offset = "0x48")]
		internal ImageWorldNavigationReference.SceneData _003CworldDataNav_003E__2;

		[Token(Token = "0x400432D")]
		[FieldOffset(Offset = "0x50")]
		internal bool _003CslotGrpCreated_003E__2;

		[Token(Token = "0x400432E")]
		[FieldOffset(Offset = "0x58")]
		internal List<string>.Enumerator _0024locvar1;

		[Token(Token = "0x400432F")]
		[FieldOffset(Offset = "0x70")]
		internal WorldNavigationPanel _0024this;

		[Token(Token = "0x4004330")]
		[FieldOffset(Offset = "0x78")]
		internal object _0024current;

		[Token(Token = "0x4004331")]
		[FieldOffset(Offset = "0x80")]
		internal bool _0024disposing;

		[Token(Token = "0x4004332")]
		[FieldOffset(Offset = "0x84")]
		internal int _0024PC;

		[Token(Token = "0x17000CED")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005762")]
			[Address(RVA = "0x17668B4", Offset = "0x17668B4", VA = "0x17668B4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CEE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005763")]
			[Address(RVA = "0x17668BC", Offset = "0x17668BC", VA = "0x17668BC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005760")]
		[Address(RVA = "0x1765540", Offset = "0x1765540", VA = "0x1765540")]
		[DebuggerHidden]
		public _003CSetupPanel_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005761")]
		[Address(RVA = "0x17662D8", Offset = "0x17662D8", VA = "0x17662D8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005764")]
		[Address(RVA = "0x17668C4", Offset = "0x17668C4", VA = "0x17668C4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005765")]
		[Address(RVA = "0x176693C", Offset = "0x176693C", VA = "0x176693C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D6E")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83EE44", Offset = "0x83EE44")]
	private sealed class _003CLoadAsync_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004333")]
		[FieldOffset(Offset = "0x10")]
		internal SoftReference.ResourceAsyncRequest _003Crequest_003E__1;

		[Token(Token = "0x4004334")]
		[FieldOffset(Offset = "0x18")]
		internal Dictionary<string, NavigationWorldGrpController>.Enumerator _0024locvar0;

		[Token(Token = "0x4004335")]
		[FieldOffset(Offset = "0x38")]
		internal Dictionary<string, SlotDatabase.SlotData> _003CslotData_003E__2;

		[Token(Token = "0x4004336")]
		[FieldOffset(Offset = "0x40")]
		internal Dictionary<string, SlotDatabase.SlotData>.Enumerator _0024locvar1;

		[Token(Token = "0x4004337")]
		[FieldOffset(Offset = "0x60")]
		internal KeyValuePair<string, SlotDatabase.SlotData> _003Cslot_003E__3;

		[Token(Token = "0x4004338")]
		[FieldOffset(Offset = "0x70")]
		internal ImageWorldNavigationReference.SceneData _003CslotDataNav_003E__4;

		[Token(Token = "0x4004339")]
		[FieldOffset(Offset = "0x78")]
		internal GameObject _003CslotGrp_003E__5;

		[Token(Token = "0x400433A")]
		[FieldOffset(Offset = "0x80")]
		internal Dictionary<string, NavigationWorldGrpController>.Enumerator _0024locvar2;

		[Token(Token = "0x400433B")]
		[FieldOffset(Offset = "0xA0")]
		internal WorldNavigationPanel _0024this;

		[Token(Token = "0x400433C")]
		[FieldOffset(Offset = "0xA8")]
		internal object _0024current;

		[Token(Token = "0x400433D")]
		[FieldOffset(Offset = "0xB0")]
		internal bool _0024disposing;

		[Token(Token = "0x400433E")]
		[FieldOffset(Offset = "0xB4")]
		internal int _0024PC;

		[Token(Token = "0x17000CEF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005768")]
			[Address(RVA = "0x17661EC", Offset = "0x17661EC", VA = "0x17661EC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CF0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005769")]
			[Address(RVA = "0x17661F4", Offset = "0x17661F4", VA = "0x17661F4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005766")]
		[Address(RVA = "0x1765548", Offset = "0x1765548", VA = "0x1765548")]
		[DebuggerHidden]
		public _003CLoadAsync_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005767")]
		[Address(RVA = "0x17658A4", Offset = "0x17658A4", VA = "0x17658A4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600576A")]
		[Address(RVA = "0x17661FC", Offset = "0x17661FC", VA = "0x17661FC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600576B")]
		[Address(RVA = "0x1766274", Offset = "0x1766274", VA = "0x1766274", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D6F")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83EEA4", Offset = "0x83EEA4")]
	private sealed class _003CWaitAndDeletePanel_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400433F")]
		[FieldOffset(Offset = "0x10")]
		internal WorldNavigationPanel _0024this;

		[Token(Token = "0x4004340")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4004341")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4004342")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000CF1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600576E")]
			[Address(RVA = "0x1766AC8", Offset = "0x1766AC8", VA = "0x1766AC8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CF2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600576F")]
			[Address(RVA = "0x1766AD0", Offset = "0x1766AD0", VA = "0x1766AD0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600576C")]
		[Address(RVA = "0x1765894", Offset = "0x1765894", VA = "0x1765894")]
		[DebuggerHidden]
		public _003CWaitAndDeletePanel_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x600576D")]
		[Address(RVA = "0x17669A0", Offset = "0x17669A0", VA = "0x17669A0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005770")]
		[Address(RVA = "0x1766AD8", Offset = "0x1766AD8", VA = "0x1766AD8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005771")]
		[Address(RVA = "0x1766AEC", Offset = "0x1766AEC", VA = "0x1766AEC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001BD1")]
	[FieldOffset(Offset = "0xA8")]
	[SerializeField]
	private Transform _worldList;

	[Token(Token = "0x4001BD2")]
	[FieldOffset(Offset = "0xB0")]
	[SerializeField]
	private GameObject _worldGameObject;

	[Token(Token = "0x4001BD3")]
	[FieldOffset(Offset = "0xB8")]
	[SerializeField]
	private GameObject _slotGameObject;

	[Token(Token = "0x4001BD4")]
	[FieldOffset(Offset = "0xC0")]
	[SerializeField]
	private GameObject _navigationArrow;

	[Token(Token = "0x4001BD5")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private GameObject _featurGroup;

	[Token(Token = "0x4001BD6")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private GameObject _facebookSpacer;

	[Token(Token = "0x4001BD7")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private ImageWorldNavigationReference _imageWorldNavigationWorldStandard;

	[Token(Token = "0x4001BD8")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x83ECD8", Offset = "0x83ECD8")]
	private SoftReference _imageWorldNavigationWorldToLoad;

	[Token(Token = "0x4001BD9")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	private string _animStateName;

	[Token(Token = "0x4001BDA")]
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	private string _animationTrigger;

	[Token(Token = "0x4001BDB")]
	[FieldOffset(Offset = "0xF8")]
	[SerializeField]
	private Animator _animatorObject;

	[Token(Token = "0x4001BDC")]
	[FieldOffset(Offset = "0x100")]
	private SlotDatabase _slotDatabase;

	[Token(Token = "0x4001BDD")]
	[FieldOffset(Offset = "0x108")]
	private bool _panelSetuped;

	[Token(Token = "0x4001BDE")]
	[FieldOffset(Offset = "0x109")]
	private bool _imageWorldNavLoaded;

	[Token(Token = "0x4001BDF")]
	[FieldOffset(Offset = "0x110")]
	private ImageWorldNavigationReference _imageWorldNavAdded;

	[Token(Token = "0x4001BE0")]
	[FieldOffset(Offset = "0x118")]
	private Dictionary<string, NavigationWorldGrpController> _worldGrpDictionnary;

	[Token(Token = "0x4001BE1")]
	[FieldOffset(Offset = "0x120")]
	private Dictionary<string, NavigationSlotGrpController> _slotGrpDictionnary;

	[Token(Token = "0x6001C75")]
	[Address(RVA = "0x1764FE8", Offset = "0x1764FE8", VA = "0x1764FE8")]
	public WorldNavigationPanel()
	{
	}

	[Token(Token = "0x6001C76")]
	[Address(RVA = "0x1765080", Offset = "0x1765080", VA = "0x1765080", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6001C77")]
	[Address(RVA = "0x17651B8", Offset = "0x17651B8", VA = "0x17651B8", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001C78")]
	[Address(RVA = "0x176533C", Offset = "0x176533C", VA = "0x176533C")]
	[DebuggerHidden]
	private IEnumerator SetupPanel()
	{
		return null;
	}

	[Token(Token = "0x6001C79")]
	[Address(RVA = "0x1765414", Offset = "0x1765414", VA = "0x1765414")]
	private void RefreshPanel()
	{
	}

	[Token(Token = "0x6001C7A")]
	[Address(RVA = "0x17653A8", Offset = "0x17653A8", VA = "0x17653A8")]
	[DebuggerHidden]
	private IEnumerator LoadAsync()
	{
		return null;
	}

	[Token(Token = "0x6001C7B")]
	[Address(RVA = "0x1765550", Offset = "0x1765550", VA = "0x1765550")]
	private void RetrieveConnection(ConnectivityManager.ConnectivityStatus oldStatus, ConnectivityManager.ConnectivityStatus newStatus)
	{
	}

	[Token(Token = "0x6001C7C")]
	[Address(RVA = "0x1765674", Offset = "0x1765674", VA = "0x1765674", Slot = "15")]
	public override void OnCloseClicked()
	{
	}

	[Token(Token = "0x6001C7D")]
	[Address(RVA = "0x1765828", Offset = "0x1765828", VA = "0x1765828")]
	[DebuggerHidden]
	private IEnumerator WaitAndDeletePanel(string AnimStateName)
	{
		return null;
	}

	[Token(Token = "0x6001C7E")]
	[Address(RVA = "0x176589C", Offset = "0x176589C", VA = "0x176589C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83EDAC", Offset = "0x83EDAC")]
	[DebuggerHidden]
	private void _003COnCloseClicked_003E__BaseCallProxy0()
	{
	}
}
