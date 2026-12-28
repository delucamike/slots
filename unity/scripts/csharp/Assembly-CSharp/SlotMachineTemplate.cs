using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000536")]
public class SlotMachineTemplate : MonoBehaviour
{
	[Token(Token = "0x4001E96")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private SlotMachine _slotMachine;

	[Token(Token = "0x4001E97")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private BetsController _betsController;

	[Token(Token = "0x4001E98")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private ReelsController _reelsController;

	[Token(Token = "0x4001E99")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Transform _templateReelTransform;

	[Token(Token = "0x4001E9A")]
	private const string kDefaultReelName = "Reel{0}";

	[Token(Token = "0x4001E9B")]
	private const float kDefaultReelsWidth = 18.75f;

	[Token(Token = "0x4001E9C")]
	private const float kDefaultReelsHeight = 12f;

	[Token(Token = "0x6001FB5")]
	[Address(RVA = "0x189AC1C", Offset = "0x189AC1C", VA = "0x189AC1C")]
	public SlotMachineTemplate()
	{
	}

	[Token(Token = "0x6001FB6")]
	[Address(RVA = "0x189AC24", Offset = "0x189AC24", VA = "0x189AC24")]
	public void SetSlotMachineData(PaytableAsset paytableAsset)
	{
	}

	[Token(Token = "0x6001FB7")]
	[Address(RVA = "0x189AC94", Offset = "0x189AC94", VA = "0x189AC94")]
	public void SetReelsControllerData(ReelsControllerParameters reelsControllerParam, int[] reelsInfo, List<int>[] reelGroups, SymbolMap symbolMap)
	{
	}

	[Token(Token = "0x6001FB8")]
	private void SetPrivateFieldValue<T>(object obj, string fieldName, T val)
	{
	}
}
