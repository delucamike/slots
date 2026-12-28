using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20007BA")]
public class AddButtonAttribute : PropertyAttribute
{
	[Token(Token = "0x400282C")]
	[FieldOffset(Offset = "0x18")]
	public string FunctionName;

	[Token(Token = "0x400282D")]
	[FieldOffset(Offset = "0x20")]
	public string DisplayName;

	[Token(Token = "0x400282E")]
	[FieldOffset(Offset = "0x28")]
	public string TestFunctionName;

	[Token(Token = "0x400282F")]
	[FieldOffset(Offset = "0x30")]
	public bool KeepProperty;

	[Token(Token = "0x4002830")]
	[FieldOffset(Offset = "0x31")]
	public bool RequiresCheckout;

	[Token(Token = "0x6002C62")]
	[Address(RVA = "0x19772DC", Offset = "0x19772DC", VA = "0x19772DC")]
	public AddButtonAttribute(string functionName, bool keepProperty = false)
	{
	}

	[Token(Token = "0x6002C63")]
	[Address(RVA = "0x1977328", Offset = "0x1977328", VA = "0x1977328")]
	public AddButtonAttribute(string functionName, string displayName, bool keepProperty = false)
	{
	}

	[Token(Token = "0x6002C64")]
	[Address(RVA = "0x1977378", Offset = "0x1977378", VA = "0x1977378")]
	public AddButtonAttribute(string functionName, string displayName, string testFunctionName, bool requiresCheckout, bool keepProperty = false)
	{
	}
}
