using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Bhvr.ResourceManager;

[Token(Token = "0x20004DA")]
[AttributeAttribute(Name = "CreateAssetMenuAttribute", RVA = "0x84191C", Offset = "0x84191C")]
public class ImageWorldNavigationReference : ScriptableObject
{
	[Serializable]
	[Token(Token = "0x20004DB")]
	public class SceneData
	{
		[Token(Token = "0x4001D9F")]
		[FieldOffset(Offset = "0x10")]
		public string id;

		[Token(Token = "0x4001DA0")]
		[FieldOffset(Offset = "0x18")]
		public Sprite sprite;

		[Token(Token = "0x6001E56")]
		[Address(RVA = "0x1929E60", Offset = "0x1929E60", VA = "0x1929E60")]
		public SceneData()
		{
		}
	}

	[Token(Token = "0x4001D9D")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private List<SceneData> _worldDataList;

	[Token(Token = "0x4001D9E")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private List<SceneData> _slotDataList;

	[Token(Token = "0x170002B7")]
	public List<SceneData> WorldDataList
	{
		[Token(Token = "0x6001E52")]
		[Address(RVA = "0x1929B80", Offset = "0x1929B80", VA = "0x1929B80")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170002B8")]
	public List<SceneData> SlotDataList
	{
		[Token(Token = "0x6001E53")]
		[Address(RVA = "0x1929B88", Offset = "0x1929B88", VA = "0x1929B88")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001E51")]
	[Address(RVA = "0x1929B78", Offset = "0x1929B78", VA = "0x1929B78")]
	public ImageWorldNavigationReference()
	{
	}

	[Token(Token = "0x6001E54")]
	[Address(RVA = "0x1929B90", Offset = "0x1929B90", VA = "0x1929B90")]
	public SceneData GetWorldDataById(string id)
	{
		return null;
	}

	[Token(Token = "0x6001E55")]
	[Address(RVA = "0x1929CF8", Offset = "0x1929CF8", VA = "0x1929CF8")]
	public SceneData GetSlotDataById(string id)
	{
		return null;
	}
}
