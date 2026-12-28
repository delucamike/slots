using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000172")]
public class LW01S01BonusGameAnimation : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000173")]
	public class BonusFaceInRound
	{
		[Token(Token = "0x400068E")]
		[FieldOffset(Offset = "0x10")]
		public GameObject RoundOnGameObject;

		[Token(Token = "0x400068F")]
		[FieldOffset(Offset = "0x18")]
		public GameObject RoundOffGameObject;

		[Token(Token = "0x4000690")]
		[FieldOffset(Offset = "0x20")]
		public GameObject FaceInRoundGameObject;

		[Token(Token = "0x4000691")]
		[FieldOffset(Offset = "0x28")]
		public Image[] RoundOnImages;

		[Token(Token = "0x6000720")]
		[Address(RVA = "0x193C2E0", Offset = "0x193C2E0", VA = "0x193C2E0")]
		public BonusFaceInRound()
		{
		}
	}

	[Token(Token = "0x2000AAE")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F59C", Offset = "0x81F59C")]
	private sealed class _003CShowRandomFaces_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40034F0")]
		[FieldOffset(Offset = "0x10")]
		internal float _003CanimationDuration_003E__0;

		[Token(Token = "0x40034F1")]
		[FieldOffset(Offset = "0x14")]
		internal int _003CfacesShown_003E__0;

		[Token(Token = "0x40034F2")]
		[FieldOffset(Offset = "0x18")]
		internal float _003CareaForCurrentFace_003E__0;

		[Token(Token = "0x40034F3")]
		[FieldOffset(Offset = "0x1C")]
		internal float _003CareaUnderAnimationCurve_003E__0;

		[Token(Token = "0x40034F4")]
		[FieldOffset(Offset = "0x20")]
		internal int _003CnumberOfAreasUnderCurve_003E__0;

		[Token(Token = "0x40034F5")]
		[FieldOffset(Offset = "0x24")]
		internal float _003CareaPerFace_003E__0;

		[Token(Token = "0x40034F6")]
		[FieldOffset(Offset = "0x28")]
		internal int _003Ci_003E__1;

		[Token(Token = "0x40034F7")]
		[FieldOffset(Offset = "0x30")]
		internal LW01S01BonusGameAnimation _0024this;

		[Token(Token = "0x40034F8")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x40034F9")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x40034FA")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000935")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004A11")]
			[Address(RVA = "0x193C1D8", Offset = "0x193C1D8", VA = "0x193C1D8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000936")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004A12")]
			[Address(RVA = "0x193C1E0", Offset = "0x193C1E0", VA = "0x193C1E0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004A0F")]
		[Address(RVA = "0x193AE18", Offset = "0x193AE18", VA = "0x193AE18")]
		[DebuggerHidden]
		public _003CShowRandomFaces_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004A10")]
		[Address(RVA = "0x193BCEC", Offset = "0x193BCEC", VA = "0x193BCEC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004A13")]
		[Address(RVA = "0x193C1E8", Offset = "0x193C1E8", VA = "0x193C1E8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004A14")]
		[Address(RVA = "0x193C1FC", Offset = "0x193C1FC", VA = "0x193C1FC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000676")]
	[FieldOffset(Offset = "0x18")]
	[HideInInspector]
	public string PickedBonusGame;

	[Token(Token = "0x4000677")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private AnimationCurve _animationSpeedCurve;

	[Token(Token = "0x4000678")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private int _numberOfFacesToShow;

	[Token(Token = "0x4000679")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private string _roundOnSoundId;

	[Token(Token = "0x400067A")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private Animator _rootAnimator;

	[Token(Token = "0x400067B")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private float _delayInSecondsAfterLastFace;

	[Token(Token = "0x400067C")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private GameObject _roundOnGameObjectsParent;

	[Token(Token = "0x400067D")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private GameObject _roundOffGameObjectsParent;

	[Token(Token = "0x400067E")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private GameObject _faceInRoundGameObjectsParent;

	[Token(Token = "0x400067F")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private float _faceOffAlpha;

	[Token(Token = "0x4000680")]
	[FieldOffset(Offset = "0x64")]
	[SerializeField]
	private float _faceOnAlpha;

	[Token(Token = "0x4000681")]
	[FieldOffset(Offset = "0x68")]
	[ReadOnly]
	[SerializeField]
	private string _bonusEndAnimTriggerName;

	[Token(Token = "0x4000682")]
	[FieldOffset(Offset = "0x70")]
	[ReadOnly]
	[SerializeField]
	private string _bonusEndAnimStateName;

	[Token(Token = "0x4000683")]
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	private List<BonusFaceInRound> _bonusFacesInRounds;

	[Token(Token = "0x4000684")]
	[FieldOffset(Offset = "0x80")]
	private int _numberOfFaces;

	[Token(Token = "0x4000685")]
	[FieldOffset(Offset = "0x84")]
	private int _lastActivated;

	[Token(Token = "0x4000686")]
	[FieldOffset(Offset = "0x88")]
	private int _lastLastActivated;

	[Token(Token = "0x4000687")]
	[FieldOffset(Offset = "0x90")]
	private List<int> _validIndices;

	[Token(Token = "0x4000688")]
	[FieldOffset(Offset = "0x98")]
	private Image[] _roundOnImages;

	[Token(Token = "0x4000689")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F4EC", Offset = "0x81F4EC")]
	private static Predicate<BonusFaceInRound> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x400068A")]
	[FieldOffset(Offset = "0x8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F4FC", Offset = "0x81F4FC")]
	private static Predicate<BonusFaceInRound> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x400068B")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F50C", Offset = "0x81F50C")]
	private static Predicate<BonusFaceInRound> _003C_003Ef__am_0024cache2;

	[Token(Token = "0x400068C")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F51C", Offset = "0x81F51C")]
	private static Predicate<BonusFaceInRound> _003C_003Ef__am_0024cache3;

	[Token(Token = "0x400068D")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F52C", Offset = "0x81F52C")]
	private static Predicate<BonusFaceInRound> _003C_003Ef__am_0024cache4;

	[Token(Token = "0x6000714")]
	[Address(RVA = "0x193AB6C", Offset = "0x193AB6C", VA = "0x193AB6C")]
	public LW01S01BonusGameAnimation()
	{
	}

	[Token(Token = "0x6000715")]
	[Address(RVA = "0x193ABEC", Offset = "0x193ABEC", VA = "0x193ABEC")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000716")]
	[Address(RVA = "0x193AD78", Offset = "0x193AD78", VA = "0x193AD78")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000717")]
	[Address(RVA = "0x193AD0C", Offset = "0x193AD0C", VA = "0x193AD0C")]
	[DebuggerHidden]
	public IEnumerator ShowRandomFaces()
	{
		return null;
	}

	[Token(Token = "0x6000718")]
	[Address(RVA = "0x193AE20", Offset = "0x193AE20", VA = "0x193AE20")]
	private void TurnOffAllFaces()
	{
	}

	[Token(Token = "0x6000719")]
	[Address(RVA = "0x193B158", Offset = "0x193B158", VA = "0x193B158")]
	private void TurnOnRandomFace(bool isLastFace = false)
	{
	}

	[Token(Token = "0x600071A")]
	[Address(RVA = "0x193B608", Offset = "0x193B608", VA = "0x193B608")]
	private int GetBonusGameFaceIndex()
	{
		return default;
	}

	[Token(Token = "0x600071B")]
	[Address(RVA = "0x193B9F4", Offset = "0x193B9F4", VA = "0x193B9F4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F54C", Offset = "0x81F54C")]
	private static bool _003CGetBonusGameFaceIndex_003Em__0(BonusFaceInRound round)
	{
		return default;
	}

	[Token(Token = "0x600071C")]
	[Address(RVA = "0x193BA8C", Offset = "0x193BA8C", VA = "0x193BA8C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F55C", Offset = "0x81F55C")]
	private static bool _003CGetBonusGameFaceIndex_003Em__1(BonusFaceInRound round)
	{
		return default;
	}

	[Token(Token = "0x600071D")]
	[Address(RVA = "0x193BB24", Offset = "0x193BB24", VA = "0x193BB24")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F56C", Offset = "0x81F56C")]
	private static bool _003CGetBonusGameFaceIndex_003Em__2(BonusFaceInRound round)
	{
		return default;
	}

	[Token(Token = "0x600071E")]
	[Address(RVA = "0x193BBBC", Offset = "0x193BBBC", VA = "0x193BBBC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F57C", Offset = "0x81F57C")]
	private static bool _003CGetBonusGameFaceIndex_003Em__3(BonusFaceInRound round)
	{
		return default;
	}

	[Token(Token = "0x600071F")]
	[Address(RVA = "0x193BC54", Offset = "0x193BC54", VA = "0x193BC54")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F58C", Offset = "0x81F58C")]
	private static bool _003CGetBonusGameFaceIndex_003Em__4(BonusFaceInRound round)
	{
		return default;
	}
}
