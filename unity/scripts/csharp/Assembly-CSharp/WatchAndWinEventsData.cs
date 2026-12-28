using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000117")]
public class WatchAndWinEventsData : DesignDataHandler
{
	[Serializable]
	[Token(Token = "0x2000118")]
	public class WatchAndWinEventsDataDictionaryValue : SerializedDictionary.Data<string, WatchAndWinEventDefinition>
	{
		[Serializable]
		[Token(Token = "0x2000119")]
		public new class Dictionary : Dictionary<WatchAndWinEventsDataDictionaryValue>
		{
			[Token(Token = "0x60005B7")]
			[Address(RVA = "0x9D8358", Offset = "0x9D8358", VA = "0x9D8358")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x60005B6")]
		[Address(RVA = "0x9D845C", Offset = "0x9D845C", VA = "0x9D845C")]
		public WatchAndWinEventsDataDictionaryValue()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200011A")]
	public class WatchAndWinEventDefinition
	{
		[Token(Token = "0x4000515")]
		[FieldOffset(Offset = "0x10")]
		public string[] ConfigurationsId;

		[Token(Token = "0x4000516")]
		[FieldOffset(Offset = "0x18")]
		public string WinningConfiguration;

		[Token(Token = "0x60005B8")]
		[Address(RVA = "0x9D8454", Offset = "0x9D8454", VA = "0x9D8454")]
		public WatchAndWinEventDefinition()
		{
		}
	}

	[Token(Token = "0x4000514")]
	[FieldOffset(Offset = "0x18")]
	[HideInInspector]
	[SerializeField]
	private WatchAndWinEventsDataDictionaryValue.Dictionary _watchAndWinEventsDefinitions;

	[Token(Token = "0x60005B4")]
	[Address(RVA = "0x9D82F4", Offset = "0x9D82F4", VA = "0x9D82F4")]
	public WatchAndWinEventsData()
	{
	}

	[Token(Token = "0x60005B5")]
	[Address(RVA = "0x9D83A8", Offset = "0x9D83A8", VA = "0x9D83A8")]
	public bool TryGetWatchAndWinEventDefinition(string eventId, out WatchAndWinEventDefinition definition)
	{
		return default;
	}
}
