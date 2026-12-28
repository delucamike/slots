using Il2CppDummyDll;
using Uniject;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

[Token(Token = "0x200005C")]
internal interface INativeStoreProvider
{
	[Token(Token = "0x6000146")]
	UnityEngine.Purchasing.INativeStore GetAndroidStore(IUnityCallback callback, AppStore store, IPurchasingBinder binder, IUtil util);

	[Token(Token = "0x6000147")]
	UnityEngine.Purchasing.INativeAppleStore GetStorekit(IUnityCallback callback);

	[Token(Token = "0x6000148")]
	UnityEngine.Purchasing.INativeTizenStore GetTizenStore(IUnityCallback callback, IPurchasingBinder binder);

	[Token(Token = "0x6000149")]
	UnityEngine.Purchasing.INativeFacebookStore GetFacebookStore();
}
