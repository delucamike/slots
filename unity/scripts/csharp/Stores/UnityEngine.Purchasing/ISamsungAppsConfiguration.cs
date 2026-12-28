using Il2CppDummyDll;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000027")]
public interface ISamsungAppsConfiguration : IStoreConfiguration
{
	[Token(Token = "0x6000088")]
	void SetMode(SamsungAppsMode mode);
}
