using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200034D")]
public class MeshLine : Image, IMeshModifier
{
	[Token(Token = "0x4001406")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
	public List<LinePoint> points;

	[Token(Token = "0x4001407")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
	public float width;

	[Token(Token = "0x4001408")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xEC")]
	[Attribute(Name = "RangeAttribute", RVA = "0x834E38", Offset = "0x834E38")]
	public int divideCount;

	[Token(Token = "0x4001409")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
	public bool useGradient;

	[Token(Token = "0x400140A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
	public Gradient gradient;

	[Token(Token = "0x400140B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x100")]
	public bool fillLineJoint;

	[Token(Token = "0x400140C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x104")]
	public float fillDivideAngle;

	[Token(Token = "0x400140D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x108")]
	public bool roundEdge;

	[Token(Token = "0x400140E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10C")]
	public int roundEdgePolygonCount;

	[Token(Token = "0x400140F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x110")]
	[Attribute(Name = "RangeAttribute", RVA = "0x834E54", Offset = "0x834E54")]
	[SerializeField]
	private float m_lengthRatio;

	[Token(Token = "0x17000238")]
	public float lineLength
	{
		[Token(Token = "0x60014FD")]
		[Address(RVA = "0x189E5A8", Offset = "0x189E5A8", VA = "0x189E5A8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000239")]
	public float lengthRatio
	{
		[Token(Token = "0x60014FE")]
		[Address(RVA = "0x189E6F4", Offset = "0x189E6F4", VA = "0x189E6F4")]
		get
		{
			return default;
		}
		[Token(Token = "0x60014FF")]
		[Address(RVA = "0x189E6FC", Offset = "0x189E6FC", VA = "0x189E6FC")]
		set
		{
		}
	}

	[Token(Token = "0x60014FC")]
	[Address(RVA = "0x189E4F4", Offset = "0x189E4F4", VA = "0x189E4F4")]
	public MeshLine()
	{
	}

	[Token(Token = "0x6001500")]
	[Address(RVA = "0x189E710", Offset = "0x189E710", VA = "0x189E710", Slot = "88")]
	public void ModifyMesh(VertexHelper vh)
	{
	}

	[Token(Token = "0x6001501")]
	[Address(RVA = "0x189E800", Offset = "0x189E800", VA = "0x189E800", Slot = "87")]
	public void ModifyMesh(Mesh mesh)
	{
	}

	[Token(Token = "0x6001502")]
	[Address(RVA = "0x189E714", Offset = "0x189E714", VA = "0x189E714")]
	private void EditMesh(VertexHelper vh)
	{
	}

	[Token(Token = "0x6001503")]
	[Address(RVA = "0x189EAAC", Offset = "0x189EAAC", VA = "0x189EAAC")]
	private UIVertex[] DrawLine(int index, VertexHelper vh, [Optional] UIVertex[] prvLineVert)
	{
		return null;
	}

	[Token(Token = "0x6001504")]
	[Address(RVA = "0x18A0718", Offset = "0x18A0718", VA = "0x18A0718")]
	private void FillJoint(VertexHelper vh, UIVertex vp0, UIVertex vp1, UIVertex[] prvLineVert, Color color)
	{
	}

	[Token(Token = "0x6001505")]
	[Address(RVA = "0x18A00C0", Offset = "0x18A00C0", VA = "0x18A00C0")]
	private UIVertex[] MakeQuad(VertexHelper vh, Vector3 p0, Vector3 p1, Color c0, Color c1, [Optional] UIVertex[] prvVert)
	{
		return null;
	}

	[Token(Token = "0x6001506")]
	[Address(RVA = "0x18A0D44", Offset = "0x18A0D44", VA = "0x18A0D44")]
	private Vector2 EvaluatePoint(LinePoint p0, LinePoint p1, float t)
	{
		return default;
	}

	[Token(Token = "0x6001507")]
	[Address(RVA = "0x189FB2C", Offset = "0x189FB2C", VA = "0x189FB2C")]
	private Vector2 EvaluatePoint(int index, float t)
	{
		return default;
	}

	[Token(Token = "0x6001508")]
	[Address(RVA = "0x18A10B4", Offset = "0x18A10B4", VA = "0x18A10B4")]
	private Vector2 GetDerivative(LinePoint p0, LinePoint p1, float t)
	{
		return default;
	}

	[Token(Token = "0x6001509")]
	[Address(RVA = "0x189EA70", Offset = "0x189EA70", VA = "0x189EA70")]
	private bool CheckLength(float currentLength)
	{
		return default;
	}

	[Token(Token = "0x600150A")]
	[Address(RVA = "0x189E93C", Offset = "0x189E93C", VA = "0x189E93C")]
	private float GetLength(int index)
	{
		return default;
	}

	[Token(Token = "0x600150B")]
	[Address(RVA = "0x18A1384", Offset = "0x18A1384", VA = "0x18A1384")]
	public Vector2 GetPoint(int index, int curveIndex)
	{
		return default;
	}

	[Token(Token = "0x600150C")]
	[Address(RVA = "0x189F82C", Offset = "0x189F82C", VA = "0x189F82C")]
	public bool IsCurve(int index)
	{
		return default;
	}

	[Token(Token = "0x600150D")]
	[Address(RVA = "0x189FBD4", Offset = "0x189FBD4", VA = "0x189FBD4")]
	public void DrawRoundEdge(VertexHelper vh, Vector2 p0, Vector2 p1, Color color)
	{
	}
}
