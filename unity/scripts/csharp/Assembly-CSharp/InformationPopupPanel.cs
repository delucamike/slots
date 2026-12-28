using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200042E")]
public abstract class InformationPopupPanel<T> : BaseTemplatePanel, IPlayerFeedbackPanel, ISpecialEventDefinitionProvider, IPopupDefinitionProvider, IPopupCloser where T : BaseTemplatePanel
{
	[Token(Token = "0x2000D1A")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83ABBC", Offset = "0x83ABBC")]
	private sealed class _003CWaitAndDeletePanel_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400418D")]
		[FieldOffset(Offset = "0x0")]
		internal string actionId;

		[Token(Token = "0x400418E")]
		[FieldOffset(Offset = "0x0")]
		internal InformationPopupPanel<T> _0024this;

		[Token(Token = "0x400418F")]
		[FieldOffset(Offset = "0x0")]
		internal object _0024current;

		[Token(Token = "0x4004190")]
		[FieldOffset(Offset = "0x0")]
		internal bool _0024disposing;

		[Token(Token = "0x4004191")]
		[FieldOffset(Offset = "0x0")]
		internal int _0024PC;

		[Token(Token = "0x17000C65")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600559B")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C66")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600559C")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005599")]
		[DebuggerHidden]
		public _003CWaitAndDeletePanel_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600559A")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600559D")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600559E")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D1B")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83AC1C", Offset = "0x83AC1C")]
	private sealed class _003CWaitUntilCurrentDisplayedPopupIsThisOne_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004192")]
		[FieldOffset(Offset = "0x0")]
		internal InformationPopupPanel<T> _0024this;

		[Token(Token = "0x4004193")]
		[FieldOffset(Offset = "0x0")]
		internal object _0024current;

		[Token(Token = "0x4004194")]
		[FieldOffset(Offset = "0x0")]
		internal bool _0024disposing;

		[Token(Token = "0x4004195")]
		[FieldOffset(Offset = "0x0")]
		internal int _0024PC;

		[Token(Token = "0x17000C67")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60055A1")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C68")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60055A2")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600559F")]
		[DebuggerHidden]
		public _003CWaitUntilCurrentDisplayedPopupIsThisOne_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60055A0")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60055A3")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60055A4")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400190D")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	private string _endStateName;

	[Token(Token = "0x400190E")]
	[FieldOffset(Offset = "0x0")]
	public bool CanBeDismissed;

	[Token(Token = "0x400190F")]
	[FieldOffset(Offset = "0x0")]
	private SpecialEvent.SpecialEventPopupDefinition _eventPopupDefinition;

	[Token(Token = "0x4001910")]
	[FieldOffset(Offset = "0x0")]
	private PopupData.PopupDefinition _popupDefinition;

	[Token(Token = "0x4001911")]
	[FieldOffset(Offset = "0x0")]
	private Action _okCallback;

	[Token(Token = "0x4001912")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83AB24", Offset = "0x83AB24")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83AB24", Offset = "0x83AB24")]
	private Action<SpecialEvent.SpecialEventPopupDefinition> m__onEventDefinitionProvided;

	[Token(Token = "0x4001913")]
	[FieldOffset(Offset = "0x0")]
	private Action<string> _onClose;

	[Token(Token = "0x4001914")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83AB60", Offset = "0x83AB60")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83AB60", Offset = "0x83AB60")]
	private Action<PopupData.PopupDefinition> m__onPopupDefinitionProvided;

	[Token(Token = "0x4001915")]
	[FieldOffset(Offset = "0x0")]
	private bool _closing;

	[Token(Token = "0x4001916")]
	[FieldOffset(Offset = "0x0")]
	private SimpleRoutine _waitAndDeletePanelRoutine;

	[Token(Token = "0x17000278")]
	public SpecialEvent.SpecialEventPopupDefinition EventPopupDefinition
	{
		[Token(Token = "0x60019EB")]
		get
		{
			return null;
		}
		[Token(Token = "0x60019EC")]
		set
		{
		}
	}

	[Token(Token = "0x17000279")]
	public PopupData.PopupDefinition PopupDefinition
	{
		[Token(Token = "0x60019ED")]
		get
		{
			return default;
		}
		[Token(Token = "0x60019EE")]
		set
		{
		}
	}

	[Token(Token = "0x140000B5")]
	private event Action<SpecialEvent.SpecialEventPopupDefinition> _onEventDefinitionProvided
	{
		[Token(Token = "0x60019EF")]
		add
		{
		}
		[Token(Token = "0x60019F0")]
		remove
		{
		}
	}

	[Token(Token = "0x140000B6")]
	private event Action<PopupData.PopupDefinition> _onPopupDefinitionProvided
	{
		[Token(Token = "0x60019F3")]
		add
		{
		}
		[Token(Token = "0x60019F4")]
		remove
		{
		}
	}

	[Token(Token = "0x60019EA")]
	protected InformationPopupPanel()
	{
	}

	[Token(Token = "0x60019F1")]
	public void AddEventDefinitionListener(Action<SpecialEvent.SpecialEventPopupDefinition> eventDefinitionListener)
	{
	}

	[Token(Token = "0x60019F2")]
	public void RemoveEventDefinitionListener(Action<SpecialEvent.SpecialEventPopupDefinition> eventDefinitionListener)
	{
	}

	[Token(Token = "0x60019F5")]
	public void AddPopupDefinitionListener(Action<PopupData.PopupDefinition> popupDefinitionListener)
	{
	}

	[Token(Token = "0x60019F6")]
	public void RemovePopupDefinitionListener(Action<PopupData.PopupDefinition> popupDefinitionListener)
	{
	}

	[Token(Token = "0x60019F7")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x60019F8")]
	public virtual void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition populationInfo)
	{
	}

	[Token(Token = "0x60019F9")]
	public override List<SoftReference> GetAllSoftReferences()
	{
		return null;
	}

	[Token(Token = "0x60019FA")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x60019FB")]
	private void OnSpecialEventExpired(SpecialEvent specialEvent)
	{
	}

	[Token(Token = "0x60019FC")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60019FD")]
	public virtual void Close()
	{
	}

	[Token(Token = "0x60019FE")]
	public virtual void Close(string actionId)
	{
	}

	[Token(Token = "0x60019FF")]
	[DebuggerHidden]
	private IEnumerator WaitAndDeletePanel(string actionId)
	{
		return null;
	}

	[Token(Token = "0x6001A00")]
	[DebuggerHidden]
	private IEnumerator WaitUntilCurrentDisplayedPopupIsThisOne()
	{
		return null;
	}
}
