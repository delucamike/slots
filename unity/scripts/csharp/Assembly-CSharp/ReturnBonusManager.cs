using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine.Events;

[Token(Token = "0x20001DB")]
public class ReturnBonusManager : ManagerSingleton<ReturnBonusManager>
{
	[Token(Token = "0x2000B0F")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8227A4", Offset = "0x8227A4")]
	private sealed class _003CWaitForNextLoginAvailability_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40036DD")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal double timeRemaining;

		[Token(Token = "0x40036DE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal ReturnBonusManager _0024this;

		[Token(Token = "0x40036DF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40036E0")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40036E1")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x170009A9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004BCD")]
			[Address(RVA = "0xA29390", Offset = "0xA29390", VA = "0xA29390", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009AA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004BCE")]
			[Address(RVA = "0xA29398", Offset = "0xA29398", VA = "0xA29398", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004BCB")]
		[Address(RVA = "0xA29184", Offset = "0xA29184", VA = "0xA29184")]
		[DebuggerHidden]
		public _003CWaitForNextLoginAvailability_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004BCC")]
		[Address(RVA = "0xA292B4", Offset = "0xA292B4", VA = "0xA292B4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004BCF")]
		[Address(RVA = "0xA293A0", Offset = "0xA293A0", VA = "0xA293A0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004BD0")]
		[Address(RVA = "0xA293B4", Offset = "0xA293B4", VA = "0xA293B4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40009FF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	public bool HasShownDailyStreakUpdate;

	[Token(Token = "0x4000A00")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x19")]
	public bool IsReturnBonusPopupQueued;

	[Token(Token = "0x4000A01")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	private UserState _userState;

	[Token(Token = "0x4000A02")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	private XPProgressionData _progressionDatabase;

	[Token(Token = "0x4000A03")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	private SerializedLocalData _serializedLocalData;

	[Token(Token = "0x4000A04")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	private GameConfig _gameConfig;

	[Token(Token = "0x4000A05")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	private SerializedUserData _serializedUserData;

	[Token(Token = "0x4000A06")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	private bool _isReturnBonusPopupBlocked;

	[Token(Token = "0x4000A07")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	private SimpleRoutine _dailyLoginTimerRoutine;

	[Token(Token = "0x6000A5C")]
	[Address(RVA = "0xA28250", Offset = "0xA28250", VA = "0xA28250")]
	public ReturnBonusManager()
	{
	}

	[Token(Token = "0x6000A5D")]
	[Address(RVA = "0xA282C0", Offset = "0xA282C0", VA = "0xA282C0", Slot = "4")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6000A5E")]
	[Address(RVA = "0xA283E4", Offset = "0xA283E4", VA = "0xA283E4", Slot = "7")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6000A5F")]
	[Address(RVA = "0xA27C98", Offset = "0xA27C98", VA = "0xA27C98")]
	public void CreatePopup([Optional] Action OnReturnButtonPressed, [Optional] UnityAction OnHidePressed)
	{
	}

	[Token(Token = "0x6000A60")]
	[Address(RVA = "0xA289C0", Offset = "0xA289C0", VA = "0xA289C0")]
	private void OnApplicationPause(bool pause)
	{
	}

	[Token(Token = "0x6000A61")]
	[Address(RVA = "0xA27A1C", Offset = "0xA27A1C", VA = "0xA27A1C")]
	public bool CanCreatePopup(bool shouldUserBeInLobby = true)
	{
		return default;
	}

	[Token(Token = "0x6000A62")]
	[Address(RVA = "0xA28A70", Offset = "0xA28A70", VA = "0xA28A70")]
	public void BlockReturnBonusPopup(bool blockPopup)
	{
	}

	[Token(Token = "0x6000A63")]
	[Address(RVA = "0xA28A7C", Offset = "0xA28A7C", VA = "0xA28A7C")]
	public RewardsData.RewardDefinition GetReturnBonusRewardDefinition()
	{
		return null;
	}

	[Token(Token = "0x6000A64")]
	[Address(RVA = "0xA28CD0", Offset = "0xA28CD0", VA = "0xA28CD0")]
	public void OnReturnBonusCollectedSendAnalyticsData(RewardsData.RewardDefinition streakReward)
	{
	}

	[Token(Token = "0x6000A65")]
	[Address(RVA = "0xA26F3C", Offset = "0xA26F3C", VA = "0xA26F3C")]
	public long CalculateTotalReturnBonus()
	{
		return default;
	}

	[Token(Token = "0x6000A66")]
	[Address(RVA = "0xA284F0", Offset = "0xA284F0", VA = "0xA284F0")]
	public void CheckDailyLoginBonusReturnStreak()
	{
	}

	[Token(Token = "0x6000A67")]
	[Address(RVA = "0xA28E7C", Offset = "0xA28E7C", VA = "0xA28E7C")]
	public DateTime GetLastResetTimeForDailyBonus()
	{
		return default;
	}

	[Token(Token = "0x6000A68")]
	[Address(RVA = "0xA290F8", Offset = "0xA290F8", VA = "0xA290F8")]
	[DebuggerHidden]
	private IEnumerator WaitForNextLoginAvailability(double timeRemaining)
	{
		return null;
	}

	[Token(Token = "0x6000A69")]
	[Address(RVA = "0xA2918C", Offset = "0xA2918C", VA = "0xA2918C")]
	public void CheatDailyBonusDay(int newDailyBonusDay)
	{
	}
}
