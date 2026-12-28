using System.Collections.Generic;
using Il2CppDummyDll;

namespace Bhvr;

[Token(Token = "0x20005B6")]
public interface InfoFetcher
{
	[Token(Token = "0x6002117")]
	List<string> FetchInfo();
}
