using Il2CppDummyDll;

[Token(Token = "0x2000176")]
public class CacheController
{
	[Token(Token = "0x40006A4")]
	private const string _versionFile = "CacheVersion.txt";

	[Token(Token = "0x40006A5")]
	[FieldOffset(Offset = "0x0")]
	private static bool _initOnce;

	[Token(Token = "0x600072B")]
	[Address(RVA = "0xA5F3A8", Offset = "0xA5F3A8", VA = "0xA5F3A8")]
	public CacheController()
	{
	}

	[Token(Token = "0x600072C")]
	[Address(RVA = "0xA5F3B0", Offset = "0xA5F3B0", VA = "0xA5F3B0")]
	[Attribute(Name = "RuntimeInitializeOnLoadMethodAttribute", RVA = "0x81F76C", Offset = "0x81F76C")]
	private static void ManageCacheOnBoot()
	{
	}
}
