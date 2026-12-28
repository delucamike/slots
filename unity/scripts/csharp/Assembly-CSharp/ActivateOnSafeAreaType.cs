using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000145")]
[ExecuteInEditMode]
public class ActivateOnSafeAreaType : MonoBehaviour
{
	[Token(Token = "0x40005A9")]
	[FieldOffset(Offset = "0x18")]
	public bool EditorOnly;

	[Token(Token = "0x40005AA")]
	[FieldOffset(Offset = "0x1C")]
	public UIManager.SafeAreaType type;

	[Token(Token = "0x40005AB")]
	[FieldOffset(Offset = "0x20")]
	public GameObject targetObject;

	[Token(Token = "0x40005AC")]
	[FieldOffset(Offset = "0x28")]
	private UIManager.SafeAreaType _currentType;

	[Token(Token = "0x6000661")]
	[Address(RVA = "0x1976AF8", Offset = "0x1976AF8", VA = "0x1976AF8")]
	public ActivateOnSafeAreaType()
	{
	}

	[Token(Token = "0x6000662")]
	[Address(RVA = "0x1976B00", Offset = "0x1976B00", VA = "0x1976B00")]
	private void Start()
	{
	}

	[Token(Token = "0x6000663")]
	[Address(RVA = "0x1976BFC", Offset = "0x1976BFC", VA = "0x1976BFC")]
	private void Update()
	{
	}

	[Token(Token = "0x6000664")]
	[Address(RVA = "0x1976BB4", Offset = "0x1976BB4", VA = "0x1976BB4")]
	private void SetCurrentType(UIManager.SafeAreaType currentType)
	{
	}
}
