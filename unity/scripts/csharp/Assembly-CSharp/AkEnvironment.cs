using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20009FB")]
[Attribute(Name = "AddComponentMenu", RVA = "0x85ABBC", Offset = "0x85ABBC")]
[Attribute(Name = "RequireComponent", RVA = "0x85ABBC", Offset = "0x85ABBC")]
[ExecuteInEditMode]
public class AkEnvironment : MonoBehaviour
{
	[Token(Token = "0x20009FC")]
	public class AkEnvironment_CompareByPriority : IComparer<AkEnvironment>
	{
		[Token(Token = "0x6004737")]
		[Address(RVA = "0x1989D58", Offset = "0x1989D58", VA = "0x1989D58")]
		public AkEnvironment_CompareByPriority()
		{
		}

		[Token(Token = "0x6004738")]
		[Address(RVA = "0x1989D68", Offset = "0x1989D68", VA = "0x1989D68", Slot = "5")]
		public virtual int Compare(AkEnvironment a, AkEnvironment b)
		{
			return default;
		}
	}

	[Token(Token = "0x20009FD")]
	public class AkEnvironment_CompareBySelectionAlgorithm : AkEnvironment_CompareByPriority
	{
		[Token(Token = "0x6004739")]
		[Address(RVA = "0x1989D60", Offset = "0x1989D60", VA = "0x1989D60")]
		public AkEnvironment_CompareBySelectionAlgorithm()
		{
		}

		[Token(Token = "0x600473A")]
		[Address(RVA = "0x1989E24", Offset = "0x1989E24", VA = "0x1989E24", Slot = "5")]
		public override int Compare(AkEnvironment a, AkEnvironment b)
		{
			return default;
		}
	}

	[Token(Token = "0x4003281")]
	public const int MAX_NB_ENVIRONMENTS = 4;

	[Token(Token = "0x4003282")]
	[FieldOffset(Offset = "0x0")]
	public static AkEnvironment_CompareByPriority s_compareByPriority;

	[Token(Token = "0x4003283")]
	[FieldOffset(Offset = "0x8")]
	public static AkEnvironment_CompareBySelectionAlgorithm s_compareBySelectionAlgorithm;

	[Token(Token = "0x4003284")]
	[FieldOffset(Offset = "0x18")]
	public bool excludeOthers;

	[Token(Token = "0x4003285")]
	[FieldOffset(Offset = "0x19")]
	public bool isDefault;

	[Token(Token = "0x4003286")]
	[FieldOffset(Offset = "0x1C")]
	public int m_auxBusID;

	[Token(Token = "0x4003287")]
	[FieldOffset(Offset = "0x20")]
	private Collider m_Collider;

	[Token(Token = "0x4003288")]
	[FieldOffset(Offset = "0x28")]
	public int priority;

	[Token(Token = "0x6004730")]
	[Address(RVA = "0x1989C44", Offset = "0x1989C44", VA = "0x1989C44")]
	public AkEnvironment()
	{
	}

	[Token(Token = "0x6004731")]
	[Address(RVA = "0x1989C4C", Offset = "0x1989C4C", VA = "0x1989C4C")]
	public uint GetAuxBusID()
	{
		return default;
	}

	[Token(Token = "0x6004732")]
	[Address(RVA = "0x1989C54", Offset = "0x1989C54", VA = "0x1989C54")]
	public void SetAuxBusID(int in_auxBusID)
	{
	}

	[Token(Token = "0x6004733")]
	[Address(RVA = "0x1989C5C", Offset = "0x1989C5C", VA = "0x1989C5C")]
	public float GetAuxSendValueForPosition(Vector3 in_position)
	{
		return default;
	}

	[Token(Token = "0x6004734")]
	[Address(RVA = "0x1989C64", Offset = "0x1989C64", VA = "0x1989C64")]
	public Collider GetCollider()
	{
		return null;
	}

	[Token(Token = "0x6004735")]
	[Address(RVA = "0x1989C6C", Offset = "0x1989C6C", VA = "0x1989C6C")]
	public void Awake()
	{
	}
}
