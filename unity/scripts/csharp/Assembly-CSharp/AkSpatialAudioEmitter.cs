using AK.Wwise;
using Il2CppDummyDll;

[Token(Token = "0x2000A1B")]
[Attribute(Name = "AddComponentMenu", RVA = "0x85B42C", Offset = "0x85B42C")]
[Attribute(Name = "RequireComponent", RVA = "0x85B42C", Offset = "0x85B42C")]
public class AkSpatialAudioEmitter : AkSpatialAudioBase
{
	[Token(Token = "0x4003330")]
	[FieldOffset(Offset = "0x20")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x85B4B4", Offset = "0x85B4B4")]
	public AuxBus reflectAuxBus;

	[Token(Token = "0x4003331")]
	[FieldOffset(Offset = "0x28")]
	public float reflectionMaxPathLength;

	[Token(Token = "0x4003332")]
	[FieldOffset(Offset = "0x2C")]
	[Attribute(Name = "RangeAttribute", RVA = "0x85B4EC", Offset = "0x85B4EC")]
	public float reflectionsAuxBusGain;

	[Token(Token = "0x4003333")]
	[FieldOffset(Offset = "0x30")]
	[Attribute(Name = "RangeAttribute", RVA = "0x85B504", Offset = "0x85B504")]
	public uint reflectionsOrder;

	[Token(Token = "0x4003334")]
	[FieldOffset(Offset = "0x34")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x85B51C", Offset = "0x85B51C")]
	[Attribute(Name = "RangeAttribute", RVA = "0x85B51C", Offset = "0x85B51C")]
	public float roomReverbAuxBusGain;

	[Token(Token = "0x60047F5")]
	[Address(RVA = "0x18C32E8", Offset = "0x18C32E8", VA = "0x18C32E8")]
	public AkSpatialAudioEmitter()
	{
	}

	[Token(Token = "0x60047F6")]
	[Address(RVA = "0x18C3304", Offset = "0x18C3304", VA = "0x18C3304")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60047F7")]
	[Address(RVA = "0x18C34EC", Offset = "0x18C34EC", VA = "0x18C34EC")]
	private void OnDisable()
	{
	}
}
