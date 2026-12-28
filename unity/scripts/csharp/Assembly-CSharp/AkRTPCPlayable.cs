using System;
using AK.Wwise;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
[Token(Token = "0x2000A16")]
public class AkRTPCPlayable : PlayableAsset, ITimelineClipAsset
{
	[Token(Token = "0x4003313")]
	[FieldOffset(Offset = "0x18")]
	public bool overrideTrackObject;

	[Token(Token = "0x4003314")]
	[FieldOffset(Offset = "0x20")]
	private TimelineClip owningClip;

	[Token(Token = "0x4003315")]
	[FieldOffset(Offset = "0x28")]
	private RTPC RTPC;

	[Token(Token = "0x4003316")]
	[FieldOffset(Offset = "0x30")]
	public ExposedReference<GameObject> RTPCObject;

	[Token(Token = "0x4003317")]
	[FieldOffset(Offset = "0x40")]
	public bool setRTPCGlobally;

	[Token(Token = "0x4003318")]
	[FieldOffset(Offset = "0x48")]
	public AkRTPCPlayableBehaviour template;

	[Token(Token = "0x170008C4")]
	public RTPC Parameter
	{
		[Token(Token = "0x60047D1")]
		[Address(RVA = "0xB48160", Offset = "0xB48160", VA = "0xB48160")]
		get
		{
			return null;
		}
		[Token(Token = "0x60047D2")]
		[Address(RVA = "0xB48168", Offset = "0xB48168", VA = "0xB48168")]
		set
		{
		}
	}

	[Token(Token = "0x170008C5")]
	public TimelineClip OwningClip
	{
		[Token(Token = "0x60047D3")]
		[Address(RVA = "0xB48170", Offset = "0xB48170", VA = "0xB48170")]
		get
		{
			return null;
		}
		[Token(Token = "0x60047D4")]
		[Address(RVA = "0xB48178", Offset = "0xB48178", VA = "0xB48178")]
		set
		{
		}
	}

	[Token(Token = "0x170008C6")]
	public ClipCaps clipCaps
	{
		[Token(Token = "0x60047D5")]
		[Address(RVA = "0xB48180", Offset = "0xB48180", VA = "0xB48180", Slot = "9")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60047D0")]
	[Address(RVA = "0xB480F0", Offset = "0xB480F0", VA = "0xB480F0")]
	public AkRTPCPlayable()
	{
	}

	[Token(Token = "0x60047D6")]
	[Address(RVA = "0xB48188", Offset = "0xB48188", VA = "0xB48188", Slot = "6")]
	public override Playable CreatePlayable(PlayableGraph graph, GameObject go)
	{
		return default;
	}

	[Token(Token = "0x60047D7")]
	[Address(RVA = "0xB4828C", Offset = "0xB4828C", VA = "0xB4828C")]
	public void InitializeBehavior(PlayableGraph graph, ref AkRTPCPlayableBehaviour b, GameObject owner)
	{
	}
}
