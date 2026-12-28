using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003D1")]
public class DelayedDeactivation : MonoBehaviour
{
	[Token(Token = "0x40016C5")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private float _deactivationDelay;

	[Token(Token = "0x40016C6")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x837978", Offset = "0x837978")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x837978", Offset = "0x837978")]
	private Action m_OnObjectDeactivated;

	[Token(Token = "0x40016C7")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8379B4", Offset = "0x8379B4")]
	private static Action _003C_003Ef__am_0024cache0;

	[Token(Token = "0x140000AB")]
	private event Action OnObjectDeactivated
	{
		[Token(Token = "0x6001803")]
		[Address(RVA = "0x95CB60", Offset = "0x95CB60", VA = "0x95CB60")]
		add
		{
		}
		[Token(Token = "0x6001804")]
		[Address(RVA = "0x95CC48", Offset = "0x95CC48", VA = "0x95CC48")]
		remove
		{
		}
	}

	[Token(Token = "0x6001802")]
	[Address(RVA = "0x95CAA4", Offset = "0x95CAA4", VA = "0x95CAA4")]
	public DelayedDeactivation()
	{
	}

	[Token(Token = "0x6001805")]
	[Address(RVA = "0x95CD30", Offset = "0x95CD30", VA = "0x95CD30")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6001806")]
	[Address(RVA = "0x95CD88", Offset = "0x95CD88", VA = "0x95CD88")]
	public void SetDeactivationCallback(Action callback)
	{
	}

	[Token(Token = "0x6001807")]
	[Address(RVA = "0x95CD90", Offset = "0x95CD90", VA = "0x95CD90")]
	private void DispatchAndDeactivate()
	{
	}

	[Token(Token = "0x6001808")]
	[Address(RVA = "0x95CE28", Offset = "0x95CE28", VA = "0x95CE28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8379C4", Offset = "0x8379C4")]
	private static void _003COnObjectDeactivated_003Em__0()
	{
	}
}
