using System;
using System.Collections;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000789")]
public class TemplatePanelManager : MonoBehaviour
{
	[Token(Token = "0x200078A")]
	public class RequestDialogAsync : IEnumerator
	{
		[Token(Token = "0x17000464")]
		[field: Token(Token = "0x4002779")]
		[field: FieldOffset(Offset = "0x10")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849AE4", Offset = "0x849AE4")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x849AE4", Offset = "0x849AE4")]
		public BaseTemplatePanel Dialog
		{
			[Token(Token = "0x6002AC6")]
			[Address(RVA = "0xA572BC", Offset = "0xA572BC", VA = "0xA572BC")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849B5C", Offset = "0x849B5C")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002AC7")]
			[Address(RVA = "0xA572C4", Offset = "0xA572C4", VA = "0xA572C4")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849B6C", Offset = "0x849B6C")]
			internal set
			{
			}
		}

		[Token(Token = "0x17000465")]
		[field: Token(Token = "0x400277A")]
		[field: FieldOffset(Offset = "0x18")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849B20", Offset = "0x849B20")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x849B20", Offset = "0x849B20")]
		public bool IsDone
		{
			[Token(Token = "0x6002AC8")]
			[Address(RVA = "0xA572CC", Offset = "0xA572CC", VA = "0xA572CC")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849B7C", Offset = "0x849B7C")]
			get
			{
				return default;
			}
			[Token(Token = "0x6002AC9")]
			[Address(RVA = "0xA572D4", Offset = "0xA572D4", VA = "0xA572D4")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849B8C", Offset = "0x849B8C")]
			internal set
			{
			}
		}

		[Token(Token = "0x17000466")]
		public object Current
		{
			[Token(Token = "0x6002ACA")]
			[Address(RVA = "0xA572E0", Offset = "0xA572E0", VA = "0xA572E0", Slot = "4")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6002AC5")]
		[Address(RVA = "0xA572B4", Offset = "0xA572B4", VA = "0xA572B4")]
		public RequestDialogAsync()
		{
		}

		[Token(Token = "0x6002ACB")]
		[Address(RVA = "0xA572E8", Offset = "0xA572E8", VA = "0xA572E8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6002ACC")]
		[Address(RVA = "0xA572F8", Offset = "0xA572F8", VA = "0xA572F8", Slot = "6")]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4002771")]
	public const int SYSTEM = -989507;

	[Token(Token = "0x4002772")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[AttributeAttribute(Name = "AllowSceneObjectAttribute", RVA = "0x849A98", Offset = "0x849A98")]
	private TemplatePanelsFactory TemplatePanelFactory;

	[Token(Token = "0x4002773")]
	[FieldOffset(Offset = "0x20")]
	private TemplatePanelsFactory _templatePanelFactory;

	[Token(Token = "0x4002774")]
	[FieldOffset(Offset = "0x28")]
	private TemplatePanelsQueues _templateQueues;

	[Token(Token = "0x4002775")]
	[FieldOffset(Offset = "0x30")]
	private TemplateToastPanel _currentToastPanel;

	[Token(Token = "0x4002776")]
	[FieldOffset(Offset = "0x38")]
	private MinPriorityQueue<BaseTemplatePanel, int> _basicQueue;

	[Token(Token = "0x4002777")]
	[FieldOffset(Offset = "0x40")]
	private MinPriorityQueue<BaseTemplatePanel, int> _toastQueue;

	[Token(Token = "0x4002778")]
	[FieldOffset(Offset = "0x48")]
	private MinPriorityQueue<BaseTemplatePanel, int> _systemQueue;

	[Token(Token = "0x1700045E")]
	public TemplateToastPanel CurrentToastPanel
	{
		[Token(Token = "0x6002AB8")]
		[Address(RVA = "0xA5646C", Offset = "0xA5646C", VA = "0xA5646C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700045F")]
	public BaseTemplatePanel CurrentPopupPanel
	{
		[Token(Token = "0x6002AB9")]
		[Address(RVA = "0xA42320", Offset = "0xA42320", VA = "0xA42320")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000460")]
	public BaseTemplatePanel CurrentSystemPanel
	{
		[Token(Token = "0x6002ABA")]
		[Address(RVA = "0xA565E8", Offset = "0xA565E8", VA = "0xA565E8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000461")]
	public bool HasActivePopup
	{
		[Token(Token = "0x6002ABB")]
		[Address(RVA = "0xA56580", Offset = "0xA56580", VA = "0xA56580")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000462")]
	public bool HasActiveToast
	{
		[Token(Token = "0x6002ABC")]
		[Address(RVA = "0xA56518", Offset = "0xA56518", VA = "0xA56518")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000463")]
	public bool HasActiveSystem
	{
		[Token(Token = "0x6002ABD")]
		[Address(RVA = "0xA5665C", Offset = "0xA5665C", VA = "0xA5665C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6002AB5")]
	[Address(RVA = "0xA56050", Offset = "0xA56050", VA = "0xA56050")]
	public TemplatePanelManager()
	{
	}

	[Token(Token = "0x6002AB6")]
	[Address(RVA = "0xA560F8", Offset = "0xA560F8", VA = "0xA560F8")]
	public RequestDialogAsync LoadDialog(string name, SoftReference reference, Context context)
	{
		return null;
	}

	[Token(Token = "0x6002AB7")]
	[Address(RVA = "0xA562AC", Offset = "0xA562AC", VA = "0xA562AC")]
	public void UnloadDialog(string name)
	{
	}

	[Token(Token = "0x6002ABE")]
	[Address(RVA = "0xA566C4", Offset = "0xA566C4", VA = "0xA566C4")]
	private void Start()
	{
	}

	[Token(Token = "0x6002ABF")]
	public T CreatePanel<T>(int priority) where T : BaseTemplatePanel
	{
		return null;
	}

	[Token(Token = "0x6002AC0")]
	[Address(RVA = "0xA429B8", Offset = "0xA429B8", VA = "0xA429B8")]
	public UnityEngine.Object CreatePanel(Type panelType, int priority)
	{
		return null;
	}

	[Token(Token = "0x6002AC1")]
	[Address(RVA = "0xA56A44", Offset = "0xA56A44", VA = "0xA56A44")]
	public void AddToQueue(BaseTemplatePanel panel, int priority)
	{
	}

	[Token(Token = "0x6002AC2")]
	[Address(RVA = "0xA3F6E8", Offset = "0xA3F6E8", VA = "0xA3F6E8")]
	public void DeletePanel(BaseTemplatePanel panel)
	{
	}

	[Token(Token = "0x6002AC3")]
	[Address(RVA = "0xA570F8", Offset = "0xA570F8", VA = "0xA570F8")]
	public void ClearPanels(BaseTemplatePanel.TemplatePanelType panelType)
	{
	}

	[Token(Token = "0x6002AC4")]
	[Address(RVA = "0xA57224", Offset = "0xA57224", VA = "0xA57224")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849AD4", Offset = "0x849AD4")]
	private void _003CDeletePanel_003Em__0()
	{
	}
}
