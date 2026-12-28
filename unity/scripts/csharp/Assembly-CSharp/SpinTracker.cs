using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x20003A5")]
public class SpinTracker : TrackerBase
{
	[Token(Token = "0x17000265")]
	protected override List<Dictionary<string, TrackerProgression>> TrackerProgressions
	{
		[Token(Token = "0x600173B")]
		[Address(RVA = "0xA974CC", Offset = "0xA974CC", VA = "0xA974CC", Slot = "4")]
		get
		{
			return null;
		}
		[Token(Token = "0x600173C")]
		[Address(RVA = "0xA9752C", Offset = "0xA9752C", VA = "0xA9752C", Slot = "5")]
		set
		{
		}
	}

	[Token(Token = "0x600173A")]
	[Address(RVA = "0xA974C4", Offset = "0xA974C4", VA = "0xA974C4")]
	public SpinTracker()
	{
	}

	[Token(Token = "0x600173D")]
	[Address(RVA = "0xA97590", Offset = "0xA97590", VA = "0xA97590", Slot = "7")]
	protected override void SetDirty()
	{
	}

	[Token(Token = "0x600173E")]
	[Address(RVA = "0xA975F4", Offset = "0xA975F4", VA = "0xA975F4", Slot = "8")]
	public override void EnableTracker()
	{
	}

	[Token(Token = "0x600173F")]
	[Address(RVA = "0xA9776C", Offset = "0xA9776C", VA = "0xA9776C", Slot = "9")]
	public override void DisableTracker()
	{
	}

	[Token(Token = "0x6001740")]
	[Address(RVA = "0xA978E4", Offset = "0xA978E4", VA = "0xA978E4")]
	public void OnSpin(string location)
	{
	}

	[Token(Token = "0x6001741")]
	[Address(RVA = "0xA97994", Offset = "0xA97994", VA = "0xA97994", Slot = "12")]
	protected override Type GetEnumType()
	{
		return null;
	}
}
