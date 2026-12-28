using System.Collections.Generic;
using Il2CppDummyDll;

namespace RestSharp;

[Token(Token = "0x2000015")]
public interface IRestClient
{
	[Token(Token = "0x17000061")]
	IList<Parameter> DefaultParameters
	{
		[Token(Token = "0x60000EA")]
		get;
	}
}
