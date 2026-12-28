using Il2CppDummyDll;

namespace Unity.IO.Compression;

[Token(Token = "0x2000067")]
internal interface IFileFormatWriter
{
	[Token(Token = "0x60002A8")]
	byte[] GetHeader();

	[Token(Token = "0x60002A9")]
	void UpdateWithBytesRead(byte[] buffer, int offset, int bytesToCopy);

	[Token(Token = "0x60002AA")]
	byte[] GetFooter();
}
