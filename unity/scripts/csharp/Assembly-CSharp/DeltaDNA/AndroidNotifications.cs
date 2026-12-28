using System;
using DeltaDNA.Android;
using Il2CppDummyDll;
using UnityEngine;

namespace DeltaDNA;

[Token(Token = "0x2000825")]
public class AndroidNotifications : MonoBehaviour
{
	[Token(Token = "0x40029C8")]
	[FieldOffset(Offset = "0x18")]
	private DDNANotifications ddnaNotifications;

	[Token(Token = "0x40029C9")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EC90", Offset = "0x84EC90")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84EC90", Offset = "0x84EC90")]
	private Action<string> m_OnDidLaunchWithPushNotification;

	[Token(Token = "0x40029CA")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84ECCC", Offset = "0x84ECCC")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84ECCC", Offset = "0x84ECCC")]
	private Action<string> m_OnDidReceivePushNotification;

	[Token(Token = "0x40029CB")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84ED08", Offset = "0x84ED08")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84ED08", Offset = "0x84ED08")]
	private Action<string> m_OnDidRegisterForPushNotifications;

	[Token(Token = "0x40029CC")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84ED44", Offset = "0x84ED44")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84ED44", Offset = "0x84ED44")]
	private Action<string> m_OnDidFailToRegisterForPushNotifications;

	[Token(Token = "0x40029CD")]
	[FieldOffset(Offset = "0x40")]
	private bool? notificationsPresent;

	[Token(Token = "0x14000115")]
	public event Action<string> OnDidLaunchWithPushNotification
	{
		[Token(Token = "0x600300C")]
		[Address(RVA = "0x95F2A4", Offset = "0x95F2A4", VA = "0x95F2A4")]
		add
		{
		}
		[Token(Token = "0x600300D")]
		[Address(RVA = "0x95F38C", Offset = "0x95F38C", VA = "0x95F38C")]
		remove
		{
		}
	}

	[Token(Token = "0x14000116")]
	public event Action<string> OnDidReceivePushNotification
	{
		[Token(Token = "0x600300E")]
		[Address(RVA = "0x95F474", Offset = "0x95F474", VA = "0x95F474")]
		add
		{
		}
		[Token(Token = "0x600300F")]
		[Address(RVA = "0x95F55C", Offset = "0x95F55C", VA = "0x95F55C")]
		remove
		{
		}
	}

	[Token(Token = "0x14000117")]
	public event Action<string> OnDidRegisterForPushNotifications
	{
		[Token(Token = "0x6003010")]
		[Address(RVA = "0x95F644", Offset = "0x95F644", VA = "0x95F644")]
		add
		{
		}
		[Token(Token = "0x6003011")]
		[Address(RVA = "0x95F72C", Offset = "0x95F72C", VA = "0x95F72C")]
		remove
		{
		}
	}

	[Token(Token = "0x14000118")]
	public event Action<string> OnDidFailToRegisterForPushNotifications
	{
		[Token(Token = "0x6003012")]
		[Address(RVA = "0x95F814", Offset = "0x95F814", VA = "0x95F814")]
		add
		{
		}
		[Token(Token = "0x6003013")]
		[Address(RVA = "0x95F8FC", Offset = "0x95F8FC", VA = "0x95F8FC")]
		remove
		{
		}
	}

	[Token(Token = "0x600300B")]
	[Address(RVA = "0x95F29C", Offset = "0x95F29C", VA = "0x95F29C")]
	public AndroidNotifications()
	{
	}

	[Token(Token = "0x6003014")]
	[Address(RVA = "0x95F9E4", Offset = "0x95F9E4", VA = "0x95F9E4")]
	private void Awake()
	{
	}

	[Token(Token = "0x6003015")]
	[Address(RVA = "0x95FC5C", Offset = "0x95FC5C", VA = "0x95FC5C")]
	public void RegisterForPushNotifications(bool secondary = false)
	{
	}

	[Token(Token = "0x6003016")]
	[Address(RVA = "0x95FE48", Offset = "0x95FE48", VA = "0x95FE48")]
	public void UnregisterForPushNotifications()
	{
	}

	[Token(Token = "0x6003017")]
	[Address(RVA = "0x95FAF4", Offset = "0x95FAF4", VA = "0x95FAF4")]
	private bool AreNotificationsPresent()
	{
		return default;
	}

	[Token(Token = "0x6003018")]
	[Address(RVA = "0x95FF00", Offset = "0x95FF00", VA = "0x95FF00")]
	public void DidReceivePushNotification(string notification)
	{
	}

	[Token(Token = "0x6003019")]
	[Address(RVA = "0x960224", Offset = "0x960224", VA = "0x960224")]
	public void DidRegisterForPushNotifications(string registrationId)
	{
	}

	[Token(Token = "0x600301A")]
	[Address(RVA = "0x96035C", Offset = "0x96035C", VA = "0x96035C")]
	public void DidFailToRegisterForPushNotifications(string error)
	{
	}
}
