using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace FullSerializer;

[Token(Token = "0x2000003")]
[AttributeAttribute(Name = "CreateAssetMenuAttribute", RVA = "0x8174C8", Offset = "0x8174C8")]
public class fsAotConfiguration : ScriptableObject
{
	[Token(Token = "0x2000004")]
	public enum AotState
	{
		[Token(Token = "0x4000005")]
		Default,
		[Token(Token = "0x4000006")]
		Enabled,
		[Token(Token = "0x4000007")]
		Disabled
	}

	[Serializable]
	[Token(Token = "0x2000005")]
	public struct Entry
	{
		[Token(Token = "0x4000008")]
		[FieldOffset(Offset = "0x0")]
		public AotState State;

		[Token(Token = "0x4000009")]
		[FieldOffset(Offset = "0x8")]
		public string FullTypeName;

		[Token(Token = "0x600000D")]
		[Address(RVA = "0xD1F9C4", Offset = "0xD1F9C4", VA = "0xD1F9C4")]
		public Entry(Type type)
		{
		}

		[Token(Token = "0x600000E")]
		[Address(RVA = "0xD1FA08", Offset = "0xD1FA08", VA = "0xD1FA08")]
		public Entry(Type type, AotState state)
		{
		}
	}

	[Token(Token = "0x4000002")]
	[FieldOffset(Offset = "0x18")]
	public List<Entry> aotTypes;

	[Token(Token = "0x4000003")]
	[FieldOffset(Offset = "0x20")]
	public string outputDirectory;

	[Token(Token = "0x600000A")]
	[Address(RVA = "0xD1F5CC", Offset = "0xD1F5CC", VA = "0xD1F5CC")]
	public fsAotConfiguration()
	{
	}

	[Token(Token = "0x600000B")]
	[Address(RVA = "0xD1F64C", Offset = "0xD1F64C", VA = "0xD1F64C")]
	public bool TryFindEntry(Type type, out Entry result)
	{
		return default;
	}

	[Token(Token = "0x600000C")]
	[Address(RVA = "0xD1F7E8", Offset = "0xD1F7E8", VA = "0xD1F7E8")]
	public void UpdateOrAddEntry(Entry entry)
	{
	}
}
