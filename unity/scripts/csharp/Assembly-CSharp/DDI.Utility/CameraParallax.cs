using Il2CppDummyDll;
using UnityEngine;

namespace DDI.Utility;

[Token(Token = "0x20004EF")]
[ExecuteInEditMode]
public class CameraParallax : MonoBehaviour
{
	[Token(Token = "0x4001DF4")]
	[FieldOffset(Offset = "0x18")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x8425D0", Offset = "0x8425D0")]
	public bool useOrthographicMainCamera;

	[Token(Token = "0x4001DF5")]
	[FieldOffset(Offset = "0x20")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x842608", Offset = "0x842608")]
	public Camera mainCamera;

	[Token(Token = "0x4001DF6")]
	[FieldOffset(Offset = "0x28")]
	public Camera farCamera;

	[Token(Token = "0x4001DF7")]
	[FieldOffset(Offset = "0x30")]
	public Camera nearCamera;

	[Token(Token = "0x6001ED1")]
	[Address(RVA = "0x9595D4", Offset = "0x9595D4", VA = "0x9595D4")]
	public CameraParallax()
	{
	}

	[Token(Token = "0x6001ED2")]
	[Address(RVA = "0x9595E4", Offset = "0x9595E4", VA = "0x9595E4")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6001ED3")]
	[Address(RVA = "0x959ACC", Offset = "0x959ACC", VA = "0x959ACC")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x6001ED4")]
	[Address(RVA = "0x9595E8", Offset = "0x9595E8", VA = "0x9595E8")]
	public void InitCameras()
	{
	}

	[Token(Token = "0x6001ED5")]
	[Address(RVA = "0x959AD0", Offset = "0x959AD0", VA = "0x959AD0")]
	public void UpdateCameras()
	{
	}
}
