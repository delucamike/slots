using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x2000A15")]
[Attribute(Name = "AddComponentMenu", RVA = "0x85B2F4", Offset = "0x85B2F4")]
[Attribute(Name = "RequireComponent", RVA = "0x85B2F4", Offset = "0x85B2F4")]
public class AkRoomPortalObstruction : AkObstructionOcclusion
{
	[Token(Token = "0x4003312")]
	[FieldOffset(Offset = "0x40")]
	private AkRoomPortal m_portal;

	[Token(Token = "0x60047CC")]
	[Address(RVA = "0xB47EC8", Offset = "0xB47EC8", VA = "0xB47EC8")]
	public AkRoomPortalObstruction()
	{
	}

	[Token(Token = "0x60047CD")]
	[Address(RVA = "0xB47ECC", Offset = "0xB47ECC", VA = "0xB47ECC")]
	private void Awake()
	{
	}

	[Token(Token = "0x60047CE")]
	[Address(RVA = "0xB47F4C", Offset = "0xB47F4C", VA = "0xB47F4C", Slot = "4")]
	protected override void UpdateObstructionOcclusionValuesForListeners()
	{
	}

	[Token(Token = "0x60047CF")]
	[Address(RVA = "0xB47FC0", Offset = "0xB47FC0", VA = "0xB47FC0", Slot = "5")]
	protected override void SetObstructionOcclusion(KeyValuePair<AkAudioListener, ObstructionOcclusionValue> ObsOccPair)
	{
	}
}
