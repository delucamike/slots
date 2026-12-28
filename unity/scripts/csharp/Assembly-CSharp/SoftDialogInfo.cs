using System;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x200078E")]
public class SoftDialogInfo
{
	[Token(Token = "0x4002784")]
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	private string _id;

	[Token(Token = "0x4002785")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x849FCC", Offset = "0x849FCC")]
	private SoftReference _reference;

	[Token(Token = "0x17000469")]
	public string Id
	{
		[Token(Token = "0x6002AE8")]
		[Address(RVA = "0xA83A50", Offset = "0xA83A50", VA = "0xA83A50")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700046A")]
	public SoftReference Reference
	{
		[Token(Token = "0x6002AE9")]
		[Address(RVA = "0xA83A58", Offset = "0xA83A58", VA = "0xA83A58")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002AE7")]
	[Address(RVA = "0xA83A48", Offset = "0xA83A48", VA = "0xA83A48")]
	public SoftDialogInfo()
	{
	}
}
