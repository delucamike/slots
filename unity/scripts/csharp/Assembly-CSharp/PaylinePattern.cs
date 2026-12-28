using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200053C")]
[Attribute(Name = "RequireComponent", RVA = "0x843060", Offset = "0x843060")]
public class PaylinePattern : MonoBehaviour
{
	[Token(Token = "0x4001EA8")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Image _referenceImage;

	[Token(Token = "0x4001EA9")]
	[FieldOffset(Offset = "0x20")]
	private GridLayoutGroup _grid;

	[Token(Token = "0x4001EAA")]
	[FieldOffset(Offset = "0x28")]
	private List<Image> _patternImagesPool;

	[Token(Token = "0x170002D0")]
	private List<Image> PatternImagesPool
	{
		[Token(Token = "0x6001FC6")]
		[Address(RVA = "0x186B49C", Offset = "0x186B49C", VA = "0x186B49C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001FC5")]
	[Address(RVA = "0x186B494", Offset = "0x186B494", VA = "0x186B494")]
	public PaylinePattern()
	{
	}

	[Token(Token = "0x6001FC7")]
	[Address(RVA = "0x186B510", Offset = "0x186B510", VA = "0x186B510")]
	public void UpdatePattern(PaylinesSectionVisuals.PaylineMatrixData matrixData)
	{
	}

	[Token(Token = "0x6001FC8")]
	[Address(RVA = "0x186B83C", Offset = "0x186B83C", VA = "0x186B83C")]
	private Image UnpoolPatternImage()
	{
		return null;
	}

	[Token(Token = "0x6001FC9")]
	[Address(RVA = "0x186BACC", Offset = "0x186BACC", VA = "0x186BACC")]
	private void PoolPatternImage(Image image)
	{
	}

	[Token(Token = "0x6001FCA")]
	[Address(RVA = "0x186BB14", Offset = "0x186BB14", VA = "0x186BB14")]
	public void HandlePoolRequest()
	{
	}
}
