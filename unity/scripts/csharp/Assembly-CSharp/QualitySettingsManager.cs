using System;
using System.Collections.Generic;
using Bhvr;
using Il2CppDummyDll;

[Token(Token = "0x200019D")]
public class QualitySettingsManager : ManagerSingleton<QualitySettingsManager>
{
	[Serializable]
	[Token(Token = "0x200019E")]
	public class DeviceFilter
	{
		[Token(Token = "0x4000780")]
		[FieldOffset(Offset = "0x10")]
		public string DisplayName;

		[Token(Token = "0x4000781")]
		[FieldOffset(Offset = "0x18")]
		public int QualityLevel;

		[Token(Token = "0x4000782")]
		[FieldOffset(Offset = "0x20")]
		public SerializedStringFilter DeviceModel;

		[Token(Token = "0x4000783")]
		[FieldOffset(Offset = "0x28")]
		public SerializedIntFilter GraphicsDeviceID;

		[Token(Token = "0x4000784")]
		[FieldOffset(Offset = "0x30")]
		public SerializedStringFilter GraphicsDeviceName;

		[Token(Token = "0x4000785")]
		[FieldOffset(Offset = "0x38")]
		public SerializedStringFilter GraphicsDeviceVendor;

		[Token(Token = "0x4000786")]
		[FieldOffset(Offset = "0x40")]
		public SerializedIntFilter GraphicsDeviceVendorID;

		[Token(Token = "0x4000787")]
		[FieldOffset(Offset = "0x48")]
		public SerializedStringFilter GraphicsDeviceVersion;

		[Token(Token = "0x4000788")]
		[FieldOffset(Offset = "0x50")]
		public SerializedIntFilter GraphicsMemorySize;

		[Token(Token = "0x4000789")]
		[FieldOffset(Offset = "0x58")]
		public SerializedBoolFilter GraphicsMultiThreaded;

		[Token(Token = "0x400078A")]
		[FieldOffset(Offset = "0x60")]
		public SerializedIntFilter GraphicsShaderLevel;

		[Token(Token = "0x400078B")]
		[FieldOffset(Offset = "0x68")]
		public SerializedIntFilter MaxTextureSize;

		[Token(Token = "0x400078C")]
		[FieldOffset(Offset = "0x70")]
		public SerializedStringFilter OperatingSystem;

		[Token(Token = "0x400078D")]
		[FieldOffset(Offset = "0x78")]
		public SerializedIntFilter ProcessorCount;

		[Token(Token = "0x400078E")]
		[FieldOffset(Offset = "0x80")]
		public SerializedIntFilter ProcessorFrequency;

		[Token(Token = "0x400078F")]
		[FieldOffset(Offset = "0x88")]
		public SerializedStringFilter ProcessorType;

		[Token(Token = "0x4000790")]
		[FieldOffset(Offset = "0x90")]
		public SerializedIntFilter SupportedRenderTargetCount;

		[Token(Token = "0x4000791")]
		[FieldOffset(Offset = "0x98")]
		public SerializedBoolFilter Supports2DArrayTextures;

		[Token(Token = "0x4000792")]
		[FieldOffset(Offset = "0xA0")]
		public SerializedBoolFilter Supports3DTextures;

		[Token(Token = "0x4000793")]
		[FieldOffset(Offset = "0xA8")]
		public SerializedBoolFilter SupportsComputeShaders;

		[Token(Token = "0x4000794")]
		[FieldOffset(Offset = "0xB0")]
		public SerializedBoolFilter SupportsImageEffects;

		[Token(Token = "0x4000795")]
		[FieldOffset(Offset = "0xB8")]
		public SerializedBoolFilter SupportsRawShadowDepthSampling;

		[Token(Token = "0x4000796")]
		[FieldOffset(Offset = "0xC0")]
		public SerializedBoolFilter SupportsRenderToCubemap;

		[Token(Token = "0x4000797")]
		[FieldOffset(Offset = "0xC8")]
		public SerializedBoolFilter SupportsShadows;

		[Token(Token = "0x4000798")]
		[FieldOffset(Offset = "0xD0")]
		public SerializedBoolFilter SupportsSparseTextures;

		[Token(Token = "0x4000799")]
		[FieldOffset(Offset = "0xD8")]
		public SerializedIntFilter SystemMemorySize;

		[Token(Token = "0x400079A")]
		[FieldOffset(Offset = "0xE0")]
		[AttributeAttribute(Name = "SerializedEnumFilterAttribute", RVA = "0x8209A0", Offset = "0x8209A0")]
		public SerializedEnumFilter CopyTextureSupport;

		[Token(Token = "0x400079B")]
		[FieldOffset(Offset = "0xE8")]
		[AttributeAttribute(Name = "SerializedEnumFilterAttribute", RVA = "0x820A08", Offset = "0x820A08")]
		public SerializedEnumFilter DeviceType;

		[Token(Token = "0x400079C")]
		[FieldOffset(Offset = "0xF0")]
		[AttributeAttribute(Name = "SerializedEnumFilterAttribute", RVA = "0x820A70", Offset = "0x820A70")]
		public SerializedEnumFilter GraphicsDeviceType;

		[Token(Token = "0x400079D")]
		[FieldOffset(Offset = "0xF8")]
		[AttributeAttribute(Name = "SerializedEnumFilterAttribute", RVA = "0x820AD8", Offset = "0x820AD8")]
		public SerializedEnumFilter NPOTSupport;

		[Token(Token = "0x400079E")]
		[FieldOffset(Offset = "0x100")]
		[AttributeAttribute(Name = "SerializedEnumFilterAttribute", RVA = "0x820B40", Offset = "0x820B40")]
		public SerializedEnumFilter RuntimePlatform;

		[Token(Token = "0x600086B")]
		[Address(RVA = "0x996C10", Offset = "0x996C10", VA = "0x996C10")]
		public DeviceFilter()
		{
		}
	}

	[Token(Token = "0x400077E")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "ListAttribute", RVA = "0x82098C", Offset = "0x82098C")]
	public List<DeviceFilter> deviceFilters;

	[Token(Token = "0x400077F")]
	[FieldOffset(Offset = "0x20")]
	private List<Action<int>> _qualityLevelListeners;

	[Token(Token = "0x6000862")]
	[Address(RVA = "0x995480", Offset = "0x995480", VA = "0x995480")]
	public QualitySettingsManager()
	{
	}

	[Token(Token = "0x6000863")]
	[Address(RVA = "0x995540", Offset = "0x995540", VA = "0x995540", Slot = "5")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6000864")]
	[Address(RVA = "0x995640", Offset = "0x995640", VA = "0x995640")]
	public void LogDeviceSystemInfo()
	{
	}

	[Token(Token = "0x6000865")]
	[Address(RVA = "0x9960CC", Offset = "0x9960CC", VA = "0x9960CC")]
	public bool MatchDeviceFilter(DeviceFilter filter)
	{
		return default;
	}

	[Token(Token = "0x6000866")]
	[Address(RVA = "0x996874", Offset = "0x996874", VA = "0x996874")]
	public void RegisterQualityLevelListener(Action<int> callback)
	{
	}

	[Token(Token = "0x6000867")]
	[Address(RVA = "0x9968E0", Offset = "0x9968E0", VA = "0x9968E0")]
	public void UnregisterQualitylevelListener(Action<int> callback)
	{
	}

	[Token(Token = "0x6000868")]
	[Address(RVA = "0x99694C", Offset = "0x99694C", VA = "0x99694C")]
	public void DecreaseQuality()
	{
	}

	[Token(Token = "0x6000869")]
	[Address(RVA = "0x996B14", Offset = "0x996B14", VA = "0x996B14")]
	public void IncreaseQuality()
	{
	}

	[Token(Token = "0x600086A")]
	[Address(RVA = "0x996A28", Offset = "0x996A28", VA = "0x996A28")]
	public void OverrideQualityLevel(int level)
	{
	}
}
