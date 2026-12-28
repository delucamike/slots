using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x200000C")]
[ExecuteInEditMode]
public class SpriteMask : SpriteMaskingComponent
{
	[Token(Token = "0x200000D")]
	public enum Type
	{
		[Token(Token = "0x400004E")]
		Rectangle = 0,
		[Token(Token = "0x400004F")]
		Sprite = 1,
		[Token(Token = "0x4000050")]
		Texture = 2,
		[Token(Token = "0x4000051")]
		CustomMesh = 3,
		[Token(Token = "0x4000052")]
		None = 100
	}

	[Token(Token = "0x400001F")]
	public const string SHADER_SPRITE_DEFAULT = "SpriteMask/Default";

	[Token(Token = "0x4000020")]
	public const string SHADER_SPRITE_DIFFUSE = "SpriteMask/Diffuse";

	[Token(Token = "0x4000021")]
	public const string SHADER_MASK_ROOT = "SpriteMask/Mask";

	[Token(Token = "0x4000022")]
	private const string STR_STENCIL = "_Stencil";

	[Token(Token = "0x4000023")]
	private const string STR_STENCIL_COMPARISON = "_StencilComp";

	[Token(Token = "0x4000024")]
	private const string STR_STENCIL_READ_MASK = "_StencilReadMask";

	[Token(Token = "0x4000025")]
	private const string STR_COLOR_MASK = "_ColorMask";

	[Token(Token = "0x4000026")]
	private const int MAX_LEVELS = 3;

	[Token(Token = "0x4000027")]
	private const int BASE_RENDER_QUEUE = 3000;

	[Token(Token = "0x4000028")]
	[FieldOffset(Offset = "0x20")]
	[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x8181F8", Offset = "0x8181F8")]
	[SerializeField]
	public List<Transform> maskedObjects;

	[Token(Token = "0x4000029")]
	[FieldOffset(Offset = "0x28")]
	public bool forceDefaultMaterialOnChilds;

	[Token(Token = "0x400002A")]
	[FieldOffset(Offset = "0x29")]
	public bool forceIndividualMaterialOnChilds;

	[Token(Token = "0x400002B")]
	[FieldOffset(Offset = "0x2C")]
	[SerializeField]
	private Type _type;

	[Token(Token = "0x400002C")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Vector2 _size;

	[Token(Token = "0x400002D")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private Vector2 _pivot;

	[Token(Token = "0x400002E")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private Texture2D _texture;

	[Token(Token = "0x400002F")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private Sprite _sprite;

	[Token(Token = "0x4000030")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private bool _inverted;

	[Token(Token = "0x4000031")]
	[FieldOffset(Offset = "0x51")]
	[SerializeField]
	private bool _showMaskGraphics;

	[Token(Token = "0x4000032")]
	[FieldOffset(Offset = "0x58")]
	private Dictionary<Material, Material> individualMaterials;

	[Token(Token = "0x4000033")]
	[FieldOffset(Offset = "0x0")]
	private static bool[] stencilIds;

	[Token(Token = "0x4000034")]
	[FieldOffset(Offset = "0x60")]
	private int propertyStencilReadMask;

	[Token(Token = "0x4000035")]
	[FieldOffset(Offset = "0x64")]
	private int propertyStencilComp;

	[Token(Token = "0x4000036")]
	[FieldOffset(Offset = "0x68")]
	private int propertyColorMask;

	[Token(Token = "0x4000037")]
	[FieldOffset(Offset = "0x6C")]
	private int propertyStencil;

	[Token(Token = "0x4000038")]
	[FieldOffset(Offset = "0x8")]
	private static List<Renderer> rendererComponents;

	[Token(Token = "0x4000039")]
	[FieldOffset(Offset = "0x10")]
	private static List<SpriteMask> maskComponents;

	[Token(Token = "0x400003A")]
	[FieldOffset(Offset = "0x18")]
	private static List<SpriteMaskingComponent> maskingComponents;

	[Token(Token = "0x400003B")]
	[FieldOffset(Offset = "0x20")]
	private static List<SpriteMaskingPart> maskingPartComponents;

	[Token(Token = "0x400003C")]
	[FieldOffset(Offset = "0x28")]
	private static List<SkipMasking> skipMaskingComponents;

	[Token(Token = "0x400003D")]
	[FieldOffset(Offset = "0x70")]
	private Vector3[] vertices;

	[Token(Token = "0x400003E")]
	[FieldOffset(Offset = "0x78")]
	private Vector2[] uv;

	[Token(Token = "0x400003F")]
	[FieldOffset(Offset = "0x80")]
	private int[] triangles;

	[Token(Token = "0x4000040")]
	[FieldOffset(Offset = "0x88")]
	private Material _defaultSpriteMaterial;

	[Token(Token = "0x4000041")]
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	private string _defaultSpriteShaderName;

	[Token(Token = "0x4000042")]
	[FieldOffset(Offset = "0x98")]
	private SpriteRenderer spriteRenderer;

	[Token(Token = "0x4000043")]
	[FieldOffset(Offset = "0xA0")]
	private ClearStencilBufferComponent clearStencilComponent;

	[Token(Token = "0x4000044")]
	[FieldOffset(Offset = "0xA8")]
	private MeshRenderer meshRenderer;

	[Token(Token = "0x4000045")]
	[FieldOffset(Offset = "0xB0")]
	private bool isTypeApplyed;

	[Token(Token = "0x4000046")]
	[FieldOffset(Offset = "0xB8")]
	private Material _maskMaterial;

	[Token(Token = "0x4000047")]
	[FieldOffset(Offset = "0xC0")]
	private MeshFilter meshFilter;

	[Token(Token = "0x4000048")]
	[FieldOffset(Offset = "0xC8")]
	private int? parentStencilId;

	[Token(Token = "0x4000049")]
	[FieldOffset(Offset = "0xD0")]
	private string instanceId;

	[Token(Token = "0x400004A")]
	[FieldOffset(Offset = "0xD8")]
	private int _stencilId;

	[Token(Token = "0x400004B")]
	[FieldOffset(Offset = "0xDC")]
	private int _level;

	[Token(Token = "0x400004C")]
	[FieldOffset(Offset = "0xE0")]
	private Vector2 _previousSize;

	[Token(Token = "0x17000004")]
	public int stencilId
	{
		[Token(Token = "0x6000029")]
		[Address(RVA = "0xA995B0", Offset = "0xA995B0", VA = "0xA995B0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000005")]
	public int maskIdPerLevel
	{
		[Token(Token = "0x600002A")]
		[Address(RVA = "0xA995B8", Offset = "0xA995B8", VA = "0xA995B8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000006")]
	public int level
	{
		[Token(Token = "0x600002B")]
		[Address(RVA = "0xA995C4", Offset = "0xA995C4", VA = "0xA995C4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000007")]
	public int maskRenderQueue
	{
		[Token(Token = "0x600002C")]
		[Address(RVA = "0xA995CC", Offset = "0xA995CC", VA = "0xA995CC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000008")]
	public int spriteRenderQueue
	{
		[Token(Token = "0x600002D")]
		[Address(RVA = "0xA995E0", Offset = "0xA995E0", VA = "0xA995E0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000009")]
	public bool isRoot
	{
		[Token(Token = "0x600002E")]
		[Address(RVA = "0xA995F4", Offset = "0xA995F4", VA = "0xA995F4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700000A")]
	[Attribute(Name = "ObsoleteAttribute", RVA = "0x818334", Offset = "0x818334")]
	public List<Transform> maskingRoots
	{
		[Token(Token = "0x600002F")]
		[Address(RVA = "0xA99604", Offset = "0xA99604", VA = "0xA99604")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700000B")]
	public bool isChild
	{
		[Token(Token = "0x6000030")]
		[Address(RVA = "0xA9960C", Offset = "0xA9960C", VA = "0xA9960C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700000C")]
	public override bool isEnabled
	{
		[Token(Token = "0x6000031")]
		[Address(RVA = "0xA9961C", Offset = "0xA9961C", VA = "0xA9961C", Slot = "4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700000D")]
	public Type type
	{
		[Token(Token = "0x6000032")]
		[Address(RVA = "0xA99624", Offset = "0xA99624", VA = "0xA99624")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000033")]
		[Address(RVA = "0xA9962C", Offset = "0xA9962C", VA = "0xA9962C")]
		set
		{
		}
	}

	[Token(Token = "0x1700000E")]
	public Vector2 size
	{
		[Token(Token = "0x6000034")]
		[Address(RVA = "0xA997EC", Offset = "0xA997EC", VA = "0xA997EC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000035")]
		[Address(RVA = "0xA99AC0", Offset = "0xA99AC0", VA = "0xA99AC0")]
		set
		{
		}
	}

	[Token(Token = "0x1700000F")]
	public Vector2 pivot
	{
		[Token(Token = "0x6000036")]
		[Address(RVA = "0xA99E60", Offset = "0xA99E60", VA = "0xA99E60")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000037")]
		[Address(RVA = "0xA9A20C", Offset = "0xA9A20C", VA = "0xA9A20C")]
		set
		{
		}
	}

	[Token(Token = "0x17000010")]
	public Sprite sprite
	{
		[Token(Token = "0x6000038")]
		[Address(RVA = "0xA9A334", Offset = "0xA9A334", VA = "0xA9A334")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000039")]
		[Address(RVA = "0xA9A33C", Offset = "0xA9A33C", VA = "0xA9A33C")]
		set
		{
		}
	}

	[Token(Token = "0x17000011")]
	public Texture2D texture
	{
		[Token(Token = "0x600003A")]
		[Address(RVA = "0xA9A470", Offset = "0xA9A470", VA = "0xA9A470")]
		get
		{
			return null;
		}
		[Token(Token = "0x600003B")]
		[Address(RVA = "0xA9A478", Offset = "0xA9A478", VA = "0xA9A478")]
		set
		{
		}
	}

	[Token(Token = "0x17000012")]
	public bool inverted
	{
		[Token(Token = "0x600003C")]
		[Address(RVA = "0xA9A75C", Offset = "0xA9A75C", VA = "0xA9A75C")]
		get
		{
			return default;
		}
		[Token(Token = "0x600003D")]
		[Address(RVA = "0xA9A764", Offset = "0xA9A764", VA = "0xA9A764")]
		set
		{
		}
	}

	[Token(Token = "0x17000013")]
	public bool showMaskGraphics
	{
		[Token(Token = "0x600003E")]
		[Address(RVA = "0xA9A7E8", Offset = "0xA9A7E8", VA = "0xA9A7E8")]
		get
		{
			return default;
		}
		[Token(Token = "0x600003F")]
		[Address(RVA = "0xA9A7F0", Offset = "0xA9A7F0", VA = "0xA9A7F0")]
		set
		{
		}
	}

	[Token(Token = "0x17000014")]
	public Shader spritesShader
	{
		[Token(Token = "0x6000040")]
		[Address(RVA = "0xA9A87C", Offset = "0xA9A87C", VA = "0xA9A87C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000041")]
		[Address(RVA = "0xA9A9EC", Offset = "0xA9A9EC", VA = "0xA9A9EC")]
		set
		{
		}
	}

	[Token(Token = "0x17000015")]
	private Material defaultSpriteMaterial
	{
		[Token(Token = "0x6000042")]
		[Address(RVA = "0xA9A8AC", Offset = "0xA9A8AC", VA = "0xA9A8AC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000016")]
	private Material maskMaterial
	{
		[Token(Token = "0x6000043")]
		[Address(RVA = "0xA9A5B8", Offset = "0xA9A5B8", VA = "0xA9A5B8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000028")]
	[Address(RVA = "0xA99354", Offset = "0xA99354", VA = "0xA99354")]
	public SpriteMask()
	{
	}

	[Token(Token = "0x6000044")]
	[Address(RVA = "0xA9AD70", Offset = "0xA9AD70", VA = "0xA9AD70")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000045")]
	[Address(RVA = "0xA9B0C8", Offset = "0xA9B0C8", VA = "0xA9B0C8")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000046")]
	[Address(RVA = "0xA9B338", Offset = "0xA9B338", VA = "0xA9B338")]
	private void Start()
	{
	}

	[Token(Token = "0x6000047")]
	[Address(RVA = "0xA9B368", Offset = "0xA9B368", VA = "0xA9B368")]
	private void Update()
	{
	}

	[Token(Token = "0x6000048")]
	[Address(RVA = "0xA9B430", Offset = "0xA9B430", VA = "0xA9B430")]
	private void RequestTypeApply()
	{
	}

	[Token(Token = "0x6000049")]
	[Address(RVA = "0xA9B438", Offset = "0xA9B438", VA = "0xA9B438")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x600004A")]
	[Address(RVA = "0xA9BBA0", Offset = "0xA9BBA0", VA = "0xA9BBA0")]
	[Attribute(Name = "ContextMenu", RVA = "0x8182C4", Offset = "0x8182C4")]
	public void updateMask()
	{
	}

	[Token(Token = "0x600004B")]
	[Address(RVA = "0xA9B7E8", Offset = "0xA9B7E8", VA = "0xA9B7E8")]
	public void updateMaskingComponents()
	{
	}

	[Token(Token = "0x600004C")]
	[Address(RVA = "0xA9A7BC", Offset = "0xA9A7BC", VA = "0xA9A7BC")]
	[Attribute(Name = "ContextMenu", RVA = "0x8182FC", Offset = "0x8182FC")]
	public void updateSprites()
	{
	}

	[Token(Token = "0x600004D")]
	[Address(RVA = "0xA9C450", Offset = "0xA9C450", VA = "0xA9C450")]
	public void updateSprites(Transform trans)
	{
	}

	[Token(Token = "0x600004E")]
	[Address(RVA = "0xA9B2FC", Offset = "0xA9B2FC", VA = "0xA9B2FC")]
	public void update()
	{
	}

	[Token(Token = "0x600004F")]
	[Address(RVA = "0xA9C55C", Offset = "0xA9C55C", VA = "0xA9C55C")]
	public static SpriteMask updateFor(Transform t)
	{
		return null;
	}

	[Token(Token = "0x6000050")]
	[Address(RVA = "0xA9B6A4", Offset = "0xA9B6A4", VA = "0xA9B6A4")]
	public static SpriteMask getParentMask(Transform t)
	{
		return null;
	}

	[Token(Token = "0x6000051")]
	[Address(RVA = "0xA9964C", Offset = "0xA9964C", VA = "0xA9964C")]
	private void applyType()
	{
	}

	[Token(Token = "0x6000052")]
	[Address(RVA = "0xA9CE3C", Offset = "0xA9CE3C", VA = "0xA9CE3C", Slot = "5")]
	protected override void doUpdateSprite(Transform t, CompareFunction comp, int stencil)
	{
	}

	[Token(Token = "0x6000053")]
	[Address(RVA = "0xA9D7C4", Offset = "0xA9D7C4", VA = "0xA9D7C4")]
	private Material getIndividualMaterial(Material origin)
	{
		return null;
	}

	[Token(Token = "0x6000054")]
	[Address(RVA = "0xA9AEAC", Offset = "0xA9AEAC", VA = "0xA9AEAC")]
	private void clearChildsMaterial(Transform t)
	{
	}

	[Token(Token = "0x6000055")]
	[Address(RVA = "0xA9D960", Offset = "0xA9D960", VA = "0xA9D960")]
	private void clearMaterial(Material m)
	{
	}

	[Token(Token = "0x6000056")]
	[Address(RVA = "0xA9C304", Offset = "0xA9C304", VA = "0xA9C304")]
	private void updateMaterial(Material m, int? stencil, CompareFunction? comp, int? readMask)
	{
	}

	[Token(Token = "0x6000057")]
	[Address(RVA = "0xA9C1D0", Offset = "0xA9C1D0", VA = "0xA9C1D0")]
	private int getId(int level)
	{
		return default;
	}

	[Token(Token = "0x6000058")]
	[Address(RVA = "0xA9B604", Offset = "0xA9B604", VA = "0xA9B604")]
	private void releaseId(int id)
	{
	}

	[Token(Token = "0x6000059")]
	[Address(RVA = "0xA9ACFC", Offset = "0xA9ACFC", VA = "0xA9ACFC")]
	private bool hasStencilSupport(Material m)
	{
		return default;
	}

	[Token(Token = "0x600005A")]
	[Address(RVA = "0xA9DA00", Offset = "0xA9DA00", VA = "0xA9DA00")]
	private string readOwnerId(string str)
	{
		return null;
	}

	[Token(Token = "0x600005B")]
	[Address(RVA = "0xA9C61C", Offset = "0xA9C61C", VA = "0xA9C61C")]
	private void destroySpriteComponents()
	{
	}

	[Token(Token = "0x600005C")]
	[Address(RVA = "0xA9CA64", Offset = "0xA9CA64", VA = "0xA9CA64")]
	private void destroyMeshComponents()
	{
	}

	[Token(Token = "0x600005D")]
	[Address(RVA = "0xA9CCA8", Offset = "0xA9CCA8", VA = "0xA9CCA8")]
	private void maybeDestroyRuntimeMesh()
	{
	}

	[Token(Token = "0x600005E")]
	[Address(RVA = "0xA9CB7C", Offset = "0xA9CB7C", VA = "0xA9CB7C")]
	private void ensureSpriteRenderer()
	{
	}

	[Token(Token = "0x600005F")]
	[Address(RVA = "0xA9C6D0", Offset = "0xA9C6D0", VA = "0xA9C6D0")]
	private void ensureMeshComponents()
	{
	}

	[Token(Token = "0x6000060")]
	[Address(RVA = "0xA99BE8", Offset = "0xA99BE8", VA = "0xA99BE8")]
	private void updateMeshSize()
	{
	}

	[Token(Token = "0x6000061")]
	[Address(RVA = "0xA9DA90", Offset = "0xA9DA90", VA = "0xA9DA90")]
	public Renderer getRenderer()
	{
		return null;
	}

	[Token(Token = "0x6000062")]
	[Address(RVA = "0xA9B1A4", Offset = "0xA9B1A4", VA = "0xA9B1A4")]
	private static Renderer getRenderer(Component c)
	{
		return null;
	}

	[Token(Token = "0x6000063")]
	[Address(RVA = "0xA9D6D0", Offset = "0xA9D6D0", VA = "0xA9D6D0")]
	private static bool hasMaskingPart(Component t)
	{
		return default;
	}

	[Token(Token = "0x6000064")]
	[Address(RVA = "0xA9D5DC", Offset = "0xA9D5DC", VA = "0xA9D5DC")]
	private static bool hasSkipMasking(Component t)
	{
		return default;
	}

	[Token(Token = "0x6000065")]
	[Address(RVA = "0xA9C078", Offset = "0xA9C078", VA = "0xA9C078")]
	private static SpriteMaskingComponent getMaskingComponent(Component t)
	{
		return null;
	}

	[Token(Token = "0x6000066")]
	[Address(RVA = "0xA9DAF4", Offset = "0xA9DAF4", VA = "0xA9DAF4")]
	private static SpriteMask getSpriteMask(Component t)
	{
		return null;
	}

	[Token(Token = "0x6000067")]
	[Address(RVA = "0xA9A188", Offset = "0xA9A188", VA = "0xA9A188")]
	public Vector2 getPivot(Bounds bounds)
	{
		return default;
	}
}
