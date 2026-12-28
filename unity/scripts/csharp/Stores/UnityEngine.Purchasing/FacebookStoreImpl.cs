using Il2CppDummyDll;
using Uniject;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000048")]
internal class FacebookStoreImpl : JSONStore
{
	[Token(Token = "0x40000C0")]
	[FieldOffset(Offset = "0x28")]
	private UnityEngine.Purchasing.INativeFacebookStore m_Native;

	[Token(Token = "0x40000C1")]
	[FieldOffset(Offset = "0x0")]
	private static IUtil util;

	[Token(Token = "0x40000C2")]
	[FieldOffset(Offset = "0x8")]
	private static FacebookStoreImpl instance;

	[Token(Token = "0x60000F0")]
	[Address(RVA = "0x199D738", Offset = "0x199D738", VA = "0x199D738")]
	public FacebookStoreImpl(IUtil util)
	{
	}

	[Token(Token = "0x60000F1")]
	[Address(RVA = "0x199D7B4", Offset = "0x199D7B4", VA = "0x199D7B4")]
	public void SetNativeStore(UnityEngine.Purchasing.INativeFacebookStore facebook)
	{
	}

	[Token(Token = "0x60000F2")]
	[Address(RVA = "0x199D5CC", Offset = "0x199D5CC", VA = "0x199D5CC")]
	[Attribute(Name = "MonoPInvokeCallbackAttribute", RVA = "0x810E88", Offset = "0x810E88")]
	private static void MessageCallback(string subject, string payload, string receipt, string transactionId)
	{
	}

	[Token(Token = "0x60000F3")]
	[Address(RVA = "0x199D920", Offset = "0x199D920", VA = "0x199D920")]
	private void ProcessMessage(string subject, string payload, string receipt, string transactionId)
	{
	}
}
