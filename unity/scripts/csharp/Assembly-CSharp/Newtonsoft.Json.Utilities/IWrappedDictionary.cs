using System.Collections;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Utilities;

[Token(Token = "0x2000954")]
internal interface IWrappedDictionary : IDictionary, ICollection, IEnumerable
{
	[Token(Token = "0x17000793")]
	object UnderlyingDictionary
	{
		[Token(Token = "0x6003C52")]
		get;
	}
}
