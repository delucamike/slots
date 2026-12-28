using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000156")]
public class ParallaxSystem : MonoBehaviour
{
	[Token(Token = "0x400060A")]
	[FieldOffset(Offset = "0x18")]
	public RectTransform ContentRect;

	[Token(Token = "0x400060B")]
	[FieldOffset(Offset = "0x20")]
	public float MaxZ;

	[Token(Token = "0x400060C")]
	[FieldOffset(Offset = "0x24")]
	private float _prevXPosition;

	[Token(Token = "0x400060D")]
	[FieldOffset(Offset = "0x28")]
	private List<Transform> _layers;

	[Token(Token = "0x60006B0")]
	[Address(RVA = "0x186443C", Offset = "0x186443C", VA = "0x186443C")]
	public ParallaxSystem()
	{
	}

	[Token(Token = "0x60006B1")]
	[Address(RVA = "0x18644B4", Offset = "0x18644B4", VA = "0x18644B4")]
	private void Awake()
	{
	}

	[Token(Token = "0x60006B2")]
	[Address(RVA = "0x18645E8", Offset = "0x18645E8", VA = "0x18645E8")]
	public void MoveParallax()
	{
	}
}
