using Il2CppDummyDll;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

[Token(Token = "0x200002F")]
public interface IUnityChannelConfiguration : IStoreConfiguration
{
	[Token(Token = "0x17000013")]
	bool fetchReceiptPayloadOnPurchase
	{
		[Token(Token = "0x6000099")]
		set;
	}
}
