using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000244")]
public class SymbolColorSwitcher : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000245")]
	private class SymbolColor
	{
		[Token(Token = "0x4000CDC")]
		[FieldOffset(Offset = "0x10")]
		public string ColorId;

		[Token(Token = "0x4000CDD")]
		[FieldOffset(Offset = "0x18")]
		public Color TextColor;

		[Token(Token = "0x4000CDE")]
		[FieldOffset(Offset = "0x28")]
		public Color OutlineColor;

		[Token(Token = "0x4000CDF")]
		[FieldOffset(Offset = "0x38")]
		public Color ShadowColor;

		[Token(Token = "0x6000E51")]
		[Address(RVA = "0xA48EA4", Offset = "0xA48EA4", VA = "0xA48EA4")]
		public SymbolColor()
		{
		}
	}

	[Token(Token = "0x4000CD8")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Text _text;

	[Token(Token = "0x4000CD9")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Outline _outline;

	[Token(Token = "0x4000CDA")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Shadow _shadow;

	[Token(Token = "0x4000CDB")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private List<SymbolColor> symbolColors;

	[Token(Token = "0x6000E4F")]
	[Address(RVA = "0xA48BC4", Offset = "0xA48BC4", VA = "0xA48BC4")]
	public SymbolColorSwitcher()
	{
	}

	[Token(Token = "0x6000E50")]
	[Address(RVA = "0xA48BCC", Offset = "0xA48BCC", VA = "0xA48BCC")]
	public void ChangeToColor(string colorId)
	{
	}
}
