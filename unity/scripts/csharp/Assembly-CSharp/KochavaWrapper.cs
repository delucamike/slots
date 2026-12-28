using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001B4")]
public class KochavaWrapper : MonoBehaviour
{
	[Token(Token = "0x4000852")]
	public const string kProfile = "kou__profile";

	[Token(Token = "0x4000853")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private GameObject _kochavaDevPrefab;

	[Token(Token = "0x4000854")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private GameObject _kochavaLivePrefab;

	[Token(Token = "0x4000855")]
	[FieldOffset(Offset = "0x28")]
	private bool _instantiated;

	[Token(Token = "0x170000EA")]
	[field: Token(Token = "0x4000851")]
	[field: FieldOffset(Offset = "0x0")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x8218B0", Offset = "0x8218B0")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8218B0", Offset = "0x8218B0")]
	public static KochavaWrapper Instance
	{
		[Token(Token = "0x60009BB")]
		[Address(RVA = "0x90C688", Offset = "0x90C688", VA = "0x90C688")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x821948", Offset = "0x821948")]
		get
		{
			return null;
		}
		[Token(Token = "0x60009BC")]
		[Address(RVA = "0x90D42C", Offset = "0x90D42C", VA = "0x90D42C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x821958", Offset = "0x821958")]
		private set
		{
		}
	}

	[Token(Token = "0x170000EB")]
	[field: Token(Token = "0x4000856")]
	[field: FieldOffset(Offset = "0x29")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x82190C", Offset = "0x82190C")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x82190C", Offset = "0x82190C")]
	public bool IsInitialized
	{
		[Token(Token = "0x60009BD")]
		[Address(RVA = "0x90D480", Offset = "0x90D480", VA = "0x90D480")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x821968", Offset = "0x821968")]
		get
		{
			return default;
		}
		[Token(Token = "0x60009BE")]
		[Address(RVA = "0x90D488", Offset = "0x90D488", VA = "0x90D488")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x821978", Offset = "0x821978")]
		private set
		{
		}
	}

	[Token(Token = "0x170000EC")]
	private GameObject KochavaPrefab
	{
		[Token(Token = "0x60009BF")]
		[Address(RVA = "0x90D494", Offset = "0x90D494", VA = "0x90D494")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60009BA")]
	[Address(RVA = "0x90D424", Offset = "0x90D424", VA = "0x90D424")]
	public KochavaWrapper()
	{
	}

	[Token(Token = "0x60009C0")]
	[Address(RVA = "0x90D49C", Offset = "0x90D49C", VA = "0x90D49C")]
	protected void Start()
	{
	}

	[Token(Token = "0x60009C1")]
	[Address(RVA = "0x90D6B0", Offset = "0x90D6B0", VA = "0x90D6B0")]
	protected void OnDestroy()
	{
	}
}
