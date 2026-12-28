using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Bhvr;
using IGT.Game.Core.Logic.Evaluator.Schemas;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000506")]
public static class EllenExtensions
{
	[Token(Token = "0x4001E2F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private static string _kGenericTimerDays;

	[Token(Token = "0x4001E30")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	private static string _kGenericTimerHoursPrecise;

	[Token(Token = "0x4001E31")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	private static double _kLimitTimerShowDays;

	[Token(Token = "0x6001F1F")]
	[Address(RVA = "0x934C48", Offset = "0x934C48", VA = "0x934C48")]
	public static int Wrap(this int value, int min, int max)
	{
		return default;
	}

	[Token(Token = "0x6001F20")]
	public static bool ContainsIndex<T>(this List<T> list, int index)
	{
		return default;
	}

	[Token(Token = "0x6001F21")]
	[Address(RVA = "0x936BE4", Offset = "0x936BE4", VA = "0x936BE4")]
	public static List<Pick> GetWeightedPicks(this PickPaytableSection paytableSection)
	{
		return null;
	}

	[Token(Token = "0x6001F22")]
	[Address(RVA = "0x936D90", Offset = "0x936D90", VA = "0x936D90")]
	public static void SetText(this MaskableGraphic textComponent, string text, [Optional] TMP_SpriteAsset tmpSpriteAsset)
	{
	}

	[Token(Token = "0x6001F23")]
	[Address(RVA = "0x936F70", Offset = "0x936F70", VA = "0x936F70")]
	public static Vector2 GetPreferredSize(this MaskableGraphic textComponent)
	{
		return default;
	}

	[Token(Token = "0x6001F24")]
	[Address(RVA = "0x937120", Offset = "0x937120", VA = "0x937120")]
	public static bool UpdateTimeDuration(Text textLabel, DateTime endTimeStamp, ref TimeSpan cachedDuration, bool isUTC = false)
	{
		return default;
	}

	[Token(Token = "0x6001F25")]
	[Address(RVA = "0x9373CC", Offset = "0x9373CC", VA = "0x9373CC")]
	public static void UpdateTimeDuration(Text textLabel, string textPrefix, TimeSpan timeRemaining, string suffix)
	{
	}

	[Token(Token = "0x6001F26")]
	[Address(RVA = "0x937338", Offset = "0x937338", VA = "0x937338")]
	public static void UpdateTimeDuration(Text textLabel, TimeSpan timeRemaining)
	{
	}

	[Token(Token = "0x6001F27")]
	[Address(RVA = "0x9374B0", Offset = "0x9374B0", VA = "0x9374B0")]
	public static string UpdateTimeDuration(TimeSpan timeRemaining)
	{
		return null;
	}

	[Token(Token = "0x6001F28")]
	[Address(RVA = "0x93759C", Offset = "0x93759C", VA = "0x93759C")]
	private static string GetFormattedTimeSpan(string localizationKey, TimeSpan timeSpan)
	{
		return null;
	}

	[Token(Token = "0x6001F29")]
	[Address(RVA = "0x937A34", Offset = "0x937A34", VA = "0x937A34")]
	public static bool AreAllRoutinesFinished(List<SimpleRoutine> routines)
	{
		return default;
	}
}
