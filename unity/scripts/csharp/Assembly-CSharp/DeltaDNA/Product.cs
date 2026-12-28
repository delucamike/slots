using System.Collections.Generic;
using Il2CppDummyDll;

namespace DeltaDNA;

[Token(Token = "0x200082A")]
public class Product<T> : Params where T : Product<T>
{
	[Token(Token = "0x40029D5")]
	[FieldOffset(Offset = "0x0")]
	private List<Dictionary<string, object>> virtualCurrencies;

	[Token(Token = "0x40029D6")]
	[FieldOffset(Offset = "0x0")]
	private List<Dictionary<string, object>> items;

	[Token(Token = "0x40029D7")]
	[FieldOffset(Offset = "0x0")]
	private static readonly IDictionary<string, int> ISO4217;

	[Token(Token = "0x6003033")]
	static Product()
	{
	}

	[Token(Token = "0x6003034")]
	public Product()
	{
	}

	[Token(Token = "0x6003035")]
	public T SetRealCurrency(string type, int amount)
	{
		return null;
	}

	[Token(Token = "0x6003036")]
	public T AddVirtualCurrency(string name, string type, long amount)
	{
		return null;
	}

	[Token(Token = "0x6003037")]
	public T AddItem(string name, string type, int amount)
	{
		return null;
	}

	[Token(Token = "0x6003038")]
	public static int ConvertCurrency(string code, decimal value)
	{
		return default;
	}
}
[Token(Token = "0x200082B")]
public class Product : Product<Product>
{
	[Token(Token = "0x6003039")]
	[Address(RVA = "0xC967DC", Offset = "0xC967DC", VA = "0xC967DC")]
	public Product()
	{
	}
}
