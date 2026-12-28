using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200078B")]
public class TemplatePanelsFactory : MonoBehaviour
{
	[Token(Token = "0x2000E07")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849BC0", Offset = "0x849BC0")]
	private sealed class _003CWaitForLoadDialogAsync_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004636")]
		[FieldOffset(Offset = "0x10")]
		internal SoftReference reference;

		[Token(Token = "0x4004637")]
		[FieldOffset(Offset = "0x18")]
		internal Context context;

		[Token(Token = "0x4004638")]
		[FieldOffset(Offset = "0x20")]
		internal SoftReference.ResourceAsyncRequest _003CressourceRequest_003E__0;

		[Token(Token = "0x4004639")]
		[FieldOffset(Offset = "0x28")]
		internal string dialogId;

		[Token(Token = "0x400463A")]
		[FieldOffset(Offset = "0x30")]
		internal BaseTemplatePanel _003CdialogPrefab_003E__0;

		[Token(Token = "0x400463B")]
		[FieldOffset(Offset = "0x38")]
		internal TemplatePanelManager.RequestDialogAsync request;

		[Token(Token = "0x400463C")]
		[FieldOffset(Offset = "0x40")]
		internal TemplatePanelsFactory _0024this;

		[Token(Token = "0x400463D")]
		[FieldOffset(Offset = "0x48")]
		internal object _0024current;

		[Token(Token = "0x400463E")]
		[FieldOffset(Offset = "0x50")]
		internal bool _0024disposing;

		[Token(Token = "0x400463F")]
		[FieldOffset(Offset = "0x54")]
		internal int _0024PC;

		[Token(Token = "0x17000DA9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005A1F")]
			[Address(RVA = "0xA57D48", Offset = "0xA57D48", VA = "0xA57D48", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DAA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005A20")]
			[Address(RVA = "0xA57D50", Offset = "0xA57D50", VA = "0xA57D50", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005A1D")]
		[Address(RVA = "0xA57760", Offset = "0xA57760", VA = "0xA57760")]
		[DebuggerHidden]
		public _003CWaitForLoadDialogAsync_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005A1E")]
		[Address(RVA = "0xA57BE0", Offset = "0xA57BE0", VA = "0xA57BE0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005A21")]
		[Address(RVA = "0xA57D58", Offset = "0xA57D58", VA = "0xA57D58", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005A22")]
		[Address(RVA = "0xA57D6C", Offset = "0xA57D6C", VA = "0xA57D6C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400277B")]
	[FieldOffset(Offset = "0x18")]
	private Dictionary<string, GameObject> _cachedDialogsPrefabs;

	[Token(Token = "0x400277C")]
	[FieldOffset(Offset = "0x20")]
	private Dictionary<string, SimpleRoutine> _loadedRoutines;

	[Token(Token = "0x400277D")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "ListAttribute", RVA = "0x849B9C", Offset = "0x849B9C")]
	public List<GameObject> TemplateDialog;

	[Token(Token = "0x400277E")]
	[FieldOffset(Offset = "0x30")]
	private Dictionary<Type, GameObject> _templatePanelDictionary;

	[Token(Token = "0x6002ACD")]
	[Address(RVA = "0xA572FC", Offset = "0xA572FC", VA = "0xA572FC")]
	public TemplatePanelsFactory()
	{
	}

	[Token(Token = "0x6002ACE")]
	[Address(RVA = "0xA57394", Offset = "0xA57394", VA = "0xA57394")]
	private void AwakeGameSpecific()
	{
	}

	[Token(Token = "0x6002ACF")]
	[Address(RVA = "0xA57568", Offset = "0xA57568", VA = "0xA57568")]
	private void CacheDialogPanel(BaseTemplatePanel dialogPrefab, string identifier)
	{
	}

	[Token(Token = "0x6002AD0")]
	[Address(RVA = "0xA56140", Offset = "0xA56140", VA = "0xA56140")]
	public TemplatePanelManager.RequestDialogAsync LoadDialog(string name, SoftReference reference, Context context)
	{
		return null;
	}

	[Token(Token = "0x6002AD1")]
	[Address(RVA = "0xA57694", Offset = "0xA57694", VA = "0xA57694")]
	[DebuggerHidden]
	private IEnumerator WaitForLoadDialogAsync(string dialogId, SoftReference reference, Context context, TemplatePanelManager.RequestDialogAsync request)
	{
		return null;
	}

	[Token(Token = "0x6002AD2")]
	[Address(RVA = "0xA562DC", Offset = "0xA562DC", VA = "0xA562DC")]
	public void UnloadDialog(string name)
	{
	}

	[Token(Token = "0x6002AD3")]
	[Address(RVA = "0xA57768", Offset = "0xA57768", VA = "0xA57768")]
	private void Awake()
	{
	}

	[Token(Token = "0x6002AD4")]
	[Address(RVA = "0xA5790C", Offset = "0xA5790C", VA = "0xA5790C")]
	private BaseTemplatePanel InstantiateAndLinkTemplatePanel(Type panelType)
	{
		return null;
	}

	[Token(Token = "0x6002AD5")]
	[Address(RVA = "0xA57B04", Offset = "0xA57B04", VA = "0xA57B04")]
	private void MakeSystemPopup(BaseTemplatePanel panel)
	{
	}

	[Token(Token = "0x6002AD6")]
	public T CreateTemplateClone<T>(int priority) where T : BaseTemplatePanel
	{
		return null;
	}

	[Token(Token = "0x6002AD7")]
	public T CreateSystemTemplateClone<T>() where T : BaseTemplatePanel
	{
		return null;
	}

	[Token(Token = "0x6002AD8")]
	[Address(RVA = "0xA56924", Offset = "0xA56924", VA = "0xA56924")]
	public UnityEngine.Object CreateTemplateClone(Type panelType, int priority)
	{
		return null;
	}

	[Token(Token = "0x6002AD9")]
	[Address(RVA = "0xA56854", Offset = "0xA56854", VA = "0xA56854")]
	public UnityEngine.Object CreateSystemTemplateClone(Type panelType)
	{
		return null;
	}
}
