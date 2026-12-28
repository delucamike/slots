using System;
using Il2CppDummyDll;
using UnityEngine.Events;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000089")]
[AttributeAttribute(Name = "AddComponentMenu", RVA = "0x817F44", Offset = "0x817F44")]
[AttributeAttribute(Name = "HelpURLAttribute", RVA = "0x817F44", Offset = "0x817F44")]
public class IAPListener : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x200008A")]
	public class OnPurchaseCompletedEvent : UnityEvent<Product>
	{
		[Token(Token = "0x6000365")]
		[Address(RVA = "0x19C56E4", Offset = "0x19C56E4", VA = "0x19C56E4")]
		public OnPurchaseCompletedEvent()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200008B")]
	public class OnPurchaseFailedEvent : UnityEvent<Product, PurchaseFailureReason>
	{
		[Token(Token = "0x6000366")]
		[Address(RVA = "0x19C5734", Offset = "0x19C5734", VA = "0x19C5734")]
		public OnPurchaseFailedEvent()
		{
		}
	}

	[Token(Token = "0x4000203")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x817FA4", Offset = "0x817FA4")]
	public bool consumePurchase;

	[Token(Token = "0x4000204")]
	[FieldOffset(Offset = "0x19")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x817FDC", Offset = "0x817FDC")]
	public bool dontDestroyOnLoad;

	[Token(Token = "0x4000205")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x818014", Offset = "0x818014")]
	public OnPurchaseCompletedEvent onPurchaseComplete;

	[Token(Token = "0x4000206")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x81804C", Offset = "0x81804C")]
	public OnPurchaseFailedEvent onPurchaseFailed;

	[Token(Token = "0x6000360")]
	[Address(RVA = "0x19C5598", Offset = "0x19C5598", VA = "0x19C5598")]
	public IAPListener()
	{
	}

	[Token(Token = "0x6000361")]
	[Address(RVA = "0x19C55A8", Offset = "0x19C55A8", VA = "0x19C55A8")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000362")]
	[Address(RVA = "0x19C566C", Offset = "0x19C566C", VA = "0x19C566C")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000363")]
	[Address(RVA = "0x19C4F50", Offset = "0x19C4F50", VA = "0x19C4F50")]
	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e)
	{
		return default;
	}

	[Token(Token = "0x6000364")]
	[Address(RVA = "0x19C5380", Offset = "0x19C5380", VA = "0x19C5380")]
	public void OnPurchaseFailed(Product product, PurchaseFailureReason reason)
	{
	}
}
