using Il2CppDummyDll;

namespace Newtonsoft.Json.Serialization;

[Token(Token = "0x2000930")]
public interface IValueProvider
{
	[Token(Token = "0x6003ABA")]
	void SetValue(object target, object value);

	[Token(Token = "0x6003ABB")]
	object GetValue(object target);
}
