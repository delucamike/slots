using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200078F")]
public class TemplatePanelsQueues
{
	[Token(Token = "0x2000790")]
	private class DownloadQueueEntry
	{
		[Token(Token = "0x4002789")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public BaseTemplatePanel Panel;

		[Token(Token = "0x400278A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public int Priority;

		[Token(Token = "0x400278B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public MinPriorityQueue<BaseTemplatePanel, int> TargetQueue;

		[Token(Token = "0x400278C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public List<SoftReference> SoftReferenceToCheck;

		[Token(Token = "0x400278D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public int retryCount;

		[Token(Token = "0x400278E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x34")]
		public float retryWait;

		[Token(Token = "0x6002AF8")]
		[Address(RVA = "0xA58268", Offset = "0xA58268", VA = "0xA58268")]
		public DownloadQueueEntry()
		{
		}
	}

	[Token(Token = "0x2000E0E")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A090", Offset = "0x84A090")]
	private sealed class _003CRetryDownload_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400466F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal DownloadQueueEntry newEntry;

		[Token(Token = "0x4004670")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal TemplatePanelsQueues _0024this;

		[Token(Token = "0x4004671")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4004672")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4004673")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000DB5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005A46")]
			[Address(RVA = "0xA59624", Offset = "0xA59624", VA = "0xA59624", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DB6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005A47")]
			[Address(RVA = "0xA5962C", Offset = "0xA5962C", VA = "0xA5962C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005A44")]
		[Address(RVA = "0xA587D8", Offset = "0xA587D8", VA = "0xA587D8")]
		[DebuggerHidden]
		public _003CRetryDownload_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005A45")]
		[Address(RVA = "0xA594EC", Offset = "0xA594EC", VA = "0xA594EC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005A48")]
		[Address(RVA = "0xA59634", Offset = "0xA59634", VA = "0xA59634", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005A49")]
		[Address(RVA = "0xA59648", Offset = "0xA59648", VA = "0xA59648", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000E0F")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A0F0", Offset = "0x84A0F0")]
	private sealed class _003CDelayShowNextPopupPanel_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000E12")]
		private sealed class _003CDelayShowNextPopupPanel_003Ec__AnonStorey5
		{
			[Token(Token = "0x400468A")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal MinPriorityQueue<BaseTemplatePanel, int> queue;

			[Token(Token = "0x400468B")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			internal _003CDelayShowNextPopupPanel_003Ec__Iterator1 _003C_003Ef__ref_00241;

			[Token(Token = "0x6005A5C")]
			[Address(RVA = "0xA58D60", Offset = "0xA58D60", VA = "0xA58D60")]
			public _003CDelayShowNextPopupPanel_003Ec__AnonStorey5()
			{
			}

			[Token(Token = "0x6005A5D")]
			[Address(RVA = "0xA58DF0", Offset = "0xA58DF0", VA = "0xA58DF0")]
			internal bool _003C_003Em__0()
			{
				return default;
			}

			[Token(Token = "0x6005A5E")]
			[Address(RVA = "0xA58E58", Offset = "0xA58E58", VA = "0xA58E58")]
			internal bool _003C_003Em__1()
			{
				return default;
			}
		}

		[Token(Token = "0x4004674")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal MinPriorityQueue<BaseTemplatePanel, int> queue;

		[Token(Token = "0x4004675")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal BaseTemplatePanel _003Cpanel_003E__0;

		[Token(Token = "0x4004676")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal BaseTemplatePanel templatePanel;

		[Token(Token = "0x4004677")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal int priority;

		[Token(Token = "0x4004678")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal TemplatePanelsQueues _0024this;

		[Token(Token = "0x4004679")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x400467A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x400467B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x400467C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		private _003CDelayShowNextPopupPanel_003Ec__AnonStorey5 _0024locvar0;

		[Token(Token = "0x17000DB7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005A4C")]
			[Address(RVA = "0xA58D68", Offset = "0xA58D68", VA = "0xA58D68", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DB8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005A4D")]
			[Address(RVA = "0xA58D70", Offset = "0xA58D70", VA = "0xA58D70", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005A4A")]
		[Address(RVA = "0xA587E0", Offset = "0xA587E0", VA = "0xA587E0")]
		[DebuggerHidden]
		public _003CDelayShowNextPopupPanel_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005A4B")]
		[Address(RVA = "0xA5891C", Offset = "0xA5891C", VA = "0xA5891C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005A4E")]
		[Address(RVA = "0xA58D78", Offset = "0xA58D78", VA = "0xA58D78", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005A4F")]
		[Address(RVA = "0xA58D8C", Offset = "0xA58D8C", VA = "0xA58D8C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000E10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A150", Offset = "0x84A150")]
	private sealed class _003CWaitUntillPopupIsReady_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400467D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal MinPriorityQueue<BaseTemplatePanel, int> queue;

		[Token(Token = "0x400467E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x400467F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4004680")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000DB9")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005A52")]
			[Address(RVA = "0xA59848", Offset = "0xA59848", VA = "0xA59848", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DBA")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005A53")]
			[Address(RVA = "0xA59850", Offset = "0xA59850", VA = "0xA59850", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005A50")]
		[Address(RVA = "0xA58854", Offset = "0xA58854", VA = "0xA58854")]
		[DebuggerHidden]
		public _003CWaitUntillPopupIsReady_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6005A51")]
		[Address(RVA = "0xA59704", Offset = "0xA59704", VA = "0xA59704", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005A54")]
		[Address(RVA = "0xA59858", Offset = "0xA59858", VA = "0xA59858", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005A55")]
		[Address(RVA = "0xA5985C", Offset = "0xA5985C", VA = "0xA5985C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000E11")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84A1B0", Offset = "0x84A1B0")]
	private sealed class _003CPlayAnimationAndRemove_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004681")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal BaseTemplatePanel panel;

		[Token(Token = "0x4004682")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal CanvasGroup _003Cgroup_003E__0;

		[Token(Token = "0x4004683")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal bool _003CprevShouldIgnoreKeyboardInput_003E__0;

		[Token(Token = "0x4004684")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal MinPriorityQueue<BaseTemplatePanel, int> queue;

		[Token(Token = "0x4004685")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal Action onRemoveDone;

		[Token(Token = "0x4004686")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		internal TemplatePanelsQueues _0024this;

		[Token(Token = "0x4004687")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x4004688")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x4004689")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x17000DBB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005A58")]
			[Address(RVA = "0xA59464", Offset = "0xA59464", VA = "0xA59464", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DBC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005A59")]
			[Address(RVA = "0xA5946C", Offset = "0xA5946C", VA = "0xA5946C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005A56")]
		[Address(RVA = "0xA58914", Offset = "0xA58914", VA = "0xA58914")]
		[DebuggerHidden]
		public _003CPlayAnimationAndRemove_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6005A57")]
		[Address(RVA = "0xA58E94", Offset = "0xA58E94", VA = "0xA58E94", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005A5A")]
		[Address(RVA = "0xA59474", Offset = "0xA59474", VA = "0xA59474", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005A5B")]
		[Address(RVA = "0xA59488", Offset = "0xA59488", VA = "0xA59488", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4002786")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	private bool _isPlayingCloseAnim;

	[Token(Token = "0x4002787")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	private BaseTemplatePanel _closingPanel;

	[Token(Token = "0x4002788")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	private List<DownloadQueueEntry> _downloadingQueue;

	[Token(Token = "0x6002AEA")]
	[Address(RVA = "0xA567E4", Offset = "0xA567E4", VA = "0xA567E4")]
	public TemplatePanelsQueues()
	{
	}

	[Token(Token = "0x6002AEB")]
	[Address(RVA = "0xA56B30", Offset = "0xA56B30", VA = "0xA56B30")]
	public void AddPanelToQueue(MinPriorityQueue<BaseTemplatePanel, int> queue, BaseTemplatePanel templatePanel, int priority, bool assumeDownloaded = false)
	{
	}

	[Token(Token = "0x6002AEC")]
	[Address(RVA = "0xA57FA0", Offset = "0xA57FA0", VA = "0xA57FA0")]
	private void AddInDownloadQueue(MinPriorityQueue<BaseTemplatePanel, int> queue, BaseTemplatePanel templatePanel, int priority)
	{
	}

	[Token(Token = "0x6002AED")]
	[Address(RVA = "0xA58278", Offset = "0xA58278", VA = "0xA58278")]
	private void StarDownloadQueue(DownloadQueueEntry newEntry)
	{
	}

	[Token(Token = "0x6002AEE")]
	[Address(RVA = "0xA584EC", Offset = "0xA584EC", VA = "0xA584EC")]
	private void ReEnqueueAfterDownload(DownloadQueueEntry newEntry)
	{
	}

	[Token(Token = "0x6002AEF")]
	[Address(RVA = "0xA58618", Offset = "0xA58618", VA = "0xA58618")]
	private void ReDownloadAfterError(DownloadQueueEntry newEntry)
	{
	}

	[Token(Token = "0x6002AF0")]
	[Address(RVA = "0xA5874C", Offset = "0xA5874C", VA = "0xA5874C")]
	[DebuggerHidden]
	private IEnumerator RetryDownload(DownloadQueueEntry newEntry)
	{
		return null;
	}

	[Token(Token = "0x6002AF1")]
	[Address(RVA = "0xA57EE4", Offset = "0xA57EE4", VA = "0xA57EE4")]
	[DebuggerHidden]
	private IEnumerator DelayShowNextPopupPanel(MinPriorityQueue<BaseTemplatePanel, int> queue, BaseTemplatePanel templatePanel, int priority)
	{
		return null;
	}

	[Token(Token = "0x6002AF2")]
	[Address(RVA = "0xA57DD0", Offset = "0xA57DD0", VA = "0xA57DD0")]
	private void ShowNextTemplatePanel(MinPriorityQueue<BaseTemplatePanel, int> queue)
	{
	}

	[Token(Token = "0x6002AF3")]
	[Address(RVA = "0xA587E8", Offset = "0xA587E8", VA = "0xA587E8")]
	[DebuggerHidden]
	private IEnumerator WaitUntillPopupIsReady(MinPriorityQueue<BaseTemplatePanel, int> queue)
	{
		return null;
	}

	[Token(Token = "0x6002AF4")]
	[Address(RVA = "0xA56D68", Offset = "0xA56D68", VA = "0xA56D68")]
	public void RemovePopUp(MinPriorityQueue<BaseTemplatePanel, int> queue, BaseTemplatePanel panel)
	{
	}

	[Token(Token = "0x6002AF5")]
	[Address(RVA = "0xA56F6C", Offset = "0xA56F6C", VA = "0xA56F6C")]
	public void RemoveSystemPopUp(MinPriorityQueue<BaseTemplatePanel, int> queue, BaseTemplatePanel panel, Action onRemoveDone)
	{
	}

	[Token(Token = "0x6002AF6")]
	[Address(RVA = "0xA5885C", Offset = "0xA5885C", VA = "0xA5885C")]
	[DebuggerHidden]
	private IEnumerator PlayAnimationAndRemove(MinPriorityQueue<BaseTemplatePanel, int> queue, BaseTemplatePanel panel, [Optional] Action onRemoveDone)
	{
		return null;
	}

	[Token(Token = "0x6002AF7")]
	[Address(RVA = "0xA5714C", Offset = "0xA5714C", VA = "0xA5714C")]
	public void ClearPopups(MinPriorityQueue<BaseTemplatePanel, int> queue)
	{
	}
}
