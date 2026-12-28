using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Linq;

[Token(Token = "0x20008F1")]
[Attribute(Name = "DefaultMemberAttribute", RVA = "0x8568A4", Offset = "0x8568A4")]
public interface IJEnumerable<T> : IEnumerable<T>, IEnumerable where T : JToken
{
	// C# has no syntax for parameterized property 'Item'.
	// Its 'property:' attributes below are ignored by the compiler (CS0657).
	[property: Token(Token = "0x170006AF")]
	[Token(Token = "0x60037A0")]
	IJEnumerable<JToken> get_Item(object key);
}
