using AK.Wwise;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000A1F")]
[Attribute(Name = "AddComponentMenu", RVA = "0x85B640", Offset = "0x85B640")]
[DisallowMultipleComponent]
[Attribute(Name = "RequireComponent", RVA = "0x85B640", Offset = "0x85B640")]
public class AkSurfaceReflector : MonoBehaviour
{
	[Token(Token = "0x400333B")]
	[FieldOffset(Offset = "0x18")]
	public AcousticTexture AcousticTexture;

	[Token(Token = "0x400333C")]
	[FieldOffset(Offset = "0x20")]
	private MeshFilter MeshFilter;

	[Token(Token = "0x6004806")]
	[Address(RVA = "0x18C4B68", Offset = "0x18C4B68", VA = "0x18C4B68")]
	public AkSurfaceReflector()
	{
	}

	[Token(Token = "0x6004807")]
	[Address(RVA = "0x18C4B70", Offset = "0x18C4B70", VA = "0x18C4B70")]
	public static void AddGeometrySet(AcousticTexture acousticTexture, MeshFilter meshFilter)
	{
	}

	[Token(Token = "0x6004808")]
	[Address(RVA = "0x18C5B10", Offset = "0x18C5B10", VA = "0x18C5B10")]
	public static void RemoveGeometrySet(MeshFilter meshFilter)
	{
	}

	[Token(Token = "0x6004809")]
	[Address(RVA = "0x18C5BDC", Offset = "0x18C5BDC", VA = "0x18C5BDC")]
	private void Awake()
	{
	}

	[Token(Token = "0x600480A")]
	[Address(RVA = "0x18C5C34", Offset = "0x18C5C34", VA = "0x18C5C34")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x600480B")]
	[Address(RVA = "0x18C5C3C", Offset = "0x18C5C3C", VA = "0x18C5C3C")]
	private void OnDisable()
	{
	}
}
