using System;
using System.Runtime.Serialization;
using Il2CppDummyDll;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization;

[Token(Token = "0x200092A")]
public class DefaultSerializationBinder : SerializationBinder
{
	[Token(Token = "0x200092B")]
	internal struct TypeNameKey
	{
		[Token(Token = "0x4002E11")]
		[FieldOffset(Offset = "0x0")]
		internal readonly string AssemblyName;

		[Token(Token = "0x4002E12")]
		[FieldOffset(Offset = "0x8")]
		internal readonly string TypeName;

		[Token(Token = "0x6003AA3")]
		[Address(RVA = "0xBA7A70", Offset = "0xBA7A70", VA = "0xBA7A70")]
		public TypeNameKey(string assemblyName, string typeName)
		{
		}

		[Token(Token = "0x6003AA4")]
		[Address(RVA = "0xBA7AD4", Offset = "0xBA7AD4", VA = "0xBA7AD4", Slot = "2")]
		public override int GetHashCode()
		{
			return default;
		}

		[Token(Token = "0x6003AA5")]
		[Address(RVA = "0xBA7C40", Offset = "0xBA7C40", VA = "0xBA7C40", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default;
		}

		[Token(Token = "0x6003AA6")]
		[Address(RVA = "0xBA7C48", Offset = "0xBA7C48", VA = "0xBA7C48")]
		public bool Equals(TypeNameKey other)
		{
			return default;
		}
	}

	[Token(Token = "0x4002E0E")]
	[FieldOffset(Offset = "0x0")]
	internal static readonly DefaultSerializationBinder Instance;

	[Token(Token = "0x4002E0F")]
	[FieldOffset(Offset = "0x10")]
	private readonly ThreadSafeStore<TypeNameKey, Type> _typeCache;

	[Token(Token = "0x4002E10")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x858C70", Offset = "0x858C70")]
	private static Func<TypeNameKey, Type> _003C_003Ef__mg_0024cache0;

	[Token(Token = "0x6003A9F")]
	[Address(RVA = "0xBA7458", Offset = "0xBA7458", VA = "0xBA7458")]
	public DefaultSerializationBinder()
	{
	}

	[Token(Token = "0x6003AA0")]
	[Address(RVA = "0xBA758C", Offset = "0xBA758C", VA = "0xBA758C")]
	private static Type GetTypeFromTypeNameKey(TypeNameKey typeNameKey)
	{
		return null;
	}

	[Token(Token = "0x6003AA1")]
	[Address(RVA = "0xBA78F8", Offset = "0xBA78F8", VA = "0xBA78F8", Slot = "4")]
	public override Type BindToType(string assemblyName, string typeName)
	{
		return null;
	}
}
