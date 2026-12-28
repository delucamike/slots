using System;
using Il2CppDummyDll;

namespace Unity.IO.Compression;

[Token(Token = "0x2000070")]
internal interface IDeflater : IDisposable
{
	[Token(Token = "0x60002D8")]
	bool NeedsInput();

	[Token(Token = "0x60002D9")]
	void SetInput(byte[] inputBuffer, int startIndex, int count);

	[Token(Token = "0x60002DA")]
	int GetDeflateOutput(byte[] outputBuffer);

	[Token(Token = "0x60002DB")]
	bool Finish(byte[] outputBuffer, out int bytesRead);
}
