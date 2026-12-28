using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000359")]
public class MilestoneEventCycleUI : MonoBehaviour
{
	[Token(Token = "0x2000CB9")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x835404", Offset = "0x835404")]
	private sealed class _003CPlayFrameAnimation_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003F7A")]
		[FieldOffset(Offset = "0x10")]
		internal MilestoneEventCycleUI _0024this;

		[Token(Token = "0x4003F7B")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003F7C")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003F7D")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000BE5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60053C4")]
			[Address(RVA = "0x18A76B4", Offset = "0x18A76B4", VA = "0x18A76B4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BE6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60053C5")]
			[Address(RVA = "0x18A76BC", Offset = "0x18A76BC", VA = "0x18A76BC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60053C2")]
		[Address(RVA = "0x18A6C2C", Offset = "0x18A6C2C", VA = "0x18A6C2C")]
		[DebuggerHidden]
		public _003CPlayFrameAnimation_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60053C3")]
		[Address(RVA = "0x18A7400", Offset = "0x18A7400", VA = "0x18A7400", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60053C6")]
		[Address(RVA = "0x18A76C4", Offset = "0x18A76C4", VA = "0x18A76C4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60053C7")]
		[Address(RVA = "0x18A76D8", Offset = "0x18A76D8", VA = "0x18A76D8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001469")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Animator _animator;

	[Token(Token = "0x400146A")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private GameObject _cycleFull;

	[Token(Token = "0x400146B")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private GameObject _cycleComingSoon;

	[Token(Token = "0x400146C")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private GameObject _cycleMissed;

	[Token(Token = "0x400146D")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private GameObject _successfullyCompletedCheck;

	[Token(Token = "0x400146E")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private GameObject _vfxGlow;

	[Token(Token = "0x400146F")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private Text _cycleTitle;

	[Token(Token = "0x4001470")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private Text _toolTipText;

	[Token(Token = "0x4001471")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private TextMeshProUGUI _toolTipTextLeft;

	[Token(Token = "0x4001472")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private TextMeshProUGUI _toolTipTextRight;

	[Token(Token = "0x4001473")]
	[FieldOffset(Offset = "0x68")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x835368", Offset = "0x835368")]
	[SerializeField]
	private string _frameInTrigger;

	[Token(Token = "0x4001474")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private string _frameIdleTrigger;

	[Token(Token = "0x4001475")]
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	private string _tooltipOpenTrigger;

	[Token(Token = "0x4001476")]
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	private string _tooltipCloseTrigger;

	[Token(Token = "0x4001477")]
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	private string _tooltipFrameActivated;

	[Token(Token = "0x4001478")]
	[FieldOffset(Offset = "0x0")]
	private static string _sChallengeRewardsLocKey;

	[Token(Token = "0x4001479")]
	[FieldOffset(Offset = "0x8")]
	private static string _sCoinsLabelLocKey;

	[Token(Token = "0x400147A")]
	[FieldOffset(Offset = "0x10")]
	private static string _sEllenPointsLabelLocKey;

	[Token(Token = "0x400147B")]
	[FieldOffset(Offset = "0x90")]
	private bool _currentlyShowingTooltip;

	[Token(Token = "0x400147C")]
	private const string _kShowTooltipName = "ShowTooltip";

	[Token(Token = "0x400147D")]
	[FieldOffset(Offset = "0x91")]
	private bool _isCurrentCycle;

	[Token(Token = "0x400147E")]
	[FieldOffset(Offset = "0x98")]
	private MilestoneCycle _currentCycle;

	[Token(Token = "0x400147F")]
	[FieldOffset(Offset = "0xA0")]
	private MilestoneEventCycleData.MilestoneCycleDefinition _currentCycleDef;

	[Token(Token = "0x4001480")]
	[FieldOffset(Offset = "0xC8")]
	private SimpleRoutine _routine;

	[Token(Token = "0x600155B")]
	[Address(RVA = "0x18A66AC", Offset = "0x18A66AC", VA = "0x18A66AC")]
	public MilestoneEventCycleUI()
	{
	}

	[Token(Token = "0x600155C")]
	[Address(RVA = "0x18A6744", Offset = "0x18A6744", VA = "0x18A6744")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x600155D")]
	[Address(RVA = "0x18A6758", Offset = "0x18A6758", VA = "0x18A6758")]
	public void Setup(string cycleId, MilestoneCycle cycle, MilestoneEventCycleData.MilestoneCycleDefinition cycleDef)
	{
	}

	[Token(Token = "0x600155E")]
	[Address(RVA = "0x18A6BC0", Offset = "0x18A6BC0", VA = "0x18A6BC0")]
	[DebuggerHidden]
	private IEnumerator PlayFrameAnimation()
	{
		return null;
	}

	[Token(Token = "0x600155F")]
	[Address(RVA = "0x18A6C34", Offset = "0x18A6C34", VA = "0x18A6C34")]
	public void ShowTooltip()
	{
	}

	[Token(Token = "0x6001560")]
	[Address(RVA = "0x18A6C44", Offset = "0x18A6C44", VA = "0x18A6C44")]
	public void ShowTooltip(bool shouldShow)
	{
	}

	[Token(Token = "0x6001561")]
	[Address(RVA = "0x18A71C0", Offset = "0x18A71C0", VA = "0x18A71C0")]
	private void GetRewards(out long coinsReward, out long ellenPointsReward)
	{
	}
}
