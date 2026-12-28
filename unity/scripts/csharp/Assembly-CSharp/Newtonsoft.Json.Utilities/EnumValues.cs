using System.Collections.ObjectModel;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Utilities;

[Token(Token = "0x2000959")]
internal class EnumValues<T> : KeyedCollection<string, EnumValue<T>> where T : struct
{
	[Token(Token = "0x6003C8D")]
	public EnumValues()
	{
	}

	[Token(Token = "0x6003C8E")]
	protected override string GetKeyForItem(EnumValue<T> item)
	{
		return null;
	}
}
