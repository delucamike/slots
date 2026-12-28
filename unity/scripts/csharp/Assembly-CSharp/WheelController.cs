using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000067")]
public class WheelController : MonoBehaviour
{
	[Token(Token = "0x2000068")]
	private enum SpinState
	{
		[Token(Token = "0x40002BA")]
		Idle,
		[Token(Token = "0x40002BB")]
		SpeedUp,
		[Token(Token = "0x40002BC")]
		TopSpeed,
		[Token(Token = "0x40002BD")]
		StopRequested,
		[Token(Token = "0x40002BE")]
		SpeedDown,
		[Token(Token = "0x40002BF")]
		FinalSpeed
	}

	[Token(Token = "0x40002A7")]
	[FieldOffset(Offset = "0x18")]
	public float SpeedMultiplier;

	[Token(Token = "0x40002A8")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private AnimationCurve _initialSpeed;

	[Token(Token = "0x40002A9")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private AnimationCurve _finalSpeed;

	[Token(Token = "0x40002AA")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private float _animStep;

	[Token(Token = "0x40002AB")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private Animator _animator;

	[Token(Token = "0x40002AC")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private string _stopTrigger;

	[Token(Token = "0x40002AD")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private UnityEventString _onResult;

	[Token(Token = "0x40002AE")]
	[FieldOffset(Offset = "0x50")]
	private Transform _transform;

	[Token(Token = "0x40002AF")]
	[FieldOffset(Offset = "0x58")]
	private float _accumulatedTime;

	[Token(Token = "0x40002B0")]
	[FieldOffset(Offset = "0x5C")]
	private float _animTime;

	[Token(Token = "0x40002B1")]
	[FieldOffset(Offset = "0x60")]
	private float _speed;

	[Token(Token = "0x40002B2")]
	[FieldOffset(Offset = "0x64")]
	private float _speedUpEndTime;

	[Token(Token = "0x40002B3")]
	[FieldOffset(Offset = "0x68")]
	private float _speedDownEndTime;

	[Token(Token = "0x40002B4")]
	[FieldOffset(Offset = "0x70")]
	private string _resultTrigger;

	[Token(Token = "0x40002B5")]
	[FieldOffset(Offset = "0x78")]
	private bool _stopRequested;

	[Token(Token = "0x40002B6")]
	[FieldOffset(Offset = "0x7C")]
	private Quaternion _initialRotation;

	[Token(Token = "0x40002B7")]
	[FieldOffset(Offset = "0x8C")]
	private Quaternion _endingRotation;

	[Token(Token = "0x40002B8")]
	[FieldOffset(Offset = "0x9C")]
	private SpinState _spinState;

	[Token(Token = "0x17000045")]
	public bool IsSpinning
	{
		[Token(Token = "0x60003CA")]
		[Address(RVA = "0x9DCD34", Offset = "0x9DCD34", VA = "0x9DCD34")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60003C9")]
	[Address(RVA = "0x9DCD18", Offset = "0x9DCD18", VA = "0x9DCD18")]
	public WheelController()
	{
	}

	[Token(Token = "0x60003CB")]
	[Address(RVA = "0x9DCD44", Offset = "0x9DCD44", VA = "0x9DCD44")]
	public void Awake()
	{
	}

	[Token(Token = "0x60003CC")]
	[Address(RVA = "0x9DCDC8", Offset = "0x9DCDC8", VA = "0x9DCDC8")]
	public void Update()
	{
	}

	[Token(Token = "0x60003CD")]
	[Address(RVA = "0x9DCE40", Offset = "0x9DCE40", VA = "0x9DCE40")]
	private void PerformAnimStep()
	{
	}

	[Token(Token = "0x60003CE")]
	[Address(RVA = "0x9DD3EC", Offset = "0x9DD3EC", VA = "0x9DD3EC")]
	public void StartSpin()
	{
	}

	[Token(Token = "0x60003CF")]
	[Address(RVA = "0x9DD654", Offset = "0x9DD654", VA = "0x9DD654")]
	public void StopSpin(string resultTrigger)
	{
	}

	[Token(Token = "0x60003D0")]
	[Address(RVA = "0x9DD664", Offset = "0x9DD664", VA = "0x9DD664")]
	public void Set(string resultTrigger)
	{
	}

	[Token(Token = "0x60003D1")]
	[Address(RVA = "0x9DD388", Offset = "0x9DD388", VA = "0x9DD388")]
	public void ResetWheel()
	{
	}
}
