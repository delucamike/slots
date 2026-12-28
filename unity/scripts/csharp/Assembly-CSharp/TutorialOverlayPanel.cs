using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200047A")]
[ExecuteInEditMode]
public class TutorialOverlayPanel : BasePanel<TutorialOverlayPanel>
{
	[Token(Token = "0x4001B77")]
	[FieldOffset(Offset = "0xA8")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x83E450", Offset = "0x83E450")]
	[SerializeField]
	private Camera _camera;

	[Token(Token = "0x4001B78")]
	[FieldOffset(Offset = "0xB0")]
	[SerializeField]
	private GameObject _gameObject;

	[Token(Token = "0x4001B79")]
	[FieldOffset(Offset = "0xB8")]
	[SerializeField]
	private Vector2 _offset;

	[Token(Token = "0x4001B7A")]
	[FieldOffset(Offset = "0xC0")]
	[SerializeField]
	private RectTransform _mainRectranform;

	[Token(Token = "0x4001B7B")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private RectTransform _left;

	[Token(Token = "0x4001B7C")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private RectTransform _right;

	[Token(Token = "0x4001B7D")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private RectTransform _top;

	[Token(Token = "0x4001B7E")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	private RectTransform _bottom;

	[Token(Token = "0x4001B7F")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	private RectTransform _focus;

	[Token(Token = "0x4001B80")]
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	private RectTransform _focusTop;

	[Token(Token = "0x4001B81")]
	[FieldOffset(Offset = "0xF8")]
	[SerializeField]
	private RectTransform _focusBot;

	[Token(Token = "0x4001B82")]
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	private RectTransform _focusLeft;

	[Token(Token = "0x4001B83")]
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	private RectTransform _focusRight;

	[Token(Token = "0x4001B84")]
	[FieldOffset(Offset = "0x110")]
	[SerializeField]
	private float _sizePicture;

	[Token(Token = "0x4001B85")]
	[FieldOffset(Offset = "0x114")]
	private float percentageToDisable;

	[Token(Token = "0x4001B86")]
	[FieldOffset(Offset = "0x118")]
	private float sizeToDisable;

	[Token(Token = "0x4001B87")]
	[FieldOffset(Offset = "0x120")]
	private RectTransform mainCanvas;

	[Token(Token = "0x4001B88")]
	[FieldOffset(Offset = "0x128")]
	private bool firstUpdateTrigger;

	[Token(Token = "0x4001B89")]
	[FieldOffset(Offset = "0x130")]
	public Action OnUpdatePostionDone;

	[Token(Token = "0x4001B8A")]
	[FieldOffset(Offset = "0x138")]
	[SerializeField]
	private Vector3 savedPos;

	[Token(Token = "0x6001C40")]
	[Address(RVA = "0x8D8214", Offset = "0x8D8214", VA = "0x8D8214")]
	public TutorialOverlayPanel()
	{
	}

	[Token(Token = "0x6001C41")]
	[Address(RVA = "0x8D82A8", Offset = "0x8D82A8", VA = "0x8D82A8", Slot = "8")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6001C42")]
	[Address(RVA = "0x8D7CF8", Offset = "0x8D7CF8", VA = "0x8D7CF8")]
	public void Initialise(GameObject focus, Camera camera, Vector2 offset, float size)
	{
	}

	[Token(Token = "0x6001C43")]
	[Address(RVA = "0x8D8344", Offset = "0x8D8344", VA = "0x8D8344")]
	private void Update()
	{
	}

	[Token(Token = "0x6001C44")]
	[Address(RVA = "0x8D8348", Offset = "0x8D8348", VA = "0x8D8348")]
	private void UpdatePositionCanvas()
	{
	}
}
