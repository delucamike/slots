using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000094")]
public class CollectiblesData : DesignDataHandler
{
	[Serializable]
	[Token(Token = "0x2000095")]
	public class CollectiblesDictionaryEntry : SerializedDictionary.Data<string>
	{
		[Serializable]
		[Token(Token = "0x2000096")]
		public new class Dictionary : Dictionary<CollectiblesDictionaryEntry>
		{
			[Token(Token = "0x6000494")]
			[Address(RVA = "0xA74E5C", Offset = "0xA74E5C", VA = "0xA74E5C")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x400037D")]
		[FieldOffset(Offset = "0x18")]
		public int IconID;

		[Token(Token = "0x400037E")]
		[FieldOffset(Offset = "0x1C")]
		public int Weight;

		[Token(Token = "0x400037F")]
		[FieldOffset(Offset = "0x20")]
		public float MinDropMultiplier;

		[Token(Token = "0x4000380")]
		[FieldOffset(Offset = "0x24")]
		public float MaxDropMultiplier;

		[Token(Token = "0x4000381")]
		[FieldOffset(Offset = "0x28")]
		public int UnitCost;

		[Token(Token = "0x4000382")]
		[FieldOffset(Offset = "0x30")]
		public string CollectibleAtlasId;

		[Token(Token = "0x4000383")]
		[FieldOffset(Offset = "0x38")]
		public float CollectibleCap;

		[Token(Token = "0x6000493")]
		[Address(RVA = "0xA74EAC", Offset = "0xA74EAC", VA = "0xA74EAC")]
		public CollectiblesDictionaryEntry()
		{
		}
	}

	[Token(Token = "0x400037C")]
	[FieldOffset(Offset = "0x18")]
	[HideInInspector]
	[SerializeField]
	private CollectiblesDictionaryEntry.Dictionary _collectiblesTable;

	[Token(Token = "0x6000491")]
	[Address(RVA = "0xA74DF8", Offset = "0xA74DF8", VA = "0xA74DF8")]
	public CollectiblesData()
	{
	}

	[Token(Token = "0x6000492")]
	[Address(RVA = "0xA6C6F0", Offset = "0xA6C6F0", VA = "0xA6C6F0")]
	public CollectiblesDictionaryEntry GetCollectible(string collectibleId)
	{
		return null;
	}
}
