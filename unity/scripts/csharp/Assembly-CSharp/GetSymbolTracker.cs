using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x200039A")]
public class GetSymbolTracker : SymbolParentTracker
{
	[Token(Token = "0x1700025D")]
	protected override List<Dictionary<string, TrackerProgression>> TrackerProgressions
	{
		[Token(Token = "0x600170E")]
		[Address(RVA = "0x9A9204", Offset = "0x9A9204", VA = "0x9A9204", Slot = "4")]
		get
		{
			return null;
		}
		[Token(Token = "0x600170F")]
		[Address(RVA = "0x9A9264", Offset = "0x9A9264", VA = "0x9A9264", Slot = "5")]
		set
		{
		}
	}

	[Token(Token = "0x1700025E")]
	protected override bool SaveOnCreate
	{
		[Token(Token = "0x6001710")]
		[Address(RVA = "0x9A92C8", Offset = "0x9A92C8", VA = "0x9A92C8", Slot = "6")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x600170D")]
	[Address(RVA = "0x9A91FC", Offset = "0x9A91FC", VA = "0x9A91FC")]
	public GetSymbolTracker()
	{
	}

	[Token(Token = "0x6001711")]
	[Address(RVA = "0x9A92D0", Offset = "0x9A92D0", VA = "0x9A92D0", Slot = "7")]
	protected override void SetDirty()
	{
	}

	[Token(Token = "0x6001712")]
	[Address(RVA = "0x9A9334", Offset = "0x9A9334", VA = "0x9A9334", Slot = "14")]
	protected override void OnSpinResult(SpinOutcome spinOutcome)
	{
	}

	[Token(Token = "0x6001713")]
	[Address(RVA = "0x9A96E0", Offset = "0x9A96E0", VA = "0x9A96E0", Slot = "12")]
	protected override Type GetEnumType()
	{
		return null;
	}

	[Token(Token = "0x6001714")]
	[Address(RVA = "0x9A96E8", Offset = "0x9A96E8", VA = "0x9A96E8", Slot = "10")]
	protected override int GetSpecifierIndex(string specifier)
	{
		return default;
	}
}
