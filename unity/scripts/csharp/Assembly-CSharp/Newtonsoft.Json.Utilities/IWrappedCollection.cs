using System.Collections;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Utilities;

[Token(Token = "0x200094F")]
internal interface IWrappedCollection : IList, ICollection, IEnumerable
{
	[Token(Token = "0x17000789")]
	object UnderlyingCollection
	{
		[Token(Token = "0x6003C1B")]
		get;
	}
}
