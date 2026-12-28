using Il2CppDummyDll;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000045")]
public interface ITizenStoreConfiguration : IStoreConfiguration
{
	[Token(Token = "0x60000E8")]
	void SetGroupId(string group);
}
