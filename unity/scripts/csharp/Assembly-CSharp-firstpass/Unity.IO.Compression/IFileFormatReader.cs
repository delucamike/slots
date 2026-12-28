using Il2CppDummyDll;

namespace Unity.IO.Compression;

[Token(Token = "0x2000068")]
internal interface IFileFormatReader
{
	[Token(Token = "0x60002AB")]
	bool ReadHeader(InputBuffer input);

	[Token(Token = "0x60002AC")]
	bool ReadFooter(InputBuffer input);

	[Token(Token = "0x60002AD")]
	void UpdateWithBytesRead(byte[] buffer, int offset, int bytesToCopy);

	[Token(Token = "0x60002AE")]
	void Validate();
}
