using System;
using System.Collections.Generic;
using System.Reflection;
using Il2CppDummyDll;

namespace FullSerializer.Internal;

[Token(Token = "0x2000048")]
public static class fsTypeCache
{
	[Token(Token = "0x4000080")]
	[FieldOffset(Offset = "0x0")]
	private static Dictionary<string, Type> _cachedTypes;

	[Token(Token = "0x4000081")]
	[FieldOffset(Offset = "0x8")]
	private static Dictionary<string, Assembly> _assembliesByName;

	[Token(Token = "0x4000082")]
	[FieldOffset(Offset = "0x10")]
	private static List<Assembly> _assembliesByIndex;

	[Token(Token = "0x4000083")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x817B88", Offset = "0x817B88")]
	private static AssemblyLoadEventHandler _003C_003Ef__mg_0024cache0;

	[Token(Token = "0x60001B5")]
	[Address(RVA = "0xD3BAEC", Offset = "0xD3BAEC", VA = "0xD3BAEC")]
	static fsTypeCache()
	{
	}

	[Token(Token = "0x60001B6")]
	[Address(RVA = "0xD3BE3C", Offset = "0xD3BE3C", VA = "0xD3BE3C")]
	private static void OnAssemblyLoaded(object sender, AssemblyLoadEventArgs args)
	{
	}

	[Token(Token = "0x60001B7")]
	[Address(RVA = "0xD3C04C", Offset = "0xD3C04C", VA = "0xD3C04C")]
	private static bool TryDirectTypeLookup(string assemblyName, string typeName, out Type type)
	{
		return default;
	}

	[Token(Token = "0x60001B8")]
	[Address(RVA = "0xD3C140", Offset = "0xD3C140", VA = "0xD3C140")]
	private static bool TryIndirectTypeLookup(string typeName, out Type type)
	{
		return default;
	}

	[Token(Token = "0x60001B9")]
	[Address(RVA = "0xD3C3D8", Offset = "0xD3C3D8", VA = "0xD3C3D8")]
	public static void Reset()
	{
	}

	[Token(Token = "0x60001BA")]
	[Address(RVA = "0xD2DFF8", Offset = "0xD2DFF8", VA = "0xD2DFF8")]
	public static Type GetType(string name)
	{
		return null;
	}

	[Token(Token = "0x60001BB")]
	[Address(RVA = "0xD3C464", Offset = "0xD3C464", VA = "0xD3C464")]
	public static Type GetType(string name, string assemblyHint)
	{
		return null;
	}
}
