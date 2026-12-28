using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003AF")]
public class TrackerManager : ManagerSingleton<TrackerManager>
{
	[Serializable]
	[Token(Token = "0x20003B0")]
	public struct TriggerDefinition
	{
		[Token(Token = "0x400160E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public TrackerType TriggerType;

		[Token(Token = "0x400160F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public string TriggerSpecifier;

		[Token(Token = "0x4001610")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public long TriggerValue;

		[Token(Token = "0x4001611")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public int TriggerCount;

		[Token(Token = "0x4001612")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
		public bool TrackValue;

		[Token(Token = "0x4001613")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public string Location;
	}

	[Token(Token = "0x20003B1")]
	public enum TrackerType
	{
		[Token(Token = "0x4001615")]
		Coins,
		[Token(Token = "0x4001616")]
		CompleteAll,
		[Token(Token = "0x4001617")]
		Level,
		[Token(Token = "0x4001618")]
		MatchSymbol,
		[Token(Token = "0x4001619")]
		WinMultiplier,
		[Token(Token = "0x400161A")]
		Spin,
		[Token(Token = "0x400161B")]
		Trigger,
		[Token(Token = "0x400161C")]
		Streak,
		[Token(Token = "0x400161D")]
		Use,
		[Token(Token = "0x400161E")]
		Session,
		[Token(Token = "0x400161F")]
		Away,
		[Token(Token = "0x4001620")]
		GetSymbol,
		[Token(Token = "0x4001621")]
		Collectible,
		[Token(Token = "0x4001622")]
		MegaFeature
	}

	[Token(Token = "0x2000CCE")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x836D7C", Offset = "0x836D7C")]
	private sealed class _003CEnableTrackers_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003FF6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal TrackerBase[] _0024locvar0;

		[Token(Token = "0x4003FF7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal int _0024locvar1;

		[Token(Token = "0x4003FF8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal TrackerManager _0024this;

		[Token(Token = "0x4003FF9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003FFA")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003FFB")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x4003FFC")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		private static Func<bool> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x17000C01")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600542F")]
			[Address(RVA = "0x8D3128", Offset = "0x8D3128", VA = "0x8D3128", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C02")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005430")]
			[Address(RVA = "0x8D3130", Offset = "0x8D3130", VA = "0x8D3130", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600542D")]
		[Address(RVA = "0x8D29E0", Offset = "0x8D29E0", VA = "0x8D29E0")]
		[DebuggerHidden]
		public _003CEnableTrackers_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600542E")]
		[Address(RVA = "0x8D2F68", Offset = "0x8D2F68", VA = "0x8D2F68", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005431")]
		[Address(RVA = "0x8D3138", Offset = "0x8D3138", VA = "0x8D3138", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005432")]
		[Address(RVA = "0x8D314C", Offset = "0x8D314C", VA = "0x8D314C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005433")]
		[Address(RVA = "0x8D31B0", Offset = "0x8D31B0", VA = "0x8D31B0")]
		private static bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x400160C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	private Coroutine _waitCoroutine;

	[Token(Token = "0x400160D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	private TrackerBase[] _trackers;

	[Token(Token = "0x600177E")]
	[Address(RVA = "0x8D22B8", Offset = "0x8D22B8", VA = "0x8D22B8")]
	public TrackerManager()
	{
	}

	[Token(Token = "0x600177F")]
	[Address(RVA = "0x8D2328", Offset = "0x8D2328", VA = "0x8D2328", Slot = "5")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6001780")]
	[Address(RVA = "0x8D2940", Offset = "0x8D2940", VA = "0x8D2940")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6001781")]
	[Address(RVA = "0x8D2974", Offset = "0x8D2974", VA = "0x8D2974")]
	[DebuggerHidden]
	private IEnumerator EnableTrackers()
	{
		return null;
	}

	[Token(Token = "0x6001782")]
	[Address(RVA = "0x8D29E8", Offset = "0x8D29E8", VA = "0x8D29E8")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6001783")]
	[Address(RVA = "0x8D2A68", Offset = "0x8D2A68", VA = "0x8D2A68")]
	private bool CheckTrackerType(TrackerType trackerType, string objectId)
	{
		return default;
	}

	[Token(Token = "0x6001784")]
	[Address(RVA = "0x8D2B08", Offset = "0x8D2B08", VA = "0x8D2B08")]
	public TrackerProgression AddOrGetTrackerProgression(string objectId, TrackerType trackerType, string specifier, long goal, Action<TrackerProgression> onComplete, [Optional] string location)
	{
		return null;
	}

	[Token(Token = "0x6001785")]
	[Address(RVA = "0x8D2BD0", Offset = "0x8D2BD0", VA = "0x8D2BD0")]
	public TrackerProgression AddOrGetTrackerProgression(string objectId, TrackerType trackerType, string specifier, long goal, Action<TrackerProgression> onComplete, long goalCount, bool trackValue, [Optional] string location)
	{
		return null;
	}

	[Token(Token = "0x6001786")]
	[Address(RVA = "0x8D2CB4", Offset = "0x8D2CB4", VA = "0x8D2CB4")]
	public TrackerProgression AddOrGetTrackerProgression(string objectId, TriggerDefinition triggerDef, Action<TrackerProgression> onComplete)
	{
		return null;
	}

	[Token(Token = "0x6001787")]
	[Address(RVA = "0x8D2D84", Offset = "0x8D2D84", VA = "0x8D2D84")]
	public List<TrackerProgression> GetTrackerProgression(string objectId, Action<TrackerProgression> onComplete)
	{
		return null;
	}

	[Token(Token = "0x6001788")]
	[Address(RVA = "0x8D2E6C", Offset = "0x8D2E6C", VA = "0x8D2E6C")]
	public int RemoveTrackerProgressions(string objectId)
	{
		return default;
	}

	[Token(Token = "0x6001789")]
	[Address(RVA = "0x8D2EF8", Offset = "0x8D2EF8", VA = "0x8D2EF8")]
	public void RemoveUnusedTrackerProgressions()
	{
	}
}
