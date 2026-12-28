using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000425")]
public class FeatureCollectionPanel : BasePanel<FeatureCollectionPanel>
{
	[Token(Token = "0x2000D14")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83A944", Offset = "0x83A944")]
	private sealed class _003CShowLevelUp_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004173")]
		[FieldOffset(Offset = "0x10")]
		internal FeatureCollectionHandler.Feature[] features;

		[Token(Token = "0x4004174")]
		[FieldOffset(Offset = "0x18")]
		internal FeatureCollectionHandler.Feature[] _0024locvar0;

		[Token(Token = "0x4004175")]
		[FieldOffset(Offset = "0x20")]
		internal int _0024locvar1;

		[Token(Token = "0x4004176")]
		[FieldOffset(Offset = "0x28")]
		internal FeatureCollectionPanel _0024this;

		[Token(Token = "0x4004177")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4004178")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4004179")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000C5D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600557F")]
			[Address(RVA = "0xA0E81C", Offset = "0xA0E81C", VA = "0xA0E81C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C5E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005580")]
			[Address(RVA = "0xA0E824", Offset = "0xA0E824", VA = "0xA0E824", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600557D")]
		[Address(RVA = "0xA0D998", Offset = "0xA0D998", VA = "0xA0D998")]
		[DebuggerHidden]
		public _003CShowLevelUp_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600557E")]
		[Address(RVA = "0xA0E35C", Offset = "0xA0E35C", VA = "0xA0E35C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005581")]
		[Address(RVA = "0xA0E82C", Offset = "0xA0E82C", VA = "0xA0E82C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005582")]
		[Address(RVA = "0xA0E840", Offset = "0xA0E840", VA = "0xA0E840", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D15")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83A9A4", Offset = "0x83A9A4")]
	private sealed class _003CLaunchSelectionSequence_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400417A")]
		[FieldOffset(Offset = "0x10")]
		internal FeatureFromCollectionUI feature;

		[Token(Token = "0x400417B")]
		[FieldOffset(Offset = "0x18")]
		internal MoveToTarget _003CmoveToTarget_003E__0;

		[Token(Token = "0x400417C")]
		[FieldOffset(Offset = "0x20")]
		internal FeatureCollectionPanel _0024this;

		[Token(Token = "0x400417D")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x400417E")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x400417F")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000C5F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005585")]
			[Address(RVA = "0xA0E2D4", Offset = "0xA0E2D4", VA = "0xA0E2D4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C60")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005586")]
			[Address(RVA = "0xA0E2DC", Offset = "0xA0E2DC", VA = "0xA0E2DC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005583")]
		[Address(RVA = "0xA0DACC", Offset = "0xA0DACC", VA = "0xA0DACC")]
		[DebuggerHidden]
		public _003CLaunchSelectionSequence_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005584")]
		[Address(RVA = "0xA0DBBC", Offset = "0xA0DBBC", VA = "0xA0DBBC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005587")]
		[Address(RVA = "0xA0E2E4", Offset = "0xA0E2E4", VA = "0xA0E2E4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005588")]
		[Address(RVA = "0xA0E2F8", Offset = "0xA0E2F8", VA = "0xA0E2F8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40018D8")]
	[FieldOffset(Offset = "0xA8")]
	[SerializeField]
	private FeatureFromCollectionUI[] _features;

	[Token(Token = "0x40018D9")]
	[FieldOffset(Offset = "0xB0")]
	[SerializeField]
	private float _delayBeforeClosingLevelUp;

	[Token(Token = "0x40018DA")]
	[FieldOffset(Offset = "0xB8")]
	[SerializeField]
	private GameObject _levelUpVFX;

	[Token(Token = "0x40018DB")]
	[FieldOffset(Offset = "0xC0")]
	[SerializeField]
	private Transform _levelUpVFXOrigin;

	[Token(Token = "0x40018DC")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private GameObject _starPickVFX;

	[Token(Token = "0x40018DD")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private Image _starUpgrade;

	[Token(Token = "0x40018DE")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	[ReadOnly]
	private string _levelUpAppearTrigger;

	[Token(Token = "0x40018DF")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	[ReadOnly]
	private string _levelUpDisappearTrigger;

	[Token(Token = "0x40018E0")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	[ReadOnly]
	private string _levelUpDisappearState;

	[Token(Token = "0x40018E1")]
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	[ReadOnly]
	private string _idleStateName;

	[Token(Token = "0x40018E2")]
	[FieldOffset(Offset = "0xF8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83A8E8", Offset = "0x83A8E8")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83A8E8", Offset = "0x83A8E8")]
	private Action<FeatureCollectionHandler.Feature.Type> m_OnLevelUpFeature;

	[Token(Token = "0x40018E3")]
	[FieldOffset(Offset = "0x100")]
	private Animator _animator;

	[Token(Token = "0x40018E4")]
	[FieldOffset(Offset = "0x108")]
	private int _idleStateHash;

	[Token(Token = "0x40018E5")]
	[FieldOffset(Offset = "0x10C")]
	private bool _waitingForLevelUpVFX;

	[Token(Token = "0x40018E6")]
	[FieldOffset(Offset = "0x110")]
	private GameObject _levelUpVFXInstance;

	[Token(Token = "0x40018E7")]
	[FieldOffset(Offset = "0x118")]
	private GameObject _starToHighlight;

	[Token(Token = "0x40018E8")]
	[FieldOffset(Offset = "0x120")]
	private SimpleRoutine _levelUpRoutine;

	[Token(Token = "0x140000B4")]
	public event Action<FeatureCollectionHandler.Feature.Type> OnLevelUpFeature
	{
		[Token(Token = "0x60019BD")]
		[Address(RVA = "0xA0AD9C", Offset = "0xA0AD9C", VA = "0xA0AD9C")]
		add
		{
		}
		[Token(Token = "0x60019BE")]
		[Address(RVA = "0xA0AFB4", Offset = "0xA0AFB4", VA = "0xA0AFB4")]
		remove
		{
		}
	}

	[Token(Token = "0x60019BC")]
	[Address(RVA = "0xA0D740", Offset = "0xA0D740", VA = "0xA0D740")]
	public FeatureCollectionPanel()
	{
	}

	[Token(Token = "0x60019BF")]
	[Address(RVA = "0xA0D7D0", Offset = "0xA0D7D0", VA = "0xA0D7D0", Slot = "8")]
	protected override void Start()
	{
	}

	[Token(Token = "0x60019C0")]
	[Address(RVA = "0xA0D908", Offset = "0xA0D908", VA = "0xA0D908", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x60019C1")]
	[Address(RVA = "0xA0D950", Offset = "0xA0D950", VA = "0xA0D950", Slot = "11")]
	protected override void OnDeactivate()
	{
	}

	[Token(Token = "0x60019C2")]
	[Address(RVA = "0xA0CA24", Offset = "0xA0CA24", VA = "0xA0CA24")]
	[DebuggerHidden]
	public IEnumerator ShowLevelUp(FeatureCollectionHandler.Feature[] features)
	{
		return null;
	}

	[Token(Token = "0x60019C3")]
	[Address(RVA = "0xA0D9A0", Offset = "0xA0D9A0", VA = "0xA0D9A0")]
	public void OnDistributeLevelUpPoint(FeatureFromCollectionUI feature)
	{
	}

	[Token(Token = "0x60019C4")]
	[Address(RVA = "0xA0DA40", Offset = "0xA0DA40", VA = "0xA0DA40")]
	[DebuggerHidden]
	private IEnumerator LaunchSelectionSequence(FeatureFromCollectionUI feature)
	{
		return null;
	}

	[Token(Token = "0x60019C5")]
	[Address(RVA = "0xA0DAD4", Offset = "0xA0DAD4", VA = "0xA0DAD4")]
	private void HandleTargetReached()
	{
	}
}
