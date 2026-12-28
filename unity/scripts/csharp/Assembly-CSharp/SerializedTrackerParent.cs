using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003AD")]
internal abstract class SerializedTrackerParent<T> : SerializedParent<T> where T : SerializedParent<T>, new()
{
	[Token(Token = "0x400160B")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	public List<Dictionary<string, TrackerProgression>> TrackerProgressions;

	[Token(Token = "0x1700026D")]
	protected abstract int TrackerProgressionsCount
	{
		[Token(Token = "0x6001766")]
		get;
	}

	[Token(Token = "0x6001763")]
	protected SerializedTrackerParent()
	{
	}

	[Token(Token = "0x6001764")]
	protected override void CreateDefault()
	{
	}

	[Token(Token = "0x6001765")]
	protected override void PreLoad()
	{
	}

	[Token(Token = "0x6001767")]
	private void InitializeProgressions()
	{
	}

	[Token(Token = "0x6001768")]
	private void DisposeTrackers()
	{
	}
}
