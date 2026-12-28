using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20001D8")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x82224C", Offset = "0x82224C")]
public class DailyBonusDisplayController : MonoBehaviour
{
	[Token(Token = "0x2000B09")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x822438", Offset = "0x822438")]
	private sealed class _003CSetMultiplierValueAndDayNumber_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000B0A")]
		private sealed class _003CSetMultiplierValueAndDayNumber_003Ec__AnonStorey1
		{
			[Token(Token = "0x40036CB")]
			[FieldOffset(Offset = "0x10")]
			internal Animator animator;

			[Token(Token = "0x40036CC")]
			[FieldOffset(Offset = "0x18")]
			internal _003CSetMultiplierValueAndDayNumber_003Ec__Iterator0 _003C_003Ef__ref_00240;

			[Token(Token = "0x6004BB8")]
			[Address(RVA = "0x9542F4", Offset = "0x9542F4", VA = "0x9542F4")]
			public _003CSetMultiplierValueAndDayNumber_003Ec__AnonStorey1()
			{
			}

			[Token(Token = "0x6004BB9")]
			[Address(RVA = "0x954384", Offset = "0x954384", VA = "0x954384")]
			internal bool _003C_003Em__0()
			{
				return default;
			}
		}

		[Token(Token = "0x40036C0")]
		[FieldOffset(Offset = "0x10")]
		internal int _003CcurrentDayIndex_003E__0;

		[Token(Token = "0x40036C1")]
		[FieldOffset(Offset = "0x14")]
		internal bool _003ChasShownDailyStreak_003E__0;

		[Token(Token = "0x40036C2")]
		[FieldOffset(Offset = "0x18")]
		internal int prefabNumber;

		[Token(Token = "0x40036C3")]
		[FieldOffset(Offset = "0x1C")]
		internal bool _003CisYesterday_003E__0;

		[Token(Token = "0x40036C4")]
		[FieldOffset(Offset = "0x20")]
		internal float ratio;

		[Token(Token = "0x40036C5")]
		[FieldOffset(Offset = "0x28")]
		internal string _003CpercentageValueString_003E__0;

		[Token(Token = "0x40036C6")]
		[FieldOffset(Offset = "0x30")]
		internal DailyBonusDisplayController _0024this;

		[Token(Token = "0x40036C7")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x40036C8")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x40036C9")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x40036CA")]
		[FieldOffset(Offset = "0x48")]
		private _003CSetMultiplierValueAndDayNumber_003Ec__AnonStorey1 _0024locvar0;

		[Token(Token = "0x170009A3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004BB4")]
			[Address(RVA = "0x9542FC", Offset = "0x9542FC", VA = "0x9542FC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009A4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004BB5")]
			[Address(RVA = "0x954304", Offset = "0x954304", VA = "0x954304", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004BB2")]
		[Address(RVA = "0x95383C", Offset = "0x95383C", VA = "0x95383C")]
		[DebuggerHidden]
		public _003CSetMultiplierValueAndDayNumber_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004BB3")]
		[Address(RVA = "0x953844", Offset = "0x953844", VA = "0x953844", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004BB6")]
		[Address(RVA = "0x95430C", Offset = "0x95430C", VA = "0x95430C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004BB7")]
		[Address(RVA = "0x954320", Offset = "0x954320", VA = "0x954320", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40009DB")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Text _pastMultiplierValue;

	[Token(Token = "0x40009DC")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Text _pastDayNumberValue;

	[Token(Token = "0x40009DD")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Text _presentMultiplierValue;

	[Token(Token = "0x40009DE")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Text _presentDayNumberValue;

	[Token(Token = "0x40009DF")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private Text _futureMultiplierValue;

	[Token(Token = "0x40009E0")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private Text _futureDayNumberValue;

	[Token(Token = "0x40009E1")]
	[FieldOffset(Offset = "0x48")]
	[ReadOnly]
	[SerializeField]
	private string _yesterdayTriggerAnimName;

	[Token(Token = "0x40009E2")]
	[FieldOffset(Offset = "0x50")]
	[ReadOnly]
	[SerializeField]
	private string _pastTriggerAnimName;

	[Token(Token = "0x40009E3")]
	[FieldOffset(Offset = "0x58")]
	[ReadOnly]
	[SerializeField]
	private string _presentTriggerAnimName;

	[Token(Token = "0x40009E4")]
	[FieldOffset(Offset = "0x60")]
	[ReadOnly]
	[SerializeField]
	private string _futureTriggerAnimName;

	[Token(Token = "0x40009E5")]
	[FieldOffset(Offset = "0x68")]
	[ReadOnly]
	[SerializeField]
	private string _incrementDayTriggerAnimName;

	[Token(Token = "0x40009E6")]
	private const string _kDailyLoginDayNumberLoc = "CollectBonus_Day_title";

	[Token(Token = "0x40009E7")]
	private const string _kDailyLoginMultiplierLoc = "CollectBonus_Day_value";

	[Token(Token = "0x40009E8")]
	private const string _kLastDailyLoginDayNumberLoc = "CollectBonus_Last_Day_title";

	[Token(Token = "0x6000A47")]
	[Address(RVA = "0x9536FC", Offset = "0x9536FC", VA = "0x9536FC")]
	public DailyBonusDisplayController()
	{
	}

	[Token(Token = "0x6000A48")]
	[Address(RVA = "0x953794", Offset = "0x953794", VA = "0x953794")]
	[DebuggerHidden]
	public IEnumerator SetMultiplierValueAndDayNumber(float ratio, int prefabNumber)
	{
		return null;
	}
}
