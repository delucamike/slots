using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AK.Wwise;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20009CA")]
public static class AkAudioInputManager
{
	[Token(Token = "0x20009CB")]
	public delegate void AudioFormatDelegate(uint playingID, AkAudioFormat format);

	[Token(Token = "0x20009CC")]
	[AttributeAttribute(Name = "UnmanagedFunctionPointerAttribute", RVA = "0x85A768", Offset = "0x85A768")]
	public delegate void AudioFormatInteropDelegate(uint playingID, IntPtr format);

	[Token(Token = "0x20009CD")]
	public delegate bool AudioSamplesDelegate(uint playingID, uint channelIndex, float[] samples);

	[Token(Token = "0x20009CE")]
	[AttributeAttribute(Name = "UnmanagedFunctionPointerAttribute", RVA = "0x85A77C", Offset = "0x85A77C")]
	public delegate bool AudioSamplesInteropDelegate(uint playingID, [In][Out] float[] samples, uint channelIndex, uint frames);

	[Token(Token = "0x4003217")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private static bool initialized;

	[Token(Token = "0x4003218")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	private static readonly Dictionary<uint, AudioSamplesDelegate> audioSamplesDelegates;

	[Token(Token = "0x4003219")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	private static readonly Dictionary<uint, AudioFormatDelegate> audioFormatDelegates;

	[Token(Token = "0x400321A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	private static readonly AkAudioFormat audioFormat;

	[Token(Token = "0x400321B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	private static readonly AudioSamplesInteropDelegate audioSamplesDelegate;

	[Token(Token = "0x400321C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	private static readonly AudioFormatInteropDelegate audioFormatDelegate;

	[Token(Token = "0x400321D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A650", Offset = "0x85A650")]
	private static AkCallbackManager.EventCallback _003C_003Ef__mg_0024cache0;

	[Token(Token = "0x400321E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A660", Offset = "0x85A660")]
	private static AkCallbackManager.EventCallback _003C_003Ef__mg_0024cache1;

	[Token(Token = "0x400321F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A670", Offset = "0x85A670")]
	private static AkCallbackManager.EventCallback _003C_003Ef__mg_0024cache2;

	[Token(Token = "0x4003220")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A680", Offset = "0x85A680")]
	private static AudioSamplesInteropDelegate _003C_003Ef__mg_0024cache3;

	[Token(Token = "0x4003221")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A690", Offset = "0x85A690")]
	private static AudioFormatInteropDelegate _003C_003Ef__mg_0024cache4;

	[Token(Token = "0x6004639")]
	[Address(RVA = "0x197C550", Offset = "0x197C550", VA = "0x197C550")]
	public static uint PostAudioInputEvent(AK.Wwise.Event akEvent, GameObject gameObject, AudioSamplesDelegate sampleDelegate, [Optional] AudioFormatDelegate formatDelegate)
	{
		return default;
	}

	[Token(Token = "0x600463A")]
	[Address(RVA = "0x197C878", Offset = "0x197C878", VA = "0x197C878")]
	public static uint PostAudioInputEvent(uint akEventID, GameObject gameObject, AudioSamplesDelegate sampleDelegate, [Optional] AudioFormatDelegate formatDelegate)
	{
		return default;
	}

	[Token(Token = "0x600463B")]
	[Address(RVA = "0x197C9DC", Offset = "0x197C9DC", VA = "0x197C9DC")]
	public static uint PostAudioInputEvent(string akEventName, GameObject gameObject, AudioSamplesDelegate sampleDelegate, [Optional] AudioFormatDelegate formatDelegate)
	{
		return default;
	}

	[Token(Token = "0x600463C")]
	[Address(RVA = "0x197C284", Offset = "0x197C284", VA = "0x197C284")]
	[AttributeAttribute(Name = "MonoPInvokeCallbackAttribute", RVA = "0x85A6A0", Offset = "0x85A6A0")]
	private static bool InternalAudioSamplesDelegate(uint playingID, float[] samples, uint channelIndex, uint frames)
	{
		return default;
	}

	[Token(Token = "0x600463D")]
	[Address(RVA = "0x197C410", Offset = "0x197C410", VA = "0x197C410")]
	[AttributeAttribute(Name = "MonoPInvokeCallbackAttribute", RVA = "0x85A704", Offset = "0x85A704")]
	private static void InternalAudioFormatDelegate(uint playingID, IntPtr format)
	{
	}

	[Token(Token = "0x600463E")]
	[Address(RVA = "0x197C694", Offset = "0x197C694", VA = "0x197C694")]
	private static void TryInitialize()
	{
	}

	[Token(Token = "0x600463F")]
	[Address(RVA = "0x197C76C", Offset = "0x197C76C", VA = "0x197C76C")]
	private static void AddPlayingID(uint playingID, AudioSamplesDelegate sampleDelegate, AudioFormatDelegate formatDelegate)
	{
	}

	[Token(Token = "0x6004640")]
	[Address(RVA = "0x197CFC0", Offset = "0x197CFC0", VA = "0x197CFC0")]
	private static void EventCallback(object cookie, AkCallbackType type, AkCallbackInfo callbackInfo)
	{
	}
}
