using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000405")]
public class MajorsRaceFreeSpinsController : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000406")]
	public struct ContestantVisual
	{
		[Token(Token = "0x4001800")]
		[FieldOffset(Offset = "0x0")]
		public GameObject Head;

		[Token(Token = "0x4001801")]
		[FieldOffset(Offset = "0x8")]
		public GameObject Body;

		[Token(Token = "0x4001802")]
		[FieldOffset(Offset = "0x10")]
		public string MajorSymbol;
	}

	[Token(Token = "0x2000CF3")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x839564", Offset = "0x839564")]
	private sealed class _003CPlayScoreAnimation_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40040A5")]
		[FieldOffset(Offset = "0x10")]
		internal uint step;

		[Token(Token = "0x40040A6")]
		[FieldOffset(Offset = "0x14")]
		internal uint totalSteps;

		[Token(Token = "0x40040A7")]
		[FieldOffset(Offset = "0x18")]
		internal uint playCount;

		[Token(Token = "0x40040A8")]
		[FieldOffset(Offset = "0x20")]
		internal AnimationClip[] _003Cclips_003E__0;

		[Token(Token = "0x40040A9")]
		[FieldOffset(Offset = "0x28")]
		internal AnimationClip _003Cclip_003E__0;

		[Token(Token = "0x40040AA")]
		[FieldOffset(Offset = "0x30")]
		internal float _003Ctime_003E__0;

		[Token(Token = "0x40040AB")]
		[FieldOffset(Offset = "0x38")]
		internal MajorsRaceFreeSpinsController _0024this;

		[Token(Token = "0x40040AC")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x40040AD")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x40040AE")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x17000C2F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60054D7")]
			[Address(RVA = "0x19403C4", Offset = "0x19403C4", VA = "0x19403C4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C30")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60054D8")]
			[Address(RVA = "0x19403CC", Offset = "0x19403CC", VA = "0x19403CC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60054D5")]
		[Address(RVA = "0x19400D4", Offset = "0x19400D4", VA = "0x19400D4")]
		[DebuggerHidden]
		public _003CPlayScoreAnimation_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60054D6")]
		[Address(RVA = "0x19400DC", Offset = "0x19400DC", VA = "0x19400DC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60054D9")]
		[Address(RVA = "0x19403D4", Offset = "0x19403D4", VA = "0x19403D4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60054DA")]
		[Address(RVA = "0x19403E8", Offset = "0x19403E8", VA = "0x19403E8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x60054DB")]
		[Address(RVA = "0x194044C", Offset = "0x194044C", VA = "0x194044C")]
		internal bool _003C_003Em__0(AnimationClip c)
		{
			return default;
		}
	}

	[Token(Token = "0x40017F5")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Text _progression;

	[Token(Token = "0x40017F6")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Text _prize;

	[Token(Token = "0x40017F7")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private ContestantVisual[] _contestantsVisuals;

	[Token(Token = "0x40017F8")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Animator _rootAnimator;

	[Token(Token = "0x40017F9")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private Animator _shuttleAnimator;

	[Token(Token = "0x40017FA")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private string _progressionTriggerName;

	[Token(Token = "0x40017FB")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private string _progressionClipName;

	[Token(Token = "0x40017FC")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private string _thresholdReachedTriggerName;

	[Token(Token = "0x40017FD")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private string _thresholdReachedRootTriggerName;

	[Token(Token = "0x40017FE")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	[ReadOnly]
	private string _nextPrizeLocalizationKey;

	[Token(Token = "0x40017FF")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	[ReadOnly]
	private string _maximumReachedLocalizationKey;

	[Token(Token = "0x60018F0")]
	[Address(RVA = "0x193FA3C", Offset = "0x193FA3C", VA = "0x193FA3C")]
	public MajorsRaceFreeSpinsController()
	{
	}

	[Token(Token = "0x60018F1")]
	[Address(RVA = "0x193FAE4", Offset = "0x193FAE4", VA = "0x193FAE4")]
	public void SetContestantVisual(string majorSymbol)
	{
	}

	[Token(Token = "0x60018F2")]
	[Address(RVA = "0x193FC84", Offset = "0x193FC84", VA = "0x193FC84")]
	public void UpdateProgression(uint currentStep, uint totalSteps)
	{
	}

	[Token(Token = "0x60018F3")]
	[Address(RVA = "0x193FEEC", Offset = "0x193FEEC", VA = "0x193FEEC")]
	public void ActivateThreshold(long prizeCredits)
	{
	}

	[Token(Token = "0x60018F4")]
	[Address(RVA = "0x1940020", Offset = "0x1940020", VA = "0x1940020")]
	[DebuggerHidden]
	public IEnumerator PlayScoreAnimation(uint step, uint totalSteps, uint playCount)
	{
		return null;
	}
}
