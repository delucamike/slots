using Il2CppDummyDll;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

[Token(Token = "0x200006B")]
public class Promo
{
	[Token(Token = "0x4000141")]
	[FieldOffset(Offset = "0x0")]
	private static JSONStore s_PromoPurchaser;

	[Token(Token = "0x4000142")]
	[FieldOffset(Offset = "0x8")]
	private static IStoreCallback s_Unity;

	[Token(Token = "0x6000175")]
	[Address(RVA = "0x199994C", Offset = "0x199994C", VA = "0x199994C")]
	internal static void ProvideProductsToAds(JSONStore purchaser, IStoreCallback manager)
	{
	}
}
