using Il2CppDummyDll;
using Uniject;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

[Token(Token = "0x200005E")]
internal class NativeStoreProvider : INativeStoreProvider
{
	[Token(Token = "0x6000155")]
	[Address(RVA = "0x19A7BC0", Offset = "0x19A7BC0", VA = "0x19A7BC0", Slot = "4")]
	public UnityEngine.Purchasing.INativeStore GetAndroidStore(IUnityCallback callback, AppStore store, IPurchasingBinder binder, IUtil util)
	{
		return null;
	}

	[Token(Token = "0x6000156")]
	[Address(RVA = "0x19A7D70", Offset = "0x19A7D70", VA = "0x19A7D70")]
	private UnityEngine.Purchasing.INativeStore GetAndroidStoreHelper(IUnityCallback callback, AppStore store, IPurchasingBinder binder, IUtil util)
	{
		return null;
	}

	[Token(Token = "0x6000157")]
	[Address(RVA = "0x19A897C", Offset = "0x19A897C", VA = "0x19A897C", Slot = "5")]
	public UnityEngine.Purchasing.INativeAppleStore GetStorekit(IUnityCallback callback)
	{
		return null;
	}

	[Token(Token = "0x6000158")]
	[Address(RVA = "0x19A8A20", Offset = "0x19A8A20", VA = "0x19A8A20", Slot = "6")]
	public UnityEngine.Purchasing.INativeTizenStore GetTizenStore(IUnityCallback callback, IPurchasingBinder binder)
	{
		return null;
	}

	[Token(Token = "0x6000159")]
	[Address(RVA = "0x19A8A7C", Offset = "0x19A8A7C", VA = "0x19A8A7C", Slot = "7")]
	public UnityEngine.Purchasing.INativeFacebookStore GetFacebookStore()
	{
		return null;
	}

	[Token(Token = "0x600015A")]
	[Address(RVA = "0x19A8AD8", Offset = "0x19A8AD8", VA = "0x19A8AD8")]
	public NativeStoreProvider()
	{
	}
}
