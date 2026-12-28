using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace DeltaDNA;

[Token(Token = "0x2000830")]
public class GameParametersHandler : EventActionHandler
{
	[Token(Token = "0x40029DE")]
	[FieldOffset(Offset = "0x10")]
	private readonly Action<Dictionary<string, object>> callback;

	[Token(Token = "0x600304A")]
	[Address(RVA = "0xC88E7C", Offset = "0xC88E7C", VA = "0xC88E7C")]
	public GameParametersHandler(Action<Dictionary<string, object>> callback)
	{
	}

	[Token(Token = "0x600304B")]
	[Address(RVA = "0xC88EA8", Offset = "0xC88EA8", VA = "0xC88EA8", Slot = "4")]
	internal override bool Handle(EventTrigger trigger, ActionStore store)
	{
		return default;
	}

	[Token(Token = "0x600304C")]
	[Address(RVA = "0xC89110", Offset = "0xC89110", VA = "0xC89110", Slot = "5")]
	internal override string Type()
	{
		return null;
	}
}
