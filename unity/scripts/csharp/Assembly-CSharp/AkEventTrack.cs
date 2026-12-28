using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Token(Token = "0x2000A06")]
[Attribute(Name = "TrackColorAttribute", RVA = "0x85AD94", Offset = "0x85AD94")]
[Attribute(Name = "TrackClipTypeAttribute", RVA = "0x85AD94", Offset = "0x85AD94")]
[Attribute(Name = "TrackBindingTypeAttribute", RVA = "0x85AD94", Offset = "0x85AD94")]
public class AkEventTrack : TrackAsset
{
	[Token(Token = "0x6004765")]
	[Address(RVA = "0x198BC2C", Offset = "0x198BC2C", VA = "0x198BC2C")]
	public AkEventTrack()
	{
	}

	[Token(Token = "0x6004766")]
	[Address(RVA = "0x198BC94", Offset = "0x198BC94", VA = "0x198BC94", Slot = "15")]
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		return default;
	}

	[Token(Token = "0x6004767")]
	[Address(RVA = "0x198BD80", Offset = "0x198BD80", VA = "0x198BD80")]
	public void setFadeTimes()
	{
	}

	[Token(Token = "0x6004768")]
	[Address(RVA = "0x198C0FC", Offset = "0x198C0FC", VA = "0x198C0FC")]
	public void setOwnerClips()
	{
	}

	[Token(Token = "0x6004769")]
	[Address(RVA = "0x198C418", Offset = "0x198C418", VA = "0x198C418")]
	public double getBlendInTime(AkEventPlayable playableClip)
	{
		return default;
	}

	[Token(Token = "0x600476A")]
	[Address(RVA = "0x198C7B0", Offset = "0x198C7B0", VA = "0x198C7B0")]
	public double getBlendOutTime(AkEventPlayable playableClip)
	{
		return default;
	}

	[Token(Token = "0x600476B")]
	[Address(RVA = "0x198CB48", Offset = "0x198CB48", VA = "0x198CB48")]
	public double getEaseInTime(AkEventPlayable playableClip)
	{
		return default;
	}

	[Token(Token = "0x600476C")]
	[Address(RVA = "0x198CEE0", Offset = "0x198CEE0", VA = "0x198CEE0")]
	public double getEaseOutTime(AkEventPlayable playableClip)
	{
		return default;
	}
}
