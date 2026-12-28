using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000A14")]
[Attribute(Name = "AddComponentMenu", RVA = "0x85B25C", Offset = "0x85B25C")]
[Attribute(Name = "RequireComponent", RVA = "0x85B25C", Offset = "0x85B25C")]
[DisallowMultipleComponent]
public class AkRoomPortal : AkUnityEventHandler
{
	[Token(Token = "0x400330B")]
	public const int MAX_ROOMS_PER_PORTAL = 2;

	[Token(Token = "0x400330C")]
	[FieldOffset(Offset = "0x30")]
	private readonly AkVector extent;

	[Token(Token = "0x400330D")]
	[FieldOffset(Offset = "0x38")]
	private readonly AkTransform portalTransform;

	[Token(Token = "0x400330E")]
	[FieldOffset(Offset = "0x40")]
	private ulong backRoomID;

	[Token(Token = "0x400330F")]
	[FieldOffset(Offset = "0x48")]
	public List<int> closePortalTriggerList;

	[Token(Token = "0x4003310")]
	[FieldOffset(Offset = "0x50")]
	private ulong frontRoomID;

	[Token(Token = "0x4003311")]
	[FieldOffset(Offset = "0x58")]
	public AkRoom[] rooms;

	[Token(Token = "0x60047BD")]
	[Address(RVA = "0xB4679C", Offset = "0xB4679C", VA = "0xB4679C")]
	public AkRoomPortal()
	{
	}

	[Token(Token = "0x60047BE")]
	[Address(RVA = "0xB468D8", Offset = "0xB468D8", VA = "0xB468D8")]
	public ulong GetID()
	{
		return default;
	}

	[Token(Token = "0x60047BF")]
	[Address(RVA = "0xB468F4", Offset = "0xB468F4", VA = "0xB468F4", Slot = "5")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x60047C0")]
	[Address(RVA = "0xB46F1C", Offset = "0xB46F1C", VA = "0xB46F1C", Slot = "6")]
	protected override void Start()
	{
	}

	[Token(Token = "0x60047C1")]
	[Address(RVA = "0xB46FA8", Offset = "0xB46FA8", VA = "0xB46FA8", Slot = "4")]
	public override void HandleEvent(GameObject in_gameObject)
	{
	}

	[Token(Token = "0x60047C2")]
	[Address(RVA = "0xB46F14", Offset = "0xB46F14", VA = "0xB46F14")]
	public void ClosePortal(GameObject in_gameObject)
	{
	}

	[Token(Token = "0x60047C3")]
	[Address(RVA = "0xB46FC0", Offset = "0xB46FC0", VA = "0xB46FC0", Slot = "7")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x60047C4")]
	[Address(RVA = "0xB46FB0", Offset = "0xB46FB0", VA = "0xB46FB0")]
	public void Open()
	{
	}

	[Token(Token = "0x60047C5")]
	[Address(RVA = "0xB46FB8", Offset = "0xB46FB8", VA = "0xB46FB8")]
	public void Close()
	{
	}

	[Token(Token = "0x60047C6")]
	[Address(RVA = "0xB470A0", Offset = "0xB470A0", VA = "0xB470A0")]
	private void ActivatePortal(bool active)
	{
	}

	[Token(Token = "0x60047C7")]
	[Address(RVA = "0xB472E8", Offset = "0xB472E8", VA = "0xB472E8")]
	public void FindOverlappingRooms(AkRoom.PriorityList[] roomList)
	{
	}

	[Token(Token = "0x60047C8")]
	[Address(RVA = "0xB475B0", Offset = "0xB475B0", VA = "0xB475B0")]
	private void FillRoomList(Vector3 center, Vector3 halfExtents, AkRoom.PriorityList list)
	{
	}

	[Token(Token = "0x60047C9")]
	[Address(RVA = "0xB477E0", Offset = "0xB477E0", VA = "0xB477E0")]
	public void SetFrontRoom(AkRoom room)
	{
	}

	[Token(Token = "0x60047CA")]
	[Address(RVA = "0xB47960", Offset = "0xB47960", VA = "0xB47960")]
	public void SetBackRoom(AkRoom room)
	{
	}

	[Token(Token = "0x60047CB")]
	[Address(RVA = "0xB47AD4", Offset = "0xB47AD4", VA = "0xB47AD4")]
	public void UpdateOverlappingRooms()
	{
	}
}
