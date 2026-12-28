using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000222")]
public class DefaultStackedSymbolHandler : MonoBehaviour, ICellRefreshHandler, ISpinHandler
{
	[Token(Token = "0x4000C02")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _defaultStackedSymbolName;

	[Token(Token = "0x4000C03")]
	[FieldOffset(Offset = "0x20")]
	[Attribute(Name = "HeaderAttribute", RVA = "0x82729C", Offset = "0x82729C")]
	[SerializeField]
	private int _reelIndex;

	[Token(Token = "0x4000C04")]
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	private int _cellIndex;

	[Token(Token = "0x4000C05")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private int _stackLength;

	[Token(Token = "0x4000C06")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private StackedSymbolController _stackedSymbolController;

	[Token(Token = "0x4000C07")]
	[FieldOffset(Offset = "0x38")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x6000DA0")]
	[Address(RVA = "0x95C918", Offset = "0x95C918", VA = "0x95C918")]
	public DefaultStackedSymbolHandler()
	{
	}

	[Token(Token = "0x6000DA1")]
	[Address(RVA = "0x95C980", Offset = "0x95C980", VA = "0x95C980")]
	private void Start()
	{
	}

	[Token(Token = "0x6000DA2")]
	[Address(RVA = "0x95C9F0", Offset = "0x95C9F0", VA = "0x95C9F0", Slot = "4")]
	public void HandleCellRefresh()
	{
	}

	[Token(Token = "0x6000DA3")]
	[Address(RVA = "0x95CA9C", Offset = "0x95CA9C", VA = "0x95CA9C", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
