using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Token(Token = "0x2000448")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x83B8D0", Offset = "0x83B8D0")]
public class MinigameSalePanel : BaseShopPanel, IPopupDefinitionProvider, ISpecialEventDefinitionProvider
{
	[Serializable]
	[Token(Token = "0x2000449")]
	protected class TextLocalizer
	{
		[Token(Token = "0x40019CC")]
		[FieldOffset(Offset = "0x10")]
		public Text Text;

		[Token(Token = "0x40019CD")]
		[FieldOffset(Offset = "0x18")]
		public string LocalizationKey;

		[Token(Token = "0x6001AB1")]
		[Address(RVA = "0x18B7514", Offset = "0x18B7514", VA = "0x18B7514")]
		public TextLocalizer()
		{
		}
	}

	[Token(Token = "0x2000D29")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83BA88", Offset = "0x83BA88")]
	private sealed class _003CWaitAndDeletePanel_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40041C9")]
		[FieldOffset(Offset = "0x10")]
		internal MinigameSalePanel _0024this;

		[Token(Token = "0x40041CA")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40041CB")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40041CC")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000C7B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60055E6")]
			[Address(RVA = "0x18B748C", Offset = "0x18B748C", VA = "0x18B748C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C7C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60055E7")]
			[Address(RVA = "0x18B7494", Offset = "0x18B7494", VA = "0x18B7494", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60055E4")]
		[Address(RVA = "0x18B61A8", Offset = "0x18B61A8", VA = "0x18B61A8")]
		[DebuggerHidden]
		public _003CWaitAndDeletePanel_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60055E5")]
		[Address(RVA = "0x18B7270", Offset = "0x18B7270", VA = "0x18B7270", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60055E8")]
		[Address(RVA = "0x18B749C", Offset = "0x18B749C", VA = "0x18B749C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60055E9")]
		[Address(RVA = "0x18B74B0", Offset = "0x18B74B0", VA = "0x18B74B0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40019B9")]
	[FieldOffset(Offset = "0xE0")]
	public Button CloseButton;

	[Token(Token = "0x40019BA")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	private UnityEvent OnClose;

	[Token(Token = "0x40019BB")]
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	private TextLocalizer _priceText;

	[Token(Token = "0x40019BC")]
	[FieldOffset(Offset = "0xF8")]
	[SerializeField]
	private Text _loyaltyPointText;

	[Token(Token = "0x40019BD")]
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	protected TextLocalizer _minWinSale;

	[Token(Token = "0x40019BE")]
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	protected TextLocalizer _minWinResult;

	[Token(Token = "0x40019BF")]
	[FieldOffset(Offset = "0x110")]
	[SerializeField]
	protected Text _freebieValueText;

	[Token(Token = "0x40019C0")]
	[FieldOffset(Offset = "0x118")]
	[SerializeField]
	protected Text _maxWinText;

	[Token(Token = "0x40019C1")]
	[FieldOffset(Offset = "0x120")]
	protected bool _isPurchasing;

	[Token(Token = "0x40019C3")]
	[FieldOffset(Offset = "0x130")]
	private SpecialEvent.SpecialEventPopupDefinition _eventDefinition;

	[Token(Token = "0x40019C4")]
	[FieldOffset(Offset = "0x138")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83B9E0", Offset = "0x83B9E0")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83B9E0", Offset = "0x83B9E0")]
	private Action<SpecialEvent.SpecialEventPopupDefinition> m__onEventDefinitionProvided;

	[Token(Token = "0x40019C5")]
	[FieldOffset(Offset = "0x140")]
	private PopupData.PopupDefinition _popupDefinition;

	[Token(Token = "0x40019C6")]
	[FieldOffset(Offset = "0x180")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83BA1C", Offset = "0x83BA1C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83BA1C", Offset = "0x83BA1C")]
	private Action<PopupData.PopupDefinition> m__onPopupDefinitionProvided;

	[Token(Token = "0x40019C7")]
	[FieldOffset(Offset = "0x188")]
	private SimpleRoutine _routine;

	[Token(Token = "0x40019C8")]
	[FieldOffset(Offset = "0x190")]
	private bool _hasStartedClosing;

	[Token(Token = "0x40019C9")]
	[FieldOffset(Offset = "0x198")]
	private EventUIContent _eventUIContent;

	[Token(Token = "0x40019CA")]
	[FieldOffset(Offset = "0x1A0")]
	private string _minigameId;

	[Token(Token = "0x40019CB")]
	[FieldOffset(Offset = "0x1A8")]
	private IAPData.ProductInfo _productInfo;

	[Token(Token = "0x1700027C")]
	[field: Token(Token = "0x40019C2")]
	[field: FieldOffset(Offset = "0x128")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83B9A4", Offset = "0x83B9A4")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83B9A4", Offset = "0x83B9A4")]
	public MinigameBase Minigame
	{
		[Token(Token = "0x6001A95")]
		[Address(RVA = "0x18B5194", Offset = "0x18B5194", VA = "0x18B5194")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83BA58", Offset = "0x83BA58")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001A96")]
		[Address(RVA = "0x18B519C", Offset = "0x18B519C", VA = "0x18B519C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83BA68", Offset = "0x83BA68")]
		private set
		{
		}
	}

	[Token(Token = "0x140000BE")]
	private event Action<SpecialEvent.SpecialEventPopupDefinition> _onEventDefinitionProvided
	{
		[Token(Token = "0x6001A97")]
		[Address(RVA = "0x18B51A4", Offset = "0x18B51A4", VA = "0x18B51A4")]
		add
		{
		}
		[Token(Token = "0x6001A98")]
		[Address(RVA = "0x18B5290", Offset = "0x18B5290", VA = "0x18B5290")]
		remove
		{
		}
	}

	[Token(Token = "0x140000BF")]
	private event Action<PopupData.PopupDefinition> _onPopupDefinitionProvided
	{
		[Token(Token = "0x6001A9B")]
		[Address(RVA = "0x18B540C", Offset = "0x18B540C", VA = "0x18B540C")]
		add
		{
		}
		[Token(Token = "0x6001A9C")]
		[Address(RVA = "0x18B54F8", Offset = "0x18B54F8", VA = "0x18B54F8")]
		remove
		{
		}
	}

	[Token(Token = "0x6001A94")]
	[Address(RVA = "0x18B518C", Offset = "0x18B518C", VA = "0x18B518C")]
	public MinigameSalePanel()
	{
	}

	[Token(Token = "0x6001A99")]
	[Address(RVA = "0x18B537C", Offset = "0x18B537C", VA = "0x18B537C", Slot = "27")]
	public void AddEventDefinitionListener(Action<SpecialEvent.SpecialEventPopupDefinition> eventDefinitionListener)
	{
	}

	[Token(Token = "0x6001A9A")]
	[Address(RVA = "0x18B5408", Offset = "0x18B5408", VA = "0x18B5408", Slot = "28")]
	public void RemoveEventDefinitionListener(Action<SpecialEvent.SpecialEventPopupDefinition> eventDefinitionListener)
	{
	}

	[Token(Token = "0x6001A9D")]
	[Address(RVA = "0x18B55E4", Offset = "0x18B55E4", VA = "0x18B55E4", Slot = "25")]
	public void AddPopupDefinitionListener(Action<PopupData.PopupDefinition> popupDefinitionListener)
	{
	}

	[Token(Token = "0x6001A9E")]
	[Address(RVA = "0x18B56D8", Offset = "0x18B56D8", VA = "0x18B56D8", Slot = "26")]
	public void RemovePopupDefinitionListener(Action<PopupData.PopupDefinition> popupDefinitionListener)
	{
	}

	[Token(Token = "0x6001A9F")]
	[Address(RVA = "0x18B56DC", Offset = "0x18B56DC", VA = "0x18B56DC", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6001AA0")]
	[Address(RVA = "0x18B57A4", Offset = "0x18B57A4", VA = "0x18B57A4", Slot = "8")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6001AA1")]
	[Address(RVA = "0x18B5880", Offset = "0x18B5880", VA = "0x18B5880")]
	private void OnLoadScene(Scene oldScn, Scene newScn)
	{
	}

	[Token(Token = "0x6001AA2")]
	[Address(RVA = "0x18B599C", Offset = "0x18B599C", VA = "0x18B599C", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6001AA3")]
	[Address(RVA = "0x18B5B38", Offset = "0x18B5B38", VA = "0x18B5B38")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6001AA4")]
	[Address(RVA = "0x18B604C", Offset = "0x18B604C", VA = "0x18B604C", Slot = "29")]
	public virtual void Close()
	{
	}

	[Token(Token = "0x6001AA5")]
	[Address(RVA = "0x18B6050", Offset = "0x18B6050", VA = "0x18B6050")]
	private void ClosePanel()
	{
	}

	[Token(Token = "0x6001AA6")]
	[Address(RVA = "0x18B6154", Offset = "0x18B6154", VA = "0x18B6154", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001AA7")]
	[Address(RVA = "0x18B60E8", Offset = "0x18B60E8", VA = "0x18B60E8")]
	[DebuggerHidden]
	private IEnumerator WaitAndDeletePanel()
	{
		return null;
	}

	[Token(Token = "0x6001AA8")]
	[Address(RVA = "0x18B61B0", Offset = "0x18B61B0", VA = "0x18B61B0", Slot = "22")]
	public override void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition eventDef)
	{
	}

	[Token(Token = "0x6001AA9")]
	[Address(RVA = "0x18B6B2C", Offset = "0x18B6B2C", VA = "0x18B6B2C", Slot = "19")]
	public override List<SoftReference> GetAllSoftReferences()
	{
		return null;
	}

	[Token(Token = "0x6001AAA")]
	[Address(RVA = "0x18B6BE8", Offset = "0x18B6BE8", VA = "0x18B6BE8")]
	private void OnResumeMinigame()
	{
	}

	[Token(Token = "0x6001AAB")]
	[Address(RVA = "0x18B6CB4", Offset = "0x18B6CB4", VA = "0x18B6CB4")]
	private void UpdatePrice(UnityIAPManager.ProductsLoadingResult productsLoadResult)
	{
	}

	[Token(Token = "0x6001AAC")]
	[Address(RVA = "0x18B5C18", Offset = "0x18B5C18", VA = "0x18B5C18")]
	protected void SetUpProduct()
	{
	}

	[Token(Token = "0x6001AAD")]
	[Address(RVA = "0x18B6CC4", Offset = "0x18B6CC4", VA = "0x18B6CC4", Slot = "30")]
	public virtual void Purchase()
	{
	}

	[Token(Token = "0x6001AAE")]
	[Address(RVA = "0x18B704C", Offset = "0x18B704C", VA = "0x18B704C", Slot = "23")]
	protected override void OnPurchase(UnityIAPManager.PurchaseResult result)
	{
	}

	[Token(Token = "0x6001AAF")]
	[Address(RVA = "0x18B7074", Offset = "0x18B7074", VA = "0x18B7074")]
	protected string GetIdFromEventDef(PlayerFeedbackManager.PlayerFeedbackDefinition eventDef)
	{
		return null;
	}

	[Token(Token = "0x6001AB0")]
	[Address(RVA = "0x18B712C", Offset = "0x18B712C", VA = "0x18B712C")]
	protected bool IsEventActive(string eventEffectId)
	{
		return default;
	}
}
