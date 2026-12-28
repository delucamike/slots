using Il2CppDummyDll;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000012")]
internal class FakeMoolahConfiguration : IMoolahConfiguration, IStoreConfiguration
{
	[Token(Token = "0x4000010")]
	[FieldOffset(Offset = "0x10")]
	private string m_appKey;

	[Token(Token = "0x4000011")]
	[FieldOffset(Offset = "0x18")]
	private string m_hashKey;

	[Token(Token = "0x17000001")]
	public string appKey
	{
		[Token(Token = "0x6000030")]
		[Address(RVA = "0x199DC50", Offset = "0x199DC50", VA = "0x199DC50", Slot = "4")]
		set
		{
		}
	}

	[Token(Token = "0x17000002")]
	public string hashKey
	{
		[Token(Token = "0x6000031")]
		[Address(RVA = "0x199DC58", Offset = "0x199DC58", VA = "0x199DC58", Slot = "5")]
		set
		{
		}
	}

	[Token(Token = "0x6000032")]
	[Address(RVA = "0x199DC60", Offset = "0x199DC60", VA = "0x199DC60", Slot = "6")]
	public void SetMode(CloudMoolahMode mode)
	{
	}

	[Token(Token = "0x6000033")]
	[Address(RVA = "0x199DCD0", Offset = "0x199DCD0", VA = "0x199DCD0")]
	public FakeMoolahConfiguration()
	{
	}
}
