using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002D2")]
public class NudgeInverter : MonoBehaviour
{
	[Token(Token = "0x40010D9")]
	[FieldOffset(Offset = "0x18")]
	private float _originalRotationZ;

	[Token(Token = "0x40010DA")]
	[FieldOffset(Offset = "0x20")]
	private Transform _transform;

	[Token(Token = "0x600117B")]
	[Address(RVA = "0x185A790", Offset = "0x185A790", VA = "0x185A790")]
	public NudgeInverter()
	{
	}

	[Token(Token = "0x600117C")]
	[Address(RVA = "0x185A798", Offset = "0x185A798", VA = "0x185A798")]
	private void Awake()
	{
	}

	[Token(Token = "0x600117D")]
	[Address(RVA = "0x185A82C", Offset = "0x185A82C", VA = "0x185A82C")]
	public void OnNudge(int amount)
	{
	}
}
