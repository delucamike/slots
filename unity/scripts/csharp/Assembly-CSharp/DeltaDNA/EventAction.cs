using System.Collections.Generic;
using System.Collections.ObjectModel;
using Il2CppDummyDll;

namespace DeltaDNA;

[Token(Token = "0x200082E")]
public sealed class EventAction
{
	[Token(Token = "0x40029D8")]
	[FieldOffset(Offset = "0x0")]
	internal static readonly ReadOnlyCollection<EventTrigger> EMPTY_TRIGGERS;

	[Token(Token = "0x40029D9")]
	[FieldOffset(Offset = "0x10")]
	private readonly GameEvent evnt;

	[Token(Token = "0x40029DA")]
	[FieldOffset(Offset = "0x18")]
	private readonly ReadOnlyCollection<EventTrigger> triggers;

	[Token(Token = "0x40029DB")]
	[FieldOffset(Offset = "0x20")]
	private readonly Settings settings;

	[Token(Token = "0x40029DC")]
	[FieldOffset(Offset = "0x28")]
	private readonly ActionStore store;

	[Token(Token = "0x40029DD")]
	[FieldOffset(Offset = "0x30")]
	private readonly List<EventActionHandler> handlers;

	[Token(Token = "0x6003042")]
	[Address(RVA = "0xC83EF4", Offset = "0xC83EF4", VA = "0xC83EF4")]
	internal EventAction(GameEvent evnt, ReadOnlyCollection<EventTrigger> triggers, ActionStore store, Settings settings)
	{
	}

	[Token(Token = "0x6003043")]
	[Address(RVA = "0xC83F90", Offset = "0xC83F90", VA = "0xC83F90")]
	public EventAction Add(EventActionHandler handler)
	{
		return null;
	}

	[Token(Token = "0x6003044")]
	[Address(RVA = "0xC84030", Offset = "0xC84030", VA = "0xC84030")]
	public void Run()
	{
	}

	[Token(Token = "0x6003045")]
	[Address(RVA = "0xC84474", Offset = "0xC84474", VA = "0xC84474")]
	internal static EventAction CreateEmpty(GameEvent evnt)
	{
		return null;
	}
}
