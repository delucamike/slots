using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

[Token(Token = "0x20003AE")]
public abstract class TrackerBase
{
	[Token(Token = "0x1700026E")]
	protected abstract List<Dictionary<string, TrackerProgression>> TrackerProgressions
	{
		[Token(Token = "0x600176A")]
		get;
		[Token(Token = "0x600176B")]
		set;
	}

	[Token(Token = "0x1700026F")]
	protected virtual bool SaveOnCreate
	{
		[Token(Token = "0x600176C")]
		[Address(RVA = "0x8D0E94", Offset = "0x8D0E94", VA = "0x8D0E94", Slot = "6")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6001769")]
	[Address(RVA = "0x8D0E8C", Offset = "0x8D0E8C", VA = "0x8D0E8C")]
	protected TrackerBase()
	{
	}

	[Token(Token = "0x600176D")]
	protected abstract void SetDirty();

	[Token(Token = "0x600176E")]
	public abstract void EnableTracker();

	[Token(Token = "0x600176F")]
	public abstract void DisableTracker();

	[Token(Token = "0x6001770")]
	[Address(RVA = "0x8D0E9C", Offset = "0x8D0E9C", VA = "0x8D0E9C")]
	private void DoProgressionOnSpecifier(int specifierValue, long progress, string location, TrackerProgression.ProgressionAction action)
	{
	}

	[Token(Token = "0x6001771")]
	[Address(RVA = "0x8D18B0", Offset = "0x8D18B0", VA = "0x8D18B0")]
	protected void AddProgressToProgressions(int specifierValue, long progress, [Optional] string location)
	{
	}

	[Token(Token = "0x6001772")]
	[Address(RVA = "0x8D18B8", Offset = "0x8D18B8", VA = "0x8D18B8")]
	protected void AddProgressToProgressions(long progress, [Optional] string location)
	{
	}

	[Token(Token = "0x6001773")]
	[Address(RVA = "0x8D196C", Offset = "0x8D196C", VA = "0x8D196C")]
	protected void SetMaxProgressToProgressions(int specifierValue, long progress, [Optional] string location)
	{
	}

	[Token(Token = "0x6001774")]
	[Address(RVA = "0x8D1974", Offset = "0x8D1974", VA = "0x8D1974")]
	protected void SetMaxProgressToProgressions(long progress, [Optional] string location)
	{
	}

	[Token(Token = "0x6001775")]
	[Address(RVA = "0x8D1A28", Offset = "0x8D1A28", VA = "0x8D1A28")]
	protected void SetProgressToProgressions(int specifierValue, long progress, [Optional] string location)
	{
	}

	[Token(Token = "0x6001776")]
	[Address(RVA = "0x8D1A30", Offset = "0x8D1A30", VA = "0x8D1A30")]
	protected void SetProgressToProgressions(long progress, [Optional] string location)
	{
	}

	[Token(Token = "0x6001777")]
	[Address(RVA = "0x8D1AE4", Offset = "0x8D1AE4", VA = "0x8D1AE4", Slot = "10")]
	protected virtual int GetSpecifierIndex(string specifier)
	{
		return default;
	}

	[Token(Token = "0x6001778")]
	[Address(RVA = "0x8D1BFC", Offset = "0x8D1BFC", VA = "0x8D1BFC")]
	public TrackerProgression AddOrGetTrackerProgression(string objectId, string specifier, long goal, Action<TrackerProgression> onComplete, [Optional] string location, long goalCount = 1L, bool trackValue = true)
	{
		return null;
	}

	[Token(Token = "0x6001779")]
	[Address(RVA = "0x8D1DF8", Offset = "0x8D1DF8", VA = "0x8D1DF8", Slot = "11")]
	protected virtual TrackerProgression CreateProgression(Action<TrackerProgression> onComplete, long goal, long goalCount, [Optional][DefaultParameterValue(true)] bool trackValue, [Optional] string specifier, [Optional] string location)
	{
		return null;
	}

	[Token(Token = "0x600177A")]
	protected abstract Type GetEnumType();

	[Token(Token = "0x600177B")]
	[Address(RVA = "0x8D1FBC", Offset = "0x8D1FBC", VA = "0x8D1FBC")]
	public int RemoveProgressions(string objectID)
	{
		return default;
	}

	[Token(Token = "0x600177C")]
	[Address(RVA = "0x8D14F8", Offset = "0x8D14F8", VA = "0x8D14F8")]
	public int RemoveUnusedProgressions()
	{
		return default;
	}

	[Token(Token = "0x600177D")]
	[Address(RVA = "0x8D2104", Offset = "0x8D2104", VA = "0x8D2104")]
	public bool TryGetTrackerProgression(string objectId, ref List<TrackerProgression> progressions, Action<TrackerProgression> onComplete)
	{
		return default;
	}
}
