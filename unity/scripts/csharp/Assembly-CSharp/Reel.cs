using System;
using System.Collections.Generic;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x20002D3")]
public abstract class Reel : MonoBehaviour
{
	[Token(Token = "0x40010DB")]
	[FieldOffset(Offset = "0x18")]
	public UnityEventInt OnReelStart;

	[Token(Token = "0x40010DC")]
	[FieldOffset(Offset = "0x20")]
	public UnityEventInt OnReelStop;

	[Token(Token = "0x40010DD")]
	[FieldOffset(Offset = "0x28")]
	public UnityEvent OnStopNormal;

	[Token(Token = "0x40010DE")]
	[FieldOffset(Offset = "0x30")]
	public UnityEvent OnStopSlam;

	[Token(Token = "0x40010DF")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "FormerlySerializedAsAttribute", RVA = "0x82ED00", Offset = "0x82ED00")]
	public UnityEvent OnShowAnticipation;

	[Token(Token = "0x40010E0")]
	[FieldOffset(Offset = "0x40")]
	public UnityEvent OnHideAnticipation;

	[Token(Token = "0x40010E1")]
	[FieldOffset(Offset = "0x48")]
	public UnityEvent OnAnticipationFail;

	[Token(Token = "0x40010E2")]
	[FieldOffset(Offset = "0x50")]
	public UnityEvent OnAnticipationWin;

	[Token(Token = "0x40010E3")]
	[FieldOffset(Offset = "0x58")]
	private int _id;

	[Token(Token = "0x40010E4")]
	[FieldOffset(Offset = "0x60")]
	public CellController cellPrefab;

	[Token(Token = "0x40010E5")]
	[FieldOffset(Offset = "0x68")]
	public float AnticipationTime;

	[Token(Token = "0x40010E6")]
	[FieldOffset(Offset = "0x70")]
	public List<GameObject> Anticipation;

	[Token(Token = "0x40010E7")]
	[FieldOffset(Offset = "0x78")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82ED38", Offset = "0x82ED38")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82ED38", Offset = "0x82ED38")]
	private Action<CellController> m_OnCellSwapIn;

	[Token(Token = "0x40010E8")]
	[FieldOffset(Offset = "0x80")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82ED74", Offset = "0x82ED74")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82ED74", Offset = "0x82ED74")]
	private Action<CellController> m_OnCellSwapOut;

	[Token(Token = "0x40010E9")]
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	[ReadOnly]
	private int _currentStripIndex;

	[Token(Token = "0x40010EA")]
	[FieldOffset(Offset = "0x8C")]
	[SerializeField]
	[ReadOnly]
	private int _targetStripIndex;

	[Token(Token = "0x40010EC")]
	[FieldOffset(Offset = "0x98")]
	public UnityEventBool OnLocked;

	[Token(Token = "0x40010ED")]
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	[ReadOnly]
	private bool _locked;

	[Token(Token = "0x40010EF")]
	[FieldOffset(Offset = "0xAC")]
	[SerializeField]
	protected float _cellInterval;

	[Token(Token = "0x40010F0")]
	[FieldOffset(Offset = "0xB0")]
	protected bool _isSlaming;

	[Token(Token = "0x40010F1")]
	[FieldOffset(Offset = "0xB4")]
	protected int _numberCellsVisible;

	[Token(Token = "0x40010F2")]
	[FieldOffset(Offset = "0xB8")]
	protected List<CellController> _cells;

	[Token(Token = "0x40010F3")]
	[FieldOffset(Offset = "0xC0")]
	private Action<string, GameObject> _poolSymbol;

	[Token(Token = "0x40010F4")]
	[FieldOffset(Offset = "0xC8")]
	private Func<string, GameObject> _unpoolSymbol;

	[Token(Token = "0x40010F5")]
	[FieldOffset(Offset = "0xD0")]
	protected Dictionary<uint, string> _resultStopIds;

	[Token(Token = "0x40010F6")]
	[FieldOffset(Offset = "0xD8")]
	private bool _successfulAnticipation;

	[Token(Token = "0x40010F7")]
	[FieldOffset(Offset = "0xE0")]
	public Strip Strip;

	[Token(Token = "0x170001E0")]
	public int Id
	{
		[Token(Token = "0x600117F")]
		[Address(RVA = "0x9A5D18", Offset = "0x9A5D18", VA = "0x9A5D18")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001180")]
		[Address(RVA = "0x9A5D20", Offset = "0x9A5D20", VA = "0x9A5D20")]
		set
		{
		}
	}

	[Token(Token = "0x170001E1")]
	public int CurrentStripIndex
	{
		[Token(Token = "0x6001185")]
		[Address(RVA = "0x9A600C", Offset = "0x9A600C", VA = "0x9A600C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001186")]
		[Address(RVA = "0x9A6014", Offset = "0x9A6014", VA = "0x9A6014")]
		set
		{
		}
	}

	[Token(Token = "0x170001E2")]
	public int TargetStripIndex
	{
		[Token(Token = "0x6001187")]
		[Address(RVA = "0x9A601C", Offset = "0x9A601C", VA = "0x9A601C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001188")]
		[Address(RVA = "0x9A6024", Offset = "0x9A6024", VA = "0x9A6024")]
		set
		{
		}
	}

	[Token(Token = "0x170001E3")]
	[field: Token(Token = "0x40010EB")]
	[field: FieldOffset(Offset = "0x90")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82EE20", Offset = "0x82EE20")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82EE20", Offset = "0x82EE20")]
	public bool HasAnticipation
	{
		[Token(Token = "0x6001189")]
		[Address(RVA = "0x9A602C", Offset = "0x9A602C", VA = "0x9A602C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82EEE0", Offset = "0x82EEE0")]
		get
		{
			return default;
		}
		[Token(Token = "0x600118A")]
		[Address(RVA = "0x9A6034", Offset = "0x9A6034", VA = "0x9A6034")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82EEF0", Offset = "0x82EEF0")]
		private set
		{
		}
	}

	[Token(Token = "0x170001E4")]
	public abstract bool IsIdle
	{
		[Token(Token = "0x600118B")]
		get;
	}

	[Token(Token = "0x170001E5")]
	public abstract bool IsStopped
	{
		[Token(Token = "0x600118C")]
		get;
	}

	[Token(Token = "0x170001E6")]
	public bool Locked
	{
		[Token(Token = "0x600118D")]
		[Address(RVA = "0x9A6040", Offset = "0x9A6040", VA = "0x9A6040")]
		get
		{
			return default;
		}
		[Token(Token = "0x600118E")]
		[Address(RVA = "0x9A6048", Offset = "0x9A6048", VA = "0x9A6048")]
		set
		{
		}
	}

	[Token(Token = "0x170001E7")]
	[field: Token(Token = "0x40010EE")]
	[field: FieldOffset(Offset = "0xA4")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82EE94", Offset = "0x82EE94")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82EE94", Offset = "0x82EE94")]
	public Vector2 Direction
	{
		[Token(Token = "0x600118F")]
		[Address(RVA = "0x9A60BC", Offset = "0x9A60BC", VA = "0x9A60BC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82EF00", Offset = "0x82EF00")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001190")]
		[Address(RVA = "0x9A60C4", Offset = "0x9A60C4", VA = "0x9A60C4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82EF10", Offset = "0x82EF10")]
		protected set
		{
		}
	}

	[Token(Token = "0x170001E8")]
	public bool IsSlaming
	{
		[Token(Token = "0x6001191")]
		[Address(RVA = "0x9A60CC", Offset = "0x9A60CC", VA = "0x9A60CC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170001E9")]
	public int NumberOfCellsVisible
	{
		[Token(Token = "0x6001192")]
		[Address(RVA = "0x9A60D4", Offset = "0x9A60D4", VA = "0x9A60D4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170001EA")]
	public bool HasSuccessfulAnticipation
	{
		[Token(Token = "0x6001193")]
		[Address(RVA = "0x9A60DC", Offset = "0x9A60DC", VA = "0x9A60DC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170001EB")]
	public float CellInterval
	{
		[Token(Token = "0x6001194")]
		[Address(RVA = "0x9A60E4", Offset = "0x9A60E4", VA = "0x9A60E4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170001EC")]
	public List<CellController> Cells
	{
		[Token(Token = "0x6001195")]
		[Address(RVA = "0x9A0754", Offset = "0x9A0754", VA = "0x9A0754")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1400008F")]
	public event Action<CellController> OnCellSwapIn
	{
		[Token(Token = "0x6001181")]
		[Address(RVA = "0x9A024C", Offset = "0x9A024C", VA = "0x9A024C")]
		add
		{
		}
		[Token(Token = "0x6001182")]
		[Address(RVA = "0x9A066C", Offset = "0x9A066C", VA = "0x9A066C")]
		remove
		{
		}
	}

	[Token(Token = "0x14000090")]
	public event Action<CellController> OnCellSwapOut
	{
		[Token(Token = "0x6001183")]
		[Address(RVA = "0x9A5E3C", Offset = "0x9A5E3C", VA = "0x9A5E3C")]
		add
		{
		}
		[Token(Token = "0x6001184")]
		[Address(RVA = "0x9A5F24", Offset = "0x9A5F24", VA = "0x9A5F24")]
		remove
		{
		}
	}

	[Token(Token = "0x600117E")]
	[Address(RVA = "0x9A5C68", Offset = "0x9A5C68", VA = "0x9A5C68")]
	protected Reel()
	{
	}

	[Token(Token = "0x6001196")]
	[Address(RVA = "0x9A60EC", Offset = "0x9A60EC", VA = "0x9A60EC")]
	public void SetSymbolPoolingCallbacks(Action<string, GameObject> PoolSymbolCallback, Func<string, GameObject> UnpoolSymbolCallback)
	{
	}

	[Token(Token = "0x6001197")]
	[Address(RVA = "0x9A60F4", Offset = "0x9A60F4", VA = "0x9A60F4")]
	protected void PoolSymbol(string id, GameObject obj)
	{
	}

	[Token(Token = "0x6001198")]
	[Address(RVA = "0x9A6168", Offset = "0x9A6168", VA = "0x9A6168")]
	protected GameObject UnpoolSymbol(string id)
	{
		return null;
	}

	[Token(Token = "0x6001199")]
	public abstract void CreateCells(int numberVisibleCells);

	[Token(Token = "0x600119A")]
	public abstract void Refresh();

	[Token(Token = "0x600119B")]
	[Address(RVA = "0x9A61D4", Offset = "0x9A61D4", VA = "0x9A61D4")]
	public void RefreshCell(CellController cellController, string symbolName, int stopIndex)
	{
	}

	[Token(Token = "0x600119C")]
	[Address(RVA = "0x9A62BC", Offset = "0x9A62BC", VA = "0x9A62BC")]
	public void RefreshCell(CellController cellController, int stopIndex)
	{
	}

	[Token(Token = "0x600119D")]
	[Address(RVA = "0x9A64AC", Offset = "0x9A64AC", VA = "0x9A64AC")]
	protected void SwapOutCell(CellController cellController)
	{
	}

	[Token(Token = "0x600119E")]
	[Address(RVA = "0x9A6534", Offset = "0x9A6534", VA = "0x9A6534")]
	protected void SwapInCell(CellController cellController, int stopIndex)
	{
	}

	[Token(Token = "0x600119F")]
	[Address(RVA = "0x9A63B8", Offset = "0x9A63B8", VA = "0x9A63B8")]
	protected string GetSymbolNameByStop(int stopIndex)
	{
		return null;
	}

	[Token(Token = "0x60011A0")]
	[Address(RVA = "0x9A6614", Offset = "0x9A6614", VA = "0x9A6614")]
	public void PrepareAnticipation(bool successful)
	{
	}

	[Token(Token = "0x60011A1")]
	[Address(RVA = "0x9A6630", Offset = "0x9A6630", VA = "0x9A6630")]
	public void ShowAnticipation()
	{
	}

	[Token(Token = "0x60011A2")]
	[Address(RVA = "0x9A67B4", Offset = "0x9A67B4", VA = "0x9A67B4")]
	public void HideAnticipation()
	{
	}

	[Token(Token = "0x60011A3")]
	public abstract void PreSpin();

	[Token(Token = "0x60011A4")]
	public abstract void StartSpin();

	[Token(Token = "0x60011A5")]
	public abstract void StopSpin(List<OutcomeCell> outcomeCellList);

	[Token(Token = "0x60011A6")]
	public abstract void SlamStop();

	[Token(Token = "0x60011A7")]
	public abstract void ForceStop();

	[Token(Token = "0x60011A8")]
	public abstract void PostSpin();

	[Token(Token = "0x60011A9")]
	public abstract CellController GetCellControllerByRow(int row);
}
