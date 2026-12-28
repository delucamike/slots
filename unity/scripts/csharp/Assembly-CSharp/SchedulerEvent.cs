using System;
using System.Collections;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x200001A")]
public class SchedulerEvent
{
	[Token(Token = "0x4000077")]
	[FieldOffset(Offset = "0x10")]
	public string EventName;

	[Token(Token = "0x60000A1")]
	[Address(RVA = "0x968108", Offset = "0x968108", VA = "0x968108")]
	public SchedulerEvent()
	{
	}

	[Token(Token = "0x60000A2")]
	[Address(RVA = "0x968110", Offset = "0x968110", VA = "0x968110")]
	public IEnumerator Invoke()
	{
		return null;
	}
}
