using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000103")]
public class SymbolMap : ScriptableObject, ISerializationCallbackReceiver
{
	[Serializable]
	[Token(Token = "0x2000104")]
	public class SymbolDefinition
	{
		[Token(Token = "0x40004E0")]
		[FieldOffset(Offset = "0x10")]
		public string name;

		[Token(Token = "0x40004E1")]
		[FieldOffset(Offset = "0x18")]
		public GameObject prefab;

		[Token(Token = "0x6000588")]
		[Address(RVA = "0xA4AB24", Offset = "0xA4AB24", VA = "0xA4AB24")]
		public SymbolDefinition()
		{
		}
	}

	[Token(Token = "0x40004DE")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private List<SymbolDefinition> _symbolMappingList;

	[Token(Token = "0x40004DF")]
	[FieldOffset(Offset = "0x20")]
	private Dictionary<string, GameObject> _symbolMap;

	[Token(Token = "0x17000094")]
	public List<SymbolDefinition> SymbolMappingList
	{
		[Token(Token = "0x6000583")]
		[Address(RVA = "0xA3A334", Offset = "0xA3A334", VA = "0xA3A334")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000582")]
	[Address(RVA = "0xA4A798", Offset = "0xA4A798", VA = "0xA4A798")]
	public SymbolMap()
	{
	}

	[Token(Token = "0x6000584")]
	[Address(RVA = "0xA4A808", Offset = "0xA4A808", VA = "0xA4A808", Slot = "4")]
	public void OnBeforeSerialize()
	{
	}

	[Token(Token = "0x6000585")]
	[Address(RVA = "0xA4A80C", Offset = "0xA4A80C", VA = "0xA4A80C", Slot = "5")]
	public void OnAfterDeserialize()
	{
	}

	[Token(Token = "0x6000586")]
	[Address(RVA = "0xA4AA10", Offset = "0xA4AA10", VA = "0xA4AA10")]
	public GameObject GetSymbolByName(string symbolName)
	{
		return null;
	}

	[Token(Token = "0x6000587")]
	[Address(RVA = "0xA4AAB0", Offset = "0xA4AAB0", VA = "0xA4AAB0")]
	public bool TryGetSymbol(string symbolName, out GameObject symbol)
	{
		return default;
	}
}
