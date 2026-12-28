using Il2CppDummyDll;

namespace UnityEngine.Store;

[Token(Token = "0x2000005")]
public class StoreService
{
	[Token(Token = "0x400001B")]
	[FieldOffset(Offset = "0x0")]
	private static AndroidJavaClass serviceClass;

	[Token(Token = "0x6000012")]
	[Address(RVA = "0x17E75BC", Offset = "0x17E75BC", VA = "0x17E75BC")]
	public static void Initialize(AppInfo appInfo, ILoginListener listener)
	{
	}

	[Token(Token = "0x6000013")]
	[Address(RVA = "0x17E7A18", Offset = "0x17E7A18", VA = "0x17E7A18")]
	public static void Login(ILoginListener listener)
	{
	}
}
