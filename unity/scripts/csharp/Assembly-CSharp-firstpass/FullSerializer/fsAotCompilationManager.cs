using System;
using System.Collections.Generic;
using FullSerializer.Internal;
using Il2CppDummyDll;

namespace FullSerializer;

[Token(Token = "0x2000002")]
public class fsAotCompilationManager
{
	[Token(Token = "0x4000001")]
	[FieldOffset(Offset = "0x0")]
	public static HashSet<Type> AotCandidateTypes;

	[Token(Token = "0x6000001")]
	[Address(RVA = "0xD1C81C", Offset = "0xD1C81C", VA = "0xD1C81C")]
	public fsAotCompilationManager()
	{
	}

	[Token(Token = "0x6000002")]
	[Address(RVA = "0xD1C824", Offset = "0xD1C824", VA = "0xD1C824")]
	private static bool HasMember(fsAotVersionInfo versionInfo, fsAotVersionInfo.Member member)
	{
		return default;
	}

	[Token(Token = "0x6000003")]
	[Address(RVA = "0xD1CA18", Offset = "0xD1CA18", VA = "0xD1CA18")]
	public static bool IsAotModelUpToDate(fsMetaType currentModel, fsIAotConverter aotModel)
	{
		return default;
	}

	[Token(Token = "0x6000004")]
	[Address(RVA = "0xD1CDD4", Offset = "0xD1CDD4", VA = "0xD1CDD4")]
	public static string RunAotCompilationForType(fsConfig config, Type type)
	{
		return null;
	}

	[Token(Token = "0x6000005")]
	[Address(RVA = "0xD1E89C", Offset = "0xD1E89C", VA = "0xD1E89C")]
	private static string EmitVersionInfo(string prefix, Type type, fsMetaProperty[] members, bool isConstructorPublic)
	{
		return null;
	}

	[Token(Token = "0x6000006")]
	[Address(RVA = "0xD1F358", Offset = "0xD1F358", VA = "0xD1F358")]
	private static string GetConverterString(fsMetaProperty member)
	{
		return null;
	}

	[Token(Token = "0x6000007")]
	[Address(RVA = "0xD1F408", Offset = "0xD1F408", VA = "0xD1F408")]
	public static string GetQualifiedConverterNameForType(Type type)
	{
		return null;
	}

	[Token(Token = "0x6000008")]
	[Address(RVA = "0xD1D3F0", Offset = "0xD1D3F0", VA = "0xD1D3F0")]
	private static string GenerateDirectConverterForTypeInCSharp(Type type, fsMetaProperty[] members, bool isConstructorPublic)
	{
		return null;
	}
}
