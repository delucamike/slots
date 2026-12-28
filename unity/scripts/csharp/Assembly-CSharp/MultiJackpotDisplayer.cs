using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000274")]
public class MultiJackpotDisplayer : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000275")]
	public class JackpotDisplay
	{
		[Token(Token = "0x4000DFD")]
		[FieldOffset(Offset = "0x10")]
		public string Name;

		[Token(Token = "0x4000DFE")]
		[FieldOffset(Offset = "0x18")]
		public string InfoSectionName;

		[Token(Token = "0x4000DFF")]
		[FieldOffset(Offset = "0x20")]
		public string TriggerSectionName;

		[Token(Token = "0x4000E00")]
		[FieldOffset(Offset = "0x28")]
		public Text Text;

		[Token(Token = "0x4000E01")]
		[FieldOffset(Offset = "0x30")]
		public float BotsSpinInterval;

		[NonSerialized]
		[Token(Token = "0x4000E02")]
		[FieldOffset(Offset = "0x38")]
		public JackpotSingleton.Jackpot Jackpot;

		[NonSerialized]
		[Token(Token = "0x4000E03")]
		[FieldOffset(Offset = "0x40")]
		public long QualifyingBet;

		[Token(Token = "0x170001AC")]
		public int NumberOfBots
		{
			[Token(Token = "0x6000F61")]
			[Address(RVA = "0xADB2E4", Offset = "0xADB2E4", VA = "0xADB2E4")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x6000F60")]
		[Address(RVA = "0xADB360", Offset = "0xADB360", VA = "0xADB360")]
		public JackpotDisplay()
		{
		}
	}

	[Token(Token = "0x4000DF5")]
	[FieldOffset(Offset = "0x18")]
	public PaytableAsset Paytable;

	[Token(Token = "0x4000DF6")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private DynamicPaytablesAsset _paytables;

	[Token(Token = "0x4000DF7")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private List<JackpotDisplay> Jackpots;

	[Token(Token = "0x4000DF8")]
	[FieldOffset(Offset = "0x30")]
	private PaytableSwitcher _paytableSwitcher;

	[Token(Token = "0x4000DF9")]
	[FieldOffset(Offset = "0x38")]
	private DynamicRTPInfos.Type _currentPaytableType;

	[Token(Token = "0x4000DFA")]
	[FieldOffset(Offset = "0x40")]
	private string _featureType;

	[Token(Token = "0x4000DFB")]
	[FieldOffset(Offset = "0x48")]
	private float _updateTimer;

	[Token(Token = "0x4000DFC")]
	private const float _kUpdateFrequency = 0.1f;

	[Token(Token = "0x6000F58")]
	[Address(RVA = "0xADAAD8", Offset = "0xADAAD8", VA = "0xADAAD8")]
	public MultiJackpotDisplayer()
	{
	}

	[Token(Token = "0x6000F59")]
	[Address(RVA = "0xADAB90", Offset = "0xADAB90", VA = "0xADAB90")]
	private void Start()
	{
	}

	[Token(Token = "0x6000F5A")]
	[Address(RVA = "0xADB148", Offset = "0xADB148", VA = "0xADB148")]
	private void Update()
	{
	}

	[Token(Token = "0x6000F5B")]
	[Address(RVA = "0xAD982C", Offset = "0xAD982C", VA = "0xAD982C")]
	public void SetQualifyingBetForJackpotDisplay(int index, long qualifyingBet)
	{
	}

	[Token(Token = "0x6000F5C")]
	[Address(RVA = "0xAD9780", Offset = "0xAD9780", VA = "0xAD9780")]
	public void SetJackpotForDisplay(int index, JackpotSingleton.Jackpot jackpot)
	{
	}

	[Token(Token = "0x6000F5D")]
	[Address(RVA = "0xAD98D8", Offset = "0xAD98D8", VA = "0xAD98D8")]
	public void SetSectionsNameForJackpotDisplay(int index, string triggerSectionName, string infoSectionName)
	{
	}

	[Token(Token = "0x6000F5E")]
	[Address(RVA = "0xADB05C", Offset = "0xADB05C", VA = "0xADB05C")]
	private void RegisterJackpot(JackpotDisplay jpd)
	{
	}

	[Token(Token = "0x6000F5F")]
	[Address(RVA = "0xADAF2C", Offset = "0xADAF2C", VA = "0xADAF2C")]
	private void UpdatePaytableAsset()
	{
	}
}
