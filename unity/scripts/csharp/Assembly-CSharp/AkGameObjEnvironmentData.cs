using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000A08")]
public class AkGameObjEnvironmentData
{
	[Token(Token = "0x40032CF")]
	[FieldOffset(Offset = "0x10")]
	private readonly List<AkEnvironment> activeEnvironments;

	[Token(Token = "0x40032D0")]
	[FieldOffset(Offset = "0x18")]
	private readonly List<AkEnvironment> activeEnvironmentsFromPortals;

	[Token(Token = "0x40032D1")]
	[FieldOffset(Offset = "0x20")]
	private readonly List<AkEnvironmentPortal> activePortals;

	[Token(Token = "0x40032D2")]
	[FieldOffset(Offset = "0x28")]
	private readonly AkAuxSendArray auxSendValues;

	[Token(Token = "0x40032D3")]
	[FieldOffset(Offset = "0x30")]
	private Vector3 lastPosition;

	[Token(Token = "0x40032D4")]
	[FieldOffset(Offset = "0x3C")]
	private bool hasEnvironmentListChanged;

	[Token(Token = "0x40032D5")]
	[FieldOffset(Offset = "0x3D")]
	private bool hasActivePortalListChanged;

	[Token(Token = "0x40032D6")]
	[FieldOffset(Offset = "0x3E")]
	private bool hasSentZero;

	[Token(Token = "0x600477D")]
	[Address(RVA = "0x198E09C", Offset = "0x198E09C", VA = "0x198E09C")]
	public AkGameObjEnvironmentData()
	{
	}

	[Token(Token = "0x600477E")]
	[Address(RVA = "0x198EED0", Offset = "0x198EED0", VA = "0x198EED0")]
	private void AddHighestPriorityEnvironmentsFromPortals(Vector3 position)
	{
	}

	[Token(Token = "0x600477F")]
	[Address(RVA = "0x198F110", Offset = "0x198F110", VA = "0x198F110")]
	private void AddHighestPriorityEnvironments(Vector3 position)
	{
	}

	[Token(Token = "0x6004780")]
	[Address(RVA = "0x198E300", Offset = "0x198E300", VA = "0x198E300")]
	public void UpdateAuxSend(GameObject gameObject, Vector3 position)
	{
	}

	[Token(Token = "0x6004781")]
	[Address(RVA = "0x198F2B0", Offset = "0x198F2B0", VA = "0x198F2B0")]
	private void TryAddEnvironment(AkEnvironment env)
	{
	}

	[Token(Token = "0x6004782")]
	[Address(RVA = "0x198F444", Offset = "0x198F444", VA = "0x198F444")]
	private void RemoveEnvironment(AkEnvironment env)
	{
	}

	[Token(Token = "0x6004783")]
	[Address(RVA = "0x198E1AC", Offset = "0x198E1AC", VA = "0x198E1AC")]
	public void AddAkEnvironment(Collider environmentCollider, Collider gameObjectCollider)
	{
	}

	[Token(Token = "0x6004784")]
	[Address(RVA = "0x198F4D8", Offset = "0x198F4D8", VA = "0x198F4D8")]
	private bool AkEnvironmentBelongsToActivePortals(AkEnvironment env)
	{
		return default;
	}

	[Token(Token = "0x6004785")]
	[Address(RVA = "0x198EC6C", Offset = "0x198EC6C", VA = "0x198EC6C")]
	public void RemoveAkEnvironment(Collider environmentCollider, Collider gameObjectCollider)
	{
	}
}
