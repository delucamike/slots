using Il2CppDummyDll;
using UnityEngine;

namespace Bhvr;

[Token(Token = "0x20005E1")]
public class RoutineRunnerSingleton : MonoBehaviour
{
	[Token(Token = "0x40021F7")]
	[FieldOffset(Offset = "0x0")]
	private static RoutineRunnerSingleton _sInstance;

	[Token(Token = "0x170002FD")]
	public static RoutineRunnerSingleton Instance
	{
		[Token(Token = "0x60021EC")]
		[Address(RVA = "0x195D36C", Offset = "0x195D36C", VA = "0x195D36C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60021EB")]
	[Address(RVA = "0x195E240", Offset = "0x195E240", VA = "0x195E240")]
	public RoutineRunnerSingleton()
	{
	}
}
