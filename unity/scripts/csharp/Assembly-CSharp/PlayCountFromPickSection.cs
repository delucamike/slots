using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002BB")]
[Attribute(Name = "RequireComponent", RVA = "0x82E154", Offset = "0x82E154")]
public class PlayCountFromPickSection : MonoBehaviour
{
	[Token(Token = "0x4001071")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x82E1B8", Offset = "0x82E1B8")]
	private string _sectionName;

	[Token(Token = "0x4001072")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x82E204", Offset = "0x82E204")]
	private string _bonusCountDependantPickFormat;

	[Token(Token = "0x4001073")]
	[FieldOffset(Offset = "0x28")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x60010EA")]
	[Address(RVA = "0x187A560", Offset = "0x187A560", VA = "0x187A560")]
	public PlayCountFromPickSection()
	{
	}

	[Token(Token = "0x60010EB")]
	[Address(RVA = "0x187A5E8", Offset = "0x187A5E8", VA = "0x187A5E8")]
	private void Start()
	{
	}

	[Token(Token = "0x60010EC")]
	[Address(RVA = "0x187A698", Offset = "0x187A698", VA = "0x187A698")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60010ED")]
	[Address(RVA = "0x187A748", Offset = "0x187A748", VA = "0x187A748")]
	private void OnParameterize(BonusGameParameters parameters)
	{
	}
}
