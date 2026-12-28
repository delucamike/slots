using System.Collections;
using System.Collections.Generic;
using IGT.Game.Core.Logic.Evaluator;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000283")]
public class OMKalenAnticipation : MonoBehaviour, IStopSpinHandler, IEnterSectionHandler, IExitSectionHandler, IEvaluationResultHandler, ISpinHandler
{
	[Token(Token = "0x4000E49")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Animator _animator;

	[Token(Token = "0x4000E4A")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Transform _frameBonusTransform;

	[Token(Token = "0x4000E4B")]
	[FieldOffset(Offset = "0x28")]
	private SpinController _spinController;

	[Token(Token = "0x4000E4C")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Transform _linesTransform;

	[Token(Token = "0x4000E4D")]
	[FieldOffset(Offset = "0x38")]
	private List<Image> _listLineImage;

	[Token(Token = "0x4000E4E")]
	private const string ConsecutionAnimm = "Consecutive";

	[Token(Token = "0x4000E4F")]
	private const string ResetAnimm = "Hide";

	[Token(Token = "0x4000E50")]
	private const string AnimEntryState = "KalenFace_Hidden";

	[Token(Token = "0x4000E51")]
	[FieldOffset(Offset = "0x40")]
	private bool _autoPlay;

	[Token(Token = "0x4000E52")]
	[FieldOffset(Offset = "0x44")]
	private int _random;

	[Token(Token = "0x4000E53")]
	[FieldOffset(Offset = "0x48")]
	private bool _win;

	[Token(Token = "0x4000E54")]
	[FieldOffset(Offset = "0x4C")]
	private int _nbrReelStop;

	[Token(Token = "0x6000FB1")]
	[Address(RVA = "0x185BA10", Offset = "0x185BA10", VA = "0x185BA10")]
	public OMKalenAnticipation()
	{
	}

	[Token(Token = "0x6000FB2")]
	[Address(RVA = "0x185BA80", Offset = "0x185BA80", VA = "0x185BA80")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000FB3")]
	[Address(RVA = "0x185BBCC", Offset = "0x185BBCC", VA = "0x185BBCC")]
	public void OnReelStop(int reelId)
	{
	}

	[Token(Token = "0x6000FB4")]
	[Address(RVA = "0x185BCCC", Offset = "0x185BCCC", VA = "0x185BCCC", Slot = "7")]
	public void HandleExitSection()
	{
	}

	[Token(Token = "0x6000FB5")]
	[Address(RVA = "0x185BE34", Offset = "0x185BE34", VA = "0x185BE34", Slot = "6")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6000FB6")]
	[Address(RVA = "0x185BF9C", Offset = "0x185BF9C", VA = "0x185BF9C", Slot = "4")]
	public IEnumerator HandleSpinStop(SpinOutcome spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000FB7")]
	[Address(RVA = "0x185C294", Offset = "0x185C294", VA = "0x185C294", Slot = "8")]
	public IEnumerator HandleEvaluationResult(EvaluationResult spinResult)
	{
		return null;
	}

	[Token(Token = "0x6000FB8")]
	[Address(RVA = "0x185C474", Offset = "0x185C474", VA = "0x185C474")]
	public void OnSpinStart()
	{
	}

	[Token(Token = "0x6000FB9")]
	[Address(RVA = "0x185C7B0", Offset = "0x185C7B0", VA = "0x185C7B0")]
	public void CloseAnim()
	{
	}

	[Token(Token = "0x6000FBA")]
	[Address(RVA = "0x185C994", Offset = "0x185C994", VA = "0x185C994", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
