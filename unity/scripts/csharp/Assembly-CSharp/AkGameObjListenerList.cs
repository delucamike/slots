using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000A09")]
public class AkGameObjListenerList : AkAudioListener.BaseListenerList
{
	[NonSerialized]
	[Token(Token = "0x40032D7")]
	[FieldOffset(Offset = "0x20")]
	private AkGameObj akGameObj;

	[Token(Token = "0x40032D8")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	public List<AkAudioListener> initialListenerList;

	[Token(Token = "0x40032D9")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	public bool useDefaultListeners;

	[Token(Token = "0x6004786")]
	[Address(RVA = "0x198DD9C", Offset = "0x198DD9C", VA = "0x198DD9C")]
	public AkGameObjListenerList()
	{
	}

	[Token(Token = "0x6004787")]
	[Address(RVA = "0x198F624", Offset = "0x198F624", VA = "0x198F624")]
	public void SetUseDefaultListeners(bool useDefault)
	{
	}

	[Token(Token = "0x6004788")]
	[Address(RVA = "0x198E49C", Offset = "0x198E49C", VA = "0x198E49C")]
	public void Init(AkGameObj akGameObj)
	{
	}

	[Token(Token = "0x6004789")]
	[Address(RVA = "0x198F838", Offset = "0x198F838", VA = "0x198F838", Slot = "4")]
	public override bool Add(AkAudioListener listener)
	{
		return default;
	}

	[Token(Token = "0x600478A")]
	[Address(RVA = "0x198F930", Offset = "0x198F930", VA = "0x198F930", Slot = "5")]
	public override bool Remove(AkAudioListener listener)
	{
		return default;
	}
}
