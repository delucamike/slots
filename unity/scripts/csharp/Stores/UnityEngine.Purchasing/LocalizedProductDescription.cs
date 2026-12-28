using System;
using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Serializable]
[Token(Token = "0x2000062")]
public class LocalizedProductDescription
{
	[Token(Token = "0x4000128")]
	[FieldOffset(Offset = "0x10")]
	public TranslationLocale googleLocale;

	[Token(Token = "0x4000129")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string title;

	[Token(Token = "0x400012A")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string description;

	[Token(Token = "0x1700001B")]
	public string Title
	{
		[Token(Token = "0x600015E")]
		[Address(RVA = "0x199E6D0", Offset = "0x199E6D0", VA = "0x199E6D0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700001C")]
	public string Description
	{
		[Token(Token = "0x600015F")]
		[Address(RVA = "0x199E6D8", Offset = "0x199E6D8", VA = "0x199E6D8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000160")]
	[Address(RVA = "0x19A1614", Offset = "0x19A1614", VA = "0x19A1614")]
	private static string DecodeNonLatinCharacters(string s)
	{
		return null;
	}

	[Token(Token = "0x6000161")]
	[Address(RVA = "0x19A174C", Offset = "0x19A174C", VA = "0x19A174C")]
	public LocalizedProductDescription()
	{
	}
}
