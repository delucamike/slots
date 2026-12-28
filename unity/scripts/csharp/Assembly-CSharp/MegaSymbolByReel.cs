using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000268")]
public class MegaSymbolByReel : MonoBehaviour
{
	[Token(Token = "0x4000DAF")]
	[FieldOffset(Offset = "0x18")]
	public int reelId;

	[Token(Token = "0x4000DB0")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Transform _rootTransform;

	[Token(Token = "0x4000DB1")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Color _frameColor;

	[Token(Token = "0x4000DB2")]
	[FieldOffset(Offset = "0x38")]
	private MegaSymbol _megaSymbol;

	[Token(Token = "0x170001A3")]
	public Color FrameColor
	{
		[Token(Token = "0x6000F13")]
		[Address(RVA = "0x194D484", Offset = "0x194D484", VA = "0x194D484")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000F12")]
	[Address(RVA = "0x194D47C", Offset = "0x194D47C", VA = "0x194D47C")]
	public MegaSymbolByReel()
	{
	}

	[Token(Token = "0x6000F14")]
	[Address(RVA = "0x194D490", Offset = "0x194D490", VA = "0x194D490")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000F15")]
	[Address(RVA = "0x194D5B4", Offset = "0x194D5B4", VA = "0x194D5B4")]
	private void OnInitlize()
	{
	}
}
