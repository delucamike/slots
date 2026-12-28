using System;
using System.Collections.Generic;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200026B")]
public class JackpotSingleton : MonoBehaviour
{
	[Token(Token = "0x200026C")]
	public class Jackpot
	{
		[Token(Token = "0x4000DBF")]
		[FieldOffset(Offset = "0x10")]
		public long QualifyingBet;

		[Token(Token = "0x4000DC0")]
		[FieldOffset(Offset = "0x18")]
		public PaytableAsset Paytable;

		[Token(Token = "0x4000DC1")]
		[FieldOffset(Offset = "0x20")]
		public string InfoSectionName;

		[Token(Token = "0x4000DC2")]
		[FieldOffset(Offset = "0x28")]
		public PickPaytableSection TriggerSection;

		[Token(Token = "0x4000DC3")]
		[FieldOffset(Offset = "0x30")]
		public long CreditsFixed;

		[Token(Token = "0x4000DC4")]
		[FieldOffset(Offset = "0x38")]
		public float TimeSinceLastTrigger;

		[Token(Token = "0x4000DC5")]
		[FieldOffset(Offset = "0x40")]
		public long IncrementRate;

		[Token(Token = "0x4000DC6")]
		[FieldOffset(Offset = "0x48")]
		public int NumberOfBots;

		[Token(Token = "0x4000DC7")]
		[FieldOffset(Offset = "0x4C")]
		public float NextBotSpin;

		[Token(Token = "0x4000DC8")]
		[FieldOffset(Offset = "0x50")]
		public float BotSpinInterval;

		[Token(Token = "0x4000DC9")]
		[FieldOffset(Offset = "0x58")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829DC8", Offset = "0x829DC8")]
		[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x829DC8", Offset = "0x829DC8")]
		private Action m_OnBotWin;

		[Token(Token = "0x170001A5")]
		public long TotalCredits
		{
			[Token(Token = "0x6000F21")]
			[Address(RVA = "0x907DC4", Offset = "0x907DC4", VA = "0x907DC4")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x14000082")]
		public event Action OnBotWin
		{
			[Token(Token = "0x6000F1F")]
			[Address(RVA = "0x907BF4", Offset = "0x907BF4", VA = "0x907BF4")]
			add
			{
			}
			[Token(Token = "0x6000F20")]
			[Address(RVA = "0x907CDC", Offset = "0x907CDC", VA = "0x907CDC")]
			remove
			{
			}
		}

		[Token(Token = "0x6000F1E")]
		[Address(RVA = "0x9078B0", Offset = "0x9078B0", VA = "0x9078B0")]
		public Jackpot()
		{
		}

		[Token(Token = "0x6000F22")]
		[Address(RVA = "0x907948", Offset = "0x907948", VA = "0x907948")]
		public void ResetJackpotTier(long totalBet = -1L)
		{
		}

		[Token(Token = "0x6000F23")]
		[Address(RVA = "0x907DE4", Offset = "0x907DE4", VA = "0x907DE4")]
		public void RefreshJackpotWithBet(PickPaytableSection pickSection, long totalBet)
		{
		}

		[Token(Token = "0x6000F24")]
		[Address(RVA = "0x907358", Offset = "0x907358", VA = "0x907358")]
		public void CheckForBotWin()
		{
		}

		[Token(Token = "0x6000F25")]
		[Address(RVA = "0x9079EC", Offset = "0x9079EC", VA = "0x9079EC")]
		public float GetStatisticDefaultTimeSinceLastTrigger()
		{
			return default;
		}

		[Token(Token = "0x6000F26")]
		[Address(RVA = "0x907EA4", Offset = "0x907EA4", VA = "0x907EA4")]
		public static string CreateName(string slotId, string name)
		{
			return null;
		}
	}

	[Token(Token = "0x4000DB7")]
	private const string _kValidation = "Yes";

	[Token(Token = "0x4000DB8")]
	private const string _kIncrementPickName = "Increment (cr/sec)";

	[Token(Token = "0x4000DB9")]
	private const string _kSeedName = "seed x bet";

	[Token(Token = "0x4000DBA")]
	[FieldOffset(Offset = "0x18")]
	private Dictionary<string, int> _jackpotRegister;

	[Token(Token = "0x4000DBB")]
	[FieldOffset(Offset = "0x20")]
	private List<Jackpot> _jackpotList;

	[Token(Token = "0x4000DBC")]
	[FieldOffset(Offset = "0x28")]
	private float _accumulatedDeltaTime;

	[Token(Token = "0x4000DBD")]
	private const float _kUpdateFrequency = 0.1f;

	[Token(Token = "0x4000DBE")]
	[FieldOffset(Offset = "0x0")]
	private static JackpotSingleton _sInstance;

	[Token(Token = "0x170001A4")]
	public static JackpotSingleton Instance
	{
		[Token(Token = "0x6000F1A")]
		[Address(RVA = "0x906EE4", Offset = "0x906EE4", VA = "0x906EE4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000F19")]
	[Address(RVA = "0x906EDC", Offset = "0x906EDC", VA = "0x906EDC")]
	public JackpotSingleton()
	{
	}

	[Token(Token = "0x6000F1B")]
	[Address(RVA = "0x90700C", Offset = "0x90700C", VA = "0x90700C")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000F1C")]
	[Address(RVA = "0x907174", Offset = "0x907174", VA = "0x907174")]
	private void Update()
	{
	}

	[Token(Token = "0x6000F1D")]
	[Address(RVA = "0x907588", Offset = "0x907588", VA = "0x907588")]
	public Jackpot CreateOrGetJackpot(string name, long QualifyingBet, PaytableAsset Paytable, string infoSectionName, string triggerSectionName, int NumberOfBots = 100, float BotSpinInterval = 1f)
	{
		return null;
	}
}
