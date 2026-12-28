using System.Collections.Generic;
using Il2CppDummyDll;

namespace MirrorsPlayer;

[Token(Token = "0x20006DB")]
public class ConsumeResponse
{
	[Token(Token = "0x20006DC")]
	public class ConsumeReponseData
	{
		[Token(Token = "0x4002569")]
		[FieldOffset(Offset = "0x10")]
		public List<ConsumeResponseItem> inventory;

		[Token(Token = "0x400256A")]
		[FieldOffset(Offset = "0x18")]
		public List<ConsumeResponseItem> currency;

		[Token(Token = "0x60026D1")]
		[Address(RVA = "0xAA7670", Offset = "0xAA7670", VA = "0xAA7670")]
		public ConsumeReponseData()
		{
		}
	}

	[Token(Token = "0x20006DD")]
	public class ConsumeResponseItem
	{
		[Token(Token = "0x400256B")]
		[FieldOffset(Offset = "0x10")]
		public string objectId;

		[Token(Token = "0x400256C")]
		[FieldOffset(Offset = "0x18")]
		public int quantity;

		[Token(Token = "0x400256D")]
		[FieldOffset(Offset = "0x20")]
		public string currencyId;

		[Token(Token = "0x170003A5")]
		public string Id
		{
			[Token(Token = "0x60026D3")]
			[Address(RVA = "0xAA7708", Offset = "0xAA7708", VA = "0xAA7708")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60026D2")]
		[Address(RVA = "0xAA7700", Offset = "0xAA7700", VA = "0xAA7700")]
		public ConsumeResponseItem()
		{
		}
	}

	[Token(Token = "0x4002568")]
	[FieldOffset(Offset = "0x10")]
	public ConsumeReponseData data;

	[Token(Token = "0x60026D0")]
	[Address(RVA = "0xAA7668", Offset = "0xAA7668", VA = "0xAA7668")]
	public ConsumeResponse()
	{
	}
}
