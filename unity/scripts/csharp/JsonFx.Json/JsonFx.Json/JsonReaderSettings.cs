using Il2CppDummyDll;

namespace JsonFx.Json;

[Token(Token = "0x2000006")]
public class JsonReaderSettings
{
	[Token(Token = "0x4000006")]
	[FieldOffset(Offset = "0x10")]
	public TypeCoercionUtility Coercion;

	[Token(Token = "0x4000007")]
	[FieldOffset(Offset = "0x18")]
	private bool allowUnquotedObjectKeys;

	[Token(Token = "0x4000008")]
	[FieldOffset(Offset = "0x20")]
	private string typeHintName;

	[Token(Token = "0x17000002")]
	public bool AllowUnquotedObjectKeys
	{
		[Token(Token = "0x6000015")]
		[Address(RVA = "0x17A7684", Offset = "0x17A7684", VA = "0x17A7684")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000014")]
	[Address(RVA = "0x17A56CC", Offset = "0x17A56CC", VA = "0x17A56CC")]
	public JsonReaderSettings()
	{
	}

	[Token(Token = "0x6000016")]
	[Address(RVA = "0x17A7FA4", Offset = "0x17A7FA4", VA = "0x17A7FA4")]
	public bool IsTypeHintName(string name)
	{
		return default;
	}
}
