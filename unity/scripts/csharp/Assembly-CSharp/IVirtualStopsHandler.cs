using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x2000304")]
public interface IVirtualStopsHandler : ISpinHandler
{
	[Token(Token = "0x60012B5")]
	IEnumerator HandleVirtualStops(List<int> stops);
}
