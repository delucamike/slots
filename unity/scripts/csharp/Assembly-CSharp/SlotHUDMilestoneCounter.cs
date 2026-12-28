using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20004A4")]
public class SlotHUDMilestoneCounter : MonoBehaviour
{
	[Token(Token = "0x2000D81")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x840018", Offset = "0x840018")]
	private sealed class _003CSubscribeToVFX_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40043BC")]
		[FieldOffset(Offset = "0x10")]
		internal SlotHUDMilestoneCounter _0024this;

		[Token(Token = "0x40043BD")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x40043BE")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x40043BF")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000D0D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60057CC")]
			[Address(RVA = "0x1891CC8", Offset = "0x1891CC8", VA = "0x1891CC8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D0E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60057CD")]
			[Address(RVA = "0x1891CD0", Offset = "0x1891CD0", VA = "0x1891CD0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60057CA")]
		[Address(RVA = "0x1890918", Offset = "0x1890918", VA = "0x1890918")]
		[DebuggerHidden]
		public _003CSubscribeToVFX_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60057CB")]
		[Address(RVA = "0x1891A28", Offset = "0x1891A28", VA = "0x1891A28", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60057CE")]
		[Address(RVA = "0x1891CD8", Offset = "0x1891CD8", VA = "0x1891CD8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60057CF")]
		[Address(RVA = "0x1891CEC", Offset = "0x1891CEC", VA = "0x1891CEC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D83")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x840088", Offset = "0x840088")]
	private sealed class _003CRefreshCounter_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40043C1")]
		[FieldOffset(Offset = "0x10")]
		internal List<Challenge> _003CmilestoneChallenges_003E__0;

		[Token(Token = "0x40043C2")]
		[FieldOffset(Offset = "0x18")]
		internal Challenge _003Cchallenge_003E__1;

		[Token(Token = "0x40043C3")]
		[FieldOffset(Offset = "0x20")]
		internal TrackerProgression _003CliveTracker_003E__1;

		[Token(Token = "0x40043C4")]
		[FieldOffset(Offset = "0x28")]
		internal int totalIncrement;

		[Token(Token = "0x40043C5")]
		[FieldOffset(Offset = "0x30")]
		internal long _003Ctotal_003E__2;

		[Token(Token = "0x40043C6")]
		[FieldOffset(Offset = "0x38")]
		internal int numberOfParticules;

		[Token(Token = "0x40043C7")]
		[FieldOffset(Offset = "0x40")]
		internal long _003Cincrement_003E__2;

		[Token(Token = "0x40043C8")]
		[FieldOffset(Offset = "0x48")]
		internal long _003Ci_003E__3;

		[Token(Token = "0x40043C9")]
		[FieldOffset(Offset = "0x50")]
		internal string _003CcollectibleCountString_003E__4;

		[Token(Token = "0x40043CA")]
		[FieldOffset(Offset = "0x58")]
		internal float delayBetweenIncrement;

		[Token(Token = "0x40043CB")]
		[FieldOffset(Offset = "0x60")]
		internal SlotHUDMilestoneCounter _0024this;

		[Token(Token = "0x40043CC")]
		[FieldOffset(Offset = "0x68")]
		internal object _0024current;

		[Token(Token = "0x40043CD")]
		[FieldOffset(Offset = "0x70")]
		internal bool _0024disposing;

		[Token(Token = "0x40043CE")]
		[FieldOffset(Offset = "0x74")]
		internal int _0024PC;

		[Token(Token = "0x40043CF")]
		[FieldOffset(Offset = "0x0")]
		private static Predicate<Challenge> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x17000D0F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60057D4")]
			[Address(RVA = "0x1891968", Offset = "0x1891968", VA = "0x1891968", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D10")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60057D5")]
			[Address(RVA = "0x1891970", Offset = "0x1891970", VA = "0x1891970", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60057D2")]
		[Address(RVA = "0x189123C", Offset = "0x189123C", VA = "0x189123C")]
		[DebuggerHidden]
		public _003CRefreshCounter_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60057D3")]
		[Address(RVA = "0x1891318", Offset = "0x1891318", VA = "0x1891318", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60057D6")]
		[Address(RVA = "0x1891978", Offset = "0x1891978", VA = "0x1891978", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60057D7")]
		[Address(RVA = "0x189198C", Offset = "0x189198C", VA = "0x189198C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x60057D8")]
		[Address(RVA = "0x18919F0", Offset = "0x18919F0", VA = "0x18919F0")]
		private static bool _003C_003Em__0(Challenge x)
		{
			return default;
		}
	}

	[Token(Token = "0x4001C94")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private TextMeshProUGUI _icon;

	[Token(Token = "0x4001C95")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Text _counter;

	[Token(Token = "0x4001C96")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private GameObject _counterRoot;

	[Token(Token = "0x4001C97")]
	[FieldOffset(Offset = "0x30")]
	private bool _isActive;

	[Token(Token = "0x4001C98")]
	[FieldOffset(Offset = "0x38")]
	private long _totalCollectibles;

	[Token(Token = "0x4001C99")]
	[FieldOffset(Offset = "0x40")]
	private long _collectiblesCount;

	[Token(Token = "0x4001C9A")]
	[FieldOffset(Offset = "0x48")]
	private long _newCollectiblesProgress;

	[Token(Token = "0x4001C9B")]
	[FieldOffset(Offset = "0x50")]
	private SlotHUDCollectiblesVFX _collectiblesVFXTrail;

	[Token(Token = "0x4001C9C")]
	[FieldOffset(Offset = "0x58")]
	private SimpleRoutine _subscribeToVFXRoutine;

	[Token(Token = "0x4001C9D")]
	[FieldOffset(Offset = "0x60")]
	private SimpleRoutine _refreshCounterRoutine;

	[Token(Token = "0x4001C9E")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83FFD8", Offset = "0x83FFD8")]
	private static Predicate<Challenge> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x6001D18")]
	[Address(RVA = "0x188FEF4", Offset = "0x188FEF4", VA = "0x188FEF4")]
	public SlotHUDMilestoneCounter()
	{
	}

	[Token(Token = "0x6001D19")]
	[Address(RVA = "0x188FEFC", Offset = "0x188FEFC", VA = "0x188FEFC")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001D1A")]
	[Address(RVA = "0x188FFCC", Offset = "0x188FFCC", VA = "0x188FFCC")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6001D1B")]
	[Address(RVA = "0x1890570", Offset = "0x1890570", VA = "0x1890570")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6001D1C")]
	[Address(RVA = "0x1890848", Offset = "0x1890848", VA = "0x1890848")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001D1D")]
	[Address(RVA = "0x1890504", Offset = "0x1890504", VA = "0x1890504")]
	[DebuggerHidden]
	private IEnumerator SubscribeToVFX()
	{
		return null;
	}

	[Token(Token = "0x6001D1E")]
	[Address(RVA = "0x1890920", Offset = "0x1890920", VA = "0x1890920")]
	private void OnSlotLoaded(SlotMachine currentSlotMachine)
	{
	}

	[Token(Token = "0x6001D1F")]
	[Address(RVA = "0x1890990", Offset = "0x1890990", VA = "0x1890990")]
	private void OnMilestoneUpdated(string challengeId)
	{
	}

	[Token(Token = "0x6001D20")]
	[Address(RVA = "0x1890224", Offset = "0x1890224", VA = "0x1890224")]
	private void OnChallengeStateUpdated(string challengeId)
	{
	}

	[Token(Token = "0x6001D21")]
	[Address(RVA = "0x18910A4", Offset = "0x18910A4", VA = "0x18910A4")]
	private void OnCollectibleChallengesCollected(int quantity, int numberOfParticules, float delayBetweenIncrement)
	{
	}

	[Token(Token = "0x6001D22")]
	[Address(RVA = "0x189099C", Offset = "0x189099C", VA = "0x189099C")]
	private void VerifyChallenge(Challenge challenge, string location)
	{
	}

	[Token(Token = "0x6001D23")]
	[Address(RVA = "0x1890BBC", Offset = "0x1890BBC", VA = "0x1890BBC")]
	private void UpdateCounter()
	{
	}

	[Token(Token = "0x6001D24")]
	[Address(RVA = "0x1891180", Offset = "0x1891180", VA = "0x1891180")]
	[DebuggerHidden]
	private IEnumerator RefreshCounter(int totalIncrement, int numberOfParticules, float delayBetweenIncrement)
	{
		return null;
	}

	[Token(Token = "0x6001D25")]
	[Address(RVA = "0x1891244", Offset = "0x1891244", VA = "0x1891244")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x840008", Offset = "0x840008")]
	private static bool _003CUpdateCounter_003Em__0(Challenge x)
	{
		return default;
	}
}
