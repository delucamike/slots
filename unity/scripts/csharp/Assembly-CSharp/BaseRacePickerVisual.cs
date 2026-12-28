using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002AC")]
public abstract class BaseRacePickerVisual : MonoBehaviour
{
	[Token(Token = "0x60010B0")]
	[Address(RVA = "0x1911FB0", Offset = "0x1911FB0", VA = "0x1911FB0")]
	protected BaseRacePickerVisual()
	{
	}

	[Token(Token = "0x60010B1")]
	public abstract IEnumerator AnimateRace(List<long> results);

	[Token(Token = "0x60010B2")]
	public abstract void ResetVisuals();
}
