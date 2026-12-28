using AK.Wwise;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Token(Token = "0x2000A18")]
[Attribute(Name = "TrackColorAttribute", RVA = "0x85B37C", Offset = "0x85B37C")]
[Attribute(Name = "TrackClipTypeAttribute", RVA = "0x85B37C", Offset = "0x85B37C")]
[Attribute(Name = "TrackBindingTypeAttribute", RVA = "0x85B37C", Offset = "0x85B37C")]
public class AkRTPCTrack : TrackAsset
{
	[Token(Token = "0x400331E")]
	[FieldOffset(Offset = "0x78")]
	public RTPC Parameter;

	[Token(Token = "0x60047DF")]
	[Address(RVA = "0xB4851C", Offset = "0xB4851C", VA = "0xB4851C")]
	public AkRTPCTrack()
	{
	}

	[Token(Token = "0x60047E0")]
	[Address(RVA = "0xB48584", Offset = "0xB48584", VA = "0xB48584", Slot = "15")]
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		return default;
	}

	[Token(Token = "0x60047E1")]
	[Address(RVA = "0xB48648", Offset = "0xB48648", VA = "0xB48648")]
	public void setPlayableProperties()
	{
	}

	[Token(Token = "0x60047E2")]
	[Address(RVA = "0xB48988", Offset = "0xB48988", VA = "0xB48988")]
	public void OnValidate()
	{
	}
}
