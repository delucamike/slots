using System;
using Il2CppDummyDll;
using Uniject;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000038")]
internal class AppleStoreImpl : JSONStore, IAppleExtensions, IStoreExtension, IAppleConfiguration, IStoreConfiguration
{
	[Token(Token = "0x400009D")]
	[FieldOffset(Offset = "0x28")]
	private Action<Product> m_DeferredCallback;

	[Token(Token = "0x400009E")]
	[FieldOffset(Offset = "0x30")]
	private Action m_RefreshReceiptError;

	[Token(Token = "0x400009F")]
	[FieldOffset(Offset = "0x38")]
	private Action<string> m_RefreshReceiptSuccess;

	[Token(Token = "0x40000A0")]
	[FieldOffset(Offset = "0x40")]
	private Action<bool> m_RestoreCallback;

	[Token(Token = "0x40000A1")]
	[FieldOffset(Offset = "0x48")]
	private UnityEngine.Purchasing.INativeAppleStore m_Native;

	[Token(Token = "0x40000A2")]
	[FieldOffset(Offset = "0x0")]
	private static IUtil util;

	[Token(Token = "0x40000A3")]
	[FieldOffset(Offset = "0x8")]
	private static AppleStoreImpl instance;

	[Token(Token = "0x60000C1")]
	[Address(RVA = "0x1998DE4", Offset = "0x1998DE4", VA = "0x1998DE4")]
	public AppleStoreImpl(IUtil util)
	{
	}

	[Token(Token = "0x60000C2")]
	[Address(RVA = "0x1998E6C", Offset = "0x1998E6C", VA = "0x1998E6C")]
	public void SetNativeStore(UnityEngine.Purchasing.INativeAppleStore apple)
	{
	}

	[Token(Token = "0x60000C3")]
	[Address(RVA = "0x1998F68", Offset = "0x1998F68", VA = "0x1998F68", Slot = "16")]
	public override void OnProductsRetrieved(string json)
	{
	}

	[Token(Token = "0x60000C4")]
	[Address(RVA = "0x1999A48", Offset = "0x1999A48", VA = "0x1999A48", Slot = "17")]
	public void RestoreTransactions(Action<bool> callback)
	{
	}

	[Token(Token = "0x60000C5")]
	[Address(RVA = "0x1999B0C", Offset = "0x1999B0C", VA = "0x1999B0C", Slot = "18")]
	public void RegisterPurchaseDeferredListener(Action<Product> callback)
	{
	}

	[Token(Token = "0x60000C6")]
	[Address(RVA = "0x1999B14", Offset = "0x1999B14", VA = "0x1999B14")]
	public void OnPurchaseDeferred(string productId)
	{
	}

	[Token(Token = "0x60000C7")]
	[Address(RVA = "0x1999C30", Offset = "0x1999C30", VA = "0x1999C30")]
	public void OnTransactionsRestoredSuccess()
	{
	}

	[Token(Token = "0x60000C8")]
	[Address(RVA = "0x1999C94", Offset = "0x1999C94", VA = "0x1999C94")]
	public void OnTransactionsRestoredFail(string error)
	{
	}

	[Token(Token = "0x60000C9")]
	[Address(RVA = "0x1999CF8", Offset = "0x1999CF8", VA = "0x1999CF8")]
	public void OnAppReceiptRetrieved(string receipt)
	{
	}

	[Token(Token = "0x60000CA")]
	[Address(RVA = "0x1999D70", Offset = "0x1999D70", VA = "0x1999D70")]
	public void OnAppReceiptRefreshedFailed()
	{
	}

	[Token(Token = "0x60000CB")]
	[Address(RVA = "0x1998C78", Offset = "0x1998C78", VA = "0x1998C78")]
	[AttributeAttribute(Name = "MonoPInvokeCallbackAttribute", RVA = "0x810D90", Offset = "0x810D90")]
	private static void MessageCallback(string subject, string payload, string receipt, string transactionId)
	{
	}

	[Token(Token = "0x60000CC")]
	[Address(RVA = "0x1999D8C", Offset = "0x1999D8C", VA = "0x1999D8C")]
	private void ProcessMessage(string subject, string payload, string receipt, string transactionId)
	{
	}
}
