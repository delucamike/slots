using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace _DDI.Animation;

[Token(Token = "0x200003F")]
public class UICounter : MonoBehaviour
{
	[Token(Token = "0x4000108")]
	[FieldOffset(Offset = "0x18")]
	public bool Counting;

	[Token(Token = "0x4000109")]
	[FieldOffset(Offset = "0x20")]
	public Text Field;

	[Token(Token = "0x400010A")]
	[FieldOffset(Offset = "0x28")]
	public long FirstValue;

	[Token(Token = "0x400010C")]
	[FieldOffset(Offset = "0x38")]
	public long LastValue;

	[Token(Token = "0x400010D")]
	[FieldOffset(Offset = "0x40")]
	public float Duration;

	[Token(Token = "0x400010E")]
	[FieldOffset(Offset = "0x48")]
	public AnimationCurve Easing;

	[Token(Token = "0x400010F")]
	[FieldOffset(Offset = "0x50")]
	public Animator AnimController;

	[Token(Token = "0x4000110")]
	[FieldOffset(Offset = "0x58")]
	public ParticleSystem ControlParticles;

	[Token(Token = "0x4000111")]
	[FieldOffset(Offset = "0x60")]
	public AnimationCurve ParticleRateCurve;

	[Token(Token = "0x4000112")]
	[FieldOffset(Offset = "0x68")]
	public float MaxParticleRate;

	[Token(Token = "0x4000113")]
	[FieldOffset(Offset = "0x6C")]
	public float InvokeOffset;

	[Token(Token = "0x4000114")]
	[FieldOffset(Offset = "0x70")]
	public UnityEvent OnDone;

	[Token(Token = "0x4000115")]
	[FieldOffset(Offset = "0x78")]
	protected float _time;

	[Token(Token = "0x4000116")]
	[FieldOffset(Offset = "0x7C")]
	protected bool _invoked;

	[Token(Token = "0x4000117")]
	private const string _kCountingParamName = "Counting";

	[Token(Token = "0x4000118")]
	[FieldOffset(Offset = "0x80")]
	private long _valueToAdd;

	[Token(Token = "0x1700001F")]
	[field: Token(Token = "0x400010B")]
	[field: FieldOffset(Offset = "0x30")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x81917C", Offset = "0x81917C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x81917C", Offset = "0x81917C")]
	public long CurrentValue
	{
		[Token(Token = "0x6000127")]
		[Address(RVA = "0x1975928", Offset = "0x1975928", VA = "0x1975928")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8191B8", Offset = "0x8191B8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000128")]
		[Address(RVA = "0x1975930", Offset = "0x1975930", VA = "0x1975930")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8191C8", Offset = "0x8191C8")]
		private set
		{
		}
	}

	[Token(Token = "0x6000126")]
	[Address(RVA = "0x19758A4", Offset = "0x19758A4", VA = "0x19758A4")]
	public UICounter()
	{
	}

	[Token(Token = "0x6000129")]
	[Address(RVA = "0x1975938", Offset = "0x1975938", VA = "0x1975938")]
	private void Start()
	{
	}

	[Token(Token = "0x600012A")]
	[Address(RVA = "0x19759CC", Offset = "0x19759CC", VA = "0x19759CC")]
	private void Update()
	{
	}

	[Token(Token = "0x600012B")]
	[Address(RVA = "0x1975C10", Offset = "0x1975C10", VA = "0x1975C10")]
	public void StartCount()
	{
	}

	[Token(Token = "0x600012C")]
	[Address(RVA = "0x1975CE8", Offset = "0x1975CE8", VA = "0x1975CE8")]
	public void EndCount()
	{
	}

	[Token(Token = "0x600012D")]
	[Address(RVA = "0x1975D80", Offset = "0x1975D80", VA = "0x1975D80")]
	public void StartCount(long start, long end)
	{
	}
}
