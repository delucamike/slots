using System;
using Il2CppDummyDll;
using UnityEngine;

namespace DeltaDNA;

[Token(Token = "0x2000826")]
public class IosNotifications : MonoBehaviour
{
	[Token(Token = "0x40029CE")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84ED80", Offset = "0x84ED80")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84ED80", Offset = "0x84ED80")]
	private Action<string> m_OnDidLaunchWithPushNotification;

	[Token(Token = "0x40029CF")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EDBC", Offset = "0x84EDBC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84EDBC", Offset = "0x84EDBC")]
	private Action<string> m_OnDidReceivePushNotification;

	[Token(Token = "0x40029D0")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EDF8", Offset = "0x84EDF8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84EDF8", Offset = "0x84EDF8")]
	private Action<string> m_OnDidRegisterForPushNotifications;

	[Token(Token = "0x40029D1")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EE34", Offset = "0x84EE34")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84EE34", Offset = "0x84EE34")]
	private Action<string> m_OnDidFailToRegisterForPushNotifications;

	[Token(Token = "0x14000119")]
	public event Action<string> OnDidLaunchWithPushNotification
	{
		[Token(Token = "0x600301C")]
		[Address(RVA = "0xC927AC", Offset = "0xC927AC", VA = "0xC927AC")]
		add
		{
		}
		[Token(Token = "0x600301D")]
		[Address(RVA = "0xC92894", Offset = "0xC92894", VA = "0xC92894")]
		remove
		{
		}
	}

	[Token(Token = "0x1400011A")]
	public event Action<string> OnDidReceivePushNotification
	{
		[Token(Token = "0x600301E")]
		[Address(RVA = "0xC9297C", Offset = "0xC9297C", VA = "0xC9297C")]
		add
		{
		}
		[Token(Token = "0x600301F")]
		[Address(RVA = "0xC92A64", Offset = "0xC92A64", VA = "0xC92A64")]
		remove
		{
		}
	}

	[Token(Token = "0x1400011B")]
	public event Action<string> OnDidRegisterForPushNotifications
	{
		[Token(Token = "0x6003020")]
		[Address(RVA = "0xC92B4C", Offset = "0xC92B4C", VA = "0xC92B4C")]
		add
		{
		}
		[Token(Token = "0x6003021")]
		[Address(RVA = "0xC92C34", Offset = "0xC92C34", VA = "0xC92C34")]
		remove
		{
		}
	}

	[Token(Token = "0x1400011C")]
	public event Action<string> OnDidFailToRegisterForPushNotifications
	{
		[Token(Token = "0x6003022")]
		[Address(RVA = "0xC92D1C", Offset = "0xC92D1C", VA = "0xC92D1C")]
		add
		{
		}
		[Token(Token = "0x6003023")]
		[Address(RVA = "0xC92E04", Offset = "0xC92E04", VA = "0xC92E04")]
		remove
		{
		}
	}

	[Token(Token = "0x600301B")]
	[Address(RVA = "0xC927A4", Offset = "0xC927A4", VA = "0xC927A4")]
	public IosNotifications()
	{
	}

	[Token(Token = "0x6003024")]
	[Address(RVA = "0xC92EEC", Offset = "0xC92EEC", VA = "0xC92EEC")]
	private void Awake()
	{
	}

	[Token(Token = "0x6003025")]
	[Address(RVA = "0xC92FB4", Offset = "0xC92FB4", VA = "0xC92FB4")]
	public void RegisterForPushNotifications()
	{
	}

	[Token(Token = "0x6003026")]
	[Address(RVA = "0xC92FC0", Offset = "0xC92FC0", VA = "0xC92FC0")]
	public void UnregisterForPushNotifications()
	{
	}

	[Token(Token = "0x6003027")]
	[Address(RVA = "0xC92FCC", Offset = "0xC92FCC", VA = "0xC92FCC")]
	public void DidReceivePushNotification(string notification)
	{
	}

	[Token(Token = "0x6003028")]
	[Address(RVA = "0xC9325C", Offset = "0xC9325C", VA = "0xC9325C")]
	public void DidRegisterForPushNotifications(string deviceToken)
	{
	}

	[Token(Token = "0x6003029")]
	[Address(RVA = "0xC933A0", Offset = "0xC933A0", VA = "0xC933A0")]
	public void DidFailToRegisterForPushNotifications(string error)
	{
	}
}
