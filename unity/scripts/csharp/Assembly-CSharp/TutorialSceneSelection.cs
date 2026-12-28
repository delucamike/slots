using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20004C5")]
[AttributeAttribute(Name = "CreateAssetMenuAttribute", RVA = "0x840F24", Offset = "0x840F24")]
public class TutorialSceneSelection : ScriptableObject
{
	[Serializable]
	[Token(Token = "0x20004C6")]
	private struct SceneTutorial
	{
		[Token(Token = "0x4001D2E")]
		[FieldOffset(Offset = "0x0")]
		public string nameScene;

		[Token(Token = "0x4001D2F")]
		[FieldOffset(Offset = "0x8")]
		public float probability;

		[Token(Token = "0x4001D30")]
		[FieldOffset(Offset = "0x10")]
		public string key;
	}

	[Token(Token = "0x4001D2D")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private List<SceneTutorial> _sceneTutorial;

	[Token(Token = "0x6001DD0")]
	[Address(RVA = "0x8D8FF0", Offset = "0x8D8FF0", VA = "0x8D8FF0")]
	public TutorialSceneSelection()
	{
	}

	[Token(Token = "0x6001DD1")]
	[Address(RVA = "0x8D8FF8", Offset = "0x8D8FF8", VA = "0x8D8FF8")]
	public string GetNameSceneByKey(string key)
	{
		return null;
	}

	[Token(Token = "0x6001DD2")]
	[Address(RVA = "0x8D9140", Offset = "0x8D9140", VA = "0x8D9140")]
	public string GetKeyByNameScene(string name)
	{
		return null;
	}

	[Token(Token = "0x6001DD3")]
	[Address(RVA = "0x8D9288", Offset = "0x8D9288", VA = "0x8D9288")]
	public string SelectScene()
	{
		return null;
	}
}
