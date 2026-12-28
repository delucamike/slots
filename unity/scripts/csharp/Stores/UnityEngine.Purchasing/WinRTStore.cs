using System.Collections.ObjectModel;
using Il2CppDummyDll;
using Uniject;
using UnityEngine.Purchasing.Default;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000043")]
internal class WinRTStore : AbstractStore, IWindowsIAPCallback, IMicrosoftExtensions, IStoreExtension
{
	[Token(Token = "0x40000B6")]
	[FieldOffset(Offset = "0x10")]
	private IWindowsIAP win8;

	[Token(Token = "0x40000B7")]
	[FieldOffset(Offset = "0x18")]
	private IStoreCallback callback;

	[Token(Token = "0x40000B8")]
	[FieldOffset(Offset = "0x20")]
	private IUtil util;

	[Token(Token = "0x40000B9")]
	[FieldOffset(Offset = "0x28")]
	private ILogger logger;

	[Token(Token = "0x40000BA")]
	[FieldOffset(Offset = "0x30")]
	private bool m_CanReceivePurchases;

	[Token(Token = "0x60000DB")]
	[Address(RVA = "0x19AB6C4", Offset = "0x19AB6C4", VA = "0x19AB6C4")]
	public WinRTStore(IWindowsIAP win8, IUtil util, ILogger logger)
	{
	}

	[Token(Token = "0x60000DC")]
	[Address(RVA = "0x19AB6BC", Offset = "0x19AB6BC", VA = "0x19AB6BC")]
	public void SetWindowsIAP(IWindowsIAP iap)
	{
	}

	[Token(Token = "0x60000DD")]
	[Address(RVA = "0x19AFBE8", Offset = "0x19AFBE8", VA = "0x19AFBE8", Slot = "8")]
	public override void Initialize(IStoreCallback biller)
	{
	}

	[Token(Token = "0x60000DE")]
	[Address(RVA = "0x19AFBF0", Offset = "0x19AFBF0", VA = "0x19AFBF0", Slot = "9")]
	public override void RetrieveProducts(ReadOnlyCollection<ProductDefinition> productDefs)
	{
	}

	[Token(Token = "0x60000DF")]
	[Address(RVA = "0x19AFF74", Offset = "0x19AFF74", VA = "0x19AFF74", Slot = "11")]
	public override void FinishTransaction(ProductDefinition product, string transactionId)
	{
	}

	[Token(Token = "0x60000E0")]
	[Address(RVA = "0x19AFE40", Offset = "0x19AFE40", VA = "0x19AFE40")]
	private void init(int delay)
	{
	}

	[Token(Token = "0x60000E1")]
	[Address(RVA = "0x19B0038", Offset = "0x19B0038", VA = "0x19B0038", Slot = "10")]
	public override void Purchase(ProductDefinition product, string developerPayload)
	{
	}

	[Token(Token = "0x60000E2")]
	[Address(RVA = "0x19B0114", Offset = "0x19B0114", VA = "0x19B0114")]
	public void restoreTransactions(bool pausing)
	{
	}

	[Token(Token = "0x60000E3")]
	[Address(RVA = "0x19B01F8", Offset = "0x19B01F8", VA = "0x19B01F8", Slot = "12")]
	public void RestoreTransactions()
	{
	}
}
