using System;
using Il2CppDummyDll;

namespace UnityEngine.Purchasing;

[Token(Token = "0x2000013")]
internal class FakeMoolahExtensions : IMoolahExtension, IStoreExtension
{
	[Token(Token = "0x6000034")]
	[Address(RVA = "0x199DCD8", Offset = "0x199DCD8", VA = "0x199DCD8", Slot = "4")]
	public void RestoreTransactionID(Action<RestoreTransactionIDState> result)
	{
	}

	[Token(Token = "0x6000035")]
	[Address(RVA = "0x199DD34", Offset = "0x199DD34", VA = "0x199DD34")]
	public FakeMoolahExtensions()
	{
	}
}
