using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002CF")]
public class MegaSymbolColorFrame : MonoBehaviour
{
	[Token(Token = "0x40010CE")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Transform _frameBonusTransform;

	[Token(Token = "0x40010CF")]
	[FieldOffset(Offset = "0x20")]
	private MegaSymbolController _megaSymBolController;

	[Token(Token = "0x6001166")]
	[Address(RVA = "0x194D6FC", Offset = "0x194D6FC", VA = "0x194D6FC")]
	public MegaSymbolColorFrame()
	{
	}

	[Token(Token = "0x6001167")]
	[Address(RVA = "0x194D704", Offset = "0x194D704", VA = "0x194D704")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001168")]
	[Address(RVA = "0x194D75C", Offset = "0x194D75C", VA = "0x194D75C")]
	public void SetColorByMegaSymbol()
	{
	}
}
