using System;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x200078D")]
public class SoftPanelInfo
{
	[Token(Token = "0x4002782")]
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	private string _id;

	[Token(Token = "0x4002783")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x849F48", Offset = "0x849F48")]
	private SoftReference _reference;

	[Token(Token = "0x17000467")]
	public string Id
	{
		[Token(Token = "0x6002AE5")]
		[Address(RVA = "0xA83A68", Offset = "0xA83A68", VA = "0xA83A68")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000468")]
	public SoftReference Reference
	{
		[Token(Token = "0x6002AE6")]
		[Address(RVA = "0xA83A70", Offset = "0xA83A70", VA = "0xA83A70")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002AE4")]
	[Address(RVA = "0xA83A60", Offset = "0xA83A60", VA = "0xA83A60")]
	public SoftPanelInfo()
	{
	}
}
