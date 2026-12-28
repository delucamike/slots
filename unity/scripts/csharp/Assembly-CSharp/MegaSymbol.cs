using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000266")]
public class MegaSymbol : Symbol
{
	[Serializable]
	[Token(Token = "0x2000267")]
	public class MegaSymbolPart
	{
		[Token(Token = "0x4000DAD")]
		[FieldOffset(Offset = "0x10")]
		public CellController Cell;

		[Token(Token = "0x4000DAE")]
		[FieldOffset(Offset = "0x18")]
		public MegaSymbolPatternPart PatternPart;

		[Token(Token = "0x6000F11")]
		[Address(RVA = "0x194BEFC", Offset = "0x194BEFC", VA = "0x194BEFC")]
		public MegaSymbolPart()
		{
		}
	}

	[Token(Token = "0x2000B8C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x829D38", Offset = "0x829D38")]
	private sealed class _003CSubdivide_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400395C")]
		[FieldOffset(Offset = "0x10")]
		internal List<MegaSymbolPart>.Enumerator _0024locvar0;

		[Token(Token = "0x400395D")]
		[FieldOffset(Offset = "0x28")]
		internal MegaSymbol _0024this;

		[Token(Token = "0x400395E")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x400395F")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4003960")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000A61")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004E43")]
			[Address(RVA = "0x194D368", Offset = "0x194D368", VA = "0x194D368", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000A62")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004E44")]
			[Address(RVA = "0x194D370", Offset = "0x194D370", VA = "0x194D370", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004E41")]
		[Address(RVA = "0x194CF10", Offset = "0x194CF10", VA = "0x194CF10")]
		[DebuggerHidden]
		public _003CSubdivide_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004E42")]
		[Address(RVA = "0x194CFFC", Offset = "0x194CFFC", VA = "0x194CFFC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004E45")]
		[Address(RVA = "0x194D378", Offset = "0x194D378", VA = "0x194D378", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004E46")]
		[Address(RVA = "0x194D38C", Offset = "0x194D38C", VA = "0x194D38C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000DA0")]
	[FieldOffset(Offset = "0x68")]
	public string TransformTrigger;

	[Token(Token = "0x4000DA1")]
	[FieldOffset(Offset = "0x70")]
	public string EndTransformState;

	[Token(Token = "0x4000DA2")]
	[FieldOffset(Offset = "0x78")]
	public string IntroTrigger;

	[Token(Token = "0x4000DA3")]
	[FieldOffset(Offset = "0x80")]
	public float CellWidth;

	[Token(Token = "0x4000DA4")]
	[FieldOffset(Offset = "0x88")]
	[ReadOnly]
	[SerializeField]
	private List<MegaSymbolPart> _containedParts;

	[Token(Token = "0x4000DA5")]
	[FieldOffset(Offset = "0x90")]
	[ReadOnly]
	[SerializeField]
	private List<MegaSymbolPatternPart> _missingParts;

	[Token(Token = "0x4000DA6")]
	[FieldOffset(Offset = "0x98")]
	private Vector2 _size;

	[Token(Token = "0x4000DA7")]
	[FieldOffset(Offset = "0xA0")]
	private string _id;

	[Token(Token = "0x4000DA8")]
	[FieldOffset(Offset = "0xA8")]
	private bool _isDivided;

	[Token(Token = "0x4000DA9")]
	[FieldOffset(Offset = "0xB0")]
	private ReelsController _reelsController;

	[Token(Token = "0x4000DAA")]
	[FieldOffset(Offset = "0xB8")]
	private int _hitCount;

	[Token(Token = "0x4000DAB")]
	[FieldOffset(Offset = "0xC0")]
	public Action OnInitlize;

	[Token(Token = "0x4000DAC")]
	[FieldOffset(Offset = "0xC8")]
	public bool AcceptsAllSymbols;

	[Token(Token = "0x170001A1")]
	public string Id
	{
		[Token(Token = "0x6000F04")]
		[Address(RVA = "0x194BA98", Offset = "0x194BA98", VA = "0x194BA98")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170001A2")]
	public int PartCount
	{
		[Token(Token = "0x6000F09")]
		[Address(RVA = "0x194C228", Offset = "0x194C228", VA = "0x194C228")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000F03")]
	[Address(RVA = "0x194BA18", Offset = "0x194BA18", VA = "0x194BA18")]
	public MegaSymbol()
	{
	}

	[Token(Token = "0x6000F05")]
	[Address(RVA = "0x194BAA0", Offset = "0x194BAA0", VA = "0x194BAA0")]
	public void Initialize(string id, CellController anchorCell, MegaSymbolPattern pattern, ReelsController reelsController)
	{
	}

	[Token(Token = "0x6000F06")]
	[Address(RVA = "0x194C114", Offset = "0x194C114", VA = "0x194C114", Slot = "5")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6000F07")]
	[Address(RVA = "0x194C13C", Offset = "0x194C13C", VA = "0x194C13C")]
	public void Clear()
	{
	}

	[Token(Token = "0x6000F08")]
	[Address(RVA = "0x194C1BC", Offset = "0x194C1BC", VA = "0x194C1BC")]
	public MegaSymbolPart GetPart(int index)
	{
		return null;
	}

	[Token(Token = "0x6000F0A")]
	[Address(RVA = "0x194C284", Offset = "0x194C284", VA = "0x194C284")]
	public bool TryAdd(CellController cell)
	{
		return default;
	}

	[Token(Token = "0x6000F0B")]
	[Address(RVA = "0x194CAC4", Offset = "0x194CAC4", VA = "0x194CAC4")]
	public bool TryRemove(CellController cell)
	{
		return default;
	}

	[Token(Token = "0x6000F0C")]
	[Address(RVA = "0x194CDC4", Offset = "0x194CDC4", VA = "0x194CDC4")]
	public bool ContainsCell(CellController cell)
	{
		return default;
	}

	[Token(Token = "0x6000F0D")]
	[Address(RVA = "0x194CEA4", Offset = "0x194CEA4", VA = "0x194CEA4")]
	[DebuggerHidden]
	public IEnumerator Subdivide()
	{
		return null;
	}

	[Token(Token = "0x6000F0E")]
	[Address(RVA = "0x194CF18", Offset = "0x194CF18", VA = "0x194CF18")]
	private void OnPartHit(string hitTrigger, int hitLayer)
	{
	}

	[Token(Token = "0x6000F0F")]
	[Address(RVA = "0x194CF54", Offset = "0x194CF54", VA = "0x194CF54")]
	private void OnPartReverted()
	{
	}

	[Token(Token = "0x6000F10")]
	[Address(RVA = "0x194BF04", Offset = "0x194BF04", VA = "0x194BF04")]
	private void Center()
	{
	}
}
