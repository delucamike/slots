using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200054C")]
public class SplashLoadProgression : MonoBehaviour
{
	[Token(Token = "0x4001EF6")]
	[FieldOffset(Offset = "0x18")]
	public Text ProgressText;

	[Token(Token = "0x4001EF7")]
	[FieldOffset(Offset = "0x20")]
	private float _startupTime;

	[Token(Token = "0x4001EF8")]
	private const float _estimatedLoadTime = 45f;

	[Token(Token = "0x4001EF9")]
	private const float _maxProgressForTime = 24f;

	[Token(Token = "0x4001EFA")]
	[FieldOffset(Offset = "0x24")]
	private int _progress;

	[Token(Token = "0x6002003")]
	[Address(RVA = "0xA98A2C", Offset = "0xA98A2C", VA = "0xA98A2C")]
	public SplashLoadProgression()
	{
	}

	[Token(Token = "0x6002004")]
	[Address(RVA = "0xA98A34", Offset = "0xA98A34", VA = "0xA98A34")]
	private void Awake()
	{
	}

	[Token(Token = "0x6002005")]
	[Address(RVA = "0xA98A68", Offset = "0xA98A68", VA = "0xA98A68")]
	private void Refresh()
	{
	}

	[Token(Token = "0x6002006")]
	[Address(RVA = "0xA98B38", Offset = "0xA98B38", VA = "0xA98B38")]
	private void UpdateTimeProgress()
	{
	}
}
