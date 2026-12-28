using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004E5")]
public class ActivationStateNotifier : MonoBehaviour
{
	[Token(Token = "0x4001DDB")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x841CBC", Offset = "0x841CBC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x841CBC", Offset = "0x841CBC")]
	private Action m_OnEnabled;

	[Token(Token = "0x4001DDC")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x841CF8", Offset = "0x841CF8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x841CF8", Offset = "0x841CF8")]
	private Action m_OnDisabled;

	[Token(Token = "0x4001DDD")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x841D34", Offset = "0x841D34")]
	private static Action _003C_003Ef__am_0024cache0;

	[Token(Token = "0x4001DDE")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x841D44", Offset = "0x841D44")]
	private static Action _003C_003Ef__am_0024cache1;

	[Token(Token = "0x140000D0")]
	public event Action OnEnabled
	{
		[Token(Token = "0x6001E7F")]
		[Address(RVA = "0x1976EDC", Offset = "0x1976EDC", VA = "0x1976EDC")]
		add
		{
		}
		[Token(Token = "0x6001E80")]
		[Address(RVA = "0x1976FC4", Offset = "0x1976FC4", VA = "0x1976FC4")]
		remove
		{
		}
	}

	[Token(Token = "0x140000D1")]
	public event Action OnDisabled
	{
		[Token(Token = "0x6001E81")]
		[Address(RVA = "0x19770AC", Offset = "0x19770AC", VA = "0x19770AC")]
		add
		{
		}
		[Token(Token = "0x6001E82")]
		[Address(RVA = "0x1977194", Offset = "0x1977194", VA = "0x1977194")]
		remove
		{
		}
	}

	[Token(Token = "0x6001E7E")]
	[Address(RVA = "0x1976DC4", Offset = "0x1976DC4", VA = "0x1976DC4")]
	public ActivationStateNotifier()
	{
	}

	[Token(Token = "0x6001E83")]
	[Address(RVA = "0x197727C", Offset = "0x197727C", VA = "0x197727C")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6001E84")]
	[Address(RVA = "0x19772A8", Offset = "0x19772A8", VA = "0x19772A8")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6001E85")]
	[Address(RVA = "0x19772D4", Offset = "0x19772D4", VA = "0x19772D4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x841D54", Offset = "0x841D54")]
	private static void _003COnEnabled_003Em__0()
	{
	}

	[Token(Token = "0x6001E86")]
	[Address(RVA = "0x19772D8", Offset = "0x19772D8", VA = "0x19772D8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x841D64", Offset = "0x841D64")]
	private static void _003COnDisabled_003Em__1()
	{
	}
}
