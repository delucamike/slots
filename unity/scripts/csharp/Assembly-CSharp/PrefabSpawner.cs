using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x2000741")]
[ExecuteInEditMode]
public class PrefabSpawner : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000742")]
	public class PrefabSpawnerAttachment
	{
		[Token(Token = "0x4002676")]
		[FieldOffset(Offset = "0x10")]
		public GameObject ObjectToSpawn;

		[Token(Token = "0x4002677")]
		[FieldOffset(Offset = "0x18")]
		[AttributeAttribute(Name = "ChildTransformAttribute", RVA = "0x847B88", Offset = "0x847B88")]
		public string ChildName;

		[Token(Token = "0x4002678")]
		[FieldOffset(Offset = "0x20")]
		public Vector3 LocalPosition;

		[Token(Token = "0x4002679")]
		[FieldOffset(Offset = "0x2C")]
		public Vector3 LocalScale;

		[Token(Token = "0x400267A")]
		[FieldOffset(Offset = "0x38")]
		public Vector3 LocalRotation;

		[Token(Token = "0x400267B")]
		[FieldOffset(Offset = "0x48")]
		[HideInInspector]
		public GameObject ObjectInstance;

		[Token(Token = "0x6002900")]
		[Address(RVA = "0x98EB30", Offset = "0x98EB30", VA = "0x98EB30")]
		public PrefabSpawnerAttachment()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000743")]
	public class PrefabSpawnerMaterialOverride
	{
		[Token(Token = "0x400267C")]
		[FieldOffset(Offset = "0x10")]
		[AssociatedMaterial]
		public Material oldMaterial;

		[Token(Token = "0x400267D")]
		[FieldOffset(Offset = "0x18")]
		public Material newMaterial;

		[Token(Token = "0x6002901")]
		[Address(RVA = "0x98EBD4", Offset = "0x98EBD4", VA = "0x98EBD4")]
		public PrefabSpawnerMaterialOverride()
		{
		}
	}

	[Token(Token = "0x2000744")]
	public enum PrefabSpawnerColliderType
	{
		[Token(Token = "0x400267F")]
		None,
		[Token(Token = "0x4002680")]
		BoxCollider,
		[Token(Token = "0x4002681")]
		BoxTrigger,
		[Token(Token = "0x4002682")]
		MeshCollider,
		[Token(Token = "0x4002683")]
		MeshTrigger
	}

	[Token(Token = "0x2000745")]
	public enum GizmoMode
	{
		[Token(Token = "0x4002685")]
		Default,
		[Token(Token = "0x4002686")]
		WithoutWire,
		[Token(Token = "0x4002687")]
		NoGizmos
	}

	[Token(Token = "0x2000746")]
	public enum RootMotionMode
	{
		[Token(Token = "0x4002689")]
		Default,
		[Token(Token = "0x400268A")]
		OverrideTrue,
		[Token(Token = "0x400268B")]
		OverrideFalse
	}

	[Token(Token = "0x2000747")]
	public enum RendererMode
	{
		[Token(Token = "0x400268D")]
		None,
		[Token(Token = "0x400268E")]
		Mesh,
		[Token(Token = "0x400268F")]
		Canvas
	}

	[Token(Token = "0x4002661")]
	[FieldOffset(Offset = "0x18")]
	public GameObject ObjectToSpawn;

	[Token(Token = "0x4002662")]
	[FieldOffset(Offset = "0x20")]
	public bool TransferAnimatorComponentToParent;

	[Token(Token = "0x4002663")]
	[FieldOffset(Offset = "0x24")]
	public RootMotionMode RootMotionOverride;

	[Token(Token = "0x4002664")]
	[FieldOffset(Offset = "0x28")]
	public bool KeepLocalRotation;

	[Token(Token = "0x4002665")]
	[FieldOffset(Offset = "0x29")]
	public bool KeepLocalScale;

	[Token(Token = "0x4002666")]
	[FieldOffset(Offset = "0x2A")]
	public bool KeepLocalPosition;

	[Token(Token = "0x4002667")]
	[FieldOffset(Offset = "0x2B")]
	public bool OverrideLayer;

	[Token(Token = "0x4002668")]
	[FieldOffset(Offset = "0x2C")]
	public bool AllowParticleSystemRenderers;

	[Token(Token = "0x4002669")]
	[FieldOffset(Offset = "0x2D")]
	public bool ManualSpawn;

	[Token(Token = "0x400266A")]
	[FieldOffset(Offset = "0x30")]
	public PrefabSpawnerColliderType MeshRendererCollider;

	[Token(Token = "0x400266B")]
	[FieldOffset(Offset = "0x38")]
	public RuntimeAnimatorController RuntimeAnimatorController;

	[Token(Token = "0x400266C")]
	[FieldOffset(Offset = "0x40")]
	public AnimatorUpdateMode UpdateMode;

	[Token(Token = "0x400266D")]
	[FieldOffset(Offset = "0x44")]
	[AttributeAttribute(Name = "TooltipAttribute", RVA = "0x847AFC", Offset = "0x847AFC")]
	public bool UpdateMeshRenderersOffscreen;

	[Token(Token = "0x400266E")]
	[FieldOffset(Offset = "0x48")]
	public List<PrefabSpawnerAttachment> Attachments;

	[Token(Token = "0x400266F")]
	[FieldOffset(Offset = "0x50")]
	public List<PrefabSpawnerMaterialOverride> MaterialOverrides;

	[Token(Token = "0x4002670")]
	[FieldOffset(Offset = "0x58")]
	[AttributeAttribute(Name = "ChildTransformAttribute", RVA = "0x847B34", Offset = "0x847B34")]
	public List<string> ChildrenToRemove;

	[Token(Token = "0x4002671")]
	[FieldOffset(Offset = "0x60")]
	public GameObject VisualRepresentation;

	[Token(Token = "0x4002672")]
	[FieldOffset(Offset = "0x68")]
	public UnityEvent OnSpawned;

	[NonSerialized]
	[Token(Token = "0x4002673")]
	[FieldOffset(Offset = "0x70")]
	public bool DrawPreview;

	[Token(Token = "0x4002674")]
	[FieldOffset(Offset = "0x78")]
	[HideInInspector]
	[SerializeField]
	private GameObject mObjectInstance;

	[Token(Token = "0x4002675")]
	[FieldOffset(Offset = "0x80")]
	private RendererMode mMode;

	[Token(Token = "0x170003E4")]
	public GameObject ObjectInstance
	{
		[Token(Token = "0x60028F7")]
		[Address(RVA = "0x98CD00", Offset = "0x98CD00", VA = "0x98CD00")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170003E5")]
	private GameObject ObjectToDraw
	{
		[Token(Token = "0x60028F8")]
		[Address(RVA = "0x98CD08", Offset = "0x98CD08", VA = "0x98CD08")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60028F6")]
	[Address(RVA = "0x98CC2C", Offset = "0x98CC2C", VA = "0x98CC2C")]
	public PrefabSpawner()
	{
	}

	[Token(Token = "0x60028F9")]
	[Address(RVA = "0x98CD9C", Offset = "0x98CD9C", VA = "0x98CD9C")]
	private static List<Material> ProcessMaterials(Material[] sourceMaterials, PrefabSpawner sourceSpawner, bool isAttachment)
	{
		return null;
	}

	[Token(Token = "0x60028FA")]
	[Address(RVA = "0x98D010", Offset = "0x98D010", VA = "0x98D010")]
	private static void ProcessRuntimeMaterials(GameObject parentObject, PrefabSpawner sourceSpawner)
	{
	}

	[Token(Token = "0x60028FB")]
	[Address(RVA = "0x98D370", Offset = "0x98D370", VA = "0x98D370")]
	private static void SetLayerRecursively(GameObject obj, int newLayer)
	{
	}

	[Token(Token = "0x60028FC")]
	[Address(RVA = "0x98D6DC", Offset = "0x98D6DC", VA = "0x98D6DC")]
	public static List<PrefabSpawner> GetPrefabSpawnersRecursively(Transform t, bool nonActive = true)
	{
		return null;
	}

	[Token(Token = "0x60028FD")]
	[Address(RVA = "0x98D870", Offset = "0x98D870", VA = "0x98D870")]
	public static void SpawnObject(PrefabSpawner prefabSpawner)
	{
	}

	[Token(Token = "0x60028FE")]
	[Address(RVA = "0x98EA00", Offset = "0x98EA00", VA = "0x98EA00")]
	private void Awake()
	{
	}

	[Token(Token = "0x60028FF")]
	[Address(RVA = "0x98E940", Offset = "0x98E940", VA = "0x98E940")]
	public RendererMode GetRendererMode(GameObject gameObject)
	{
		return default;
	}
}
