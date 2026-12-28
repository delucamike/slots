using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Il2CppDummyDll;
using UnityEngine.ChannelPurchase;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000032")]
internal class UnityChannelBindings : IPurchaseListener, INativeUnityChannelStore
{
	[Token(Token = "0x400008C")]
	[FieldOffset(Offset = "0x10")]
	protected Action<bool, string> m_PurchaseCallback;

	[Token(Token = "0x400008D")]
	[FieldOffset(Offset = "0x18")]
	protected string m_PurchaseGuid;

	[Token(Token = "0x400008E")]
	[FieldOffset(Offset = "0x20")]
	protected Dictionary<string, List<Action<bool, string, string>>> m_ValidateCallbacks;

	[Token(Token = "0x400008F")]
	[FieldOffset(Offset = "0x28")]
	protected Dictionary<string, List<Action<bool, string, string>>> m_PurchaseConfirmCallbacks;

	[Token(Token = "0x600009D")]
	[Address(RVA = "0x19AD8BC", Offset = "0x19AD8BC", VA = "0x19AD8BC", Slot = "4")]
	public void OnPurchase(PurchaseInfo purchaseInfo)
	{
	}

	[Token(Token = "0x600009E")]
	[Address(RVA = "0x19ADA7C", Offset = "0x19ADA7C", VA = "0x19ADA7C", Slot = "5")]
	public void OnPurchaseFailed(string message, PurchaseInfo purchaseInfo)
	{
	}

	[Token(Token = "0x600009F")]
	[Address(RVA = "0x19ADB98", Offset = "0x19ADB98", VA = "0x19ADB98", Slot = "6")]
	public void OnPurchaseRepeated(string productCode)
	{
	}

	[Token(Token = "0x60000A0")]
	[Address(RVA = "0x19ADCC4", Offset = "0x19ADCC4", VA = "0x19ADCC4", Slot = "9")]
	public void OnPurchaseConfirm(string transactionId)
	{
	}

	[Token(Token = "0x60000A1")]
	[Address(RVA = "0x19ADD38", Offset = "0x19ADD38", VA = "0x19ADD38", Slot = "10")]
	public void OnPurchaseConfirmFailed(string transactionId, string message)
	{
	}

	[Token(Token = "0x60000A2")]
	[Address(RVA = "0x19ADD2C", Offset = "0x19ADD2C", VA = "0x19ADD2C")]
	protected void OnPurchaseConfirmCallbackDispatcher(string transactionId, bool result, string param1, string param2)
	{
	}

	[Token(Token = "0x60000A3")]
	[Address(RVA = "0x19ADF14", Offset = "0x19ADF14", VA = "0x19ADF14", Slot = "7")]
	public void OnReceiptValidate(ReceiptInfo receiptInfo)
	{
	}

	[Token(Token = "0x60000A4")]
	[Address(RVA = "0x19ADFBC", Offset = "0x19ADFBC", VA = "0x19ADFBC", Slot = "8")]
	public void OnReceiptValidateFailed(string transactionId, string message)
	{
	}

	[Token(Token = "0x60000A5")]
	[Address(RVA = "0x19ADFB0", Offset = "0x19ADFB0", VA = "0x19ADFB0")]
	protected void OnReceiptValidateCallbackDispatcher(string transactionId, bool result, string param1, string param2)
	{
	}

	[Token(Token = "0x60000A6")]
	[Address(RVA = "0x19ADD50", Offset = "0x19ADD50", VA = "0x19ADD50")]
	protected void OnResponseCallbackDispatcher(string transactionId, bool result, string param1, string param2, Dictionary<string, List<Action<bool, string, string>>> callbackDictionary)
	{
	}

	[Token(Token = "0x60000A7")]
	[Address(RVA = "0x19ADFD4", Offset = "0x19ADFD4", VA = "0x19ADFD4", Slot = "11")]
	public void Purchase(string productId, Action<bool, string> callback)
	{
	}

	[Token(Token = "0x60000A8")]
	[Address(RVA = "0x19AE0E4", Offset = "0x19AE0E4", VA = "0x19AE0E4", Slot = "12")]
	public void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products, Action<bool, string> callback)
	{
	}

	[Token(Token = "0x60000A9")]
	[Address(RVA = "0x19AE810", Offset = "0x19AE810", VA = "0x19AE810", Slot = "13")]
	public void ValidateReceipt(string transactionId, Action<bool, string, string> callback)
	{
	}

	[Token(Token = "0x60000AA")]
	[Address(RVA = "0x19AE8FC", Offset = "0x19AE8FC", VA = "0x19AE8FC")]
	protected void RequestUniquely(string transactionId, Action<bool, string, string> callback, Dictionary<string, List<Action<bool, string, string>>> callbackDictionary, Action requestAction)
	{
	}

	[Token(Token = "0x60000AB")]
	[Address(RVA = "0x19AEAD0", Offset = "0x19AEAD0", VA = "0x19AEAD0", Slot = "14")]
	public void RetrieveProducts(string json)
	{
	}

	[Token(Token = "0x60000AC")]
	[Address(RVA = "0x19AEB34", Offset = "0x19AEB34", VA = "0x19AEB34", Slot = "15")]
	public void Purchase(string productJSON, string developerPayload)
	{
	}

	[Token(Token = "0x60000AD")]
	[Address(RVA = "0x19AEB98", Offset = "0x19AEB98", VA = "0x19AEB98", Slot = "16")]
	public void FinishTransaction(string productJSON, string transactionID)
	{
	}

	[Token(Token = "0x60000AE")]
	[Address(RVA = "0x19AD950", Offset = "0x19AD950", VA = "0x19AD950")]
	internal static Dictionary<string, string> PurchaseInfoToDictionary(PurchaseInfo purchaseInfo)
	{
		return null;
	}

	[Token(Token = "0x60000AF")]
	[Address(RVA = "0x19A88E0", Offset = "0x19A88E0", VA = "0x19A88E0")]
	public UnityChannelBindings()
	{
	}
}
