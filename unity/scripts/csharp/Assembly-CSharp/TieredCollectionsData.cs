using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000107")]
public class TieredCollectionsData : DesignDataHandler
{
	[Serializable]
	[Token(Token = "0x2000108")]
	public class CollectionDefinitions : SerializedDictionary.Data<string>
	{
		[Serializable]
		[Token(Token = "0x2000109")]
		public new class Dictionary : Dictionary<CollectionDefinitions>
		{
			[Token(Token = "0x60005A6")]
			[Address(RVA = "0xAE939C", Offset = "0xAE939C", VA = "0xAE939C")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x40004F0")]
		[FieldOffset(Offset = "0x18")]
		public List<TieredCollectionDefinition> CollectionData;

		[Token(Token = "0x60005A5")]
		[Address(RVA = "0xAE934C", Offset = "0xAE934C", VA = "0xAE934C")]
		public CollectionDefinitions()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200010A")]
	public struct TieredCollectionDefinition
	{
		[Token(Token = "0x40004F1")]
		[FieldOffset(Offset = "0x0")]
		public string SlotId;

		[Token(Token = "0x40004F2")]
		[FieldOffset(Offset = "0x8")]
		public string CollectionDescription;

		[Token(Token = "0x40004F3")]
		[FieldOffset(Offset = "0x10")]
		public int Tier;

		[Token(Token = "0x40004F4")]
		[FieldOffset(Offset = "0x14")]
		public int PuzzlePieceNumber;

		[Token(Token = "0x40004F5")]
		[FieldOffset(Offset = "0x18")]
		public string ChallengeId;

		[Token(Token = "0x40004F6")]
		[FieldOffset(Offset = "0x20")]
		public int PuzzlePieceIndex;
	}

	[Token(Token = "0x40004ED")]
	[FieldOffset(Offset = "0x18")]
	[HideInInspector]
	[SerializeField]
	private CollectionDefinitions.Dictionary _tieredCollectionDefinitions;

	[Token(Token = "0x40004EE")]
	[FieldOffset(Offset = "0x0")]
	public static readonly int sMaxPuzzlePieces;

	[Token(Token = "0x40004EF")]
	[FieldOffset(Offset = "0x4")]
	public static readonly int sMaxNumberOfTiers;

	[Token(Token = "0x6000597")]
	[Address(RVA = "0xA5AA84", Offset = "0xA5AA84", VA = "0xA5AA84")]
	public TieredCollectionsData()
	{
	}

	[Token(Token = "0x6000598")]
	[Address(RVA = "0xA5AAEC", Offset = "0xA5AAEC", VA = "0xA5AAEC")]
	public static int GetTierFromProgress(float progression)
	{
		return default;
	}

	[Token(Token = "0x6000599")]
	[Address(RVA = "0xA5ABB4", Offset = "0xA5ABB4", VA = "0xA5ABB4")]
	public static int GetNumberOfPuzzlePiecesFromProgress(float progression)
	{
		return default;
	}

	[Token(Token = "0x600059A")]
	[Address(RVA = "0xA5AC4C", Offset = "0xA5AC4C", VA = "0xA5AC4C")]
	public static int GetPuzzlePieceNumberFromProgress(float progression)
	{
		return default;
	}

	[Token(Token = "0x600059B")]
	[Address(RVA = "0xA5ACD4", Offset = "0xA5ACD4", VA = "0xA5ACD4")]
	public CollectionDefinitions GetCollectionsDictionary(string slotId)
	{
		return null;
	}

	[Token(Token = "0x600059C")]
	[Address(RVA = "0xA5AD40", Offset = "0xA5AD40", VA = "0xA5AD40")]
	public string GetChallengeIdForSlot(string slotId, float progression)
	{
		return null;
	}

	[Token(Token = "0x600059D")]
	[Address(RVA = "0xA5AF20", Offset = "0xA5AF20", VA = "0xA5AF20")]
	public bool TryGetTieredCollectionDictionary(string slotId, out CollectionDefinitions collectionDefinition)
	{
		return default;
	}

	[Token(Token = "0x600059E")]
	[Address(RVA = "0xA5AD64", Offset = "0xA5AD64", VA = "0xA5AD64")]
	public TieredCollectionDefinition GetCollectionDefinition(string slotId, float progression)
	{
		return default;
	}

	[Token(Token = "0x600059F")]
	[Address(RVA = "0xA5AFC0", Offset = "0xA5AFC0", VA = "0xA5AFC0")]
	public string GetPuzzleDescriptionForSlotTier(string slotId, int tier)
	{
		return null;
	}

	[Token(Token = "0x60005A0")]
	[Address(RVA = "0xA5B0D4", Offset = "0xA5B0D4", VA = "0xA5B0D4")]
	public int GetUnlockedPuzzlePieceIndex(string slotId, float progression)
	{
		return default;
	}

	[Token(Token = "0x60005A1")]
	[Address(RVA = "0xA5B0F8", Offset = "0xA5B0F8", VA = "0xA5B0F8")]
	public bool IsPuzzleCompleted(string slotId, float progression)
	{
		return default;
	}

	[Token(Token = "0x60005A2")]
	[Address(RVA = "0xA5B184", Offset = "0xA5B184", VA = "0xA5B184")]
	public bool IsPuzzleCompletedForTier(string slotId, int tier, float progression)
	{
		return default;
	}

	[Token(Token = "0x60005A3")]
	[Address(RVA = "0xA5B248", Offset = "0xA5B248", VA = "0xA5B248")]
	public List<int> GetUnlockedPuzzlePieces(string slotId, float progression)
	{
		return null;
	}
}
