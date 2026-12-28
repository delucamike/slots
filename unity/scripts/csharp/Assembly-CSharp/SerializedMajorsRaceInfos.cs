using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002EC")]
public class SerializedMajorsRaceInfos : SerializedParent<SerializedMajorsRaceInfos>
{
	[Serializable]
	[Token(Token = "0x20002ED")]
	public class MajorsRaceInfosPerBet
	{
		[Serializable]
		[Token(Token = "0x20002EE")]
		public class ContestantProgress
		{
			[Token(Token = "0x4001162")]
			[FieldOffset(Offset = "0x10")]
			public string MajorSymbol;

			[Token(Token = "0x4001163")]
			[FieldOffset(Offset = "0x18")]
			public int Progress;

			[Token(Token = "0x600122C")]
			[Address(RVA = "0x971C38", Offset = "0x971C38", VA = "0x971C38")]
			public ContestantProgress()
			{
			}
		}

		[Token(Token = "0x4001160")]
		[FieldOffset(Offset = "0x10")]
		public List<ContestantProgress> ContestantsProgress;

		[Token(Token = "0x4001161")]
		[FieldOffset(Offset = "0x18")]
		public string ChosenContestantSymbol;

		[Token(Token = "0x6001227")]
		[Address(RVA = "0x971908", Offset = "0x971908", VA = "0x971908")]
		public MajorsRaceInfosPerBet()
		{
		}

		[Token(Token = "0x6001228")]
		[Address(RVA = "0x97103C", Offset = "0x97103C", VA = "0x97103C")]
		public void AddNewContestant(string majorSymbol)
		{
		}

		[Token(Token = "0x6001229")]
		[Address(RVA = "0x970B14", Offset = "0x970B14", VA = "0x970B14")]
		public void UpdateProgress(string majorSymbol, int progress)
		{
		}

		[Token(Token = "0x600122A")]
		[Address(RVA = "0x971C48", Offset = "0x971C48", VA = "0x971C48")]
		public int GetProgress(string majorSymbol)
		{
			return default;
		}

		[Token(Token = "0x600122B")]
		[Address(RVA = "0x971374", Offset = "0x971374", VA = "0x971374")]
		public void SetChosenContestant(string majorSymbol)
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20002EF")]
	public class MajorsRaceSave
	{
		[Token(Token = "0x4001164")]
		[FieldOffset(Offset = "0x10")]
		public string SlotId;

		[Token(Token = "0x4001165")]
		[FieldOffset(Offset = "0x18")]
		public MajorsRaceInfosPerBet[] RaceInfos;

		[Token(Token = "0x600122D")]
		[Address(RVA = "0x97187C", Offset = "0x97187C", VA = "0x97187C")]
		public MajorsRaceSave(string slotId)
		{
		}
	}

	[Token(Token = "0x400115E")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[AttributeAttribute(Name = "SerializedAsAttribute", RVA = "0x82F7E8", Offset = "0x82F7E8")]
	private List<MajorsRaceSave> _majorsRaceSaves;

	[Token(Token = "0x400115F")]
	[FieldOffset(Offset = "0x30")]
	private BetTables _betTables;

	[Token(Token = "0x6001219")]
	[Address(RVA = "0x970824", Offset = "0x970824", VA = "0x970824")]
	public SerializedMajorsRaceInfos()
	{
	}

	[Token(Token = "0x600121A")]
	[Address(RVA = "0x9708F8", Offset = "0x9708F8", VA = "0x9708F8", Slot = "9")]
	protected override void CreateDefault()
	{
	}

	[Token(Token = "0x600121B")]
	[Address(RVA = "0x970954", Offset = "0x970954", VA = "0x970954")]
	public void SaveContestantProgressForBet(string slotId, long bet, string majorSymbol, int progress)
	{
	}

	[Token(Token = "0x600121C")]
	[Address(RVA = "0x970BF8", Offset = "0x970BF8", VA = "0x970BF8")]
	public void ResetMajorsProgressForBet(string slotId, long bet)
	{
	}

	[Token(Token = "0x600121D")]
	[Address(RVA = "0x970D24", Offset = "0x970D24", VA = "0x970D24")]
	public bool HasRaceStarted(string slotId, long bet)
	{
		return default;
	}

	[Token(Token = "0x600121E")]
	[Address(RVA = "0x970DB0", Offset = "0x970DB0", VA = "0x970DB0")]
	public bool HasRaceProgressed(string slotId, long bet)
	{
		return default;
	}

	[Token(Token = "0x600121F")]
	[Address(RVA = "0x970EF0", Offset = "0x970EF0", VA = "0x970EF0")]
	public void AddNewContestantToRace(string slotId, string majorSymbol)
	{
	}

	[Token(Token = "0x6001220")]
	[Address(RVA = "0x9710E4", Offset = "0x9710E4", VA = "0x9710E4")]
	public void ClearContestantToRace(string slotId)
	{
	}

	[Token(Token = "0x6001221")]
	[Address(RVA = "0x971230", Offset = "0x971230", VA = "0x971230")]
	public void SetChosenContestant(string slotId, string majorSymbol)
	{
	}

	[Token(Token = "0x6001222")]
	[Address(RVA = "0x97137C", Offset = "0x97137C", VA = "0x97137C")]
	public void SetChosenContestantForBet(string slotId, long bet, string majorSymbol)
	{
	}

	[Token(Token = "0x6001223")]
	[Address(RVA = "0x97099C", Offset = "0x97099C", VA = "0x97099C")]
	public MajorsRaceInfosPerBet GetSaveForBet(string slotId, long bet)
	{
		return null;
	}

	[Token(Token = "0x6001224")]
	[Address(RVA = "0x971714", Offset = "0x971714", VA = "0x971714")]
	public bool CheckChosenContestantSymbol(string slotId)
	{
		return default;
	}

	[Token(Token = "0x6001225")]
	[Address(RVA = "0x9713B8", Offset = "0x9713B8", VA = "0x9713B8")]
	private MajorsRaceSave CreateSave(string slotId)
	{
		return null;
	}

	[Token(Token = "0x6001226")]
	[Address(RVA = "0x971608", Offset = "0x971608", VA = "0x971608")]
	private int GetBetIndex(string slotId, long bet)
	{
		return default;
	}
}
