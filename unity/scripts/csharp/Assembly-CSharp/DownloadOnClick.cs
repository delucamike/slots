using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[Token(Token = "0x2000505")]
public class DownloadOnClick : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	[Token(Token = "0x2000DAC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x842944", Offset = "0x842944")]
	private sealed class _003CDownloadMissingAssets_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4004496")]
		[FieldOffset(Offset = "0x10")]
		internal AssetsDownloadManager _003CdownloadManager_003E__1;

		[Token(Token = "0x4004497")]
		[FieldOffset(Offset = "0x18")]
		internal SimpleRoutine _003CdownloadRoutine_003E__1;

		[Token(Token = "0x4004498")]
		[FieldOffset(Offset = "0x20")]
		internal DownloadOnClick _0024this;

		[Token(Token = "0x4004499")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x400449A")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x400449B")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000D4F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60058AA")]
			[Address(RVA = "0x9308D4", Offset = "0x9308D4", VA = "0x9308D4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D50")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60058AB")]
			[Address(RVA = "0x9308DC", Offset = "0x9308DC", VA = "0x9308DC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60058A8")]
		[Address(RVA = "0x93036C", Offset = "0x93036C", VA = "0x93036C")]
		[DebuggerHidden]
		public _003CDownloadMissingAssets_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60058A9")]
		[Address(RVA = "0x930530", Offset = "0x930530", VA = "0x930530", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60058AC")]
		[Address(RVA = "0x9308E4", Offset = "0x9308E4", VA = "0x9308E4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60058AD")]
		[Address(RVA = "0x9308F8", Offset = "0x9308F8", VA = "0x9308F8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001E2B")]
	[FieldOffset(Offset = "0x18")]
	private Button _button;

	[Token(Token = "0x4001E2C")]
	[FieldOffset(Offset = "0x20")]
	private bool _areAssetsCached;

	[Token(Token = "0x4001E2D")]
	[FieldOffset(Offset = "0x28")]
	private List<SoftReference> _optionalAssets;

	[Token(Token = "0x4001E2E")]
	[FieldOffset(Offset = "0x30")]
	private DownloadContentPanel _downloadContent;

	[Token(Token = "0x6001F18")]
	[Address(RVA = "0x930068", Offset = "0x930068", VA = "0x930068")]
	public DownloadOnClick()
	{
	}

	[Token(Token = "0x6001F19")]
	[Address(RVA = "0x930070", Offset = "0x930070", VA = "0x930070")]
	private void Start()
	{
	}

	[Token(Token = "0x6001F1A")]
	[Address(RVA = "0x93026C", Offset = "0x93026C", VA = "0x93026C", Slot = "4")]
	public void OnPointerClick(PointerEventData eventData)
	{
	}

	[Token(Token = "0x6001F1B")]
	[Address(RVA = "0x930300", Offset = "0x930300", VA = "0x930300")]
	[DebuggerHidden]
	private IEnumerator DownloadMissingAssets()
	{
		return null;
	}

	[Token(Token = "0x6001F1C")]
	[Address(RVA = "0x930374", Offset = "0x930374", VA = "0x930374")]
	private void OnDownloadStarted()
	{
	}

	[Token(Token = "0x6001F1D")]
	[Address(RVA = "0x930428", Offset = "0x930428", VA = "0x930428")]
	private void OnDownloadProgress(float progress)
	{
	}

	[Token(Token = "0x6001F1E")]
	[Address(RVA = "0x930478", Offset = "0x930478", VA = "0x930478")]
	private void OnDownloadEnded()
	{
	}
}
