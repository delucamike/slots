using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200004B")]
public class AudioSequencePlayer : MonoBehaviour
{
	[Token(Token = "0x400013B")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _soundName;

	[Token(Token = "0x400013C")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private float[] _timePlay;

	[Token(Token = "0x400013D")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private float _sequenceDuration;

	[Token(Token = "0x400013E")]
	[FieldOffset(Offset = "0x2C")]
	private uint _idx;

	[Token(Token = "0x400013F")]
	[FieldOffset(Offset = "0x30")]
	private float _timer;

	[Token(Token = "0x4000140")]
	[FieldOffset(Offset = "0x34")]
	private bool _sequenceFinished;

	[Token(Token = "0x6000153")]
	[Address(RVA = "0x18DE55C", Offset = "0x18DE55C", VA = "0x18DE55C")]
	public AudioSequencePlayer()
	{
	}

	[Token(Token = "0x6000154")]
	[Address(RVA = "0x18DE564", Offset = "0x18DE564", VA = "0x18DE564")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000155")]
	[Address(RVA = "0x18DE570", Offset = "0x18DE570", VA = "0x18DE570")]
	private void Update()
	{
	}
}
