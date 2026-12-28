using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000A22")]
public abstract class AkTriggerBase : MonoBehaviour
{
	[Token(Token = "0x2000A23")]
	public delegate void Trigger(GameObject in_gameObject);

	[Token(Token = "0x400333F")]
	[FieldOffset(Offset = "0x18")]
	public Trigger triggerDelegate;

	[Token(Token = "0x600480F")]
	[Address(RVA = "0x18C7A6C", Offset = "0x18C7A6C", VA = "0x18C7A6C")]
	protected AkTriggerBase()
	{
	}

	[Token(Token = "0x6004810")]
	[Address(RVA = "0x18C7A74", Offset = "0x18C7A74", VA = "0x18C7A74")]
	public static Dictionary<uint, string> GetAllDerivedTypes()
	{
		return null;
	}
}
