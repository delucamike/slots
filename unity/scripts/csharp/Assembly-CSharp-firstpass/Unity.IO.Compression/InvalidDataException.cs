using System;
using System.Runtime.Serialization;
using Il2CppDummyDll;

namespace Unity.IO.Compression;

[Serializable]
[Token(Token = "0x2000074")]
public sealed class InvalidDataException : SystemException
{
	[Token(Token = "0x60002F5")]
	[Address(RVA = "0x19C2188", Offset = "0x19C2188", VA = "0x19C2188")]
	public InvalidDataException()
	{
	}

	[Token(Token = "0x60002F6")]
	[Address(RVA = "0x19BEA98", Offset = "0x19BEA98", VA = "0x19BEA98")]
	public InvalidDataException(string message)
	{
	}

	[Token(Token = "0x60002F7")]
	[Address(RVA = "0x19C24D8", Offset = "0x19C24D8", VA = "0x19C24D8")]
	public InvalidDataException(string message, Exception innerException)
	{
	}

	[Token(Token = "0x60002F8")]
	[Address(RVA = "0x19C24E0", Offset = "0x19C24E0", VA = "0x19C24E0")]
	internal InvalidDataException(SerializationInfo info, StreamingContext context)
	{
	}
}
