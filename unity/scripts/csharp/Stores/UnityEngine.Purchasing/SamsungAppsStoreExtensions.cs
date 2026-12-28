using System;
using Il2CppDummyDll;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

[Token(Token = "0x200002B")]
internal class SamsungAppsStoreExtensions : AndroidJavaProxy, ISamsungAppsCallback, ISamsungAppsExtensions, IStoreExtension, ISamsungAppsConfiguration, IStoreConfiguration
{
	[Token(Token = "0x4000088")]
	[FieldOffset(Offset = "0x20")]
	private Action<bool> m_RestoreCallback;

	[Token(Token = "0x4000089")]
	[FieldOffset(Offset = "0x28")]
	private AndroidJavaObject m_Java;

	[Token(Token = "0x600008C")]
	[Address(RVA = "0x19A8808", Offset = "0x19A8808", VA = "0x19A8808")]
	public SamsungAppsStoreExtensions()
	{
	}

	[Token(Token = "0x600008D")]
	[Address(RVA = "0x19A887C", Offset = "0x19A887C", VA = "0x19A887C")]
	public void SetAndroidJavaObject(AndroidJavaObject java)
	{
	}

	[Token(Token = "0x600008E")]
	[Address(RVA = "0x19A9378", Offset = "0x19A9378", VA = "0x19A9378", Slot = "11")]
	public void SetMode(SamsungAppsMode mode)
	{
	}

	[Token(Token = "0x600008F")]
	[Address(RVA = "0x19A94AC", Offset = "0x19A94AC", VA = "0x19A94AC", Slot = "10")]
	public void RestoreTransactions(Action<bool> callback)
	{
	}

	[Token(Token = "0x6000090")]
	[Address(RVA = "0x19A9544", Offset = "0x19A9544", VA = "0x19A9544", Slot = "9")]
	public void OnTransactionsRestored(bool result)
	{
	}
}
