using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000100")]
public class SpecialEventsTrigger : DesignDataHandler
{
	[Serializable]
	[Token(Token = "0x2000101")]
	public class SpecialEventDefinitionDictionaryValue : SerializedDictionary.Data<string, TrackerManager.TriggerDefinition>
	{
		[Serializable]
		[Token(Token = "0x2000102")]
		public new class Dictionary : Dictionary<SpecialEventDefinitionDictionaryValue>
		{
			[Token(Token = "0x6000581")]
			[Address(RVA = "0xA92130", Offset = "0xA92130", VA = "0xA92130")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x6000580")]
		[Address(RVA = "0xA92180", Offset = "0xA92180", VA = "0xA92180")]
		public SpecialEventDefinitionDictionaryValue()
		{
		}
	}

	[Token(Token = "0x40004DD")]
	[FieldOffset(Offset = "0x18")]
	[HideInInspector]
	[SerializeField]
	private SpecialEventDefinitionDictionaryValue.Dictionary _eventTriggerDefinitions;

	[Token(Token = "0x17000093")]
	public SpecialEventDefinitionDictionaryValue.Dictionary EventTriggerDefinitions
	{
		[Token(Token = "0x600057F")]
		[Address(RVA = "0xA878F0", Offset = "0xA878F0", VA = "0xA878F0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600057E")]
	[Address(RVA = "0xA920CC", Offset = "0xA920CC", VA = "0xA920CC")]
	public SpecialEventsTrigger()
	{
	}
}
