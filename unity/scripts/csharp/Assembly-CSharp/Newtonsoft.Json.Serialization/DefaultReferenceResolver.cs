using Il2CppDummyDll;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization;

[Token(Token = "0x2000929")]
internal class DefaultReferenceResolver : IReferenceResolver
{
	[Token(Token = "0x4002E0D")]
	[FieldOffset(Offset = "0x10")]
	private int _referenceCount;

	[Token(Token = "0x6003A99")]
	[Address(RVA = "0xBA6FB8", Offset = "0xBA6FB8", VA = "0xBA6FB8")]
	public DefaultReferenceResolver()
	{
	}

	[Token(Token = "0x6003A9A")]
	[Address(RVA = "0xBA6FC0", Offset = "0xBA6FC0", VA = "0xBA6FC0")]
	private BidirectionalDictionary<string, object> GetMappings(object context)
	{
		return null;
	}

	[Token(Token = "0x6003A9B")]
	[Address(RVA = "0xBA71B8", Offset = "0xBA71B8", VA = "0xBA71B8", Slot = "4")]
	public object ResolveReference(object context, string reference)
	{
		return null;
	}

	[Token(Token = "0x6003A9C")]
	[Address(RVA = "0xBA7244", Offset = "0xBA7244", VA = "0xBA7244", Slot = "5")]
	public string GetReference(object context, object value)
	{
		return null;
	}

	[Token(Token = "0x6003A9D")]
	[Address(RVA = "0xBA7350", Offset = "0xBA7350", VA = "0xBA7350", Slot = "7")]
	public void AddReference(object context, string reference, object value)
	{
	}

	[Token(Token = "0x6003A9E")]
	[Address(RVA = "0xBA73CC", Offset = "0xBA73CC", VA = "0xBA73CC", Slot = "6")]
	public bool IsReferenced(object context, object value)
	{
		return default;
	}
}
