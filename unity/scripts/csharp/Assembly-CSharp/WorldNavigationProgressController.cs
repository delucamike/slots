using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20004DF")]
public class WorldNavigationProgressController : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20004E0")]
	public class AnimatorList
	{
		[Token(Token = "0x4001DC3")]
		[FieldOffset(Offset = "0x10")]
		public string WorldId;

		[Token(Token = "0x4001DC4")]
		[FieldOffset(Offset = "0x18")]
		public List<Animator> Animators;

		[Token(Token = "0x6001E71")]
		[Address(RVA = "0x17674DC", Offset = "0x17674DC", VA = "0x17674DC")]
		public AnimatorList()
		{
		}
	}

	[Token(Token = "0x4001DC0")]
	[FieldOffset(Offset = "0x18")]
	private SlotDatabase _slotDatabase;

	[Token(Token = "0x4001DC1")]
	[FieldOffset(Offset = "0x20")]
	public string UnlockTrigger;

	[Token(Token = "0x4001DC2")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[HideInInspector]
	public List<AnimatorList> ListofAnimators;

	[Token(Token = "0x6001E6C")]
	[Address(RVA = "0x1766B50", Offset = "0x1766B50", VA = "0x1766B50")]
	public WorldNavigationProgressController()
	{
	}

	[Token(Token = "0x6001E6D")]
	[Address(RVA = "0x1766B58", Offset = "0x1766B58", VA = "0x1766B58")]
	private void Start()
	{
	}

	[Token(Token = "0x6001E6E")]
	[Address(RVA = "0x17671A0", Offset = "0x17671A0", VA = "0x17671A0")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001E6F")]
	[Address(RVA = "0x1766CE0", Offset = "0x1766CE0", VA = "0x1766CE0")]
	public void UnlockIcons()
	{
	}

	[Token(Token = "0x6001E70")]
	[Address(RVA = "0x1767250", Offset = "0x1767250", VA = "0x1767250")]
	public void OnSlotUnlocked(List<string> unlockedSlots)
	{
	}
}
