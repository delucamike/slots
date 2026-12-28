using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

[Token(Token = "0x200004B")]
internal class FakeStore : JSONStore, IFakeExtensions, IStoreExtension
{
	[Token(Token = "0x200004C")]
	protected enum DialogType
	{
		[Token(Token = "0x40000D1")]
		Purchase,
		[Token(Token = "0x40000D2")]
		RetrieveProducts
	}

	[Token(Token = "0x40000CB")]
	[FieldOffset(Offset = "0x28")]
	private IStoreCallback m_Biller;

	[Token(Token = "0x40000CC")]
	[FieldOffset(Offset = "0x30")]
	private List<string> m_PurchasedProducts;

	[Token(Token = "0x40000CD")]
	[FieldOffset(Offset = "0x38")]
	public bool purchaseCalled;

	[Token(Token = "0x40000CF")]
	[FieldOffset(Offset = "0x48")]
	public FakeStoreUIMode UIMode;

	[Token(Token = "0x17000016")]
	[field: Token(Token = "0x40000CE")]
	[field: FieldOffset(Offset = "0x40")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x810EFC", Offset = "0x810EFC")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x810EFC", Offset = "0x810EFC")]
	public string unavailableProductId
	{
		[Token(Token = "0x60000F6")]
		[Address(RVA = "0x199DDA4", Offset = "0x199DDA4", VA = "0x199DDA4", Slot = "20")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x810F38", Offset = "0x810F38")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60000F7")]
	[Address(RVA = "0x199DDAC", Offset = "0x199DDAC", VA = "0x199DDAC", Slot = "8")]
	public override void Initialize(IStoreCallback biller)
	{
	}

	[Token(Token = "0x60000F8")]
	[Address(RVA = "0x199DDC0", Offset = "0x199DDC0", VA = "0x199DDC0", Slot = "17")]
	public void RetrieveProducts(string json)
	{
	}

	[Token(Token = "0x60000F9")]
	[Address(RVA = "0x199DDC4", Offset = "0x199DDC4", VA = "0x199DDC4", Slot = "9")]
	public override void RetrieveProducts(ReadOnlyCollection<ProductDefinition> productDefinitions)
	{
	}

	[Token(Token = "0x60000FA")]
	[Address(RVA = "0x199E6E0", Offset = "0x199E6E0", VA = "0x199E6E0", Slot = "18")]
	public void Purchase(string productJSON, string developerPayload)
	{
	}

	[Token(Token = "0x60000FB")]
	[Address(RVA = "0x199EA30", Offset = "0x199EA30", VA = "0x199EA30")]
	private void FakePurchase(ProductDefinition product, string developerPayload)
	{
	}

	[Token(Token = "0x60000FC")]
	[Address(RVA = "0x199ED04", Offset = "0x199ED04", VA = "0x199ED04", Slot = "19")]
	public void FinishTransaction(string productJSON, string transactionID)
	{
	}

	[Token(Token = "0x60000FD")]
	[Address(RVA = "0x199ED08", Offset = "0x199ED08", VA = "0x199ED08", Slot = "11")]
	public override void FinishTransaction(ProductDefinition product, string transactionId)
	{
	}

	[Token(Token = "0x60000FE")]
	protected virtual bool StartUI<T>(object model, DialogType dialogType, Action<bool, T> callback)
	{
		return default;
	}

	[Token(Token = "0x60000FF")]
	[Address(RVA = "0x199ED0C", Offset = "0x199ED0C", VA = "0x199ED0C")]
	public FakeStore()
	{
	}

	[Token(Token = "0x6000100")]
	[Address(RVA = "0x199ED84", Offset = "0x199ED84", VA = "0x199ED84")]
	[DebuggerHidden]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x810F48", Offset = "0x810F48")]
	private void _003C_003En__0(string id, string receipt, string transactionID)
	{
	}
}
