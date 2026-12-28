using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000336")]
public class VisualPaytableController : MonoBehaviour
{
	[Token(Token = "0x400132A")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private SlotPaytableUtility _visualPaytablePrefab;

	[Token(Token = "0x400132B")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private SpinController _referenceSpinController;

	[Token(Token = "0x400132C")]
	[FieldOffset(Offset = "0x28")]
	private SlotPaytableUtility _visualPaytable;

	[Token(Token = "0x400132D")]
	[FieldOffset(Offset = "0x30")]
	private OptionsPanel _optionsPanel;

	[Token(Token = "0x6001435")]
	[Address(RVA = "0x9D788C", Offset = "0x9D788C", VA = "0x9D788C")]
	public VisualPaytableController()
	{
	}

	[Token(Token = "0x6001436")]
	[Address(RVA = "0x9D7894", Offset = "0x9D7894", VA = "0x9D7894")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001437")]
	[Address(RVA = "0x9D7A48", Offset = "0x9D7A48", VA = "0x9D7A48")]
	private void Start()
	{
	}

	[Token(Token = "0x6001438")]
	[Address(RVA = "0x9D7BE0", Offset = "0x9D7BE0", VA = "0x9D7BE0")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001439")]
	[Address(RVA = "0x9D7D70", Offset = "0x9D7D70", VA = "0x9D7D70")]
	private void OnPaytablesBtnClickedHandler()
	{
	}
}
