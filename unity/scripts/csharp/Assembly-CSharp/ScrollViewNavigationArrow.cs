using System.Collections;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20003F1")]
public class ScrollViewNavigationArrow : MonoBehaviour
{
	[Token(Token = "0x4001776")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private GameObject _leftArrowButton;

	[Token(Token = "0x4001777")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private GameObject _rightArrowButton;

	[Token(Token = "0x4001778")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private RectTransform _scrollContentRectTransform;

	[Token(Token = "0x4001779")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private RectTransform _scrollViewportRectTransform;

	[Token(Token = "0x400177A")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private float _scrollSpeed;

	[Token(Token = "0x400177B")]
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	private bool _scrollViewMiddleCentered;

	[Token(Token = "0x400177C")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private KeyboardMapping _keyboardReference;

	[Token(Token = "0x400177D")]
	[FieldOffset(Offset = "0x48")]
	[Attribute(Name = "SpaceAttribute", RVA = "0x8387DC", Offset = "0x8387DC")]
	[SerializeField]
	[Attribute(Name = "TooltipAttribute", RVA = "0x8387DC", Offset = "0x8387DC")]
	private bool _snapToElements;

	[Token(Token = "0x400177E")]
	[FieldOffset(Offset = "0x4C")]
	[SerializeField]
	private float _snapDelay;

	[Token(Token = "0x400177F")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private GameObject[] _gameObjectsList;

	[Token(Token = "0x4001780")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	[Attribute(Name = "TooltipAttribute", RVA = "0x838858", Offset = "0x838858")]
	private ScrollRect _scrollObject;

	[Token(Token = "0x4001781")]
	[FieldOffset(Offset = "0x60")]
	public IList ElementList;

	[Token(Token = "0x6001878")]
	[Address(RVA = "0x969054", Offset = "0x969054", VA = "0x969054")]
	public ScrollViewNavigationArrow()
	{
	}
}
