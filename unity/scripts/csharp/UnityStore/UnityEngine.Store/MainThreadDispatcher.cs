using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace UnityEngine.Store;

[Token(Token = "0x2000002")]
[HideInInspector]
internal class MainThreadDispatcher : MonoBehaviour
{
	[Token(Token = "0x4000001")]
	[FieldOffset(Offset = "0x0")]
	public static readonly string OBJECT_NAME;

	[Token(Token = "0x4000002")]
	[FieldOffset(Offset = "0x8")]
	private static List<Action> s_Callbacks;

	[Token(Token = "0x4000003")]
	[FieldOffset(Offset = "0x10")]
	private static bool s_CallbacksPending;

	[Token(Token = "0x6000001")]
	[Address(RVA = "0x17E70AC", Offset = "0x17E70AC", VA = "0x17E70AC")]
	public MainThreadDispatcher()
	{
	}

	[Token(Token = "0x6000002")]
	[Address(RVA = "0x17E6710", Offset = "0x17E6710", VA = "0x17E6710")]
	public static void RunOnMainThread(Action runnable)
	{
	}

	[Token(Token = "0x6000003")]
	[Address(RVA = "0x17E70B4", Offset = "0x17E70B4", VA = "0x17E70B4")]
	private void Start()
	{
	}

	[Token(Token = "0x6000004")]
	[Address(RVA = "0x17E7134", Offset = "0x17E7134", VA = "0x17E7134")]
	private void Update()
	{
	}
}
