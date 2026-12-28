using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20000DB")]
public class NewFeaturesConfiguration : ScriptableObject
{
	[Token(Token = "0x20000DC")]
	public enum Category
	{
		[Token(Token = "0x4000450")]
		Slots,
		[Token(Token = "0x4000451")]
		Worlds
	}

	[Serializable]
	[Token(Token = "0x20000DD")]
	public class CategoryNewFeatures
	{
		[Token(Token = "0x4000452")]
		[FieldOffset(Offset = "0x10")]
		public Category Category;

		[Token(Token = "0x4000453")]
		[FieldOffset(Offset = "0x18")]
		public List<string> Ids;

		[Token(Token = "0x6000540")]
		[Address(RVA = "0xAE6490", Offset = "0xAE6490", VA = "0xAE6490")]
		public CategoryNewFeatures()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000DE")]
	public class VersionNewFeatures
	{
		[Token(Token = "0x4000454")]
		[FieldOffset(Offset = "0x10")]
		public string Version;

		[Token(Token = "0x4000455")]
		[FieldOffset(Offset = "0x18")]
		public List<CategoryNewFeatures> Features;

		[Token(Token = "0x6000541")]
		[Address(RVA = "0xAE6500", Offset = "0xAE6500", VA = "0xAE6500")]
		public VersionNewFeatures()
		{
		}
	}

	[Token(Token = "0x400044D")]
	[FieldOffset(Offset = "0x18")]
	public List<VersionNewFeatures> NewFeatures;

	[Token(Token = "0x400044E")]
	[FieldOffset(Offset = "0x0")]
	private static NewFeaturesConfiguration _instance;

	[Token(Token = "0x17000089")]
	public static NewFeaturesConfiguration Instance
	{
		[Token(Token = "0x600053E")]
		[Address(RVA = "0xAE63EC", Offset = "0xAE63EC", VA = "0xAE63EC")]
		get
		{
			return null;
		}
		[Token(Token = "0x600053F")]
		[Address(RVA = "0xAE643C", Offset = "0xAE643C", VA = "0xAE643C")]
		set
		{
		}
	}

	[Token(Token = "0x600053D")]
	[Address(RVA = "0xAE63E4", Offset = "0xAE63E4", VA = "0xAE63E4")]
	public NewFeaturesConfiguration()
	{
	}
}
