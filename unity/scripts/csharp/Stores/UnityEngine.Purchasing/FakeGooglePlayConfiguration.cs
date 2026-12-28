using Il2CppDummyDll;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000023")]
internal class FakeGooglePlayConfiguration : IGooglePlayConfiguration, IStoreConfiguration
{
	[Token(Token = "0x6000083")]
	[Address(RVA = "0x199DC3C", Offset = "0x199DC3C", VA = "0x199DC3C")]
	public FakeGooglePlayConfiguration()
	{
	}
}
