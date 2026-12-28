using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x200051A")]
public class PrefabReference : ISerializationCallbackReceiver
{
	[Token(Token = "0x4001E5D")]
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	private string GuidReference;

	[Token(Token = "0x170002C4")]
	public string PrefabGuid
	{
		[Token(Token = "0x6001F6E")]
		[Address(RVA = "0x98CC1C", Offset = "0x98CC1C", VA = "0x98CC1C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001F6D")]
	[Address(RVA = "0x98CC14", Offset = "0x98CC14", VA = "0x98CC14")]
	public PrefabReference()
	{
	}

	[Token(Token = "0x6001F6F")]
	[Address(RVA = "0x98CC24", Offset = "0x98CC24", VA = "0x98CC24", Slot = "5")]
	public void OnAfterDeserialize()
	{
	}

	[Token(Token = "0x6001F70")]
	[Address(RVA = "0x98CC28", Offset = "0x98CC28", VA = "0x98CC28", Slot = "4")]
	public void OnBeforeSerialize()
	{
	}
}
