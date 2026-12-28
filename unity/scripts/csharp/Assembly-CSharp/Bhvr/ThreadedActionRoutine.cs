using System;
using System.Runtime.InteropServices;
using System.Threading;
using Il2CppDummyDll;

namespace Bhvr;

[Token(Token = "0x20005E5")]
public class ThreadedActionRoutine : CustomRoutine
{
	[Token(Token = "0x4002200")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	private Action _action;

	[Token(Token = "0x4002201")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	private Thread _thread;

	[Token(Token = "0x170002FF")]
	protected override bool MustFinish
	{
		[Token(Token = "0x6002208")]
		[Address(RVA = "0x195F7B8", Offset = "0x195F7B8", VA = "0x195F7B8", Slot = "7")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6002206")]
	[Address(RVA = "0x195F6BC", Offset = "0x195F6BC", VA = "0x195F6BC")]
	public ThreadedActionRoutine(Action threadedAction, [Optional] string name)
	{
	}

	[Token(Token = "0x6002207")]
	[Address(RVA = "0x195F6F0", Offset = "0x195F6F0", VA = "0x195F6F0", Slot = "11")]
	protected override void OnStarted()
	{
	}
}
