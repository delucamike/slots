using Il2CppDummyDll;

namespace Newtonsoft.Json.Serialization;

[Token(Token = "0x200092F")]
public interface IReferenceResolver
{
	[Token(Token = "0x6003AB6")]
	object ResolveReference(object context, string reference);

	[Token(Token = "0x6003AB7")]
	string GetReference(object context, object value);

	[Token(Token = "0x6003AB8")]
	bool IsReferenced(object context, object value);

	[Token(Token = "0x6003AB9")]
	void AddReference(object context, string reference, object value);
}
