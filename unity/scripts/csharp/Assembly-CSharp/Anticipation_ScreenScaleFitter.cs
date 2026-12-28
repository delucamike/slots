using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003BE")]
public class Anticipation_ScreenScaleFitter : MonoBehaviour
{
	[Token(Token = "0x4001641")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private GameObject[] _particles;

	[Token(Token = "0x4001642")]
	[FieldOffset(Offset = "0x20")]
	private float _screenRef;

	[Token(Token = "0x4001643")]
	[FieldOffset(Offset = "0x24")]
	private float _screenResRatio;

	[Token(Token = "0x60017B1")]
	[Address(RVA = "0x18D62D0", Offset = "0x18D62D0", VA = "0x18D62D0")]
	public Anticipation_ScreenScaleFitter()
	{
	}

	[Token(Token = "0x60017B2")]
	[Address(RVA = "0x18D62D8", Offset = "0x18D62D8", VA = "0x18D62D8")]
	private void Start()
	{
	}
}
