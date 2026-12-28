using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000355")]
public class EventTimerUpdate : MonoBehaviour
{
	[Token(Token = "0x400144A")]
	[FieldOffset(Offset = "0x18")]
	public Text TimerLabel;

	[Token(Token = "0x400144B")]
	[FieldOffset(Offset = "0x20")]
	public DateTime EndTimeStamp;

	[Token(Token = "0x400144C")]
	[FieldOffset(Offset = "0x30")]
	public float DelayBetweenUpdate;

	[Token(Token = "0x400144D")]
	[FieldOffset(Offset = "0x34")]
	public Color AlertColor;

	[Token(Token = "0x400144E")]
	[FieldOffset(Offset = "0x44")]
	public int AlertBlinkDurationInSeconds;

	[Token(Token = "0x400144F")]
	private const int _kNumberOfTimesBlinkingPerSecond = 2;

	[Token(Token = "0x4001450")]
	[FieldOffset(Offset = "0x48")]
	private Color _regularColor;

	[Token(Token = "0x4001451")]
	[FieldOffset(Offset = "0x58")]
	private float _originalDelayBetweenUpdates;

	[Token(Token = "0x4001452")]
	[FieldOffset(Offset = "0x60")]
	private TimeSpan _cachedDuration;

	[Token(Token = "0x4001453")]
	[FieldOffset(Offset = "0x68")]
	private float _elapsedTime;

	[Token(Token = "0x4001454")]
	[FieldOffset(Offset = "0x6C")]
	private bool _firstTime;

	[Token(Token = "0x4001455")]
	[FieldOffset(Offset = "0x70")]
	private DateTime _currentTime;

	[Token(Token = "0x600153E")]
	[Address(RVA = "0x9F7338", Offset = "0x9F7338", VA = "0x9F7338")]
	public EventTimerUpdate()
	{
	}

	[Token(Token = "0x600153F")]
	[Address(RVA = "0x9F7348", Offset = "0x9F7348", VA = "0x9F7348")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001540")]
	[Address(RVA = "0x9F7418", Offset = "0x9F7418", VA = "0x9F7418")]
	private void Update()
	{
	}

	[Token(Token = "0x6001541")]
	[Address(RVA = "0x9F7784", Offset = "0x9F7784", VA = "0x9F7784")]
	public void SetRegularColor()
	{
	}
}
