using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

[Token(Token = "0x200013A")]
public class DynamicRTPProvider
{
	[Token(Token = "0x200013B")]
	public struct SlotMachineParameters
	{
		[Token(Token = "0x4000569")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public string sceneId;

		[Token(Token = "0x400056A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public DynamicRTPInfos.Type currentPaytableType;

		[Token(Token = "0x400056B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public TrackerProgression loseStreakProgression;
	}

	[Token(Token = "0x200013C")]
	private class PaytableInfo
	{
		[Token(Token = "0x400056C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public DynamicRTPInfos DynamicRTPInfo;

		[Token(Token = "0x400056D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public DynamicRTPInfos.Type PaytableType;

		[Token(Token = "0x400056E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public IDynamicPaytableCondition[] Conditions;

		[Token(Token = "0x400056F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public TrackerProgression LoseStreakProgression;

		[Token(Token = "0x4000570")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public TrackerProgression SpinProgression;

		[Token(Token = "0x4000571")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public int PayoutOverrideCooldown;

		[Token(Token = "0x4000572")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
		public bool FTUEPayoutOverrideDone;

		[Token(Token = "0x600061D")]
		[Address(RVA = "0x933904", Offset = "0x933904", VA = "0x933904")]
		public PaytableInfo()
		{
		}
	}

	[Token(Token = "0x4000562")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private static DynamicRTPProvider _sInstance;

	[Token(Token = "0x4000563")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	public Action<string, DynamicRTPInfos.Type> OnCurrentPaytableTypeUsed;

	[Token(Token = "0x4000564")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	public Action<SlotPayoutOverride> OnPayoutOverrideUsed;

	[Token(Token = "0x4000565")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	private SlotDatabase _slotDb;

	[Token(Token = "0x4000566")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	private Dictionary<string, PaytableInfo> _paytablesInfos;

	[Token(Token = "0x4000567")]
	private const string _kTrackerName = "DynamicRTPLoseStreak_{0}";

	[Token(Token = "0x4000568")]
	private const string _kTrackerSpinName = "DynamicRTPSpin_{0}";

	[Token(Token = "0x170000AA")]
	public static DynamicRTPProvider Instance
	{
		[Token(Token = "0x6000611")]
		[Address(RVA = "0x933020", Offset = "0x933020", VA = "0x933020")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000610")]
	[Address(RVA = "0x932FB0", Offset = "0x932FB0", VA = "0x932FB0")]
	public DynamicRTPProvider()
	{
	}

	[Token(Token = "0x6000612")]
	[Address(RVA = "0x93309C", Offset = "0x93309C", VA = "0x93309C")]
	public void ClearProvider(string sceneId)
	{
	}

	[Token(Token = "0x6000613")]
	[Address(RVA = "0x933240", Offset = "0x933240", VA = "0x933240")]
	public SlotPayoutOverride GetPayoutOverride(string sceneId)
	{
		return null;
	}

	[Token(Token = "0x6000614")]
	[Address(RVA = "0x933494", Offset = "0x933494", VA = "0x933494")]
	public DynamicRTPInfos.Type GetTypedPaytable(SlotMachineParameters slotMachineParameters, [Optional] string metaFeatureType)
	{
		return default;
	}

	[Token(Token = "0x6000615")]
	[Address(RVA = "0x9335BC", Offset = "0x9335BC", VA = "0x9335BC")]
	private PaytableInfo CreateOrGetPaytableInfos(SlotMachineParameters slotMachineParameters, [Optional] string metaFeatureType)
	{
		return null;
	}

	[Token(Token = "0x6000616")]
	[Address(RVA = "0x93390C", Offset = "0x93390C", VA = "0x93390C")]
	private DynamicRTPInfos GetDynamicRTPInfo(string currentSceneId)
	{
		return null;
	}

	[Token(Token = "0x6000617")]
	[Address(RVA = "0x933A30", Offset = "0x933A30", VA = "0x933A30")]
	private IDynamicPaytableCondition[] GetPreparedConditions(SlotMachineParameters slotMachineParameters, DynamicRTPInfos dynamicRTPInfos, string metaFeatureType)
	{
		return null;
	}

	[Token(Token = "0x6000618")]
	[Address(RVA = "0x933790", Offset = "0x933790", VA = "0x933790")]
	private DynamicRTPInfos.Type GetChosenType(IDynamicPaytableCondition[] conditions)
	{
		return default;
	}

	[Token(Token = "0x6000619")]
	[Address(RVA = "0x933C68", Offset = "0x933C68", VA = "0x933C68")]
	private TrackerProgression GetLoseStreakTrackerProgression(string sceneId)
	{
		return null;
	}

	[Token(Token = "0x600061A")]
	[Address(RVA = "0x933DC4", Offset = "0x933DC4", VA = "0x933DC4")]
	private TrackerProgression GetSpinTrackerProgression(string sceneId)
	{
		return null;
	}

	[Token(Token = "0x600061B")]
	[Address(RVA = "0x93346C", Offset = "0x93346C", VA = "0x93346C")]
	private void ResetPayoutOverrideCooldown(PaytableInfo paytableInfo)
	{
	}

	[Token(Token = "0x600061C")]
	[Address(RVA = "0x9333E4", Offset = "0x9333E4", VA = "0x9333E4")]
	private void NotifyPayoutOverrideUsed(SlotPayoutOverride payoutOverride)
	{
	}
}
