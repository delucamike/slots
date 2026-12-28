using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000098")]
public class DelegatesTable : ScriptableObject
{
	[Serializable]
	[Token(Token = "0x2000099")]
	public class DelegateDef
	{
		[Token(Token = "0x4000388")]
		[FieldOffset(Offset = "0x10")]
		public string Id;

		[Token(Token = "0x4000389")]
		[FieldOffset(Offset = "0x18")]
		public DelegateObject DelegateAsset;

		[Token(Token = "0x6000498")]
		[Address(RVA = "0x95D1E0", Offset = "0x95D1E0", VA = "0x95D1E0")]
		public DelegateDef()
		{
		}
	}

	[Token(Token = "0x4000387")]
	[FieldOffset(Offset = "0x18")]
	public List<DelegateDef> DelegateDefinitions;

	[Token(Token = "0x6000497")]
	[Address(RVA = "0x95D1D8", Offset = "0x95D1D8", VA = "0x95D1D8")]
	public DelegatesTable()
	{
	}
}
