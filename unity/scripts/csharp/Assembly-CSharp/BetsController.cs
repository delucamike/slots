using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000204")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x825A38", Offset = "0x825A38")]
public class BetsController : MonoBehaviour
{
	[NonSerialized]
	[Token(Token = "0x4000B38")]
	[FieldOffset(Offset = "0x18")]
	public List<long> AvailableBets;

	[Token(Token = "0x4000B39")]
	[FieldOffset(Offset = "0x20")]
	private int _currentBetIndex;

	[Token(Token = "0x4000B3A")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825A9C", Offset = "0x825A9C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x825A9C", Offset = "0x825A9C")]
	private Action<long, BetDataPositioning> m_OnBetChanged;

	[Token(Token = "0x4000B3B")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825AD8", Offset = "0x825AD8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x825AD8", Offset = "0x825AD8")]
	private Action<BetDataPositioning> m_OnBetAvailable;

	[Token(Token = "0x4000B3C")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x825B14", Offset = "0x825B14")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x825B14", Offset = "0x825B14")]
	private Action m_OnBetOverriden;

	[Token(Token = "0x4000B3D")]
	[FieldOffset(Offset = "0x40")]
	private BetTables _betTables;

	[Token(Token = "0x4000B3E")]
	[FieldOffset(Offset = "0x48")]
	private int _currentLevel;

	[Token(Token = "0x4000B3F")]
	[FieldOffset(Offset = "0x50")]
	private Dictionary<long, int> _minimumLevelForBets;

	[Token(Token = "0x4000B40")]
	[FieldOffset(Offset = "0x58")]
	private string _currentSlotId;

	[Token(Token = "0x4000B41")]
	[FieldOffset(Offset = "0x60")]
	public int NumLines;

	[Token(Token = "0x4000B42")]
	[FieldOffset(Offset = "0x68")]
	public string BetTableId;

	[Token(Token = "0x4000B43")]
	[FieldOffset(Offset = "0x70")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x1700018D")]
	public string CurrentSlotId
	{
		[Token(Token = "0x6000CE1")]
		[Address(RVA = "0x1913778", Offset = "0x1913778", VA = "0x1913778")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700018E")]
	public long MaxBet
	{
		[Token(Token = "0x6000CE2")]
		[Address(RVA = "0x1913874", Offset = "0x1913874", VA = "0x1913874")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x14000079")]
	public event Action<long, BetDataPositioning> OnBetChanged
	{
		[Token(Token = "0x6000CDB")]
		[Address(RVA = "0x1913208", Offset = "0x1913208", VA = "0x1913208")]
		add
		{
		}
		[Token(Token = "0x6000CDC")]
		[Address(RVA = "0x19132F0", Offset = "0x19132F0", VA = "0x19132F0")]
		remove
		{
		}
	}

	[Token(Token = "0x1400007A")]
	public event Action<BetDataPositioning> OnBetAvailable
	{
		[Token(Token = "0x6000CDD")]
		[Address(RVA = "0x19133D8", Offset = "0x19133D8", VA = "0x19133D8")]
		add
		{
		}
		[Token(Token = "0x6000CDE")]
		[Address(RVA = "0x19134C0", Offset = "0x19134C0", VA = "0x19134C0")]
		remove
		{
		}
	}

	[Token(Token = "0x1400007B")]
	public event Action OnBetOverriden
	{
		[Token(Token = "0x6000CDF")]
		[Address(RVA = "0x19135A8", Offset = "0x19135A8", VA = "0x19135A8")]
		add
		{
		}
		[Token(Token = "0x6000CE0")]
		[Address(RVA = "0x1913690", Offset = "0x1913690", VA = "0x1913690")]
		remove
		{
		}
	}

	[Token(Token = "0x6000CDA")]
	[Address(RVA = "0x1913200", Offset = "0x1913200", VA = "0x1913200")]
	public BetsController()
	{
	}

	[Token(Token = "0x6000CE3")]
	[Address(RVA = "0x191390C", Offset = "0x191390C", VA = "0x191390C")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000CE4")]
	[Address(RVA = "0x1913A70", Offset = "0x1913A70", VA = "0x1913A70")]
	private void Start()
	{
	}

	[Token(Token = "0x6000CE5")]
	[Address(RVA = "0x1913F54", Offset = "0x1913F54", VA = "0x1913F54")]
	private void SetSlotMachineBet(int betIndex)
	{
	}

	[Token(Token = "0x6000CE6")]
	[Address(RVA = "0x1913E48", Offset = "0x1913E48", VA = "0x1913E48")]
	private void OnLevelUp(int newLevel)
	{
	}

	[Token(Token = "0x6000CE7")]
	[Address(RVA = "0x1914170", Offset = "0x1914170", VA = "0x1914170")]
	private BetDataPositioning GetPositioning(int index, int count)
	{
		return default;
	}

	[Token(Token = "0x6000CE8")]
	[Address(RVA = "0x19141A0", Offset = "0x19141A0", VA = "0x19141A0")]
	public BetDataPositioning GetPositioning()
	{
		return default;
	}

	[Token(Token = "0x6000CE9")]
	[Address(RVA = "0x1914230", Offset = "0x1914230", VA = "0x1914230")]
	public void IncrementBetValue()
	{
	}

	[Token(Token = "0x6000CEA")]
	[Address(RVA = "0x191423C", Offset = "0x191423C", VA = "0x191423C")]
	public void DecrementBetValue()
	{
	}

	[Token(Token = "0x6000CEB")]
	[Address(RVA = "0x1914248", Offset = "0x1914248", VA = "0x1914248")]
	public void ChangeBetValue(long bet)
	{
	}

	[Token(Token = "0x6000CEC")]
	[Address(RVA = "0x19142C0", Offset = "0x19142C0", VA = "0x19142C0")]
	public void SetBetWithIndex(int index)
	{
	}

	[Token(Token = "0x6000CED")]
	[Address(RVA = "0x19142C4", Offset = "0x19142C4", VA = "0x19142C4")]
	public void OverrideBetWithIndex(int index)
	{
	}

	[Token(Token = "0x6000CEE")]
	[Address(RVA = "0x1914438", Offset = "0x1914438", VA = "0x1914438")]
	private void OverrideBet(long value)
	{
	}

	[Token(Token = "0x6000CEF")]
	[Address(RVA = "0x1913BE0", Offset = "0x1913BE0", VA = "0x1913BE0")]
	public void UpdateBetData()
	{
	}

	[Token(Token = "0x6000CF0")]
	[Address(RVA = "0x191471C", Offset = "0x191471C", VA = "0x191471C")]
	public int GetCurrentBetIndex()
	{
		return default;
	}

	[Token(Token = "0x6000CF1")]
	[Address(RVA = "0x1914724", Offset = "0x1914724", VA = "0x1914724")]
	public long GetQualifyingBet()
	{
		return default;
	}

	[Token(Token = "0x6000CF2")]
	[Address(RVA = "0x191496C", Offset = "0x191496C", VA = "0x191496C")]
	public List<long> GetSortedRecommendedBets()
	{
		return null;
	}

	[Token(Token = "0x6000CF3")]
	[Address(RVA = "0x1914C60", Offset = "0x1914C60", VA = "0x1914C60")]
	public bool IsMaxBet(long bet)
	{
		return default;
	}

	[Token(Token = "0x6000CF4")]
	[Address(RVA = "0x1914D2C", Offset = "0x1914D2C", VA = "0x1914D2C")]
	public int GetMinimumLevelForBet(long bet)
	{
		return default;
	}

	[Token(Token = "0x6000CF5")]
	[Address(RVA = "0x1915100", Offset = "0x1915100", VA = "0x1915100")]
	private void OnDestroy()
	{
	}
}
