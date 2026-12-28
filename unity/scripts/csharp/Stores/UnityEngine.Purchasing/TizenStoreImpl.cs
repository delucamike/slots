using Il2CppDummyDll;
using Uniject;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000046")]
internal class TizenStoreImpl : JSONStore, ITizenStoreConfiguration, IStoreConfiguration
{
	[Token(Token = "0x40000BE")]
	[FieldOffset(Offset = "0x0")]
	private static TizenStoreImpl instance;

	[Token(Token = "0x40000BF")]
	[FieldOffset(Offset = "0x28")]
	private UnityEngine.Purchasing.INativeTizenStore m_Native;

	[Token(Token = "0x60000E9")]
	[Address(RVA = "0x19AB708", Offset = "0x19AB708", VA = "0x19AB708")]
	public TizenStoreImpl(IUtil util)
	{
	}

	[Token(Token = "0x60000EA")]
	[Address(RVA = "0x19AB76C", Offset = "0x19AB76C", VA = "0x19AB76C")]
	public void SetNativeStore(UnityEngine.Purchasing.INativeTizenStore tizen)
	{
	}

	[Token(Token = "0x60000EB")]
	[Address(RVA = "0x19ABD78", Offset = "0x19ABD78", VA = "0x19ABD78", Slot = "17")]
	public void SetGroupId(string group)
	{
	}

	[Token(Token = "0x60000EC")]
	[Address(RVA = "0x19ABCEC", Offset = "0x19ABCEC", VA = "0x19ABCEC")]
	[Attribute(Name = "MonoPInvokeCallbackAttribute", RVA = "0x810E24", Offset = "0x810E24")]
	private static void MessageCallback(string subject, string payload, string receipt, string transactionId)
	{
	}

	[Token(Token = "0x60000ED")]
	[Address(RVA = "0x19ABE3C", Offset = "0x19ABE3C", VA = "0x19ABE3C")]
	private void ProcessMessage(string subject, string payload, string receipt, string transactionId)
	{
	}
}
