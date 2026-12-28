using Il2CppDummyDll;

namespace DeltaDNA;

[Token(Token = "0x200082F")]
public abstract class EventActionHandler
{
	[Token(Token = "0x6003047")]
	[Address(RVA = "0xC845A8", Offset = "0xC845A8", VA = "0xC845A8")]
	protected EventActionHandler()
	{
	}

	[Token(Token = "0x6003048")]
	internal abstract bool Handle(EventTrigger trigger, ActionStore store);

	[Token(Token = "0x6003049")]
	internal abstract string Type();
}
