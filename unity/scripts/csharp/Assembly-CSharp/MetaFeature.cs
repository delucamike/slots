using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200026D")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x829E04", Offset = "0x829E04")]
public abstract class MetaFeature : MonoBehaviour
{
	[Token(Token = "0x200026E")]
	public class MetaFeatureOutcome : BaseOutcome
	{
		[Token(Token = "0x6000F4A")]
		[Address(RVA = "0x18A521C", Offset = "0x18A521C", VA = "0x18A521C")]
		public MetaFeatureOutcome()
		{
		}
	}

	[Token(Token = "0x200026F")]
	public enum Type
	{
		[Token(Token = "0x4000DD8")]
		MultiJackpot,
		[Token(Token = "0x4000DD9")]
		WheelOfRiches,
		[Token(Token = "0x4000DDA")]
		WhatsInTheBox
	}

	[Token(Token = "0x2000B8E")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829F60", Offset = "0x829F60")]
	private sealed class _003CHandleSpinStart_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003962")]
		[FieldOffset(Offset = "0x10")]
		internal SpinSequenceOutcome outcome;

		[Token(Token = "0x4003963")]
		[FieldOffset(Offset = "0x18")]
		internal MetaFeature _0024this;

		[Token(Token = "0x4003964")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003965")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003966")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000A63")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004E4B")]
			[Address(RVA = "0x18A4BC8", Offset = "0x18A4BC8", VA = "0x18A4BC8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A64")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004E4C")]
			[Address(RVA = "0x18A4BD0", Offset = "0x18A4BD0", VA = "0x18A4BD0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004E49")]
		[Address(RVA = "0x18A3AF0", Offset = "0x18A3AF0", VA = "0x18A3AF0")]
		[DebuggerHidden]
		public _003CHandleSpinStart_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004E4A")]
		[Address(RVA = "0x18A49AC", Offset = "0x18A49AC", VA = "0x18A49AC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004E4D")]
		[Address(RVA = "0x18A4BD8", Offset = "0x18A4BD8", VA = "0x18A4BD8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004E4E")]
		[Address(RVA = "0x18A4BEC", Offset = "0x18A4BEC", VA = "0x18A4BEC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B8F")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829FC0", Offset = "0x829FC0")]
	private sealed class _003CHandleSpinStop_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003967")]
		[FieldOffset(Offset = "0x10")]
		internal SpinSequenceOutcome outcome;

		[Token(Token = "0x4003968")]
		[FieldOffset(Offset = "0x18")]
		internal MetaFeature _0024this;

		[Token(Token = "0x4003969")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x400396A")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x400396B")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000A65")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004E51")]
			[Address(RVA = "0x18A4D5C", Offset = "0x18A4D5C", VA = "0x18A4D5C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A66")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004E52")]
			[Address(RVA = "0x18A4D64", Offset = "0x18A4D64", VA = "0x18A4D64", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004E4F")]
		[Address(RVA = "0x18A3C00", Offset = "0x18A3C00", VA = "0x18A3C00")]
		[DebuggerHidden]
		public _003CHandleSpinStop_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004E50")]
		[Address(RVA = "0x18A4C50", Offset = "0x18A4C50", VA = "0x18A4C50", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004E53")]
		[Address(RVA = "0x18A4D6C", Offset = "0x18A4D6C", VA = "0x18A4D6C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004E54")]
		[Address(RVA = "0x18A4D80", Offset = "0x18A4D80", VA = "0x18A4D80", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B90")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82A020", Offset = "0x82A020")]
	private sealed class _003COnHandleSpinStopped_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400396C")]
		[FieldOffset(Offset = "0x10")]
		internal object _0024current;

		[Token(Token = "0x400396D")]
		[FieldOffset(Offset = "0x18")]
		internal bool _0024disposing;

		[Token(Token = "0x400396E")]
		[FieldOffset(Offset = "0x1C")]
		internal int _0024PC;

		[Token(Token = "0x17000A67")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004E57")]
			[Address(RVA = "0x18A4E44", Offset = "0x18A4E44", VA = "0x18A4E44", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A68")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004E58")]
			[Address(RVA = "0x18A4E4C", Offset = "0x18A4E4C", VA = "0x18A4E4C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004E55")]
		[Address(RVA = "0x18A3C64", Offset = "0x18A3C64", VA = "0x18A3C64")]
		[DebuggerHidden]
		public _003COnHandleSpinStopped_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004E56")]
		[Address(RVA = "0x18A4DE4", Offset = "0x18A4DE4", VA = "0x18A4DE4", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004E59")]
		[Address(RVA = "0x18A4E54", Offset = "0x18A4E54", VA = "0x18A4E54", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004E5A")]
		[Address(RVA = "0x18A4E68", Offset = "0x18A4E68", VA = "0x18A4E68", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B91")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82A080", Offset = "0x82A080")]
	private sealed class _003CWaitForInitialBetChoice_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400396F")]
		[FieldOffset(Offset = "0x10")]
		internal MetaFeature _0024this;

		[Token(Token = "0x4003970")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003971")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003972")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000A69")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004E5D")]
			[Address(RVA = "0x18A4F9C", Offset = "0x18A4F9C", VA = "0x18A4F9C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A6A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004E5E")]
			[Address(RVA = "0x18A4FA4", Offset = "0x18A4FA4", VA = "0x18A4FA4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004E5B")]
		[Address(RVA = "0x18A42A4", Offset = "0x18A42A4", VA = "0x18A42A4")]
		[DebuggerHidden]
		public _003CWaitForInitialBetChoice_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6004E5C")]
		[Address(RVA = "0x18A4ECC", Offset = "0x18A4ECC", VA = "0x18A4ECC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004E5F")]
		[Address(RVA = "0x18A4FAC", Offset = "0x18A4FAC", VA = "0x18A4FAC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004E60")]
		[Address(RVA = "0x18A4FC0", Offset = "0x18A4FC0", VA = "0x18A4FC0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B92")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82A0E0", Offset = "0x82A0E0")]
	private sealed class _003CWaitForSpinSequenceThenShowBetPopup_003Ec__Iterator4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003973")]
		[FieldOffset(Offset = "0x10")]
		internal MetaFeature _0024this;

		[Token(Token = "0x4003974")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003975")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003976")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000A6B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004E63")]
			[Address(RVA = "0x18A5150", Offset = "0x18A5150", VA = "0x18A5150", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A6C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004E64")]
			[Address(RVA = "0x18A5158", Offset = "0x18A5158", VA = "0x18A5158", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004E61")]
		[Address(RVA = "0x18A4524", Offset = "0x18A4524", VA = "0x18A4524")]
		[DebuggerHidden]
		public _003CWaitForSpinSequenceThenShowBetPopup_003Ec__Iterator4()
		{
		}

		[Token(Token = "0x6004E62")]
		[Address(RVA = "0x18A5024", Offset = "0x18A5024", VA = "0x18A5024", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004E65")]
		[Address(RVA = "0x18A5160", Offset = "0x18A5160", VA = "0x18A5160", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004E66")]
		[Address(RVA = "0x18A5174", Offset = "0x18A5174", VA = "0x18A5174", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6004E67")]
		[Address(RVA = "0x18A51D8", Offset = "0x18A51D8", VA = "0x18A51D8")]
		internal bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x4000DCA")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829E68", Offset = "0x829E68")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x829E68", Offset = "0x829E68")]
	private Action<MetaFeature> m_OnActivated;

	[Token(Token = "0x4000DCB")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829EA4", Offset = "0x829EA4")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x829EA4", Offset = "0x829EA4")]
	private Action<MetaFeatureOutcome> m_OnMetaOutcome;

	[Token(Token = "0x4000DCC")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private PaytableSwitcher _paytableSwitcher;

	[Token(Token = "0x4000DCD")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private PaytableAsset _paytableAsset;

	[Token(Token = "0x4000DCE")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private DynamicPaytablesAsset _paytables;

	[Token(Token = "0x4000DCF")]
	[FieldOffset(Offset = "0x40")]
	private DynamicRTPInfos.Type _currentPaytableType;

	[Token(Token = "0x4000DD0")]
	[FieldOffset(Offset = "0x48")]
	private InitialBetPopupPanel _initialBetPopupPanel;

	[Token(Token = "0x4000DD1")]
	[FieldOffset(Offset = "0x50")]
	private bool _onInitialBetChosen;

	[Token(Token = "0x4000DD2")]
	[FieldOffset(Offset = "0x58")]
	private string _featureType;

	[Token(Token = "0x4000DD3")]
	[FieldOffset(Offset = "0x60")]
	private bool _isInComplimentarySpins;

	[Token(Token = "0x4000DD4")]
	[FieldOffset(Offset = "0x68")]
	private long _qualifyingBet;

	[Token(Token = "0x4000DD5")]
	[FieldOffset(Offset = "0x70")]
	protected BetsController _betsController;

	[Token(Token = "0x4000DD6")]
	[FieldOffset(Offset = "0x78")]
	protected SlotMachine _slotMachine;

	[Token(Token = "0x170001A6")]
	protected abstract MetaFeaturePanel Panel
	{
		[Token(Token = "0x6000F2C")]
		get;
	}

	[Token(Token = "0x170001A7")]
	public abstract Type FeatureType
	{
		[Token(Token = "0x6000F2D")]
		get;
	}

	[Token(Token = "0x170001A8")]
	public long QualifyingBet
	{
		[Token(Token = "0x6000F2E")]
		[Address(RVA = "0x18A28EC", Offset = "0x18A28EC", VA = "0x18A28EC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170001A9")]
	protected PaytableAsset PaytableAsset
	{
		[Token(Token = "0x6000F2F")]
		[Address(RVA = "0x18A2970", Offset = "0x18A2970", VA = "0x18A2970")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x14000083")]
	public event Action<MetaFeature> OnActivated
	{
		[Token(Token = "0x6000F28")]
		[Address(RVA = "0x18A254C", Offset = "0x18A254C", VA = "0x18A254C")]
		add
		{
		}
		[Token(Token = "0x6000F29")]
		[Address(RVA = "0x18A2634", Offset = "0x18A2634", VA = "0x18A2634")]
		remove
		{
		}
	}

	[Token(Token = "0x14000084")]
	public event Action<MetaFeatureOutcome> OnMetaOutcome
	{
		[Token(Token = "0x6000F2A")]
		[Address(RVA = "0x18A271C", Offset = "0x18A271C", VA = "0x18A271C")]
		add
		{
		}
		[Token(Token = "0x6000F2B")]
		[Address(RVA = "0x18A2804", Offset = "0x18A2804", VA = "0x18A2804")]
		remove
		{
		}
	}

	[Token(Token = "0x6000F27")]
	[Address(RVA = "0x18A2544", Offset = "0x18A2544", VA = "0x18A2544")]
	protected MetaFeature()
	{
	}

	[Token(Token = "0x6000F30")]
	[Address(RVA = "0x18A2978", Offset = "0x18A2978", VA = "0x18A2978", Slot = "6")]
	protected virtual void Awake()
	{
	}

	[Token(Token = "0x6000F31")]
	[Address(RVA = "0x18A29E8", Offset = "0x18A29E8", VA = "0x18A29E8", Slot = "7")]
	protected virtual void Start()
	{
	}

	[Token(Token = "0x6000F32")]
	[Address(RVA = "0x18A31B4", Offset = "0x18A31B4", VA = "0x18A31B4", Slot = "8")]
	protected virtual void OnDestroy()
	{
	}

	[Token(Token = "0x6000F33")]
	[Address(RVA = "0x18A3884", Offset = "0x18A3884", VA = "0x18A3884")]
	private void UpdatePaytable()
	{
	}

	[Token(Token = "0x6000F34")]
	[Address(RVA = "0x18A3A64", Offset = "0x18A3A64", VA = "0x18A3A64")]
	[DebuggerHidden]
	private IEnumerator HandleSpinStart(SpinSequenceOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000F35")]
	protected abstract IEnumerator OnHandleSpinStarted(SpinSequenceOutcome outcome);

	[Token(Token = "0x6000F36")]
	[Address(RVA = "0x18A3AF8", Offset = "0x18A3AF8", VA = "0x18A3AF8")]
	protected void OnMetaFeatureActivated()
	{
	}

	[Token(Token = "0x6000F37")]
	[Address(RVA = "0x18A3B74", Offset = "0x18A3B74", VA = "0x18A3B74")]
	[DebuggerHidden]
	private IEnumerator HandleSpinStop(SpinSequenceOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000F38")]
	[Address(RVA = "0x18A3C08", Offset = "0x18A3C08", VA = "0x18A3C08", Slot = "10")]
	[DebuggerHidden]
	protected virtual IEnumerator OnHandleSpinStopped(SpinSequenceOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6000F39")]
	[Address(RVA = "0x18A3C6C", Offset = "0x18A3C6C", VA = "0x18A3C6C", Slot = "11")]
	protected virtual void ShowInitialBetPopup(bool openedByPlayer)
	{
	}

	[Token(Token = "0x6000F3A")]
	[Address(RVA = "0x18A3F8C", Offset = "0x18A3F8C", VA = "0x18A3F8C", Slot = "12")]
	protected virtual void OnBetChanged(long bet, BetDataPositioning positioning)
	{
	}

	[Token(Token = "0x6000F3B")]
	[Address(RVA = "0x18A4098", Offset = "0x18A4098", VA = "0x18A4098", Slot = "13")]
	protected virtual void OnBetAvailable(BetDataPositioning positioning)
	{
	}

	[Token(Token = "0x6000F3C")]
	[Address(RVA = "0x18A41B0", Offset = "0x18A41B0", VA = "0x18A41B0")]
	protected void SendMetaOutcomeEvent(MetaFeatureOutcome outcome)
	{
	}

	[Token(Token = "0x6000F3D")]
	[Address(RVA = "0x18A4238", Offset = "0x18A4238", VA = "0x18A4238")]
	[DebuggerHidden]
	public IEnumerator WaitForInitialBetChoice()
	{
		return null;
	}

	[Token(Token = "0x6000F3E")]
	[Address(RVA = "0x18A42AC", Offset = "0x18A42AC", VA = "0x18A42AC")]
	private void OnFreebieSpinStarted()
	{
	}

	[Token(Token = "0x6000F3F")]
	[Address(RVA = "0x18A43A0", Offset = "0x18A43A0", VA = "0x18A43A0")]
	private void OnFreebieSpinEnded()
	{
	}

	[Token(Token = "0x6000F40")]
	[Address(RVA = "0x18A44B0", Offset = "0x18A44B0", VA = "0x18A44B0")]
	[DebuggerHidden]
	private IEnumerator WaitForSpinSequenceThenShowBetPopup()
	{
		return null;
	}

	[Token(Token = "0x6000F41")]
	[Address(RVA = "0x18A451C", Offset = "0x18A451C", VA = "0x18A451C")]
	private void ActivateMetaFeatureFreebie()
	{
	}

	[Token(Token = "0x6000F42")]
	[Address(RVA = "0x18A4654", Offset = "0x18A4654", VA = "0x18A4654")]
	private void DeactivateMetaFeatureFreebie()
	{
	}

	[Token(Token = "0x6000F43")]
	[Address(RVA = "0x18A452C", Offset = "0x18A452C", VA = "0x18A452C")]
	public void ActivateMetaFeature(bool ignoreStatus = true)
	{
	}

	[Token(Token = "0x6000F44")]
	[Address(RVA = "0x18A465C", Offset = "0x18A465C", VA = "0x18A465C")]
	public void DeactivateMetaFeature(bool ignoreStatus = true)
	{
	}

	[Token(Token = "0x6000F45")]
	[Address(RVA = "0x18A3014", Offset = "0x18A3014", VA = "0x18A3014")]
	private void RegisterToMetaFeatureWidget()
	{
	}

	[Token(Token = "0x6000F46")]
	[Address(RVA = "0x18A3714", Offset = "0x18A3714", VA = "0x18A3714")]
	private void UnregisterToMetaFeatureWidget()
	{
	}

	[Token(Token = "0x6000F47")]
	[Address(RVA = "0x18A489C", Offset = "0x18A489C", VA = "0x18A489C")]
	private void VerifyBet(long bet)
	{
	}

	[Token(Token = "0x6000F48")]
	[Address(RVA = "0x18A48FC", Offset = "0x18A48FC", VA = "0x18A48FC")]
	private void OnBetChosen(long bet)
	{
	}

	[Token(Token = "0x6000F49")]
	[Address(RVA = "0x18A4970", Offset = "0x18A4970", VA = "0x18A4970")]
	private void OnBetChoiceCanceled()
	{
	}
}
