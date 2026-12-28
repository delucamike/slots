using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace _DDI.Animation;

[Token(Token = "0x200001E")]
public class AnimEventExtender : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x200001F")]
	public class NamedEvent
	{
		[Token(Token = "0x4000084")]
		[FieldOffset(Offset = "0x10")]
		public string Name;

		[Token(Token = "0x4000085")]
		[FieldOffset(Offset = "0x18")]
		public UnityEvent Actions;

		[Token(Token = "0x60000B4")]
		[Address(RVA = "0x19741DC", Offset = "0x19741DC", VA = "0x19741DC")]
		public NamedEvent()
		{
		}
	}

	[Token(Token = "0x4000083")]
	[FieldOffset(Offset = "0x18")]
	public NamedEvent[] Events;

	[Token(Token = "0x60000B2")]
	[Address(RVA = "0x1974014", Offset = "0x1974014", VA = "0x1974014")]
	public AnimEventExtender()
	{
	}

	[Token(Token = "0x60000B3")]
	[Address(RVA = "0x197401C", Offset = "0x197401C", VA = "0x197401C")]
	public void DoEvent(string name)
	{
	}
}
