using System;
using Il2CppDummyDll;

namespace FullSerializer;

[Token(Token = "0x200002E")]
public interface fsISerializationCallbacks
{
	[Token(Token = "0x60000E1")]
	void OnBeforeSerialize(Type storageType);

	[Token(Token = "0x60000E2")]
	void OnAfterSerialize(Type storageType, ref fsData data);

	[Token(Token = "0x60000E3")]
	void OnBeforeDeserialize(Type storageType, ref fsData data);

	[Token(Token = "0x60000E4")]
	void OnAfterDeserialize(Type storageType);
}
