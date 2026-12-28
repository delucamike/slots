using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000500")]
public class DeactivateForQualityLevel : MonoBehaviour
{
	[Token(Token = "0x4001E28")]
	[FieldOffset(Offset = "0x18")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x84282C", Offset = "0x84282C")]
	[SerializeField]
	private int _qualityMin;

	[Token(Token = "0x4001E29")]
	[FieldOffset(Offset = "0x1C")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x842878", Offset = "0x842878")]
	[SerializeField]
	private int _qualityMax;

	[Token(Token = "0x6001F07")]
	[Address(RVA = "0x95AB9C", Offset = "0x95AB9C", VA = "0x95AB9C")]
	public DeactivateForQualityLevel()
	{
	}

	[Token(Token = "0x6001F08")]
	[Address(RVA = "0x95ABA4", Offset = "0x95ABA4", VA = "0x95ABA4")]
	private void Start()
	{
	}

	[Token(Token = "0x6001F09")]
	[Address(RVA = "0x95AD28", Offset = "0x95AD28", VA = "0x95AD28")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001F0A")]
	[Address(RVA = "0x95ACCC", Offset = "0x95ACCC", VA = "0x95ACCC")]
	private void ActivateForQuality(int qualityLevel)
	{
	}
}
