using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace FullSerializer.Internal;

[Token(Token = "0x2000043")]
public static class fsVersionManager
{
	[Token(Token = "0x4000071")]
	[FieldOffset(Offset = "0x0")]
	private static readonly Dictionary<Type, fsOption<fsVersionedType>> _cache;

	[Token(Token = "0x600018A")]
	[Address(RVA = "0xD2D460", Offset = "0xD2D460", VA = "0xD2D460")]
	public static fsResult GetVersionImportPath(string currentVersion, fsVersionedType targetVersion, out List<fsVersionedType> path)
	{
		return default;
	}

	[Token(Token = "0x600018B")]
	[Address(RVA = "0xD3CE70", Offset = "0xD3CE70", VA = "0xD3CE70")]
	private static bool GetVersionImportPathRecursive(List<fsVersionedType> path, string currentVersion, fsVersionedType current)
	{
		return default;
	}

	[Token(Token = "0x600018C")]
	[Address(RVA = "0xD2C564", Offset = "0xD2C564", VA = "0xD2C564")]
	public static fsOption<fsVersionedType> GetVersionedType(Type type)
	{
		return default;
	}

	[Token(Token = "0x600018D")]
	[Address(RVA = "0xD3D278", Offset = "0xD3D278", VA = "0xD3D278")]
	private static void VerifyConstructors(fsVersionedType type)
	{
	}

	[Token(Token = "0x600018E")]
	[Address(RVA = "0xD3CFE8", Offset = "0xD3CFE8", VA = "0xD3CFE8")]
	private static void VerifyUniqueVersionStrings(fsVersionedType type)
	{
	}
}
