using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000339")]
[Attribute(Name = "RequireComponent", RVA = "0x833748", Offset = "0x833748")]
public class WildBurstItem : MonoBehaviour
{
	[Token(Token = "0x400134E")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private GameObject _wildSymbolPrefab;

	[Token(Token = "0x400134F")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Transform _wildSymbolParent;

	[Token(Token = "0x4001350")]
	[FieldOffset(Offset = "0x28")]
	[ReadOnly]
	[SerializeField]
	private string _wildTriggerName;

	[Token(Token = "0x4001351")]
	[FieldOffset(Offset = "0x30")]
	[ReadOnly]
	[SerializeField]
	private string _resetTriggerName;

	[Token(Token = "0x4001352")]
	[FieldOffset(Offset = "0x38")]
	private Symbol _mainSymbol;

	[Token(Token = "0x4001353")]
	[FieldOffset(Offset = "0x40")]
	private Symbol _wildSymbol;

	[Token(Token = "0x4001354")]
	[FieldOffset(Offset = "0x48")]
	private Animator _animator;

	[Token(Token = "0x4001355")]
	[FieldOffset(Offset = "0x50")]
	private bool _hasInstantiatedWildSymbol;

	[Token(Token = "0x4001356")]
	[FieldOffset(Offset = "0x58")]
	private GameObject _wildGo;

	[Token(Token = "0x17000230")]
	private Symbol MainSymbol
	{
		[Token(Token = "0x6001458")]
		[Address(RVA = "0x9E44EC", Offset = "0x9E44EC", VA = "0x9E44EC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000231")]
	private Symbol WildSymbol
	{
		[Token(Token = "0x6001459")]
		[Address(RVA = "0x9E45BC", Offset = "0x9E45BC", VA = "0x9E45BC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001457")]
	[Address(RVA = "0x9E4484", Offset = "0x9E4484", VA = "0x9E4484")]
	public WildBurstItem()
	{
	}

	[Token(Token = "0x600145A")]
	[Address(RVA = "0x9E46B8", Offset = "0x9E46B8", VA = "0x9E46B8")]
	private void Awake()
	{
	}

	[Token(Token = "0x600145B")]
	[Address(RVA = "0x9E3F74", Offset = "0x9E3F74", VA = "0x9E3F74")]
	public GameObject ActivateWildSymbol()
	{
		return null;
	}

	[Token(Token = "0x600145C")]
	[Address(RVA = "0x9E2CA8", Offset = "0x9E2CA8", VA = "0x9E2CA8")]
	public void ResetSymbol()
	{
	}

	[Token(Token = "0x600145D")]
	[Address(RVA = "0x9E4710", Offset = "0x9E4710", VA = "0x9E4710")]
	private void OnParentSymbolHit(string hitTrigger, int hitLayer)
	{
	}
}
