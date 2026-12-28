using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000030")]
public class RemoteAnimatorTriggerer : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000031")]
	public class RemoteTriggerData
	{
		[Token(Token = "0x40000EB")]
		[FieldOffset(Offset = "0x10")]
		public List<Animator> Animators;

		[Token(Token = "0x40000EC")]
		[FieldOffset(Offset = "0x18")]
		public string TriggerName;

		[Token(Token = "0x6000108")]
		[Address(RVA = "0xA20FBC", Offset = "0xA20FBC", VA = "0xA20FBC")]
		public RemoteTriggerData()
		{
		}
	}

	[Token(Token = "0x40000E9")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x818F0C", Offset = "0x818F0C")]
	[SerializeField]
	private RemoteTriggerData[] _triggersOnEnable;

	[Token(Token = "0x40000EA")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x818F58", Offset = "0x818F58")]
	[SerializeField]
	private RemoteTriggerData[] _triggersOnDisable;

	[Token(Token = "0x6000104")]
	[Address(RVA = "0xA20CD8", Offset = "0xA20CD8", VA = "0xA20CD8")]
	public RemoteAnimatorTriggerer()
	{
	}

	[Token(Token = "0x6000105")]
	[Address(RVA = "0xA20CE0", Offset = "0xA20CE0", VA = "0xA20CE0")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000106")]
	[Address(RVA = "0xA20FB4", Offset = "0xA20FB4", VA = "0xA20FB4")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000107")]
	[Address(RVA = "0xA20CE8", Offset = "0xA20CE8", VA = "0xA20CE8")]
	private void ActivateTriggers(RemoteTriggerData[] triggerData)
	{
	}
}
