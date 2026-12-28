using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20000FC")]
public class SpecialEventsEffectsData : DesignDataHandler
{
	[Serializable]
	[Token(Token = "0x20000FD")]
	public class SpecialEffectsDictionaryValue : SerializedDictionary.Data<string, SpecialEffectsData>
	{
		[Serializable]
		[Token(Token = "0x20000FE")]
		public new class Dictionary : Dictionary<SpecialEffectsDictionaryValue>
		{
			[Token(Token = "0x600057D")]
			[Address(RVA = "0xA91F64", Offset = "0xA91F64", VA = "0xA91F64")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x600057C")]
		[Address(RVA = "0xA9207C", Offset = "0xA9207C", VA = "0xA9207C")]
		public SpecialEffectsDictionaryValue()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000FF")]
	public struct SpecialEffectsData
	{
		[Token(Token = "0x40004DA")]
		[FieldOffset(Offset = "0x0")]
		public string Target;

		[Token(Token = "0x40004DB")]
		[FieldOffset(Offset = "0x8")]
		public string Action;

		[Token(Token = "0x40004DC")]
		[FieldOffset(Offset = "0x10")]
		public string Value;
	}

	[Token(Token = "0x40004D8")]
	[FieldOffset(Offset = "0x18")]
	[ReadOnly]
	[SerializeField]
	private SpecialEffectsDictionaryValue.Dictionary _eventEffectDatas;

	[Token(Token = "0x40004D9")]
	private const string _kAllValue = "All";

	[Token(Token = "0x17000092")]
	public SpecialEffectsDictionaryValue.Dictionary EventEffectDatas
	{
		[Token(Token = "0x600057B")]
		[Address(RVA = "0xA90480", Offset = "0xA90480", VA = "0xA90480")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600057A")]
	[Address(RVA = "0xA91F00", Offset = "0xA91F00", VA = "0xA91F00")]
	public SpecialEventsEffectsData()
	{
	}
}
