using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004E9")]
public class PermissionPopupCallback : AndroidJavaProxy
{
	[Token(Token = "0x4001DE8")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x841DB0", Offset = "0x841DB0")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x841DB0", Offset = "0x841DB0")]
	private Action m_OnPopupApprovedAction;

	[Token(Token = "0x4001DE9")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x841DEC", Offset = "0x841DEC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x841DEC", Offset = "0x841DEC")]
	private Action m_OnPopupDeniedAction;

	[Token(Token = "0x140000D3")]
	private event Action OnPopupApprovedAction
	{
		[Token(Token = "0x6001E94")]
		[Address(RVA = "0x186E984", Offset = "0x186E984", VA = "0x186E984")]
		add
		{
		}
		[Token(Token = "0x6001E95")]
		[Address(RVA = "0x186EA6C", Offset = "0x186EA6C", VA = "0x186EA6C")]
		remove
		{
		}
	}

	[Token(Token = "0x140000D4")]
	private event Action OnPopupDeniedAction
	{
		[Token(Token = "0x6001E96")]
		[Address(RVA = "0x186EB54", Offset = "0x186EB54", VA = "0x186EB54")]
		add
		{
		}
		[Token(Token = "0x6001E97")]
		[Address(RVA = "0x186EC3C", Offset = "0x186EC3C", VA = "0x186EC3C")]
		remove
		{
		}
	}

	[Token(Token = "0x6001E93")]
	[Address(RVA = "0x186E8EC", Offset = "0x186E8EC", VA = "0x186E8EC")]
	public PermissionPopupCallback(Action onPopupApproved, Action onPopupDenied)
	{
	}

	[Token(Token = "0x6001E98")]
	[Address(RVA = "0x186ED24", Offset = "0x186ED24", VA = "0x186ED24")]
	public void OnPopupApproved()
	{
	}

	[Token(Token = "0x6001E99")]
	[Address(RVA = "0x186ED9C", Offset = "0x186ED9C", VA = "0x186ED9C")]
	public void OnPopupDenied()
	{
	}
}
