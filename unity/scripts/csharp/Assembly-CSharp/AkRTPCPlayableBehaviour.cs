using System;
using AK.Wwise;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Playables;

[Serializable]
[Token(Token = "0x2000A17")]
public class AkRTPCPlayableBehaviour : PlayableBehaviour
{
	[Token(Token = "0x4003319")]
	[FieldOffset(Offset = "0x10")]
	private bool m_OverrideTrackObject;

	[Token(Token = "0x400331A")]
	[FieldOffset(Offset = "0x18")]
	private RTPC m_Parameter;

	[Token(Token = "0x400331B")]
	[FieldOffset(Offset = "0x20")]
	private GameObject m_RTPCObject;

	[Token(Token = "0x400331C")]
	[FieldOffset(Offset = "0x28")]
	private bool m_SetRTPCGlobally;

	[Token(Token = "0x400331D")]
	[FieldOffset(Offset = "0x2C")]
	public float RTPCValue;

	[Token(Token = "0x170008C7")]
	public bool setRTPCGlobally
	{
		[Token(Token = "0x60047D9")]
		[Address(RVA = "0xB48378", Offset = "0xB48378", VA = "0xB48378")]
		set
		{
		}
	}

	[Token(Token = "0x170008C8")]
	public bool overrideTrackObject
	{
		[Token(Token = "0x60047DA")]
		[Address(RVA = "0xB4836C", Offset = "0xB4836C", VA = "0xB4836C")]
		set
		{
		}
	}

	[Token(Token = "0x170008C9")]
	public GameObject rtpcObject
	{
		[Token(Token = "0x60047DC")]
		[Address(RVA = "0xB48394", Offset = "0xB48394", VA = "0xB48394")]
		get
		{
			return null;
		}
		[Token(Token = "0x60047DB")]
		[Address(RVA = "0xB48384", Offset = "0xB48384", VA = "0xB48384")]
		set
		{
		}
	}

	[Token(Token = "0x170008CA")]
	public RTPC parameter
	{
		[Token(Token = "0x60047DD")]
		[Address(RVA = "0xB4838C", Offset = "0xB4838C", VA = "0xB4838C")]
		set
		{
		}
	}

	[Token(Token = "0x60047D8")]
	[Address(RVA = "0xB48158", Offset = "0xB48158", VA = "0xB48158")]
	public AkRTPCPlayableBehaviour()
	{
	}

	[Token(Token = "0x60047DE")]
	[Address(RVA = "0xB4839C", Offset = "0xB4839C", VA = "0xB4839C", Slot = "8")]
	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
	}
}
