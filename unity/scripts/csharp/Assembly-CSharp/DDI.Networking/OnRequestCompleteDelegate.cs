using Il2CppDummyDll;

namespace DDI.Networking;

[Token(Token = "0x20007DF")]
public delegate void OnRequestCompleteDelegate(HttpHelperResponse response);
[Token(Token = "0x20007E0")]
public delegate void OnRequestCompleteDelegate<T>(HttpHelperResponse<T> response);
