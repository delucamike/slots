using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000313")]
public class Symbol : MonoBehaviour
{
	[Token(Token = "0x4001202")]
	[FieldOffset(Offset = "0x18")]
	public Action<string, int> OnHit;

	[Token(Token = "0x4001203")]
	[FieldOffset(Offset = "0x20")]
	public Action OnRevert;

	[Token(Token = "0x4001204")]
	[FieldOffset(Offset = "0x28")]
	private bool _isInitialized;

	[Token(Token = "0x4001205")]
	[FieldOffset(Offset = "0x30")]
	private Animator[] _animators;

	[Token(Token = "0x4001206")]
	[FieldOffset(Offset = "0x38")]
	private Renderer[] _renderers;

	[Token(Token = "0x4001207")]
	[FieldOffset(Offset = "0x40")]
	private ExposedRenderOrder[] _exposedRenderOrders;

	[Token(Token = "0x4001208")]
	[FieldOffset(Offset = "0x48")]
	private List<int> _previousLayers;

	[Token(Token = "0x4001209")]
	[FieldOffset(Offset = "0x50")]
	private List<int> _previousExposedLayers;

	[Token(Token = "0x400120A")]
	[FieldOffset(Offset = "0x58")]
	private SortingGroup _sortingGroup;

	[Token(Token = "0x400120B")]
	[FieldOffset(Offset = "0x60")]
	private int _previousGroupLayer;

	[Token(Token = "0x6001304")]
	[Address(RVA = "0xA470C8", Offset = "0xA470C8", VA = "0xA470C8")]
	public Symbol()
	{
	}

	[Token(Token = "0x6001305")]
	[Address(RVA = "0xA47158", Offset = "0xA47158", VA = "0xA47158", Slot = "4")]
	protected virtual void Awake()
	{
	}

	[Token(Token = "0x6001306")]
	[Address(RVA = "0xA47374", Offset = "0xA47374", VA = "0xA47374", Slot = "5")]
	protected virtual void OnDestroy()
	{
	}

	[Token(Token = "0x6001307")]
	[Address(RVA = "0xA473F8", Offset = "0xA473F8", VA = "0xA473F8")]
	public void SetTrigger(string trigger)
	{
	}

	[Token(Token = "0x6001308")]
	[Address(RVA = "0xA47508", Offset = "0xA47508", VA = "0xA47508")]
	public void Hit(string hitTrigger, int hitLayer)
	{
	}

	[Token(Token = "0x6001309")]
	[Address(RVA = "0xA476B8", Offset = "0xA476B8", VA = "0xA476B8")]
	public void Revert()
	{
	}

	[Token(Token = "0x600130A")]
	[Address(RVA = "0xA47168", Offset = "0xA47168", VA = "0xA47168")]
	private void Initialize()
	{
	}
}
