using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;

[Token(Token = "0x2000494")]
public class ScrollViewDragListener : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IEndDragHandler, IEventSystemHandler
{
	[Token(Token = "0x4001C51")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83F5E0", Offset = "0x83F5E0")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83F5E0", Offset = "0x83F5E0")]
	private Action<PointerEventData> m_OnDragBegan;

	[Token(Token = "0x4001C52")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83F61C", Offset = "0x83F61C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83F61C", Offset = "0x83F61C")]
	private Action<PointerEventData> m_OnDragEnded;

	[Token(Token = "0x140000C6")]
	public event Action<PointerEventData> OnDragBegan
	{
		[Token(Token = "0x6001CD4")]
		[Address(RVA = "0x968B1C", Offset = "0x968B1C", VA = "0x968B1C")]
		add
		{
		}
		[Token(Token = "0x6001CD5")]
		[Address(RVA = "0x968C04", Offset = "0x968C04", VA = "0x968C04")]
		remove
		{
		}
	}

	[Token(Token = "0x140000C7")]
	public event Action<PointerEventData> OnDragEnded
	{
		[Token(Token = "0x6001CD6")]
		[Address(RVA = "0x968CEC", Offset = "0x968CEC", VA = "0x968CEC")]
		add
		{
		}
		[Token(Token = "0x6001CD7")]
		[Address(RVA = "0x968DD4", Offset = "0x968DD4", VA = "0x968DD4")]
		remove
		{
		}
	}

	[Token(Token = "0x6001CD3")]
	[Address(RVA = "0x968B14", Offset = "0x968B14", VA = "0x968B14")]
	public ScrollViewDragListener()
	{
	}

	[Token(Token = "0x6001CD8")]
	[Address(RVA = "0x968EBC", Offset = "0x968EBC", VA = "0x968EBC", Slot = "5")]
	public void OnBeginDrag(PointerEventData eventData)
	{
	}

	[Token(Token = "0x6001CD9")]
	[Address(RVA = "0x968F44", Offset = "0x968F44", VA = "0x968F44", Slot = "4")]
	public void OnPointerDown(PointerEventData eventData)
	{
	}

	[Token(Token = "0x6001CDA")]
	[Address(RVA = "0x968FCC", Offset = "0x968FCC", VA = "0x968FCC", Slot = "6")]
	public void OnEndDrag(PointerEventData eventData)
	{
	}
}
