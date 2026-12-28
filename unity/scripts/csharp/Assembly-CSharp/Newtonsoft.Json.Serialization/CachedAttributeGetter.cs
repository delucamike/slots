using System;
using System.Reflection;
using Il2CppDummyDll;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization;

[Token(Token = "0x2000925")]
internal static class CachedAttributeGetter<T> where T : Attribute
{
	[Token(Token = "0x4002DFC")]
	[FieldOffset(Offset = "0x0")]
	private static readonly ThreadSafeStore<ICustomAttributeProvider, T> TypeAttributeCache;

	[Token(Token = "0x4002DFD")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858AD8", Offset = "0x858AD8")]
	private static Func<ICustomAttributeProvider, T> _003C_003Ef__mg_0024cache0;

	[Token(Token = "0x6003A63")]
	public static T GetAttribute(ICustomAttributeProvider type)
	{
		return null;
	}
}
