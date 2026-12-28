using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Bhvr;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000174")]
public class AssetsDownloadManager : ManagerSingleton<AssetsDownloadManager>
{
	[Token(Token = "0x2000175")]
	public enum VerificationResult
	{
		[Token(Token = "0x40006A1")]
		Cancelled,
		[Token(Token = "0x40006A2")]
		Valid,
		[Token(Token = "0x40006A3")]
		Retry
	}

	[Token(Token = "0x2000AB0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F64C", Offset = "0x81F64C")]
	private sealed class _003CDownloadCO_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40034FE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal bool verify;

		[Token(Token = "0x40034FF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal Reference<VerificationResult> _003Cresult_003E__1;

		[Token(Token = "0x4003500")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal List<SoftReference> references;

		[Token(Token = "0x4003501")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal bool necessaryDownload;

		[Token(Token = "0x4003502")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal Action onCancel;

		[Token(Token = "0x4003503")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		internal Action onStart;

		[Token(Token = "0x4003504")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		internal Action<float> onProgress;

		[Token(Token = "0x4003505")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		internal Action onEnd;

		[Token(Token = "0x4003506")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		internal Reference<float> _003Cprogress_003E__0;

		[Token(Token = "0x4003507")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		internal Reference<bool> _003Ccancelled_003E__0;

		[Token(Token = "0x4003508")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
		internal int _003CcompletedDownloads_003E__0;

		[Token(Token = "0x4003509")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
		internal List<SoftReference>.Enumerator _0024locvar0;

		[Token(Token = "0x400350A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
		internal SoftReference _003Creference_003E__2;

		[Token(Token = "0x400350B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x88")]
		internal SimpleRoutine _003CdownloadRoutine_003E__3;

		[Token(Token = "0x400350C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x90")]
		internal AssetsDownloadManager _0024this;

		[Token(Token = "0x400350D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x98")]
		internal object _0024current;

		[Token(Token = "0x400350E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
		internal bool _0024disposing;

		[Token(Token = "0x400350F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
		internal int _0024PC;

		[Token(Token = "0x17000937")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004A19")]
			[Address(RVA = "0x18DBFB4", Offset = "0x18DBFB4", VA = "0x18DBFB4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000938")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004A1A")]
			[Address(RVA = "0x18DBFBC", Offset = "0x18DBFBC", VA = "0x18DBFBC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004A17")]
		[Address(RVA = "0x18DB564", Offset = "0x18DB564", VA = "0x18DB564")]
		[DebuggerHidden]
		public _003CDownloadCO_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004A18")]
		[Address(RVA = "0x18DB980", Offset = "0x18DB980", VA = "0x18DB980", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004A1B")]
		[Address(RVA = "0x18DBFC4", Offset = "0x18DBFC4", VA = "0x18DBFC4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004A1C")]
		[Address(RVA = "0x18DC03C", Offset = "0x18DC03C", VA = "0x18DC03C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000AB1")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F6AC", Offset = "0x81F6AC")]
	private sealed class _003CVerifyDownload_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000AB3")]
		private sealed class _003CVerifyDownload_003Ec__AnonStorey4
		{
			[Token(Token = "0x400352D")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal Reference<VerificationResult> result;

			[Token(Token = "0x400352E")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			internal _003CVerifyDownload_003Ec__Iterator1 _003C_003Ef__ref_00241;

			[Token(Token = "0x6004A29")]
			[Address(RVA = "0x18DD430", Offset = "0x18DD430", VA = "0x18DD430")]
			public _003CVerifyDownload_003Ec__AnonStorey4()
			{
			}
		}

		[Token(Token = "0x2000AB4")]
		private sealed class _003CVerifyDownload_003Ec__AnonStorey3
		{
			[Token(Token = "0x400352F")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal bool waitingForAnswer;

			[Token(Token = "0x4003530")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			internal _003CVerifyDownload_003Ec__Iterator1 _003C_003Ef__ref_00241;

			[Token(Token = "0x4003531")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
			internal _003CVerifyDownload_003Ec__AnonStorey4 _003C_003Ef__ref_00244;

			[Token(Token = "0x6004A2A")]
			[Address(RVA = "0x18DD438", Offset = "0x18DD438", VA = "0x18DD438")]
			public _003CVerifyDownload_003Ec__AnonStorey3()
			{
			}

			[Token(Token = "0x6004A2B")]
			[Address(RVA = "0x18DD650", Offset = "0x18DD650", VA = "0x18DD650")]
			internal void _003C_003Em__0()
			{
			}

			[Token(Token = "0x6004A2C")]
			[Address(RVA = "0x18DD688", Offset = "0x18DD688", VA = "0x18DD688")]
			internal void _003C_003Em__1()
			{
			}
		}

		[Token(Token = "0x2000AB5")]
		private sealed class _003CVerifyDownload_003Ec__AnonStorey5
		{
			[Token(Token = "0x4003532")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal bool internetAvailable;

			[Token(Token = "0x4003533")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x11")]
			internal bool waitingForAnswer;

			[Token(Token = "0x4003534")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			internal _003CVerifyDownload_003Ec__Iterator1 _003C_003Ef__ref_00241;

			[Token(Token = "0x4003535")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
			internal _003CVerifyDownload_003Ec__AnonStorey4 _003C_003Ef__ref_00244;

			[Token(Token = "0x6004A2D")]
			[Address(RVA = "0x18DD440", Offset = "0x18DD440", VA = "0x18DD440")]
			public _003CVerifyDownload_003Ec__AnonStorey5()
			{
			}

			[Token(Token = "0x6004A2E")]
			[Address(RVA = "0x18DD6C4", Offset = "0x18DD6C4", VA = "0x18DD6C4")]
			internal void _003C_003Em__0(bool available)
			{
			}

			[Token(Token = "0x6004A2F")]
			[Address(RVA = "0x18DD6D4", Offset = "0x18DD6D4", VA = "0x18DD6D4")]
			internal void _003C_003Em__1()
			{
			}

			[Token(Token = "0x6004A30")]
			[Address(RVA = "0x18DD70C", Offset = "0x18DD70C", VA = "0x18DD70C")]
			internal void _003C_003Em__2()
			{
			}
		}

		[Token(Token = "0x4003510")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal List<SoftReference> references;

		[Token(Token = "0x4003511")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal Reference<VerificationResult> result;

		[Token(Token = "0x4003512")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal long _003CmByteSize_003E__0;

		[Token(Token = "0x4003513")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal LocalizationManager _003Clocalization_003E__1;

		[Token(Token = "0x4003514")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal MessageBoxPanel _003CconfirmationPanel_003E__1;

		[Token(Token = "0x4003515")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		internal bool necessaryDownload;

		[Token(Token = "0x4003516")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		internal LocalizationManager _003Clocalization_003E__3;

		[Token(Token = "0x4003517")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		internal MessageBoxPanel _003CmessagePanel_003E__3;

		[Token(Token = "0x4003518")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		internal AssetsDownloadManager _0024this;

		[Token(Token = "0x4003519")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		internal object _0024current;

		[Token(Token = "0x400351A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
		internal bool _0024disposing;

		[Token(Token = "0x400351B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x64")]
		internal int _0024PC;

		[Token(Token = "0x400351C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
		private _003CVerifyDownload_003Ec__AnonStorey4 _0024locvar0;

		[Token(Token = "0x400351D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
		private _003CVerifyDownload_003Ec__AnonStorey3 _0024locvar1;

		[Token(Token = "0x400351E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
		private _003CVerifyDownload_003Ec__AnonStorey5 _0024locvar2;

		[Token(Token = "0x17000939")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004A1F")]
			[Address(RVA = "0x18DD5C8", Offset = "0x18DD5C8", VA = "0x18DD5C8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700093A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004A20")]
			[Address(RVA = "0x18DD5D0", Offset = "0x18DD5D0", VA = "0x18DD5D0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004A1D")]
		[Address(RVA = "0x18DB62C", Offset = "0x18DB62C", VA = "0x18DB62C")]
		[DebuggerHidden]
		public _003CVerifyDownload_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004A1E")]
		[Address(RVA = "0x18DC880", Offset = "0x18DC880", VA = "0x18DC880", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004A21")]
		[Address(RVA = "0x18DD5D8", Offset = "0x18DD5D8", VA = "0x18DD5D8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004A22")]
		[Address(RVA = "0x18DD5EC", Offset = "0x18DD5EC", VA = "0x18DD5EC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000AB2")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x81F70C", Offset = "0x81F70C")]
	private sealed class _003CTryDownloadAssets_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000AB6")]
		private sealed class _003CTryDownloadAssets_003Ec__AnonStorey7
		{
			[Token(Token = "0x4003536")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal bool retry;

			[Token(Token = "0x4003537")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			internal _003CTryDownloadAssets_003Ec__Iterator2 _003C_003Ef__ref_00242;

			[Token(Token = "0x6004A31")]
			[Address(RVA = "0x18DC78C", Offset = "0x18DC78C", VA = "0x18DC78C")]
			public _003CTryDownloadAssets_003Ec__AnonStorey7()
			{
			}
		}

		[Token(Token = "0x2000AB7")]
		private sealed class _003CTryDownloadAssets_003Ec__AnonStorey6
		{
			[Token(Token = "0x4003538")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal bool waitingForAnswer;

			[Token(Token = "0x4003539")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			internal _003CTryDownloadAssets_003Ec__Iterator2 _003C_003Ef__ref_00242;

			[Token(Token = "0x400353A")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
			internal _003CTryDownloadAssets_003Ec__AnonStorey7 _003C_003Ef__ref_00247;

			[Token(Token = "0x6004A32")]
			[Address(RVA = "0x18DC794", Offset = "0x18DC794", VA = "0x18DC794")]
			public _003CTryDownloadAssets_003Ec__AnonStorey6()
			{
			}

			[Token(Token = "0x6004A33")]
			[Address(RVA = "0x18DC824", Offset = "0x18DC824", VA = "0x18DC824")]
			internal void _003C_003Em__0()
			{
			}

			[Token(Token = "0x6004A34")]
			[Address(RVA = "0x18DC850", Offset = "0x18DC850", VA = "0x18DC850")]
			internal void _003C_003Em__1()
			{
			}
		}

		[Token(Token = "0x400351F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal Reference<float> progress;

		[Token(Token = "0x4003520")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal Reference<bool> cancelled;

		[Token(Token = "0x4003521")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal DownloadResourcesRequest _003CdownloadRequest_003E__1;

		[Token(Token = "0x4003522")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal int _003Cattempts_003E__1;

		[Token(Token = "0x4003523")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal SoftReference reference;

		[Token(Token = "0x4003524")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		internal LocalizationManager _003Clocalization_003E__2;

		[Token(Token = "0x4003525")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		internal MessageBoxPanel _003CmessagePanel_003E__2;

		[Token(Token = "0x4003526")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		internal bool necessaryDownload;

		[Token(Token = "0x4003527")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		internal AssetsDownloadManager _0024this;

		[Token(Token = "0x4003528")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		internal object _0024current;

		[Token(Token = "0x4003529")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
		internal bool _0024disposing;

		[Token(Token = "0x400352A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x64")]
		internal int _0024PC;

		[Token(Token = "0x400352B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
		private _003CTryDownloadAssets_003Ec__AnonStorey7 _0024locvar0;

		[Token(Token = "0x400352C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
		private _003CTryDownloadAssets_003Ec__AnonStorey6 _0024locvar1;

		[Token(Token = "0x1700093B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004A25")]
			[Address(RVA = "0x18DC79C", Offset = "0x18DC79C", VA = "0x18DC79C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700093C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004A26")]
			[Address(RVA = "0x18DC7A4", Offset = "0x18DC7A4", VA = "0x18DC7A4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004A23")]
		[Address(RVA = "0x18DB86C", Offset = "0x18DB86C", VA = "0x18DB86C")]
		[DebuggerHidden]
		public _003CTryDownloadAssets_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004A24")]
		[Address(RVA = "0x18DC0A0", Offset = "0x18DC0A0", VA = "0x18DC0A0", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004A27")]
		[Address(RVA = "0x18DC7AC", Offset = "0x18DC7AC", VA = "0x18DC7AC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004A28")]
		[Address(RVA = "0x18DC7C0", Offset = "0x18DC7C0", VA = "0x18DC7C0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000692")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	[SerializeField]
	private int _maxDownloadAttempts;

	[Token(Token = "0x4000693")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	public static Bhvr.Debug.ToggleLogStyle AssetsDownloadLog;

	[Token(Token = "0x4000694")]
	private const string _kNoConnectionHeaderId = "Popup_NoConnection_title";

	[Token(Token = "0x4000695")]
	private const string _kNoConnectionDescriptionId = "Popup_NoConnection_desc";

	[Token(Token = "0x4000696")]
	private const string _kNoServerHeaderId = "Popup_Error_CantReach_title";

	[Token(Token = "0x4000697")]
	private const string _kNoServerDescriptionId = "Popup_Error_CantReach_desc";

	[Token(Token = "0x4000698")]
	private const string _kPanelHeaderID = "Popup_Update_Prompt_title";

	[Token(Token = "0x4000699")]
	private const string _kPanelDescriptionID = "Popup_Update_Prompt_desc";

	[Token(Token = "0x400069A")]
	private const string _kDownloadButtonID = "btn_download";

	[Token(Token = "0x400069B")]
	private const string _kCancelButtonID = "btn_cancel";

	[Token(Token = "0x400069C")]
	private const string _kRetryButtonID = "btn_retry";

	[Token(Token = "0x400069D")]
	private const long _kBytesToMegaBytesDivider = 1048576L;

	[Token(Token = "0x400069E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
	private int _assetsToDownload;

	[Token(Token = "0x400069F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	private Dictionary<SoftReference, SimpleRoutine> _downloadingReferences;

	[Token(Token = "0x6000721")]
	[Address(RVA = "0x18DAF8C", Offset = "0x18DAF8C", VA = "0x18DAF8C")]
	public AssetsDownloadManager()
	{
	}

	[Token(Token = "0x6000722")]
	[Address(RVA = "0x18DB02C", Offset = "0x18DB02C", VA = "0x18DB02C")]
	public bool IsDownloading(List<SoftReference> references)
	{
		return default;
	}

	[Token(Token = "0x6000723")]
	[Address(RVA = "0x18DB174", Offset = "0x18DB174", VA = "0x18DB174")]
	public bool IsDownloaded(List<SoftReference> references)
	{
		return default;
	}

	[Token(Token = "0x6000724")]
	[Address(RVA = "0x18DB2D4", Offset = "0x18DB2D4", VA = "0x18DB2D4")]
	public SimpleRoutine Download(List<SoftReference> references, [Optional] Action onStart, [Optional] Action<float> onProgress, [Optional] Action onEnd, [Optional] Action onCancel, bool necessaryDownload = false)
	{
		return null;
	}

	[Token(Token = "0x6000725")]
	[Address(RVA = "0x18DB440", Offset = "0x18DB440", VA = "0x18DB440")]
	[DebuggerHidden]
	public IEnumerator DownloadCO(List<SoftReference> references, Action onStart, Action<float> onProgress, Action onEnd, Action onCancel, bool necessaryDownload, bool verify)
	{
		return null;
	}

	[Token(Token = "0x6000726")]
	[Address(RVA = "0x18DB56C", Offset = "0x18DB56C", VA = "0x18DB56C")]
	[DebuggerHidden]
	public IEnumerator VerifyDownload(List<SoftReference> references, bool necessaryDownload, Reference<VerificationResult> result)
	{
		return null;
	}

	[Token(Token = "0x6000727")]
	[Address(RVA = "0x18DB634", Offset = "0x18DB634", VA = "0x18DB634")]
	private long GetDownloadSizeInMegaBytes(List<SoftReference> references)
	{
		return default;
	}

	[Token(Token = "0x6000728")]
	[Address(RVA = "0x18DB798", Offset = "0x18DB798", VA = "0x18DB798")]
	[DebuggerHidden]
	private IEnumerator TryDownloadAssets(SoftReference reference, Reference<float> progress, Reference<bool> cancelled, bool necessaryDownload)
	{
		return null;
	}

	[Token(Token = "0x6000729")]
	[Address(RVA = "0x18DB874", Offset = "0x18DB874", VA = "0x18DB874")]
	private float GetDownloadingPercentage(float currentDownloadProgression)
	{
		return default;
	}
}
