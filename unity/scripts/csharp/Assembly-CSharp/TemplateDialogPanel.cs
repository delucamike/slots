using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200079D")]
public class TemplateDialogPanel : BaseTemplatePanel
{
	[Token(Token = "0x200079E")]
	public enum ButtonType
	{
		[Token(Token = "0x40027F3")]
		Grey,
		[Token(Token = "0x40027F4")]
		Yellow,
		[Token(Token = "0x40027F5")]
		Orange
	}

	[Token(Token = "0x200079F")]
	private delegate void Function();

	[Token(Token = "0x40027E9")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private Transform _horizontalButtonContainer;

	[Token(Token = "0x40027EA")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private Transform _verticalButtonContainer;

	[Token(Token = "0x40027EB")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private Text _popupTitle;

	[Token(Token = "0x40027EC")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	private Text _messageText;

	[Token(Token = "0x40027ED")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	private Button _prefabGreyButton;

	[Token(Token = "0x40027EE")]
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	private Button _prefabYellowButton;

	[Token(Token = "0x40027EF")]
	[FieldOffset(Offset = "0xF8")]
	[SerializeField]
	private Button _prefabOrangeButton;

	[Token(Token = "0x40027F0")]
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	private Button _closeButton;

	[Token(Token = "0x40027F1")]
	[FieldOffset(Offset = "0x108")]
	private Action _androidBackAction;

	[Token(Token = "0x6002B7C")]
	[Address(RVA = "0xA556E0", Offset = "0xA556E0", VA = "0xA556E0")]
	public TemplateDialogPanel()
	{
	}

	[Token(Token = "0x6002B7D")]
	[Address(RVA = "0xA556E8", Offset = "0xA556E8", VA = "0xA556E8", Slot = "20")]
	public virtual TemplateDialogPanel AddCancel(string buttonName)
	{
		return null;
	}

	[Token(Token = "0x6002B7E")]
	[Address(RVA = "0xA5572C", Offset = "0xA5572C", VA = "0xA5572C")]
	public void OnEnable()
	{
	}

	[Token(Token = "0x6002B7F")]
	[Address(RVA = "0xA55774", Offset = "0xA55774", VA = "0xA55774", Slot = "21")]
	public virtual TemplateDialogPanel AddAndroidBackButton(Action action)
	{
		return null;
	}

	[Token(Token = "0x6002B80")]
	[Address(RVA = "0xA5577C", Offset = "0xA5577C", VA = "0xA5577C", Slot = "22")]
	public virtual TemplateDialogPanel AddButton(Action action, string buttonName, bool dismiss, ButtonType buttonType = ButtonType.Grey)
	{
		return null;
	}

	[Token(Token = "0x6002B81")]
	[Address(RVA = "0xA55C24", Offset = "0xA55C24", VA = "0xA55C24", Slot = "23")]
	public virtual TemplateDialogPanel AddTitle(string title)
	{
		return null;
	}

	[Token(Token = "0x6002B82")]
	[Address(RVA = "0xA55C8C", Offset = "0xA55C8C", VA = "0xA55C8C", Slot = "24")]
	public virtual TemplateDialogPanel AddTextBox(string message)
	{
		return null;
	}

	[Token(Token = "0x6002B83")]
	[Address(RVA = "0xA55CDC", Offset = "0xA55CDC", VA = "0xA55CDC", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6002B84")]
	[Address(RVA = "0xA55D00", Offset = "0xA55D00", VA = "0xA55D00", Slot = "25")]
	public virtual TemplateDialogPanel SetBackButtonClosable(bool closable)
	{
		return null;
	}
}
