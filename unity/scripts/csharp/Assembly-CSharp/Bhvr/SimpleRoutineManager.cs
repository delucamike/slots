using Il2CppDummyDll;
using UnityEngine;

namespace Bhvr;

[Token(Token = "0x20005E4")]
public class SimpleRoutineManager : MonoBehaviour
{
	[Token(Token = "0x40021FE")]
	[FieldOffset(Offset = "0x0")]
	private static SimpleRoutineManager _sInstance;

	[Token(Token = "0x40021FF")]
	[FieldOffset(Offset = "0x18")]
	public Callback OnUpdateCallback;

	[Token(Token = "0x170002FE")]
	public static SimpleRoutineManager Instance
	{
		[Token(Token = "0x6002201")]
		[Address(RVA = "0x195E494", Offset = "0x195E494", VA = "0x195E494")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002200")]
	[Address(RVA = "0x195F66C", Offset = "0x195F66C", VA = "0x195F66C")]
	public SimpleRoutineManager()
	{
	}

	[Token(Token = "0x6002202")]
	[Address(RVA = "0x195F674", Offset = "0x195F674", VA = "0x195F674")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6002203")]
	[Address(RVA = "0x195F680", Offset = "0x195F680", VA = "0x195F680")]
	private void Update()
	{
	}

	[Token(Token = "0x6002204")]
	[Address(RVA = "0x195F694", Offset = "0x195F694", VA = "0x195F694")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x6002205")]
	[Address(RVA = "0x195F6A8", Offset = "0x195F6A8", VA = "0x195F6A8")]
	private void FixedUpdate()
	{
	}
}
