using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000A0D")]
[Attribute(Name = "AddComponentMenu", RVA = "0x85AF04", Offset = "0x85AF04")]
[Attribute(Name = "RequireComponent", RVA = "0x85AF04", Offset = "0x85AF04")]
[DisallowMultipleComponent]
[ExecuteInEditMode]
public class AkInitializer : MonoBehaviour
{
	[Token(Token = "0x40032E0")]
	[FieldOffset(Offset = "0x18")]
	public string basePath;

	[Token(Token = "0x40032E1")]
	[FieldOffset(Offset = "0x20")]
	public string language;

	[Token(Token = "0x40032E2")]
	[FieldOffset(Offset = "0x28")]
	public int defaultPoolSize;

	[Token(Token = "0x40032E3")]
	[FieldOffset(Offset = "0x2C")]
	public int lowerPoolSize;

	[Token(Token = "0x40032E4")]
	[FieldOffset(Offset = "0x30")]
	public int streamingPoolSize;

	[Token(Token = "0x40032E5")]
	[FieldOffset(Offset = "0x34")]
	public int preparePoolSize;

	[Token(Token = "0x40032E6")]
	[FieldOffset(Offset = "0x38")]
	public float memoryCutoffThreshold;

	[Token(Token = "0x40032E7")]
	[FieldOffset(Offset = "0x3C")]
	public int monitorPoolSize;

	[Token(Token = "0x40032E8")]
	[FieldOffset(Offset = "0x40")]
	public int monitorQueuePoolSize;

	[Token(Token = "0x40032E9")]
	[FieldOffset(Offset = "0x44")]
	public int callbackManagerBufferSize;

	[Token(Token = "0x40032EA")]
	[FieldOffset(Offset = "0x48")]
	public int spatialAudioPoolSize;

	[Token(Token = "0x40032EB")]
	[FieldOffset(Offset = "0x4C")]
	[Attribute(Name = "RangeAttribute", RVA = "0x85AFAC", Offset = "0x85AFAC")]
	public uint maxSoundPropagationDepth;

	[Token(Token = "0x40032EC")]
	[FieldOffset(Offset = "0x50")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x85AFC4", Offset = "0x85AFC4")]
	public AkDiffractionFlags diffractionFlags;

	[Token(Token = "0x40032ED")]
	[FieldOffset(Offset = "0x54")]
	public bool engineLogging;

	[Token(Token = "0x40032EE")]
	[FieldOffset(Offset = "0x0")]
	private static AkInitializer ms_Instance;

	[Token(Token = "0x600478E")]
	[Address(RVA = "0x1990724", Offset = "0x1990724", VA = "0x1990724")]
	public AkInitializer()
	{
	}

	[Token(Token = "0x600478F")]
	[Address(RVA = "0x1982764", Offset = "0x1982764", VA = "0x1982764")]
	public static string GetBasePath()
	{
		return null;
	}

	[Token(Token = "0x6004790")]
	[Address(RVA = "0x198217C", Offset = "0x198217C", VA = "0x198217C")]
	public static string GetCurrentLanguage()
	{
		return null;
	}

	[Token(Token = "0x6004791")]
	[Address(RVA = "0x1990858", Offset = "0x1990858", VA = "0x1990858")]
	private void Awake()
	{
	}

	[Token(Token = "0x6004792")]
	[Address(RVA = "0x199094C", Offset = "0x199094C", VA = "0x199094C")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6004793")]
	[Address(RVA = "0x1990A28", Offset = "0x1990A28", VA = "0x1990A28")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6004794")]
	[Address(RVA = "0x1990B00", Offset = "0x1990B00", VA = "0x1990B00")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6004795")]
	[Address(RVA = "0x1990BA0", Offset = "0x1990BA0", VA = "0x1990BA0")]
	private void OnApplicationPause(bool pauseStatus)
	{
	}

	[Token(Token = "0x6004796")]
	[Address(RVA = "0x1990C8C", Offset = "0x1990C8C", VA = "0x1990C8C")]
	private void OnApplicationFocus(bool focus)
	{
	}

	[Token(Token = "0x6004797")]
	[Address(RVA = "0x1990D78", Offset = "0x1990D78", VA = "0x1990D78")]
	private void OnApplicationQuit()
	{
	}

	[Token(Token = "0x6004798")]
	[Address(RVA = "0x1990E50", Offset = "0x1990E50", VA = "0x1990E50")]
	private void LateUpdate()
	{
	}
}
