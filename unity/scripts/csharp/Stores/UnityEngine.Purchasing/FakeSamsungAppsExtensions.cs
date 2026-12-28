using System;
using Il2CppDummyDll;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000025")]
public class FakeSamsungAppsExtensions : ISamsungAppsExtensions, IStoreExtension, ISamsungAppsConfiguration, IStoreConfiguration
{
	[Token(Token = "0x6000084")]
	[Address(RVA = "0x199DD3C", Offset = "0x199DD3C", VA = "0x199DD3C", Slot = "5")]
	public void SetMode(SamsungAppsMode mode)
	{
	}

	[Token(Token = "0x6000085")]
	[Address(RVA = "0x199DD40", Offset = "0x199DD40", VA = "0x199DD40", Slot = "4")]
	public void RestoreTransactions(Action<bool> callback)
	{
	}

	[Token(Token = "0x6000086")]
	[Address(RVA = "0x199DD9C", Offset = "0x199DD9C", VA = "0x199DD9C")]
	public FakeSamsungAppsExtensions()
	{
	}
}
