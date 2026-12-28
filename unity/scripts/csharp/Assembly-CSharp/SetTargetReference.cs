using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x2000038")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x81908C", Offset = "0x81908C")]
public class SetTargetReference : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000039")]
	public class IdToReference
	{
		[Token(Token = "0x40000F9")]
		[FieldOffset(Offset = "0x10")]
		public string Id;

		[Token(Token = "0x40000FA")]
		[FieldOffset(Offset = "0x18")]
		public RectTransform Target;

		[Token(Token = "0x40000FB")]
		[FieldOffset(Offset = "0x20")]
		public string Reference;

		[Token(Token = "0x40000FC")]
		[FieldOffset(Offset = "0x28")]
		public UnityEvent OnSet;

		[Token(Token = "0x6000119")]
		[Address(RVA = "0x97EEA0", Offset = "0x97EEA0", VA = "0x97EEA0")]
		public IdToReference()
		{
		}
	}

	[Token(Token = "0x40000F7")]
	[FieldOffset(Offset = "0x18")]
	public List<IdToReference> IdsToReferences;

	[Token(Token = "0x40000F8")]
	[FieldOffset(Offset = "0x20")]
	private MoveToTarget _moveToTarget;

	[Token(Token = "0x6000117")]
	[Address(RVA = "0x97EC24", Offset = "0x97EC24", VA = "0x97EC24")]
	public SetTargetReference()
	{
	}

	[Token(Token = "0x6000118")]
	[Address(RVA = "0x97EC2C", Offset = "0x97EC2C", VA = "0x97EC2C")]
	public void Set(string id)
	{
	}
}
