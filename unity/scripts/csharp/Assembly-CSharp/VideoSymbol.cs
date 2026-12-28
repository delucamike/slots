using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200055F")]
public class VideoSymbol : MonoBehaviour
{
	[Token(Token = "0x4001F5C")]
	[FieldOffset(Offset = "0x18")]
	public VideoBroadcaster.Video Clip;

	[Token(Token = "0x4001F5D")]
	[FieldOffset(Offset = "0x30")]
	public Renderer VideoRenderer;

	[Token(Token = "0x4001F5E")]
	[FieldOffset(Offset = "0x38")]
	private int _numberOfHits;

	[Token(Token = "0x6002054")]
	[Address(RVA = "0x9D4CE4", Offset = "0x9D4CE4", VA = "0x9D4CE4")]
	public VideoSymbol()
	{
	}

	[Token(Token = "0x6002055")]
	[Address(RVA = "0x9D4CEC", Offset = "0x9D4CEC", VA = "0x9D4CEC")]
	private void Start()
	{
	}

	[Token(Token = "0x6002056")]
	[Address(RVA = "0x9D4D38", Offset = "0x9D4D38", VA = "0x9D4D38")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6002057")]
	[Address(RVA = "0x9D4E9C", Offset = "0x9D4E9C", VA = "0x9D4E9C")]
	private void OnHit(string id, int reel)
	{
	}

	[Token(Token = "0x6002058")]
	[Address(RVA = "0x9D4FD8", Offset = "0x9D4FD8", VA = "0x9D4FD8")]
	private void OnRevert()
	{
	}

	[Token(Token = "0x6002059")]
	[Address(RVA = "0x9D4FE8", Offset = "0x9D4FE8", VA = "0x9D4FE8")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x600205A")]
	[Address(RVA = "0x9D5034", Offset = "0x9D5034", VA = "0x9D5034")]
	private void OnSuccess(Material videoMat)
	{
	}

	[Token(Token = "0x600205B")]
	[Address(RVA = "0x9D4CF0", Offset = "0x9D4CF0", VA = "0x9D4CF0")]
	private void OnFail()
	{
	}
}
