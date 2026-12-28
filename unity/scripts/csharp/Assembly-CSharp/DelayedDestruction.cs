using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003D2")]
public class DelayedDestruction : MonoBehaviour
{
	[Token(Token = "0x40016C8")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private float _destructionDelay;

	[Token(Token = "0x40016C9")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8379E4", Offset = "0x8379E4")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8379E4", Offset = "0x8379E4")]
	private Action m_OnObjectDestroyed;

	[Token(Token = "0x40016CA")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x837A20", Offset = "0x837A20")]
	private static Action _003C_003Ef__am_0024cache0;

	[Token(Token = "0x140000AC")]
	private event Action OnObjectDestroyed
	{
		[Token(Token = "0x600180A")]
		[Address(RVA = "0x95CEE8", Offset = "0x95CEE8", VA = "0x95CEE8")]
		add
		{
		}
		[Token(Token = "0x600180B")]
		[Address(RVA = "0x95CFD0", Offset = "0x95CFD0", VA = "0x95CFD0")]
		remove
		{
		}
	}

	[Token(Token = "0x6001809")]
	[Address(RVA = "0x95CE2C", Offset = "0x95CE2C", VA = "0x95CE2C")]
	public DelayedDestruction()
	{
	}

	[Token(Token = "0x600180C")]
	[Address(RVA = "0x95D0B8", Offset = "0x95D0B8", VA = "0x95D0B8")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x600180D")]
	[Address(RVA = "0x95D110", Offset = "0x95D110", VA = "0x95D110")]
	public void SetDestructionCallback(Action callback)
	{
	}

	[Token(Token = "0x600180E")]
	[Address(RVA = "0x95D118", Offset = "0x95D118", VA = "0x95D118")]
	private void DispatchAndDestroy()
	{
	}

	[Token(Token = "0x600180F")]
	[Address(RVA = "0x95D1CC", Offset = "0x95D1CC", VA = "0x95D1CC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x837A30", Offset = "0x837A30")]
	private static void _003COnObjectDestroyed_003Em__0()
	{
	}
}
