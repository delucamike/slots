using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x200079B")]
public abstract class BaseTemplatePanel : BasePanel
{
	[Token(Token = "0x200079C")]
	public enum TemplatePanelType
	{
		[Token(Token = "0x40027E6")]
		Popup,
		[Token(Token = "0x40027E7")]
		Toast,
		[Token(Token = "0x40027E8")]
		System
	}

	[Token(Token = "0x40027DD")]
	[FieldOffset(Offset = "0xA8")]
	public bool DisableOtherUI;

	[NonSerialized]
	[Token(Token = "0x40027DE")]
	[FieldOffset(Offset = "0xA9")]
	[HideInInspector]
	public bool IsClosing;

	[NonSerialized]
	[Token(Token = "0x40027DF")]
	[FieldOffset(Offset = "0xAA")]
	[HideInInspector]
	public bool IsBackButtonClosable;

	[Token(Token = "0x40027E0")]
	[FieldOffset(Offset = "0xAC")]
	public TemplatePanelType PanelType;

	[Token(Token = "0x40027E1")]
	[FieldOffset(Offset = "0xB0")]
	public UnityEvent OnShow;

	[Token(Token = "0x40027E2")]
	[FieldOffset(Offset = "0xB8")]
	public UnityEvent OnHide;

	[Token(Token = "0x40027E3")]
	[FieldOffset(Offset = "0xC0")]
	public bool ShouldBeRemovedFromQueue;

	[Token(Token = "0x40027E4")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A850", Offset = "0x84A850")]
	private static UnityAction _003C_003Ef__am_0024cache0;

	[Token(Token = "0x6002B76")]
	[Address(RVA = "0x1911FC8", Offset = "0x1911FC8", VA = "0x1911FC8")]
	protected BaseTemplatePanel()
	{
	}

	[Token(Token = "0x6002B77")]
	[Address(RVA = "0x19127BC", Offset = "0x19127BC", VA = "0x19127BC")]
	public void ShowPanel()
	{
	}

	[Token(Token = "0x6002B78")]
	[Address(RVA = "0x191289C", Offset = "0x191289C", VA = "0x191289C")]
	public void HidePanel(bool deletePanel = true)
	{
	}

	[Token(Token = "0x6002B79")]
	[Address(RVA = "0x1912A14", Offset = "0x1912A14", VA = "0x1912A14", Slot = "6")]
	protected override KeyboardManager.Action GetBackKeyboardAction()
	{
		return null;
	}

	[Token(Token = "0x6002B7A")]
	[Address(RVA = "0x1912AE8", Offset = "0x1912AE8", VA = "0x1912AE8", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6002B7B")]
	[Address(RVA = "0x1912B04", Offset = "0x1912B04", VA = "0x1912B04")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A860", Offset = "0x84A860")]
	private static void _003CGetBackKeyboardAction_003Em__0()
	{
	}
}
