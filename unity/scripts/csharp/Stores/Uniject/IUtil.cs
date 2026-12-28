using System;
using System.Collections;
using Il2CppDummyDll;

namespace Uniject;

[Token(Token = "0x2000002")]
internal interface IUtil
{
	[Token(Token = "0x6000001")]
	object InitiateCoroutine(IEnumerator start);

	[Token(Token = "0x6000002")]
	void InitiateCoroutine(IEnumerator start, int delayInSeconds);

	[Token(Token = "0x6000003")]
	void RunOnMainThread(Action runnable);

	[Token(Token = "0x6000004")]
	void AddPauseListener(Action<bool> runnable);
}
