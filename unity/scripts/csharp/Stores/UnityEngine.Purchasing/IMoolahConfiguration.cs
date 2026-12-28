using Il2CppDummyDll;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000015")]
public interface IMoolahConfiguration : IStoreConfiguration
{
	[Token(Token = "0x17000003")]
	string appKey
	{
		[Token(Token = "0x6000036")]
		set;
	}

	[Token(Token = "0x17000004")]
	string hashKey
	{
		[Token(Token = "0x6000037")]
		set;
	}

	[Token(Token = "0x6000038")]
	void SetMode(CloudMoolahMode mode);
}
