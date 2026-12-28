using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000044")]
public class ADX2Event : MonoBehaviour
{
	[Token(Token = "0x4000127")]
	[FieldOffset(Offset = "0x18")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x819288", Offset = "0x819288")]
	public TextAsset EventSoundBankTable;

	[Token(Token = "0x4000128")]
	[FieldOffset(Offset = "0x20")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x8192C0", Offset = "0x8192C0")]
	public bool LoadAllSoundBankOnBoot;

	[Token(Token = "0x4000129")]
	[FieldOffset(Offset = "0x24")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x8192F8", Offset = "0x8192F8")]
	public int UnloadStackDistance;

	[Token(Token = "0x600013A")]
	[Address(RVA = "0x1978A8C", Offset = "0x1978A8C", VA = "0x1978A8C")]
	public ADX2Event()
	{
	}
}
