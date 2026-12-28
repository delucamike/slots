using System;
using Il2CppDummyDll;

namespace DeltaDNA;

[Token(Token = "0x2000831")]
public class ImageMessageHandler : EventActionHandler
{
	[Token(Token = "0x40029DF")]
	[FieldOffset(Offset = "0x10")]
	private readonly DDNA ddna;

	[Token(Token = "0x40029E0")]
	[FieldOffset(Offset = "0x18")]
	private readonly Action<ImageMessage> callback;

	[Token(Token = "0x600304D")]
	[Address(RVA = "0xC8FC88", Offset = "0xC8FC88", VA = "0xC8FC88")]
	public ImageMessageHandler(DDNA ddna, Action<ImageMessage> callback)
	{
	}

	[Token(Token = "0x600304E")]
	[Address(RVA = "0xC8FCC0", Offset = "0xC8FCC0", VA = "0xC8FCC0", Slot = "4")]
	internal override bool Handle(EventTrigger trigger, ActionStore store)
	{
		return default;
	}

	[Token(Token = "0x600304F")]
	[Address(RVA = "0xC8FEE0", Offset = "0xC8FEE0", VA = "0xC8FEE0", Slot = "5")]
	internal override string Type()
	{
		return null;
	}
}
