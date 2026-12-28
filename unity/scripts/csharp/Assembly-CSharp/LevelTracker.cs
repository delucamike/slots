using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

[Token(Token = "0x200039C")]
public class LevelTracker : TrackerBase
{
	[Token(Token = "0x200039D")]
	public enum LevelSpecifier
	{
		[Token(Token = "0x40015EB")]
		Gain,
		[Token(Token = "0x40015EC")]
		Reach,
		[Token(Token = "0x40015ED")]
		Multiplier,
		[Token(Token = "0x40015EE")]
		EndsIn
	}

	[Token(Token = "0x1700025F")]
	protected override List<Dictionary<string, TrackerProgression>> TrackerProgressions
	{
		[Token(Token = "0x6001717")]
		[Address(RVA = "0x90ECC0", Offset = "0x90ECC0", VA = "0x90ECC0", Slot = "4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6001718")]
		[Address(RVA = "0x90ED20", Offset = "0x90ED20", VA = "0x90ED20", Slot = "5")]
		set
		{
		}
	}

	[Token(Token = "0x6001716")]
	[Address(RVA = "0x90ECB8", Offset = "0x90ECB8", VA = "0x90ECB8")]
	public LevelTracker()
	{
	}

	[Token(Token = "0x6001719")]
	[Address(RVA = "0x90ED84", Offset = "0x90ED84", VA = "0x90ED84", Slot = "7")]
	protected override void SetDirty()
	{
	}

	[Token(Token = "0x600171A")]
	[Address(RVA = "0x90EDE8", Offset = "0x90EDE8", VA = "0x90EDE8", Slot = "12")]
	protected override Type GetEnumType()
	{
		return null;
	}

	[Token(Token = "0x600171B")]
	[Address(RVA = "0x90EE5C", Offset = "0x90EE5C", VA = "0x90EE5C", Slot = "8")]
	public override void EnableTracker()
	{
	}

	[Token(Token = "0x600171C")]
	[Address(RVA = "0x90EF04", Offset = "0x90EF04", VA = "0x90EF04", Slot = "9")]
	public override void DisableTracker()
	{
	}

	[Token(Token = "0x600171D")]
	[Address(RVA = "0x90EFAC", Offset = "0x90EFAC", VA = "0x90EFAC")]
	private void OnLevelGained(int levelGain)
	{
	}

	[Token(Token = "0x600171E")]
	[Address(RVA = "0x90F068", Offset = "0x90F068", VA = "0x90F068", Slot = "11")]
	protected override TrackerProgression CreateProgression(Action<TrackerProgression> onComplete, long goal, long goalCount, [Optional][DefaultParameterValue(true)] bool trackValue, [Optional] string specifierString, [Optional] string location)
	{
		return null;
	}
}
