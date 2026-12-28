using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000A1C")]
[Attribute(Name = "AddComponentMenu", RVA = "0x85B570", Offset = "0x85B570")]
[Attribute(Name = "RequireComponent", RVA = "0x85B570", Offset = "0x85B570")]
[DisallowMultipleComponent]
public class AkSpatialAudioListener : AkSpatialAudioBase
{
	[Token(Token = "0x2000A1D")]
	public class SpatialAudioListenerList
	{
		[Token(Token = "0x4003338")]
		[FieldOffset(Offset = "0x10")]
		private readonly List<AkSpatialAudioListener> listenerList;

		[Token(Token = "0x170008CE")]
		public List<AkSpatialAudioListener> ListenerList
		{
			[Token(Token = "0x6004800")]
			[Address(RVA = "0x18C4310", Offset = "0x18C4310", VA = "0x18C4310")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60047FF")]
		[Address(RVA = "0x18C42A0", Offset = "0x18C42A0", VA = "0x18C42A0")]
		public SpatialAudioListenerList()
		{
		}

		[Token(Token = "0x6004801")]
		[Address(RVA = "0x18C3FE8", Offset = "0x18C3FE8", VA = "0x18C3FE8")]
		public bool Add(AkSpatialAudioListener listener)
		{
			return default;
		}

		[Token(Token = "0x6004802")]
		[Address(RVA = "0x18C4150", Offset = "0x18C4150", VA = "0x18C4150")]
		public bool Remove(AkSpatialAudioListener listener)
		{
			return default;
		}

		[Token(Token = "0x6004803")]
		[Address(RVA = "0x18C4318", Offset = "0x18C4318", VA = "0x18C4318")]
		private void Refresh()
		{
		}
	}

	[Token(Token = "0x4003335")]
	[FieldOffset(Offset = "0x0")]
	private static AkSpatialAudioListener s_SpatialAudioListener;

	[Token(Token = "0x4003336")]
	[FieldOffset(Offset = "0x8")]
	private static readonly SpatialAudioListenerList spatialAudioListeners;

	[Token(Token = "0x4003337")]
	[FieldOffset(Offset = "0x20")]
	private AkAudioListener AkAudioListener;

	[Token(Token = "0x170008CC")]
	public static AkAudioListener TheSpatialAudioListener
	{
		[Token(Token = "0x60047F9")]
		[Address(RVA = "0x18C3DD4", Offset = "0x18C3DD4", VA = "0x18C3DD4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170008CD")]
	public static SpatialAudioListenerList SpatialAudioListeners
	{
		[Token(Token = "0x60047FA")]
		[Address(RVA = "0x18C3EAC", Offset = "0x18C3EAC", VA = "0x18C3EAC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60047F8")]
	[Address(RVA = "0x18C3DD0", Offset = "0x18C3DD0", VA = "0x18C3DD0")]
	public AkSpatialAudioListener()
	{
	}

	[Token(Token = "0x60047FB")]
	[Address(RVA = "0x18C3F14", Offset = "0x18C3F14", VA = "0x18C3F14")]
	private void Awake()
	{
	}

	[Token(Token = "0x60047FC")]
	[Address(RVA = "0x18C3F6C", Offset = "0x18C3F6C", VA = "0x18C3F6C")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60047FD")]
	[Address(RVA = "0x18C40D4", Offset = "0x18C40D4", VA = "0x18C40D4")]
	private void OnDisable()
	{
	}
}
