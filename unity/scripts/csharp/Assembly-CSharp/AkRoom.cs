using System.Collections.Generic;
using AK.Wwise;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000A11")]
[Attribute(Name = "AddComponentMenu", RVA = "0x85B15C", Offset = "0x85B15C")]
[Attribute(Name = "RequireComponent", RVA = "0x85B15C", Offset = "0x85B15C")]
[DisallowMultipleComponent]
public class AkRoom : MonoBehaviour
{
	[Token(Token = "0x2000A12")]
	public class PriorityList
	{
		[Token(Token = "0x2000A13")]
		private class CompareByPriority : IComparer<AkRoom>
		{
			[Token(Token = "0x60047BB")]
			[Address(RVA = "0xB45480", Offset = "0xB45480", VA = "0xB45480")]
			public CompareByPriority()
			{
			}

			[Token(Token = "0x60047BC")]
			[Address(RVA = "0xB45488", Offset = "0xB45488", VA = "0xB45488", Slot = "5")]
			public virtual int Compare(AkRoom a, AkRoom b)
			{
				return default;
			}
		}

		[Token(Token = "0x4003309")]
		[FieldOffset(Offset = "0x0")]
		private static readonly CompareByPriority s_compareByPriority;

		[Token(Token = "0x400330A")]
		[FieldOffset(Offset = "0x10")]
		public List<AkRoom> rooms;

		[Token(Token = "0x60047B3")]
		[Address(RVA = "0xB4503C", Offset = "0xB4503C", VA = "0xB4503C")]
		public PriorityList()
		{
		}

		[Token(Token = "0x60047B4")]
		[Address(RVA = "0xB450AC", Offset = "0xB450AC", VA = "0xB450AC")]
		public ulong GetHighestPriorityRoomID()
		{
			return default;
		}

		[Token(Token = "0x60047B5")]
		[Address(RVA = "0xB4517C", Offset = "0xB4517C", VA = "0xB4517C")]
		public AkRoom GetHighestPriorityRoom()
		{
			return null;
		}

		[Token(Token = "0x60047B6")]
		[Address(RVA = "0xB4520C", Offset = "0xB4520C", VA = "0xB4520C")]
		public void Add(AkRoom room)
		{
		}

		[Token(Token = "0x60047B7")]
		[Address(RVA = "0xB4538C", Offset = "0xB4538C", VA = "0xB4538C")]
		public void Remove(AkRoom room)
		{
		}

		[Token(Token = "0x60047B8")]
		[Address(RVA = "0xB453F8", Offset = "0xB453F8", VA = "0xB453F8")]
		public bool Contains(AkRoom room)
		{
			return default;
		}

		[Token(Token = "0x60047B9")]
		[Address(RVA = "0xB452A8", Offset = "0xB452A8", VA = "0xB452A8")]
		public int BinarySearch(AkRoom room)
		{
			return default;
		}
	}

	[Token(Token = "0x4003303")]
	[FieldOffset(Offset = "0x0")]
	public static ulong INVALID_ROOM_ID;

	[Token(Token = "0x4003304")]
	[FieldOffset(Offset = "0x8")]
	private static int RoomCount;

	[Token(Token = "0x4003305")]
	[FieldOffset(Offset = "0x18")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x85B1F4", Offset = "0x85B1F4")]
	public int priority;

	[Token(Token = "0x4003306")]
	[FieldOffset(Offset = "0x20")]
	public AuxBus reverbAuxBus;

	[Token(Token = "0x4003307")]
	[FieldOffset(Offset = "0x28")]
	[Attribute(Name = "RangeAttribute", RVA = "0x85B22C", Offset = "0x85B22C")]
	public float reverbLevel;

	[Token(Token = "0x4003308")]
	[FieldOffset(Offset = "0x2C")]
	[Attribute(Name = "RangeAttribute", RVA = "0x85B244", Offset = "0x85B244")]
	public float wallOcclusion;

	[Token(Token = "0x170008C3")]
	public static bool IsSpatialAudioEnabled
	{
		[Token(Token = "0x60047AC")]
		[Address(RVA = "0xB44468", Offset = "0xB44468", VA = "0xB44468")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60047AB")]
	[Address(RVA = "0xB44458", Offset = "0xB44458", VA = "0xB44458")]
	public AkRoom()
	{
	}

	[Token(Token = "0x60047AD")]
	[Address(RVA = "0xB4454C", Offset = "0xB4454C", VA = "0xB4454C")]
	public ulong GetID()
	{
		return default;
	}

	[Token(Token = "0x60047AE")]
	[Address(RVA = "0xB44568", Offset = "0xB44568", VA = "0xB44568")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60047AF")]
	[Address(RVA = "0xB44CC0", Offset = "0xB44CC0", VA = "0xB44CC0")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x60047B0")]
	[Address(RVA = "0xB44DD0", Offset = "0xB44DD0", VA = "0xB44DD0")]
	private void OnTriggerEnter(Collider in_other)
	{
	}

	[Token(Token = "0x60047B1")]
	[Address(RVA = "0xB44EDC", Offset = "0xB44EDC", VA = "0xB44EDC")]
	private void OnTriggerExit(Collider in_other)
	{
	}
}
