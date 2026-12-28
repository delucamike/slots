using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200035A")]
public class MilestoneEventGroupUI : MonoBehaviour
{
	[Token(Token = "0x2000CBA")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x835580", Offset = "0x835580")]
	private sealed class _003CSetupCoroutine_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003F7E")]
		[FieldOffset(Offset = "0x10")]
		internal int _003CnotPassedCycles_003E__0;

		[Token(Token = "0x4003F7F")]
		[FieldOffset(Offset = "0x14")]
		internal int _003CcompletedCycles_003E__0;

		[Token(Token = "0x4003F80")]
		[FieldOffset(Offset = "0x18")]
		internal int _003CmissedCycles_003E__0;

		[Token(Token = "0x4003F81")]
		[FieldOffset(Offset = "0x1C")]
		internal int _003CtotalRewardingCycles_003E__0;

		[Token(Token = "0x4003F82")]
		[FieldOffset(Offset = "0x20")]
		internal SoftReference _003CcycleRef_003E__0;

		[Token(Token = "0x4003F83")]
		[FieldOffset(Offset = "0x28")]
		internal SoftReference.ResourceAsyncRequest _003Crequest_003E__0;

		[Token(Token = "0x4003F84")]
		[FieldOffset(Offset = "0x30")]
		internal GameObject _003CcyclePrefab_003E__0;

		[Token(Token = "0x4003F85")]
		[FieldOffset(Offset = "0x38")]
		internal MilestoneEventCycleData _003CcyclesData_003E__0;

		[Token(Token = "0x4003F86")]
		[FieldOffset(Offset = "0x40")]
		internal MilestoneGroup milestoneGroup;

		[Token(Token = "0x4003F87")]
		[FieldOffset(Offset = "0x48")]
		internal IEnumerator<KeyValuePair<string, MilestoneCycle>> _0024locvar0;

		[Token(Token = "0x4003F88")]
		[FieldOffset(Offset = "0x50")]
		internal bool _003CisGroupOver_003E__0;

		[Token(Token = "0x4003F89")]
		[FieldOffset(Offset = "0x58")]
		internal MilestoneEventGroupsData.MilestoneGroupDefinition groupDef;

		[Token(Token = "0x4003F8A")]
		[FieldOffset(Offset = "0x88")]
		internal MilestoneEventGroupUI _0024this;

		[Token(Token = "0x4003F8B")]
		[FieldOffset(Offset = "0x90")]
		internal object _0024current;

		[Token(Token = "0x4003F8C")]
		[FieldOffset(Offset = "0x98")]
		internal bool _0024disposing;

		[Token(Token = "0x4003F8D")]
		[FieldOffset(Offset = "0x9C")]
		internal int _0024PC;

		[Token(Token = "0x17000BE7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60053CA")]
			[Address(RVA = "0x18A9278", Offset = "0x18A9278", VA = "0x18A9278", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000BE8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60053CB")]
			[Address(RVA = "0x18A9280", Offset = "0x18A9280", VA = "0x18A9280", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60053C8")]
		[Address(RVA = "0x18A85EC", Offset = "0x18A85EC", VA = "0x18A85EC")]
		[DebuggerHidden]
		public _003CSetupCoroutine_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60053C9")]
		[Address(RVA = "0x18A88B8", Offset = "0x18A88B8", VA = "0x18A88B8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60053CC")]
		[Address(RVA = "0x18A9288", Offset = "0x18A9288", VA = "0x18A9288", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60053CD")]
		[Address(RVA = "0x18A929C", Offset = "0x18A929C", VA = "0x18A929C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001481")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private MilestoneEventSkinsData _skinsData;

	[Token(Token = "0x4001482")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private GameObject _currentGroupUnderglow;

	[Token(Token = "0x4001483")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private GameObject _completedOverlay;

	[Token(Token = "0x4001484")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private GameObject _completedGroupCheck;

	[Token(Token = "0x4001485")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private GameObject _picksGroup;

	[Token(Token = "0x4001486")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private Transform _cyclesRoot;

	[Token(Token = "0x4001487")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private Text _picksCount;

	[Token(Token = "0x4001488")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private Text _tooltipText;

	[Token(Token = "0x4001489")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private Text _weeklyRewardText;

	[Token(Token = "0x400148A")]
	[FieldOffset(Offset = "0x60")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x8354F4", Offset = "0x8354F4")]
	[SerializeField]
	private string _picksCounterLocalizationKey;

	[Token(Token = "0x400148B")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private string _weekEndTooltipLocalizationKey;

	[Token(Token = "0x400148C")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private string _weeklyRewardLocalizationKey;

	[Token(Token = "0x400148D")]
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	private string _completedLocalizationKey;

	[Token(Token = "0x400148E")]
	[FieldOffset(Offset = "0x80")]
	private bool _currentlyShowingTooltip;

	[Token(Token = "0x400148F")]
	private const string _kShowTooltipName = "ShowTooltip";

	[Token(Token = "0x4001490")]
	[FieldOffset(Offset = "0x88")]
	private Animator _tooltipAnimator;

	[Token(Token = "0x4001491")]
	[FieldOffset(Offset = "0x90")]
	private List<GameObject> _instantiatedCycles;

	[Token(Token = "0x4001492")]
	[FieldOffset(Offset = "0x98")]
	private SimpleRoutine _routine;

	[Token(Token = "0x6001563")]
	[Address(RVA = "0x18A8194", Offset = "0x18A8194", VA = "0x18A8194")]
	public MilestoneEventGroupUI()
	{
	}

	[Token(Token = "0x6001564")]
	[Address(RVA = "0x18A8244", Offset = "0x18A8244", VA = "0x18A8244")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001565")]
	[Address(RVA = "0x18A82A8", Offset = "0x18A82A8", VA = "0x18A82A8")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001566")]
	[Address(RVA = "0x18A8418", Offset = "0x18A8418", VA = "0x18A8418")]
	public void Setup(string milestoneGroupId, MilestoneGroup milestoneGroup, MilestoneEventGroupsData.MilestoneGroupDefinition groupDef)
	{
	}

	[Token(Token = "0x6001567")]
	[Address(RVA = "0x18A84E8", Offset = "0x18A84E8", VA = "0x18A84E8")]
	[DebuggerHidden]
	private IEnumerator SetupCoroutine(MilestoneGroup milestoneGroup, MilestoneEventGroupsData.MilestoneGroupDefinition groupDef)
	{
		return null;
	}

	[Token(Token = "0x6001568")]
	[Address(RVA = "0x18A85F4", Offset = "0x18A85F4", VA = "0x18A85F4")]
	private void InstantiateCycle(string cycleId, MilestoneCycle cycle, MilestoneEventCycleData.MilestoneCycleDefinition cycleDef, GameObject milestoneCyclePrefab)
	{
	}

	[Token(Token = "0x6001569")]
	[Address(RVA = "0x18A8744", Offset = "0x18A8744", VA = "0x18A8744")]
	public void ShowTooltip()
	{
	}

	[Token(Token = "0x600156A")]
	[Address(RVA = "0x18A8754", Offset = "0x18A8754", VA = "0x18A8754")]
	public void ShowTooltip(bool shouldShow)
	{
	}
}
