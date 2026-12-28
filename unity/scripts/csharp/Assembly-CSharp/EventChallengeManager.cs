using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x2000354")]
public class EventChallengeManager
{
	[Token(Token = "0x4001448")]
	[FieldOffset(Offset = "0x10")]
	private List<string> _challengeGroupsToCreate;

	[Token(Token = "0x4001449")]
	[FieldOffset(Offset = "0x0")]
	private static EventChallengeManager _instance;

	[Token(Token = "0x1700023A")]
	public static EventChallengeManager Instance
	{
		[Token(Token = "0x6001538")]
		[Address(RVA = "0x938B04", Offset = "0x938B04", VA = "0x938B04")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001537")]
	[Address(RVA = "0x93A3FC", Offset = "0x93A3FC", VA = "0x93A3FC")]
	private EventChallengeManager()
	{
	}

	[Token(Token = "0x6001539")]
	[Address(RVA = "0x93A9C0", Offset = "0x93A9C0", VA = "0x93A9C0")]
	public List<Challenge> GetEventChallenges(string challengeGroupId)
	{
		return null;
	}

	[Token(Token = "0x600153A")]
	[Address(RVA = "0x93A550", Offset = "0x93A550", VA = "0x93A550")]
	private void OnLoaded()
	{
	}

	[Token(Token = "0x600153B")]
	[Address(RVA = "0x938B80", Offset = "0x938B80", VA = "0x938B80")]
	public void AddEventChallengeGroup(string challengeGroupId)
	{
	}

	[Token(Token = "0x600153C")]
	[Address(RVA = "0x93AA4C", Offset = "0x93AA4C", VA = "0x93AA4C")]
	private void CreateChallenges()
	{
	}

	[Token(Token = "0x600153D")]
	[Address(RVA = "0x939248", Offset = "0x939248", VA = "0x939248")]
	public void RemoveEventChallengeGroup(string challengeGroupId)
	{
	}
}
