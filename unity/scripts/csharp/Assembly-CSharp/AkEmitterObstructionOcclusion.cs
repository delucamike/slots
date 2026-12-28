using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x20009FA")]
[Attribute(Name = "AddComponentMenu", RVA = "0x85AB34", Offset = "0x85AB34")]
[Attribute(Name = "RequireComponent", RVA = "0x85AB34", Offset = "0x85AB34")]
public class AkEmitterObstructionOcclusion : AkObstructionOcclusion
{
	[Token(Token = "0x4003280")]
	[FieldOffset(Offset = "0x40")]
	private AkGameObj m_gameObj;

	[Token(Token = "0x600472C")]
	[Address(RVA = "0x1988F74", Offset = "0x1988F74", VA = "0x1988F74")]
	public AkEmitterObstructionOcclusion()
	{
	}

	[Token(Token = "0x600472D")]
	[Address(RVA = "0x1988F7C", Offset = "0x1988F7C", VA = "0x1988F7C")]
	private void Awake()
	{
	}

	[Token(Token = "0x600472E")]
	[Address(RVA = "0x1988FE0", Offset = "0x1988FE0", VA = "0x1988FE0", Slot = "4")]
	protected override void UpdateObstructionOcclusionValuesForListeners()
	{
	}

	[Token(Token = "0x600472F")]
	[Address(RVA = "0x1989168", Offset = "0x1989168", VA = "0x1989168", Slot = "5")]
	protected override void SetObstructionOcclusion(KeyValuePair<AkAudioListener, ObstructionOcclusionValue> ObsOccPair)
	{
	}
}
