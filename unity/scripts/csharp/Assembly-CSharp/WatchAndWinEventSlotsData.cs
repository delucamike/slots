using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x200011B")]
public class WatchAndWinEventSlotsData : DesignDataHandler
{
	[Serializable]
	[Token(Token = "0x200011C")]
	public class WatchAndWinEventSlotsDataDictionaryValue : SerializedDictionary.Data<string, WatchAndWinEventSlotDefinition>
	{
		[Serializable]
		[Token(Token = "0x200011D")]
		public new class Dictionary : Dictionary<WatchAndWinEventSlotsDataDictionaryValue>
		{
			[Token(Token = "0x60005BC")]
			[Address(RVA = "0x9D8510", Offset = "0x9D8510", VA = "0x9D8510")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x60005BB")]
		[Address(RVA = "0x9D8688", Offset = "0x9D8688", VA = "0x9D8688")]
		public WatchAndWinEventSlotsDataDictionaryValue()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200011E")]
	public class WatchAndWinEventSlotDefinition
	{
		[Serializable]
		[Token(Token = "0x200011F")]
		public class ConfigurationElement
		{
			[Token(Token = "0x400051A")]
			[FieldOffset(Offset = "0x10")]
			public string SlotId;

			[Token(Token = "0x400051B")]
			[FieldOffset(Offset = "0x18")]
			public int SymbolGroupId;

			[Token(Token = "0x60005BE")]
			[Address(RVA = "0x9D8680", Offset = "0x9D8680", VA = "0x9D8680")]
			public ConfigurationElement()
			{
			}
		}

		[Token(Token = "0x4000518")]
		[FieldOffset(Offset = "0x10")]
		public string Id;

		[Token(Token = "0x4000519")]
		[FieldOffset(Offset = "0x18")]
		public List<ConfigurationElement> ConfigurationsElements;

		[Token(Token = "0x60005BD")]
		[Address(RVA = "0x9D860C", Offset = "0x9D860C", VA = "0x9D860C")]
		public WatchAndWinEventSlotDefinition()
		{
		}
	}

	[Token(Token = "0x4000517")]
	[FieldOffset(Offset = "0x18")]
	[HideInInspector]
	[SerializeField]
	private WatchAndWinEventSlotsDataDictionaryValue.Dictionary _watchAndWinEventSlotsDefinitions;

	[Token(Token = "0x60005B9")]
	[Address(RVA = "0x9D84AC", Offset = "0x9D84AC", VA = "0x9D84AC")]
	public WatchAndWinEventSlotsData()
	{
	}

	[Token(Token = "0x60005BA")]
	[Address(RVA = "0x9D8560", Offset = "0x9D8560", VA = "0x9D8560")]
	public bool TryGetWatchAndWinEventSlotDefinition(string eventId, out WatchAndWinEventSlotDefinition definition)
	{
		return default;
	}
}
