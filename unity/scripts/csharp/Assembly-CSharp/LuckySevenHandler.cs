using System;
using System.Collections;
using System.Collections.Generic;
using IGT.Game.Core.Logic.Evaluator;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200025E")]
public class LuckySevenHandler : MonoBehaviour, IEvaluationResultHandler, ISpinHandler
{
	[Token(Token = "0x4000D76")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _wildSymbolID;

	[Token(Token = "0x4000D77")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _wildSymbolConvertedID;

	[Token(Token = "0x4000D78")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829864", Offset = "0x829864")]
	private static Predicate<WinOutcomeItem> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x6000ED7")]
	[Address(RVA = "0x193A3F4", Offset = "0x193A3F4", VA = "0x193A3F4")]
	public LuckySevenHandler()
	{
	}

	[Token(Token = "0x6000ED8")]
	[Address(RVA = "0x193A45C", Offset = "0x193A45C", VA = "0x193A45C", Slot = "4")]
	public IEnumerator HandleEvaluationResult(EvaluationResult evaluationResult)
	{
		return null;
	}

	[Token(Token = "0x6000ED9")]
	[Address(RVA = "0x193A810", Offset = "0x193A810", VA = "0x193A810")]
	private bool WinLineContainsOnlyWilds(List<string> symbolsList)
	{
		return default;
	}

	[Token(Token = "0x6000EDA")]
	[Address(RVA = "0x193A9BC", Offset = "0x193A9BC", VA = "0x193A9BC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829874", Offset = "0x829874")]
	private static bool _003CHandleEvaluationResult_003Em__0(WinOutcomeItem i)
	{
		return default;
	}

	[Token(Token = "0x6000EDB")]
	[Address(RVA = "0x193AA0C", Offset = "0x193AA0C", VA = "0x193AA0C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829884", Offset = "0x829884")]
	private bool _003CHandleEvaluationResult_003Em__1(string s)
	{
		return default;
	}

	[Token(Token = "0x6000EDC")]
	[Address(RVA = "0x193AA8C", Offset = "0x193AA8C", VA = "0x193AA8C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829894", Offset = "0x829894")]
	private bool _003CHandleEvaluationResult_003Em__2(string s)
	{
		return default;
	}

	[Token(Token = "0x6000EDD")]
	[Address(RVA = "0x193AB0C", Offset = "0x193AB0C", VA = "0x193AB0C", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
