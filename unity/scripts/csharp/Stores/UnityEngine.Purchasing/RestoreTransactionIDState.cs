using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000017")]
public enum RestoreTransactionIDState
{
	[Token(Token = "0x400001B")]
	NoTransactionRestore,
	[Token(Token = "0x400001C")]
	RestoreSucceed,
	[Token(Token = "0x400001D")]
	RestoreFailed,
	[Token(Token = "0x400001E")]
	NotKnown
}
