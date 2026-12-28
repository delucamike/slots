using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200002E")]
public class RemoteAnimatorBoolean : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x200002F")]
	public class RemoteTriggerData
	{
		[Token(Token = "0x40000E6")]
		[FieldOffset(Offset = "0x10")]
		public List<Animator> Animators;

		[Token(Token = "0x40000E7")]
		[FieldOffset(Offset = "0x18")]
		public string BoolName;

		[Token(Token = "0x40000E8")]
		[FieldOffset(Offset = "0x20")]
		public bool BoolState;

		[Token(Token = "0x6000103")]
		[Address(RVA = "0xA20CD0", Offset = "0xA20CD0", VA = "0xA20CD0")]
		public RemoteTriggerData()
		{
		}
	}

	[Token(Token = "0x40000E4")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x818E74", Offset = "0x818E74")]
	[SerializeField]
	private RemoteTriggerData[] _triggersOnEnable;

	[Token(Token = "0x40000E5")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x818EC0", Offset = "0x818EC0")]
	[SerializeField]
	private RemoteTriggerData[] _triggersOnDisable;

	[Token(Token = "0x60000FF")]
	[Address(RVA = "0xA20A78", Offset = "0xA20A78", VA = "0xA20A78")]
	public RemoteAnimatorBoolean()
	{
	}

	[Token(Token = "0x6000100")]
	[Address(RVA = "0xA20A80", Offset = "0xA20A80", VA = "0xA20A80")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000101")]
	[Address(RVA = "0xA20CC8", Offset = "0xA20CC8", VA = "0xA20CC8")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000102")]
	[Address(RVA = "0xA20A88", Offset = "0xA20A88", VA = "0xA20A88")]
	private void ActivateTriggers(RemoteTriggerData[] triggerData)
	{
	}
}
