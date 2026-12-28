using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Il2CppDummyDll;

namespace MirrorsMiniJSON;

[Token(Token = "0x200072E")]
public static class Json
{
	[Token(Token = "0x200072F")]
	private sealed class Parser : IDisposable
	{
		[Token(Token = "0x2000730")]
		private enum TOKEN
		{
			[Token(Token = "0x40025FC")]
			NONE,
			[Token(Token = "0x40025FD")]
			CURLY_OPEN,
			[Token(Token = "0x40025FE")]
			CURLY_CLOSE,
			[Token(Token = "0x40025FF")]
			SQUARED_OPEN,
			[Token(Token = "0x4002600")]
			SQUARED_CLOSE,
			[Token(Token = "0x4002601")]
			COLON,
			[Token(Token = "0x4002602")]
			COMMA,
			[Token(Token = "0x4002603")]
			STRING,
			[Token(Token = "0x4002604")]
			NUMBER,
			[Token(Token = "0x4002605")]
			TRUE,
			[Token(Token = "0x4002606")]
			FALSE,
			[Token(Token = "0x4002607")]
			NULL
		}

		[Token(Token = "0x40025F8")]
		private const string WHITE_SPACE = " \t\n\r";

		[Token(Token = "0x40025F9")]
		private const string WORD_BREAK = " \t\n\r{}[],:\"";

		[Token(Token = "0x40025FA")]
		[FieldOffset(Offset = "0x10")]
		private StringReader json;

		[Token(Token = "0x170003C9")]
		private char PeekChar
		{
			[Token(Token = "0x6002840")]
			[Address(RVA = "0xAA6664", Offset = "0xAA6664", VA = "0xAA6664")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x170003CA")]
		private char NextChar
		{
			[Token(Token = "0x6002841")]
			[Address(RVA = "0xAA6414", Offset = "0xAA6414", VA = "0xAA6414")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x170003CB")]
		private string NextWord
		{
			[Token(Token = "0x6002842")]
			[Address(RVA = "0xAA64A4", Offset = "0xAA64A4", VA = "0xAA64A4")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170003CC")]
		private TOKEN NextToken
		{
			[Token(Token = "0x6002843")]
			[Address(RVA = "0xAA5BD4", Offset = "0xAA5BD4", VA = "0xAA5BD4")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x6002836")]
		[Address(RVA = "0xAA59B0", Offset = "0xAA59B0", VA = "0xAA59B0")]
		private Parser(string jsonString)
		{
		}

		[Token(Token = "0x6002837")]
		[Address(RVA = "0xAA57E8", Offset = "0xAA57E8", VA = "0xAA57E8")]
		public static object Parse(string jsonString)
		{
			return null;
		}

		[Token(Token = "0x6002838")]
		[Address(RVA = "0xAA5A54", Offset = "0xAA5A54", VA = "0xAA5A54", Slot = "4")]
		public void Dispose()
		{
		}

		[Token(Token = "0x6002839")]
		[Address(RVA = "0xAA5A8C", Offset = "0xAA5A8C", VA = "0xAA5A8C")]
		private Dictionary<string, object> ParseObject()
		{
			return null;
		}

		[Token(Token = "0x600283A")]
		[Address(RVA = "0xAA6134", Offset = "0xAA6134", VA = "0xAA6134")]
		private List<object> ParseArray()
		{
			return null;
		}

		[Token(Token = "0x600283B")]
		[Address(RVA = "0xAA5A2C", Offset = "0xAA5A2C", VA = "0xAA5A2C")]
		private object ParseValue()
		{
			return null;
		}

		[Token(Token = "0x600283C")]
		[Address(RVA = "0xAA622C", Offset = "0xAA622C", VA = "0xAA622C")]
		private object ParseByToken(TOKEN token)
		{
			return null;
		}

		[Token(Token = "0x600283D")]
		[Address(RVA = "0xAA5E48", Offset = "0xAA5E48", VA = "0xAA5E48")]
		private string ParseString()
		{
			return null;
		}

		[Token(Token = "0x600283E")]
		[Address(RVA = "0xAA6348", Offset = "0xAA6348", VA = "0xAA6348")]
		private object ParseNumber()
		{
			return null;
		}

		[Token(Token = "0x600283F")]
		[Address(RVA = "0xAA65A0", Offset = "0xAA65A0", VA = "0xAA65A0")]
		private void EatWhitespace()
		{
		}
	}

	[Token(Token = "0x2000731")]
	private sealed class Serializer
	{
		[Token(Token = "0x4002608")]
		[FieldOffset(Offset = "0x10")]
		private StringBuilder builder;

		[Token(Token = "0x6002844")]
		[Address(RVA = "0xAA66F4", Offset = "0xAA66F4", VA = "0xAA66F4")]
		private Serializer()
		{
		}

		[Token(Token = "0x6002845")]
		[Address(RVA = "0xAA5918", Offset = "0xAA5918", VA = "0xAA5918")]
		public static string Serialize(object obj)
		{
			return null;
		}

		[Token(Token = "0x6002846")]
		[Address(RVA = "0xAA6760", Offset = "0xAA6760", VA = "0xAA6760")]
		private void SerializeValue(object value)
		{
		}

		[Token(Token = "0x6002847")]
		[Address(RVA = "0xAA6F28", Offset = "0xAA6F28", VA = "0xAA6F28")]
		private void SerializeObject(IDictionary obj)
		{
		}

		[Token(Token = "0x6002848")]
		[Address(RVA = "0xAA6C58", Offset = "0xAA6C58", VA = "0xAA6C58")]
		private void SerializeArray(IList anArray)
		{
		}

		[Token(Token = "0x6002849")]
		[Address(RVA = "0xAA6908", Offset = "0xAA6908", VA = "0xAA6908")]
		private void SerializeString(string str)
		{
		}

		[Token(Token = "0x600284A")]
		[Address(RVA = "0xAA7328", Offset = "0xAA7328", VA = "0xAA7328")]
		private void SerializeOther(object value)
		{
		}
	}

	[Token(Token = "0x6002834")]
	[Address(RVA = "0xAA57D8", Offset = "0xAA57D8", VA = "0xAA57D8")]
	public static object Deserialize(string json)
	{
		return null;
	}

	[Token(Token = "0x6002835")]
	[Address(RVA = "0xAA5914", Offset = "0xAA5914", VA = "0xAA5914")]
	public static string Serialize(object obj)
	{
		return null;
	}
}
