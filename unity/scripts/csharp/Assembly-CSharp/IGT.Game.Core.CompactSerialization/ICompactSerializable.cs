using System.IO;
using Il2CppDummyDll;

namespace IGT.Game.Core.CompactSerialization;

[Token(Token = "0x2000855")]
public interface ICompactSerializable
{
	[Token(Token = "0x60031AC")]
	void Serialize(Stream stream);

	[Token(Token = "0x60031AD")]
	void Deserialize(Stream stream);
}
