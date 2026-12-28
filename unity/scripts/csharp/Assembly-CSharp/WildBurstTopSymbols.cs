using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20004D5")]
public class WildBurstTopSymbols : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20004D6")]
	private class SymbolIdMap
	{
		[Token(Token = "0x4001D88")]
		[FieldOffset(Offset = "0x10")]
		public string SymbolID;

		[Token(Token = "0x4001D89")]
		[FieldOffset(Offset = "0x18")]
		public GameObject SymbolObject;

		[Token(Token = "0x6001E3B")]
		[Address(RVA = "0x9E4948", Offset = "0x9E4948", VA = "0x9E4948")]
		public SymbolIdMap()
		{
		}
	}

	[Token(Token = "0x4001D81")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private GameObject _content;

	[Token(Token = "0x4001D82")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private List<SymbolIdMap> _symbolObjects;

	[Token(Token = "0x4001D83")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private GameObject[] _linkObjects;

	[Token(Token = "0x4001D84")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Text _phraseLabel;

	[Token(Token = "0x4001D85")]
	[FieldOffset(Offset = "0x38")]
	private Dictionary<string, SymbolIdMap> _symbolMapPerID;

	[Token(Token = "0x4001D86")]
	private const string kSingleObjectText = "IS WILD!";

	[Token(Token = "0x4001D87")]
	private const string kMultiObjectText = "ARE WILD!";

	[Token(Token = "0x6001E37")]
	[Address(RVA = "0x9E47DC", Offset = "0x9E47DC", VA = "0x9E47DC")]
	public WildBurstTopSymbols()
	{
	}

	[Token(Token = "0x6001E38")]
	[Address(RVA = "0x9E3B58", Offset = "0x9E3B58", VA = "0x9E3B58")]
	public void Show(List<string> symbolIDs)
	{
	}

	[Token(Token = "0x6001E39")]
	[Address(RVA = "0x9E070C", Offset = "0x9E070C", VA = "0x9E070C")]
	public void Hide()
	{
	}

	[Token(Token = "0x6001E3A")]
	[Address(RVA = "0x9E47E4", Offset = "0x9E47E4", VA = "0x9E47E4")]
	private void InializeSymbolMapDictionary()
	{
	}
}
