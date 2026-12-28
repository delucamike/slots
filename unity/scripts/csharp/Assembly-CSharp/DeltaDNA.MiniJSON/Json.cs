using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Il2CppDummyDll;

namespace DeltaDNA.MiniJSON;

[Token(Token = "0x2000819")]
public static class Json
{
	[Token(Token = "0x200081A")]
	private sealed class Parser : IDisposable
	{
		[Token(Token = "0x200081B")]
		private enum TOKEN
		{
			[Token(Token = "0x4002995")]
			NONE,
			[Token(Token = "0x4002996")]
			CURLY_OPEN,
			[Token(Token = "0x4002997")]
			CURLY_CLOSE,
			[Token(Token = "0x4002998")]
			SQUARED_OPEN,
			[Token(Token = "0x4002999")]
			SQUARED_CLOSE,
			[Token(Token = "0x400299A")]
			COLON,
			[Token(Token = "0x400299B")]
			COMMA,
			[Token(Token = "0x400299C")]
			STRING,
			[Token(Token = "0x400299D")]
			NUMBER,
			[Token(Token = "0x400299E")]
			TRUE,
			[Token(Token = "0x400299F")]
			FALSE,
			[Token(Token = "0x40029A0")]
			NULL
		}

		[Token(Token = "0x4002992")]
		private const string WORD_BREAK = "{}[],:\"";

		[Token(Token = "0x4002993")]
		[FieldOffset(Offset = "0x10")]
		private StringReader json;

		[Token(Token = "0x1700051C")]
		private char PeekChar
		{
			[Token(Token = "0x6002FBA")]
			[Address(RVA = "0xC94714", Offset = "0xC94714", VA = "0xC94714")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x1700051D")]
		private char NextChar
		{
			[Token(Token = "0x6002FBB")]
			[Address(RVA = "0xC944E8", Offset = "0xC944E8", VA = "0xC944E8")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x1700051E")]
		private string NextWord
		{
			[Token(Token = "0x6002FBC")]
			[Address(RVA = "0xC94578", Offset = "0xC94578", VA = "0xC94578")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700051F")]
		private TOKEN NextToken
		{
			[Token(Token = "0x6002FBD")]
			[Address(RVA = "0xC93BE4", Offset = "0xC93BE4", VA = "0xC93BE4")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x6002FAF")]
		[Address(RVA = "0xC93914", Offset = "0xC93914", VA = "0xC93914")]
		private Parser(string jsonString)
		{
		}

		[Token(Token = "0x6002FB0")]
		[Address(RVA = "0xC93990", Offset = "0xC93990", VA = "0xC93990")]
		public static bool IsWordBreak(char c)
		{
			return default;
		}

		[Token(Token = "0x6002FB1")]
		[Address(RVA = "0xC93750", Offset = "0xC93750", VA = "0xC93750")]
		public static object Parse(string jsonString)
		{
			return null;
		}

		[Token(Token = "0x6002FB2")]
		[Address(RVA = "0xC93A64", Offset = "0xC93A64", VA = "0xC93A64", Slot = "4")]
		public void Dispose()
		{
		}

		[Token(Token = "0x6002FB3")]
		[Address(RVA = "0xC93A9C", Offset = "0xC93A9C", VA = "0xC93A9C")]
		private Dictionary<string, object> ParseObject()
		{
			return null;
		}

		[Token(Token = "0x6002FB4")]
		[Address(RVA = "0xC94160", Offset = "0xC94160", VA = "0xC94160")]
		private List<object> ParseArray()
		{
			return null;
		}

		[Token(Token = "0x6002FB5")]
		[Address(RVA = "0xC93A3C", Offset = "0xC93A3C", VA = "0xC93A3C")]
		private object ParseValue()
		{
			return null;
		}

		[Token(Token = "0x6002FB6")]
		[Address(RVA = "0xC94258", Offset = "0xC94258", VA = "0xC94258")]
		private object ParseByToken(TOKEN token)
		{
			return null;
		}

		[Token(Token = "0x6002FB7")]
		[Address(RVA = "0xC93E58", Offset = "0xC93E58", VA = "0xC93E58")]
		private string ParseString()
		{
			return null;
		}

		[Token(Token = "0x6002FB8")]
		[Address(RVA = "0xC94374", Offset = "0xC94374", VA = "0xC94374")]
		private object ParseNumber()
		{
			return null;
		}

		[Token(Token = "0x6002FB9")]
		[Address(RVA = "0xC9464C", Offset = "0xC9464C", VA = "0xC9464C")]
		private void EatWhitespace()
		{
		}
	}

	[Token(Token = "0x200081C")]
	private sealed class Serializer
	{
		[Token(Token = "0x40029A1")]
		[FieldOffset(Offset = "0x10")]
		private StringBuilder builder;

		[Token(Token = "0x6002FBE")]
		[Address(RVA = "0xC947A4", Offset = "0xC947A4", VA = "0xC947A4")]
		private Serializer()
		{
		}

		[Token(Token = "0x6002FBF")]
		[Address(RVA = "0xC9387C", Offset = "0xC9387C", VA = "0xC9387C")]
		public static string Serialize(object obj)
		{
			return null;
		}

		[Token(Token = "0x6002FC0")]
		[Address(RVA = "0xC94810", Offset = "0xC94810", VA = "0xC94810")]
		private void SerializeValue(object value)
		{
		}

		[Token(Token = "0x6002FC1")]
		[Address(RVA = "0xC94E80", Offset = "0xC94E80", VA = "0xC94E80")]
		private void SerializeObject(IDictionary obj)
		{
		}

		[Token(Token = "0x6002FC2")]
		[Address(RVA = "0xC94CB4", Offset = "0xC94CB4", VA = "0xC94CB4")]
		private void SerializeArray(IList anArray)
		{
		}

		[Token(Token = "0x6002FC3")]
		[Address(RVA = "0xC949C8", Offset = "0xC949C8", VA = "0xC949C8")]
		private void SerializeString(string str)
		{
		}

		[Token(Token = "0x6002FC4")]
		[Address(RVA = "0xC95280", Offset = "0xC95280", VA = "0xC95280")]
		private void SerializeOther(object value)
		{
		}
	}

	[Token(Token = "0x6002FAD")]
	[Address(RVA = "0xC7EABC", Offset = "0xC7EABC", VA = "0xC7EABC")]
	public static object Deserialize(string json)
	{
		return null;
	}

	[Token(Token = "0x6002FAE")]
	[Address(RVA = "0xC80254", Offset = "0xC80254", VA = "0xC80254")]
	public static string Serialize(object obj)
	{
		return null;
	}
}
