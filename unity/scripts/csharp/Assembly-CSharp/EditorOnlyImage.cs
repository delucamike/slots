using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000146")]
[ExecuteInEditMode]
[Attribute(Name = "RequireComponent", RVA = "0x81E988", Offset = "0x81E988")]
public class EditorOnlyImage : MonoBehaviour
{
	[Token(Token = "0x40005AD")]
	[FieldOffset(Offset = "0x18")]
	public string ImageName;

	[Token(Token = "0x40005AE")]
	[FieldOffset(Offset = "0x20")]
	public UIManager.SafeAreaType Type;

	[Token(Token = "0x40005AF")]
	[FieldOffset(Offset = "0x24")]
	private UIManager.SafeAreaType _currentType;

	[Token(Token = "0x40005B0")]
	[FieldOffset(Offset = "0x28")]
	private Image _image;

	[Token(Token = "0x40005B1")]
	[FieldOffset(Offset = "0x30")]
	private Canvas _canvas;

	[Token(Token = "0x6000665")]
	[Address(RVA = "0x936B1C", Offset = "0x936B1C", VA = "0x936B1C")]
	public EditorOnlyImage()
	{
	}

	[Token(Token = "0x6000666")]
	[Address(RVA = "0x936B24", Offset = "0x936B24", VA = "0x936B24")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000667")]
	[Address(RVA = "0x936B94", Offset = "0x936B94", VA = "0x936B94")]
	private void Start()
	{
	}
}
