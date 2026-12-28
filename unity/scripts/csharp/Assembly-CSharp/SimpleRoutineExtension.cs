using System.Collections;
using System.Runtime.InteropServices;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20005E3")]
public static class SimpleRoutineExtension
{
	[Token(Token = "0x60021FD")]
	[Address(RVA = "0x1880308", Offset = "0x1880308", VA = "0x1880308")]
	public static SimpleRoutine StartSimpleRoutine(this MonoBehaviour monoBehaviour, IEnumerator ienumerator, [Optional] string name)
	{
		return null;
	}

	[Token(Token = "0x60021FE")]
	[Address(RVA = "0x188039C", Offset = "0x188039C", VA = "0x188039C")]
	public static SimpleRoutine CreateSimpleRoutine(this MonoBehaviour monoBehaviour, IEnumerator ienumerator, [Optional] string name)
	{
		return null;
	}

	[Token(Token = "0x60021FF")]
	[Address(RVA = "0x1880418", Offset = "0x1880418", VA = "0x1880418")]
	public static void CancelAllSimpleRoutines(this MonoBehaviour monoBehaviour)
	{
	}
}
