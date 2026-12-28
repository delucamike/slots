using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200007E")]
public class ChallengeIconsDatabase : BaseDatabase<ChallengeIconsDatabase>, ISerializationCallbackReceiver
{
	[Serializable]
	[Token(Token = "0x200007F")]
	public class ToasterIcon
	{
		[Token(Token = "0x4000323")]
		[FieldOffset(Offset = "0x10")]
		public string Id;

		[Token(Token = "0x4000324")]
		[FieldOffset(Offset = "0x18")]
		public Sprite Icon;

		[Token(Token = "0x6000454")]
		[Address(RVA = "0xA69A48", Offset = "0xA69A48", VA = "0xA69A48")]
		public ToasterIcon()
		{
		}
	}

	[Token(Token = "0x4000321")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private List<ToasterIcon> _icons;

	[Token(Token = "0x4000322")]
	[FieldOffset(Offset = "0x20")]
	private Dictionary<string, Sprite> _iconsDict;

	[Token(Token = "0x6000450")]
	[Address(RVA = "0xA697BC", Offset = "0xA697BC", VA = "0xA697BC")]
	public ChallengeIconsDatabase()
	{
	}

	[Token(Token = "0x6000451")]
	[Address(RVA = "0xA69834", Offset = "0xA69834", VA = "0xA69834")]
	public Sprite GetToasterIcon(string Id)
	{
		return null;
	}

	[Token(Token = "0x6000452")]
	[Address(RVA = "0xA698D4", Offset = "0xA698D4", VA = "0xA698D4", Slot = "6")]
	public void OnBeforeSerialize()
	{
	}

	[Token(Token = "0x6000453")]
	[Address(RVA = "0xA698D8", Offset = "0xA698D8", VA = "0xA698D8", Slot = "7")]
	public void OnAfterDeserialize()
	{
	}
}
