using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200024A")]
[Attribute(Name = "RequireComponent", RVA = "0x828CA8", Offset = "0x828CA8")]
public class HelitourFreeSpinController : MonoBehaviour
{
	[Token(Token = "0x4000D05")]
	[FieldOffset(Offset = "0x18")]
	public int[] FlybyAmountPossibilities;

	[Token(Token = "0x4000D06")]
	[FieldOffset(Offset = "0x20")]
	private long _totalAmount;

	[Token(Token = "0x4000D07")]
	[FieldOffset(Offset = "0x28")]
	private FreeSpinBonus _fsBonus;

	[Token(Token = "0x4000D08")]
	[FieldOffset(Offset = "0x30")]
	private int _remainingGiveaways;

	[Token(Token = "0x4000D09")]
	[FieldOffset(Offset = "0x38")]
	private List<int> _giveawaySpinCounts;

	[Token(Token = "0x4000D0A")]
	[FieldOffset(Offset = "0x40")]
	private bool _initialized;

	[Token(Token = "0x6000E70")]
	[Address(RVA = "0x9B2430", Offset = "0x9B2430", VA = "0x9B2430")]
	public HelitourFreeSpinController()
	{
	}

	[Token(Token = "0x6000E71")]
	[Address(RVA = "0x9B2438", Offset = "0x9B2438", VA = "0x9B2438")]
	private void Start()
	{
	}

	[Token(Token = "0x6000E72")]
	[Address(RVA = "0x9B24FC", Offset = "0x9B24FC", VA = "0x9B24FC")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000E73")]
	[Address(RVA = "0x9B25A8", Offset = "0x9B25A8", VA = "0x9B25A8")]
	public void SetTotalCreditsAmount(long totalAmount)
	{
	}

	[Token(Token = "0x6000E74")]
	[Address(RVA = "0x9B25B4", Offset = "0x9B25B4", VA = "0x9B25B4")]
	private void Initialize()
	{
	}

	[Token(Token = "0x6000E75")]
	[Address(RVA = "0x9B27C4", Offset = "0x9B27C4", VA = "0x9B27C4")]
	private void ParameterizeHandler(int spinNumber)
	{
	}
}
