using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x2000398")]
public class CompletionTracker : TrackerBase
{
	[Token(Token = "0x1700025B")]
	protected override List<Dictionary<string, TrackerProgression>> TrackerProgressions
	{
		[Token(Token = "0x6001704")]
		[Address(RVA = "0x948ED4", Offset = "0x948ED4", VA = "0x948ED4", Slot = "4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001705")]
		[Address(RVA = "0x948F34", Offset = "0x948F34", VA = "0x948F34", Slot = "5")]
		set
		{
		}
	}

	[Token(Token = "0x6001703")]
	[Address(RVA = "0x948ECC", Offset = "0x948ECC", VA = "0x948ECC")]
	public CompletionTracker()
	{
	}

	[Token(Token = "0x6001706")]
	[Address(RVA = "0x948F98", Offset = "0x948F98", VA = "0x948F98", Slot = "7")]
	protected override void SetDirty()
	{
	}

	[Token(Token = "0x6001707")]
	[Address(RVA = "0x948FFC", Offset = "0x948FFC", VA = "0x948FFC", Slot = "12")]
	protected override Type GetEnumType()
	{
		return null;
	}

	[Token(Token = "0x6001708")]
	[Address(RVA = "0x949004", Offset = "0x949004", VA = "0x949004", Slot = "8")]
	public override void EnableTracker()
	{
	}

	[Token(Token = "0x6001709")]
	[Address(RVA = "0x9491F8", Offset = "0x9491F8", VA = "0x9491F8", Slot = "9")]
	public override void DisableTracker()
	{
	}

	[Token(Token = "0x600170A")]
	[Address(RVA = "0x9493EC", Offset = "0x9493EC", VA = "0x9493EC")]
	private void OnChallengeCompleted(Challenge challenge)
	{
	}
}
