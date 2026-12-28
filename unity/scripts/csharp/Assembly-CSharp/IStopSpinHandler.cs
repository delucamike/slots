using System.Collections;
using Il2CppDummyDll;

[Token(Token = "0x2000307")]
public interface IStopSpinHandler : ISpinHandler
{
	[Token(Token = "0x60012B8")]
	IEnumerator HandleSpinStop(SpinOutcome spinResult);
}
