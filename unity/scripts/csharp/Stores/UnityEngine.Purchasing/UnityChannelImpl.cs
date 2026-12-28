using System;
using System.Collections.ObjectModel;
using Il2CppDummyDll;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000034")]
internal class UnityChannelImpl : JSONStore, IUnityChannelExtensions, IStoreExtension, IUnityChannelConfiguration, IStoreConfiguration
{
	[Token(Token = "0x4000092")]
	[FieldOffset(Offset = "0x28")]
	protected INativeUnityChannelStore m_Bindings;

	[Token(Token = "0x4000093")]
	[FieldOffset(Offset = "0x30")]
	protected string m_LastPurchaseError;

	[Token(Token = "0x17000014")]
	[field: Token(Token = "0x4000094")]
	[field: FieldOffset(Offset = "0x38")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x810D04", Offset = "0x810D04")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x810D04", Offset = "0x810D04")]
	public bool fetchReceiptPayloadOnPurchase
	{
		[Token(Token = "0x60000B7")]
		[Address(RVA = "0x19AEEF0", Offset = "0x19AEEF0", VA = "0x19AEEF0", Slot = "20")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x810D40", Offset = "0x810D40")]
		get
		{
			return default;
		}
		[Token(Token = "0x60000B8")]
		[Address(RVA = "0x19AEEF8", Offset = "0x19AEEF8", VA = "0x19AEEF8", Slot = "19")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x810D50", Offset = "0x810D50")]
		set
		{
		}
	}

	[Token(Token = "0x60000B2")]
	[Address(RVA = "0x19A8884", Offset = "0x19A8884", VA = "0x19A8884")]
	public UnityChannelImpl()
	{
	}

	[Token(Token = "0x60000B3")]
	[Address(RVA = "0x19A8970", Offset = "0x19A8970", VA = "0x19A8970")]
	public void SetNativeStore(INativeUnityChannelStore unityChannelBindings)
	{
	}

	[Token(Token = "0x60000B4")]
	[Address(RVA = "0x19AEC70", Offset = "0x19AEC70", VA = "0x19AEC70", Slot = "9")]
	public override void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products)
	{
	}

	[Token(Token = "0x60000B5")]
	[Address(RVA = "0x19AED78", Offset = "0x19AED78", VA = "0x19AED78", Slot = "10")]
	public override void Purchase(ProductDefinition product, string developerPayload)
	{
	}

	[Token(Token = "0x60000B6")]
	[Address(RVA = "0x19AEEEC", Offset = "0x19AEEEC", VA = "0x19AEEEC", Slot = "11")]
	public override void FinishTransaction(ProductDefinition product, string transactionId)
	{
	}

	[Token(Token = "0x60000B9")]
	[Address(RVA = "0x19AEF04", Offset = "0x19AEF04", VA = "0x19AEF04", Slot = "17")]
	public void ValidateReceipt(string transactionIdentifier, Action<bool, string, string> callback)
	{
	}

	[Token(Token = "0x60000BA")]
	[Address(RVA = "0x19AEFD0", Offset = "0x19AEFD0", VA = "0x19AEFD0", Slot = "18")]
	public string GetLastPurchaseError()
	{
		return null;
	}

	[Token(Token = "0x60000BB")]
	[Address(RVA = "0x19AEFD8", Offset = "0x19AEFD8", VA = "0x19AEFD8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x810D60", Offset = "0x810D60")]
	private void _003CRetrieveProducts_003Eb__6_0(bool result, string json)
	{
	}
}
