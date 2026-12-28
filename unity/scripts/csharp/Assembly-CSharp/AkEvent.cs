using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000A00")]
[Attribute(Name = "AddComponentMenu", RVA = "0x85ACEC", Offset = "0x85ACEC")]
[Attribute(Name = "RequireComponent", RVA = "0x85ACEC", Offset = "0x85ACEC")]
public class AkEvent : AkUnityEventHandler
{
	[Token(Token = "0x400328F")]
	[FieldOffset(Offset = "0x2C")]
	public AkActionOnEventType actionOnEventType;

	[Token(Token = "0x4003290")]
	[FieldOffset(Offset = "0x30")]
	public AkCurveInterpolation curveInterpolation;

	[Token(Token = "0x4003291")]
	[FieldOffset(Offset = "0x34")]
	public bool enableActionOnEvent;

	[Token(Token = "0x4003292")]
	[FieldOffset(Offset = "0x38")]
	public int eventID;

	[Token(Token = "0x4003293")]
	[FieldOffset(Offset = "0x40")]
	public AkEventCallbackData m_callbackData;

	[Token(Token = "0x4003294")]
	[FieldOffset(Offset = "0x48")]
	public uint playingId;

	[Token(Token = "0x4003295")]
	[FieldOffset(Offset = "0x50")]
	public GameObject soundEmitterObject;

	[Token(Token = "0x4003296")]
	[FieldOffset(Offset = "0x58")]
	public float transitionDuration;

	[Token(Token = "0x600473E")]
	[Address(RVA = "0x197A21C", Offset = "0x197A21C", VA = "0x197A21C")]
	public AkEvent()
	{
	}

	[Token(Token = "0x600473F")]
	[Address(RVA = "0x198A1F8", Offset = "0x198A1F8", VA = "0x198A1F8")]
	private void Callback(object in_cookie, AkCallbackType in_type, AkCallbackInfo in_info)
	{
	}

	[Token(Token = "0x6004740")]
	[Address(RVA = "0x197B040", Offset = "0x197B040", VA = "0x197B040", Slot = "4")]
	public override void HandleEvent(GameObject in_gameObject)
	{
	}

	[Token(Token = "0x6004741")]
	[Address(RVA = "0x198A440", Offset = "0x198A440", VA = "0x198A440")]
	public void Stop(int _transitionDuration, AkCurveInterpolation _curveInterpolation = AkCurveInterpolation.AkCurveInterpolation_Linear)
	{
	}
}
