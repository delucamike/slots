using System;
using Il2CppDummyDll;

[Token(Token = "0x20007BD")]
public class ChildTransformAttribute : BaseVisibilityAttribute
{
	[Token(Token = "0x4002835")]
	[FieldOffset(Offset = "0x28")]
	public Type ComponentRequired;

	[Token(Token = "0x4002836")]
	[FieldOffset(Offset = "0x30")]
	public bool IncludeAttachments;

	[Token(Token = "0x4002837")]
	[FieldOffset(Offset = "0x31")]
	public bool IncludeHierarchy;

	[Token(Token = "0x4002838")]
	[FieldOffset(Offset = "0x32")]
	public bool AllowEmpty;

	[Token(Token = "0x4002839")]
	[FieldOffset(Offset = "0x38")]
	public string TargetObject;

	[Token(Token = "0x6002C67")]
	[Address(RVA = "0xA6DB94", Offset = "0xA6DB94", VA = "0xA6DB94")]
	public ChildTransformAttribute(bool includeHierarchy = true, bool allowEmpty = true, bool includeAttachments = true)
	{
	}

	[Token(Token = "0x6002C68")]
	[Address(RVA = "0xA6DC84", Offset = "0xA6DC84", VA = "0xA6DC84")]
	public ChildTransformAttribute(Type componentRequired, bool includeHierarchy = true, bool allowEmpty = true, string targetObject = "", bool includeAttachments = true)
	{
	}
}
