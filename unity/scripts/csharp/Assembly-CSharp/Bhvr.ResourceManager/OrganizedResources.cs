using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Bhvr.ResourceManager;

[Token(Token = "0x200076C")]
public sealed class OrganizedResources : Resources<OrganizedResources>
{
	[Token(Token = "0x4002729")]
	[FieldOffset(Offset = "0x10")]
	public Dictionary<string, Texture> Textures;

	[Token(Token = "0x400272A")]
	[FieldOffset(Offset = "0x18")]
	public Dictionary<string, Material> Materials;

	[Token(Token = "0x400272B")]
	[FieldOffset(Offset = "0x20")]
	public Dictionary<string, Mesh> Meshes;

	[Token(Token = "0x400272C")]
	[FieldOffset(Offset = "0x28")]
	public Dictionary<string, AnimationClip> AnimationClips;

	[Token(Token = "0x400272D")]
	[FieldOffset(Offset = "0x30")]
	public Dictionary<string, GameObject> GameObjects;

	[Token(Token = "0x400272E")]
	[FieldOffset(Offset = "0x38")]
	public Dictionary<string, AudioClip> AudioClips;

	[Token(Token = "0x400272F")]
	[FieldOffset(Offset = "0x40")]
	public Dictionary<string, Sprite> Sprites;

	[Token(Token = "0x4002730")]
	[FieldOffset(Offset = "0x48")]
	public Dictionary<string, Avatar> Avatars;

	[Token(Token = "0x4002731")]
	[FieldOffset(Offset = "0x50")]
	public Dictionary<string, TextAsset> TextAssets;

	[Token(Token = "0x4002732")]
	[FieldOffset(Offset = "0x58")]
	public Dictionary<string, ScriptableObject> ScriptableObjects;

	[Token(Token = "0x4002733")]
	[FieldOffset(Offset = "0x60")]
	public List<UnityEngine.Object> Resources;

	[Token(Token = "0x4002734")]
	[FieldOffset(Offset = "0x68")]
	private Dictionary<Type, ScriptableObject> _typedScriptableObjects;

	[Token(Token = "0x1700043C")]
	[field: Token(Token = "0x4002735")]
	[field: FieldOffset(Offset = "0x70")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8490B0", Offset = "0x8490B0")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8490B0", Offset = "0x8490B0")]
	public Texture Texture
	{
		[Token(Token = "0x6002A20")]
		[Address(RVA = "0x192AB6C", Offset = "0x192AB6C", VA = "0x192AB6C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849308", Offset = "0x849308")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002A21")]
		[Address(RVA = "0x192AB74", Offset = "0x192AB74", VA = "0x192AB74")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849318", Offset = "0x849318")]
		private set
		{
		}
	}

	[Token(Token = "0x1700043D")]
	[field: Token(Token = "0x4002736")]
	[field: FieldOffset(Offset = "0x78")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8490EC", Offset = "0x8490EC")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8490EC", Offset = "0x8490EC")]
	public Material Material
	{
		[Token(Token = "0x6002A22")]
		[Address(RVA = "0x192AB7C", Offset = "0x192AB7C", VA = "0x192AB7C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849328", Offset = "0x849328")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002A23")]
		[Address(RVA = "0x192AB84", Offset = "0x192AB84", VA = "0x192AB84")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849338", Offset = "0x849338")]
		private set
		{
		}
	}

	[Token(Token = "0x1700043E")]
	[field: Token(Token = "0x4002737")]
	[field: FieldOffset(Offset = "0x80")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849128", Offset = "0x849128")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x849128", Offset = "0x849128")]
	public Mesh Mesh
	{
		[Token(Token = "0x6002A24")]
		[Address(RVA = "0x192AB8C", Offset = "0x192AB8C", VA = "0x192AB8C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849348", Offset = "0x849348")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002A25")]
		[Address(RVA = "0x192AB94", Offset = "0x192AB94", VA = "0x192AB94")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849358", Offset = "0x849358")]
		private set
		{
		}
	}

	[Token(Token = "0x1700043F")]
	[field: Token(Token = "0x4002738")]
	[field: FieldOffset(Offset = "0x88")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849164", Offset = "0x849164")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x849164", Offset = "0x849164")]
	public AnimationClip AnimationClip
	{
		[Token(Token = "0x6002A26")]
		[Address(RVA = "0x192AB9C", Offset = "0x192AB9C", VA = "0x192AB9C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849368", Offset = "0x849368")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002A27")]
		[Address(RVA = "0x192ABA4", Offset = "0x192ABA4", VA = "0x192ABA4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849378", Offset = "0x849378")]
		private set
		{
		}
	}

	[Token(Token = "0x17000440")]
	[field: Token(Token = "0x4002739")]
	[field: FieldOffset(Offset = "0x90")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8491A0", Offset = "0x8491A0")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8491A0", Offset = "0x8491A0")]
	public GameObject GameObject
	{
		[Token(Token = "0x6002A28")]
		[Address(RVA = "0x192ABAC", Offset = "0x192ABAC", VA = "0x192ABAC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849388", Offset = "0x849388")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002A29")]
		[Address(RVA = "0x192ABB4", Offset = "0x192ABB4", VA = "0x192ABB4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849398", Offset = "0x849398")]
		private set
		{
		}
	}

	[Token(Token = "0x17000441")]
	[field: Token(Token = "0x400273A")]
	[field: FieldOffset(Offset = "0x98")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8491DC", Offset = "0x8491DC")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8491DC", Offset = "0x8491DC")]
	public AudioClip AudioClip
	{
		[Token(Token = "0x6002A2A")]
		[Address(RVA = "0x192ABBC", Offset = "0x192ABBC", VA = "0x192ABBC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8493A8", Offset = "0x8493A8")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002A2B")]
		[Address(RVA = "0x192ABC4", Offset = "0x192ABC4", VA = "0x192ABC4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8493B8", Offset = "0x8493B8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000442")]
	[field: Token(Token = "0x400273B")]
	[field: FieldOffset(Offset = "0xA0")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849218", Offset = "0x849218")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x849218", Offset = "0x849218")]
	public Sprite Sprite
	{
		[Token(Token = "0x6002A2C")]
		[Address(RVA = "0x192ABCC", Offset = "0x192ABCC", VA = "0x192ABCC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8493C8", Offset = "0x8493C8")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002A2D")]
		[Address(RVA = "0x192ABD4", Offset = "0x192ABD4", VA = "0x192ABD4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8493D8", Offset = "0x8493D8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000443")]
	[field: Token(Token = "0x400273C")]
	[field: FieldOffset(Offset = "0xA8")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849254", Offset = "0x849254")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x849254", Offset = "0x849254")]
	public Avatar Avatar
	{
		[Token(Token = "0x6002A2E")]
		[Address(RVA = "0x192ABDC", Offset = "0x192ABDC", VA = "0x192ABDC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8493E8", Offset = "0x8493E8")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002A2F")]
		[Address(RVA = "0x192ABE4", Offset = "0x192ABE4", VA = "0x192ABE4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8493F8", Offset = "0x8493F8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000444")]
	[field: Token(Token = "0x400273D")]
	[field: FieldOffset(Offset = "0xB0")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849290", Offset = "0x849290")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x849290", Offset = "0x849290")]
	public TextAsset TextAsset
	{
		[Token(Token = "0x6002A30")]
		[Address(RVA = "0x192ABEC", Offset = "0x192ABEC", VA = "0x192ABEC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849408", Offset = "0x849408")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002A31")]
		[Address(RVA = "0x192ABF4", Offset = "0x192ABF4", VA = "0x192ABF4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849418", Offset = "0x849418")]
		private set
		{
		}
	}

	[Token(Token = "0x17000445")]
	[field: Token(Token = "0x400273E")]
	[field: FieldOffset(Offset = "0xB8")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8492CC", Offset = "0x8492CC")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8492CC", Offset = "0x8492CC")]
	public ScriptableObject ScriptableObject
	{
		[Token(Token = "0x6002A32")]
		[Address(RVA = "0x192ABFC", Offset = "0x192ABFC", VA = "0x192ABFC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849428", Offset = "0x849428")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002A33")]
		[Address(RVA = "0x192AC04", Offset = "0x192AC04", VA = "0x192AC04")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849438", Offset = "0x849438")]
		private set
		{
		}
	}

	[Token(Token = "0x6002A1F")]
	[Address(RVA = "0x192A93C", Offset = "0x192A93C", VA = "0x192A93C")]
	private OrganizedResources()
	{
	}

	[Token(Token = "0x6002A34")]
	[Address(RVA = "0x192AC0C", Offset = "0x192AC0C", VA = "0x192AC0C")]
	private void Initialize(ResourceAccess[] resourceAccess)
	{
	}

	[Token(Token = "0x6002A35")]
	public T GetScriptableObject<T>() where T : ScriptableObject
	{
		return null;
	}

	[Token(Token = "0x6002A36")]
	public T GetComponent<T>() where T : Component
	{
		return null;
	}

	[Token(Token = "0x6002A37")]
	[Address(RVA = "0x192B61C", Offset = "0x192B61C", VA = "0x192B61C")]
	public new static OrganizedResources GetResources(ResourceAccess[] resourceAccesses)
	{
		return null;
	}
}
