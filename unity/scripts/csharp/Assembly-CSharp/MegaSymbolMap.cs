using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20000C6")]
public class MegaSymbolMap : ScriptableObject, ISerializationCallbackReceiver
{
	[Serializable]
	[Token(Token = "0x20000C7")]
	public class MegaSymbolDefinition
	{
		[Token(Token = "0x4000426")]
		[FieldOffset(Offset = "0x10")]
		public string Id;

		[Token(Token = "0x4000427")]
		[FieldOffset(Offset = "0x18")]
		public GameObject prefab;

		[Token(Token = "0x4000428")]
		[FieldOffset(Offset = "0x20")]
		public MegaSymbolPattern pattern;

		[Token(Token = "0x600051A")]
		[Address(RVA = "0x189D6D4", Offset = "0x189D6D4", VA = "0x189D6D4")]
		public MegaSymbolDefinition()
		{
		}
	}

	[Token(Token = "0x4000424")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[AttributeAttribute(Name = "ListAttribute", RVA = "0x81D764", Offset = "0x81D764")]
	private List<MegaSymbolDefinition> _symbolMappingList;

	[Token(Token = "0x4000425")]
	[FieldOffset(Offset = "0x20")]
	private Dictionary<string, MegaSymbolDefinition> _symbolMap;

	[Token(Token = "0x17000086")]
	public List<MegaSymbolDefinition> SymbolMappingList
	{
		[Token(Token = "0x6000516")]
		[Address(RVA = "0x194FC8C", Offset = "0x194FC8C", VA = "0x194FC8C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000515")]
	[Address(RVA = "0x1950528", Offset = "0x1950528", VA = "0x1950528")]
	public MegaSymbolMap()
	{
	}

	[Token(Token = "0x6000517")]
	[Address(RVA = "0x1950598", Offset = "0x1950598", VA = "0x1950598", Slot = "4")]
	public void OnBeforeSerialize()
	{
	}

	[Token(Token = "0x6000518")]
	[Address(RVA = "0x195059C", Offset = "0x195059C", VA = "0x195059C", Slot = "5")]
	public void OnAfterDeserialize()
	{
	}

	[Token(Token = "0x6000519")]
	[Address(RVA = "0x194F388", Offset = "0x194F388", VA = "0x194F388")]
	public MegaSymbolDefinition GetSymbolByName(string symbolName)
	{
		return null;
	}
}
