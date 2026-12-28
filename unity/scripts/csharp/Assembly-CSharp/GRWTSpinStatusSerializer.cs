using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000238")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x827F70", Offset = "0x827F70")]
public class GRWTSpinStatusSerializer : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000239")]
	public class GRWTSpinStatus
	{
		[Serializable]
		[Token(Token = "0x200023A")]
		private class SpinStop
		{
			[Token(Token = "0x4000CAB")]
			[FieldOffset(Offset = "0x10")]
			public string SpinControllerName;

			[Token(Token = "0x4000CAC")]
			[FieldOffset(Offset = "0x18")]
			public int StopID;

			[Token(Token = "0x6000E21")]
			[Address(RVA = "0x9ADD8C", Offset = "0x9ADD8C", VA = "0x9ADD8C")]
			public SpinStop()
			{
			}
		}

		[Token(Token = "0x4000C9B")]
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		private int _numOfSpinToUpgrade;

		[Token(Token = "0x4000C9C")]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		private List<SpinStop> _spinStops;

		[Token(Token = "0x4000C9D")]
		[FieldOffset(Offset = "0x20")]
		[SerializeField]
		private int _maximumLevel;

		[Token(Token = "0x4000C9E")]
		[FieldOffset(Offset = "0x24")]
		[SerializeField]
		private int _jackpotGemsCollected;

		[Token(Token = "0x4000C9F")]
		[FieldOffset(Offset = "0x28")]
		public bool IsCompleted;

		[Token(Token = "0x4000CA0")]
		[FieldOffset(Offset = "0x30")]
		public List<int> CurrentStops;

		[Token(Token = "0x4000CA1")]
		[FieldOffset(Offset = "0x38")]
		public string CurrentSpinControllerName;

		[Token(Token = "0x4000CA2")]
		[FieldOffset(Offset = "0x40")]
		public long CurrentWinAmount;

		[Token(Token = "0x4000CA3")]
		[FieldOffset(Offset = "0x48")]
		public int CurrentLevel;

		[Token(Token = "0x4000CA4")]
		[FieldOffset(Offset = "0x50")]
		public string IapId;

		[Token(Token = "0x4000CA5")]
		[FieldOffset(Offset = "0x58")]
		public bool IsFreebie;

		[Token(Token = "0x4000CA6")]
		[FieldOffset(Offset = "0x59")]
		public bool RewardApplied;

		[Token(Token = "0x4000CA7")]
		[FieldOffset(Offset = "0x5A")]
		public bool SpinNumberUpdated;

		[Token(Token = "0x4000CA8")]
		[FieldOffset(Offset = "0x5C")]
		public int LevelSpinCount;

		[Token(Token = "0x4000CA9")]
		[FieldOffset(Offset = "0x60")]
		public int _jackpotCollectionNumber;

		[Token(Token = "0x4000CAA")]
		[FieldOffset(Offset = "0x64")]
		public bool IsInPurchasedSpin;

		[Token(Token = "0x1700019B")]
		public int MaximumLevel
		{
			[Token(Token = "0x6000E19")]
			[Address(RVA = "0x9ADBC4", Offset = "0x9ADBC4", VA = "0x9ADBC4")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x1700019C")]
		public int JackpotGemsCollected
		{
			[Token(Token = "0x6000E1A")]
			[Address(RVA = "0x9ADBCC", Offset = "0x9ADBCC", VA = "0x9ADBCC")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x6000E18")]
		[Address(RVA = "0x9AD0F0", Offset = "0x9AD0F0", VA = "0x9AD0F0")]
		public GRWTSpinStatus(int numberOfSpinToUpgrade, int jackpotCollectionNumber, int maximumSpinLevel)
		{
		}

		[Token(Token = "0x6000E1B")]
		[Address(RVA = "0x9ADBD4", Offset = "0x9ADBD4", VA = "0x9ADBD4")]
		public bool NeedUpgrade()
		{
			return default;
		}

		[Token(Token = "0x6000E1C")]
		[Address(RVA = "0x9ADBE8", Offset = "0x9ADBE8", VA = "0x9ADBE8")]
		public void ForceUpgrade()
		{
		}

		[Token(Token = "0x6000E1D")]
		[Address(RVA = "0x9ADBF4", Offset = "0x9ADBF4", VA = "0x9ADBF4")]
		public bool IsJackpotActivate()
		{
			return default;
		}

		[Token(Token = "0x6000E1E")]
		[Address(RVA = "0x9ADC08", Offset = "0x9ADC08", VA = "0x9ADC08")]
		public void IncreaseJackpotCollection()
		{
		}

		[Token(Token = "0x6000E1F")]
		[Address(RVA = "0x9ADC24", Offset = "0x9ADC24", VA = "0x9ADC24")]
		public void SaveSpinStopForController(string controllerName, int stopID)
		{
		}

		[Token(Token = "0x6000E20")]
		[Address(RVA = "0x9ADD94", Offset = "0x9ADD94", VA = "0x9ADD94")]
		public bool TryFindStopIDForController(string controllerName, out int stopID)
		{
			return default;
		}
	}

	[Token(Token = "0x2000B59")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x828244", Offset = "0x828244")]
	private sealed class _003CReplaceSpinOutcomeTask_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400383D")]
		[FieldOffset(Offset = "0x10")]
		internal SpinSequenceOutcome outcome;

		[Token(Token = "0x400383E")]
		[FieldOffset(Offset = "0x18")]
		internal GRWTSpinStatusSerializer _0024this;

		[Token(Token = "0x400383F")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003840")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003841")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000A0D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004D30")]
			[Address(RVA = "0x9AD864", Offset = "0x9AD864", VA = "0x9AD864", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A0E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004D31")]
			[Address(RVA = "0x9AD86C", Offset = "0x9AD86C", VA = "0x9AD86C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004D2E")]
		[Address(RVA = "0x9AD3FC", Offset = "0x9AD3FC", VA = "0x9AD3FC")]
		[DebuggerHidden]
		public _003CReplaceSpinOutcomeTask_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004D2F")]
		[Address(RVA = "0x9AD6F0", Offset = "0x9AD6F0", VA = "0x9AD6F0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004D32")]
		[Address(RVA = "0x9AD874", Offset = "0x9AD874", VA = "0x9AD874", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004D33")]
		[Address(RVA = "0x9AD888", Offset = "0x9AD888", VA = "0x9AD888", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B5A")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8282A4", Offset = "0x8282A4")]
	private sealed class _003CSwitchToSavedSpinControllerTask_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003842")]
		[FieldOffset(Offset = "0x10")]
		internal SpinController _003CsavedSpinController_003E__0;

		[Token(Token = "0x4003843")]
		[FieldOffset(Offset = "0x18")]
		internal GRWTSpinStatusSerializer _0024this;

		[Token(Token = "0x4003844")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003845")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003846")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000A0F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004D36")]
			[Address(RVA = "0x9ADB3C", Offset = "0x9ADB3C", VA = "0x9ADB3C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A10")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004D37")]
			[Address(RVA = "0x9ADB44", Offset = "0x9ADB44", VA = "0x9ADB44", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004D34")]
		[Address(RVA = "0x9AD470", Offset = "0x9AD470", VA = "0x9AD470")]
		[DebuggerHidden]
		public _003CSwitchToSavedSpinControllerTask_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004D35")]
		[Address(RVA = "0x9ADA18", Offset = "0x9ADA18", VA = "0x9ADA18", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004D38")]
		[Address(RVA = "0x9ADB4C", Offset = "0x9ADB4C", VA = "0x9ADB4C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004D39")]
		[Address(RVA = "0x9ADB60", Offset = "0x9ADB60", VA = "0x9ADB60", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B5B")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x828304", Offset = "0x828304")]
	private sealed class _003CResetPaytableSectionTask_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003847")]
		[FieldOffset(Offset = "0x10")]
		internal GRWTSpinStatusSerializer _0024this;

		[Token(Token = "0x4003848")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003849")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x400384A")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000A11")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004D3C")]
			[Address(RVA = "0x9AD990", Offset = "0x9AD990", VA = "0x9AD990", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A12")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004D3D")]
			[Address(RVA = "0x9AD998", Offset = "0x9AD998", VA = "0x9AD998", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004D3A")]
		[Address(RVA = "0x9AD4E4", Offset = "0x9AD4E4", VA = "0x9AD4E4")]
		[DebuggerHidden]
		public _003CResetPaytableSectionTask_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004D3B")]
		[Address(RVA = "0x9AD8EC", Offset = "0x9AD8EC", VA = "0x9AD8EC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004D3E")]
		[Address(RVA = "0x9AD9A0", Offset = "0x9AD9A0", VA = "0x9AD9A0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004D3F")]
		[Address(RVA = "0x9AD9B4", Offset = "0x9AD9B4", VA = "0x9AD9B4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000C8E")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _averageJackpotWinSection;

	[Token(Token = "0x4000C8F")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _defaultSpinControllerName;

	[Token(Token = "0x4000C90")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private string _jackpotNumberSection;

	[Token(Token = "0x4000C91")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private string _serializationID;

	[Token(Token = "0x4000C92")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private string _upgradePickerSection;

	[Token(Token = "0x4000C93")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private int _maximumSpinLevel;

	[Token(Token = "0x4000C94")]
	[FieldOffset(Offset = "0x44")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x828034", Offset = "0x828034")]
	[SerializeField]
	private int _numberOfSpinToUpgrade;

	[Token(Token = "0x4000C95")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private int _numOfGemRequiredJackpot;

	[Token(Token = "0x4000C97")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private List<SpinController> _spinControllers;

	[Token(Token = "0x4000C98")]
	[FieldOffset(Offset = "0x60")]
	private SlotMachine _slotMachine;

	[Token(Token = "0x17000198")]
	[field: Token(Token = "0x4000C96")]
	[field: FieldOffset(Offset = "0x50")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x828090", Offset = "0x828090")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x828090", Offset = "0x828090")]
	public long JackpotWin
	{
		[Token(Token = "0x6000E04")]
		[Address(RVA = "0x9ACC28", Offset = "0x9ACC28", VA = "0x9ACC28")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x828154", Offset = "0x828154")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000E05")]
		[Address(RVA = "0x9ACC30", Offset = "0x9ACC30", VA = "0x9ACC30")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x828164", Offset = "0x828164")]
		private set
		{
		}
	}

	[Token(Token = "0x17000199")]
	[field: Token(Token = "0x4000C99")]
	[field: FieldOffset(Offset = "0x68")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8280DC", Offset = "0x8280DC")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8280DC", Offset = "0x8280DC")]
	public GRWTSpinStatus SpinStatus
	{
		[Token(Token = "0x6000E06")]
		[Address(RVA = "0x9ACC38", Offset = "0x9ACC38", VA = "0x9ACC38")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x828174", Offset = "0x828174")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000E07")]
		[Address(RVA = "0x9ACC40", Offset = "0x9ACC40", VA = "0x9ACC40")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x828184", Offset = "0x828184")]
		private set
		{
		}
	}

	[Token(Token = "0x1700019A")]
	[field: Token(Token = "0x4000C9A")]
	[field: FieldOffset(Offset = "0x70")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x828118", Offset = "0x828118")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x828118", Offset = "0x828118")]
	public SpinController MainSpinController
	{
		[Token(Token = "0x6000E08")]
		[Address(RVA = "0x9ACC48", Offset = "0x9ACC48", VA = "0x9ACC48")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x828194", Offset = "0x828194")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000E09")]
		[Address(RVA = "0x9ACC50", Offset = "0x9ACC50", VA = "0x9ACC50")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8281A4", Offset = "0x8281A4")]
		private set
		{
		}
	}

	[Token(Token = "0x6000E03")]
	[Address(RVA = "0x9ACB80", Offset = "0x9ACB80", VA = "0x9ACB80")]
	public GRWTSpinStatusSerializer()
	{
	}

	[Token(Token = "0x6000E0A")]
	[Address(RVA = "0x9ACC58", Offset = "0x9ACC58", VA = "0x9ACC58")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000E0B")]
	[Address(RVA = "0x9ACEFC", Offset = "0x9ACEFC", VA = "0x9ACEFC")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000E0C")]
	[Address(RVA = "0x9ACF00", Offset = "0x9ACF00", VA = "0x9ACF00")]
	private void Start()
	{
	}

	[Token(Token = "0x6000E0D")]
	[Address(RVA = "0x9AD034", Offset = "0x9AD034", VA = "0x9AD034")]
	public void ResetSpinStatus()
	{
	}

	[Token(Token = "0x6000E0E")]
	[Address(RVA = "0x9AD294", Offset = "0x9AD294", VA = "0x9AD294")]
	public void ResetSpinStatusSoft()
	{
	}

	[Token(Token = "0x6000E0F")]
	[Address(RVA = "0x9AD370", Offset = "0x9AD370", VA = "0x9AD370")]
	[DebuggerHidden]
	private IEnumerator ReplaceSpinOutcomeTask(SpinSequenceOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000E10")]
	[Address(RVA = "0x9AD404", Offset = "0x9AD404", VA = "0x9AD404")]
	[DebuggerHidden]
	private IEnumerator SwitchToSavedSpinControllerTask(SpinSequenceOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000E11")]
	[Address(RVA = "0x9AD478", Offset = "0x9AD478", VA = "0x9AD478")]
	[DebuggerHidden]
	private IEnumerator ResetPaytableSectionTask(SpinSequenceOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000E12")]
	[Address(RVA = "0x9AD4EC", Offset = "0x9AD4EC", VA = "0x9AD4EC")]
	public void RefreshPaytableSection()
	{
	}

	[Token(Token = "0x6000E13")]
	[Address(RVA = "0x9ACD20", Offset = "0x9ACD20", VA = "0x9ACD20")]
	private SpinController FindSpinControllerByName(string name)
	{
		return null;
	}

	[Token(Token = "0x6000E14")]
	[Address(RVA = "0x9AD568", Offset = "0x9AD568", VA = "0x9AD568")]
	private long GetPickValueFromTrigger(string sectionName)
	{
		return default;
	}

	[Token(Token = "0x6000E15")]
	[Address(RVA = "0x9AD1B4", Offset = "0x9AD1B4", VA = "0x9AD1B4")]
	public void SaveSpinStatus(bool isResetedStatus)
	{
	}

	[Token(Token = "0x6000E16")]
	[Address(RVA = "0x9ACE34", Offset = "0x9ACE34", VA = "0x9ACE34")]
	private void GetSavedData()
	{
	}

	[Token(Token = "0x6000E17")]
	[Address(RVA = "0x9ACDEC", Offset = "0x9ACDEC", VA = "0x9ACDEC")]
	private void GetInfoFromPaytable()
	{
	}
}
