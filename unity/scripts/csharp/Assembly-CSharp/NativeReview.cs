using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001CB")]
public class NativeReview
{
	[Token(Token = "0x20001CC")]
	public enum Result
	{
		[Token(Token = "0x4000993")]
		None,
		[Token(Token = "0x4000994")]
		InsideRate,
		[Token(Token = "0x4000995")]
		OutsideRate,
		[Token(Token = "0x4000996")]
		Remind,
		[Token(Token = "0x4000997")]
		Decline
	}

	[Token(Token = "0x20001CD")]
	private class NativeReviewAndroidCallback : AndroidJavaProxy
	{
		[Token(Token = "0x6000A1B")]
		[Address(RVA = "0xAE4354", Offset = "0xAE4354", VA = "0xAE4354")]
		public NativeReviewAndroidCallback()
		{
		}

		[Token(Token = "0x6000A1C")]
		[Address(RVA = "0xAE43C8", Offset = "0xAE43C8", VA = "0xAE43C8")]
		private void onCallback(string message)
		{
		}
	}

	[Token(Token = "0x4000990")]
	[FieldOffset(Offset = "0x0")]
	public static Action<Result> OnRate;

	[Token(Token = "0x4000991")]
	[FieldOffset(Offset = "0x8")]
	private static NativeReviewAndroidCallback _kCallback;

	[Token(Token = "0x6000A16")]
	[Address(RVA = "0xAE3D78", Offset = "0xAE3D78", VA = "0xAE3D78")]
	public NativeReview()
	{
	}

	[Token(Token = "0x6000A17")]
	[Address(RVA = "0xAE3D80", Offset = "0xAE3D80", VA = "0xAE3D80")]
	public static void RequestReview(string title, string message, string rate, string remind, string decline)
	{
	}

	[Token(Token = "0x6000A18")]
	[Address(RVA = "0xAE4004", Offset = "0xAE4004", VA = "0xAE4004")]
	public static void RedirectToAppStoreRatingPage(string appId)
	{
	}

	[Token(Token = "0x6000A19")]
	[Address(RVA = "0xAE40FC", Offset = "0xAE40FC", VA = "0xAE40FC")]
	private static void Notify(string message)
	{
	}
}
