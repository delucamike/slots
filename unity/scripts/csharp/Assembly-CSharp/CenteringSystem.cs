using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200014B")]
public class CenteringSystem : MonoBehaviour
{
	[Token(Token = "0x40005C2")]
	[FieldOffset(Offset = "0x18")]
	public Transform SlotButtons;

	[Token(Token = "0x40005C3")]
	[FieldOffset(Offset = "0x20")]
	public RectTransform ViewPort;

	[Token(Token = "0x40005C4")]
	[FieldOffset(Offset = "0x28")]
	public GameObject DisableInput;

	[Token(Token = "0x40005C5")]
	[FieldOffset(Offset = "0x30")]
	public float normalizedPosition;

	[Token(Token = "0x40005C8")]
	[FieldOffset(Offset = "0x38")]
	private float _time;

	[Token(Token = "0x40005C9")]
	[FieldOffset(Offset = "0x40")]
	private ScrollRect _scrollView;

	[Token(Token = "0x40005CA")]
	[FieldOffset(Offset = "0x48")]
	private float _velocity;

	[Token(Token = "0x40005CB")]
	[FieldOffset(Offset = "0x4C")]
	private float _finalPosition;

	[Token(Token = "0x40005CC")]
	[FieldOffset(Offset = "0x50")]
	private bool _startMoving;

	[Token(Token = "0x40005CD")]
	[FieldOffset(Offset = "0x58")]
	private Action _onCentered;

	[Token(Token = "0x40005CE")]
	private const float kMinViewPortValue = 0.02f;

	[Token(Token = "0x40005CF")]
	private const float kMaxViewPortValue = 0.98f;

	[Token(Token = "0x170000B0")]
	[field: Token(Token = "0x40005C6")]
	[field: FieldOffset(Offset = "0x34")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81EA38", Offset = "0x81EA38")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81EA38", Offset = "0x81EA38")]
	public bool ViewportLeftEdge
	{
		[Token(Token = "0x6000676")]
		[Address(RVA = "0xA63CCC", Offset = "0xA63CCC", VA = "0xA63CCC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81EAB0", Offset = "0x81EAB0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000677")]
		[Address(RVA = "0xA63CD4", Offset = "0xA63CD4", VA = "0xA63CD4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81EAC0", Offset = "0x81EAC0")]
		set
		{
		}
	}

	[Token(Token = "0x170000B1")]
	[field: Token(Token = "0x40005C7")]
	[field: FieldOffset(Offset = "0x35")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81EA74", Offset = "0x81EA74")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81EA74", Offset = "0x81EA74")]
	public bool ViewportRightEdge
	{
		[Token(Token = "0x6000678")]
		[Address(RVA = "0xA63CE0", Offset = "0xA63CE0", VA = "0xA63CE0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81EAD0", Offset = "0x81EAD0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000679")]
		[Address(RVA = "0xA63CE8", Offset = "0xA63CE8", VA = "0xA63CE8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81EAE0", Offset = "0x81EAE0")]
		set
		{
		}
	}

	[Token(Token = "0x6000675")]
	[Address(RVA = "0xA63CC4", Offset = "0xA63CC4", VA = "0xA63CC4")]
	public CenteringSystem()
	{
	}

	[Token(Token = "0x600067A")]
	[Address(RVA = "0xA63CF4", Offset = "0xA63CF4", VA = "0xA63CF4")]
	private void Awake()
	{
	}

	[Token(Token = "0x600067B")]
	[Address(RVA = "0xA63D50", Offset = "0xA63D50", VA = "0xA63D50")]
	public void CenterOnObject(string slotId, float time, Action onCentered, bool forceNewMove)
	{
	}

	[Token(Token = "0x600067C")]
	[Address(RVA = "0xA64114", Offset = "0xA64114", VA = "0xA64114")]
	public void CenterOnObject(GameObject theCenter, float time, Action onCentered)
	{
	}

	[Token(Token = "0x600067D")]
	[Address(RVA = "0xA64378", Offset = "0xA64378", VA = "0xA64378")]
	private void Update()
	{
	}

	[Token(Token = "0x600067E")]
	[Address(RVA = "0xA63EC0", Offset = "0xA63EC0", VA = "0xA63EC0")]
	public float GetScrollViewNormalizePosition(string slotId)
	{
		return default;
	}

	[Token(Token = "0x600067F")]
	[Address(RVA = "0xA645D8", Offset = "0xA645D8", VA = "0xA645D8")]
	public float GetHorizontalNormalizedPosition()
	{
		return default;
	}
}
