using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20000AE")]
public class FreebiesPackData : DesignDataHandler
{
	[Token(Token = "0x20000AF")]
	public enum FreebieType
	{
		[Token(Token = "0x4000399")]
		None,
		[Token(Token = "0x400039A")]
		WheelOfRichesTicket,
		[Token(Token = "0x400039B")]
		WhatsInTheBoxTicket,
		[Token(Token = "0x400039C")]
		JackpotTicket,
		[Token(Token = "0x400039D")]
		SpinTicket,
		[Token(Token = "0x400039E")]
		MinigameEvents
	}

	[Serializable]
	[Token(Token = "0x20000B0")]
	public class FreebiesPackDefinitionDictionaryValue : SerializedDictionary.Data<string, FreebiesPackDefinition>
	{
		[Serializable]
		[Token(Token = "0x20000B1")]
		public new class Dictionary : Dictionary<FreebiesPackDefinitionDictionaryValue>
		{
			[Token(Token = "0x60004CD")]
			[Address(RVA = "0xA14374", Offset = "0xA14374", VA = "0xA14374")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x60004CC")]
		[Address(RVA = "0xA14BB4", Offset = "0xA14BB4", VA = "0xA14BB4")]
		public FreebiesPackDefinitionDictionaryValue()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000B2")]
	public struct FreebiesPackDefinition
	{
		[Token(Token = "0x400039F")]
		[FieldOffset(Offset = "0x0")]
		public FreebieType PackType;

		[Token(Token = "0x40003A0")]
		[FieldOffset(Offset = "0x4")]
		public int Quantity;

		[Token(Token = "0x40003A1")]
		[FieldOffset(Offset = "0x8")]
		public int BetLevel;

		[Token(Token = "0x40003A2")]
		[FieldOffset(Offset = "0x10")]
		public string Location;
	}

	[Token(Token = "0x4000397")]
	[FieldOffset(Offset = "0x18")]
	[HideInInspector]
	[SerializeField]
	private FreebiesPackDefinitionDictionaryValue.Dictionary _freebiesPackDefinitions;

	[Token(Token = "0x60004C5")]
	[Address(RVA = "0xA14310", Offset = "0xA14310", VA = "0xA14310")]
	public FreebiesPackData()
	{
	}

	[Token(Token = "0x60004C6")]
	[Address(RVA = "0xA143C4", Offset = "0xA143C4", VA = "0xA143C4")]
	public bool Contains(string freebiePackId)
	{
		return default;
	}

	[Token(Token = "0x60004C7")]
	[Address(RVA = "0xA14430", Offset = "0xA14430", VA = "0xA14430")]
	public int GetNumberOfSpinsForFreebie(string freebiePackId)
	{
		return default;
	}

	[Token(Token = "0x60004C8")]
	[Address(RVA = "0xA14518", Offset = "0xA14518", VA = "0xA14518")]
	public int GetBetLevelForFreebie(string freebiePackId)
	{
		return default;
	}

	[Token(Token = "0x60004C9")]
	[Address(RVA = "0xA14600", Offset = "0xA14600", VA = "0xA14600")]
	public string[] GetFreebieTicketIdsForSlotMachine(string slotMachineName)
	{
		return null;
	}

	[Token(Token = "0x60004CA")]
	[Address(RVA = "0xA14934", Offset = "0xA14934", VA = "0xA14934")]
	public string GetFreebieTicketLocation(string freebiePackId)
	{
		return null;
	}

	[Token(Token = "0x60004CB")]
	[Address(RVA = "0xA14A24", Offset = "0xA14A24", VA = "0xA14A24")]
	public FreebieType GetFreebieTicketType(string freebiePackId)
	{
		return default;
	}
}
