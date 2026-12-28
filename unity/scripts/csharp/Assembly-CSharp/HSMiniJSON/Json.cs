using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Il2CppDummyDll;

namespace HSMiniJSON;

[Token(Token = "0x2000849")]
public static class Json
{
	[Token(Token = "0x200084A")]
	private sealed class Parser : IDisposable
	{
		[Token(Token = "0x200084B")]
		private enum TOKEN
		{
			[Token(Token = "0x4002A57")]
			NONE,
			[Token(Token = "0x4002A58")]
			CURLY_OPEN,
			[Token(Token = "0x4002A59")]
			CURLY_CLOSE,
			[Token(Token = "0x4002A5A")]
			SQUARED_OPEN,
			[Token(Token = "0x4002A5B")]
			SQUARED_CLOSE,
			[Token(Token = "0x4002A5C")]
			COLON,
			[Token(Token = "0x4002A5D")]
			COMMA,
			[Token(Token = "0x4002A5E")]
			STRING,
			[Token(Token = "0x4002A5F")]
			NUMBER,
			[Token(Token = "0x4002A60")]
			TRUE,
			[Token(Token = "0x4002A61")]
			FALSE,
			[Token(Token = "0x4002A62")]
			NULL
		}

		[Token(Token = "0x4002A54")]
		private const string WORD_BREAK = "{}[],:\"";

		[Token(Token = "0x4002A55")]
		[FieldOffset(Offset = "0x10")]
		private StringReader json;

		[Token(Token = "0x1700053C")]
		private char PeekChar
		{
			[Token(Token = "0x600313B")]
			[Address(RVA = "0x9C5F14", Offset = "0x9C5F14", VA = "0x9C5F14")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x1700053D")]
		private char NextChar
		{
			[Token(Token = "0x600313C")]
			[Address(RVA = "0x9C5CE8", Offset = "0x9C5CE8", VA = "0x9C5CE8")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x1700053E")]
		private string NextWord
		{
			[Token(Token = "0x600313D")]
			[Address(RVA = "0x9C5D78", Offset = "0x9C5D78", VA = "0x9C5D78")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700053F")]
		private TOKEN NextToken
		{
			[Token(Token = "0x600313E")]
			[Address(RVA = "0x9C548C", Offset = "0x9C548C", VA = "0x9C548C")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x6003130")]
		[Address(RVA = "0x9C51BC", Offset = "0x9C51BC", VA = "0x9C51BC")]
		private Parser(string jsonString)
		{
		}

		[Token(Token = "0x6003131")]
		[Address(RVA = "0x9C5238", Offset = "0x9C5238", VA = "0x9C5238")]
		public static bool IsWordBreak(char c)
		{
			return default;
		}

		[Token(Token = "0x6003132")]
		[Address(RVA = "0x9C4FF8", Offset = "0x9C4FF8", VA = "0x9C4FF8")]
		public static object Parse(string jsonString)
		{
			return null;
		}

		[Token(Token = "0x6003133")]
		[Address(RVA = "0x9C530C", Offset = "0x9C530C", VA = "0x9C530C", Slot = "4")]
		public void Dispose()
		{
		}

		[Token(Token = "0x6003134")]
		[Address(RVA = "0x9C5344", Offset = "0x9C5344", VA = "0x9C5344")]
		private Dictionary<string, object> ParseObject()
		{
			return null;
		}

		[Token(Token = "0x6003135")]
		[Address(RVA = "0x9C5A08", Offset = "0x9C5A08", VA = "0x9C5A08")]
		private List<object> ParseArray()
		{
			return null;
		}

		[Token(Token = "0x6003136")]
		[Address(RVA = "0x9C52E4", Offset = "0x9C52E4", VA = "0x9C52E4")]
		private object ParseValue()
		{
			return null;
		}

		[Token(Token = "0x6003137")]
		[Address(RVA = "0x9C5B00", Offset = "0x9C5B00", VA = "0x9C5B00")]
		private object ParseByToken(TOKEN token)
		{
			return null;
		}

		[Token(Token = "0x6003138")]
		[Address(RVA = "0x9C5700", Offset = "0x9C5700", VA = "0x9C5700")]
		private string ParseString()
		{
			return null;
		}

		[Token(Token = "0x6003139")]
		[Address(RVA = "0x9C5C1C", Offset = "0x9C5C1C", VA = "0x9C5C1C")]
		private object ParseNumber()
		{
			return null;
		}

		[Token(Token = "0x600313A")]
		[Address(RVA = "0x9C5E4C", Offset = "0x9C5E4C", VA = "0x9C5E4C")]
		private void EatWhitespace()
		{
		}
	}

	[Token(Token = "0x200084C")]
	private sealed class Serializer
	{
		[Token(Token = "0x4002A63")]
		[FieldOffset(Offset = "0x10")]
		private StringBuilder builder;

		[Token(Token = "0x600313F")]
		[Address(RVA = "0x9C5FA4", Offset = "0x9C5FA4", VA = "0x9C5FA4")]
		private Serializer()
		{
		}

		[Token(Token = "0x6003140")]
		[Address(RVA = "0x9C5124", Offset = "0x9C5124", VA = "0x9C5124")]
		public static string Serialize(object obj)
		{
			return null;
		}

		[Token(Token = "0x6003141")]
		[Address(RVA = "0x9C6010", Offset = "0x9C6010", VA = "0x9C6010")]
		private void SerializeValue(object value)
		{
		}

		[Token(Token = "0x6003142")]
		[Address(RVA = "0x9C6784", Offset = "0x9C6784", VA = "0x9C6784")]
		private void SerializeObject(IDictionary obj)
		{
		}

		[Token(Token = "0x6003143")]
		[Address(RVA = "0x9C64B4", Offset = "0x9C64B4", VA = "0x9C64B4")]
		private void SerializeArray(IList anArray)
		{
		}

		[Token(Token = "0x6003144")]
		[Address(RVA = "0x9C61C8", Offset = "0x9C61C8", VA = "0x9C61C8")]
		private void SerializeString(string str)
		{
		}

		[Token(Token = "0x6003145")]
		[Address(RVA = "0x9C6B84", Offset = "0x9C6B84", VA = "0x9C6B84")]
		private void SerializeOther(object value)
		{
		}
	}

	[Token(Token = "0x600312E")]
	[Address(RVA = "0x9B614C", Offset = "0x9B614C", VA = "0x9B614C")]
	public static object Deserialize(string json)
	{
		return null;
	}

	[Token(Token = "0x600312F")]
	[Address(RVA = "0x9B37A8", Offset = "0x9B37A8", VA = "0x9B37A8")]
	public static string Serialize(object obj)
	{
		return null;
	}
}
