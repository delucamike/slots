using System;
using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x200002D")]
public class FakeUnityChannelExtensions : IUnityChannelExtensions, IStoreExtension
{
	[Token(Token = "0x6000093")]
	[Address(RVA = "0x199F2E0", Offset = "0x199F2E0", VA = "0x199F2E0", Slot = "4")]
	public void ValidateReceipt(string transactionId, Action<bool, string, string> callback)
	{
	}

	[Token(Token = "0x6000094")]
	[Address(RVA = "0x199F354", Offset = "0x199F354", VA = "0x199F354", Slot = "5")]
	public string GetLastPurchaseError()
	{
		return null;
	}

	[Token(Token = "0x6000095")]
	[Address(RVA = "0x199F39C", Offset = "0x199F39C", VA = "0x199F39C")]
	public FakeUnityChannelExtensions()
	{
	}
}
