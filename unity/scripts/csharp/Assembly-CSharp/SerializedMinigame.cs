using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001F8")]
public class SerializedMinigame : SerializedParent<SerializedMinigame>
{
	[Token(Token = "0x4000AA9")]
	[FieldOffset(Offset = "0x28")]
	[Attribute(Name = "SerializedAsAttribute", RVA = "0x823A0C", Offset = "0x823A0C")]
	[SerializeField]
	private Dictionary<string, string> _minigameSaves;

	[Token(Token = "0x6000B66")]
	[Address(RVA = "0x972898", Offset = "0x972898", VA = "0x972898")]
	public SerializedMinigame()
	{
	}

	[Token(Token = "0x6000B67")]
	[Address(RVA = "0x972914", Offset = "0x972914", VA = "0x972914", Slot = "9")]
	protected override void CreateDefault()
	{
	}

	[Token(Token = "0x6000B68")]
	[Address(RVA = "0x972970", Offset = "0x972970", VA = "0x972970")]
	public bool TryGetMinigameSave(string minigameName, out string savedJson)
	{
		return default;
	}

	[Token(Token = "0x6000B69")]
	[Address(RVA = "0x972A00", Offset = "0x972A00", VA = "0x972A00")]
	public void SetMinigameSave(string minigameName, string jsonToSave)
	{
	}
}
