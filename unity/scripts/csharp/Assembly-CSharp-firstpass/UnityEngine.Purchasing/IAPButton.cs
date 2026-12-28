using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UnityEngine.Purchasing;

[Token(Token = "0x200007E")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x817C48", Offset = "0x817C48")]
[AttributeAttribute(Name = "AddComponentMenu", RVA = "0x817C48", Offset = "0x817C48")]
[AttributeAttribute(Name = "HelpURLAttribute", RVA = "0x817C48", Offset = "0x817C48")]
public class IAPButton : MonoBehaviour
{
	[Token(Token = "0x200007F")]
	public enum ButtonType
	{
		[Token(Token = "0x40001D2")]
		Purchase,
		[Token(Token = "0x40001D3")]
		Restore
	}

	[Serializable]
	[Token(Token = "0x2000080")]
	public class OnPurchaseCompletedEvent : UnityEvent<Product>
	{
		[Token(Token = "0x6000328")]
		[Address(RVA = "0x19C54F8", Offset = "0x19C54F8", VA = "0x19C54F8")]
		public OnPurchaseCompletedEvent()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000081")]
	public class OnPurchaseFailedEvent : UnityEvent<Product, PurchaseFailureReason>
	{
		[Token(Token = "0x6000329")]
		[Address(RVA = "0x19C5548", Offset = "0x19C5548", VA = "0x19C5548")]
		public OnPurchaseFailedEvent()
		{
		}
	}

	[Token(Token = "0x2000082")]
	public class IAPButtonStoreManager : IStoreListener
	{
		[Token(Token = "0x40001D4")]
		[FieldOffset(Offset = "0x0")]
		private static IAPButtonStoreManager instance;

		[Token(Token = "0x40001D5")]
		[FieldOffset(Offset = "0x10")]
		private ProductCatalog catalog;

		[Token(Token = "0x40001D6")]
		[FieldOffset(Offset = "0x18")]
		private List<IAPButton> activeButtons;

		[Token(Token = "0x40001D7")]
		[FieldOffset(Offset = "0x20")]
		private IAPListener m_Listener;

		[Token(Token = "0x40001D8")]
		[FieldOffset(Offset = "0x28")]
		protected IStoreController controller;

		[Token(Token = "0x40001D9")]
		[FieldOffset(Offset = "0x30")]
		protected IExtensionProvider extensions;

		[Token(Token = "0x17000081")]
		public static IAPButtonStoreManager Instance
		{
			[Token(Token = "0x600032B")]
			[Address(RVA = "0x19C29B0", Offset = "0x19C29B0", VA = "0x19C29B0")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000082")]
		public IStoreController StoreController
		{
			[Token(Token = "0x600032C")]
			[Address(RVA = "0x19C48D8", Offset = "0x19C48D8", VA = "0x19C48D8")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000083")]
		public IExtensionProvider ExtensionProvider
		{
			[Token(Token = "0x600032D")]
			[Address(RVA = "0x19C3BF8", Offset = "0x19C3BF8", VA = "0x19C3BF8")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600032A")]
		[Address(RVA = "0x19C4110", Offset = "0x19C4110", VA = "0x19C4110")]
		private IAPButtonStoreManager()
		{
		}

		[Token(Token = "0x600032E")]
		[Address(RVA = "0x19C2A18", Offset = "0x19C2A18", VA = "0x19C2A18")]
		public bool HasProductInCatalog(string productID)
		{
			return default;
		}

		[Token(Token = "0x600032F")]
		[Address(RVA = "0x19C3F50", Offset = "0x19C3F50", VA = "0x19C3F50")]
		public Product GetProduct(string productID)
		{
			return null;
		}

		[Token(Token = "0x6000330")]
		[Address(RVA = "0x19C2D90", Offset = "0x19C2D90", VA = "0x19C2D90")]
		public void AddButton(IAPButton button)
		{
		}

		[Token(Token = "0x6000331")]
		[Address(RVA = "0x19C30B8", Offset = "0x19C30B8", VA = "0x19C30B8")]
		public void RemoveButton(IAPButton button)
		{
		}

		[Token(Token = "0x6000332")]
		[Address(RVA = "0x19C48E0", Offset = "0x19C48E0", VA = "0x19C48E0")]
		public void AddListener(IAPListener listener)
		{
		}

		[Token(Token = "0x6000333")]
		[Address(RVA = "0x19C49A4", Offset = "0x19C49A4", VA = "0x19C49A4")]
		public void RemoveListener(IAPListener listener)
		{
		}

		[Token(Token = "0x6000334")]
		[Address(RVA = "0x19C322C", Offset = "0x19C322C", VA = "0x19C322C")]
		public void InitiatePurchase(string productID)
		{
		}

		[Token(Token = "0x6000335")]
		[Address(RVA = "0x19C4A30", Offset = "0x19C4A30", VA = "0x19C4A30", Slot = "7")]
		public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
		{
		}

		[Token(Token = "0x6000336")]
		[Address(RVA = "0x19C4B44", Offset = "0x19C4B44", VA = "0x19C4B44", Slot = "4")]
		public void OnInitializeFailed(InitializationFailureReason error)
		{
		}

		[Token(Token = "0x6000337")]
		[Address(RVA = "0x19C4C4C", Offset = "0x19C4C4C", VA = "0x19C4C4C", Slot = "5")]
		public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e)
		{
			return default;
		}

		[Token(Token = "0x6000338")]
		[Address(RVA = "0x19C50A8", Offset = "0x19C50A8", VA = "0x19C50A8", Slot = "6")]
		public void OnPurchaseFailed(Product product, PurchaseFailureReason reason)
		{
		}
	}

	[Token(Token = "0x40001C9")]
	[FieldOffset(Offset = "0x18")]
	[HideInInspector]
	public string productId;

	[Token(Token = "0x40001CA")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x817D04", Offset = "0x817D04")]
	public ButtonType buttonType;

	[Token(Token = "0x40001CB")]
	[FieldOffset(Offset = "0x24")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x817D3C", Offset = "0x817D3C")]
	public bool consumePurchase;

	[Token(Token = "0x40001CC")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x817D74", Offset = "0x817D74")]
	public OnPurchaseCompletedEvent onPurchaseComplete;

	[Token(Token = "0x40001CD")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x817DAC", Offset = "0x817DAC")]
	public OnPurchaseFailedEvent onPurchaseFailed;

	[Token(Token = "0x40001CE")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x817DE4", Offset = "0x817DE4")]
	public Text titleText;

	[Token(Token = "0x40001CF")]
	[FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x817E1C", Offset = "0x817E1C")]
	public Text descriptionText;

	[Token(Token = "0x40001D0")]
	[FieldOffset(Offset = "0x48")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x817E54", Offset = "0x817E54")]
	public Text priceText;

	[Token(Token = "0x600031D")]
	[Address(RVA = "0x19C26B4", Offset = "0x19C26B4", VA = "0x19C26B4")]
	public IAPButton()
	{
	}

	[Token(Token = "0x600031E")]
	[Address(RVA = "0x19C26C4", Offset = "0x19C26C4", VA = "0x19C26C4")]
	private void Start()
	{
	}

	[Token(Token = "0x600031F")]
	[Address(RVA = "0x19C2CFC", Offset = "0x19C2CFC", VA = "0x19C2CFC")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000320")]
	[Address(RVA = "0x19C302C", Offset = "0x19C302C", VA = "0x19C302C")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000321")]
	[Address(RVA = "0x19C3124", Offset = "0x19C3124", VA = "0x19C3124")]
	private void PurchaseProduct()
	{
	}

	[Token(Token = "0x6000322")]
	[Address(RVA = "0x19C3440", Offset = "0x19C3440", VA = "0x19C3440")]
	private void Restore()
	{
	}

	[Token(Token = "0x6000323")]
	[Address(RVA = "0x19C3C00", Offset = "0x19C3C00", VA = "0x19C3C00")]
	private void OnTransactionsRestored(bool success)
	{
	}

	[Token(Token = "0x6000324")]
	[Address(RVA = "0x19C3CE0", Offset = "0x19C3CE0", VA = "0x19C3CE0")]
	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e)
	{
		return default;
	}

	[Token(Token = "0x6000325")]
	[Address(RVA = "0x19C3E38", Offset = "0x19C3E38", VA = "0x19C3E38")]
	public void OnPurchaseFailed(Product product, PurchaseFailureReason reason)
	{
	}

	[Token(Token = "0x6000326")]
	[Address(RVA = "0x19C2DFC", Offset = "0x19C2DFC", VA = "0x19C2DFC")]
	private void UpdateText()
	{
	}

	[Token(Token = "0x6000327")]
	[Address(RVA = "0x19C40E0", Offset = "0x19C40E0", VA = "0x19C40E0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x817E8C", Offset = "0x817E8C")]
	private void _003CRestore_003Em__0(RestoreTransactionIDState restoreTransactionIDState)
	{
	}
}
