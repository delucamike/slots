using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000225")]
public class DynamicSymbolsHandler : MonoBehaviour, IEnterSectionHandler, IStartSpinHandler, ISpinHandler
{
	[Token(Token = "0x2000226")]
	public enum SymbolSource
	{
		[Token(Token = "0x4000C1C")]
		FromPickSectionLinear,
		[Token(Token = "0x4000C1D")]
		FromPickSectionRandom,
		[Token(Token = "0x4000C1E")]
		FromPickSectionConstant,
		[Token(Token = "0x4000C1F")]
		ConstantValue,
		[Token(Token = "0x4000C20")]
		FromPickSectionConstantMultiple
	}

	[Serializable]
	[Token(Token = "0x2000227")]
	public class ReplacementInfo
	{
		[Token(Token = "0x4000C21")]
		[FieldOffset(Offset = "0x10")]
		public string StripName;

		[Token(Token = "0x4000C22")]
		[FieldOffset(Offset = "0x18")]
		public string Replacement;

		[Token(Token = "0x4000C23")]
		[FieldOffset(Offset = "0x20")]
		public string ReplacementFormatOverride;

		[NonSerialized]
		[Token(Token = "0x4000C24")]
		[FieldOffset(Offset = "0x28")]
		public string Result;

		[Token(Token = "0x6000DB5")]
		[Address(RVA = "0x934C8C", Offset = "0x934C8C", VA = "0x934C8C")]
		public ReplacementInfo()
		{
		}
	}

	[Token(Token = "0x4000C11")]
	[FieldOffset(Offset = "0x18")]
	public bool RandomizeOnInit;

	[Token(Token = "0x4000C12")]
	[FieldOffset(Offset = "0x19")]
	public bool RandomizeOnEnter;

	[Token(Token = "0x4000C13")]
	[FieldOffset(Offset = "0x1A")]
	public bool RandomizeOnSpin;

	[Token(Token = "0x4000C14")]
	[FieldOffset(Offset = "0x1B")]
	public bool UseOriginalId;

	[Token(Token = "0x4000C15")]
	[FieldOffset(Offset = "0x20")]
	public string SymbolToReplace;

	[Token(Token = "0x4000C16")]
	[FieldOffset(Offset = "0x28")]
	public string ReplacementFormat;

	[Token(Token = "0x4000C17")]
	[FieldOffset(Offset = "0x30")]
	public SymbolSource ReplacementStrategy;

	[Token(Token = "0x4000C18")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "ListAttribute", RVA = "0x827508", Offset = "0x827508")]
	public List<ReplacementInfo> Replacements;

	[Token(Token = "0x4000C19")]
	[FieldOffset(Offset = "0x40")]
	public Dictionary<int, List<int>> StopsReplaced;

	[Token(Token = "0x4000C1A")]
	[FieldOffset(Offset = "0x48")]
	private bool _init;

	[Token(Token = "0x6000DB0")]
	[Address(RVA = "0x933EF4", Offset = "0x933EF4", VA = "0x933EF4")]
	public DynamicSymbolsHandler()
	{
	}

	[Token(Token = "0x6000DB1")]
	[Address(RVA = "0x933F5C", Offset = "0x933F5C", VA = "0x933F5C", Slot = "4")]
	public void HandleEnterSection()
	{
	}

	[Token(Token = "0x6000DB2")]
	[Address(RVA = "0x934C28", Offset = "0x934C28", VA = "0x934C28", Slot = "6")]
	public IEnumerator HandleSpinStart(SpinOutcome spinOutcome)
	{
		return null;
	}

	[Token(Token = "0x6000DB3")]
	[Address(RVA = "0x933FA0", Offset = "0x933FA0", VA = "0x933FA0")]
	public void Randomize()
	{
	}

	[Token(Token = "0x6000DB4")]
	[Address(RVA = "0x934C84", Offset = "0x934C84", VA = "0x934C84", Slot = "5")]
	private bool ISpinHandler_002Eget_enabled()
	{
		return default;
	}
}
