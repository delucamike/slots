using System;
using System.Collections.Generic;
using DeltaDNA;
using Il2CppDummyDll;

[Token(Token = "0x20001AD")]
public static class DeltaDNAExtensions
{
	[Token(Token = "0x4000819")]
	[FieldOffset(Offset = "0x0")]
	private static string _sActionTypeAction;

	[Token(Token = "0x400081A")]
	[FieldOffset(Offset = "0x8")]
	private static string _sActionTypeLink;

	[Token(Token = "0x400081B")]
	[FieldOffset(Offset = "0x10")]
	private static string _sActionValueBuy;

	[Token(Token = "0x400081C")]
	[FieldOffset(Offset = "0x18")]
	private static string _sActionValueReward;

	[Token(Token = "0x400081D")]
	[FieldOffset(Offset = "0x20")]
	private static string _sActionValueDelegate;

	[Token(Token = "0x400081E")]
	[FieldOffset(Offset = "0x28")]
	private static string _sActionParameterProductId;

	[Token(Token = "0x400081F")]
	[FieldOffset(Offset = "0x30")]
	private static string _sActionParameterDelegateId;

	[Token(Token = "0x4000820")]
	[FieldOffset(Offset = "0x38")]
	private static char[] _sSeparators;

	[Token(Token = "0x4000821")]
	[FieldOffset(Offset = "0x40")]
	private static string _sSelectSoundName;

	[Token(Token = "0x4000822")]
	[FieldOffset(Offset = "0x48")]
	private static string _sDismissSoundName;

	[Token(Token = "0x4000823")]
	[FieldOffset(Offset = "0x50")]
	private static ImageMessage _imageMessageReceived;

	[Token(Token = "0x4000824")]
	[FieldOffset(Offset = "0x58")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8215AC", Offset = "0x8215AC")]
	private static Action<Dictionary<string, object>> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x4000825")]
	[FieldOffset(Offset = "0x60")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8215BC", Offset = "0x8215BC")]
	private static Action<ImageMessage> _003C_003Ef__am_0024cache1;

	[Token(Token = "0x4000826")]
	[FieldOffset(Offset = "0x68")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8215CC", Offset = "0x8215CC")]
	private static Action<ImageMessage.EventArgs> _003C_003Ef__mg_0024cache0;

	[Token(Token = "0x4000827")]
	[FieldOffset(Offset = "0x70")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8215DC", Offset = "0x8215DC")]
	private static Action<ImageMessage.EventArgs> _003C_003Ef__mg_0024cache1;

	[Token(Token = "0x4000828")]
	[FieldOffset(Offset = "0x78")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8215EC", Offset = "0x8215EC")]
	private static Action<ImageMessage.EventArgs> _003C_003Ef__mg_0024cache2;

	[Token(Token = "0x4000829")]
	[FieldOffset(Offset = "0x80")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8215FC", Offset = "0x8215FC")]
	private static Action<ImageMessage.EventArgs> _003C_003Ef__mg_0024cache3;

	[Token(Token = "0x600094C")]
	[Address(RVA = "0x926934", Offset = "0x926934", VA = "0x926934")]
	public static void RecordDeferredEvent(this DDNA ddna, GameEvent e, DateTime time)
	{
	}

	[Token(Token = "0x600094D")]
	[Address(RVA = "0x926C70", Offset = "0x926C70", VA = "0x926C70")]
	public static Configuration LoadConfig(this DDNA ddna)
	{
		return null;
	}

	[Token(Token = "0x600094E")]
	[Address(RVA = "0x927060", Offset = "0x927060", VA = "0x927060")]
	public static void ImageMessageHandler(ImageMessage imageMessage)
	{
	}

	[Token(Token = "0x600094F")]
	[Address(RVA = "0x927284", Offset = "0x927284", VA = "0x927284")]
	private static void ResetImageMessage()
	{
	}

	[Token(Token = "0x6000950")]
	[Address(RVA = "0x927488", Offset = "0x927488", VA = "0x927488")]
	private static void OnDismissImageMessage(ImageMessage.EventArgs eventArgs)
	{
	}

	[Token(Token = "0x6000951")]
	[Address(RVA = "0x927544", Offset = "0x927544", VA = "0x927544")]
	private static void OnActionImageMessage(ImageMessage.EventArgs eventArgs)
	{
	}

	[Token(Token = "0x6000952")]
	[Address(RVA = "0x928094", Offset = "0x928094", VA = "0x928094")]
	private static void OnDelegate(string delegateID)
	{
	}

	[Token(Token = "0x6000953")]
	[Address(RVA = "0x927AEC", Offset = "0x927AEC", VA = "0x927AEC")]
	private static void OnTryBuyProduct(ImageMessage.EventArgs eventArgs)
	{
	}

	[Token(Token = "0x6000954")]
	[Address(RVA = "0x928390", Offset = "0x928390", VA = "0x928390")]
	private static void GameParameterHandler(Dictionary<string, object> gameParameters)
	{
	}

	[Token(Token = "0x6000956")]
	[Address(RVA = "0x9287A8", Offset = "0x9287A8", VA = "0x9287A8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82162C", Offset = "0x82162C")]
	private static void _003CRecordDeferredEvent_003Em__0(Dictionary<string, object> gameParameters)
	{
	}

	[Token(Token = "0x6000957")]
	[Address(RVA = "0x92880C", Offset = "0x92880C", VA = "0x92880C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x82163C", Offset = "0x82163C")]
	private static void _003CRecordDeferredEvent_003Em__1(ImageMessage imageMessage)
	{
	}
}
