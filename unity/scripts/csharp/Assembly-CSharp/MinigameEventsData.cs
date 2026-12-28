using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20000D6")]
public class MinigameEventsData : DesignDataHandler
{
	[Serializable]
	[Token(Token = "0x20000D7")]
	public class MinigameDefinitionDictionaryValue : SerializedDictionary.Data<string, MinigameDefinition>
	{
		[Serializable]
		[Token(Token = "0x20000D8")]
		public new class Dictionary : Dictionary<MinigameDefinitionDictionaryValue>
		{
			[Token(Token = "0x600053C")]
			[Address(RVA = "0x18B3904", Offset = "0x18B3904", VA = "0x18B3904")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x600053B")]
		[Address(RVA = "0x18B3A10", Offset = "0x18B3A10", VA = "0x18B3A10")]
		public MinigameDefinitionDictionaryValue()
		{
		}
	}

	[Token(Token = "0x20000D9")]
	public enum MinigameType
	{
		[Token(Token = "0x4000449")]
		GRWT
	}

	[Serializable]
	[Token(Token = "0x20000DA")]
	public struct MinigameDefinition
	{
		[Token(Token = "0x400044A")]
		[FieldOffset(Offset = "0x0")]
		public string Id;

		[Token(Token = "0x400044B")]
		[FieldOffset(Offset = "0x8")]
		public MinigameType Type;

		[Token(Token = "0x400044C")]
		[FieldOffset(Offset = "0x10")]
		public string Paytable;
	}

	[Token(Token = "0x4000447")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private MinigameDefinitionDictionaryValue.Dictionary _minigameDifinitions;

	[Token(Token = "0x17000088")]
	public MinigameDefinitionDictionaryValue.Dictionary MinigameDefinitions
	{
		[Token(Token = "0x600053A")]
		[Address(RVA = "0x18B3954", Offset = "0x18B3954", VA = "0x18B3954")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000539")]
	[Address(RVA = "0x18B38A0", Offset = "0x18B38A0", VA = "0x18B38A0")]
	public MinigameEventsData()
	{
	}
}
