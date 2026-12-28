using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200008C")]
public class CacheEntryQuery : CustomYieldInstruction
{
	[Token(Token = "0x4000207")]
	[FieldOffset(Offset = "0x10")]
	private readonly string Url;

	[Token(Token = "0x4000208")]
	[FieldOffset(Offset = "0x18")]
	private int Status;

	[Token(Token = "0x17000084")]
	public override bool keepWaiting
	{
		[Token(Token = "0x6000368")]
		[Address(RVA = "0xD1C7F4", Offset = "0xD1C7F4", VA = "0xD1C7F4", Slot = "7")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000085")]
	public bool IsCached
	{
		[Token(Token = "0x6000369")]
		[Address(RVA = "0xD1C80C", Offset = "0xD1C80C", VA = "0xD1C80C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000367")]
	[Address(RVA = "0xD1C7C4", Offset = "0xD1C7C4", VA = "0xD1C7C4")]
	public CacheEntryQuery(string url)
	{
	}

	[Token(Token = "0x600036A")]
	[Address(RVA = "0xD1C7F0", Offset = "0xD1C7F0", VA = "0xD1C7F0")]
	private static void CachedXHRExtensions_SearchCache(string url)
	{
	}

	[Token(Token = "0x600036B")]
	[Address(RVA = "0xD1C804", Offset = "0xD1C804", VA = "0xD1C804")]
	private static int CachedXHRExtensions_CheckStatus(string url)
	{
		return default;
	}
}
