using System;
using System.Runtime.Serialization;
using Il2CppDummyDll;

namespace IGT.Game.Core.Logic.Evaluator.Schemas;

[Serializable]
[Token(Token = "0x2000873")]
public class PaytableLoadException : Exception
{
	[Token(Token = "0x4002B10")]
	private const string DefaultMessageFormat = "Could not load paytable file {0}.";

	[Token(Token = "0x4002B11")]
	private const string MessageFormatWithMessage = "Could not load paytable file {0}.\nMessage: {1}";

	[Token(Token = "0x6003278")]
	[Address(RVA = "0xCC5110", Offset = "0xCC5110", VA = "0xCC5110")]
	public PaytableLoadException(string paytableFile)
	{
	}

	[Token(Token = "0x6003279")]
	[Address(RVA = "0xCC258C", Offset = "0xCC258C", VA = "0xCC258C")]
	public PaytableLoadException(string paytableFile, string message)
	{
	}

	[Token(Token = "0x600327A")]
	[Address(RVA = "0xCC0194", Offset = "0xCC0194", VA = "0xCC0194")]
	public PaytableLoadException(string paytableFile, Exception innerException)
	{
	}

	[Token(Token = "0x600327B")]
	[Address(RVA = "0xCC51A4", Offset = "0xCC51A4", VA = "0xCC51A4")]
	public PaytableLoadException(string paytableFile, string message, Exception innerException)
	{
	}

	[Token(Token = "0x600327C")]
	[Address(RVA = "0xCC5250", Offset = "0xCC5250", VA = "0xCC5250")]
	protected PaytableLoadException(SerializationInfo serializationInfo, StreamingContext context)
	{
	}
}
