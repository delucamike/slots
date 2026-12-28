using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using MirrorsPlayer;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20003EC")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x8382E8", Offset = "0x8382E8")]
public class QuickAccessButtons : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20003ED")]
	public class EventButtonTemplate
	{
		[Token(Token = "0x4001756")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public PopupData.PopupType EventType;

		[Token(Token = "0x4001757")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public GameObject EventButtonPrefab;

		[Token(Token = "0x6001869")]
		[Address(RVA = "0x99982C", Offset = "0x99982C", VA = "0x99982C")]
		public EventButtonTemplate()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20003EE")]
	public class EventButtonPriority
	{
		[Token(Token = "0x4001758")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public PopupData.PopupType EventType;

		[Token(Token = "0x4001759")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
		[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x838444", Offset = "0x838444")]
		public int Order;

		[Token(Token = "0x600186A")]
		[Address(RVA = "0x999824", Offset = "0x999824", VA = "0x999824")]
		public EventButtonPriority()
		{
		}
	}

	[Token(Token = "0x2000CDF")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83848C", Offset = "0x83848C")]
	private sealed class _003CLoadIconsAsync_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400404B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal Image iconSprite;

		[Token(Token = "0x400404C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal SoftReference iconRef;

		[Token(Token = "0x400404D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal SoftReference.ResourceAsyncRequest _003Crequest_003E__0;

		[Token(Token = "0x400404E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x400404F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4004050")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000C17")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600547E")]
			[Address(RVA = "0x99974C", Offset = "0x99974C", VA = "0x99974C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C18")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600547F")]
			[Address(RVA = "0x999754", Offset = "0x999754", VA = "0x999754", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600547C")]
		[Address(RVA = "0x998550", Offset = "0x998550", VA = "0x998550")]
		[DebuggerHidden]
		public _003CLoadIconsAsync_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600547D")]
		[Address(RVA = "0x9995E4", Offset = "0x9995E4", VA = "0x9995E4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005480")]
		[Address(RVA = "0x99975C", Offset = "0x99975C", VA = "0x99975C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005481")]
		[Address(RVA = "0x999770", Offset = "0x999770", VA = "0x999770", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001745")]
	private const string _kNoInternetTitleId = "Popup_NoConnection_title";

	[Token(Token = "0x4001746")]
	private const string _kNoInternetDescriptionId = "Popup_NoConnection_desc";

	[Token(Token = "0x4001747")]
	private const string _kBtnOk = "btn_ok";

	[Token(Token = "0x4001748")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	[SerializeField]
	private EventButtonTemplate[] _customEventBtnTemplates;

	[Token(Token = "0x4001749")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	[SerializeField]
	private GameObject _defaultEventButton;

	[Token(Token = "0x400174A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x83836C", Offset = "0x83836C")]
	[SerializeField]
	private EventButtonPriority[] _customEventBtnsOrder;

	[Token(Token = "0x400174B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	[SerializeField]
	private int _numberOfStaticButtons;

	[Token(Token = "0x400174C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	[SerializeField]
	private GameObject _facebookButton;

	[Token(Token = "0x400174D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	[SerializeField]
	private GameObject _giftsButton;

	[Token(Token = "0x400174E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8383E8", Offset = "0x8383E8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8383E8", Offset = "0x8383E8")]
	private Action m_OnLayoutRebuilt;

	[Token(Token = "0x400174F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	private CollectionsPanel _collectionsPanel;

	[Token(Token = "0x4001750")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	private DailyChallengesPanel _dailyChallengesPanel;

	[Token(Token = "0x4001751")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	private bool _isLoggingIn;

	[Token(Token = "0x4001752")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x61")]
	private bool _layoutRebuildNeeded;

	[Token(Token = "0x4001753")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
	private Dictionary<string, EventHUDButton> _eventButtons;

	[Token(Token = "0x4001754")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
	private PopupData _popupData;

	[Token(Token = "0x4001755")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
	private RectTransform _rectTransform;

	[Token(Token = "0x140000AD")]
	public event Action OnLayoutRebuilt
	{
		[Token(Token = "0x6001854")]
		[Address(RVA = "0x996C90", Offset = "0x996C90", VA = "0x996C90")]
		add
		{
		}
		[Token(Token = "0x6001855")]
		[Address(RVA = "0x996D78", Offset = "0x996D78", VA = "0x996D78")]
		remove
		{
		}
	}

	[Token(Token = "0x6001853")]
	[Address(RVA = "0x996C18", Offset = "0x996C18", VA = "0x996C18")]
	public QuickAccessButtons()
	{
	}

	[Token(Token = "0x6001856")]
	[Address(RVA = "0x996E60", Offset = "0x996E60", VA = "0x996E60")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001857")]
	[Address(RVA = "0x9978DC", Offset = "0x9978DC", VA = "0x9978DC")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001858")]
	[Address(RVA = "0x997EB8", Offset = "0x997EB8", VA = "0x997EB8")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x6001859")]
	[Address(RVA = "0x997518", Offset = "0x997518", VA = "0x997518")]
	public void UpdateEventButtons(SpecialEventsData.SpecialEventDefinition eventDef)
	{
	}

	[Token(Token = "0x600185A")]
	[Address(RVA = "0x997F74", Offset = "0x997F74", VA = "0x997F74")]
	private void InstantiateButton(SpecialEventsData.SpecialEventDefinition eventDef, DateTime endTimeStamp, DynamicEventIconAsset spriteReference, [Optional] SerializedSpecialEventsData.StackedSpecialEventEffect effect)
	{
	}

	[Token(Token = "0x600185B")]
	[Address(RVA = "0x9984C4", Offset = "0x9984C4", VA = "0x9984C4")]
	[DebuggerHidden]
	private IEnumerator LoadIconsAsync(SoftReference iconRef, Image iconSprite)
	{
		return null;
	}

	[Token(Token = "0x600185C")]
	[Address(RVA = "0x998298", Offset = "0x998298", VA = "0x998298")]
	private GameObject GetEventPopupPerType(PopupData.PopupType popupType)
	{
		return null;
	}

	[Token(Token = "0x600185D")]
	[Address(RVA = "0x998398", Offset = "0x998398", VA = "0x998398")]
	private int GetButtonPriorityPerType(PopupData.PopupType popupType)
	{
		return default;
	}

	[Token(Token = "0x600185E")]
	[Address(RVA = "0x998568", Offset = "0x998568", VA = "0x998568")]
	public void RemoveExpiredEventButton(SpecialEvent specialEvent)
	{
	}

	[Token(Token = "0x600185F")]
	[Address(RVA = "0x99871C", Offset = "0x99871C", VA = "0x99871C")]
	public void ShowCollectionsPanel()
	{
	}

	[Token(Token = "0x6001860")]
	[Address(RVA = "0x9988C0", Offset = "0x9988C0", VA = "0x9988C0")]
	private void HideCollectionsPanel()
	{
	}

	[Token(Token = "0x6001861")]
	[Address(RVA = "0x9989C4", Offset = "0x9989C4", VA = "0x9989C4")]
	public void ShowDailyChallengesPanel()
	{
	}

	[Token(Token = "0x6001862")]
	[Address(RVA = "0x998B94", Offset = "0x998B94", VA = "0x998B94")]
	private void HideDailyChallengesPanel()
	{
	}

	[Token(Token = "0x6001863")]
	[Address(RVA = "0x998C2C", Offset = "0x998C2C", VA = "0x998C2C")]
	public void OnFacebookLogin()
	{
	}

	[Token(Token = "0x6001864")]
	[Address(RVA = "0x998CD8", Offset = "0x998CD8", VA = "0x998CD8")]
	public void ShowGiftPanel()
	{
	}

	[Token(Token = "0x6001865")]
	[Address(RVA = "0x998DFC", Offset = "0x998DFC", VA = "0x998DFC")]
	private void OnGetMessagesListDone(bool success, string tag, List<MessageData> messagesList, RequestErrorCode errorCode)
	{
	}

	[Token(Token = "0x6001866")]
	[Address(RVA = "0x997488", Offset = "0x997488", VA = "0x997488")]
	private void UpdateFacebookStatus(bool connected)
	{
	}

	[Token(Token = "0x6001867")]
	[Address(RVA = "0x9990E4", Offset = "0x9990E4", VA = "0x9990E4")]
	private void ShowNoInternetPopup()
	{
	}

	[Token(Token = "0x6001868")]
	[Address(RVA = "0x99956C", Offset = "0x99956C", VA = "0x99956C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x838434", Offset = "0x838434")]
	private void _003COnFacebookLogin_003Em__0(bool success)
	{
	}
}
