using System.Collections;
using Il2CppDummyDll;

namespace Bhvr;

[Token(Token = "0x20007B7")]
public interface IManagerAsyncLoad
{
	[Token(Token = "0x6002C4D")]
	IEnumerator LoadAsync();

	[Token(Token = "0x6002C4E")]
	void EditorLoad();
}
