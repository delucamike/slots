using System;
using System.Collections.Generic;
using FullSerializer.Internal.DirectConverters;
using Il2CppDummyDll;

namespace FullSerializer;

[Token(Token = "0x2000017")]
public class fsConverterRegistrar
{
	[Token(Token = "0x4000014")]
	[FieldOffset(Offset = "0x0")]
	public static AnimationCurve_DirectConverter Register_AnimationCurve_DirectConverter;

	[Token(Token = "0x4000015")]
	[FieldOffset(Offset = "0x8")]
	public static Bounds_DirectConverter Register_Bounds_DirectConverter;

	[Token(Token = "0x4000016")]
	[FieldOffset(Offset = "0x10")]
	public static Gradient_DirectConverter Register_Gradient_DirectConverter;

	[Token(Token = "0x4000017")]
	[FieldOffset(Offset = "0x18")]
	public static GUIStyle_DirectConverter Register_GUIStyle_DirectConverter;

	[Token(Token = "0x4000018")]
	[FieldOffset(Offset = "0x20")]
	public static GUIStyleState_DirectConverter Register_GUIStyleState_DirectConverter;

	[Token(Token = "0x4000019")]
	[FieldOffset(Offset = "0x28")]
	public static Keyframe_DirectConverter Register_Keyframe_DirectConverter;

	[Token(Token = "0x400001A")]
	[FieldOffset(Offset = "0x30")]
	public static LayerMask_DirectConverter Register_LayerMask_DirectConverter;

	[Token(Token = "0x400001B")]
	[FieldOffset(Offset = "0x38")]
	public static Rect_DirectConverter Register_Rect_DirectConverter;

	[Token(Token = "0x400001C")]
	[FieldOffset(Offset = "0x40")]
	public static RectOffset_DirectConverter Register_RectOffset_DirectConverter;

	[Token(Token = "0x400001D")]
	[FieldOffset(Offset = "0x48")]
	public static List<Type> Converters;

	[Token(Token = "0x6000072")]
	[Address(RVA = "0xD21384", Offset = "0xD21384", VA = "0xD21384")]
	static fsConverterRegistrar()
	{
	}

	[Token(Token = "0x6000073")]
	[Address(RVA = "0xD21A2C", Offset = "0xD21A2C", VA = "0xD21A2C")]
	public fsConverterRegistrar()
	{
	}
}
