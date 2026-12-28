using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x20003A1")]
public class SessionTracker : TrackerBase
{
	[Token(Token = "0x20003A2")]
	public enum SessionSpecifier
	{
		[Token(Token = "0x40015F2")]
		Quantity,
		[Token(Token = "0x40015F3")]
		Away
	}

	[Token(Token = "0x40015F0")]
	[FieldOffset(Offset = "0x10")]
	private bool _shouldCheck;

	[Token(Token = "0x17000263")]
	protected override List<Dictionary<string, TrackerProgression>> TrackerProgressions
	{
		[Token(Token = "0x600172C")]
		[Address(RVA = "0x97D630", Offset = "0x97D630", VA = "0x97D630", Slot = "4")]
		get
		{
			return null;
		}
		[Token(Token = "0x600172D")]
		[Address(RVA = "0x97D690", Offset = "0x97D690", VA = "0x97D690", Slot = "5")]
		set
		{
		}
	}

	[Token(Token = "0x600172B")]
	[Address(RVA = "0x97D620", Offset = "0x97D620", VA = "0x97D620")]
	public SessionTracker()
	{
	}

	[Token(Token = "0x600172E")]
	[Address(RVA = "0x97D6F4", Offset = "0x97D6F4", VA = "0x97D6F4", Slot = "7")]
	protected override void SetDirty()
	{
	}

	[Token(Token = "0x600172F")]
	[Address(RVA = "0x97D758", Offset = "0x97D758", VA = "0x97D758", Slot = "12")]
	protected override Type GetEnumType()
	{
		return null;
	}

	[Token(Token = "0x6001730")]
	[Address(RVA = "0x97D7CC", Offset = "0x97D7CC", VA = "0x97D7CC", Slot = "8")]
	public override void EnableTracker()
	{
	}

	[Token(Token = "0x6001731")]
	[Address(RVA = "0x97D898", Offset = "0x97D898", VA = "0x97D898", Slot = "9")]
	public override void DisableTracker()
	{
	}

	[Token(Token = "0x6001732")]
	[Address(RVA = "0x97D89C", Offset = "0x97D89C", VA = "0x97D89C")]
	private void OnEnteringScene(string currentScene)
	{
	}
}
