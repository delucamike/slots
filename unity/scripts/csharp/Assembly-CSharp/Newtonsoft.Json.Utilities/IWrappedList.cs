using System.Collections;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Utilities;

[Token(Token = "0x200095C")]
internal interface IWrappedList : IList, ICollection, IEnumerable
{
	[Token(Token = "0x170007A7")]
	object UnderlyingList
	{
		[Token(Token = "0x6003C9B")]
		get;
	}
}
