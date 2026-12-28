using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Video;

[Token(Token = "0x200055A")]
public class VideoBroadcaster : MonoBehaviour
{
	[Token(Token = "0x200055B")]
	public enum PreparationState
	{
		[Token(Token = "0x4001F4B")]
		Preparing,
		[Token(Token = "0x4001F4C")]
		Successful,
		[Token(Token = "0x4001F4D")]
		Failed,
		[Token(Token = "0x4001F4E")]
		Playing,
		[Token(Token = "0x4001F4F")]
		ReadyToReset,
		[Token(Token = "0x4001F50")]
		None
	}

	[Token(Token = "0x200055C")]
	public class VideoPlayerData
	{
		[Token(Token = "0x4001F51")]
		[FieldOffset(Offset = "0x10")]
		public VideoPlayer VideoPlayer;

		[Token(Token = "0x4001F52")]
		[FieldOffset(Offset = "0x18")]
		public PreparationState State;

		[Token(Token = "0x4001F53")]
		[FieldOffset(Offset = "0x20")]
		public RenderTexture RenderTex;

		[Token(Token = "0x4001F54")]
		[FieldOffset(Offset = "0x28")]
		public Material VideoMaterial;

		[Token(Token = "0x4001F55")]
		[FieldOffset(Offset = "0x30")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84363C", Offset = "0x84363C")]
		[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84363C", Offset = "0x84363C")]
		private Action<Material> m_OnSuccess;

		[Token(Token = "0x4001F56")]
		[FieldOffset(Offset = "0x38")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x843678", Offset = "0x843678")]
		[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x843678", Offset = "0x843678")]
		private Action m_OnFail;

		[Token(Token = "0x140000D6")]
		public event Action<Material> OnSuccess
		{
			[Token(Token = "0x6002043")]
			[Address(RVA = "0x9D32E0", Offset = "0x9D32E0", VA = "0x9D32E0")]
			add
			{
			}
			[Token(Token = "0x6002044")]
			[Address(RVA = "0x9D4330", Offset = "0x9D4330", VA = "0x9D4330")]
			remove
			{
			}
		}

		[Token(Token = "0x140000D7")]
		public event Action OnFail
		{
			[Token(Token = "0x6002045")]
			[Address(RVA = "0x9D33C8", Offset = "0x9D33C8", VA = "0x9D33C8")]
			add
			{
			}
			[Token(Token = "0x6002046")]
			[Address(RVA = "0x9D4418", Offset = "0x9D4418", VA = "0x9D4418")]
			remove
			{
			}
		}

		[Token(Token = "0x6002042")]
		[Address(RVA = "0x9D2CAC", Offset = "0x9D2CAC", VA = "0x9D2CAC")]
		public VideoPlayerData(Video videoClip)
		{
		}

		[Token(Token = "0x6002047")]
		[Address(RVA = "0x9D423C", Offset = "0x9D423C", VA = "0x9D423C")]
		private void PrepareVideo()
		{
		}

		[Token(Token = "0x6002048")]
		[Address(RVA = "0x9D4500", Offset = "0x9D4500", VA = "0x9D4500")]
		private void OnSuccessHandler(VideoPlayer source)
		{
		}

		[Token(Token = "0x6002049")]
		[Address(RVA = "0x9D46EC", Offset = "0x9D46EC", VA = "0x9D46EC")]
		private void OnErrorHandler(VideoPlayer source, string message)
		{
		}

		[Token(Token = "0x600204A")]
		[Address(RVA = "0x9D4808", Offset = "0x9D4808", VA = "0x9D4808")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8436B4", Offset = "0x8436B4")]
		private void _003CVideoPlayerData_003Em__0(VideoClip clip)
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200055D")]
	public struct Video
	{
		[Token(Token = "0x2000DB7")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x843738", Offset = "0x843738")]
		private sealed class _003CLoadClipRoutine_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
		{
			[Token(Token = "0x40044B8")]
			[FieldOffset(Offset = "0x10")]
			internal SoftReference.ResourceAsyncRequest _003Crequest_003E__0;

			[Token(Token = "0x40044B9")]
			[FieldOffset(Offset = "0x18")]
			internal Action<VideoClip> doneCallback;

			[Token(Token = "0x40044BA")]
			[FieldOffset(Offset = "0x20")]
			internal Video _0024this;

			[Token(Token = "0x40044BB")]
			[FieldOffset(Offset = "0x38")]
			internal object _0024current;

			[Token(Token = "0x40044BC")]
			[FieldOffset(Offset = "0x40")]
			internal bool _0024disposing;

			[Token(Token = "0x40044BD")]
			[FieldOffset(Offset = "0x44")]
			internal int _0024PC;

			[Token(Token = "0x17000D55")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
			{
				[Token(Token = "0x60058CB")]
				[Address(RVA = "0x9D41B4", Offset = "0x9D41B4", VA = "0x9D41B4", Slot = "8")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x17000D56")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x60058CC")]
				[Address(RVA = "0x9D41BC", Offset = "0x9D41BC", VA = "0x9D41BC", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x60058C9")]
			[Address(RVA = "0x9D406C", Offset = "0x9D406C", VA = "0x9D406C")]
			[DebuggerHidden]
			public _003CLoadClipRoutine_003Ec__Iterator0()
			{
			}

			[Token(Token = "0x60058CA")]
			[Address(RVA = "0x9D407C", Offset = "0x9D407C", VA = "0x9D407C", Slot = "5")]
			public bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x60058CD")]
			[Address(RVA = "0x9D41C4", Offset = "0x9D41C4", VA = "0x9D41C4", Slot = "7")]
			[DebuggerHidden]
			public void Dispose()
			{
			}

			[Token(Token = "0x60058CE")]
			[Address(RVA = "0x9D41D8", Offset = "0x9D41D8", VA = "0x9D41D8", Slot = "6")]
			[DebuggerHidden]
			public void Reset()
			{
			}
		}

		[Token(Token = "0x4001F57")]
		[FieldOffset(Offset = "0x0")]
		[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x8436C4", Offset = "0x8436C4")]
		public SoftReference ClipRef;

		[Token(Token = "0x4001F58")]
		[FieldOffset(Offset = "0x8")]
		public string Url;

		[Token(Token = "0x4001F59")]
		[FieldOffset(Offset = "0x10")]
		public int Width;

		[Token(Token = "0x4001F5A")]
		[FieldOffset(Offset = "0x14")]
		public int Height;

		[Token(Token = "0x170002E5")]
		public string Id
		{
			[Token(Token = "0x600204B")]
			[Address(RVA = "0x9D3F00", Offset = "0x9D3F00", VA = "0x9D3F00")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170002E6")]
		public VideoSource Source
		{
			[Token(Token = "0x600204C")]
			[Address(RVA = "0x9D3F2C", Offset = "0x9D3F2C", VA = "0x9D3F2C")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x170002E7")]
		public bool IsValid
		{
			[Token(Token = "0x600204D")]
			[Address(RVA = "0x9D3F34", Offset = "0x9D3F34", VA = "0x9D3F34")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x600204E")]
		[Address(RVA = "0x9D4064", Offset = "0x9D4064", VA = "0x9D4064")]
		public void StartLoadingClip(Action<VideoClip> doneCallback)
		{
		}

		[Token(Token = "0x600204F")]
		[Address(RVA = "0x9D4074", Offset = "0x9D4074", VA = "0x9D4074")]
		[DebuggerHidden]
		private IEnumerator LoadClipRoutine(Action<VideoClip> doneCallback)
		{
			return null;
		}
	}

	[Token(Token = "0x2000DB8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x843798", Offset = "0x843798")]
	private sealed class _003CWaitEndVideo_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40044BE")]
		[FieldOffset(Offset = "0x10")]
		internal Video clip;

		[Token(Token = "0x40044BF")]
		[FieldOffset(Offset = "0x28")]
		internal VideoBroadcaster _0024this;

		[Token(Token = "0x40044C0")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x40044C1")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x40044C2")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000D57")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60058D1")]
			[Address(RVA = "0x9D3E34", Offset = "0x9D3E34", VA = "0x9D3E34", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D58")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60058D2")]
			[Address(RVA = "0x9D3E3C", Offset = "0x9D3E3C", VA = "0x9D3E3C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60058CF")]
		[Address(RVA = "0x9D3A50", Offset = "0x9D3A50", VA = "0x9D3A50")]
		[DebuggerHidden]
		public _003CWaitEndVideo_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60058D0")]
		[Address(RVA = "0x9D3CF8", Offset = "0x9D3CF8", VA = "0x9D3CF8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60058D3")]
		[Address(RVA = "0x9D3E44", Offset = "0x9D3E44", VA = "0x9D3E44", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60058D4")]
		[Address(RVA = "0x9D3E58", Offset = "0x9D3E58", VA = "0x9D3E58", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001F44")]
	[FieldOffset(Offset = "0x0")]
	private static VideoBroadcaster _sInstance;

	[Token(Token = "0x4001F45")]
	[FieldOffset(Offset = "0x8")]
	private static bool _sApplicationIsQuitting;

	[Token(Token = "0x4001F46")]
	[FieldOffset(Offset = "0x10")]
	private static string _videoShaderName;

	[Token(Token = "0x4001F47")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private List<Video> _toPrepareOnStart;

	[Token(Token = "0x4001F48")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private int _videoDuree;

	[Token(Token = "0x4001F49")]
	[FieldOffset(Offset = "0x28")]
	private Dictionary<string, VideoPlayerData> _videoPlayerData;

	[Token(Token = "0x170002E4")]
	public static VideoBroadcaster Instance
	{
		[Token(Token = "0x6002035")]
		[Address(RVA = "0x9D2538", Offset = "0x9D2538", VA = "0x9D2538")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002034")]
	[Address(RVA = "0x9D24C8", Offset = "0x9D24C8", VA = "0x9D24C8")]
	public VideoBroadcaster()
	{
	}

	[Token(Token = "0x6002036")]
	[Address(RVA = "0x9D268C", Offset = "0x9D268C", VA = "0x9D268C")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6002037")]
	[Address(RVA = "0x9D2954", Offset = "0x9D2954", VA = "0x9D2954")]
	private void Awake()
	{
	}

	[Token(Token = "0x6002038")]
	[Address(RVA = "0x9D2A78", Offset = "0x9D2A78", VA = "0x9D2A78")]
	private void Start()
	{
	}

	[Token(Token = "0x6002039")]
	[Address(RVA = "0x9D3040", Offset = "0x9D3040", VA = "0x9D3040")]
	public void Prepare(Video clip, Action<Material> OnSuccess, Action OnFail)
	{
	}

	[Token(Token = "0x600203A")]
	[Address(RVA = "0x9D34B0", Offset = "0x9D34B0", VA = "0x9D34B0")]
	public void Play(Video clip)
	{
	}

	[Token(Token = "0x600203B")]
	[Address(RVA = "0x9D37E4", Offset = "0x9D37E4", VA = "0x9D37E4")]
	public void Stop(Video clip)
	{
	}

	[Token(Token = "0x600203C")]
	[Address(RVA = "0x9D38E4", Offset = "0x9D38E4", VA = "0x9D38E4")]
	public void ResetVideo(Video clip)
	{
	}

	[Token(Token = "0x600203D")]
	[Address(RVA = "0x9D3724", Offset = "0x9D3724", VA = "0x9D3724")]
	[DebuggerHidden]
	private IEnumerator WaitEndVideo(Video clip)
	{
		return null;
	}

	[Token(Token = "0x600203E")]
	[Address(RVA = "0x9D3A58", Offset = "0x9D3A58", VA = "0x9D3A58")]
	public VideoPlayer GetClipPlayer(Video clip)
	{
		return null;
	}

	[Token(Token = "0x600203F")]
	[Address(RVA = "0x9D3B40", Offset = "0x9D3B40", VA = "0x9D3B40")]
	public PreparationState GetPreparationState(string key)
	{
		return default;
	}

	[Token(Token = "0x6002040")]
	[Address(RVA = "0x9D3BF0", Offset = "0x9D3BF0", VA = "0x9D3BF0")]
	public void SetPreparationState(string key, PreparationState state)
	{
	}
}
