using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x200034C")]
public class LinePoint
{
	[Token(Token = "0x4001401")]
	[FieldOffset(Offset = "0x10")]
	public Vector2 point;

	[Token(Token = "0x4001402")]
	[FieldOffset(Offset = "0x18")]
	public bool isNextCurve;

	[Token(Token = "0x4001403")]
	[FieldOffset(Offset = "0x1C")]
	public Vector2 nextCurveOffset;

	[Token(Token = "0x4001404")]
	[FieldOffset(Offset = "0x24")]
	public bool isPrvCurve;

	[Token(Token = "0x4001405")]
	[FieldOffset(Offset = "0x28")]
	public Vector2 prvCurveOffset;

	[Token(Token = "0x17000236")]
	public Vector2 nextCurvePoint
	{
		[Token(Token = "0x60014F8")]
		[Address(RVA = "0x914434", Offset = "0x914434", VA = "0x914434")]
		get
		{
			return default;
		}
		[Token(Token = "0x60014F9")]
		[Address(RVA = "0x9144C4", Offset = "0x9144C4", VA = "0x9144C4")]
		set
		{
		}
	}

	[Token(Token = "0x17000237")]
	public Vector2 prvCurvePoint
	{
		[Token(Token = "0x60014FA")]
		[Address(RVA = "0x914560", Offset = "0x914560", VA = "0x914560")]
		get
		{
			return default;
		}
		[Token(Token = "0x60014FB")]
		[Address(RVA = "0x9145F0", Offset = "0x9145F0", VA = "0x9145F0")]
		set
		{
		}
	}

	[Token(Token = "0x60014F7")]
	[Address(RVA = "0x9143FC", Offset = "0x9143FC", VA = "0x9143FC")]
	public LinePoint(Vector2 pt)
	{
	}
}
