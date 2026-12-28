using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20003D4")]
public class DynamicEventIconAssetList : ScriptableObject
{
	[Token(Token = "0x40016CE")]
	[FieldOffset(Offset = "0x18")]
	public List<DynamicEventIconAsset> EventIconList;

	[Token(Token = "0x6001811")]
	[Address(RVA = "0x9324BC", Offset = "0x9324BC", VA = "0x9324BC")]
	public DynamicEventIconAssetList()
	{
	}
}
