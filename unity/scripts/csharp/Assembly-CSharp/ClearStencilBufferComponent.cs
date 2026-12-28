using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200000A")]
[ExecuteInEditMode]
[Attribute(Name = "RequireComponent", RVA = "0x81812C", Offset = "0x81812C")]
[Attribute(Name = "RequireComponent", RVA = "0x81812C", Offset = "0x81812C")]
public class ClearStencilBufferComponent : SkipMasking
{
	[Token(Token = "0x4000016")]
	[FieldOffset(Offset = "0x0")]
	protected static ClearStencilBufferComponent _instance;

	[Token(Token = "0x4000017")]
	public const string SHADER_MASK_CLEAR = "SpriteMask/ClearStencil";

	[Token(Token = "0x4000018")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Vector2 _size;

	[Token(Token = "0x4000019")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Vector2 _pivot;

	[Token(Token = "0x400001A")]
	[FieldOffset(Offset = "0x28")]
	private Vector3[] vertices;

	[Token(Token = "0x400001B")]
	[FieldOffset(Offset = "0x30")]
	private MeshRenderer meshRenderer;

	[Token(Token = "0x400001C")]
	[FieldOffset(Offset = "0x38")]
	private MeshFilter meshFilter;

	[Token(Token = "0x400001D")]
	[FieldOffset(Offset = "0x40")]
	private int lastSortingOrder;

	[Token(Token = "0x400001E")]
	[FieldOffset(Offset = "0x48")]
	private string lastSortingLayerName;

	[Token(Token = "0x17000001")]
	public Vector2 size
	{
		[Token(Token = "0x600001B")]
		[Address(RVA = "0xA70974", Offset = "0xA70974", VA = "0xA70974")]
		get
		{
			return default;
		}
		[Token(Token = "0x600001C")]
		[Address(RVA = "0xA7097C", Offset = "0xA7097C", VA = "0xA7097C")]
		set
		{
		}
	}

	[Token(Token = "0x17000002")]
	public Vector2 pivot
	{
		[Token(Token = "0x600001D")]
		[Address(RVA = "0xA70BFC", Offset = "0xA70BFC", VA = "0xA70BFC")]
		get
		{
			return default;
		}
		[Token(Token = "0x600001E")]
		[Address(RVA = "0xA70C04", Offset = "0xA70C04", VA = "0xA70C04")]
		set
		{
		}
	}

	[Token(Token = "0x17000003")]
	public static ClearStencilBufferComponent Instance
	{
		[Token(Token = "0x600001F")]
		[Address(RVA = "0xA70C0C", Offset = "0xA70C0C", VA = "0xA70C0C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600001A")]
	[Address(RVA = "0xA708B0", Offset = "0xA708B0", VA = "0xA708B0")]
	public ClearStencilBufferComponent()
	{
	}

	[Token(Token = "0x6000020")]
	[Address(RVA = "0xA70DBC", Offset = "0xA70DBC", VA = "0xA70DBC")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000021")]
	[Address(RVA = "0xA713A4", Offset = "0xA713A4", VA = "0xA713A4")]
	private void OnDrawGizmos()
	{
	}

	[Token(Token = "0x6000022")]
	[Address(RVA = "0xA71600", Offset = "0xA71600", VA = "0xA71600", Slot = "4")]
	protected virtual void OnDestroy()
	{
	}

	[Token(Token = "0x6000023")]
	[Address(RVA = "0xA71654", Offset = "0xA71654", VA = "0xA71654", Slot = "5")]
	protected virtual void Reset()
	{
	}

	[Token(Token = "0x6000024")]
	[Address(RVA = "0xA715F8", Offset = "0xA715F8", VA = "0xA715F8")]
	public MeshRenderer getRenderer()
	{
		return null;
	}

	[Token(Token = "0x6000025")]
	[Address(RVA = "0xA70984", Offset = "0xA70984", VA = "0xA70984")]
	private void updateMeshSize()
	{
	}

	[Token(Token = "0x6000026")]
	[Address(RVA = "0xA70CC4", Offset = "0xA70CC4", VA = "0xA70CC4")]
	private static ClearStencilBufferComponent findInstance()
	{
		return null;
	}
}
