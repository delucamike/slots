using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

[Token(Token = "0x20004A3")]
public class SlotHUDCollectiblesVFX : MonoBehaviour
{
	[Token(Token = "0x2000D7D")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83FE28", Offset = "0x83FE28")]
	private sealed class _003CActivateCollectibleVFX_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400439C")]
		[FieldOffset(Offset = "0x10")]
		internal CollectiblesData.CollectiblesDictionaryEntry collectibleDictEntry;

		[Token(Token = "0x400439D")]
		[FieldOffset(Offset = "0x18")]
		internal SlotHUDCollectiblesVFX _0024this;

		[Token(Token = "0x400439E")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x400439F")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40043A0")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000D05")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60057B4")]
			[Address(RVA = "0x188F98C", Offset = "0x188F98C", VA = "0x188F98C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D06")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60057B5")]
			[Address(RVA = "0x188F994", Offset = "0x188F994", VA = "0x188F994", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60057B2")]
		[Address(RVA = "0x188E9F4", Offset = "0x188E9F4", VA = "0x188E9F4")]
		[DebuggerHidden]
		public _003CActivateCollectibleVFX_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60057B3")]
		[Address(RVA = "0x188F740", Offset = "0x188F740", VA = "0x188F740", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60057B6")]
		[Address(RVA = "0x188F99C", Offset = "0x188F99C", VA = "0x188F99C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60057B7")]
		[Address(RVA = "0x188F9B0", Offset = "0x188F9B0", VA = "0x188F9B0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D7E")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83FE88", Offset = "0x83FE88")]
	private sealed class _003CHandleTargetReached_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40043A1")]
		[FieldOffset(Offset = "0x10")]
		internal Animator animator;

		[Token(Token = "0x40043A2")]
		[FieldOffset(Offset = "0x18")]
		internal string animationName;

		[Token(Token = "0x40043A3")]
		[FieldOffset(Offset = "0x20")]
		internal int totalNumberOfIcons;

		[Token(Token = "0x40043A4")]
		[FieldOffset(Offset = "0x28")]
		internal GameObject currentInstance;

		[Token(Token = "0x40043A5")]
		[FieldOffset(Offset = "0x30")]
		internal SlotHUDCollectiblesVFX _0024this;

		[Token(Token = "0x40043A6")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x40043A7")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x40043A8")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000D07")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60057BA")]
			[Address(RVA = "0x188FE6C", Offset = "0x188FE6C", VA = "0x188FE6C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D08")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60057BB")]
			[Address(RVA = "0x188FE74", Offset = "0x188FE74", VA = "0x188FE74", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60057B8")]
		[Address(RVA = "0x188EAC8", Offset = "0x188EAC8", VA = "0x188EAC8")]
		[DebuggerHidden]
		public _003CHandleTargetReached_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60057B9")]
		[Address(RVA = "0x188FB80", Offset = "0x188FB80", VA = "0x188FB80", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60057BC")]
		[Address(RVA = "0x188FE7C", Offset = "0x188FE7C", VA = "0x188FE7C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60057BD")]
		[Address(RVA = "0x188FE90", Offset = "0x188FE90", VA = "0x188FE90", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D7F")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83FEE8", Offset = "0x83FEE8")]
	private sealed class _003CDelayedDestruction_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40043A9")]
		[FieldOffset(Offset = "0x10")]
		internal float delay;

		[Token(Token = "0x40043AA")]
		[FieldOffset(Offset = "0x18")]
		internal GameObject objectToDeactivate;

		[Token(Token = "0x40043AB")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x40043AC")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x40043AD")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000D09")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60057C0")]
			[Address(RVA = "0x188FAF8", Offset = "0x188FAF8", VA = "0x188FAF8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D0A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60057C1")]
			[Address(RVA = "0x188FB00", Offset = "0x188FB00", VA = "0x188FB00", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60057BE")]
		[Address(RVA = "0x188EB5C", Offset = "0x188EB5C", VA = "0x188EB5C")]
		[DebuggerHidden]
		public _003CDelayedDestruction_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x60057BF")]
		[Address(RVA = "0x188FA14", Offset = "0x188FA14", VA = "0x188FA14", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60057C2")]
		[Address(RVA = "0x188FB08", Offset = "0x188FB08", VA = "0x188FB08", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60057C3")]
		[Address(RVA = "0x188FB1C", Offset = "0x188FB1C", VA = "0x188FB1C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D80")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83FF48", Offset = "0x83FF48")]
	private sealed class _003CActivateAccurateNumberOfIconsAndStartAnims_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40043AE")]
		[FieldOffset(Offset = "0x10")]
		internal int _003CnumberOfInstancesActivated_003E__0;

		[Token(Token = "0x40043AF")]
		[FieldOffset(Offset = "0x14")]
		internal int _003CnumberOfInstancesToActivate_003E__0;

		[Token(Token = "0x40043B0")]
		[FieldOffset(Offset = "0x18")]
		internal CollectiblesData.CollectiblesDictionaryEntry collectibleDictEntry;

		[Token(Token = "0x40043B1")]
		[FieldOffset(Offset = "0x20")]
		internal string _003CatlasId_003E__0;

		[Token(Token = "0x40043B2")]
		[FieldOffset(Offset = "0x28")]
		internal GameObject[] _0024locvar0;

		[Token(Token = "0x40043B3")]
		[FieldOffset(Offset = "0x30")]
		internal int _0024locvar1;

		[Token(Token = "0x40043B4")]
		[FieldOffset(Offset = "0x38")]
		internal GameObject _003CvfxInstance_003E__1;

		[Token(Token = "0x40043B5")]
		[FieldOffset(Offset = "0x40")]
		internal TextMeshProUGUI _003CvfxText_003E__2;

		[Token(Token = "0x40043B6")]
		[FieldOffset(Offset = "0x48")]
		internal Animator _003CvfxAnimator_003E__2;

		[Token(Token = "0x40043B7")]
		[FieldOffset(Offset = "0x50")]
		internal int _003CrandomTrajectory_003E__3;

		[Token(Token = "0x40043B8")]
		[FieldOffset(Offset = "0x58")]
		internal SlotHUDCollectiblesVFX _0024this;

		[Token(Token = "0x40043B9")]
		[FieldOffset(Offset = "0x60")]
		internal object _0024current;

		[Token(Token = "0x40043BA")]
		[FieldOffset(Offset = "0x68")]
		internal bool _0024disposing;

		[Token(Token = "0x40043BB")]
		[FieldOffset(Offset = "0x6C")]
		internal int _0024PC;

		[Token(Token = "0x17000D0B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60057C6")]
			[Address(RVA = "0x188F6B8", Offset = "0x188F6B8", VA = "0x188F6B8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D0C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60057C7")]
			[Address(RVA = "0x188F6C0", Offset = "0x188F6C0", VA = "0x188F6C0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60057C4")]
		[Address(RVA = "0x188ED30", Offset = "0x188ED30", VA = "0x188ED30")]
		[DebuggerHidden]
		public _003CActivateAccurateNumberOfIconsAndStartAnims_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x60057C5")]
		[Address(RVA = "0x188F14C", Offset = "0x188F14C", VA = "0x188F14C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60057C8")]
		[Address(RVA = "0x188F6C8", Offset = "0x188F6C8", VA = "0x188F6C8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60057C9")]
		[Address(RVA = "0x188F6DC", Offset = "0x188F6DC", VA = "0x188F6DC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001C82")]
	[FieldOffset(Offset = "0x18")]
	public Action<int, int, float> OnFirstTargetReached;

	[Token(Token = "0x4001C83")]
	[FieldOffset(Offset = "0x20")]
	public float DelayBetweenIconSpawns;

	[Token(Token = "0x4001C84")]
	[FieldOffset(Offset = "0x24")]
	public float DelayBeforeDestruction;

	[Token(Token = "0x4001C85")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private GameObject _collectibleVFX;

	[Token(Token = "0x4001C86")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private GameObject _explosionVFX;

	[Token(Token = "0x4001C87")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private Transform _collectibleVFXOrigin;

	[Token(Token = "0x4001C88")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private GameObject _collectibleVFXChallengeTarget;

	[Token(Token = "0x4001C89")]
	[FieldOffset(Offset = "0x48")]
	private bool _waitingForCollectibleVFX;

	[Token(Token = "0x4001C8A")]
	[FieldOffset(Offset = "0x50")]
	private GameObject[] _collectibleVFXInstances;

	[Token(Token = "0x4001C8B")]
	[FieldOffset(Offset = "0x58")]
	private SimpleRoutine _collectibleVFXRoutine;

	[Token(Token = "0x4001C8C")]
	[FieldOffset(Offset = "0x60")]
	private SimpleRoutine _activateAnimationsRoutine;

	[Token(Token = "0x4001C8D")]
	[FieldOffset(Offset = "0x68")]
	private int _quantity;

	[Token(Token = "0x4001C8E")]
	[FieldOffset(Offset = "0x70")]
	private MilestoneCollectibleThresholdsDatabase _milestoneThreshold;

	[Token(Token = "0x4001C8F")]
	[FieldOffset(Offset = "0x78")]
	private GameObject _lastInstance;

	[Token(Token = "0x4001C90")]
	private const int _kMaxNumberOfIcons = 10;

	[Token(Token = "0x4001C91")]
	[FieldOffset(Offset = "0x80")]
	private bool _hasReachedFirstTarget;

	[Token(Token = "0x4001C92")]
	[FieldOffset(Offset = "0x81")]
	private bool _isIPhoneX;

	[Token(Token = "0x4001C93")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83FDC8", Offset = "0x83FDC8")]
	private static Predicate<MilestoneCollectibleThresholdsDatabase.MilestoneCollectibleThresholdData> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x6001D0C")]
	[Address(RVA = "0x188E59C", Offset = "0x188E59C", VA = "0x188E59C")]
	public SlotHUDCollectiblesVFX()
	{
	}

	[Token(Token = "0x6001D0D")]
	[Address(RVA = "0x188E5AC", Offset = "0x188E5AC", VA = "0x188E5AC")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6001D0E")]
	[Address(RVA = "0x188E72C", Offset = "0x188E72C", VA = "0x188E72C")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6001D0F")]
	[Address(RVA = "0x188E82C", Offset = "0x188E82C", VA = "0x188E82C")]
	private void OnCollectibleChallengesCollected(CollectiblesData.CollectiblesDictionaryEntry collectibleDictEntry, int quantity)
	{
	}

	[Token(Token = "0x6001D10")]
	[Address(RVA = "0x188E968", Offset = "0x188E968", VA = "0x188E968")]
	[DebuggerHidden]
	private IEnumerator ActivateCollectibleVFX(CollectiblesData.CollectiblesDictionaryEntry collectibleDictEntry)
	{
		return null;
	}

	[Token(Token = "0x6001D11")]
	[Address(RVA = "0x188E9FC", Offset = "0x188E9FC", VA = "0x188E9FC")]
	[DebuggerHidden]
	private IEnumerator HandleTargetReached(GameObject currentInstance, Animator animator, string animationName, int totalNumberOfIcons)
	{
		return null;
	}

	[Token(Token = "0x6001D12")]
	[Address(RVA = "0x188EAD0", Offset = "0x188EAD0", VA = "0x188EAD0")]
	[DebuggerHidden]
	private IEnumerator DelayedDestruction(GameObject objectToDeactivate, float delay)
	{
		return null;
	}

	[Token(Token = "0x6001D13")]
	[Address(RVA = "0x188EB64", Offset = "0x188EB64", VA = "0x188EB64")]
	private string GetChallengeAtlasTitle(CollectiblesData.CollectiblesDictionaryEntry collectibleDictEntry)
	{
		return null;
	}

	[Token(Token = "0x6001D14")]
	[Address(RVA = "0x188ECA4", Offset = "0x188ECA4", VA = "0x188ECA4")]
	[DebuggerHidden]
	private IEnumerator ActivateAccurateNumberOfIconsAndStartAnims(CollectiblesData.CollectiblesDictionaryEntry collectibleDictEntry)
	{
		return null;
	}

	[Token(Token = "0x6001D15")]
	[Address(RVA = "0x188ED38", Offset = "0x188ED38", VA = "0x188ED38")]
	private int GetNumberOfIconsCorrespondingToCollectibles()
	{
		return default;
	}

	[Token(Token = "0x6001D16")]
	[Address(RVA = "0x188F008", Offset = "0x188F008", VA = "0x188F008")]
	private void InstantiateVFXGameObjects()
	{
	}

	[Token(Token = "0x6001D17")]
	[Address(RVA = "0x188F118", Offset = "0x188F118", VA = "0x188F118")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83FE18", Offset = "0x83FE18")]
	private static bool _003CGetNumberOfIconsCorrespondingToCollectibles_003Em__0(MilestoneCollectibleThresholdsDatabase.MilestoneCollectibleThresholdData x)
	{
		return default;
	}
}
