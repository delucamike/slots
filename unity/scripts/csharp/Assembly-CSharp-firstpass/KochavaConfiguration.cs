using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x2000055")]
public class KochavaConfiguration : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000056")]
	public class ConsentStatusChangeEvent : UnityEvent
	{
		[Token(Token = "0x6000236")]
		[Address(RVA = "0x19B8DB0", Offset = "0x19B8DB0", VA = "0x19B8DB0")]
		public ConsentStatusChangeEvent()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000057")]
	public class AttributionChangeEvent : UnityEvent<string>
	{
		[Token(Token = "0x6000237")]
		[Address(RVA = "0x19B8D60", Offset = "0x19B8D60", VA = "0x19B8D60")]
		public AttributionChangeEvent()
		{
		}
	}

	[Token(Token = "0x40000B8")]
	[FieldOffset(Offset = "0x18")]
	public string appGUID_UnityEditor;

	[Token(Token = "0x40000B9")]
	[FieldOffset(Offset = "0x20")]
	public string appGUID_iOS;

	[Token(Token = "0x40000BA")]
	[FieldOffset(Offset = "0x28")]
	public string appGUID_Android;

	[Token(Token = "0x40000BB")]
	[FieldOffset(Offset = "0x30")]
	public string appGUID_Kindle;

	[Token(Token = "0x40000BC")]
	[FieldOffset(Offset = "0x38")]
	public string appGUID_WindowsPC;

	[Token(Token = "0x40000BD")]
	[FieldOffset(Offset = "0x40")]
	public string appGUID_MacOS;

	[Token(Token = "0x40000BE")]
	[FieldOffset(Offset = "0x48")]
	public string appGUID_Linux;

	[Token(Token = "0x40000BF")]
	[FieldOffset(Offset = "0x50")]
	public string appGUID_WebGL;

	[Token(Token = "0x40000C0")]
	[FieldOffset(Offset = "0x58")]
	public string kochavaPartnerName;

	[Token(Token = "0x40000C1")]
	[FieldOffset(Offset = "0x60")]
	public bool appAdLimitTracking;

	[Token(Token = "0x40000C2")]
	[FieldOffset(Offset = "0x64")]
	public Kochava.DebugLogLevel logLevel;

	[Token(Token = "0x40000C3")]
	[FieldOffset(Offset = "0x68")]
	public bool requestAttributionCallback;

	[Token(Token = "0x40000C4")]
	[FieldOffset(Offset = "0x70")]
	public AttributionChangeEvent attributionChangeEvent;

	[Token(Token = "0x40000C5")]
	[FieldOffset(Offset = "0x78")]
	public bool intelligentConsentManagement;

	[Token(Token = "0x40000C6")]
	[FieldOffset(Offset = "0x80")]
	public ConsentStatusChangeEvent consentStatusChangeEvent;

	[Token(Token = "0x6000232")]
	[Address(RVA = "0x19B8A98", Offset = "0x19B8A98", VA = "0x19B8A98")]
	public KochavaConfiguration()
	{
	}

	[Token(Token = "0x6000233")]
	[Address(RVA = "0x19B8B90", Offset = "0x19B8B90", VA = "0x19B8B90")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000234")]
	[Address(RVA = "0x19B8CC8", Offset = "0x19B8CC8", VA = "0x19B8CC8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x817B98", Offset = "0x817B98")]
	private void _003CAwake_003Em__0(string attribution)
	{
	}

	[Token(Token = "0x6000235")]
	[Address(RVA = "0x19B8D34", Offset = "0x19B8D34", VA = "0x19B8D34")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x817BA8", Offset = "0x817BA8")]
	private void _003CAwake_003Em__1()
	{
	}
}
