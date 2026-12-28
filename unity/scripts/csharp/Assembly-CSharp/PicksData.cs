using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20000E3")]
public class PicksData : DesignDataHandler
{
	[Serializable]
	[Token(Token = "0x20000E4")]
	public class PicksDictionary : SerializedDictionary.Data<string>
	{
		[Serializable]
		[Token(Token = "0x20000E5")]
		public new class Dictionary : Dictionary<PicksDictionary>
		{
			[Token(Token = "0x6000549")]
			[Address(RVA = "0x18766D8", Offset = "0x18766D8", VA = "0x18766D8")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x4000459")]
		[FieldOffset(Offset = "0x18")]
		public int Weight;

		[Token(Token = "0x400045A")]
		[FieldOffset(Offset = "0x20")]
		public string RewardId;

		[Token(Token = "0x6000548")]
		[Address(RVA = "0x18767D8", Offset = "0x18767D8", VA = "0x18767D8")]
		public PicksDictionary()
		{
		}
	}

	[Token(Token = "0x4000458")]
	[FieldOffset(Offset = "0x18")]
	[HideInInspector]
	[SerializeField]
	private PicksDictionary.Dictionary _picksTable;

	[Token(Token = "0x6000546")]
	[Address(RVA = "0x1876674", Offset = "0x1876674", VA = "0x1876674")]
	public PicksData()
	{
	}

	[Token(Token = "0x6000547")]
	[Address(RVA = "0x1876728", Offset = "0x1876728", VA = "0x1876728")]
	public PicksDictionary GetPick(string pickId)
	{
		return null;
	}
}
