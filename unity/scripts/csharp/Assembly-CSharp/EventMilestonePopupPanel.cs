using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr.ResourceManager;
using Il2CppDummyDll;

[Token(Token = "0x2000421")]
public class EventMilestonePopupPanel : BaseTemplatePanel, IPlayerFeedbackPanel
{
	[Token(Token = "0x2000D10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83A5A8", Offset = "0x83A5A8")]
	private sealed class _003CCheckForUpdate_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000D11")]
		private sealed class _003CCheckForUpdate_003Ec__AnonStorey2
		{
			[Token(Token = "0x4004164")]
			[FieldOffset(Offset = "0x10")]
			internal SpecialEvent.SpecialEventPopupDefinition eventPopupDef;

			[Token(Token = "0x4004165")]
			[FieldOffset(Offset = "0x18")]
			internal _003CCheckForUpdate_003Ec__Iterator0 _003C_003Ef__ref_00240;

			[Token(Token = "0x6005573")]
			[Address(RVA = "0x9F2DB8", Offset = "0x9F2DB8", VA = "0x9F2DB8")]
			public _003CCheckForUpdate_003Ec__AnonStorey2()
			{
			}

			[Token(Token = "0x6005574")]
			[Address(RVA = "0x9F2E48", Offset = "0x9F2E48", VA = "0x9F2E48")]
			internal void _003C_003Em__0()
			{
			}
		}

		[Token(Token = "0x400415D")]
		[FieldOffset(Offset = "0x10")]
		internal UpdateResourcesDatabaseRequest _003Crequest_003E__0;

		[Token(Token = "0x400415E")]
		[FieldOffset(Offset = "0x18")]
		internal SpecialEvent.SpecialEventPopupDefinition eventPopupDef;

		[Token(Token = "0x400415F")]
		[FieldOffset(Offset = "0x20")]
		internal EventMilestonePopupPanel _0024this;

		[Token(Token = "0x4004160")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4004161")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4004162")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x4004163")]
		[FieldOffset(Offset = "0x38")]
		private _003CCheckForUpdate_003Ec__AnonStorey2 _0024locvar0;

		[Token(Token = "0x17000C59")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600556F")]
			[Address(RVA = "0x9F2DC0", Offset = "0x9F2DC0", VA = "0x9F2DC0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C5A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005570")]
			[Address(RVA = "0x9F2DC8", Offset = "0x9F2DC8", VA = "0x9F2DC8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600556D")]
		[Address(RVA = "0x9F283C", Offset = "0x9F283C", VA = "0x9F283C")]
		[DebuggerHidden]
		public _003CCheckForUpdate_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600556E")]
		[Address(RVA = "0x9F2BCC", Offset = "0x9F2BCC", VA = "0x9F2BCC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005571")]
		[Address(RVA = "0x9F2DD0", Offset = "0x9F2DD0", VA = "0x9F2DD0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005572")]
		[Address(RVA = "0x9F2DE4", Offset = "0x9F2DE4", VA = "0x9F2DE4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40018B2")]
	[FieldOffset(Offset = "0xC8")]
	public EventUIContent _eventContent;

	[Token(Token = "0x40018B3")]
	[FieldOffset(Offset = "0xD0")]
	private Action _onPopupDismissed;

	[Token(Token = "0x40018B4")]
	[FieldOffset(Offset = "0xD8")]
	private bool _updateReady;

	[Token(Token = "0x40018B5")]
	[FieldOffset(Offset = "0xD9")]
	protected bool _canBeClosed;

	[Token(Token = "0x40018B6")]
	[FieldOffset(Offset = "0xE0")]
	protected ClickOutsideClose _clickOutsideClose;

	[Token(Token = "0x600199A")]
	[Address(RVA = "0x9F230C", Offset = "0x9F230C", VA = "0x9F230C")]
	public EventMilestonePopupPanel()
	{
	}

	[Token(Token = "0x600199B")]
	[Address(RVA = "0x9F231C", Offset = "0x9F231C", VA = "0x9F231C", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x600199C")]
	[Address(RVA = "0x9F2384", Offset = "0x9F2384", VA = "0x9F2384", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x600199D")]
	[Address(RVA = "0x9F2464", Offset = "0x9F2464", VA = "0x9F2464", Slot = "20")]
	public void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition populationInfo)
	{
	}

	[Token(Token = "0x600199E")]
	[Address(RVA = "0x9F26D8", Offset = "0x9F26D8", VA = "0x9F26D8")]
	[DebuggerHidden]
	private IEnumerator CheckForUpdate(SpecialEvent.SpecialEventPopupDefinition eventPopupDef)
	{
		return null;
	}

	[Token(Token = "0x600199F")]
	[Address(RVA = "0x9F2844", Offset = "0x9F2844", VA = "0x9F2844", Slot = "19")]
	public override List<SoftReference> GetAllSoftReferences()
	{
		return null;
	}

	[Token(Token = "0x60019A0")]
	[Address(RVA = "0x9F263C", Offset = "0x9F263C", VA = "0x9F263C")]
	public void PreventClosing()
	{
	}

	[Token(Token = "0x60019A1")]
	[Address(RVA = "0x9F2AB0", Offset = "0x9F2AB0", VA = "0x9F2AB0")]
	public void AllowClosing()
	{
	}

	[Token(Token = "0x60019A2")]
	[Address(RVA = "0x9F239C", Offset = "0x9F239C", VA = "0x9F239C")]
	public void Close()
	{
	}

	[Token(Token = "0x60019A3")]
	[Address(RVA = "0x9F2B50", Offset = "0x9F2B50", VA = "0x9F2B50", Slot = "5")]
	protected override void OnDestroy()
	{
	}
}
