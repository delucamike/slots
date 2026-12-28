using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace AK.Wwise;

[Serializable]
[Token(Token = "0x20009EB")]
public class Event : BaseType
{
	[Token(Token = "0x60046EB")]
	[Address(RVA = "0x1979900", Offset = "0x1979900", VA = "0x1979900")]
	public Event()
	{
	}

	[Token(Token = "0x60046EC")]
	[Address(RVA = "0x1979908", Offset = "0x1979908", VA = "0x1979908")]
	private void VerifyPlayingID(uint playingId)
	{
	}

	[Token(Token = "0x60046ED")]
	[Address(RVA = "0x197990C", Offset = "0x197990C", VA = "0x197990C")]
	public uint Post(GameObject gameObject)
	{
		return default;
	}

	[Token(Token = "0x60046EE")]
	[Address(RVA = "0x19799B4", Offset = "0x19799B4", VA = "0x19799B4")]
	public uint Post(GameObject gameObject, CallbackFlags flags, AkCallbackManager.EventCallback callback, [Optional] object cookie)
	{
		return default;
	}

	[Token(Token = "0x60046EF")]
	[Address(RVA = "0x1979A8C", Offset = "0x1979A8C", VA = "0x1979A8C")]
	public uint Post(GameObject gameObject, uint flags, AkCallbackManager.EventCallback callback, [Optional] object cookie)
	{
		return default;
	}

	[Token(Token = "0x60046F0")]
	[Address(RVA = "0x1979B58", Offset = "0x1979B58", VA = "0x1979B58")]
	public void Stop(GameObject gameObject, int transitionDuration = 0, AkCurveInterpolation curveInterpolation = AkCurveInterpolation.AkCurveInterpolation_Linear)
	{
	}

	[Token(Token = "0x60046F1")]
	[Address(RVA = "0x1979B70", Offset = "0x1979B70", VA = "0x1979B70")]
	public void ExecuteAction(GameObject gameObject, AkActionOnEventType actionOnEventType, int transitionDuration, AkCurveInterpolation curveInterpolation)
	{
	}

	[Token(Token = "0x60046F2")]
	[Address(RVA = "0x1979C38", Offset = "0x1979C38", VA = "0x1979C38")]
	public void PostMIDI(GameObject gameObject, AkMIDIPostArray array)
	{
	}

	[Token(Token = "0x60046F3")]
	[Address(RVA = "0x1979CA4", Offset = "0x1979CA4", VA = "0x1979CA4")]
	public void PostMIDI(GameObject gameObject, AkMIDIPostArray array, int count)
	{
	}

	[Token(Token = "0x60046F4")]
	[Address(RVA = "0x1979D18", Offset = "0x1979D18", VA = "0x1979D18")]
	public void StopMIDI(GameObject gameObject)
	{
	}

	[Token(Token = "0x60046F5")]
	[Address(RVA = "0x1979DBC", Offset = "0x1979DBC", VA = "0x1979DBC")]
	public void StopMIDI()
	{
	}
}
