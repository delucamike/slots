using Il2CppDummyDll;
using UnityEngine;

namespace Bhvr.ResourceManager;

[Token(Token = "0x2000777")]
[Attribute(Name = "CreateAssetMenuAttribute", RVA = "0x849648", Offset = "0x849648")]
public class SceneAssetReference : ScriptableObject
{
	[Token(Token = "0x4002753")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _sceneName;

	[Token(Token = "0x1700044B")]
	public string SceneName
	{
		[Token(Token = "0x6002A6A")]
		[Address(RVA = "0x195A144", Offset = "0x195A144", VA = "0x195A144")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002A69")]
	[Address(RVA = "0x195A13C", Offset = "0x195A13C", VA = "0x195A13C")]
	public SceneAssetReference()
	{
	}
}
