using Il2CppDummyDll;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000047")]
internal class FakeTizenStoreConfiguration : ITizenStoreConfiguration, IStoreConfiguration
{
	[Token(Token = "0x60000EE")]
	[Address(RVA = "0x199F2C0", Offset = "0x199F2C0", VA = "0x199F2C0", Slot = "4")]
	public void SetGroupId(string group)
	{
	}

	[Token(Token = "0x60000EF")]
	[Address(RVA = "0x199F2C4", Offset = "0x199F2C4", VA = "0x199F2C4")]
	public FakeTizenStoreConfiguration()
	{
	}
}
