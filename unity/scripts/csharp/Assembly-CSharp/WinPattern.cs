using System;
using System.Collections.Generic;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000352")]
public class WinPattern : MonoBehaviour
{
	[Token(Token = "0x4001435")]
	[FieldOffset(Offset = "0x18")]
	private List<List<Vector3>> _lineVertices;

	[Token(Token = "0x4001436")]
	[FieldOffset(Offset = "0x20")]
	private WinLineWalker _winLineWalker;

	[Token(Token = "0x4001437")]
	[FieldOffset(Offset = "0x28")]
	private Pattern _pattern;

	[Token(Token = "0x4001438")]
	[FieldOffset(Offset = "0x30")]
	private ReelsController _reelsController;

	[Token(Token = "0x4001439")]
	[FieldOffset(Offset = "0x38")]
	private List<CellController> _currentAnimatingCells;

	[Token(Token = "0x400143A")]
	[FieldOffset(Offset = "0x40")]
	private WinLineDirection _direction;

	[Token(Token = "0x400143B")]
	[FieldOffset(Offset = "0x44")]
	private int _overMaskLayer;

	[Token(Token = "0x400143C")]
	[FieldOffset(Offset = "0x48")]
	private string _hitTrigger;

	[Token(Token = "0x400143D")]
	[FieldOffset(Offset = "0x50")]
	private bool _showPatternForMultiway;

	[Token(Token = "0x400143E")]
	[FieldOffset(Offset = "0x58")]
	private long _winAmount;

	[Token(Token = "0x400143F")]
	[FieldOffset(Offset = "0x60")]
	private Action<long, CellController> _showScatterCash;

	[Token(Token = "0x6001524")]
	[Address(RVA = "0x9EAF2C", Offset = "0x9EAF2C", VA = "0x9EAF2C")]
	public WinPattern()
	{
	}

	[Token(Token = "0x6001525")]
	[Address(RVA = "0x9EAFC4", Offset = "0x9EAFC4", VA = "0x9EAFC4")]
	public void InitializeWinline(PatternListPattern patternListPattern, Pattern pattern, ReelsController reelsController, int overMaskLayer, string hitTrigger)
	{
	}

	[Token(Token = "0x6001526")]
	[Address(RVA = "0x9EBA18", Offset = "0x9EBA18", VA = "0x9EBA18")]
	public void InitializeMultiway(PatternListPattern patternListPattern, Pattern pattern, ReelsController reelsController, int overMaskLayer, string hitTrigger, bool showPattern)
	{
	}

	[Token(Token = "0x6001527")]
	[Address(RVA = "0x9EC40C", Offset = "0x9EC40C", VA = "0x9EC40C")]
	public void InitializeScatter(PatternListPattern patternListPattern, Pattern pattern, ReelsController reelsController, int overMaskLayer, string hitTrigger, Action<long, CellController> showScatterCash, long amount)
	{
	}

	[Token(Token = "0x6001528")]
	[Address(RVA = "0x9EC4E8", Offset = "0x9EC4E8", VA = "0x9EC4E8")]
	public void ShowLine(float displayTime, bool animateSymbols, bool showLine, bool showWalker, bool showScatterCash)
	{
	}

	[Token(Token = "0x6001529")]
	[Address(RVA = "0x9ECE18", Offset = "0x9ECE18", VA = "0x9ECE18")]
	public void HideLine()
	{
	}

	[Token(Token = "0x600152A")]
	[Address(RVA = "0x9ECCC8", Offset = "0x9ECCC8", VA = "0x9ECCC8")]
	private Vector3[] GetVertices(int index)
	{
		return null;
	}

	[Token(Token = "0x600152B")]
	[Address(RVA = "0x9ECD7C", Offset = "0x9ECD7C", VA = "0x9ECD7C")]
	private void AnimateCell(CellController cc)
	{
	}

	[Token(Token = "0x600152C")]
	[Address(RVA = "0x9EB8E8", Offset = "0x9EB8E8", VA = "0x9EB8E8")]
	private static WinLineDirection GetDirection(Cluster cluster)
	{
		return default;
	}
}
