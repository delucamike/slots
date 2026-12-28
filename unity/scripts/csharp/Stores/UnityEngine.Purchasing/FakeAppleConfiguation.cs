using Il2CppDummyDll;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

[Token(Token = "0x200003B")]
internal class FakeAppleConfiguation : IAppleConfiguration, IStoreConfiguration
{
	[Token(Token = "0x60000D1")]
	[Address(RVA = "0x199DBCC", Offset = "0x199DBCC", VA = "0x199DBCC")]
	public FakeAppleConfiguation()
	{
	}
}
