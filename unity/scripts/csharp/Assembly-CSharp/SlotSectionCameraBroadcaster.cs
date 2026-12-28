using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20004A6")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x8400E8", Offset = "0x8400E8")]
public class SlotSectionCameraBroadcaster : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20004A7")]
	public class BroadcastGroup
	{
		[Token(Token = "0x4001CA6")]
		[FieldOffset(Offset = "0x10")]
		public List<SpinController> SpinControllers;

		[Token(Token = "0x4001CA7")]
		[FieldOffset(Offset = "0x18")]
		public List<RawImage> Images;

		[Token(Token = "0x4001CA8")]
		[FieldOffset(Offset = "0x20")]
		public List<MeshRenderer> MeshRenderers;

		[NonSerialized]
		[Token(Token = "0x4001CA9")]
		[FieldOffset(Offset = "0x28")]
		public RenderTexture Tex;

		[Token(Token = "0x6001D36")]
		[Address(RVA = "0xA7F1D0", Offset = "0xA7F1D0", VA = "0xA7F1D0")]
		public BroadcastGroup()
		{
		}
	}

	[Token(Token = "0x4001CA1")]
	[FieldOffset(Offset = "0x18")]
	public List<BroadcastGroup> Groups;

	[Token(Token = "0x4001CA2")]
	[FieldOffset(Offset = "0x20")]
	private Camera _broadcasterCamera;

	[Token(Token = "0x4001CA3")]
	[FieldOffset(Offset = "0x28")]
	private BroadcastGroup _currentGroup;

	[Token(Token = "0x4001CA4")]
	private const int _kDefaultRenderTextureDepth = 24;

	[Token(Token = "0x4001CA5")]
	[FieldOffset(Offset = "0x0")]
	private static List<SlotSectionCameraBroadcaster> _sBroadcasters;

	[Token(Token = "0x170002A0")]
	public Camera BroadcasterCamera
	{
		[Token(Token = "0x6001D2A")]
		[Address(RVA = "0xA7E090", Offset = "0xA7E090", VA = "0xA7E090")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170002A1")]
	public BroadcastGroup CurrentGroup
	{
		[Token(Token = "0x6001D2B")]
		[Address(RVA = "0xA7E098", Offset = "0xA7E098", VA = "0xA7E098")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170002A2")]
	public static SlotSectionCameraBroadcaster DefaultBroadcaster
	{
		[Token(Token = "0x6001D33")]
		[Address(RVA = "0xA7EF14", Offset = "0xA7EF14", VA = "0xA7EF14")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170002A3")]
	public static RawImage DefaultCurrentRawImage
	{
		[Token(Token = "0x6001D34")]
		[Address(RVA = "0xA7EF84", Offset = "0xA7EF84", VA = "0xA7EF84")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170002A4")]
	public static Camera DefaultCamera
	{
		[Token(Token = "0x6001D35")]
		[Address(RVA = "0xA7F09C", Offset = "0xA7F09C", VA = "0xA7F09C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001D29")]
	[Address(RVA = "0xA7E088", Offset = "0xA7E088", VA = "0xA7E088")]
	public SlotSectionCameraBroadcaster()
	{
	}

	[Token(Token = "0x6001D2C")]
	[Address(RVA = "0xA7E0A0", Offset = "0xA7E0A0", VA = "0xA7E0A0")]
	public BroadcastGroup GetGroup(SpinController slotSection)
	{
		return null;
	}

	[Token(Token = "0x6001D2D")]
	[Address(RVA = "0xA7E174", Offset = "0xA7E174", VA = "0xA7E174")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001D2E")]
	[Address(RVA = "0xA7E78C", Offset = "0xA7E78C", VA = "0xA7E78C")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001D2F")]
	[Address(RVA = "0xA7E83C", Offset = "0xA7E83C", VA = "0xA7E83C")]
	private void ReleaseAllTextureSingle()
	{
	}

	[Token(Token = "0x6001D30")]
	[Address(RVA = "0xA7EA1C", Offset = "0xA7EA1C", VA = "0xA7EA1C")]
	public void SetCurrentGroup(SpinController slotSection)
	{
	}

	[Token(Token = "0x6001D31")]
	[Address(RVA = "0xA7ECEC", Offset = "0xA7ECEC", VA = "0xA7ECEC")]
	public static SlotSectionCameraBroadcaster GetBroadcaster(SpinController slotSection)
	{
		return null;
	}

	[Token(Token = "0x6001D32")]
	[Address(RVA = "0xA7EDD4", Offset = "0xA7EDD4", VA = "0xA7EDD4")]
	public static BroadcastGroup GetBroadcastGroup(SpinController slotSection)
	{
		return null;
	}
}
