using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20000DF")]
public class PickerData : DesignDataHandler
{
	[Serializable]
	[Token(Token = "0x20000E0")]
	public class PickerDictionary : SerializedDictionary.Data<string, PickerDefinition>
	{
		[Serializable]
		[Token(Token = "0x20000E1")]
		public new class Dictionary : Dictionary<PickerDictionary>
		{
			[Token(Token = "0x6000545")]
			[Address(RVA = "0x1872270", Offset = "0x1872270", VA = "0x1872270")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x6000544")]
		[Address(RVA = "0x18723B0", Offset = "0x18723B0", VA = "0x18723B0")]
		public PickerDictionary()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000E2")]
	public struct PickerDefinition
	{
		[Token(Token = "0x4000457")]
		[FieldOffset(Offset = "0x0")]
		public string[] PicksId;
	}

	[Token(Token = "0x4000456")]
	[FieldOffset(Offset = "0x18")]
	[HideInInspector]
	[SerializeField]
	private PickerDictionary.Dictionary _pickerDefinitions;

	[Token(Token = "0x6000542")]
	[Address(RVA = "0x187220C", Offset = "0x187220C", VA = "0x187220C")]
	public PickerData()
	{
	}

	[Token(Token = "0x6000543")]
	[Address(RVA = "0x18722C0", Offset = "0x18722C0", VA = "0x18722C0")]
	public bool TryGetPicker(string pickerId, out PickerDefinition picks)
	{
		return default;
	}
}
