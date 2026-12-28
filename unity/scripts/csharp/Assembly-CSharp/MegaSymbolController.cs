using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002D0")]
[Attribute(Name = "RequireComponent", RVA = "0x82EC64", Offset = "0x82EC64")]
public class MegaSymbolController : MonoBehaviour
{
	[Token(Token = "0x20002D1")]
	private class MegaSymbolPool
	{
		[Token(Token = "0x40010D6")]
		[FieldOffset(Offset = "0x10")]
		private Transform _poolParent;

		[Token(Token = "0x40010D7")]
		[FieldOffset(Offset = "0x18")]
		private Dictionary<string, GameObject> _symbolMap;

		[Token(Token = "0x40010D8")]
		[FieldOffset(Offset = "0x20")]
		private Dictionary<string, Stack<GameObject>> _symbolPool;

		[Token(Token = "0x6001176")]
		[Address(RVA = "0x194FBF4", Offset = "0x194FBF4", VA = "0x194FBF4")]
		public MegaSymbolPool()
		{
		}

		[Token(Token = "0x6001177")]
		[Address(RVA = "0x194DB38", Offset = "0x194DB38", VA = "0x194DB38")]
		public void AddMegaSymbolMap(MegaSymbolMap map)
		{
		}

		[Token(Token = "0x6001178")]
		[Address(RVA = "0x194F950", Offset = "0x194F950", VA = "0x194F950")]
		public void PoolSymbol(string symbolName, GameObject symbol)
		{
		}

		[Token(Token = "0x6001179")]
		[Address(RVA = "0x194F464", Offset = "0x194F464", VA = "0x194F464")]
		public GameObject UnpoolSymbol(string symbolName)
		{
			return null;
		}

		[Token(Token = "0x600117A")]
		[Address(RVA = "0x194DFDC", Offset = "0x194DFDC", VA = "0x194DFDC")]
		public void ClearSymbolPools()
		{
		}
	}

	[Token(Token = "0x40010D0")]
	[FieldOffset(Offset = "0x0")]
	private static MegaSymbolPool _sMegaSymbolPool;

	[Token(Token = "0x40010D1")]
	[FieldOffset(Offset = "0x18")]
	public MegaSymbolMap MegaSymbolDefinitions;

	[Token(Token = "0x40010D2")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[ReadOnly]
	private float _cellWidth;

	[Token(Token = "0x40010D3")]
	[FieldOffset(Offset = "0x28")]
	private ReelsController _reelsController;

	[Token(Token = "0x40010D4")]
	[FieldOffset(Offset = "0x30")]
	private List<MegaSymbol> _activeMegaSymbols;

	[Token(Token = "0x40010D5")]
	[FieldOffset(Offset = "0x38")]
	private List<MegaSymbol> _megaSymbolsToDestroy;

	[Token(Token = "0x170001DF")]
	public List<MegaSymbol> ActiveMegaSymbols
	{
		[Token(Token = "0x600116A")]
		[Address(RVA = "0x194D900", Offset = "0x194D900", VA = "0x194D900")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001169")]
	[Address(RVA = "0x194D908", Offset = "0x194D908", VA = "0x194D908")]
	public MegaSymbolController()
	{
	}

	[Token(Token = "0x600116B")]
	[Address(RVA = "0x194D998", Offset = "0x194D998", VA = "0x194D998")]
	private void Awake()
	{
	}

	[Token(Token = "0x600116C")]
	[Address(RVA = "0x194DC94", Offset = "0x194DC94", VA = "0x194DC94")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x600116D")]
	[Address(RVA = "0x194E228", Offset = "0x194E228", VA = "0x194E228")]
	private void Start()
	{
	}

	[Token(Token = "0x600116E")]
	[Address(RVA = "0x194E99C", Offset = "0x194E99C", VA = "0x194E99C")]
	private void OnReelsSpin()
	{
	}

	[Token(Token = "0x600116F")]
	[Address(RVA = "0x194EAA8", Offset = "0x194EAA8", VA = "0x194EAA8")]
	private void OnReelsStop()
	{
	}

	[Token(Token = "0x6001170")]
	[Address(RVA = "0x194EBB0", Offset = "0x194EBB0", VA = "0x194EBB0")]
	private void OnReelsSlam()
	{
	}

	[Token(Token = "0x6001171")]
	[Address(RVA = "0x194ECB8", Offset = "0x194ECB8", VA = "0x194ECB8")]
	private void OnSkip(ClassicReel classicReel)
	{
	}

	[Token(Token = "0x6001172")]
	[Address(RVA = "0x194F428", Offset = "0x194F428", VA = "0x194F428")]
	private bool IsMegaSymbolPart(string id)
	{
		return default;
	}

	[Token(Token = "0x6001173")]
	[Address(RVA = "0x194E6AC", Offset = "0x194E6AC", VA = "0x194E6AC")]
	public void OnSwapIn(CellController cell)
	{
	}

	[Token(Token = "0x6001174")]
	[Address(RVA = "0x194F684", Offset = "0x194F684", VA = "0x194F684")]
	public void OnSwapOut(CellController cell)
	{
	}
}
