using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000002")]
internal delegate void UnityNativePurchasingCallback([In] string subject, [In] string payload, [In] string receipt, [In] string transactionId);
