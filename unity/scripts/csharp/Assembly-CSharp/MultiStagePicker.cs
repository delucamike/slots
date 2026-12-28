using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002A0")]
public class MultiStagePicker : BonusGame
{
	[Token(Token = "0x2000BD3")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82CD2C", Offset = "0x82CD2C")]
	private sealed class _003CInitialize_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003B29")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003B2A")]
		[FieldOffset(Offset = "0x18")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003B2B")]
		[FieldOffset(Offset = "0x20")]
		internal MultiStagePicker _0024this;

		[Token(Token = "0x4003B2C")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003B2D")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003B2E")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000AC7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004F9F")]
			[Address(RVA = "0xAE2E68", Offset = "0xAE2E68", VA = "0xAE2E68", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000AC8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004FA0")]
			[Address(RVA = "0xAE2E70", Offset = "0xAE2E70", VA = "0xAE2E70", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004F9D")]
		[Address(RVA = "0xAE2418", Offset = "0xAE2418", VA = "0xAE2418")]
		[DebuggerHidden]
		public _003CInitialize_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004F9E")]
		[Address(RVA = "0xAE29F0", Offset = "0xAE29F0", VA = "0xAE29F0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004FA1")]
		[Address(RVA = "0xAE2E78", Offset = "0xAE2E78", VA = "0xAE2E78", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004FA2")]
		[Address(RVA = "0xAE2E7C", Offset = "0xAE2E7C", VA = "0xAE2E7C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000BD4")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82CD8C", Offset = "0x82CD8C")]
	private sealed class _003CHandleBonusGame_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003B2F")]
		[FieldOffset(Offset = "0x10")]
		internal BonusGameParameters parameters;

		[Token(Token = "0x4003B30")]
		[FieldOffset(Offset = "0x18")]
		internal SlotMachine _003CslotMachine_003E__0;

		[Token(Token = "0x4003B31")]
		[FieldOffset(Offset = "0x20")]
		internal BonusGameOutcome outcome;

		[Token(Token = "0x4003B32")]
		[FieldOffset(Offset = "0x28")]
		internal PickerOutcome _003CstagesOutcome_003E__0;

		[Token(Token = "0x4003B33")]
		[FieldOffset(Offset = "0x30")]
		internal int _003CstageIndex_003E__1;

		[Token(Token = "0x4003B34")]
		[FieldOffset(Offset = "0x38")]
		internal string _003CspSectionName_003E__2;

		[Token(Token = "0x4003B35")]
		[FieldOffset(Offset = "0x40")]
		internal string _003CsectionName_003E__2;

		[Token(Token = "0x4003B36")]
		[FieldOffset(Offset = "0x48")]
		internal BasePickerStage _003Cstage_003E__2;

		[Token(Token = "0x4003B37")]
		[FieldOffset(Offset = "0x50")]
		internal MultiStagePicker _0024this;

		[Token(Token = "0x4003B38")]
		[FieldOffset(Offset = "0x58")]
		internal object _0024current;

		[Token(Token = "0x4003B39")]
		[FieldOffset(Offset = "0x60")]
		internal bool _0024disposing;

		[Token(Token = "0x4003B3A")]
		[FieldOffset(Offset = "0x64")]
		internal int _0024PC;

		[Token(Token = "0x17000AC9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004FA5")]
			[Address(RVA = "0xAE2968", Offset = "0xAE2968", VA = "0xAE2968", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000ACA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004FA6")]
			[Address(RVA = "0xAE2970", Offset = "0xAE2970", VA = "0xAE2970", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004FA3")]
		[Address(RVA = "0xAE24C0", Offset = "0xAE24C0", VA = "0xAE24C0")]
		[DebuggerHidden]
		public _003CHandleBonusGame_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004FA4")]
		[Address(RVA = "0xAE254C", Offset = "0xAE254C", VA = "0xAE254C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004FA7")]
		[Address(RVA = "0xAE2978", Offset = "0xAE2978", VA = "0xAE2978", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004FA8")]
		[Address(RVA = "0xAE298C", Offset = "0xAE298C", VA = "0xAE298C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000F76")]
	[FieldOffset(Offset = "0x90")]
	public MultiStageSettings Settings;

	[Token(Token = "0x4000F77")]
	[FieldOffset(Offset = "0x98")]
	public string MainSectionNameTemplate;

	[Token(Token = "0x4000F78")]
	[FieldOffset(Offset = "0xA0")]
	public string SPSectionName;

	[Token(Token = "0x4000F79")]
	[FieldOffset(Offset = "0xA8")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x82CCC0", Offset = "0x82CCC0")]
	[SerializeField]
	protected string _descriptionLocalizationKey;

	[Token(Token = "0x4000F7A")]
	[FieldOffset(Offset = "0xB0")]
	protected BasePickerStage[] _stages;

	[Token(Token = "0x4000F7B")]
	[FieldOffset(Offset = "0xB8")]
	protected BonusGameUIHandler _uiHandler;

	[Token(Token = "0x4000F7C")]
	[FieldOffset(Offset = "0xC0")]
	private bool _autoPlay;

	[Token(Token = "0x6001066")]
	[Address(RVA = "0xAE222C", Offset = "0xAE222C", VA = "0xAE222C")]
	public MultiStagePicker()
	{
	}

	[Token(Token = "0x6001067")]
	[Address(RVA = "0xAE22A4", Offset = "0xAE22A4", VA = "0xAE22A4")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001068")]
	[Address(RVA = "0xAE237C", Offset = "0xAE237C", VA = "0xAE237C", Slot = "4")]
	[DebuggerHidden]
	protected override IEnumerator Initialize(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x6001069")]
	[Address(RVA = "0xAE2420", Offset = "0xAE2420", VA = "0xAE2420", Slot = "5")]
	[DebuggerHidden]
	protected override IEnumerator HandleBonusGame(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
		return null;
	}

	[Token(Token = "0x600106A")]
	[Address(RVA = "0xAE24C8", Offset = "0xAE24C8", VA = "0xAE24C8", Slot = "6")]
	protected override void CleanUp(BonusGameParameters parameters, BonusGameOutcome outcome)
	{
	}

	[Token(Token = "0x600106B")]
	[Address(RVA = "0xAE2500", Offset = "0xAE2500", VA = "0xAE2500", Slot = "8")]
	protected virtual void UpdateInformationsVisibility(BonusGameOutcome outcome)
	{
	}
}
