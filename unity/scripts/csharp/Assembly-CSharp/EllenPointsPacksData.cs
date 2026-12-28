using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20000AA")]
public class EllenPointsPacksData : DesignDataHandler
{
	[Serializable]
	[Token(Token = "0x20000AB")]
	public class EllenPointsPackDefinitionDictionaryValue : SerializedDictionary.Data<string, EllenPointsPackDefinition>
	{
		[Serializable]
		[Token(Token = "0x20000AC")]
		public new class Dictionary : Dictionary<EllenPointsPackDefinitionDictionaryValue>
		{
			[Token(Token = "0x60004C4")]
			[Address(RVA = "0x937C68", Offset = "0x937C68", VA = "0x937C68")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x60004C3")]
		[Address(RVA = "0x93816C", Offset = "0x93816C", VA = "0x93816C")]
		public EllenPointsPackDefinitionDictionaryValue()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000AD")]
	public struct EllenPointsPackDefinition
	{
		[Token(Token = "0x4000391")]
		[FieldOffset(Offset = "0x0")]
		public string EllenPointsPackId;

		[Token(Token = "0x4000392")]
		[FieldOffset(Offset = "0x8")]
		public int PackCost;

		[Token(Token = "0x4000393")]
		[FieldOffset(Offset = "0xC")]
		public int InShopOrder;

		[Token(Token = "0x4000394")]
		[FieldOffset(Offset = "0x10")]
		public string RewardId;

		[Token(Token = "0x4000395")]
		[FieldOffset(Offset = "0x18")]
		public bool IsInShop;

		[Token(Token = "0x4000396")]
		[FieldOffset(Offset = "0x20")]
		public string Icon;
	}

	[Token(Token = "0x4000390")]
	[FieldOffset(Offset = "0x18")]
	[HideInInspector]
	[SerializeField]
	private EllenPointsPackDefinitionDictionaryValue.Dictionary _ellenPointsPackDefinitions;

	[Token(Token = "0x60004BF")]
	[Address(RVA = "0x937C04", Offset = "0x937C04", VA = "0x937C04")]
	public EllenPointsPacksData()
	{
	}

	[Token(Token = "0x60004C0")]
	[Address(RVA = "0x937CB8", Offset = "0x937CB8", VA = "0x937CB8")]
	public bool TryGetEllenPointsPack(string ellenPointsPackId, out EllenPointsPackDefinition ellenPointsPackDefinition)
	{
		return default;
	}

	[Token(Token = "0x60004C1")]
	[Address(RVA = "0x937D78", Offset = "0x937D78", VA = "0x937D78")]
	public bool Contains(string ellenPointsPackId)
	{
		return default;
	}

	[Token(Token = "0x60004C2")]
	[Address(RVA = "0x937DE4", Offset = "0x937DE4", VA = "0x937DE4")]
	public List<EllenPointsPackDefinition> GetPacks()
	{
		return null;
	}
}
