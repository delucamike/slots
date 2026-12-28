using System.Collections.Generic;
using Il2CppDummyDll;

namespace Newtonsoft.Json.Linq;

[Token(Token = "0x20008F9")]
internal class JPath
{
	[Token(Token = "0x4002D2C")]
	[FieldOffset(Offset = "0x10")]
	private readonly string _expression;

	[Token(Token = "0x4002D2E")]
	[FieldOffset(Offset = "0x20")]
	private int _currentIndex;

	[Token(Token = "0x170006CE")]
	[field: Token(Token = "0x4002D2D")]
	[field: FieldOffset(Offset = "0x18")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x856B78", Offset = "0x856B78")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x856B78", Offset = "0x856B78")]
	public List<object> Parts
	{
		[Token(Token = "0x6003851")]
		[Address(RVA = "0xDEAC98", Offset = "0xDEAC98", VA = "0xDEAC98")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x856BB4", Offset = "0x856BB4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6003852")]
		[Address(RVA = "0xDEA950", Offset = "0xDEA950", VA = "0xDEA950")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x856BC4", Offset = "0x856BC4")]
		private set
		{
		}
	}

	[Token(Token = "0x6003850")]
	[Address(RVA = "0xDEA8AC", Offset = "0xDEA8AC", VA = "0xDEA8AC")]
	public JPath(string expression)
	{
	}

	[Token(Token = "0x6003853")]
	[Address(RVA = "0xDEA958", Offset = "0xDEA958", VA = "0xDEA958")]
	private void ParseMain()
	{
	}

	[Token(Token = "0x6003854")]
	[Address(RVA = "0xDEACA0", Offset = "0xDEACA0", VA = "0xDEACA0")]
	private void ParseIndexer(char indexerOpenChar)
	{
	}

	[Token(Token = "0x6003855")]
	[Address(RVA = "0xDEAFB8", Offset = "0xDEAFB8", VA = "0xDEAFB8")]
	internal JToken Evaluate(JToken root, bool errorWhenNoMatch)
	{
		return null;
	}
}
