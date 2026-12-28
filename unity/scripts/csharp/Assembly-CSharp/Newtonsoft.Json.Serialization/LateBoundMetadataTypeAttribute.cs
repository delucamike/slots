using System;
using System.Reflection;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Serialization;

[Token(Token = "0x2000944")]
internal class LateBoundMetadataTypeAttribute : IMetadataTypeAttribute
{
	[Token(Token = "0x4002E70")]
	[FieldOffset(Offset = "0x0")]
	private static PropertyInfo _metadataClassTypeProperty;

	[Token(Token = "0x4002E71")]
	[FieldOffset(Offset = "0x10")]
	private readonly object _attribute;

	[Token(Token = "0x17000780")]
	public Type MetadataClassType
	{
		[Token(Token = "0x6003BCB")]
		[Address(RVA = "0xBBC114", Offset = "0xBBC114", VA = "0xBBC114", Slot = "4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6003BCA")]
	[Address(RVA = "0xBBBDFC", Offset = "0xBBBDFC", VA = "0xBBBDFC")]
	public LateBoundMetadataTypeAttribute(object attribute)
	{
	}
}
