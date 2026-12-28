using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20009F6")]
[Attribute(Name = "AddComponentMenu", RVA = "0x85AA40", Offset = "0x85AA40")]
[Attribute(Name = "RequireComponent", RVA = "0x85AA40", Offset = "0x85AA40")]
[DisallowMultipleComponent]
public class AkAudioListener : MonoBehaviour
{
	[Token(Token = "0x20009F7")]
	public class BaseListenerList
	{
		[Token(Token = "0x4003279")]
		[FieldOffset(Offset = "0x10")]
		private readonly List<ulong> listenerIdList;

		[Token(Token = "0x400327A")]
		[FieldOffset(Offset = "0x18")]
		private readonly List<AkAudioListener> listenerList;

		[Token(Token = "0x170008BD")]
		public List<AkAudioListener> ListenerList
		{
			[Token(Token = "0x600471F")]
			[Address(RVA = "0x197E8C8", Offset = "0x197E8C8", VA = "0x197E8C8")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600471E")]
		[Address(RVA = "0x197E830", Offset = "0x197E830", VA = "0x197E830")]
		public BaseListenerList()
		{
		}

		[Token(Token = "0x6004720")]
		[Address(RVA = "0x197E8D0", Offset = "0x197E8D0", VA = "0x197E8D0", Slot = "4")]
		public virtual bool Add(AkAudioListener listener)
		{
			return default;
		}

		[Token(Token = "0x6004721")]
		[Address(RVA = "0x197E9E4", Offset = "0x197E9E4", VA = "0x197E9E4", Slot = "5")]
		public virtual bool Remove(AkAudioListener listener)
		{
			return default;
		}

		[Token(Token = "0x6004722")]
		[Address(RVA = "0x197EAF4", Offset = "0x197EAF4", VA = "0x197EAF4")]
		public ulong[] GetListenerIds()
		{
			return null;
		}
	}

	[Token(Token = "0x20009F8")]
	public class DefaultListenerList : BaseListenerList
	{
		[Token(Token = "0x6004723")]
		[Address(RVA = "0x197E82C", Offset = "0x197E82C", VA = "0x197E82C")]
		public DefaultListenerList()
		{
		}

		[Token(Token = "0x6004724")]
		[Address(RVA = "0x197EB50", Offset = "0x197EB50", VA = "0x197EB50", Slot = "4")]
		public override bool Add(AkAudioListener listener)
		{
			return default;
		}

		[Token(Token = "0x6004725")]
		[Address(RVA = "0x197EC28", Offset = "0x197EC28", VA = "0x197EC28", Slot = "5")]
		public override bool Remove(AkAudioListener listener)
		{
			return default;
		}
	}

	[Token(Token = "0x4003273")]
	[FieldOffset(Offset = "0x0")]
	private static readonly DefaultListenerList defaultListeners;

	[Token(Token = "0x4003274")]
	[FieldOffset(Offset = "0x18")]
	private ulong akGameObjectID;

	[Token(Token = "0x4003275")]
	[FieldOffset(Offset = "0x20")]
	private List<AkGameObj> EmittersToStartListeningTo;

	[Token(Token = "0x4003276")]
	[FieldOffset(Offset = "0x28")]
	private List<AkGameObj> EmittersToStopListeningTo;

	[Token(Token = "0x4003277")]
	[FieldOffset(Offset = "0x30")]
	public bool isDefaultListener;

	[Token(Token = "0x4003278")]
	[FieldOffset(Offset = "0x34")]
	[SerializeField]
	public int listenerId;

	[Token(Token = "0x170008BC")]
	public static DefaultListenerList DefaultListeners
	{
		[Token(Token = "0x6004713")]
		[Address(RVA = "0x197DF80", Offset = "0x197DF80", VA = "0x197DF80")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6004712")]
	[Address(RVA = "0x197DEE0", Offset = "0x197DEE0", VA = "0x197DEE0")]
	public AkAudioListener()
	{
	}

	[Token(Token = "0x6004714")]
	[Address(RVA = "0x197DFE8", Offset = "0x197DFE8", VA = "0x197DFE8")]
	public void StartListeningToEmitter(AkGameObj emitter)
	{
	}

	[Token(Token = "0x6004715")]
	[Address(RVA = "0x197E078", Offset = "0x197E078", VA = "0x197E078")]
	public void StopListeningToEmitter(AkGameObj emitter)
	{
	}

	[Token(Token = "0x6004716")]
	[Address(RVA = "0x197E108", Offset = "0x197E108", VA = "0x197E108")]
	public void SetIsDefaultListener(bool isDefault)
	{
	}

	[Token(Token = "0x6004717")]
	[Address(RVA = "0x197E1FC", Offset = "0x197E1FC", VA = "0x197E1FC")]
	private void Awake()
	{
	}

	[Token(Token = "0x6004718")]
	[Address(RVA = "0x197E3B0", Offset = "0x197E3B0", VA = "0x197E3B0")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6004719")]
	[Address(RVA = "0x197E444", Offset = "0x197E444", VA = "0x197E444")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x600471A")]
	[Address(RVA = "0x197E4D8", Offset = "0x197E4D8", VA = "0x197E4D8")]
	private void Update()
	{
	}

	[Token(Token = "0x600471B")]
	[Address(RVA = "0x197E6C4", Offset = "0x197E6C4", VA = "0x197E6C4")]
	public ulong GetAkGameObjectID()
	{
		return default;
	}

	[Token(Token = "0x600471C")]
	[Address(RVA = "0x197E6CC", Offset = "0x197E6CC", VA = "0x197E6CC")]
	public void Migrate14()
	{
	}
}
