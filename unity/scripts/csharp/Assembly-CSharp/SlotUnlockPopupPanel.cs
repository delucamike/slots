using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000462")]
public class SlotUnlockPopupPanel : BaseTemplatePanel, IPlayerFeedbackPanel
{
	[Token(Token = "0x2000463")]
	public class SlotUnlockDefinition : PlayerFeedbackManager.PlayerFeedbackDefinition
	{
		[Token(Token = "0x4001ABB")]
		[FieldOffset(Offset = "0x10")]
		public string SlotId;

		[Token(Token = "0x6001BA1")]
		[Address(RVA = "0xA7FE20", Offset = "0xA7FE20", VA = "0xA7FE20")]
		public SlotUnlockDefinition(string slotId)
		{
		}
	}

	[Token(Token = "0x2000D4F")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83D418", Offset = "0x83D418")]
	private sealed class _003CWaitForAnimAndDelete_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004285")]
		[FieldOffset(Offset = "0x10")]
		internal SlotUnlockPopupPanel _0024this;

		[Token(Token = "0x4004286")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4004287")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4004288")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000CB9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60056B4")]
			[Address(RVA = "0xA7FD1C", Offset = "0xA7FD1C", VA = "0xA7FD1C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000CBA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60056B5")]
			[Address(RVA = "0xA7FD24", Offset = "0xA7FD24", VA = "0xA7FD24", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60056B2")]
		[Address(RVA = "0xA7FB0C", Offset = "0xA7FB0C", VA = "0xA7FB0C")]
		[DebuggerHidden]
		public _003CWaitForAnimAndDelete_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60056B3")]
		[Address(RVA = "0xA7FB14", Offset = "0xA7FB14", VA = "0xA7FB14", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60056B6")]
		[Address(RVA = "0xA7FD2C", Offset = "0xA7FD2C", VA = "0xA7FD2C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60056B7")]
		[Address(RVA = "0xA7FD40", Offset = "0xA7FD40", VA = "0xA7FD40", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x60056B8")]
		[Address(RVA = "0xA7FDA4", Offset = "0xA7FDA4", VA = "0xA7FDA4")]
		internal bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x4001AB4")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private Animator _animator;

	[Token(Token = "0x4001AB5")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private string _outTrigger;

	[Token(Token = "0x4001AB6")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private string _endStateAnimName;

	[Token(Token = "0x4001AB7")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	private Text _description;

	[Token(Token = "0x4001AB8")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	private SpriteLoader _slotIconLoader;

	[Token(Token = "0x4001AB9")]
	private const string _kUnlockDesc = "ellen_{0}_unlock_desc";

	[Token(Token = "0x4001ABA")]
	[FieldOffset(Offset = "0xF0")]
	private string _slotId;

	[Token(Token = "0x6001B98")]
	[Address(RVA = "0xA7F228", Offset = "0xA7F228", VA = "0xA7F228")]
	public SlotUnlockPopupPanel()
	{
	}

	[Token(Token = "0x6001B99")]
	[Address(RVA = "0xA7F290", Offset = "0xA7F290", VA = "0xA7F290", Slot = "10")]
	protected override void OnActivate()
	{
	}

	[Token(Token = "0x6001B9A")]
	[Address(RVA = "0xA7F3D0", Offset = "0xA7F3D0", VA = "0xA7F3D0", Slot = "20")]
	public void Populate(PlayerFeedbackManager.PlayerFeedbackDefinition def)
	{
	}

	[Token(Token = "0x6001B9B")]
	[Address(RVA = "0xA7F5E4", Offset = "0xA7F5E4", VA = "0xA7F5E4", Slot = "19")]
	public override List<SoftReference> GetAllSoftReferences()
	{
		return null;
	}

	[Token(Token = "0x6001B9C")]
	[Address(RVA = "0xA7F2B8", Offset = "0xA7F2B8", VA = "0xA7F2B8")]
	private void LoadIcon()
	{
	}

	[Token(Token = "0x6001B9D")]
	[Address(RVA = "0xA7F964", Offset = "0xA7F964", VA = "0xA7F964")]
	public void DeletePanel()
	{
	}

	[Token(Token = "0x6001B9E")]
	[Address(RVA = "0xA7FA08", Offset = "0xA7FA08", VA = "0xA7FA08", Slot = "14")]
	public override bool OnBackTriggered()
	{
		return default;
	}

	[Token(Token = "0x6001B9F")]
	[Address(RVA = "0xA7FA20", Offset = "0xA7FA20", VA = "0xA7FA20")]
	public void ShowAnimationAndDelete()
	{
	}

	[Token(Token = "0x6001BA0")]
	[Address(RVA = "0xA7FAA0", Offset = "0xA7FAA0", VA = "0xA7FAA0")]
	[DebuggerHidden]
	private IEnumerator WaitForAnimAndDelete()
	{
		return null;
	}
}
