using Il2CppDummyDll;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000041")]
public interface IMicrosoftConfiguration : IStoreConfiguration
{
	[Token(Token = "0x17000015")]
	bool useMockBillingSystem
	{
		[Token(Token = "0x60000D9")]
		set;
	}
}
