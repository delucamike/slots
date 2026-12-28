using System.Collections;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20003E9")]
public class CollectionsScrollViewNavigationArrow : MonoBehaviour
{
	[Token(Token = "0x4001725")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private GameObject _leftArrowButton;

	[Token(Token = "0x4001726")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private GameObject _rightArrowButton;

	[Token(Token = "0x4001727")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private RectTransform _scrollContentRectTransform;

	[Token(Token = "0x4001728")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private RectTransform _scrollViewportRectTransform;

	[Token(Token = "0x4001729")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private float _scrollSpeed;

	[Token(Token = "0x400172A")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private KeyboardMapping _keyboardReference;

	[Token(Token = "0x400172B")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private float _snapDelay;

	[Token(Token = "0x400172C")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private GameObject[] _gameObjectsList;

	[Token(Token = "0x400172D")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	[Attribute(Name = "TooltipAttribute", RVA = "0x83828C", Offset = "0x83828C")]
	private ScrollRect _scrollObject;

	[Token(Token = "0x400172E")]
	[FieldOffset(Offset = "0x60")]
	public IList ElementList;

	[Token(Token = "0x6001851")]
	[Address(RVA = "0x942464", Offset = "0x942464", VA = "0x942464")]
	public CollectionsScrollViewNavigationArrow()
	{
	}
}
