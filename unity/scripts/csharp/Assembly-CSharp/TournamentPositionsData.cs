using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000113")]
public class TournamentPositionsData : DesignDataHandler
{
	[Serializable]
	[Token(Token = "0x2000114")]
	public class TournamentPositionDefinitionDictionaryValue : SerializedDictionary.Data<string, TournamentPositionDefinition>
	{
		[Serializable]
		[Token(Token = "0x2000115")]
		public new class Dictionary : Dictionary<TournamentPositionDefinitionDictionaryValue>
		{
			[Token(Token = "0x60005B3")]
			[Address(RVA = "0xAFE918", Offset = "0xAFE918", VA = "0xAFE918")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x60005B2")]
		[Address(RVA = "0xAFEAE0", Offset = "0xAFEAE0", VA = "0xAFEAE0")]
		public TournamentPositionDefinitionDictionaryValue()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000116")]
	public struct TournamentPositionDefinition
	{
		[Token(Token = "0x4000510")]
		[FieldOffset(Offset = "0x0")]
		public string TournamentPositionId;

		[Token(Token = "0x4000511")]
		[FieldOffset(Offset = "0x8")]
		public int PlayerPosition;

		[Token(Token = "0x4000512")]
		[FieldOffset(Offset = "0x10")]
		public string RewardRatioId;

		[Token(Token = "0x4000513")]
		[FieldOffset(Offset = "0x18")]
		public int RankPoints;
	}

	[Token(Token = "0x400050F")]
	[FieldOffset(Offset = "0x18")]
	[HideInInspector]
	[SerializeField]
	private TournamentPositionDefinitionDictionaryValue.Dictionary _tournamentPositionDefinitions;

	[Token(Token = "0x60005B0")]
	[Address(RVA = "0xAFE8B4", Offset = "0xAFE8B4", VA = "0xAFE8B4")]
	public TournamentPositionsData()
	{
	}

	[Token(Token = "0x60005B1")]
	[Address(RVA = "0xAFE968", Offset = "0xAFE968", VA = "0xAFE968")]
	public bool TryGetTournamentPosition(string tournamentPositionId, out TournamentPositionDefinition tournamentPosition)
	{
		return default;
	}
}
