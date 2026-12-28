using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200041E")]
public class EventDailyChallengesPanel : BaseTemplatePanel, IPlayerFeedbackPanel
{
	[Token(Token = "0x2000D08")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83A248", Offset = "0x83A248")]
	private sealed class _003CPopulatePanel_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400412E")]
		[FieldOffset(Offset = "0x10")]
		internal EventDailyChallengesPanel _0024this;

		[Token(Token = "0x400412F")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4004130")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4004131")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000C4B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005543")]
			[Address(RVA = "0x93CF3C", Offset = "0x93CF3C", VA = "0x93CF3C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C4C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005544")]
			[Address(RVA = "0x93CF44", Offset = "0x93CF44", VA = "0x93CF44", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005541")]
		[Address(RVA = "0x93BAD0", Offset = "0x93BAD0", VA = "0x93BAD0")]
		[DebuggerHidden]
		public _003CPopulatePanel_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005542")]
		[Address(RVA = "0x93CDBC", Offset = "0x93CDBC", VA = "0x93CDBC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005545")]
		[Address(RVA = "0x93CF4C", Offset = "0x93CF4C", VA = "0x93CF4C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005546")]
		[Address(RVA = "0x93CF60", Offset = "0x93CF60", VA = "0x93CF60", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D09")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83A2A8", Offset = "0x83A2A8")]
	private sealed class _003CPopulateChallenges_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004132")]
		[FieldOffset(Offset = "0x10")]
		internal List<Challenge> _003CmilestoneChallenges_003E__0;

		[Token(Token = "0x4004133")]
		[FieldOffset(Offset = "0x18")]
		internal SoftReference _003CchallengeLineRef_003E__1;

		[Token(Token = "0x4004134")]
		[FieldOffset(Offset = "0x20")]
		internal SoftReference.ResourceAsyncRequest _003Crequest_003E__1;

		[Token(Token = "0x4004135")]
		[FieldOffset(Offset = "0x28")]
		internal SoftReference _003CcycleBreakRef_003E__2;

		[Token(Token = "0x4004136")]
		[FieldOffset(Offset = "0x30")]
		internal SoftReference.ResourceAsyncRequest _003Crequest_003E__2;

		[Token(Token = "0x4004137")]
		[FieldOffset(Offset = "0x38")]
		internal EventDailyChallengesPanel _0024this;

		[Token(Token = "0x4004138")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x4004139")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x400413A")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x17000C4D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005549")]
			[Address(RVA = "0x93C424", Offset = "0x93C424", VA = "0x93C424", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C4E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600554A")]
			[Address(RVA = "0x93C42C", Offset = "0x93C42C", VA = "0x93C42C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005547")]
		[Address(RVA = "0x93BB44", Offset = "0x93BB44", VA = "0x93BB44")]
		[DebuggerHidden]
		public _003CPopulateChallenges_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005548")]
		[Address(RVA = "0x93BFC8", Offset = "0x93BFC8", VA = "0x93BFC8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600554B")]
		[Address(RVA = "0x93C434", Offset = "0x93C434", VA = "0x93C434", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600554C")]
		[Address(RVA = "0x93C448", Offset = "0x93C448", VA = "0x93C448", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D0A")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83A308", Offset = "0x83A308")]
	private sealed class _003CPopulateGroups_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400413B")]
		[FieldOffset(Offset = "0x10")]
		internal int _003Ccount_003E__0;

		[Token(Token = "0x400413C")]
		[FieldOffset(Offset = "0x18")]
		internal SoftReference _003CgroupRef_003E__0;

		[Token(Token = "0x400413D")]
		[FieldOffset(Offset = "0x20")]
		internal SoftReference.ResourceAsyncRequest _003Crequest_003E__0;

		[Token(Token = "0x400413E")]
		[FieldOffset(Offset = "0x28")]
		internal GameObject _003CgroupPrefab_003E__0;

		[Token(Token = "0x400413F")]
		[FieldOffset(Offset = "0x30")]
		internal bool _003ChasSeenCurrentGroup_003E__0;

		[Token(Token = "0x4004140")]
		[FieldOffset(Offset = "0x34")]
		internal int _003Ci_003E__1;

		[Token(Token = "0x4004141")]
		[FieldOffset(Offset = "0x38")]
		internal KeyValuePair<string, MilestoneGroup> _003Cgroup_003E__2;

		[Token(Token = "0x4004142")]
		[FieldOffset(Offset = "0x48")]
		internal MilestoneEventGroupsData.MilestoneGroupDefinition _003CgroupDef_003E__2;

		[Token(Token = "0x4004143")]
		[FieldOffset(Offset = "0x78")]
		internal GameObject _003CgroupObj_003E__3;

		[Token(Token = "0x4004144")]
		[FieldOffset(Offset = "0x80")]
		internal Animator _003CgroupAnimator_003E__4;

		[Token(Token = "0x4004145")]
		[FieldOffset(Offset = "0x88")]
		internal LayoutElement _003Celement_003E__5;

		[Token(Token = "0x4004146")]
		[FieldOffset(Offset = "0x90")]
		internal float _003CmaxHeight_003E__5;

		[Token(Token = "0x4004147")]
		[FieldOffset(Offset = "0x94")]
		internal float _003CelapsedTime_003E__5;

		[Token(Token = "0x4004148")]
		[FieldOffset(Offset = "0x98")]
		internal EventDailyChallengesPanel _0024this;

		[Token(Token = "0x4004149")]
		[FieldOffset(Offset = "0xA0")]
		internal object _0024current;

		[Token(Token = "0x400414A")]
		[FieldOffset(Offset = "0xA8")]
		internal bool _0024disposing;

		[Token(Token = "0x400414B")]
		[FieldOffset(Offset = "0xAC")]
		internal int _0024PC;

		[Token(Token = "0x17000C4F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600554F")]
			[Address(RVA = "0x93CD34", Offset = "0x93CD34", VA = "0x93CD34", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C50")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005550")]
			[Address(RVA = "0x93CD3C", Offset = "0x93CD3C", VA = "0x93CD3C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600554D")]
		[Address(RVA = "0x93BBB8", Offset = "0x93BBB8", VA = "0x93BBB8")]
		[DebuggerHidden]
		public _003CPopulateGroups_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x600554E")]
		[Address(RVA = "0x93C4AC", Offset = "0x93C4AC", VA = "0x93C4AC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005551")]
		[Address(RVA = "0x93CD44", Offset = "0x93CD44", VA = "0x93CD44", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005552")]
		[Address(RVA = "0x93CD58", Offset = "0x93CD58", VA = "0x93CD58", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D0B")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83A368", Offset = "0x83A368")]
	private sealed class _003CWaitAndDeletePanel_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400414C")]
		[FieldOffset(Offset = "0x10")]
		internal EventDailyChallengesPanel _0024this;

		[Token(Token = "0x400414D")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x400414E")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x400414F")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000C51")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005555")]
			[Address(RVA = "0x93D15C", Offset = "0x93D15C", VA = "0x93D15C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C52")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005556")]
			[Address(RVA = "0x93D164", Offset = "0x93D164", VA = "0x93D164", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005553")]
		[Address(RVA = "0x93BFC0", Offset = "0x93BFC0", VA = "0x93BFC0")]
		[DebuggerHidden]
		public _003CWaitAndDeletePanel_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6005554")]
		[Address(RVA = "0x93CFC4", Offset = "0x93CFC4", VA = "0x93CFC4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005557")]
		[Address(RVA = "0x93D16C", Offset = "0x93D16C", VA = "0x93D16C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005558")]
		[Address(RVA = "0x93D180", Offset = "0x93D180", VA = "0x93D180", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001890")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private Button _closeButton;

	[Token(Token = "0x4001891")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private MilestoneEventSkinsData _skinsData;

	[Token(Token = "0x4001892")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private GameObject _rules;

	[Token(Token = "0x4001893")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	private GameObject _noMilestoneRoot;

	[Token(Token = "0x4001894")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	private Transform _groupsRoot;

	[Token(Token = "0x4001895")]
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	private Transform _challengesRoot;

	[Token(Token = "0x4001896")]
	[FieldOffset(Offset = "0xF8")]
	[SerializeField]
	private LayoutElement _dummyLayoutElement;

	[Token(Token = "0x4001897")]
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	[ReadOnly]
	private string _outroTriggerName;

	[Token(Token = "0x4001898")]
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	[ReadOnly]
	private string _endStateName;

	[Token(Token = "0x4001899")]
	[FieldOffset(Offset = "0x110")]
	[SerializeField]
	private string _completeGroupTrigger;

	[Token(Token = "0x400189A")]
	[FieldOffset(Offset = "0x118")]
	[SerializeField]
	private string _isCompletedGroupTrigger;

	[Token(Token = "0x400189B")]
	[FieldOffset(Offset = "0x120")]
	[SerializeField]
	private string _inGroupTrigger;

	[Token(Token = "0x400189C")]
	[FieldOffset(Offset = "0x128")]
	[SerializeField]
	private string _groupCompletedState;

	[Token(Token = "0x400189D")]
	[FieldOffset(Offset = "0x130")]
	[SerializeField]
	private string _newGroupState;

	[Token(Token = "0x400189E")]
	[FieldOffset(Offset = "0x138")]
	[SerializeField]
	private float _speedTransitionNewWeek;

	[Token(Token = "0x400189F")]
	[FieldOffset(Offset = "0x140")]
	private Animator _animator;

	[Token(Token = "0x40018A0")]
	[FieldOffset(Offset = "0x148")]
	private SimpleRoutine _instantiationRoutine;

	[Token(Token = "0x40018A1")]
	[FieldOffset(Offset = "0x150")]
	private List<GameObject> _instantiatedObjects;

	[Token(Token = "0x40018A2")]
	[FieldOffset(Offset = "0x158")]
	private MilestoneEventGroupsData _groupsData;

	[Token(Token = "0x600197E")]
	[Address(RVA = "0x93AFF8", Offset = "0x93AFF8", VA = "0x93AFF8")]
	public EventDailyChallengesPanel()
	{
	}

	[Token(Token = "0x600197F")]
	[Address(RVA = "0x93B0B8", Offset = "0x93B0B8", VA = "0x93B0B8", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6001980")]
	[Address(RVA = "0x93B144", Offset = "0x93B144", VA = "0x93B144", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6001981")]
	[Address(RVA = "0x93B3F0", Offset = "0x93B3F0", VA = "0x93B3F0", Slot = "11")]
	protected override void OnDeactivate()
	{
	}

	[Token(Token = "0x6001982")]
	[Address(RVA = "0x93B514", Offset = "0x93B514", VA = "0x93B514", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001983")]
	[Address(RVA = "0x93B5F0", Offset = "0x93B5F0", VA = "0x93B5F0", Slot = "20")]
	public void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition populationInfo)
	{
	}

	[Token(Token = "0x6001984")]
	[Address(RVA = "0x93B8C8", Offset = "0x93B8C8", VA = "0x93B8C8", Slot = "19")]
	public override List<SoftReference> GetAllSoftReferences()
	{
		return null;
	}

	[Token(Token = "0x6001985")]
	[Address(RVA = "0x93B5F4", Offset = "0x93B5F4", VA = "0x93B5F4")]
	private void Refresh()
	{
	}

	[Token(Token = "0x6001986")]
	[Address(RVA = "0x93BA64", Offset = "0x93BA64", VA = "0x93BA64")]
	[DebuggerHidden]
	private IEnumerator PopulatePanel()
	{
		return null;
	}

	[Token(Token = "0x6001987")]
	[Address(RVA = "0x93BAD8", Offset = "0x93BAD8", VA = "0x93BAD8")]
	[DebuggerHidden]
	private IEnumerator PopulateChallenges()
	{
		return null;
	}

	[Token(Token = "0x6001988")]
	[Address(RVA = "0x93BB4C", Offset = "0x93BB4C", VA = "0x93BB4C")]
	[DebuggerHidden]
	private IEnumerator PopulateGroups()
	{
		return null;
	}

	[Token(Token = "0x6001989")]
	[Address(RVA = "0x93BBC0", Offset = "0x93BBC0", VA = "0x93BBC0")]
	private void OnChallengeAdded(ChallengeLine dailyChallenge)
	{
	}

	[Token(Token = "0x600198A")]
	[Address(RVA = "0x93BC44", Offset = "0x93BC44", VA = "0x93BC44")]
	private void OnSpecialOfferClicked(MilestoneEventCycleBreakUI cycleBreakUI)
	{
	}

	[Token(Token = "0x600198B")]
	[Address(RVA = "0x93BCE4", Offset = "0x93BCE4", VA = "0x93BCE4")]
	private void OnLoadSceneFromChallenge(ChallengeLine dailyChallenge)
	{
	}

	[Token(Token = "0x600198C")]
	[Address(RVA = "0x93BD84", Offset = "0x93BD84", VA = "0x93BD84")]
	private GameObject InstantiateGroup(string groupId, MilestoneGroup group, MilestoneEventGroupsData.MilestoneGroupDefinition groupDef, GameObject groupPrefab)
	{
		return null;
	}

	[Token(Token = "0x600198D")]
	[Address(RVA = "0x93B52C", Offset = "0x93B52C", VA = "0x93B52C")]
	public void Close()
	{
	}

	[Token(Token = "0x600198E")]
	[Address(RVA = "0x93BF54", Offset = "0x93BF54", VA = "0x93BF54")]
	[DebuggerHidden]
	private IEnumerator WaitAndDeletePanel()
	{
		return null;
	}
}
