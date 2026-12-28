using System.Collections;
using Il2CppDummyDll;

[Token(Token = "0x2000303")]
public interface IStartSpinHandler : ISpinHandler
{
	[Token(Token = "0x60012B4")]
	IEnumerator HandleSpinStart(SpinOutcome spinOutcome);
}
