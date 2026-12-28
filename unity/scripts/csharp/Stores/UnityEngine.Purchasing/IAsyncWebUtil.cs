using System;
using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x200005B")]
internal interface IAsyncWebUtil
{
	[Token(Token = "0x6000144")]
	void Get(string url, Action<string> responseHandler, Action<string> errorHandler);

	[Token(Token = "0x6000145")]
	void Schedule(Action a, int delayInSeconds);
}
