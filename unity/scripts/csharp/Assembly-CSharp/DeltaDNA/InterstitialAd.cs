using System;
using Il2CppDummyDll;

namespace DeltaDNA;

[Token(Token = "0x20007F2")]
public class InterstitialAd : Ad
{
	[Token(Token = "0x400288E")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84C4F8", Offset = "0x84C4F8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84C4F8", Offset = "0x84C4F8")]
	private Action<InterstitialAd> m_OnInterstitialAdOpened;

	[Token(Token = "0x400288F")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84C534", Offset = "0x84C534")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84C534", Offset = "0x84C534")]
	private Action<InterstitialAd, string> m_OnInterstitialAdFailedToOpen;

	[Token(Token = "0x4002890")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84C570", Offset = "0x84C570")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84C570", Offset = "0x84C570")]
	private Action<InterstitialAd> m_OnInterstitialAdClosed;

	[Token(Token = "0x140000F6")]
	public event Action<InterstitialAd> OnInterstitialAdOpened
	{
		[Token(Token = "0x6002D3F")]
		[Address(RVA = "0xC91108", Offset = "0xC91108", VA = "0xC91108")]
		add
		{
		}
		[Token(Token = "0x6002D40")]
		[Address(RVA = "0xC911F0", Offset = "0xC911F0", VA = "0xC911F0")]
		remove
		{
		}
	}

	[Token(Token = "0x140000F7")]
	public event Action<InterstitialAd, string> OnInterstitialAdFailedToOpen
	{
		[Token(Token = "0x6002D41")]
		[Address(RVA = "0xC912D8", Offset = "0xC912D8", VA = "0xC912D8")]
		add
		{
		}
		[Token(Token = "0x6002D42")]
		[Address(RVA = "0xC913C0", Offset = "0xC913C0", VA = "0xC913C0")]
		remove
		{
		}
	}

	[Token(Token = "0x140000F8")]
	public event Action<InterstitialAd> OnInterstitialAdClosed
	{
		[Token(Token = "0x6002D43")]
		[Address(RVA = "0xC914A8", Offset = "0xC914A8", VA = "0xC914A8")]
		add
		{
		}
		[Token(Token = "0x6002D44")]
		[Address(RVA = "0xC91590", Offset = "0xC91590", VA = "0xC91590")]
		remove
		{
		}
	}

	[Token(Token = "0x6002D3E")]
	[Address(RVA = "0xC91100", Offset = "0xC91100", VA = "0xC91100")]
	private InterstitialAd(Engagement engagement)
	{
	}

	[Token(Token = "0x6002D45")]
	[Address(RVA = "0xC91678", Offset = "0xC91678", VA = "0xC91678")]
	public static InterstitialAd Create()
	{
		return null;
	}

	[Token(Token = "0x6002D46")]
	[Address(RVA = "0xC917F8", Offset = "0xC917F8", VA = "0xC917F8")]
	public static InterstitialAd Create(Engagement engagement)
	{
		return null;
	}

	[Token(Token = "0x6002D47")]
	[Address(RVA = "0xC837BC", Offset = "0xC837BC", VA = "0xC837BC")]
	internal static InterstitialAd CreateUnchecked(Engagement engagement)
	{
		return null;
	}

	[Token(Token = "0x6002D48")]
	[Address(RVA = "0xC918A0", Offset = "0xC918A0", VA = "0xC918A0", Slot = "4")]
	public override bool IsReady()
	{
		return default;
	}

	[Token(Token = "0x6002D49")]
	[Address(RVA = "0xC91A7C", Offset = "0xC91A7C", VA = "0xC91A7C", Slot = "5")]
	public override void Show()
	{
	}

	[Token(Token = "0x6002D4A")]
	[Address(RVA = "0xC92398", Offset = "0xC92398", VA = "0xC92398")]
	private void OnInterstitialAdOpenedHandler()
	{
	}

	[Token(Token = "0x6002D4B")]
	[Address(RVA = "0xC924F4", Offset = "0xC924F4", VA = "0xC924F4")]
	private void OnInterstitialAdFailedToOpenHandler(string reason)
	{
	}

	[Token(Token = "0x6002D4C")]
	[Address(RVA = "0xC926B4", Offset = "0xC926B4", VA = "0xC926B4")]
	private void OnInterstitialAdClosedHandler()
	{
	}
}
