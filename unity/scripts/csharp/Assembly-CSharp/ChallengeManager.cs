using System;
using System.Collections.Generic;
using Bhvr;
using Il2CppDummyDll;

[Token(Token = "0x2000071")]
public class ChallengeManager : ManagerSingleton<ChallengeManager>
{
	[Token(Token = "0x40002F7")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81C638", Offset = "0x81C638")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81C638", Offset = "0x81C638")]
	private Action<Challenge> m_OnChallengeComplete;

	[Token(Token = "0x40002F8")]
	[FieldOffset(Offset = "0x20")]
	private Dictionary<string, List<Challenge>> _challengesByCategory;

	[Token(Token = "0x40002F9")]
	[FieldOffset(Offset = "0x28")]
	private List<Challenge> _emptyList;

	[Token(Token = "0x40002FA")]
	[FieldOffset(Offset = "0x30")]
	private List<Challenge> _challengesToDisplay;

	[Token(Token = "0x40002FB")]
	[FieldOffset(Offset = "0x38")]
	private SlotMachine _currentSlotMachine;

	[Token(Token = "0x40002FC")]
	[FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81C674", Offset = "0x81C674")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81C674", Offset = "0x81C674")]
	private Action m_OnLoaded;

	[Token(Token = "0x17000055")]
	[field: Token(Token = "0x40002FD")]
	[field: FieldOffset(Offset = "0x48")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81C6B0", Offset = "0x81C6B0")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81C6B0", Offset = "0x81C6B0")]
	public bool IsLoaded
	{
		[Token(Token = "0x6000416")]
		[Address(RVA = "0xA6A160", Offset = "0xA6A160", VA = "0xA6A160")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81C6EC", Offset = "0x81C6EC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000417")]
		[Address(RVA = "0xA6A168", Offset = "0xA6A168", VA = "0xA6A168")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81C6FC", Offset = "0x81C6FC")]
		set
		{
		}
	}

	[Token(Token = "0x1400004A")]
	public event Action<Challenge> OnChallengeComplete
	{
		[Token(Token = "0x6000412")]
		[Address(RVA = "0xA69DC0", Offset = "0xA69DC0", VA = "0xA69DC0")]
		add
		{
		}
		[Token(Token = "0x6000413")]
		[Address(RVA = "0xA69EA8", Offset = "0xA69EA8", VA = "0xA69EA8")]
		remove
		{
		}
	}

	[Token(Token = "0x1400004B")]
	public event Action OnLoaded
	{
		[Token(Token = "0x6000414")]
		[Address(RVA = "0xA69F90", Offset = "0xA69F90", VA = "0xA69F90")]
		add
		{
		}
		[Token(Token = "0x6000415")]
		[Address(RVA = "0xA6A078", Offset = "0xA6A078", VA = "0xA6A078")]
		remove
		{
		}
	}

	[Token(Token = "0x6000411")]
	[Address(RVA = "0xA69D00", Offset = "0xA69D00", VA = "0xA69D00")]
	public ChallengeManager()
	{
	}

	[Token(Token = "0x6000418")]
	[Address(RVA = "0xA6A174", Offset = "0xA6A174", VA = "0xA6A174", Slot = "5")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6000419")]
	[Address(RVA = "0xA6A22C", Offset = "0xA6A22C", VA = "0xA6A22C", Slot = "7")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x600041A")]
	[Address(RVA = "0xA6A424", Offset = "0xA6A424", VA = "0xA6A424")]
	public void StartUp()
	{
	}

	[Token(Token = "0x600041B")]
	[Address(RVA = "0xA6AC24", Offset = "0xA6AC24", VA = "0xA6AC24")]
	private void OnSlotLoaded(SlotMachine slot)
	{
	}

	[Token(Token = "0x600041C")]
	[Address(RVA = "0xA6AD5C", Offset = "0xA6AD5C", VA = "0xA6AD5C")]
	public Challenge AddChallenge(ChallengeFactory.ChallengeData challengeData, string category)
	{
		return null;
	}

	[Token(Token = "0x600041D")]
	[Address(RVA = "0xA6AAF0", Offset = "0xA6AAF0", VA = "0xA6AAF0")]
	private void AddChallengeToCategory(Challenge challenge)
	{
	}

	[Token(Token = "0x600041E")]
	[Address(RVA = "0xA6AEB4", Offset = "0xA6AEB4", VA = "0xA6AEB4")]
	public void RemoveChallenge(Challenge challenge)
	{
	}

	[Token(Token = "0x600041F")]
	[Address(RVA = "0xA6B084", Offset = "0xA6B084", VA = "0xA6B084")]
	public void RemoveChallenges(string category)
	{
	}

	[Token(Token = "0x6000420")]
	[Address(RVA = "0xA68178", Offset = "0xA68178", VA = "0xA68178")]
	public List<Challenge> GetChallenges(string category)
	{
		return null;
	}

	[Token(Token = "0x6000421")]
	[Address(RVA = "0xA6B30C", Offset = "0xA6B30C", VA = "0xA6B30C")]
	private void OnThreshold(Challenge challenge)
	{
	}

	[Token(Token = "0x6000422")]
	[Address(RVA = "0xA6B554", Offset = "0xA6B554", VA = "0xA6B554")]
	private void OnChallengeCompleted(Challenge challenge)
	{
	}

	[Token(Token = "0x6000423")]
	[Address(RVA = "0xA6B908", Offset = "0xA6B908", VA = "0xA6B908")]
	private bool IsSimilarChallenge(Challenge challenge1, Challenge challenge2)
	{
		return default;
	}

	[Token(Token = "0x6000424")]
	[Address(RVA = "0xA6B9F8", Offset = "0xA6B9F8", VA = "0xA6B9F8")]
	private void ShowChallengeToasters(SpinSequenceOutcome outcome)
	{
	}

	[Token(Token = "0x6000425")]
	[Address(RVA = "0xA6BB14", Offset = "0xA6BB14", VA = "0xA6BB14")]
	private void ShowToaster(Challenge challenge)
	{
	}
}
