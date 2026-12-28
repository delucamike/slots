using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Bhvr;

[Token(Token = "0x20005D4")]
public class DebugConstant
{
	[Token(Token = "0x20005D5")]
	public enum TextColor
	{
		[Token(Token = "0x40021C2")]
		aqua,
		[Token(Token = "0x40021C3")]
		black,
		[Token(Token = "0x40021C4")]
		blue,
		[Token(Token = "0x40021C5")]
		brown,
		[Token(Token = "0x40021C6")]
		cyan,
		[Token(Token = "0x40021C7")]
		darkblue,
		[Token(Token = "0x40021C8")]
		fuchsia,
		[Token(Token = "0x40021C9")]
		green,
		[Token(Token = "0x40021CA")]
		grey,
		[Token(Token = "0x40021CB")]
		lightblue,
		[Token(Token = "0x40021CC")]
		lime,
		[Token(Token = "0x40021CD")]
		magenta,
		[Token(Token = "0x40021CE")]
		maroon,
		[Token(Token = "0x40021CF")]
		navy,
		[Token(Token = "0x40021D0")]
		olive,
		[Token(Token = "0x40021D1")]
		orange,
		[Token(Token = "0x40021D2")]
		purple,
		[Token(Token = "0x40021D3")]
		red,
		[Token(Token = "0x40021D4")]
		silver,
		[Token(Token = "0x40021D5")]
		teal,
		[Token(Token = "0x40021D6")]
		white,
		[Token(Token = "0x40021D7")]
		yellow
	}

	[Token(Token = "0x20005D6")]
	public enum TextStyle
	{
		[Token(Token = "0x40021D9")]
		Standard,
		[Token(Token = "0x40021DA")]
		Big,
		[Token(Token = "0x40021DB")]
		Title,
		[Token(Token = "0x40021DC")]
		TitleBig,
		[Token(Token = "0x40021DD")]
		Small
	}

	[Token(Token = "0x20005D7")]
	public enum WarningLevel
	{
		[Token(Token = "0x40021DF")]
		Log,
		[Token(Token = "0x40021E0")]
		Warning,
		[Token(Token = "0x40021E1")]
		Error,
		[Token(Token = "0x40021E2")]
		Exception
	}

	[Token(Token = "0x20005D8")]
	public class ColorData
	{
		[Token(Token = "0x40021E3")]
		[FieldOffset(Offset = "0x10")]
		public TextColor CategoryColor;

		[Token(Token = "0x40021E4")]
		[FieldOffset(Offset = "0x14")]
		public Color Color;

		[Token(Token = "0x60021A3")]
		[Address(RVA = "0x191A6BC", Offset = "0x191A6BC", VA = "0x191A6BC")]
		public ColorData(TextColor categoryColor, Color color)
		{
		}
	}

	[Token(Token = "0x40021AB")]
	[FieldOffset(Offset = "0x0")]
	public static int siOSVersion;

	[Token(Token = "0x40021AC")]
	[FieldOffset(Offset = "0x8")]
	public static string sTag;

	[Token(Token = "0x40021AD")]
	[FieldOffset(Offset = "0x10")]
	public static string sTagLog;

	[Token(Token = "0x40021AE")]
	[FieldOffset(Offset = "0x18")]
	public static string sTagWarning;

	[Token(Token = "0x40021AF")]
	[FieldOffset(Offset = "0x20")]
	public static string sTagError;

	[Token(Token = "0x40021B0")]
	[FieldOffset(Offset = "0x28")]
	public static string sTagException;

	[Token(Token = "0x40021B1")]
	[FieldOffset(Offset = "0x30")]
	public static string sTagToggle;

	[Token(Token = "0x40021B2")]
	[FieldOffset(Offset = "0x38")]
	public static Debug.ToggleLogStyle DefaultStyle;

	[Token(Token = "0x40021B3")]
	[FieldOffset(Offset = "0x40")]
	public static Debug.ToggleLogStyle TimedStyle;

	[Token(Token = "0x40021B4")]
	[FieldOffset(Offset = "0x48")]
	public static Debug.ToggleLogStyle Gameplay;

	[Token(Token = "0x40021B5")]
	[FieldOffset(Offset = "0x50")]
	public static Debug.ToggleLogStyle GameFlow;

	[Token(Token = "0x40021B6")]
	[FieldOffset(Offset = "0x58")]
	public static Debug.ToggleLogStyle Sound;

	[Token(Token = "0x40021B7")]
	[FieldOffset(Offset = "0x60")]
	public static Debug.ToggleLogStyle Network;

	[Token(Token = "0x40021B8")]
	[FieldOffset(Offset = "0x68")]
	public static Debug.ToggleLogStyle Event;

	[Token(Token = "0x40021B9")]
	[FieldOffset(Offset = "0x70")]
	public static Debug.ToggleLogStyle Backend;

	[Token(Token = "0x40021BA")]
	[FieldOffset(Offset = "0x78")]
	public static Debug.ToggleLogStyle Anim;

	[Token(Token = "0x40021BB")]
	[FieldOffset(Offset = "0x80")]
	public static Debug.ToggleLogStyle GameServices;

	[Token(Token = "0x40021BC")]
	[FieldOffset(Offset = "0x88")]
	public static Debug.ToggleLogStyle GDPR;

	[Token(Token = "0x40021BD")]
	[FieldOffset(Offset = "0x90")]
	public static Debug.ToggleLogStyle PlayerControl;

	[Token(Token = "0x40021BE")]
	[FieldOffset(Offset = "0x98")]
	public static Debug.ToggleLogStyle Timers;

	[Token(Token = "0x40021BF")]
	[FieldOffset(Offset = "0xA0")]
	public static Debug.ToggleLogStyle InterstitialAdsLog;

	[Token(Token = "0x40021C0")]
	[FieldOffset(Offset = "0xA8")]
	public static List<ColorData> ColorDataInfo;

	[Token(Token = "0x600219F")]
	[Address(RVA = "0x1919AD8", Offset = "0x1919AD8", VA = "0x1919AD8")]
	public DebugConstant()
	{
	}

	[Token(Token = "0x60021A0")]
	[Address(RVA = "0x1919AE0", Offset = "0x1919AE0", VA = "0x1919AE0")]
	public static Color GetColorFromCategoryColor(TextColor categoryColor)
	{
		return default;
	}

	[Token(Token = "0x60021A1")]
	[Address(RVA = "0x1919C94", Offset = "0x1919C94", VA = "0x1919C94")]
	public static void InitColorDataConstant()
	{
	}
}
