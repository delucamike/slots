using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000327")]
[Attribute(Name = "RequireComponent", RVA = "0x832308", Offset = "0x832308")]
public class TournamentScoreHandler : MonoBehaviour
{
	[Token(Token = "0x40012AA")]
	[FieldOffset(Offset = "0x30")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x40012AB")]
	[FieldOffset(Offset = "0x38")]
	private long _prizePoolContributionToDate;

	[Token(Token = "0x1700021C")]
	[field: Token(Token = "0x40012A6")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x83236C", Offset = "0x83236C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83236C", Offset = "0x83236C")]
	public bool IsPlayingForFirstTimeInThisLeaderboard
	{
		[Token(Token = "0x6001394")]
		[Address(RVA = "0xB07744", Offset = "0xB07744", VA = "0xB07744")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x83245C", Offset = "0x83245C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001395")]
		[Address(RVA = "0xB0774C", Offset = "0xB0774C", VA = "0xB0774C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x83246C", Offset = "0x83246C")]
		set
		{
		}
	}

	[Token(Token = "0x1700021D")]
	[field: Token(Token = "0x40012A7")]
	[field: FieldOffset(Offset = "0x1C")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8323A8", Offset = "0x8323A8")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8323A8", Offset = "0x8323A8")]
	public int NumberOfSpins
	{
		[Token(Token = "0x6001396")]
		[Address(RVA = "0xB07758", Offset = "0xB07758", VA = "0xB07758")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x83247C", Offset = "0x83247C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001397")]
		[Address(RVA = "0xB07760", Offset = "0xB07760", VA = "0xB07760")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x83248C", Offset = "0x83248C")]
		private set
		{
		}
	}

	[Token(Token = "0x1700021E")]
	[field: Token(Token = "0x40012A8")]
	[field: FieldOffset(Offset = "0x20")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8323E4", Offset = "0x8323E4")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8323E4", Offset = "0x8323E4")]
	public long AmountSpent
	{
		[Token(Token = "0x6001398")]
		[Address(RVA = "0xB07768", Offset = "0xB07768", VA = "0xB07768")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x83249C", Offset = "0x83249C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001399")]
		[Address(RVA = "0xB07770", Offset = "0xB07770", VA = "0xB07770")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8324AC", Offset = "0x8324AC")]
		private set
		{
		}
	}

	[Token(Token = "0x1700021F")]
	[field: Token(Token = "0x40012A9")]
	[field: FieldOffset(Offset = "0x28")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x832420", Offset = "0x832420")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x832420", Offset = "0x832420")]
	public long CreditsWon
	{
		[Token(Token = "0x600139A")]
		[Address(RVA = "0xB07778", Offset = "0xB07778", VA = "0xB07778")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8324BC", Offset = "0x8324BC")]
		get
		{
			return default;
		}
		[Token(Token = "0x600139B")]
		[Address(RVA = "0xB07780", Offset = "0xB07780", VA = "0xB07780")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8324CC", Offset = "0x8324CC")]
		private set
		{
		}
	}

	[Token(Token = "0x6001393")]
	[Address(RVA = "0xB0773C", Offset = "0xB0773C", VA = "0xB0773C")]
	public TournamentScoreHandler()
	{
	}

	[Token(Token = "0x600139C")]
	[Address(RVA = "0xB07788", Offset = "0xB07788", VA = "0xB07788")]
	private void Start()
	{
	}

	[Token(Token = "0x600139D")]
	[Address(RVA = "0xB078A4", Offset = "0xB078A4", VA = "0xB078A4")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x600139E")]
	[Address(RVA = "0xB07988", Offset = "0xB07988", VA = "0xB07988")]
	private void PostScoreToLeaderboard(SpinSequenceOutcome outcome)
	{
	}

	[Token(Token = "0x600139F")]
	[Address(RVA = "0xB07E58", Offset = "0xB07E58", VA = "0xB07E58")]
	public void OnLeaderboardIdListChanged()
	{
	}
}
