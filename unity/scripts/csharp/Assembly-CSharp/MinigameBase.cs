using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001BA")]
public abstract class MinigameBase : MonoBehaviour
{
	[Token(Token = "0x20001BB")]
	public enum MinigameStatus
	{
		[Token(Token = "0x4000872")]
		Idle,
		[Token(Token = "0x4000873")]
		InDemo,
		[Token(Token = "0x4000874")]
		Purchased,
		[Token(Token = "0x4000875")]
		InGame
	}

	[Token(Token = "0x2000B06")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821E28", Offset = "0x821E28")]
	private sealed class _003CPlayDemo_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40036AD")]
		[FieldOffset(Offset = "0x10")]
		internal MinigameBase _0024this;

		[Token(Token = "0x40036AE")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40036AF")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40036B0")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x1700099D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004BA0")]
			[Address(RVA = "0x18B3818", Offset = "0x18B3818", VA = "0x18B3818", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700099E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004BA1")]
			[Address(RVA = "0x18B3820", Offset = "0x18B3820", VA = "0x18B3820", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004B9E")]
		[Address(RVA = "0x18B344C", Offset = "0x18B344C", VA = "0x18B344C")]
		[DebuggerHidden]
		public _003CPlayDemo_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004B9F")]
		[Address(RVA = "0x18B3794", Offset = "0x18B3794", VA = "0x18B3794", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004BA2")]
		[Address(RVA = "0x18B3828", Offset = "0x18B3828", VA = "0x18B3828", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004BA3")]
		[Address(RVA = "0x18B383C", Offset = "0x18B383C", VA = "0x18B383C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x400086A")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	protected GameObject _miniGamePrefab;

	[Token(Token = "0x400086B")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	protected MinigameAnimScheduler _animScheduler;

	[Token(Token = "0x400086C")]
	[FieldOffset(Offset = "0x28")]
	protected Coroutine _demoCoroutine;

	[Token(Token = "0x400086D")]
	[FieldOffset(Offset = "0x30")]
	protected string _eventId;

	[Token(Token = "0x400086E")]
	[FieldOffset(Offset = "0x38")]
	public string IapId;

	[Token(Token = "0x400086F")]
	[FieldOffset(Offset = "0x40")]
	public bool IsFreebie;

	[Token(Token = "0x170000EE")]
	[field: Token(Token = "0x4000870")]
	[field: FieldOffset(Offset = "0x44")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821DBC", Offset = "0x821DBC")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x821DBC", Offset = "0x821DBC")]
	public MinigameStatus Status
	{
		[Token(Token = "0x60009D5")]
		[Address(RVA = "0x18B33D8", Offset = "0x18B33D8", VA = "0x18B33D8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821DF8", Offset = "0x821DF8")]
		get
		{
			return default;
		}
		[Token(Token = "0x60009D6")]
		[Address(RVA = "0x18B32C0", Offset = "0x18B32C0", VA = "0x18B32C0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x821E08", Offset = "0x821E08")]
		private set
		{
		}
	}

	[Token(Token = "0x60009D2")]
	[Address(RVA = "0x18B32B0", Offset = "0x18B32B0", VA = "0x18B32B0")]
	protected MinigameBase()
	{
	}

	[Token(Token = "0x60009D3")]
	[Address(RVA = "0x18B32B8", Offset = "0x18B32B8", VA = "0x18B32B8", Slot = "4")]
	protected virtual void Awake()
	{
	}

	[Token(Token = "0x60009D4")]
	[Address(RVA = "0x18B32C8", Offset = "0x18B32C8", VA = "0x18B32C8")]
	protected void RegisterAnimScheduler(MinigameAnimSchedulerListener[] listeners)
	{
	}

	[Token(Token = "0x60009D7")]
	[Address(RVA = "0x18B33E0", Offset = "0x18B33E0", VA = "0x18B33E0", Slot = "5")]
	[DebuggerHidden]
	protected virtual IEnumerator PlayDemo()
	{
		return null;
	}

	[Token(Token = "0x60009D8")]
	[Address(RVA = "0x18B3454", Offset = "0x18B3454", VA = "0x18B3454", Slot = "6")]
	public virtual void StartMinigame()
	{
	}

	[Token(Token = "0x60009D9")]
	[Address(RVA = "0x18B346C", Offset = "0x18B346C", VA = "0x18B346C")]
	public void StartDemo()
	{
	}

	[Token(Token = "0x60009DA")]
	[Address(RVA = "0x18B34B4", Offset = "0x18B34B4", VA = "0x18B34B4", Slot = "7")]
	public virtual void StopDemo()
	{
	}

	[Token(Token = "0x60009DB")]
	[Address(RVA = "0x18B34EC", Offset = "0x18B34EC", VA = "0x18B34EC", Slot = "8")]
	public virtual void ActivateMinigame(string eventId, bool saved)
	{
	}

	[Token(Token = "0x60009DC")]
	[Address(RVA = "0x18B34FC", Offset = "0x18B34FC", VA = "0x18B34FC")]
	protected void RemoveMinigameEvent()
	{
	}

	[Token(Token = "0x60009DD")]
	public abstract void SwitchPaytable(PaytableAsset paytable, ScriptedDemoStops demoCheatData);
}
