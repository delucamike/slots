using System.Collections.Generic;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Token(Token = "0x2000882")]
[Attribute(Name = "XmlTypeAttribute", RVA = "0x851C1C", Offset = "0x851C1C")]
public class PaytableSection
{
	[Token(Token = "0x17000597")]
	[Attribute(Name = "XmlAttributeAttribute", RVA = "0x851D18", Offset = "0x851D18")]
	[field: Token(Token = "0x4002B65")]
	[field: FieldOffset(Offset = "0x10")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851C60", Offset = "0x851C60")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x851C60", Offset = "0x851C60")]
	public string name
	{
		[Token(Token = "0x6003318")]
		[Address(RVA = "0xCC0AAC", Offset = "0xCC0AAC", VA = "0xCC0AAC")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851CD8", Offset = "0x851CD8")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003319")]
		[Address(RVA = "0xCC52D4", Offset = "0xCC52D4", VA = "0xCC52D4")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851CE8", Offset = "0x851CE8")]
		set
		{
		}
	}

	[Token(Token = "0x17000598")]
	[field: Token(Token = "0x4002B66")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851C9C", Offset = "0x851C9C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x851C9C", Offset = "0x851C9C")]
	public List<UserData> UserData
	{
		[Token(Token = "0x600331A")]
		[Address(RVA = "0xCC52DC", Offset = "0xCC52DC", VA = "0xCC52DC")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851CF8", Offset = "0x851CF8")]
		get
		{
			return null;
		}
		[Token(Token = "0x600331B")]
		[Address(RVA = "0xCC52CC", Offset = "0xCC52CC", VA = "0xCC52CC")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x851D08", Offset = "0x851D08")]
		set
		{
		}
	}

	[Token(Token = "0x6003317")]
	[Address(RVA = "0xCC5258", Offset = "0xCC5258", VA = "0xCC5258")]
	public PaytableSection()
	{
	}

	[Token(Token = "0x600331C")]
	public TSchemaClass GetUserData<TSchemaClass>(string userDataName) where TSchemaClass : class
	{
		return null;
	}
}
