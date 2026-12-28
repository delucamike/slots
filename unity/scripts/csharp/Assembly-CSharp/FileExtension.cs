using System.Collections.Generic;
using System.IO;
using Il2CppDummyDll;

[Token(Token = "0x2000639")]
public static class FileExtension
{
	[Token(Token = "0x60023D7")]
	[Address(RVA = "0xA11E00", Offset = "0xA11E00", VA = "0xA11E00")]
	public static string GetCurrentPath()
	{
		return null;
	}

	[Token(Token = "0x60023D8")]
	[Address(RVA = "0xA11EA8", Offset = "0xA11EA8", VA = "0xA11EA8")]
	public static string GetFullPathFromCurrent(string relativePath)
	{
		return null;
	}

	[Token(Token = "0x60023D9")]
	[Address(RVA = "0xA11F24", Offset = "0xA11F24", VA = "0xA11F24")]
	public static string GetFullPathFromRoot(string relativePath)
	{
		return null;
	}

	[Token(Token = "0x60023DA")]
	[Address(RVA = "0xA11FA8", Offset = "0xA11FA8", VA = "0xA11FA8")]
	public static void MakeFileWritable(string filePath)
	{
	}

	[Token(Token = "0x60023DB")]
	[Address(RVA = "0xA12068", Offset = "0xA12068", VA = "0xA12068")]
	public static void WriteGeneratedFileHeader(this StreamWriter file, string refSourceName)
	{
	}

	[Token(Token = "0x60023DC")]
	[Address(RVA = "0xA12268", Offset = "0xA12268", VA = "0xA12268")]
	public static void GenerateEnum(this StreamWriter file, StringValueCollection col, string enumName, string headerElementName = "", int headerElementValue = 0)
	{
	}

	[Token(Token = "0x60023DD")]
	[Address(RVA = "0xA13494", Offset = "0xA13494", VA = "0xA13494")]
	public static void GenerateEnum(this StreamWriter file, List<string> strList, string enumName, string headerElementName = "", int headerElementValue = 0)
	{
	}

	[Token(Token = "0x60023DE")]
	[Address(RVA = "0xA12604", Offset = "0xA12604", VA = "0xA12604")]
	public static void GenerateEnumHeader(this StreamWriter file, string enumName, string headerElementName = "", int headerElementValue = 0)
	{
	}

	[Token(Token = "0x60023DF")]
	[Address(RVA = "0xA12AF8", Offset = "0xA12AF8", VA = "0xA12AF8")]
	public static void GenerateEnumElement(this StreamWriter file, string enumName, string element)
	{
	}

	[Token(Token = "0x60023E0")]
	[Address(RVA = "0xA13818", Offset = "0xA13818", VA = "0xA13818")]
	public static void GenerateEnumElement(this StreamWriter file, string enumName, string element, string elementEnumValue)
	{
	}

	[Token(Token = "0x60023E1")]
	[Address(RVA = "0xA12EB0", Offset = "0xA12EB0", VA = "0xA12EB0")]
	public static void GenerateEnumCount(this StreamWriter file, string enumName)
	{
	}

	[Token(Token = "0x60023E2")]
	[Address(RVA = "0xA13164", Offset = "0xA13164", VA = "0xA13164")]
	public static void GenerateEnumFooter(this StreamWriter file, string enumName)
	{
	}
}
