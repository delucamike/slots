using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004BC")]
public class TallSymbolOnReelController : MonoBehaviour
{
	[Token(Token = "0x2000D8E")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x840BE0", Offset = "0x840BE0")]
	private sealed class _003CInstantiateTallSymbolOnReel_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40043EE")]
		[FieldOffset(Offset = "0x10")]
		internal int reelIdx;

		[Token(Token = "0x40043EF")]
		[FieldOffset(Offset = "0x18")]
		internal GameObject _003CtallSymbolInstance_003E__0;

		[Token(Token = "0x40043F0")]
		[FieldOffset(Offset = "0x20")]
		internal Animator _003Canimator_003E__0;

		[Token(Token = "0x40043F1")]
		[FieldOffset(Offset = "0x28")]
		internal TallSymbolOnReelController _0024this;

		[Token(Token = "0x40043F2")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x40043F3")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x40043F4")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000D19")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005800")]
			[Address(RVA = "0xA55658", Offset = "0xA55658", VA = "0xA55658", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D1A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005801")]
			[Address(RVA = "0xA55660", Offset = "0xA55660", VA = "0xA55660", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60057FE")]
		[Address(RVA = "0xA54A84", Offset = "0xA54A84", VA = "0xA54A84")]
		[DebuggerHidden]
		public _003CInstantiateTallSymbolOnReel_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60057FF")]
		[Address(RVA = "0xA55344", Offset = "0xA55344", VA = "0xA55344", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005802")]
		[Address(RVA = "0xA55668", Offset = "0xA55668", VA = "0xA55668", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005803")]
		[Address(RVA = "0xA5567C", Offset = "0xA5567C", VA = "0xA5567C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000D8F")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x840C40", Offset = "0x840C40")]
	private sealed class _003CDestroyTallSymbol_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40043F5")]
		[FieldOffset(Offset = "0x10")]
		internal GameObject tallSymbol;

		[Token(Token = "0x40043F6")]
		[FieldOffset(Offset = "0x18")]
		internal Animator _003Canimator_003E__0;

		[Token(Token = "0x40043F7")]
		[FieldOffset(Offset = "0x20")]
		internal TallSymbolOnReelController _0024this;

		[Token(Token = "0x40043F8")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x40043F9")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x40043FA")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000D1B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005806")]
			[Address(RVA = "0xA552BC", Offset = "0xA552BC", VA = "0xA552BC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D1C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005807")]
			[Address(RVA = "0xA552C4", Offset = "0xA552C4", VA = "0xA552C4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005804")]
		[Address(RVA = "0xA55110", Offset = "0xA55110", VA = "0xA55110")]
		[DebuggerHidden]
		public _003CDestroyTallSymbol_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005805")]
		[Address(RVA = "0xA55118", Offset = "0xA55118", VA = "0xA55118", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005808")]
		[Address(RVA = "0xA552CC", Offset = "0xA552CC", VA = "0xA552CC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005809")]
		[Address(RVA = "0xA552E0", Offset = "0xA552E0", VA = "0xA552E0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001D03")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private GameObject _tallSymbolPrefab;

	[Token(Token = "0x4001D04")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Transform[] _tallSymbolReelsParent;

	[Token(Token = "0x4001D05")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Vector3 _offsetWithParentAnchor;

	[Token(Token = "0x4001D06")]
	[FieldOffset(Offset = "0x34")]
	[SerializeField]
	private float _delayBeforeSpawn;

	[Token(Token = "0x4001D07")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private bool _inFreeSpins;

	[Token(Token = "0x4001D08")]
	[FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "SpaceAttribute", RVA = "0x840B20", Offset = "0x840B20")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x840B20", Offset = "0x840B20")]
	[SerializeField]
	private string _inTrigger;

	[Token(Token = "0x4001D09")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private string _outTrigger;

	[Token(Token = "0x4001D0A")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private string _idleTrigger;

	[Token(Token = "0x4001D0B")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private string _freeSpinsBool;

	[Token(Token = "0x4001D0C")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private string _endState;

	[Token(Token = "0x4001D0D")]
	[FieldOffset(Offset = "0x68")]
	private Dictionary<int, GameObject> _tallSymbols;

	[Token(Token = "0x4001D0E")]
	[FieldOffset(Offset = "0x70")]
	private List<GameObject> _tallSymbolsPool;

	[Token(Token = "0x6001DA9")]
	[Address(RVA = "0xA54798", Offset = "0xA54798", VA = "0xA54798")]
	public TallSymbolOnReelController()
	{
	}

	[Token(Token = "0x6001DAA")]
	[Address(RVA = "0xA54888", Offset = "0xA54888", VA = "0xA54888")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001DAB")]
	[Address(RVA = "0xA549F8", Offset = "0xA549F8", VA = "0xA549F8")]
	[DebuggerHidden]
	public IEnumerator InstantiateTallSymbolOnReel(int reelIdx)
	{
		return null;
	}

	[Token(Token = "0x6001DAC")]
	[Address(RVA = "0xA54A8C", Offset = "0xA54A8C", VA = "0xA54A8C")]
	private GameObject UnpoolTallSymbol(Transform parent)
	{
		return null;
	}

	[Token(Token = "0x6001DAD")]
	[Address(RVA = "0xA54C2C", Offset = "0xA54C2C", VA = "0xA54C2C")]
	private void PoolTallSymbol(GameObject tallSymbol)
	{
	}

	[Token(Token = "0x6001DAE")]
	[Address(RVA = "0xA54CB0", Offset = "0xA54CB0", VA = "0xA54CB0")]
	public void ShowExistingTallSymbol(int reelIdx)
	{
	}

	[Token(Token = "0x6001DAF")]
	[Address(RVA = "0xA54DF4", Offset = "0xA54DF4", VA = "0xA54DF4")]
	public void DestroyTallSymbolOnReel(int reelIdx)
	{
	}

	[Token(Token = "0x6001DB0")]
	[Address(RVA = "0xA54F90", Offset = "0xA54F90", VA = "0xA54F90")]
	public void DestroyAllTallSymbols()
	{
	}

	[Token(Token = "0x6001DB1")]
	[Address(RVA = "0xA54F04", Offset = "0xA54F04", VA = "0xA54F04")]
	[DebuggerHidden]
	private IEnumerator DestroyTallSymbol(GameObject tallSymbol)
	{
		return null;
	}
}
