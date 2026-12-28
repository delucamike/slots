using System.Collections.Generic;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Utilities;

[Token(Token = "0x200094D")]
internal class BidirectionalDictionary<TFirst, TSecond>
{
	[Token(Token = "0x4002E87")]
	[FieldOffset(Offset = "0x0")]
	private readonly IDictionary<TFirst, TSecond> _firstToSecond;

	[Token(Token = "0x4002E88")]
	[FieldOffset(Offset = "0x0")]
	private readonly IDictionary<TSecond, TFirst> _secondToFirst;

	[Token(Token = "0x6003BEB")]
	public BidirectionalDictionary()
	{
	}

	[Token(Token = "0x6003BEC")]
	public BidirectionalDictionary(IEqualityComparer<TFirst> firstEqualityComparer, IEqualityComparer<TSecond> secondEqualityComparer)
	{
	}

	[Token(Token = "0x6003BED")]
	public void Add(TFirst first, TSecond second)
	{
	}

	[Token(Token = "0x6003BEE")]
	public bool TryGetByFirst(TFirst first, out TSecond second)
	{
		return default;
	}

	[Token(Token = "0x6003BEF")]
	public bool TryGetBySecond(TSecond second, out TFirst first)
	{
		return default;
	}
}
