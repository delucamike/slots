using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

[Token(Token = "0x200096E")]
internal class AkSoundEnginePINVOKE
{
	[Token(Token = "0x6003EBD")]
	[Address(RVA = "0xB681DC", Offset = "0xB681DC", VA = "0xB681DC")]
	static AkSoundEnginePINVOKE()
	{
	}

	[Token(Token = "0x6003EBE")]
	[Address(RVA = "0xB681E0", Offset = "0xB681E0", VA = "0xB681E0")]
	public AkSoundEnginePINVOKE()
	{
	}

	[PreserveSig]
	[Token(Token = "0x6003EBF")]
	[Address(RVA = "0xB4AC2C", Offset = "0xB4AC2C", VA = "0xB4AC2C")]
	public static extern uint CSharp_AK_SOUNDBANK_VERSION_get();

	[PreserveSig]
	[Token(Token = "0x6003EC0")]
	[Address(RVA = "0xB681E8", Offset = "0xB681E8", VA = "0xB681E8")]
	public static extern void CSharp_AkExternalSourceInfo_iExternalSrcCookie_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003EC1")]
	[Address(RVA = "0xB68290", Offset = "0xB68290", VA = "0xB68290")]
	public static extern uint CSharp_AkExternalSourceInfo_iExternalSrcCookie_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003EC2")]
	[Address(RVA = "0xB68328", Offset = "0xB68328", VA = "0xB68328")]
	public static extern void CSharp_AkExternalSourceInfo_idCodec_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003EC3")]
	[Address(RVA = "0xB683D0", Offset = "0xB683D0", VA = "0xB683D0")]
	public static extern uint CSharp_AkExternalSourceInfo_idCodec_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003EC4")]
	[Address(RVA = "0xB68468", Offset = "0xB68468", VA = "0xB68468")]
	public static extern void CSharp_AkExternalSourceInfo_szFile_set(IntPtr jarg1, string jarg2);

	[PreserveSig]
	[Token(Token = "0x6003EC5")]
	[Address(RVA = "0xB68524", Offset = "0xB68524", VA = "0xB68524")]
	public static extern IntPtr CSharp_AkExternalSourceInfo_szFile_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003EC6")]
	[Address(RVA = "0xB685BC", Offset = "0xB685BC", VA = "0xB685BC")]
	public static extern void CSharp_AkExternalSourceInfo_pInMemory_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6003EC7")]
	[Address(RVA = "0xB68664", Offset = "0xB68664", VA = "0xB68664")]
	public static extern IntPtr CSharp_AkExternalSourceInfo_pInMemory_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003EC8")]
	[Address(RVA = "0xB686FC", Offset = "0xB686FC", VA = "0xB686FC")]
	public static extern void CSharp_AkExternalSourceInfo_uiMemorySize_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003EC9")]
	[Address(RVA = "0xB687A4", Offset = "0xB687A4", VA = "0xB687A4")]
	public static extern uint CSharp_AkExternalSourceInfo_uiMemorySize_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003ECA")]
	[Address(RVA = "0xB6883C", Offset = "0xB6883C", VA = "0xB6883C")]
	public static extern void CSharp_AkExternalSourceInfo_idFile_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003ECB")]
	[Address(RVA = "0xB688E4", Offset = "0xB688E4", VA = "0xB688E4")]
	public static extern uint CSharp_AkExternalSourceInfo_idFile_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003ECC")]
	[Address(RVA = "0xB6897C", Offset = "0xB6897C", VA = "0xB6897C")]
	public static extern IntPtr CSharp_new_AkExternalSourceInfo__SWIG_0();

	[PreserveSig]
	[Token(Token = "0x6003ECD")]
	[Address(RVA = "0xB68A04", Offset = "0xB68A04", VA = "0xB68A04")]
	public static extern IntPtr CSharp_new_AkExternalSourceInfo__SWIG_1(IntPtr jarg1, uint jarg2, uint jarg3, uint jarg4);

	[PreserveSig]
	[Token(Token = "0x6003ECE")]
	[Address(RVA = "0xB68AC4", Offset = "0xB68AC4", VA = "0xB68AC4")]
	public static extern IntPtr CSharp_new_AkExternalSourceInfo__SWIG_2(string jarg1, uint jarg2, uint jarg3);

	[PreserveSig]
	[Token(Token = "0x6003ECF")]
	[Address(RVA = "0xB68B8C", Offset = "0xB68B8C", VA = "0xB68B8C")]
	public static extern IntPtr CSharp_new_AkExternalSourceInfo__SWIG_3(uint jarg1, uint jarg2, uint jarg3);

	[PreserveSig]
	[Token(Token = "0x6003ED0")]
	[Address(RVA = "0xB68C3C", Offset = "0xB68C3C", VA = "0xB68C3C")]
	public static extern void CSharp_delete_AkExternalSourceInfo(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003ED1")]
	[Address(RVA = "0xB68CD4", Offset = "0xB68CD4", VA = "0xB68CD4")]
	public static extern void CSharp_AkVector_Zero(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003ED2")]
	[Address(RVA = "0xB68D6C", Offset = "0xB68D6C", VA = "0xB68D6C")]
	public static extern void CSharp_AkVector_X_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6003ED3")]
	[Address(RVA = "0xB68E14", Offset = "0xB68E14", VA = "0xB68E14")]
	public static extern float CSharp_AkVector_X_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003ED4")]
	[Address(RVA = "0xB68EAC", Offset = "0xB68EAC", VA = "0xB68EAC")]
	public static extern void CSharp_AkVector_Y_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6003ED5")]
	[Address(RVA = "0xB68F54", Offset = "0xB68F54", VA = "0xB68F54")]
	public static extern float CSharp_AkVector_Y_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003ED6")]
	[Address(RVA = "0xB68FEC", Offset = "0xB68FEC", VA = "0xB68FEC")]
	public static extern void CSharp_AkVector_Z_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6003ED7")]
	[Address(RVA = "0xB69094", Offset = "0xB69094", VA = "0xB69094")]
	public static extern float CSharp_AkVector_Z_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003ED8")]
	[Address(RVA = "0xB6912C", Offset = "0xB6912C", VA = "0xB6912C")]
	public static extern IntPtr CSharp_new_AkVector();

	[PreserveSig]
	[Token(Token = "0x6003ED9")]
	[Address(RVA = "0xB691B4", Offset = "0xB691B4", VA = "0xB691B4")]
	public static extern void CSharp_delete_AkVector(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003EDA")]
	[Address(RVA = "0xB6924C", Offset = "0xB6924C", VA = "0xB6924C")]
	public static extern IntPtr CSharp_AkTransform_Position(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003EDB")]
	[Address(RVA = "0xB692E4", Offset = "0xB692E4", VA = "0xB692E4")]
	public static extern IntPtr CSharp_AkTransform_OrientationFront(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003EDC")]
	[Address(RVA = "0xB6937C", Offset = "0xB6937C", VA = "0xB6937C")]
	public static extern IntPtr CSharp_AkTransform_OrientationTop(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003EDD")]
	[Address(RVA = "0xB69414", Offset = "0xB69414", VA = "0xB69414")]
	public static extern void CSharp_AkTransform_Set__SWIG_0(IntPtr jarg1, IntPtr jarg2, IntPtr jarg3, IntPtr jarg4);

	[PreserveSig]
	[Token(Token = "0x6003EDE")]
	[Address(RVA = "0xB694D4", Offset = "0xB694D4", VA = "0xB694D4")]
	public static extern void CSharp_AkTransform_Set__SWIG_1(IntPtr jarg1, float jarg2, float jarg3, float jarg4, float jarg5, float jarg6, float jarg7, float jarg8, float jarg9, float jarg10);

	[PreserveSig]
	[Token(Token = "0x6003EDF")]
	[Address(RVA = "0xB695D4", Offset = "0xB695D4", VA = "0xB695D4")]
	public static extern void CSharp_AkTransform_SetPosition__SWIG_0(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6003EE0")]
	[Address(RVA = "0xB6967C", Offset = "0xB6967C", VA = "0xB6967C")]
	public static extern void CSharp_AkTransform_SetPosition__SWIG_1(IntPtr jarg1, float jarg2, float jarg3, float jarg4);

	[PreserveSig]
	[Token(Token = "0x6003EE1")]
	[Address(RVA = "0xB6973C", Offset = "0xB6973C", VA = "0xB6973C")]
	public static extern void CSharp_AkTransform_SetOrientation__SWIG_0(IntPtr jarg1, IntPtr jarg2, IntPtr jarg3);

	[PreserveSig]
	[Token(Token = "0x6003EE2")]
	[Address(RVA = "0xB697EC", Offset = "0xB697EC", VA = "0xB697EC")]
	public static extern void CSharp_AkTransform_SetOrientation__SWIG_1(IntPtr jarg1, float jarg2, float jarg3, float jarg4, float jarg5, float jarg6, float jarg7);

	[PreserveSig]
	[Token(Token = "0x6003EE3")]
	[Address(RVA = "0xB698CC", Offset = "0xB698CC", VA = "0xB698CC")]
	public static extern IntPtr CSharp_new_AkTransform();

	[PreserveSig]
	[Token(Token = "0x6003EE4")]
	[Address(RVA = "0xB69954", Offset = "0xB69954", VA = "0xB69954")]
	public static extern void CSharp_delete_AkTransform(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003EE5")]
	[Address(RVA = "0xB3818C", Offset = "0xB3818C", VA = "0xB3818C")]
	public static extern void CSharp_AkObstructionOcclusionValues_occlusion_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6003EE6")]
	[Address(RVA = "0xB3829C", Offset = "0xB3829C", VA = "0xB3829C")]
	public static extern float CSharp_AkObstructionOcclusionValues_occlusion_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003EE7")]
	[Address(RVA = "0xB383AC", Offset = "0xB383AC", VA = "0xB383AC")]
	public static extern void CSharp_AkObstructionOcclusionValues_obstruction_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6003EE8")]
	[Address(RVA = "0xB384BC", Offset = "0xB384BC", VA = "0xB384BC")]
	public static extern float CSharp_AkObstructionOcclusionValues_obstruction_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003EE9")]
	[Address(RVA = "0xB37E00", Offset = "0xB37E00", VA = "0xB37E00")]
	public static extern IntPtr CSharp_new_AkObstructionOcclusionValues();

	[PreserveSig]
	[Token(Token = "0x6003EEA")]
	[Address(RVA = "0xB3807C", Offset = "0xB3807C", VA = "0xB3807C")]
	public static extern void CSharp_delete_AkObstructionOcclusionValues(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003EEB")]
	[Address(RVA = "0xB699EC", Offset = "0xB699EC", VA = "0xB699EC")]
	public static extern void CSharp_AkChannelEmitter_position_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6003EEC")]
	[Address(RVA = "0xB69A94", Offset = "0xB69A94", VA = "0xB69A94")]
	public static extern IntPtr CSharp_AkChannelEmitter_position_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003EED")]
	[Address(RVA = "0xB69B2C", Offset = "0xB69B2C", VA = "0xB69B2C")]
	public static extern void CSharp_AkChannelEmitter_uInputChannels_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003EEE")]
	[Address(RVA = "0xB69BD4", Offset = "0xB69BD4", VA = "0xB69BD4")]
	public static extern uint CSharp_AkChannelEmitter_uInputChannels_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003EEF")]
	[Address(RVA = "0xB69C6C", Offset = "0xB69C6C", VA = "0xB69C6C")]
	public static extern IntPtr CSharp_new_AkChannelEmitter();

	[PreserveSig]
	[Token(Token = "0x6003EF0")]
	[Address(RVA = "0xB69CF4", Offset = "0xB69CF4", VA = "0xB69CF4")]
	public static extern void CSharp_delete_AkChannelEmitter(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003EF1")]
	[Address(RVA = "0xB69D8C", Offset = "0xB69D8C", VA = "0xB69D8C")]
	public static extern void CSharp_AkAuxSendValue_listenerID_set(IntPtr jarg1, ulong jarg2);

	[PreserveSig]
	[Token(Token = "0x6003EF2")]
	[Address(RVA = "0xB69E34", Offset = "0xB69E34", VA = "0xB69E34")]
	public static extern ulong CSharp_AkAuxSendValue_listenerID_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003EF3")]
	[Address(RVA = "0xB69ECC", Offset = "0xB69ECC", VA = "0xB69ECC")]
	public static extern void CSharp_AkAuxSendValue_auxBusID_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003EF4")]
	[Address(RVA = "0xB69F74", Offset = "0xB69F74", VA = "0xB69F74")]
	public static extern uint CSharp_AkAuxSendValue_auxBusID_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003EF5")]
	[Address(RVA = "0xB6A00C", Offset = "0xB6A00C", VA = "0xB6A00C")]
	public static extern void CSharp_AkAuxSendValue_fControlValue_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6003EF6")]
	[Address(RVA = "0xB6A0B4", Offset = "0xB6A0B4", VA = "0xB6A0B4")]
	public static extern float CSharp_AkAuxSendValue_fControlValue_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003EF7")]
	[Address(RVA = "0xB6A14C", Offset = "0xB6A14C", VA = "0xB6A14C")]
	public static extern void CSharp_AkAuxSendValue_Set(IntPtr jarg1, ulong jarg2, uint jarg3, float jarg4);

	[PreserveSig]
	[Token(Token = "0x6003EF8")]
	[Address(RVA = "0xB6A20C", Offset = "0xB6A20C", VA = "0xB6A20C")]
	public static extern bool CSharp_AkAuxSendValue_IsSame(IntPtr jarg1, ulong jarg2, uint jarg3);

	[PreserveSig]
	[Token(Token = "0x6003EF9")]
	[Address(RVA = "0xB6A2C4", Offset = "0xB6A2C4", VA = "0xB6A2C4")]
	public static extern int CSharp_AkAuxSendValue_GetSizeOf();

	[PreserveSig]
	[Token(Token = "0x6003EFA")]
	[Address(RVA = "0xB6A34C", Offset = "0xB6A34C", VA = "0xB6A34C")]
	public static extern int CSharp_AkAuxSendValue_SetGameObjectAuxSendValues(IntPtr jarg1, ulong jarg2, uint jarg3);

	[PreserveSig]
	[Token(Token = "0x6003EFB")]
	[Address(RVA = "0xB6A3FC", Offset = "0xB6A3FC", VA = "0xB6A3FC")]
	public static extern int CSharp_AkAuxSendValue_GetGameObjectAuxSendValues(IntPtr jarg1, ulong jarg2, ref uint jarg3);

	[PreserveSig]
	[Token(Token = "0x6003EFC")]
	[Address(RVA = "0xB6A4AC", Offset = "0xB6A4AC", VA = "0xB6A4AC")]
	public static extern void CSharp_delete_AkAuxSendValue(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003EFD")]
	[Address(RVA = "0xB43BC8", Offset = "0xB43BC8", VA = "0xB43BC8")]
	public static extern IntPtr CSharp_new_AkRamp__SWIG_0();

	[PreserveSig]
	[Token(Token = "0x6003EFE")]
	[Address(RVA = "0xB43CE8", Offset = "0xB43CE8", VA = "0xB43CE8")]
	public static extern IntPtr CSharp_new_AkRamp__SWIG_1(float jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6003EFF")]
	[Address(RVA = "0xB44090", Offset = "0xB44090", VA = "0xB44090")]
	public static extern void CSharp_AkRamp_fPrev_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F00")]
	[Address(RVA = "0xB441A0", Offset = "0xB441A0", VA = "0xB441A0")]
	public static extern float CSharp_AkRamp_fPrev_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F01")]
	[Address(RVA = "0xB442B0", Offset = "0xB442B0", VA = "0xB442B0")]
	public static extern void CSharp_AkRamp_fNext_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F02")]
	[Address(RVA = "0xB443C0", Offset = "0xB443C0", VA = "0xB443C0")]
	public static extern float CSharp_AkRamp_fNext_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F03")]
	[Address(RVA = "0xB43F80", Offset = "0xB43F80", VA = "0xB43F80")]
	public static extern void CSharp_delete_AkRamp(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F04")]
	[Address(RVA = "0xB4AD10", Offset = "0xB4AD10", VA = "0xB4AD10")]
	public static extern ushort CSharp_AK_INT_get();

	[PreserveSig]
	[Token(Token = "0x6003F05")]
	[Address(RVA = "0xB4ADF4", Offset = "0xB4ADF4", VA = "0xB4ADF4")]
	public static extern ushort CSharp_AK_FLOAT_get();

	[PreserveSig]
	[Token(Token = "0x6003F06")]
	[Address(RVA = "0xB4AED8", Offset = "0xB4AED8", VA = "0xB4AED8")]
	public static extern byte CSharp_AK_INTERLEAVED_get();

	[PreserveSig]
	[Token(Token = "0x6003F07")]
	[Address(RVA = "0xB4AFBC", Offset = "0xB4AFBC", VA = "0xB4AFBC")]
	public static extern byte CSharp_AK_NONINTERLEAVED_get();

	[PreserveSig]
	[Token(Token = "0x6003F08")]
	[Address(RVA = "0xB4B0A0", Offset = "0xB4B0A0", VA = "0xB4B0A0")]
	public static extern uint CSharp_AK_LE_NATIVE_BITSPERSAMPLE_get();

	[PreserveSig]
	[Token(Token = "0x6003F09")]
	[Address(RVA = "0xB4B184", Offset = "0xB4B184", VA = "0xB4B184")]
	public static extern uint CSharp_AK_LE_NATIVE_SAMPLETYPE_get();

	[PreserveSig]
	[Token(Token = "0x6003F0A")]
	[Address(RVA = "0xB4B268", Offset = "0xB4B268", VA = "0xB4B268")]
	public static extern uint CSharp_AK_LE_NATIVE_INTERLEAVE_get();

	[PreserveSig]
	[Token(Token = "0x6003F0B")]
	[Address(RVA = "0xB6A544", Offset = "0xB6A544", VA = "0xB6A544")]
	public static extern void CSharp_AkAudioFormat_uSampleRate_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F0C")]
	[Address(RVA = "0xB6A5EC", Offset = "0xB6A5EC", VA = "0xB6A5EC")]
	public static extern uint CSharp_AkAudioFormat_uSampleRate_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F0D")]
	[Address(RVA = "0xB6A684", Offset = "0xB6A684", VA = "0xB6A684")]
	public static extern void CSharp_AkAudioFormat_channelConfig_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F0E")]
	[Address(RVA = "0xB6A72C", Offset = "0xB6A72C", VA = "0xB6A72C")]
	public static extern IntPtr CSharp_AkAudioFormat_channelConfig_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F0F")]
	[Address(RVA = "0xB6A7C4", Offset = "0xB6A7C4", VA = "0xB6A7C4")]
	public static extern void CSharp_AkAudioFormat_uBitsPerSample_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F10")]
	[Address(RVA = "0xB6A86C", Offset = "0xB6A86C", VA = "0xB6A86C")]
	public static extern uint CSharp_AkAudioFormat_uBitsPerSample_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F11")]
	[Address(RVA = "0xB6A904", Offset = "0xB6A904", VA = "0xB6A904")]
	public static extern void CSharp_AkAudioFormat_uBlockAlign_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F12")]
	[Address(RVA = "0xB6A9AC", Offset = "0xB6A9AC", VA = "0xB6A9AC")]
	public static extern uint CSharp_AkAudioFormat_uBlockAlign_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F13")]
	[Address(RVA = "0xB6AA44", Offset = "0xB6AA44", VA = "0xB6AA44")]
	public static extern void CSharp_AkAudioFormat_uTypeID_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F14")]
	[Address(RVA = "0xB6AAEC", Offset = "0xB6AAEC", VA = "0xB6AAEC")]
	public static extern uint CSharp_AkAudioFormat_uTypeID_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F15")]
	[Address(RVA = "0xB6AB84", Offset = "0xB6AB84", VA = "0xB6AB84")]
	public static extern void CSharp_AkAudioFormat_uInterleaveID_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F16")]
	[Address(RVA = "0xB6AC2C", Offset = "0xB6AC2C", VA = "0xB6AC2C")]
	public static extern uint CSharp_AkAudioFormat_uInterleaveID_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F17")]
	[Address(RVA = "0xB6ACC4", Offset = "0xB6ACC4", VA = "0xB6ACC4")]
	public static extern uint CSharp_AkAudioFormat_GetNumChannels(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F18")]
	[Address(RVA = "0xB6AD5C", Offset = "0xB6AD5C", VA = "0xB6AD5C")]
	public static extern uint CSharp_AkAudioFormat_GetBitsPerSample(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F19")]
	[Address(RVA = "0xB6ADF4", Offset = "0xB6ADF4", VA = "0xB6ADF4")]
	public static extern uint CSharp_AkAudioFormat_GetBlockAlign(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F1A")]
	[Address(RVA = "0xB6AE8C", Offset = "0xB6AE8C", VA = "0xB6AE8C")]
	public static extern uint CSharp_AkAudioFormat_GetTypeID(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F1B")]
	[Address(RVA = "0xB6AF24", Offset = "0xB6AF24", VA = "0xB6AF24")]
	public static extern uint CSharp_AkAudioFormat_GetInterleaveID(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F1C")]
	[Address(RVA = "0xB6AFBC", Offset = "0xB6AFBC", VA = "0xB6AFBC")]
	public static extern void CSharp_AkAudioFormat_SetAll(IntPtr jarg1, uint jarg2, IntPtr jarg3, uint jarg4, uint jarg5, uint jarg6, uint jarg7);

	[PreserveSig]
	[Token(Token = "0x6003F1D")]
	[Address(RVA = "0xB6B09C", Offset = "0xB6B09C", VA = "0xB6B09C")]
	public static extern bool CSharp_AkAudioFormat_IsChannelConfigSupported(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F1E")]
	[Address(RVA = "0xB6B13C", Offset = "0xB6B13C", VA = "0xB6B13C")]
	public static extern IntPtr CSharp_new_AkAudioFormat();

	[PreserveSig]
	[Token(Token = "0x6003F1F")]
	[Address(RVA = "0xB6B1C4", Offset = "0xB6B1C4", VA = "0xB6B1C4")]
	public static extern void CSharp_delete_AkAudioFormat(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F20")]
	[Address(RVA = "0xB6B25C", Offset = "0xB6B25C", VA = "0xB6B25C")]
	public static extern void CSharp_AkIterator_pItem_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F21")]
	[Address(RVA = "0xB6B304", Offset = "0xB6B304", VA = "0xB6B304")]
	public static extern IntPtr CSharp_AkIterator_pItem_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F22")]
	[Address(RVA = "0xB6B39C", Offset = "0xB6B39C", VA = "0xB6B39C")]
	public static extern IntPtr CSharp_AkIterator_NextIter(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F23")]
	[Address(RVA = "0xB6B434", Offset = "0xB6B434", VA = "0xB6B434")]
	public static extern IntPtr CSharp_AkIterator_PrevIter(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F24")]
	[Address(RVA = "0xB6B4CC", Offset = "0xB6B4CC", VA = "0xB6B4CC")]
	public static extern IntPtr CSharp_AkIterator_GetItem(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F25")]
	[Address(RVA = "0xB6B564", Offset = "0xB6B564", VA = "0xB6B564")]
	public static extern bool CSharp_AkIterator_IsEqualTo(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F26")]
	[Address(RVA = "0xB6B614", Offset = "0xB6B614", VA = "0xB6B614")]
	public static extern bool CSharp_AkIterator_IsDifferentFrom(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F27")]
	[Address(RVA = "0xB6B6C4", Offset = "0xB6B6C4", VA = "0xB6B6C4")]
	public static extern IntPtr CSharp_new_AkIterator();

	[PreserveSig]
	[Token(Token = "0x6003F28")]
	[Address(RVA = "0xB6B74C", Offset = "0xB6B74C", VA = "0xB6B74C")]
	public static extern void CSharp_delete_AkIterator(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F29")]
	[Address(RVA = "0xB6B7E4", Offset = "0xB6B7E4", VA = "0xB6B7E4")]
	public static extern int CSharp__ArrayPoolDefault_Get();

	[PreserveSig]
	[Token(Token = "0x6003F2A")]
	[Address(RVA = "0xB6B86C", Offset = "0xB6B86C", VA = "0xB6B86C")]
	public static extern IntPtr CSharp_new__ArrayPoolDefault();

	[PreserveSig]
	[Token(Token = "0x6003F2B")]
	[Address(RVA = "0xB6B8F4", Offset = "0xB6B8F4", VA = "0xB6B8F4")]
	public static extern void CSharp_delete__ArrayPoolDefault(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F2C")]
	[Address(RVA = "0xB6B98C", Offset = "0xB6B98C", VA = "0xB6B98C")]
	public static extern int CSharp__ArrayPoolLEngineDefault_Get();

	[PreserveSig]
	[Token(Token = "0x6003F2D")]
	[Address(RVA = "0xB6BA14", Offset = "0xB6BA14", VA = "0xB6BA14")]
	public static extern IntPtr CSharp_new__ArrayPoolLEngineDefault();

	[PreserveSig]
	[Token(Token = "0x6003F2E")]
	[Address(RVA = "0xB6BA9C", Offset = "0xB6BA9C", VA = "0xB6BA9C")]
	public static extern void CSharp_delete__ArrayPoolLEngineDefault(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F2F")]
	[Address(RVA = "0xB3E0D8", Offset = "0xB3E0D8", VA = "0xB3E0D8")]
	public static extern IntPtr CSharp_new_AkPlaylistItem__SWIG_0();

	[PreserveSig]
	[Token(Token = "0x6003F30")]
	[Address(RVA = "0xB3E224", Offset = "0xB3E224", VA = "0xB3E224")]
	public static extern IntPtr CSharp_new_AkPlaylistItem__SWIG_1(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F31")]
	[Address(RVA = "0xB3E460", Offset = "0xB3E460", VA = "0xB3E460")]
	public static extern void CSharp_delete_AkPlaylistItem(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F32")]
	[Address(RVA = "0xB3E5D8", Offset = "0xB3E5D8", VA = "0xB3E5D8")]
	public static extern IntPtr CSharp_AkPlaylistItem_Assign(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F33")]
	[Address(RVA = "0xB3E72C", Offset = "0xB3E72C", VA = "0xB3E72C")]
	public static extern bool CSharp_AkPlaylistItem_IsEqualTo(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F34")]
	[Address(RVA = "0xB3E874", Offset = "0xB3E874", VA = "0xB3E874")]
	public static extern int CSharp_AkPlaylistItem_SetExternalSources(IntPtr jarg1, uint jarg2, IntPtr jarg3);

	[PreserveSig]
	[Token(Token = "0x6003F35")]
	[Address(RVA = "0xB3E99C", Offset = "0xB3E99C", VA = "0xB3E99C")]
	public static extern void CSharp_AkPlaylistItem_audioNodeID_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F36")]
	[Address(RVA = "0xB3EAAC", Offset = "0xB3EAAC", VA = "0xB3EAAC")]
	public static extern uint CSharp_AkPlaylistItem_audioNodeID_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F37")]
	[Address(RVA = "0xB3EBBC", Offset = "0xB3EBBC", VA = "0xB3EBBC")]
	public static extern void CSharp_AkPlaylistItem_msDelay_set(IntPtr jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F38")]
	[Address(RVA = "0xB3ECCC", Offset = "0xB3ECCC", VA = "0xB3ECCC")]
	public static extern int CSharp_AkPlaylistItem_msDelay_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F39")]
	[Address(RVA = "0xB3EDDC", Offset = "0xB3EDDC", VA = "0xB3EDDC")]
	public static extern void CSharp_AkPlaylistItem_pCustomInfo_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F3A")]
	[Address(RVA = "0xB3EEEC", Offset = "0xB3EEEC", VA = "0xB3EEEC")]
	public static extern IntPtr CSharp_AkPlaylistItem_pCustomInfo_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F3B")]
	[Address(RVA = "0xB3BE10", Offset = "0xB3BE10", VA = "0xB3BE10")]
	public static extern IntPtr CSharp_new_AkPlaylistArray();

	[PreserveSig]
	[Token(Token = "0x6003F3C")]
	[Address(RVA = "0xB3BEE8", Offset = "0xB3BEE8", VA = "0xB3BEE8")]
	public static extern void CSharp_delete_AkPlaylistArray(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F3D")]
	[Address(RVA = "0xB3C01C", Offset = "0xB3C01C", VA = "0xB3C01C")]
	public static extern IntPtr CSharp_AkPlaylistArray_Begin(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F3E")]
	[Address(RVA = "0xB3C150", Offset = "0xB3C150", VA = "0xB3C150")]
	public static extern IntPtr CSharp_AkPlaylistArray_End(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F3F")]
	[Address(RVA = "0xB3C318", Offset = "0xB3C318", VA = "0xB3C318")]
	public static extern IntPtr CSharp_AkPlaylistArray_FindEx(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F40")]
	[Address(RVA = "0xB3C484", Offset = "0xB3C484", VA = "0xB3C484")]
	public static extern IntPtr CSharp_AkPlaylistArray_Erase__SWIG_0(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F41")]
	[Address(RVA = "0xB3C5A4", Offset = "0xB3C5A4", VA = "0xB3C5A4")]
	public static extern void CSharp_AkPlaylistArray_Erase__SWIG_1(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F42")]
	[Address(RVA = "0xB3C710", Offset = "0xB3C710", VA = "0xB3C710")]
	public static extern IntPtr CSharp_AkPlaylistArray_EraseSwap(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F43")]
	[Address(RVA = "0xB3C830", Offset = "0xB3C830", VA = "0xB3C830")]
	public static extern int CSharp_AkPlaylistArray_Reserve(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F44")]
	[Address(RVA = "0xB3C940", Offset = "0xB3C940", VA = "0xB3C940")]
	public static extern uint CSharp_AkPlaylistArray_Reserved(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F45")]
	[Address(RVA = "0xB3CA40", Offset = "0xB3CA40", VA = "0xB3CA40")]
	public static extern void CSharp_AkPlaylistArray_Term(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F46")]
	[Address(RVA = "0xB3CB40", Offset = "0xB3CB40", VA = "0xB3CB40")]
	public static extern uint CSharp_AkPlaylistArray_Length(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F47")]
	[Address(RVA = "0xB3CC40", Offset = "0xB3CC40", VA = "0xB3CC40")]
	public static extern bool CSharp_AkPlaylistArray_IsEmpty(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F48")]
	[Address(RVA = "0xB3CDDC", Offset = "0xB3CDDC", VA = "0xB3CDDC")]
	public static extern IntPtr CSharp_AkPlaylistArray_Exists(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F49")]
	[Address(RVA = "0xB3CF7C", Offset = "0xB3CF7C", VA = "0xB3CF7C")]
	public static extern IntPtr CSharp_AkPlaylistArray_AddLast__SWIG_0(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F4A")]
	[Address(RVA = "0xB3D110", Offset = "0xB3D110", VA = "0xB3D110")]
	public static extern IntPtr CSharp_AkPlaylistArray_AddLast__SWIG_1(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F4B")]
	[Address(RVA = "0xB3D254", Offset = "0xB3D254", VA = "0xB3D254")]
	public static extern IntPtr CSharp_AkPlaylistArray_Last(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F4C")]
	[Address(RVA = "0xB3D354", Offset = "0xB3D354", VA = "0xB3D354")]
	public static extern void CSharp_AkPlaylistArray_RemoveLast(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F4D")]
	[Address(RVA = "0xB3D498", Offset = "0xB3D498", VA = "0xB3D498")]
	public static extern int CSharp_AkPlaylistArray_Remove(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F4E")]
	[Address(RVA = "0xB3D5EC", Offset = "0xB3D5EC", VA = "0xB3D5EC")]
	public static extern int CSharp_AkPlaylistArray_RemoveSwap(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F4F")]
	[Address(RVA = "0xB3D6FC", Offset = "0xB3D6FC", VA = "0xB3D6FC")]
	public static extern void CSharp_AkPlaylistArray_RemoveAll(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F50")]
	[Address(RVA = "0xB3D840", Offset = "0xB3D840", VA = "0xB3D840")]
	public static extern IntPtr CSharp_AkPlaylistArray_ItemAtIndex(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F51")]
	[Address(RVA = "0xB3D9B0", Offset = "0xB3D9B0", VA = "0xB3D9B0")]
	public static extern IntPtr CSharp_AkPlaylistArray_Insert(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F52")]
	[Address(RVA = "0xB3DAD0", Offset = "0xB3DAD0", VA = "0xB3DAD0")]
	public static extern bool CSharp_AkPlaylistArray_GrowArray__SWIG_0(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F53")]
	[Address(RVA = "0xB3DBE8", Offset = "0xB3DBE8", VA = "0xB3DBE8")]
	public static extern bool CSharp_AkPlaylistArray_GrowArray__SWIG_1(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F54")]
	[Address(RVA = "0xB3DD00", Offset = "0xB3DD00", VA = "0xB3DD00")]
	public static extern bool CSharp_AkPlaylistArray_Resize(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F55")]
	[Address(RVA = "0xB3DE5C", Offset = "0xB3DE5C", VA = "0xB3DE5C")]
	public static extern void CSharp_AkPlaylistArray_Transfer(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F56")]
	[Address(RVA = "0xB3DFB0", Offset = "0xB3DFB0", VA = "0xB3DFB0")]
	public static extern int CSharp_AkPlaylistArray_Copy(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F57")]
	[Address(RVA = "0xB3B7B8", Offset = "0xB3B7B8", VA = "0xB3B7B8")]
	public static extern int CSharp_AkPlaylist_Enqueue__SWIG_0(IntPtr jarg1, uint jarg2, int jarg3, IntPtr jarg4, uint jarg5, IntPtr jarg6);

	[PreserveSig]
	[Token(Token = "0x6003F58")]
	[Address(RVA = "0xB3B928", Offset = "0xB3B928", VA = "0xB3B928")]
	public static extern int CSharp_AkPlaylist_Enqueue__SWIG_1(IntPtr jarg1, uint jarg2, int jarg3, IntPtr jarg4, uint jarg5);

	[PreserveSig]
	[Token(Token = "0x6003F59")]
	[Address(RVA = "0xB3BA80", Offset = "0xB3BA80", VA = "0xB3BA80")]
	public static extern int CSharp_AkPlaylist_Enqueue__SWIG_2(IntPtr jarg1, uint jarg2, int jarg3, IntPtr jarg4);

	[PreserveSig]
	[Token(Token = "0x6003F5A")]
	[Address(RVA = "0xB3BBC0", Offset = "0xB3BBC0", VA = "0xB3BBC0")]
	public static extern int CSharp_AkPlaylist_Enqueue__SWIG_3(IntPtr jarg1, uint jarg2, int jarg3);

	[PreserveSig]
	[Token(Token = "0x6003F5B")]
	[Address(RVA = "0xB3BCE8", Offset = "0xB3BCE8", VA = "0xB3BCE8")]
	public static extern int CSharp_AkPlaylist_Enqueue__SWIG_4(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F5C")]
	[Address(RVA = "0xB3B1E4", Offset = "0xB3B1E4", VA = "0xB3B1E4")]
	public static extern IntPtr CSharp_new_AkPlaylist();

	[PreserveSig]
	[Token(Token = "0x6003F5D")]
	[Address(RVA = "0xB3B55C", Offset = "0xB3B55C", VA = "0xB3B55C")]
	public static extern void CSharp_delete_AkPlaylist(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F5E")]
	[Address(RVA = "0xB4B478", Offset = "0xB4B478", VA = "0xB4B478")]
	public static extern uint CSharp_DynamicSequenceOpen__SWIG_0(ulong jarg1, uint jarg2, IntPtr jarg3, IntPtr jarg4, int jarg5);

	[PreserveSig]
	[Token(Token = "0x6003F5F")]
	[Address(RVA = "0xB4B6B8", Offset = "0xB4B6B8", VA = "0xB4B6B8")]
	public static extern uint CSharp_DynamicSequenceOpen__SWIG_1(ulong jarg1, uint jarg2, IntPtr jarg3, IntPtr jarg4);

	[PreserveSig]
	[Token(Token = "0x6003F60")]
	[Address(RVA = "0xB4B864", Offset = "0xB4B864", VA = "0xB4B864")]
	public static extern uint CSharp_DynamicSequenceOpen__SWIG_2(ulong jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F61")]
	[Address(RVA = "0xB4B9E8", Offset = "0xB4B9E8", VA = "0xB4B9E8")]
	public static extern uint CSharp_DynamicSequenceOpen__SWIG_3(ulong jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F62")]
	[Address(RVA = "0xB4BAE4", Offset = "0xB4BAE4", VA = "0xB4BAE4")]
	public static extern int CSharp_DynamicSequenceClose(uint jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F63")]
	[Address(RVA = "0xB4BBF8", Offset = "0xB4BBF8", VA = "0xB4BBF8")]
	public static extern int CSharp_DynamicSequencePlay__SWIG_0(uint jarg1, int jarg2, int jarg3);

	[PreserveSig]
	[Token(Token = "0x6003F64")]
	[Address(RVA = "0xB4BD1C", Offset = "0xB4BD1C", VA = "0xB4BD1C")]
	public static extern int CSharp_DynamicSequencePlay__SWIG_1(uint jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F65")]
	[Address(RVA = "0xB4BE28", Offset = "0xB4BE28", VA = "0xB4BE28")]
	public static extern int CSharp_DynamicSequencePlay__SWIG_2(uint jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F66")]
	[Address(RVA = "0xB4BF3C", Offset = "0xB4BF3C", VA = "0xB4BF3C")]
	public static extern int CSharp_DynamicSequencePause__SWIG_0(uint jarg1, int jarg2, int jarg3);

	[PreserveSig]
	[Token(Token = "0x6003F67")]
	[Address(RVA = "0xB4C060", Offset = "0xB4C060", VA = "0xB4C060")]
	public static extern int CSharp_DynamicSequencePause__SWIG_1(uint jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F68")]
	[Address(RVA = "0xB4C16C", Offset = "0xB4C16C", VA = "0xB4C16C")]
	public static extern int CSharp_DynamicSequencePause__SWIG_2(uint jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F69")]
	[Address(RVA = "0xB4C280", Offset = "0xB4C280", VA = "0xB4C280")]
	public static extern int CSharp_DynamicSequenceResume__SWIG_0(uint jarg1, int jarg2, int jarg3);

	[PreserveSig]
	[Token(Token = "0x6003F6A")]
	[Address(RVA = "0xB4C3A4", Offset = "0xB4C3A4", VA = "0xB4C3A4")]
	public static extern int CSharp_DynamicSequenceResume__SWIG_1(uint jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F6B")]
	[Address(RVA = "0xB4C4B0", Offset = "0xB4C4B0", VA = "0xB4C4B0")]
	public static extern int CSharp_DynamicSequenceResume__SWIG_2(uint jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F6C")]
	[Address(RVA = "0xB4C5C4", Offset = "0xB4C5C4", VA = "0xB4C5C4")]
	public static extern int CSharp_DynamicSequenceStop__SWIG_0(uint jarg1, int jarg2, int jarg3);

	[PreserveSig]
	[Token(Token = "0x6003F6D")]
	[Address(RVA = "0xB4C6E8", Offset = "0xB4C6E8", VA = "0xB4C6E8")]
	public static extern int CSharp_DynamicSequenceStop__SWIG_1(uint jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F6E")]
	[Address(RVA = "0xB4C7F4", Offset = "0xB4C7F4", VA = "0xB4C7F4")]
	public static extern int CSharp_DynamicSequenceStop__SWIG_2(uint jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F6F")]
	[Address(RVA = "0xB4C8F0", Offset = "0xB4C8F0", VA = "0xB4C8F0")]
	public static extern int CSharp_DynamicSequenceBreak(uint jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F70")]
	[Address(RVA = "0xB4CA04", Offset = "0xB4CA04", VA = "0xB4CA04")]
	public static extern int CSharp_DynamicSequenceGetPauseTimes(uint jarg1, out uint jarg2, out uint jarg3);

	[PreserveSig]
	[Token(Token = "0x6003F71")]
	[Address(RVA = "0xB4CB78", Offset = "0xB4CB78", VA = "0xB4CB78")]
	public static extern IntPtr CSharp_DynamicSequenceLockPlaylist(uint jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F72")]
	[Address(RVA = "0xB4CC74", Offset = "0xB4CC74", VA = "0xB4CC74")]
	public static extern int CSharp_DynamicSequenceUnlockPlaylist(uint jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F73")]
	[Address(RVA = "0xB38614", Offset = "0xB38614", VA = "0xB38614")]
	public static extern IntPtr CSharp_new_AkOutputSettings__SWIG_0();

	[PreserveSig]
	[Token(Token = "0x6003F74")]
	[Address(RVA = "0xB38764", Offset = "0xB38764", VA = "0xB38764")]
	public static extern IntPtr CSharp_new_AkOutputSettings__SWIG_1(string jarg1, uint jarg2, IntPtr jarg3, int jarg4);

	[PreserveSig]
	[Token(Token = "0x6003F75")]
	[Address(RVA = "0xB388FC", Offset = "0xB388FC", VA = "0xB388FC")]
	public static extern IntPtr CSharp_new_AkOutputSettings__SWIG_2(string jarg1, uint jarg2, IntPtr jarg3);

	[PreserveSig]
	[Token(Token = "0x6003F76")]
	[Address(RVA = "0xB38A5C", Offset = "0xB38A5C", VA = "0xB38A5C")]
	public static extern IntPtr CSharp_new_AkOutputSettings__SWIG_3(string jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F77")]
	[Address(RVA = "0xB38BAC", Offset = "0xB38BAC", VA = "0xB38BAC")]
	public static extern IntPtr CSharp_new_AkOutputSettings__SWIG_4(string jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F78")]
	[Address(RVA = "0xB38F60", Offset = "0xB38F60", VA = "0xB38F60")]
	public static extern void CSharp_AkOutputSettings_audioDeviceShareset_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F79")]
	[Address(RVA = "0xB39070", Offset = "0xB39070", VA = "0xB39070")]
	public static extern uint CSharp_AkOutputSettings_audioDeviceShareset_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F7A")]
	[Address(RVA = "0xB39180", Offset = "0xB39180", VA = "0xB39180")]
	public static extern void CSharp_AkOutputSettings_idDevice_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F7B")]
	[Address(RVA = "0xB39290", Offset = "0xB39290", VA = "0xB39290")]
	public static extern uint CSharp_AkOutputSettings_idDevice_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F7C")]
	[Address(RVA = "0xB393A0", Offset = "0xB393A0", VA = "0xB393A0")]
	public static extern void CSharp_AkOutputSettings_ePanningRule_set(IntPtr jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F7D")]
	[Address(RVA = "0xB394B0", Offset = "0xB394B0", VA = "0xB394B0")]
	public static extern int CSharp_AkOutputSettings_ePanningRule_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F7E")]
	[Address(RVA = "0xB395D8", Offset = "0xB395D8", VA = "0xB395D8")]
	public static extern void CSharp_AkOutputSettings_channelConfig_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F7F")]
	[Address(RVA = "0xB39738", Offset = "0xB39738", VA = "0xB39738")]
	public static extern IntPtr CSharp_AkOutputSettings_channelConfig_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F80")]
	[Address(RVA = "0xB38E50", Offset = "0xB38E50", VA = "0xB38E50")]
	public static extern void CSharp_delete_AkOutputSettings(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F81")]
	[Address(RVA = "0xB6BB34", Offset = "0xB6BB34", VA = "0xB6BB34")]
	public static extern void CSharp_AkInitSettings_pfnAssertHook_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F82")]
	[Address(RVA = "0xB6BBDC", Offset = "0xB6BBDC", VA = "0xB6BBDC")]
	public static extern IntPtr CSharp_AkInitSettings_pfnAssertHook_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F83")]
	[Address(RVA = "0xB6BC74", Offset = "0xB6BC74", VA = "0xB6BC74")]
	public static extern void CSharp_AkInitSettings_uMaxNumPaths_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F84")]
	[Address(RVA = "0xB6BD1C", Offset = "0xB6BD1C", VA = "0xB6BD1C")]
	public static extern uint CSharp_AkInitSettings_uMaxNumPaths_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F85")]
	[Address(RVA = "0xB6BDB4", Offset = "0xB6BDB4", VA = "0xB6BDB4")]
	public static extern void CSharp_AkInitSettings_uDefaultPoolSize_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F86")]
	[Address(RVA = "0xB6BE5C", Offset = "0xB6BE5C", VA = "0xB6BE5C")]
	public static extern uint CSharp_AkInitSettings_uDefaultPoolSize_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F87")]
	[Address(RVA = "0xB6BEF4", Offset = "0xB6BEF4", VA = "0xB6BEF4")]
	public static extern void CSharp_AkInitSettings_fDefaultPoolRatioThreshold_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F88")]
	[Address(RVA = "0xB6BF9C", Offset = "0xB6BF9C", VA = "0xB6BF9C")]
	public static extern float CSharp_AkInitSettings_fDefaultPoolRatioThreshold_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F89")]
	[Address(RVA = "0xB6C034", Offset = "0xB6C034", VA = "0xB6C034")]
	public static extern void CSharp_AkInitSettings_uCommandQueueSize_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F8A")]
	[Address(RVA = "0xB6C0DC", Offset = "0xB6C0DC", VA = "0xB6C0DC")]
	public static extern uint CSharp_AkInitSettings_uCommandQueueSize_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F8B")]
	[Address(RVA = "0xB6C174", Offset = "0xB6C174", VA = "0xB6C174")]
	public static extern void CSharp_AkInitSettings_uPrepareEventMemoryPoolID_set(IntPtr jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F8C")]
	[Address(RVA = "0xB6C21C", Offset = "0xB6C21C", VA = "0xB6C21C")]
	public static extern int CSharp_AkInitSettings_uPrepareEventMemoryPoolID_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F8D")]
	[Address(RVA = "0xB6C2B4", Offset = "0xB6C2B4", VA = "0xB6C2B4")]
	public static extern void CSharp_AkInitSettings_bEnableGameSyncPreparation_set(IntPtr jarg1, bool jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F8E")]
	[Address(RVA = "0xB6C35C", Offset = "0xB6C35C", VA = "0xB6C35C")]
	public static extern bool CSharp_AkInitSettings_bEnableGameSyncPreparation_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F8F")]
	[Address(RVA = "0xB6C3FC", Offset = "0xB6C3FC", VA = "0xB6C3FC")]
	public static extern void CSharp_AkInitSettings_uContinuousPlaybackLookAhead_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F90")]
	[Address(RVA = "0xB6C4A4", Offset = "0xB6C4A4", VA = "0xB6C4A4")]
	public static extern uint CSharp_AkInitSettings_uContinuousPlaybackLookAhead_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F91")]
	[Address(RVA = "0xB6C53C", Offset = "0xB6C53C", VA = "0xB6C53C")]
	public static extern void CSharp_AkInitSettings_uNumSamplesPerFrame_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F92")]
	[Address(RVA = "0xB6C5E4", Offset = "0xB6C5E4", VA = "0xB6C5E4")]
	public static extern uint CSharp_AkInitSettings_uNumSamplesPerFrame_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F93")]
	[Address(RVA = "0xB6C67C", Offset = "0xB6C67C", VA = "0xB6C67C")]
	public static extern void CSharp_AkInitSettings_uMonitorPoolSize_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F94")]
	[Address(RVA = "0xB6C724", Offset = "0xB6C724", VA = "0xB6C724")]
	public static extern uint CSharp_AkInitSettings_uMonitorPoolSize_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F95")]
	[Address(RVA = "0xB6C7BC", Offset = "0xB6C7BC", VA = "0xB6C7BC")]
	public static extern void CSharp_AkInitSettings_uMonitorQueuePoolSize_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F96")]
	[Address(RVA = "0xB6C864", Offset = "0xB6C864", VA = "0xB6C864")]
	public static extern uint CSharp_AkInitSettings_uMonitorQueuePoolSize_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F97")]
	[Address(RVA = "0xB6C8FC", Offset = "0xB6C8FC", VA = "0xB6C8FC")]
	public static extern void CSharp_AkInitSettings_settingsMainOutput_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F98")]
	[Address(RVA = "0xB6C9A4", Offset = "0xB6C9A4", VA = "0xB6C9A4")]
	public static extern IntPtr CSharp_AkInitSettings_settingsMainOutput_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F99")]
	[Address(RVA = "0xB6CA3C", Offset = "0xB6CA3C", VA = "0xB6CA3C")]
	public static extern void CSharp_AkInitSettings_uMaxHardwareTimeoutMs_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F9A")]
	[Address(RVA = "0xB6CAE4", Offset = "0xB6CAE4", VA = "0xB6CAE4")]
	public static extern uint CSharp_AkInitSettings_uMaxHardwareTimeoutMs_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F9B")]
	[Address(RVA = "0xB6CB7C", Offset = "0xB6CB7C", VA = "0xB6CB7C")]
	public static extern void CSharp_AkInitSettings_bUseSoundBankMgrThread_set(IntPtr jarg1, bool jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F9C")]
	[Address(RVA = "0xB6CC24", Offset = "0xB6CC24", VA = "0xB6CC24")]
	public static extern bool CSharp_AkInitSettings_bUseSoundBankMgrThread_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F9D")]
	[Address(RVA = "0xB6CCC4", Offset = "0xB6CCC4", VA = "0xB6CCC4")]
	public static extern void CSharp_AkInitSettings_bUseLEngineThread_set(IntPtr jarg1, bool jarg2);

	[PreserveSig]
	[Token(Token = "0x6003F9E")]
	[Address(RVA = "0xB6CD6C", Offset = "0xB6CD6C", VA = "0xB6CD6C")]
	public static extern bool CSharp_AkInitSettings_bUseLEngineThread_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003F9F")]
	[Address(RVA = "0xB6CE0C", Offset = "0xB6CE0C", VA = "0xB6CE0C")]
	public static extern void CSharp_AkInitSettings_szPluginDLLPath_set(IntPtr jarg1, string jarg2);

	[PreserveSig]
	[Token(Token = "0x6003FA0")]
	[Address(RVA = "0xB6CEC8", Offset = "0xB6CEC8", VA = "0xB6CEC8")]
	public static extern IntPtr CSharp_AkInitSettings_szPluginDLLPath_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FA1")]
	[Address(RVA = "0xB6CF60", Offset = "0xB6CF60", VA = "0xB6CF60")]
	public static extern IntPtr CSharp_new_AkInitSettings();

	[PreserveSig]
	[Token(Token = "0x6003FA2")]
	[Address(RVA = "0xB6CFE8", Offset = "0xB6CFE8", VA = "0xB6CFE8")]
	public static extern void CSharp_delete_AkInitSettings(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FA3")]
	[Address(RVA = "0xB6D080", Offset = "0xB6D080", VA = "0xB6D080")]
	public static extern void CSharp_AkSourceSettings_sourceID_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003FA4")]
	[Address(RVA = "0xB6D128", Offset = "0xB6D128", VA = "0xB6D128")]
	public static extern uint CSharp_AkSourceSettings_sourceID_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FA5")]
	[Address(RVA = "0xB6D1C0", Offset = "0xB6D1C0", VA = "0xB6D1C0")]
	public static extern void CSharp_AkSourceSettings_pMediaMemory_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6003FA6")]
	[Address(RVA = "0xB6D268", Offset = "0xB6D268", VA = "0xB6D268")]
	public static extern IntPtr CSharp_AkSourceSettings_pMediaMemory_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FA7")]
	[Address(RVA = "0xB6D300", Offset = "0xB6D300", VA = "0xB6D300")]
	public static extern void CSharp_AkSourceSettings_uMediaSize_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003FA8")]
	[Address(RVA = "0xB6D3A8", Offset = "0xB6D3A8", VA = "0xB6D3A8")]
	public static extern uint CSharp_AkSourceSettings_uMediaSize_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FA9")]
	[Address(RVA = "0xB6D440", Offset = "0xB6D440", VA = "0xB6D440")]
	public static extern IntPtr CSharp_new_AkSourceSettings();

	[PreserveSig]
	[Token(Token = "0x6003FAA")]
	[Address(RVA = "0xB6D4C8", Offset = "0xB6D4C8", VA = "0xB6D4C8")]
	public static extern void CSharp_delete_AkSourceSettings(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FAB")]
	[Address(RVA = "0xB6D560", Offset = "0xB6D560", VA = "0xB6D560")]
	public static extern void CSharp_AkAudioSettings_uNumSamplesPerFrame_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003FAC")]
	[Address(RVA = "0xB6D608", Offset = "0xB6D608", VA = "0xB6D608")]
	public static extern uint CSharp_AkAudioSettings_uNumSamplesPerFrame_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FAD")]
	[Address(RVA = "0xB6D6A0", Offset = "0xB6D6A0", VA = "0xB6D6A0")]
	public static extern void CSharp_AkAudioSettings_uNumSamplesPerSecond_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6003FAE")]
	[Address(RVA = "0xB6D748", Offset = "0xB6D748", VA = "0xB6D748")]
	public static extern uint CSharp_AkAudioSettings_uNumSamplesPerSecond_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FAF")]
	[Address(RVA = "0xB6D7E0", Offset = "0xB6D7E0", VA = "0xB6D7E0")]
	public static extern IntPtr CSharp_new_AkAudioSettings();

	[PreserveSig]
	[Token(Token = "0x6003FB0")]
	[Address(RVA = "0xB6D868", Offset = "0xB6D868", VA = "0xB6D868")]
	public static extern void CSharp_delete_AkAudioSettings(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FB1")]
	[Address(RVA = "0xB4CD68", Offset = "0xB4CD68", VA = "0xB4CD68")]
	public static extern bool CSharp_IsInitialized();

	[PreserveSig]
	[Token(Token = "0x6003FB2")]
	[Address(RVA = "0xB4CE74", Offset = "0xB4CE74", VA = "0xB4CE74")]
	public static extern int CSharp_GetAudioSettings(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FB3")]
	[Address(RVA = "0xB4CFA4", Offset = "0xB4CFA4", VA = "0xB4CFA4")]
	public static extern IntPtr CSharp_GetSpeakerConfiguration__SWIG_0(ulong jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FB4")]
	[Address(RVA = "0xB4D0CC", Offset = "0xB4D0CC", VA = "0xB4D0CC")]
	public static extern IntPtr CSharp_GetSpeakerConfiguration__SWIG_1();

	[PreserveSig]
	[Token(Token = "0x6003FB5")]
	[Address(RVA = "0xB4D1C8", Offset = "0xB4D1C8", VA = "0xB4D1C8")]
	public static extern int CSharp_GetPanningRule__SWIG_0(out int jarg1, ulong jarg2);

	[PreserveSig]
	[Token(Token = "0x6003FB6")]
	[Address(RVA = "0xB4D2E0", Offset = "0xB4D2E0", VA = "0xB4D2E0")]
	public static extern int CSharp_GetPanningRule__SWIG_1(out int jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FB7")]
	[Address(RVA = "0xB4D3F8", Offset = "0xB4D3F8", VA = "0xB4D3F8")]
	public static extern int CSharp_SetPanningRule__SWIG_0(int jarg1, ulong jarg2);

	[PreserveSig]
	[Token(Token = "0x6003FB8")]
	[Address(RVA = "0xB4D504", Offset = "0xB4D504", VA = "0xB4D504")]
	public static extern int CSharp_SetPanningRule__SWIG_1(int jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FB9")]
	[Address(RVA = "0xB4D628", Offset = "0xB4D628", VA = "0xB4D628")]
	public static extern int CSharp_GetSpeakerAngles__SWIG_0([In][Out] float[] jarg1, ref uint jarg2, out float jarg3, ulong jarg4);

	[PreserveSig]
	[Token(Token = "0x6003FBA")]
	[Address(RVA = "0xB4D778", Offset = "0xB4D778", VA = "0xB4D778")]
	public static extern int CSharp_GetSpeakerAngles__SWIG_1([In][Out] float[] jarg1, ref uint jarg2, out float jarg3);

	[PreserveSig]
	[Token(Token = "0x6003FBB")]
	[Address(RVA = "0xB4D8C8", Offset = "0xB4D8C8", VA = "0xB4D8C8")]
	public static extern int CSharp_SetSpeakerAngles__SWIG_0([In] float[] jarg1, uint jarg2, float jarg3, ulong jarg4);

	[PreserveSig]
	[Token(Token = "0x6003FBC")]
	[Address(RVA = "0xB4DA14", Offset = "0xB4DA14", VA = "0xB4DA14")]
	public static extern int CSharp_SetSpeakerAngles__SWIG_1([In] float[] jarg1, uint jarg2, float jarg3);

	[PreserveSig]
	[Token(Token = "0x6003FBD")]
	[Address(RVA = "0xB4DB40", Offset = "0xB4DB40", VA = "0xB4DB40")]
	public static extern int CSharp_SetVolumeThreshold(float jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FBE")]
	[Address(RVA = "0xB4DC40", Offset = "0xB4DC40", VA = "0xB4DC40")]
	public static extern int CSharp_SetMaxNumVoicesLimit(ushort jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FBF")]
	[Address(RVA = "0xB4DD3C", Offset = "0xB4DD3C", VA = "0xB4DD3C")]
	public static extern int CSharp_RenderAudio__SWIG_0(bool jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FC0")]
	[Address(RVA = "0xB4DE30", Offset = "0xB4DE30", VA = "0xB4DE30")]
	public static extern int CSharp_RenderAudio__SWIG_1();

	[PreserveSig]
	[Token(Token = "0x6003FC1")]
	[Address(RVA = "0xB4DF1C", Offset = "0xB4DF1C", VA = "0xB4DF1C")]
	public static extern int CSharp_RegisterPluginDLL(string jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FC2")]
	[Address(RVA = "0xB4E030", Offset = "0xB4E030", VA = "0xB4E030")]
	public static extern uint CSharp_GetIDFromString(string jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FC3")]
	[Address(RVA = "0xB4E2A0", Offset = "0xB4E2A0", VA = "0xB4E2A0")]
	public static extern uint CSharp_PostEvent__SWIG_0(uint jarg1, ulong jarg2, uint jarg3, IntPtr jarg4, IntPtr jarg5, uint jarg6, IntPtr jarg7, uint jarg8);

	[PreserveSig]
	[Token(Token = "0x6003FC4")]
	[Address(RVA = "0xB4E53C", Offset = "0xB4E53C", VA = "0xB4E53C")]
	public static extern uint CSharp_PostEvent__SWIG_1(uint jarg1, ulong jarg2, uint jarg3, IntPtr jarg4, IntPtr jarg5, uint jarg6, IntPtr jarg7);

	[PreserveSig]
	[Token(Token = "0x6003FC5")]
	[Address(RVA = "0xB4E7AC", Offset = "0xB4E7AC", VA = "0xB4E7AC")]
	public static extern uint CSharp_PostEvent__SWIG_2(uint jarg1, ulong jarg2, uint jarg3, IntPtr jarg4, IntPtr jarg5, uint jarg6);

	[PreserveSig]
	[Token(Token = "0x6003FC6")]
	[Address(RVA = "0xB4EA0C", Offset = "0xB4EA0C", VA = "0xB4EA0C")]
	public static extern uint CSharp_PostEvent__SWIG_3(uint jarg1, ulong jarg2, uint jarg3, IntPtr jarg4, IntPtr jarg5);

	[PreserveSig]
	[Token(Token = "0x6003FC7")]
	[Address(RVA = "0xB4EBC8", Offset = "0xB4EBC8", VA = "0xB4EBC8")]
	public static extern uint CSharp_PostEvent__SWIG_4(uint jarg1, ulong jarg2, uint jarg3);

	[PreserveSig]
	[Token(Token = "0x6003FC8")]
	[Address(RVA = "0xB4ED64", Offset = "0xB4ED64", VA = "0xB4ED64")]
	public static extern uint CSharp_PostEvent__SWIG_5(uint jarg1, ulong jarg2);

	[PreserveSig]
	[Token(Token = "0x6003FC9")]
	[Address(RVA = "0xB4EFCC", Offset = "0xB4EFCC", VA = "0xB4EFCC")]
	public static extern uint CSharp_PostEvent__SWIG_6(string jarg1, ulong jarg2, uint jarg3, IntPtr jarg4, IntPtr jarg5, uint jarg6, IntPtr jarg7, uint jarg8);

	[PreserveSig]
	[Token(Token = "0x6003FCA")]
	[Address(RVA = "0xB4F28C", Offset = "0xB4F28C", VA = "0xB4F28C")]
	public static extern uint CSharp_PostEvent__SWIG_7(string jarg1, ulong jarg2, uint jarg3, IntPtr jarg4, IntPtr jarg5, uint jarg6, IntPtr jarg7);

	[PreserveSig]
	[Token(Token = "0x6003FCB")]
	[Address(RVA = "0xB4F514", Offset = "0xB4F514", VA = "0xB4F514")]
	public static extern uint CSharp_PostEvent__SWIG_8(string jarg1, ulong jarg2, uint jarg3, IntPtr jarg4, IntPtr jarg5, uint jarg6);

	[PreserveSig]
	[Token(Token = "0x6003FCC")]
	[Address(RVA = "0xB4F78C", Offset = "0xB4F78C", VA = "0xB4F78C")]
	public static extern uint CSharp_PostEvent__SWIG_9(string jarg1, ulong jarg2, uint jarg3, IntPtr jarg4, IntPtr jarg5);

	[PreserveSig]
	[Token(Token = "0x6003FCD")]
	[Address(RVA = "0xB4F960", Offset = "0xB4F960", VA = "0xB4F960")]
	public static extern uint CSharp_PostEvent__SWIG_10(string jarg1, ulong jarg2, uint jarg3);

	[PreserveSig]
	[Token(Token = "0x6003FCE")]
	[Address(RVA = "0xB4FB14", Offset = "0xB4FB14", VA = "0xB4FB14")]
	public static extern uint CSharp_PostEvent__SWIG_11(string jarg1, ulong jarg2);

	[PreserveSig]
	[Token(Token = "0x6003FCF")]
	[Address(RVA = "0xB4FCB0", Offset = "0xB4FCB0", VA = "0xB4FCB0")]
	public static extern int CSharp_ExecuteActionOnEvent__SWIG_0(uint jarg1, int jarg2, ulong jarg3, int jarg4, int jarg5, uint jarg6);

	[PreserveSig]
	[Token(Token = "0x6003FD0")]
	[Address(RVA = "0xB4FE54", Offset = "0xB4FE54", VA = "0xB4FE54")]
	public static extern int CSharp_ExecuteActionOnEvent__SWIG_1(uint jarg1, int jarg2, ulong jarg3, int jarg4, int jarg5);

	[PreserveSig]
	[Token(Token = "0x6003FD1")]
	[Address(RVA = "0xB4FFE0", Offset = "0xB4FFE0", VA = "0xB4FFE0")]
	public static extern int CSharp_ExecuteActionOnEvent__SWIG_2(uint jarg1, int jarg2, ulong jarg3, int jarg4);

	[PreserveSig]
	[Token(Token = "0x6003FD2")]
	[Address(RVA = "0xB50154", Offset = "0xB50154", VA = "0xB50154")]
	public static extern int CSharp_ExecuteActionOnEvent__SWIG_3(uint jarg1, int jarg2, ulong jarg3);

	[PreserveSig]
	[Token(Token = "0x6003FD3")]
	[Address(RVA = "0xB50278", Offset = "0xB50278", VA = "0xB50278")]
	public static extern int CSharp_ExecuteActionOnEvent__SWIG_4(uint jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x6003FD4")]
	[Address(RVA = "0xB503FC", Offset = "0xB503FC", VA = "0xB503FC")]
	public static extern int CSharp_ExecuteActionOnEvent__SWIG_5(string jarg1, int jarg2, ulong jarg3, int jarg4, int jarg5, uint jarg6);

	[PreserveSig]
	[Token(Token = "0x6003FD5")]
	[Address(RVA = "0xB505B8", Offset = "0xB505B8", VA = "0xB505B8")]
	public static extern int CSharp_ExecuteActionOnEvent__SWIG_6(string jarg1, int jarg2, ulong jarg3, int jarg4, int jarg5);

	[PreserveSig]
	[Token(Token = "0x6003FD6")]
	[Address(RVA = "0xB5075C", Offset = "0xB5075C", VA = "0xB5075C")]
	public static extern int CSharp_ExecuteActionOnEvent__SWIG_7(string jarg1, int jarg2, ulong jarg3, int jarg4);

	[PreserveSig]
	[Token(Token = "0x6003FD7")]
	[Address(RVA = "0xB508E8", Offset = "0xB508E8", VA = "0xB508E8")]
	public static extern int CSharp_ExecuteActionOnEvent__SWIG_8(string jarg1, int jarg2, ulong jarg3);

	[PreserveSig]
	[Token(Token = "0x6003FD8")]
	[Address(RVA = "0xB50A24", Offset = "0xB50A24", VA = "0xB50A24")]
	public static extern int CSharp_ExecuteActionOnEvent__SWIG_9(string jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x6003FD9")]
	[Address(RVA = "0xB50BB4", Offset = "0xB50BB4", VA = "0xB50BB4")]
	public static extern int CSharp_PostMIDIOnEvent(uint jarg1, ulong jarg2, IntPtr jarg3, ushort jarg4);

	[PreserveSig]
	[Token(Token = "0x6003FDA")]
	[Address(RVA = "0xB50D20", Offset = "0xB50D20", VA = "0xB50D20")]
	public static extern int CSharp_StopMIDIOnEvent__SWIG_0(uint jarg1, ulong jarg2);

	[PreserveSig]
	[Token(Token = "0x6003FDB")]
	[Address(RVA = "0xB50E2C", Offset = "0xB50E2C", VA = "0xB50E2C")]
	public static extern int CSharp_StopMIDIOnEvent__SWIG_1(uint jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FDC")]
	[Address(RVA = "0xB50F20", Offset = "0xB50F20", VA = "0xB50F20")]
	public static extern int CSharp_StopMIDIOnEvent__SWIG_2();

	[PreserveSig]
	[Token(Token = "0x6003FDD")]
	[Address(RVA = "0xB51024", Offset = "0xB51024", VA = "0xB51024")]
	public static extern int CSharp_PinEventInStreamCache__SWIG_0(uint jarg1, sbyte jarg2, sbyte jarg3);

	[PreserveSig]
	[Token(Token = "0x6003FDE")]
	[Address(RVA = "0xB51150", Offset = "0xB51150", VA = "0xB51150")]
	public static extern int CSharp_PinEventInStreamCache__SWIG_1(string jarg1, sbyte jarg2, sbyte jarg3);

	[PreserveSig]
	[Token(Token = "0x6003FDF")]
	[Address(RVA = "0xB5127C", Offset = "0xB5127C", VA = "0xB5127C")]
	public static extern int CSharp_UnpinEventInStreamCache__SWIG_0(uint jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FE0")]
	[Address(RVA = "0xB51378", Offset = "0xB51378", VA = "0xB51378")]
	public static extern int CSharp_UnpinEventInStreamCache__SWIG_1(string jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FE1")]
	[Address(RVA = "0xB514A4", Offset = "0xB514A4", VA = "0xB514A4")]
	public static extern int CSharp_GetBufferStatusForPinnedEvent__SWIG_0(uint jarg1, out float jarg2, out int jarg3);

	[PreserveSig]
	[Token(Token = "0x6003FE2")]
	[Address(RVA = "0xB515E4", Offset = "0xB515E4", VA = "0xB515E4")]
	public static extern int CSharp_GetBufferStatusForPinnedEvent__SWIG_1(string jarg1, out float jarg2, out int jarg3);

	[PreserveSig]
	[Token(Token = "0x6003FE3")]
	[Address(RVA = "0xB5178C", Offset = "0xB5178C", VA = "0xB5178C")]
	public static extern int CSharp_SeekOnEvent__SWIG_0(uint jarg1, ulong jarg2, int jarg3, bool jarg4, uint jarg5);

	[PreserveSig]
	[Token(Token = "0x6003FE4")]
	[Address(RVA = "0xB51918", Offset = "0xB51918", VA = "0xB51918")]
	public static extern int CSharp_SeekOnEvent__SWIG_1(uint jarg1, ulong jarg2, int jarg3, bool jarg4);

	[PreserveSig]
	[Token(Token = "0x6003FE5")]
	[Address(RVA = "0xB51A8C", Offset = "0xB51A8C", VA = "0xB51A8C")]
	public static extern int CSharp_SeekOnEvent__SWIG_2(uint jarg1, ulong jarg2, int jarg3);

	[PreserveSig]
	[Token(Token = "0x6003FE6")]
	[Address(RVA = "0xB51C08", Offset = "0xB51C08", VA = "0xB51C08")]
	public static extern int CSharp_SeekOnEvent__SWIG_3(string jarg1, ulong jarg2, int jarg3, bool jarg4, uint jarg5);

	[PreserveSig]
	[Token(Token = "0x6003FE7")]
	[Address(RVA = "0xB51DAC", Offset = "0xB51DAC", VA = "0xB51DAC")]
	public static extern int CSharp_SeekOnEvent__SWIG_4(string jarg1, ulong jarg2, int jarg3, bool jarg4);

	[PreserveSig]
	[Token(Token = "0x6003FE8")]
	[Address(RVA = "0xB51F38", Offset = "0xB51F38", VA = "0xB51F38")]
	public static extern int CSharp_SeekOnEvent__SWIG_5(string jarg1, ulong jarg2, int jarg3);

	[PreserveSig]
	[Token(Token = "0x6003FE9")]
	[Address(RVA = "0xB520D4", Offset = "0xB520D4", VA = "0xB520D4")]
	public static extern int CSharp_SeekOnEvent__SWIG_6(uint jarg1, ulong jarg2, float jarg3, bool jarg4, uint jarg5);

	[PreserveSig]
	[Token(Token = "0x6003FEA")]
	[Address(RVA = "0xB52268", Offset = "0xB52268", VA = "0xB52268")]
	public static extern int CSharp_SeekOnEvent__SWIG_7(uint jarg1, ulong jarg2, float jarg3, bool jarg4);

	[PreserveSig]
	[Token(Token = "0x6003FEB")]
	[Address(RVA = "0xB523E4", Offset = "0xB523E4", VA = "0xB523E4")]
	public static extern int CSharp_SeekOnEvent__SWIG_8(uint jarg1, ulong jarg2, float jarg3);

	[PreserveSig]
	[Token(Token = "0x6003FEC")]
	[Address(RVA = "0xB52570", Offset = "0xB52570", VA = "0xB52570")]
	public static extern int CSharp_SeekOnEvent__SWIG_9(string jarg1, ulong jarg2, float jarg3, bool jarg4, uint jarg5);

	[PreserveSig]
	[Token(Token = "0x6003FED")]
	[Address(RVA = "0xB5271C", Offset = "0xB5271C", VA = "0xB5271C")]
	public static extern int CSharp_SeekOnEvent__SWIG_10(string jarg1, ulong jarg2, float jarg3, bool jarg4);

	[PreserveSig]
	[Token(Token = "0x6003FEE")]
	[Address(RVA = "0xB528B0", Offset = "0xB528B0", VA = "0xB528B0")]
	public static extern int CSharp_SeekOnEvent__SWIG_11(string jarg1, ulong jarg2, float jarg3);

	[PreserveSig]
	[Token(Token = "0x6003FEF")]
	[Address(RVA = "0xB6D900", Offset = "0xB6D900", VA = "0xB6D900")]
	public static extern void CSharp_CancelEventCallbackCookie(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FF0")]
	[Address(RVA = "0xB52A88", Offset = "0xB52A88", VA = "0xB52A88")]
	public static extern void CSharp_CancelEventCallbackGameObject(ulong jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FF1")]
	[Address(RVA = "0xB6D998", Offset = "0xB6D998", VA = "0xB6D998")]
	public static extern void CSharp_CancelEventCallback(uint jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FF2")]
	[Address(RVA = "0xB52C08", Offset = "0xB52C08", VA = "0xB52C08")]
	public static extern int CSharp_GetSourcePlayPosition__SWIG_0(uint jarg1, out int jarg2, bool jarg3);

	[PreserveSig]
	[Token(Token = "0x6003FF3")]
	[Address(RVA = "0xB52D38", Offset = "0xB52D38", VA = "0xB52D38")]
	public static extern int CSharp_GetSourcePlayPosition__SWIG_1(uint jarg1, out int jarg2);

	[PreserveSig]
	[Token(Token = "0x6003FF4")]
	[Address(RVA = "0xB52E68", Offset = "0xB52E68", VA = "0xB52E68")]
	public static extern int CSharp_GetSourceStreamBuffering(uint jarg1, out int jarg2, out int jarg3);

	[PreserveSig]
	[Token(Token = "0x6003FF5")]
	[Address(RVA = "0xB52FC8", Offset = "0xB52FC8", VA = "0xB52FC8")]
	public static extern void CSharp_StopAll__SWIG_0(ulong jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FF6")]
	[Address(RVA = "0xB530BC", Offset = "0xB530BC", VA = "0xB530BC")]
	public static extern void CSharp_StopAll__SWIG_1();

	[PreserveSig]
	[Token(Token = "0x6003FF7")]
	[Address(RVA = "0xB531C0", Offset = "0xB531C0", VA = "0xB531C0")]
	public static extern void CSharp_StopPlayingID__SWIG_0(uint jarg1, int jarg2, int jarg3);

	[PreserveSig]
	[Token(Token = "0x6003FF8")]
	[Address(RVA = "0xB532E4", Offset = "0xB532E4", VA = "0xB532E4")]
	public static extern void CSharp_StopPlayingID__SWIG_1(uint jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x6003FF9")]
	[Address(RVA = "0xB533F0", Offset = "0xB533F0", VA = "0xB533F0")]
	public static extern void CSharp_StopPlayingID__SWIG_2(uint jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FFA")]
	[Address(RVA = "0xB534EC", Offset = "0xB534EC", VA = "0xB534EC")]
	public static extern void CSharp_SetRandomSeed(uint jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FFB")]
	[Address(RVA = "0xB535E8", Offset = "0xB535E8", VA = "0xB535E8")]
	public static extern void CSharp_MuteBackgroundMusic(bool jarg1);

	[PreserveSig]
	[Token(Token = "0x6003FFC")]
	[Address(RVA = "0xB536DC", Offset = "0xB536DC", VA = "0xB536DC")]
	public static extern bool CSharp_GetBackgroundMusicMute();

	[PreserveSig]
	[Token(Token = "0x6003FFD")]
	[Address(RVA = "0xB53850", Offset = "0xB53850", VA = "0xB53850")]
	public static extern int CSharp_SendPluginCustomGameData(uint jarg1, ulong jarg2, int jarg3, uint jarg4, uint jarg5, IntPtr jarg6, uint jarg7);

	[PreserveSig]
	[Token(Token = "0x6003FFE")]
	[Address(RVA = "0xB5398C", Offset = "0xB5398C", VA = "0xB5398C")]
	public static extern int CSharp_UnregisterAllGameObj();

	[PreserveSig]
	[Token(Token = "0x6003FFF")]
	[Address(RVA = "0xB53AD8", Offset = "0xB53AD8", VA = "0xB53AD8")]
	public static extern int CSharp_SetMultiplePositions__SWIG_0(ulong jarg1, IntPtr jarg2, ushort jarg3, int jarg4);

	[PreserveSig]
	[Token(Token = "0x6004000")]
	[Address(RVA = "0xB53C4C", Offset = "0xB53C4C", VA = "0xB53C4C")]
	public static extern int CSharp_SetMultiplePositions__SWIG_1(ulong jarg1, IntPtr jarg2, ushort jarg3);

	[PreserveSig]
	[Token(Token = "0x6004001")]
	[Address(RVA = "0xB53DC0", Offset = "0xB53DC0", VA = "0xB53DC0")]
	public static extern int CSharp_SetMultiplePositions__SWIG_2(ulong jarg1, IntPtr jarg2, ushort jarg3, int jarg4);

	[PreserveSig]
	[Token(Token = "0x6004002")]
	[Address(RVA = "0xB53F34", Offset = "0xB53F34", VA = "0xB53F34")]
	public static extern int CSharp_SetMultiplePositions__SWIG_3(ulong jarg1, IntPtr jarg2, ushort jarg3);

	[PreserveSig]
	[Token(Token = "0x6004003")]
	[Address(RVA = "0xB54088", Offset = "0xB54088", VA = "0xB54088")]
	public static extern int CSharp_SetScalingFactor(ulong jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6004004")]
	[Address(RVA = "0xB5418C", Offset = "0xB5418C", VA = "0xB5418C")]
	public static extern int CSharp_ClearBanks();

	[PreserveSig]
	[Token(Token = "0x6004005")]
	[Address(RVA = "0xB54288", Offset = "0xB54288", VA = "0xB54288")]
	public static extern int CSharp_SetBankLoadIOSettings(float jarg1, sbyte jarg2);

	[PreserveSig]
	[Token(Token = "0x6004006")]
	[Address(RVA = "0xB543AC", Offset = "0xB543AC", VA = "0xB543AC")]
	public static extern int CSharp_LoadBank__SWIG_0(string jarg1, int jarg2, out uint jarg3);

	[PreserveSig]
	[Token(Token = "0x6004007")]
	[Address(RVA = "0xB544F4", Offset = "0xB544F4", VA = "0xB544F4")]
	public static extern int CSharp_LoadBank__SWIG_1(uint jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x6004008")]
	[Address(RVA = "0xB54618", Offset = "0xB54618", VA = "0xB54618")]
	public static extern int CSharp_LoadBank__SWIG_2(IntPtr jarg1, uint jarg2, out uint jarg3);

	[PreserveSig]
	[Token(Token = "0x6004009")]
	[Address(RVA = "0xB54760", Offset = "0xB54760", VA = "0xB54760")]
	public static extern int CSharp_LoadBank__SWIG_3(IntPtr jarg1, uint jarg2, int jarg3, out uint jarg4);

	[PreserveSig]
	[Token(Token = "0x600400A")]
	[Address(RVA = "0xB54910", Offset = "0xB54910", VA = "0xB54910")]
	public static extern int CSharp_LoadBank__SWIG_4(string jarg1, IntPtr jarg2, IntPtr jarg3, int jarg4, out uint jarg5);

	[PreserveSig]
	[Token(Token = "0x600400B")]
	[Address(RVA = "0xB54AD8", Offset = "0xB54AD8", VA = "0xB54AD8")]
	public static extern int CSharp_LoadBank__SWIG_5(uint jarg1, IntPtr jarg2, IntPtr jarg3, int jarg4);

	[PreserveSig]
	[Token(Token = "0x600400C")]
	[Address(RVA = "0xB54C7C", Offset = "0xB54C7C", VA = "0xB54C7C")]
	public static extern int CSharp_LoadBank__SWIG_6(IntPtr jarg1, uint jarg2, IntPtr jarg3, IntPtr jarg4, out uint jarg5);

	[PreserveSig]
	[Token(Token = "0x600400D")]
	[Address(RVA = "0xB54E44", Offset = "0xB54E44", VA = "0xB54E44")]
	public static extern int CSharp_LoadBank__SWIG_7(IntPtr jarg1, uint jarg2, IntPtr jarg3, IntPtr jarg4, int jarg5, out uint jarg6);

	[PreserveSig]
	[Token(Token = "0x600400E")]
	[Address(RVA = "0xB54FA4", Offset = "0xB54FA4", VA = "0xB54FA4")]
	public static extern int CSharp_UnloadBank__SWIG_0(string jarg1, IntPtr jarg2, out int jarg3);

	[PreserveSig]
	[Token(Token = "0x600400F")]
	[Address(RVA = "0xB550EC", Offset = "0xB550EC", VA = "0xB550EC")]
	public static extern int CSharp_UnloadBank__SWIG_1(string jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6004010")]
	[Address(RVA = "0xB55228", Offset = "0xB55228", VA = "0xB55228")]
	public static extern int CSharp_UnloadBank__SWIG_2(uint jarg1, IntPtr jarg2, out int jarg3);

	[PreserveSig]
	[Token(Token = "0x6004011")]
	[Address(RVA = "0xB55358", Offset = "0xB55358", VA = "0xB55358")]
	public static extern int CSharp_UnloadBank__SWIG_3(uint jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6004012")]
	[Address(RVA = "0xB554DC", Offset = "0xB554DC", VA = "0xB554DC")]
	public static extern int CSharp_UnloadBank__SWIG_4(string jarg1, IntPtr jarg2, IntPtr jarg3, IntPtr jarg4);

	[PreserveSig]
	[Token(Token = "0x6004013")]
	[Address(RVA = "0xB55690", Offset = "0xB55690", VA = "0xB55690")]
	public static extern int CSharp_UnloadBank__SWIG_5(uint jarg1, IntPtr jarg2, IntPtr jarg3, IntPtr jarg4);

	[PreserveSig]
	[Token(Token = "0x6004014")]
	[Address(RVA = "0xB6DA30", Offset = "0xB6DA30", VA = "0xB6DA30")]
	public static extern void CSharp_CancelBankCallbackCookie(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004015")]
	[Address(RVA = "0xB55838", Offset = "0xB55838", VA = "0xB55838")]
	public static extern int CSharp_PrepareBank__SWIG_0(int jarg1, string jarg2, int jarg3);

	[PreserveSig]
	[Token(Token = "0x6004016")]
	[Address(RVA = "0xB55978", Offset = "0xB55978", VA = "0xB55978")]
	public static extern int CSharp_PrepareBank__SWIG_1(int jarg1, string jarg2);

	[PreserveSig]
	[Token(Token = "0x6004017")]
	[Address(RVA = "0xB55AB8", Offset = "0xB55AB8", VA = "0xB55AB8")]
	public static extern int CSharp_PrepareBank__SWIG_2(int jarg1, uint jarg2, int jarg3);

	[PreserveSig]
	[Token(Token = "0x6004018")]
	[Address(RVA = "0xB55BDC", Offset = "0xB55BDC", VA = "0xB55BDC")]
	public static extern int CSharp_PrepareBank__SWIG_3(int jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004019")]
	[Address(RVA = "0xB55D68", Offset = "0xB55D68", VA = "0xB55D68")]
	public static extern int CSharp_PrepareBank__SWIG_4(int jarg1, string jarg2, IntPtr jarg3, IntPtr jarg4, int jarg5);

	[PreserveSig]
	[Token(Token = "0x600401A")]
	[Address(RVA = "0xB55F28", Offset = "0xB55F28", VA = "0xB55F28")]
	public static extern int CSharp_PrepareBank__SWIG_5(int jarg1, string jarg2, IntPtr jarg3, IntPtr jarg4);

	[PreserveSig]
	[Token(Token = "0x600401B")]
	[Address(RVA = "0xB560E8", Offset = "0xB560E8", VA = "0xB560E8")]
	public static extern int CSharp_PrepareBank__SWIG_6(int jarg1, uint jarg2, IntPtr jarg3, IntPtr jarg4, int jarg5);

	[PreserveSig]
	[Token(Token = "0x600401C")]
	[Address(RVA = "0xB5628C", Offset = "0xB5628C", VA = "0xB5628C")]
	public static extern int CSharp_PrepareBank__SWIG_7(int jarg1, uint jarg2, IntPtr jarg3, IntPtr jarg4);

	[PreserveSig]
	[Token(Token = "0x600401D")]
	[Address(RVA = "0xB563A8", Offset = "0xB563A8", VA = "0xB563A8")]
	public static extern int CSharp_ClearPreparedEvents();

	[PreserveSig]
	[Token(Token = "0x600401E")]
	[Address(RVA = "0xB56750", Offset = "0xB56750", VA = "0xB56750")]
	public static extern int CSharp_PrepareEvent__SWIG_0(int jarg1, IntPtr jarg2, uint jarg3);

	[PreserveSig]
	[Token(Token = "0x600401F")]
	[Address(RVA = "0xB5687C", Offset = "0xB5687C", VA = "0xB5687C")]
	public static extern int CSharp_PrepareEvent__SWIG_1(int jarg1, [In] uint[] jarg2, uint jarg3);

	[PreserveSig]
	[Token(Token = "0x6004020")]
	[Address(RVA = "0xB56CB4", Offset = "0xB56CB4", VA = "0xB56CB4")]
	public static extern int CSharp_PrepareEvent__SWIG_2(int jarg1, IntPtr jarg2, uint jarg3, IntPtr jarg4, IntPtr jarg5);

	[PreserveSig]
	[Token(Token = "0x6004021")]
	[Address(RVA = "0xB56E60", Offset = "0xB56E60", VA = "0xB56E60")]
	public static extern int CSharp_PrepareEvent__SWIG_3(int jarg1, [In] uint[] jarg2, uint jarg3, IntPtr jarg4, IntPtr jarg5);

	[PreserveSig]
	[Token(Token = "0x6004022")]
	[Address(RVA = "0xB56FBC", Offset = "0xB56FBC", VA = "0xB56FBC")]
	public static extern int CSharp_SetMedia(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004023")]
	[Address(RVA = "0xB570F0", Offset = "0xB570F0", VA = "0xB570F0")]
	public static extern int CSharp_UnsetMedia(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004024")]
	[Address(RVA = "0xB574C8", Offset = "0xB574C8", VA = "0xB574C8")]
	public static extern int CSharp_PrepareGameSyncs__SWIG_0(int jarg1, int jarg2, string jarg3, IntPtr jarg4, uint jarg5);

	[PreserveSig]
	[Token(Token = "0x6004025")]
	[Address(RVA = "0xB57640", Offset = "0xB57640", VA = "0xB57640")]
	public static extern int CSharp_PrepareGameSyncs__SWIG_1(int jarg1, int jarg2, uint jarg3, [In] uint[] jarg4, uint jarg5);

	[PreserveSig]
	[Token(Token = "0x6004026")]
	[Address(RVA = "0xB57AA0", Offset = "0xB57AA0", VA = "0xB57AA0")]
	public static extern int CSharp_PrepareGameSyncs__SWIG_2(int jarg1, int jarg2, string jarg3, IntPtr jarg4, uint jarg5, IntPtr jarg6, IntPtr jarg7);

	[PreserveSig]
	[Token(Token = "0x6004027")]
	[Address(RVA = "0xB57C98", Offset = "0xB57C98", VA = "0xB57C98")]
	public static extern int CSharp_PrepareGameSyncs__SWIG_3(int jarg1, int jarg2, uint jarg3, [In] uint[] jarg4, uint jarg5, IntPtr jarg6, IntPtr jarg7);

	[PreserveSig]
	[Token(Token = "0x6004028")]
	[Address(RVA = "0xB57E44", Offset = "0xB57E44", VA = "0xB57E44")]
	public static extern int CSharp_AddListener(ulong jarg1, ulong jarg2);

	[PreserveSig]
	[Token(Token = "0x6004029")]
	[Address(RVA = "0xB57FB0", Offset = "0xB57FB0", VA = "0xB57FB0")]
	public static extern int CSharp_RemoveListener(ulong jarg1, ulong jarg2);

	[PreserveSig]
	[Token(Token = "0x600402A")]
	[Address(RVA = "0xB580F4", Offset = "0xB580F4", VA = "0xB580F4")]
	public static extern int CSharp_AddDefaultListener(ulong jarg1);

	[PreserveSig]
	[Token(Token = "0x600402B")]
	[Address(RVA = "0xB58228", Offset = "0xB58228", VA = "0xB58228")]
	public static extern int CSharp_RemoveDefaultListener(ulong jarg1);

	[PreserveSig]
	[Token(Token = "0x600402C")]
	[Address(RVA = "0xB5835C", Offset = "0xB5835C", VA = "0xB5835C")]
	public static extern int CSharp_ResetListenersToDefault(ulong jarg1);

	[PreserveSig]
	[Token(Token = "0x600402D")]
	[Address(RVA = "0xB584D0", Offset = "0xB584D0", VA = "0xB584D0")]
	public static extern int CSharp_SetListenerSpatialization__SWIG_0(ulong jarg1, bool jarg2, IntPtr jarg3, [In] float[] jarg4);

	[PreserveSig]
	[Token(Token = "0x600402E")]
	[Address(RVA = "0xB58664", Offset = "0xB58664", VA = "0xB58664")]
	public static extern int CSharp_SetListenerSpatialization__SWIG_1(ulong jarg1, bool jarg2, IntPtr jarg3);

	[PreserveSig]
	[Token(Token = "0x600402F")]
	[Address(RVA = "0xB587F0", Offset = "0xB587F0", VA = "0xB587F0")]
	public static extern int CSharp_SetRTPCValue__SWIG_0(uint jarg1, float jarg2, ulong jarg3, int jarg4, int jarg5, bool jarg6);

	[PreserveSig]
	[Token(Token = "0x6004030")]
	[Address(RVA = "0xB5899C", Offset = "0xB5899C", VA = "0xB5899C")]
	public static extern int CSharp_SetRTPCValue__SWIG_1(uint jarg1, float jarg2, ulong jarg3, int jarg4, int jarg5);

	[PreserveSig]
	[Token(Token = "0x6004031")]
	[Address(RVA = "0xB58B30", Offset = "0xB58B30", VA = "0xB58B30")]
	public static extern int CSharp_SetRTPCValue__SWIG_2(uint jarg1, float jarg2, ulong jarg3, int jarg4);

	[PreserveSig]
	[Token(Token = "0x6004032")]
	[Address(RVA = "0xB58CAC", Offset = "0xB58CAC", VA = "0xB58CAC")]
	public static extern int CSharp_SetRTPCValue__SWIG_3(uint jarg1, float jarg2, ulong jarg3);

	[PreserveSig]
	[Token(Token = "0x6004033")]
	[Address(RVA = "0xB58DD8", Offset = "0xB58DD8", VA = "0xB58DD8")]
	public static extern int CSharp_SetRTPCValue__SWIG_4(uint jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6004034")]
	[Address(RVA = "0xB58F5C", Offset = "0xB58F5C", VA = "0xB58F5C")]
	public static extern int CSharp_SetRTPCValue__SWIG_5(string jarg1, float jarg2, ulong jarg3, int jarg4, int jarg5, bool jarg6);

	[PreserveSig]
	[Token(Token = "0x6004035")]
	[Address(RVA = "0xB59120", Offset = "0xB59120", VA = "0xB59120")]
	public static extern int CSharp_SetRTPCValue__SWIG_6(string jarg1, float jarg2, ulong jarg3, int jarg4, int jarg5);

	[PreserveSig]
	[Token(Token = "0x6004036")]
	[Address(RVA = "0xB592CC", Offset = "0xB592CC", VA = "0xB592CC")]
	public static extern int CSharp_SetRTPCValue__SWIG_7(string jarg1, float jarg2, ulong jarg3, int jarg4);

	[PreserveSig]
	[Token(Token = "0x6004037")]
	[Address(RVA = "0xB59460", Offset = "0xB59460", VA = "0xB59460")]
	public static extern int CSharp_SetRTPCValue__SWIG_8(string jarg1, float jarg2, ulong jarg3);

	[PreserveSig]
	[Token(Token = "0x6004038")]
	[Address(RVA = "0xB595A4", Offset = "0xB595A4", VA = "0xB595A4")]
	public static extern int CSharp_SetRTPCValue__SWIG_9(string jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6004039")]
	[Address(RVA = "0xB59708", Offset = "0xB59708", VA = "0xB59708")]
	public static extern int CSharp_SetRTPCValueByPlayingID__SWIG_0(uint jarg1, float jarg2, uint jarg3, int jarg4, int jarg5, bool jarg6);

	[PreserveSig]
	[Token(Token = "0x600403A")]
	[Address(RVA = "0xB5987C", Offset = "0xB5987C", VA = "0xB5987C")]
	public static extern int CSharp_SetRTPCValueByPlayingID__SWIG_1(uint jarg1, float jarg2, uint jarg3, int jarg4, int jarg5);

	[PreserveSig]
	[Token(Token = "0x600403B")]
	[Address(RVA = "0xB599D8", Offset = "0xB599D8", VA = "0xB599D8")]
	public static extern int CSharp_SetRTPCValueByPlayingID__SWIG_2(uint jarg1, float jarg2, uint jarg3, int jarg4);

	[PreserveSig]
	[Token(Token = "0x600403C")]
	[Address(RVA = "0xB59B1C", Offset = "0xB59B1C", VA = "0xB59B1C")]
	public static extern int CSharp_SetRTPCValueByPlayingID__SWIG_3(uint jarg1, float jarg2, uint jarg3);

	[PreserveSig]
	[Token(Token = "0x600403D")]
	[Address(RVA = "0xB59C78", Offset = "0xB59C78", VA = "0xB59C78")]
	public static extern int CSharp_SetRTPCValueByPlayingID__SWIG_4(string jarg1, float jarg2, uint jarg3, int jarg4, int jarg5, bool jarg6);

	[PreserveSig]
	[Token(Token = "0x600403E")]
	[Address(RVA = "0xB59E04", Offset = "0xB59E04", VA = "0xB59E04")]
	public static extern int CSharp_SetRTPCValueByPlayingID__SWIG_5(string jarg1, float jarg2, uint jarg3, int jarg4, int jarg5);

	[PreserveSig]
	[Token(Token = "0x600403F")]
	[Address(RVA = "0xB59F78", Offset = "0xB59F78", VA = "0xB59F78")]
	public static extern int CSharp_SetRTPCValueByPlayingID__SWIG_6(string jarg1, float jarg2, uint jarg3, int jarg4);

	[PreserveSig]
	[Token(Token = "0x6004040")]
	[Address(RVA = "0xB5A0D4", Offset = "0xB5A0D4", VA = "0xB5A0D4")]
	public static extern int CSharp_SetRTPCValueByPlayingID__SWIG_7(string jarg1, float jarg2, uint jarg3);

	[PreserveSig]
	[Token(Token = "0x6004041")]
	[Address(RVA = "0xB5A270", Offset = "0xB5A270", VA = "0xB5A270")]
	public static extern int CSharp_ResetRTPCValue__SWIG_0(uint jarg1, ulong jarg2, int jarg3, int jarg4, bool jarg5);

	[PreserveSig]
	[Token(Token = "0x6004042")]
	[Address(RVA = "0xB5A3FC", Offset = "0xB5A3FC", VA = "0xB5A3FC")]
	public static extern int CSharp_ResetRTPCValue__SWIG_1(uint jarg1, ulong jarg2, int jarg3, int jarg4);

	[PreserveSig]
	[Token(Token = "0x6004043")]
	[Address(RVA = "0xB5A570", Offset = "0xB5A570", VA = "0xB5A570")]
	public static extern int CSharp_ResetRTPCValue__SWIG_2(uint jarg1, ulong jarg2, int jarg3);

	[PreserveSig]
	[Token(Token = "0x6004044")]
	[Address(RVA = "0xB5A6CC", Offset = "0xB5A6CC", VA = "0xB5A6CC")]
	public static extern int CSharp_ResetRTPCValue__SWIG_3(uint jarg1, ulong jarg2);

	[PreserveSig]
	[Token(Token = "0x6004045")]
	[Address(RVA = "0xB5A7D8", Offset = "0xB5A7D8", VA = "0xB5A7D8")]
	public static extern int CSharp_ResetRTPCValue__SWIG_4(uint jarg1);

	[PreserveSig]
	[Token(Token = "0x6004046")]
	[Address(RVA = "0xB5A93C", Offset = "0xB5A93C", VA = "0xB5A93C")]
	public static extern int CSharp_ResetRTPCValue__SWIG_5(string jarg1, ulong jarg2, int jarg3, int jarg4, bool jarg5);

	[PreserveSig]
	[Token(Token = "0x6004047")]
	[Address(RVA = "0xB5AAE0", Offset = "0xB5AAE0", VA = "0xB5AAE0")]
	public static extern int CSharp_ResetRTPCValue__SWIG_6(string jarg1, ulong jarg2, int jarg3, int jarg4);

	[PreserveSig]
	[Token(Token = "0x6004048")]
	[Address(RVA = "0xB5AC6C", Offset = "0xB5AC6C", VA = "0xB5AC6C")]
	public static extern int CSharp_ResetRTPCValue__SWIG_7(string jarg1, ulong jarg2, int jarg3);

	[PreserveSig]
	[Token(Token = "0x6004049")]
	[Address(RVA = "0xB5ADE0", Offset = "0xB5ADE0", VA = "0xB5ADE0")]
	public static extern int CSharp_ResetRTPCValue__SWIG_8(string jarg1, ulong jarg2);

	[PreserveSig]
	[Token(Token = "0x600404A")]
	[Address(RVA = "0xB5AF04", Offset = "0xB5AF04", VA = "0xB5AF04")]
	public static extern int CSharp_ResetRTPCValue__SWIG_9(string jarg1);

	[PreserveSig]
	[Token(Token = "0x600404B")]
	[Address(RVA = "0xB5B068", Offset = "0xB5B068", VA = "0xB5B068")]
	public static extern int CSharp_SetSwitch__SWIG_0(uint jarg1, uint jarg2, ulong jarg3);

	[PreserveSig]
	[Token(Token = "0x600404C")]
	[Address(RVA = "0xB5B1CC", Offset = "0xB5B1CC", VA = "0xB5B1CC")]
	public static extern int CSharp_SetSwitch__SWIG_1(string jarg1, string jarg2, ulong jarg3);

	[PreserveSig]
	[Token(Token = "0x600404D")]
	[Address(RVA = "0xB5B354", Offset = "0xB5B354", VA = "0xB5B354")]
	public static extern int CSharp_PostTrigger__SWIG_0(uint jarg1, ulong jarg2);

	[PreserveSig]
	[Token(Token = "0x600404E")]
	[Address(RVA = "0xB5B4A8", Offset = "0xB5B4A8", VA = "0xB5B4A8")]
	public static extern int CSharp_PostTrigger__SWIG_1(string jarg1, ulong jarg2);

	[PreserveSig]
	[Token(Token = "0x600404F")]
	[Address(RVA = "0xB5B5DC", Offset = "0xB5B5DC", VA = "0xB5B5DC")]
	public static extern int CSharp_SetState__SWIG_0(uint jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004050")]
	[Address(RVA = "0xB5B6F8", Offset = "0xB5B6F8", VA = "0xB5B6F8")]
	public static extern int CSharp_SetState__SWIG_1(string jarg1, string jarg2);

	[PreserveSig]
	[Token(Token = "0x6004051")]
	[Address(RVA = "0xB5B8A0", Offset = "0xB5B8A0", VA = "0xB5B8A0")]
	public static extern int CSharp_SetGameObjectAuxSendValues(ulong jarg1, IntPtr jarg2, uint jarg3);

	[PreserveSig]
	[Token(Token = "0x6004052")]
	[Address(RVA = "0xB5BA24", Offset = "0xB5BA24", VA = "0xB5BA24")]
	public static extern int CSharp_SetGameObjectOutputBusVolume(ulong jarg1, ulong jarg2, float jarg3);

	[PreserveSig]
	[Token(Token = "0x6004053")]
	[Address(RVA = "0xB5BB58", Offset = "0xB5BB58", VA = "0xB5BB58")]
	public static extern int CSharp_SetActorMixerEffect(uint jarg1, uint jarg2, uint jarg3);

	[PreserveSig]
	[Token(Token = "0x6004054")]
	[Address(RVA = "0xB5BC84", Offset = "0xB5BC84", VA = "0xB5BC84")]
	public static extern int CSharp_SetBusEffect__SWIG_0(uint jarg1, uint jarg2, uint jarg3);

	[PreserveSig]
	[Token(Token = "0x6004055")]
	[Address(RVA = "0xB5BDB0", Offset = "0xB5BDB0", VA = "0xB5BDB0")]
	public static extern int CSharp_SetBusEffect__SWIG_1(string jarg1, uint jarg2, uint jarg3);

	[PreserveSig]
	[Token(Token = "0x6004056")]
	[Address(RVA = "0xB5BEEC", Offset = "0xB5BEEC", VA = "0xB5BEEC")]
	public static extern int CSharp_SetMixer__SWIG_0(uint jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004057")]
	[Address(RVA = "0xB5C008", Offset = "0xB5C008", VA = "0xB5C008")]
	public static extern int CSharp_SetMixer__SWIG_1(string jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004058")]
	[Address(RVA = "0xB5C154", Offset = "0xB5C154", VA = "0xB5C154")]
	public static extern int CSharp_SetBusConfig__SWIG_0(uint jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6004059")]
	[Address(RVA = "0xB5C288", Offset = "0xB5C288", VA = "0xB5C288")]
	public static extern int CSharp_SetBusConfig__SWIG_1(string jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x600405A")]
	[Address(RVA = "0xB5C424", Offset = "0xB5C424", VA = "0xB5C424")]
	public static extern int CSharp_SetObjectObstructionAndOcclusion(ulong jarg1, ulong jarg2, float jarg3, float jarg4);

	[PreserveSig]
	[Token(Token = "0x600405B")]
	[Address(RVA = "0xB5C5F4", Offset = "0xB5C5F4", VA = "0xB5C5F4")]
	public static extern int CSharp_SetMultipleObstructionAndOcclusion(ulong jarg1, ulong jarg2, IntPtr jarg3, uint jarg4);

	[PreserveSig]
	[Token(Token = "0x600405C")]
	[Address(RVA = "0xB5C718", Offset = "0xB5C718", VA = "0xB5C718")]
	public static extern int CSharp_StartOutputCapture(string jarg1);

	[PreserveSig]
	[Token(Token = "0x600405D")]
	[Address(RVA = "0xB5C824", Offset = "0xB5C824", VA = "0xB5C824")]
	public static extern int CSharp_StopOutputCapture();

	[PreserveSig]
	[Token(Token = "0x600405E")]
	[Address(RVA = "0xB5C910", Offset = "0xB5C910", VA = "0xB5C910")]
	public static extern int CSharp_AddOutputCaptureMarker(string jarg1);

	[PreserveSig]
	[Token(Token = "0x600405F")]
	[Address(RVA = "0xB5CA24", Offset = "0xB5CA24", VA = "0xB5CA24")]
	public static extern int CSharp_StartProfilerCapture(string jarg1);

	[PreserveSig]
	[Token(Token = "0x6004060")]
	[Address(RVA = "0xB5CB30", Offset = "0xB5CB30", VA = "0xB5CB30")]
	public static extern int CSharp_StopProfilerCapture();

	[PreserveSig]
	[Token(Token = "0x6004061")]
	[Address(RVA = "0xB5CC1C", Offset = "0xB5CC1C", VA = "0xB5CC1C")]
	public static extern int CSharp_RemoveOutput(ulong jarg1);

	[PreserveSig]
	[Token(Token = "0x6004062")]
	[Address(RVA = "0xB5CD28", Offset = "0xB5CD28", VA = "0xB5CD28")]
	public static extern ulong CSharp_GetOutputID__SWIG_0(uint jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004063")]
	[Address(RVA = "0xB5CE44", Offset = "0xB5CE44", VA = "0xB5CE44")]
	public static extern ulong CSharp_GetOutputID__SWIG_1(string jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004064")]
	[Address(RVA = "0xB5CF78", Offset = "0xB5CF78", VA = "0xB5CF78")]
	public static extern int CSharp_SetBusDevice__SWIG_0(uint jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004065")]
	[Address(RVA = "0xB5D094", Offset = "0xB5D094", VA = "0xB5D094")]
	public static extern int CSharp_SetBusDevice__SWIG_1(string jarg1, string jarg2);

	[PreserveSig]
	[Token(Token = "0x6004066")]
	[Address(RVA = "0xB5D1E0", Offset = "0xB5D1E0", VA = "0xB5D1E0")]
	public static extern int CSharp_SetOutputVolume(ulong jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6004067")]
	[Address(RVA = "0xB5D2EC", Offset = "0xB5D2EC", VA = "0xB5D2EC")]
	public static extern int CSharp_Suspend__SWIG_0(bool jarg1);

	[PreserveSig]
	[Token(Token = "0x6004068")]
	[Address(RVA = "0xB5D3E0", Offset = "0xB5D3E0", VA = "0xB5D3E0")]
	public static extern int CSharp_Suspend__SWIG_1();

	[PreserveSig]
	[Token(Token = "0x6004069")]
	[Address(RVA = "0xB5D4C4", Offset = "0xB5D4C4", VA = "0xB5D4C4")]
	public static extern int CSharp_WakeupFromSuspend();

	[PreserveSig]
	[Token(Token = "0x600406A")]
	[Address(RVA = "0xB5D5A8", Offset = "0xB5D5A8", VA = "0xB5D5A8")]
	public static extern uint CSharp_GetBufferTick();

	[PreserveSig]
	[Token(Token = "0x600406B")]
	[Address(RVA = "0xB490FC", Offset = "0xB490FC", VA = "0xB490FC")]
	public static extern void CSharp_AkSegmentInfo_iCurrentPosition_set(IntPtr jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x600406C")]
	[Address(RVA = "0xB4920C", Offset = "0xB4920C", VA = "0xB4920C")]
	public static extern int CSharp_AkSegmentInfo_iCurrentPosition_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600406D")]
	[Address(RVA = "0xB4931C", Offset = "0xB4931C", VA = "0xB4931C")]
	public static extern void CSharp_AkSegmentInfo_iPreEntryDuration_set(IntPtr jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x600406E")]
	[Address(RVA = "0xB4942C", Offset = "0xB4942C", VA = "0xB4942C")]
	public static extern int CSharp_AkSegmentInfo_iPreEntryDuration_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600406F")]
	[Address(RVA = "0xB4953C", Offset = "0xB4953C", VA = "0xB4953C")]
	public static extern void CSharp_AkSegmentInfo_iActiveDuration_set(IntPtr jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x6004070")]
	[Address(RVA = "0xB4964C", Offset = "0xB4964C", VA = "0xB4964C")]
	public static extern int CSharp_AkSegmentInfo_iActiveDuration_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004071")]
	[Address(RVA = "0xB4975C", Offset = "0xB4975C", VA = "0xB4975C")]
	public static extern void CSharp_AkSegmentInfo_iPostExitDuration_set(IntPtr jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x6004072")]
	[Address(RVA = "0xB4986C", Offset = "0xB4986C", VA = "0xB4986C")]
	public static extern int CSharp_AkSegmentInfo_iPostExitDuration_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004073")]
	[Address(RVA = "0xB4997C", Offset = "0xB4997C", VA = "0xB4997C")]
	public static extern void CSharp_AkSegmentInfo_iRemainingLookAheadTime_set(IntPtr jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x6004074")]
	[Address(RVA = "0xB49A8C", Offset = "0xB49A8C", VA = "0xB49A8C")]
	public static extern int CSharp_AkSegmentInfo_iRemainingLookAheadTime_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004075")]
	[Address(RVA = "0xB49B9C", Offset = "0xB49B9C", VA = "0xB49B9C")]
	public static extern void CSharp_AkSegmentInfo_fBeatDuration_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6004076")]
	[Address(RVA = "0xB49CAC", Offset = "0xB49CAC", VA = "0xB49CAC")]
	public static extern float CSharp_AkSegmentInfo_fBeatDuration_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004077")]
	[Address(RVA = "0xB49DBC", Offset = "0xB49DBC", VA = "0xB49DBC")]
	public static extern void CSharp_AkSegmentInfo_fBarDuration_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6004078")]
	[Address(RVA = "0xB49ECC", Offset = "0xB49ECC", VA = "0xB49ECC")]
	public static extern float CSharp_AkSegmentInfo_fBarDuration_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004079")]
	[Address(RVA = "0xB49FDC", Offset = "0xB49FDC", VA = "0xB49FDC")]
	public static extern void CSharp_AkSegmentInfo_fGridDuration_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x600407A")]
	[Address(RVA = "0xB4A0EC", Offset = "0xB4A0EC", VA = "0xB4A0EC")]
	public static extern float CSharp_AkSegmentInfo_fGridDuration_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600407B")]
	[Address(RVA = "0xB4A1FC", Offset = "0xB4A1FC", VA = "0xB4A1FC")]
	public static extern void CSharp_AkSegmentInfo_fGridOffset_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x600407C")]
	[Address(RVA = "0xB4A30C", Offset = "0xB4A30C", VA = "0xB4A30C")]
	public static extern float CSharp_AkSegmentInfo_fGridOffset_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600407D")]
	[Address(RVA = "0xB48D70", Offset = "0xB48D70", VA = "0xB48D70")]
	public static extern IntPtr CSharp_new_AkSegmentInfo();

	[PreserveSig]
	[Token(Token = "0x600407E")]
	[Address(RVA = "0xB48FEC", Offset = "0xB48FEC", VA = "0xB48FEC")]
	public static extern void CSharp_delete_AkSegmentInfo(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600407F")]
	[Address(RVA = "0xB5D68C", Offset = "0xB5D68C", VA = "0xB5D68C")]
	public static extern byte CSharp_AK_INVALID_MIDI_CHANNEL_get();

	[PreserveSig]
	[Token(Token = "0x6004080")]
	[Address(RVA = "0xB5D770", Offset = "0xB5D770", VA = "0xB5D770")]
	public static extern byte CSharp_AK_INVALID_MIDI_NOTE_get();

	[PreserveSig]
	[Token(Token = "0x6004081")]
	[Address(RVA = "0xB6DAC8", Offset = "0xB6DAC8", VA = "0xB6DAC8")]
	public static extern void CSharp_AkMIDIEvent_byChan_set(IntPtr jarg1, byte jarg2);

	[PreserveSig]
	[Token(Token = "0x6004082")]
	[Address(RVA = "0xB6DB70", Offset = "0xB6DB70", VA = "0xB6DB70")]
	public static extern byte CSharp_AkMIDIEvent_byChan_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004083")]
	[Address(RVA = "0xB6DC08", Offset = "0xB6DC08", VA = "0xB6DC08")]
	public static extern void CSharp_AkMIDIEvent_tGen_byParam1_set(IntPtr jarg1, byte jarg2);

	[PreserveSig]
	[Token(Token = "0x6004084")]
	[Address(RVA = "0xB6DCB0", Offset = "0xB6DCB0", VA = "0xB6DCB0")]
	public static extern byte CSharp_AkMIDIEvent_tGen_byParam1_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004085")]
	[Address(RVA = "0xB6DD48", Offset = "0xB6DD48", VA = "0xB6DD48")]
	public static extern void CSharp_AkMIDIEvent_tGen_byParam2_set(IntPtr jarg1, byte jarg2);

	[PreserveSig]
	[Token(Token = "0x6004086")]
	[Address(RVA = "0xB6DDF0", Offset = "0xB6DDF0", VA = "0xB6DDF0")]
	public static extern byte CSharp_AkMIDIEvent_tGen_byParam2_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004087")]
	[Address(RVA = "0xB6DE88", Offset = "0xB6DE88", VA = "0xB6DE88")]
	public static extern IntPtr CSharp_new_AkMIDIEvent_tGen();

	[PreserveSig]
	[Token(Token = "0x6004088")]
	[Address(RVA = "0xB6DF10", Offset = "0xB6DF10", VA = "0xB6DF10")]
	public static extern void CSharp_delete_AkMIDIEvent_tGen(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004089")]
	[Address(RVA = "0xB6DFA8", Offset = "0xB6DFA8", VA = "0xB6DFA8")]
	public static extern void CSharp_AkMIDIEvent_tNoteOnOff_byNote_set(IntPtr jarg1, byte jarg2);

	[PreserveSig]
	[Token(Token = "0x600408A")]
	[Address(RVA = "0xB6E050", Offset = "0xB6E050", VA = "0xB6E050")]
	public static extern byte CSharp_AkMIDIEvent_tNoteOnOff_byNote_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600408B")]
	[Address(RVA = "0xB6E0E8", Offset = "0xB6E0E8", VA = "0xB6E0E8")]
	public static extern void CSharp_AkMIDIEvent_tNoteOnOff_byVelocity_set(IntPtr jarg1, byte jarg2);

	[PreserveSig]
	[Token(Token = "0x600408C")]
	[Address(RVA = "0xB6E190", Offset = "0xB6E190", VA = "0xB6E190")]
	public static extern byte CSharp_AkMIDIEvent_tNoteOnOff_byVelocity_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600408D")]
	[Address(RVA = "0xB6E228", Offset = "0xB6E228", VA = "0xB6E228")]
	public static extern IntPtr CSharp_new_AkMIDIEvent_tNoteOnOff();

	[PreserveSig]
	[Token(Token = "0x600408E")]
	[Address(RVA = "0xB6E2B0", Offset = "0xB6E2B0", VA = "0xB6E2B0")]
	public static extern void CSharp_delete_AkMIDIEvent_tNoteOnOff(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600408F")]
	[Address(RVA = "0xB6E348", Offset = "0xB6E348", VA = "0xB6E348")]
	public static extern void CSharp_AkMIDIEvent_tCc_byCc_set(IntPtr jarg1, byte jarg2);

	[PreserveSig]
	[Token(Token = "0x6004090")]
	[Address(RVA = "0xB6E3F0", Offset = "0xB6E3F0", VA = "0xB6E3F0")]
	public static extern byte CSharp_AkMIDIEvent_tCc_byCc_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004091")]
	[Address(RVA = "0xB6E488", Offset = "0xB6E488", VA = "0xB6E488")]
	public static extern void CSharp_AkMIDIEvent_tCc_byValue_set(IntPtr jarg1, byte jarg2);

	[PreserveSig]
	[Token(Token = "0x6004092")]
	[Address(RVA = "0xB6E530", Offset = "0xB6E530", VA = "0xB6E530")]
	public static extern byte CSharp_AkMIDIEvent_tCc_byValue_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004093")]
	[Address(RVA = "0xB6E5C8", Offset = "0xB6E5C8", VA = "0xB6E5C8")]
	public static extern IntPtr CSharp_new_AkMIDIEvent_tCc();

	[PreserveSig]
	[Token(Token = "0x6004094")]
	[Address(RVA = "0xB6E650", Offset = "0xB6E650", VA = "0xB6E650")]
	public static extern void CSharp_delete_AkMIDIEvent_tCc(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004095")]
	[Address(RVA = "0xB6E6E8", Offset = "0xB6E6E8", VA = "0xB6E6E8")]
	public static extern void CSharp_AkMIDIEvent_tPitchBend_byValueLsb_set(IntPtr jarg1, byte jarg2);

	[PreserveSig]
	[Token(Token = "0x6004096")]
	[Address(RVA = "0xB6E790", Offset = "0xB6E790", VA = "0xB6E790")]
	public static extern byte CSharp_AkMIDIEvent_tPitchBend_byValueLsb_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004097")]
	[Address(RVA = "0xB6E828", Offset = "0xB6E828", VA = "0xB6E828")]
	public static extern void CSharp_AkMIDIEvent_tPitchBend_byValueMsb_set(IntPtr jarg1, byte jarg2);

	[PreserveSig]
	[Token(Token = "0x6004098")]
	[Address(RVA = "0xB6E8D0", Offset = "0xB6E8D0", VA = "0xB6E8D0")]
	public static extern byte CSharp_AkMIDIEvent_tPitchBend_byValueMsb_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004099")]
	[Address(RVA = "0xB6E968", Offset = "0xB6E968", VA = "0xB6E968")]
	public static extern IntPtr CSharp_new_AkMIDIEvent_tPitchBend();

	[PreserveSig]
	[Token(Token = "0x600409A")]
	[Address(RVA = "0xB6E9F0", Offset = "0xB6E9F0", VA = "0xB6E9F0")]
	public static extern void CSharp_delete_AkMIDIEvent_tPitchBend(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600409B")]
	[Address(RVA = "0xB6EA88", Offset = "0xB6EA88", VA = "0xB6EA88")]
	public static extern void CSharp_AkMIDIEvent_tNoteAftertouch_byNote_set(IntPtr jarg1, byte jarg2);

	[PreserveSig]
	[Token(Token = "0x600409C")]
	[Address(RVA = "0xB6EB30", Offset = "0xB6EB30", VA = "0xB6EB30")]
	public static extern byte CSharp_AkMIDIEvent_tNoteAftertouch_byNote_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600409D")]
	[Address(RVA = "0xB6EBC8", Offset = "0xB6EBC8", VA = "0xB6EBC8")]
	public static extern void CSharp_AkMIDIEvent_tNoteAftertouch_byValue_set(IntPtr jarg1, byte jarg2);

	[PreserveSig]
	[Token(Token = "0x600409E")]
	[Address(RVA = "0xB6EC70", Offset = "0xB6EC70", VA = "0xB6EC70")]
	public static extern byte CSharp_AkMIDIEvent_tNoteAftertouch_byValue_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600409F")]
	[Address(RVA = "0xB6ED08", Offset = "0xB6ED08", VA = "0xB6ED08")]
	public static extern IntPtr CSharp_new_AkMIDIEvent_tNoteAftertouch();

	[PreserveSig]
	[Token(Token = "0x60040A0")]
	[Address(RVA = "0xB6ED90", Offset = "0xB6ED90", VA = "0xB6ED90")]
	public static extern void CSharp_delete_AkMIDIEvent_tNoteAftertouch(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040A1")]
	[Address(RVA = "0xB6EE28", Offset = "0xB6EE28", VA = "0xB6EE28")]
	public static extern void CSharp_AkMIDIEvent_tChanAftertouch_byValue_set(IntPtr jarg1, byte jarg2);

	[PreserveSig]
	[Token(Token = "0x60040A2")]
	[Address(RVA = "0xB6EED0", Offset = "0xB6EED0", VA = "0xB6EED0")]
	public static extern byte CSharp_AkMIDIEvent_tChanAftertouch_byValue_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040A3")]
	[Address(RVA = "0xB6EF68", Offset = "0xB6EF68", VA = "0xB6EF68")]
	public static extern IntPtr CSharp_new_AkMIDIEvent_tChanAftertouch();

	[PreserveSig]
	[Token(Token = "0x60040A4")]
	[Address(RVA = "0xB6EFF0", Offset = "0xB6EFF0", VA = "0xB6EFF0")]
	public static extern void CSharp_delete_AkMIDIEvent_tChanAftertouch(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040A5")]
	[Address(RVA = "0xB6F088", Offset = "0xB6F088", VA = "0xB6F088")]
	public static extern void CSharp_AkMIDIEvent_tProgramChange_byProgramNum_set(IntPtr jarg1, byte jarg2);

	[PreserveSig]
	[Token(Token = "0x60040A6")]
	[Address(RVA = "0xB6F130", Offset = "0xB6F130", VA = "0xB6F130")]
	public static extern byte CSharp_AkMIDIEvent_tProgramChange_byProgramNum_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040A7")]
	[Address(RVA = "0xB6F1C8", Offset = "0xB6F1C8", VA = "0xB6F1C8")]
	public static extern IntPtr CSharp_new_AkMIDIEvent_tProgramChange();

	[PreserveSig]
	[Token(Token = "0x60040A8")]
	[Address(RVA = "0xB6F250", Offset = "0xB6F250", VA = "0xB6F250")]
	public static extern void CSharp_delete_AkMIDIEvent_tProgramChange(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040A9")]
	[Address(RVA = "0xB6F2E8", Offset = "0xB6F2E8", VA = "0xB6F2E8")]
	public static extern void CSharp_AkMIDIEvent_Gen_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x60040AA")]
	[Address(RVA = "0xB6F390", Offset = "0xB6F390", VA = "0xB6F390")]
	public static extern IntPtr CSharp_AkMIDIEvent_Gen_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040AB")]
	[Address(RVA = "0xB6F428", Offset = "0xB6F428", VA = "0xB6F428")]
	public static extern void CSharp_AkMIDIEvent_Cc_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x60040AC")]
	[Address(RVA = "0xB6F4D0", Offset = "0xB6F4D0", VA = "0xB6F4D0")]
	public static extern IntPtr CSharp_AkMIDIEvent_Cc_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040AD")]
	[Address(RVA = "0xB6F568", Offset = "0xB6F568", VA = "0xB6F568")]
	public static extern void CSharp_AkMIDIEvent_NoteOnOff_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x60040AE")]
	[Address(RVA = "0xB6F610", Offset = "0xB6F610", VA = "0xB6F610")]
	public static extern IntPtr CSharp_AkMIDIEvent_NoteOnOff_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040AF")]
	[Address(RVA = "0xB6F6A8", Offset = "0xB6F6A8", VA = "0xB6F6A8")]
	public static extern void CSharp_AkMIDIEvent_PitchBend_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x60040B0")]
	[Address(RVA = "0xB6F750", Offset = "0xB6F750", VA = "0xB6F750")]
	public static extern IntPtr CSharp_AkMIDIEvent_PitchBend_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040B1")]
	[Address(RVA = "0xB6F7E8", Offset = "0xB6F7E8", VA = "0xB6F7E8")]
	public static extern void CSharp_AkMIDIEvent_NoteAftertouch_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x60040B2")]
	[Address(RVA = "0xB6F890", Offset = "0xB6F890", VA = "0xB6F890")]
	public static extern IntPtr CSharp_AkMIDIEvent_NoteAftertouch_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040B3")]
	[Address(RVA = "0xB6F928", Offset = "0xB6F928", VA = "0xB6F928")]
	public static extern void CSharp_AkMIDIEvent_ChanAftertouch_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x60040B4")]
	[Address(RVA = "0xB6F9D0", Offset = "0xB6F9D0", VA = "0xB6F9D0")]
	public static extern IntPtr CSharp_AkMIDIEvent_ChanAftertouch_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040B5")]
	[Address(RVA = "0xB6FA68", Offset = "0xB6FA68", VA = "0xB6FA68")]
	public static extern void CSharp_AkMIDIEvent_ProgramChange_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x60040B6")]
	[Address(RVA = "0xB6FB10", Offset = "0xB6FB10", VA = "0xB6FB10")]
	public static extern IntPtr CSharp_AkMIDIEvent_ProgramChange_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040B7")]
	[Address(RVA = "0xB6FBA8", Offset = "0xB6FBA8", VA = "0xB6FBA8")]
	public static extern void CSharp_AkMIDIEvent_byType_set(IntPtr jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x60040B8")]
	[Address(RVA = "0xB6FC50", Offset = "0xB6FC50", VA = "0xB6FC50")]
	public static extern int CSharp_AkMIDIEvent_byType_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040B9")]
	[Address(RVA = "0xB6FCE8", Offset = "0xB6FCE8", VA = "0xB6FCE8")]
	public static extern void CSharp_AkMIDIEvent_byOnOffNote_set(IntPtr jarg1, byte jarg2);

	[PreserveSig]
	[Token(Token = "0x60040BA")]
	[Address(RVA = "0xB6FD90", Offset = "0xB6FD90", VA = "0xB6FD90")]
	public static extern byte CSharp_AkMIDIEvent_byOnOffNote_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040BB")]
	[Address(RVA = "0xB6FE28", Offset = "0xB6FE28", VA = "0xB6FE28")]
	public static extern void CSharp_AkMIDIEvent_byVelocity_set(IntPtr jarg1, byte jarg2);

	[PreserveSig]
	[Token(Token = "0x60040BC")]
	[Address(RVA = "0xB6FED0", Offset = "0xB6FED0", VA = "0xB6FED0")]
	public static extern byte CSharp_AkMIDIEvent_byVelocity_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040BD")]
	[Address(RVA = "0xB6FF68", Offset = "0xB6FF68", VA = "0xB6FF68")]
	public static extern void CSharp_AkMIDIEvent_byCc_set(IntPtr jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x60040BE")]
	[Address(RVA = "0xB70010", Offset = "0xB70010", VA = "0xB70010")]
	public static extern int CSharp_AkMIDIEvent_byCc_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040BF")]
	[Address(RVA = "0xB700A8", Offset = "0xB700A8", VA = "0xB700A8")]
	public static extern void CSharp_AkMIDIEvent_byCcValue_set(IntPtr jarg1, byte jarg2);

	[PreserveSig]
	[Token(Token = "0x60040C0")]
	[Address(RVA = "0xB70150", Offset = "0xB70150", VA = "0xB70150")]
	public static extern byte CSharp_AkMIDIEvent_byCcValue_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040C1")]
	[Address(RVA = "0xB701E8", Offset = "0xB701E8", VA = "0xB701E8")]
	public static extern void CSharp_AkMIDIEvent_byValueLsb_set(IntPtr jarg1, byte jarg2);

	[PreserveSig]
	[Token(Token = "0x60040C2")]
	[Address(RVA = "0xB70290", Offset = "0xB70290", VA = "0xB70290")]
	public static extern byte CSharp_AkMIDIEvent_byValueLsb_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040C3")]
	[Address(RVA = "0xB70328", Offset = "0xB70328", VA = "0xB70328")]
	public static extern void CSharp_AkMIDIEvent_byValueMsb_set(IntPtr jarg1, byte jarg2);

	[PreserveSig]
	[Token(Token = "0x60040C4")]
	[Address(RVA = "0xB703D0", Offset = "0xB703D0", VA = "0xB703D0")]
	public static extern byte CSharp_AkMIDIEvent_byValueMsb_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040C5")]
	[Address(RVA = "0xB70468", Offset = "0xB70468", VA = "0xB70468")]
	public static extern void CSharp_AkMIDIEvent_byAftertouchNote_set(IntPtr jarg1, byte jarg2);

	[PreserveSig]
	[Token(Token = "0x60040C6")]
	[Address(RVA = "0xB70510", Offset = "0xB70510", VA = "0xB70510")]
	public static extern byte CSharp_AkMIDIEvent_byAftertouchNote_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040C7")]
	[Address(RVA = "0xB705A8", Offset = "0xB705A8", VA = "0xB705A8")]
	public static extern void CSharp_AkMIDIEvent_byNoteAftertouchValue_set(IntPtr jarg1, byte jarg2);

	[PreserveSig]
	[Token(Token = "0x60040C8")]
	[Address(RVA = "0xB70650", Offset = "0xB70650", VA = "0xB70650")]
	public static extern byte CSharp_AkMIDIEvent_byNoteAftertouchValue_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040C9")]
	[Address(RVA = "0xB706E8", Offset = "0xB706E8", VA = "0xB706E8")]
	public static extern void CSharp_AkMIDIEvent_byChanAftertouchValue_set(IntPtr jarg1, byte jarg2);

	[PreserveSig]
	[Token(Token = "0x60040CA")]
	[Address(RVA = "0xB70790", Offset = "0xB70790", VA = "0xB70790")]
	public static extern byte CSharp_AkMIDIEvent_byChanAftertouchValue_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040CB")]
	[Address(RVA = "0xB70828", Offset = "0xB70828", VA = "0xB70828")]
	public static extern void CSharp_AkMIDIEvent_byProgramNum_set(IntPtr jarg1, byte jarg2);

	[PreserveSig]
	[Token(Token = "0x60040CC")]
	[Address(RVA = "0xB708D0", Offset = "0xB708D0", VA = "0xB708D0")]
	public static extern byte CSharp_AkMIDIEvent_byProgramNum_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040CD")]
	[Address(RVA = "0xB70968", Offset = "0xB70968", VA = "0xB70968")]
	public static extern IntPtr CSharp_new_AkMIDIEvent();

	[PreserveSig]
	[Token(Token = "0x60040CE")]
	[Address(RVA = "0xB709F0", Offset = "0xB709F0", VA = "0xB709F0")]
	public static extern void CSharp_delete_AkMIDIEvent(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040CF")]
	[Address(RVA = "0xB32FC0", Offset = "0xB32FC0", VA = "0xB32FC0")]
	public static extern void CSharp_AkMIDIPost_uOffset_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x60040D0")]
	[Address(RVA = "0xB330D0", Offset = "0xB330D0", VA = "0xB330D0")]
	public static extern uint CSharp_AkMIDIPost_uOffset_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040D1")]
	[Address(RVA = "0xB33324", Offset = "0xB33324", VA = "0xB33324")]
	public static extern int CSharp_AkMIDIPost_PostOnEvent(IntPtr jarg1, uint jarg2, ulong jarg3, uint jarg4);

	[PreserveSig]
	[Token(Token = "0x60040D2")]
	[Address(RVA = "0xB33490", Offset = "0xB33490", VA = "0xB33490")]
	public static extern void CSharp_AkMIDIPost_Clone(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x60040D3")]
	[Address(RVA = "0xB33594", Offset = "0xB33594", VA = "0xB33594")]
	public static extern int CSharp_AkMIDIPost_GetSizeOf();

	[PreserveSig]
	[Token(Token = "0x60040D4")]
	[Address(RVA = "0xB32BD4", Offset = "0xB32BD4", VA = "0xB32BD4")]
	public static extern IntPtr CSharp_new_AkMIDIPost();

	[PreserveSig]
	[Token(Token = "0x60040D5")]
	[Address(RVA = "0xB32EB0", Offset = "0xB32EB0", VA = "0xB32EB0")]
	public static extern void CSharp_delete_AkMIDIPost(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040D6")]
	[Address(RVA = "0xB70A88", Offset = "0xB70A88", VA = "0xB70A88")]
	public static extern IntPtr CSharp_new_AkMemSettings();

	[PreserveSig]
	[Token(Token = "0x60040D7")]
	[Address(RVA = "0xB70B10", Offset = "0xB70B10", VA = "0xB70B10")]
	public static extern void CSharp_AkMemSettings_uMaxNumPools_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x60040D8")]
	[Address(RVA = "0xB70BB8", Offset = "0xB70BB8", VA = "0xB70BB8")]
	public static extern uint CSharp_AkMemSettings_uMaxNumPools_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040D9")]
	[Address(RVA = "0xB70C50", Offset = "0xB70C50", VA = "0xB70C50")]
	public static extern void CSharp_AkMemSettings_uDebugFlags_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x60040DA")]
	[Address(RVA = "0xB70CF8", Offset = "0xB70CF8", VA = "0xB70CF8")]
	public static extern uint CSharp_AkMemSettings_uDebugFlags_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040DB")]
	[Address(RVA = "0xB70D90", Offset = "0xB70D90", VA = "0xB70D90")]
	public static extern void CSharp_delete_AkMemSettings(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040DC")]
	[Address(RVA = "0xB35318", Offset = "0xB35318", VA = "0xB35318")]
	public static extern void CSharp_AkMusicSettings_fStreamingLookAheadRatio_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x60040DD")]
	[Address(RVA = "0xB35428", Offset = "0xB35428", VA = "0xB35428")]
	public static extern float CSharp_AkMusicSettings_fStreamingLookAheadRatio_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040DE")]
	[Address(RVA = "0xB34F8C", Offset = "0xB34F8C", VA = "0xB34F8C")]
	public static extern IntPtr CSharp_new_AkMusicSettings();

	[PreserveSig]
	[Token(Token = "0x60040DF")]
	[Address(RVA = "0xB35208", Offset = "0xB35208", VA = "0xB35208")]
	public static extern void CSharp_delete_AkMusicSettings(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040E0")]
	[Address(RVA = "0xB5D8A8", Offset = "0xB5D8A8", VA = "0xB5D8A8")]
	public static extern int CSharp_GetPlayingSegmentInfo__SWIG_0(uint jarg1, IntPtr jarg2, bool jarg3);

	[PreserveSig]
	[Token(Token = "0x60040E1")]
	[Address(RVA = "0xB5DA00", Offset = "0xB5DA00", VA = "0xB5DA00")]
	public static extern int CSharp_GetPlayingSegmentInfo__SWIG_1(uint jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x60040E2")]
	[Address(RVA = "0xB4A7E0", Offset = "0xB4A7E0", VA = "0xB4A7E0")]
	public static extern IntPtr CSharp_AkSerializedCallbackHeader_pPackage_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040E3")]
	[Address(RVA = "0xB4A930", Offset = "0xB4A930", VA = "0xB4A930")]
	public static extern IntPtr CSharp_AkSerializedCallbackHeader_pNext_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040E4")]
	[Address(RVA = "0xB4AA30", Offset = "0xB4AA30", VA = "0xB4AA30")]
	public static extern int CSharp_AkSerializedCallbackHeader_eType_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040E5")]
	[Address(RVA = "0xB4AB30", Offset = "0xB4AB30", VA = "0xB4AB30")]
	public static extern IntPtr CSharp_AkSerializedCallbackHeader_GetData(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040E6")]
	[Address(RVA = "0xB4A464", Offset = "0xB4A464", VA = "0xB4A464")]
	public static extern IntPtr CSharp_new_AkSerializedCallbackHeader();

	[PreserveSig]
	[Token(Token = "0x60040E7")]
	[Address(RVA = "0xB4A6E0", Offset = "0xB4A6E0", VA = "0xB4A6E0")]
	public static extern void CSharp_delete_AkSerializedCallbackHeader(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040E8")]
	[Address(RVA = "0xB70E28", Offset = "0xB70E28", VA = "0xB70E28")]
	public static extern IntPtr CSharp_AkCallbackInfo_pCookie_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040E9")]
	[Address(RVA = "0xB70EC0", Offset = "0xB70EC0", VA = "0xB70EC0")]
	public static extern ulong CSharp_AkCallbackInfo_gameObjID_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040EA")]
	[Address(RVA = "0xB70F58", Offset = "0xB70F58", VA = "0xB70F58")]
	public static extern IntPtr CSharp_new_AkCallbackInfo();

	[PreserveSig]
	[Token(Token = "0x60040EB")]
	[Address(RVA = "0xB70FE0", Offset = "0xB70FE0", VA = "0xB70FE0")]
	public static extern void CSharp_delete_AkCallbackInfo(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040EC")]
	[Address(RVA = "0xB71078", Offset = "0xB71078", VA = "0xB71078")]
	public static extern uint CSharp_AkEventCallbackInfo_playingID_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040ED")]
	[Address(RVA = "0xB71110", Offset = "0xB71110", VA = "0xB71110")]
	public static extern uint CSharp_AkEventCallbackInfo_eventID_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040EE")]
	[Address(RVA = "0xB711A8", Offset = "0xB711A8", VA = "0xB711A8")]
	public static extern IntPtr CSharp_new_AkEventCallbackInfo();

	[PreserveSig]
	[Token(Token = "0x60040EF")]
	[Address(RVA = "0xB71230", Offset = "0xB71230", VA = "0xB71230")]
	public static extern void CSharp_delete_AkEventCallbackInfo(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040F0")]
	[Address(RVA = "0xB712C8", Offset = "0xB712C8", VA = "0xB712C8")]
	public static extern byte CSharp_AkMIDIEventCallbackInfo_byChan_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040F1")]
	[Address(RVA = "0xB71360", Offset = "0xB71360", VA = "0xB71360")]
	public static extern byte CSharp_AkMIDIEventCallbackInfo_byParam1_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040F2")]
	[Address(RVA = "0xB713F8", Offset = "0xB713F8", VA = "0xB713F8")]
	public static extern byte CSharp_AkMIDIEventCallbackInfo_byParam2_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040F3")]
	[Address(RVA = "0xB71490", Offset = "0xB71490", VA = "0xB71490")]
	public static extern int CSharp_AkMIDIEventCallbackInfo_byType_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040F4")]
	[Address(RVA = "0xB71528", Offset = "0xB71528", VA = "0xB71528")]
	public static extern byte CSharp_AkMIDIEventCallbackInfo_byOnOffNote_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040F5")]
	[Address(RVA = "0xB715C0", Offset = "0xB715C0", VA = "0xB715C0")]
	public static extern byte CSharp_AkMIDIEventCallbackInfo_byVelocity_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040F6")]
	[Address(RVA = "0xB71658", Offset = "0xB71658", VA = "0xB71658")]
	public static extern int CSharp_AkMIDIEventCallbackInfo_byCc_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040F7")]
	[Address(RVA = "0xB716F0", Offset = "0xB716F0", VA = "0xB716F0")]
	public static extern byte CSharp_AkMIDIEventCallbackInfo_byCcValue_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040F8")]
	[Address(RVA = "0xB71788", Offset = "0xB71788", VA = "0xB71788")]
	public static extern byte CSharp_AkMIDIEventCallbackInfo_byValueLsb_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040F9")]
	[Address(RVA = "0xB71820", Offset = "0xB71820", VA = "0xB71820")]
	public static extern byte CSharp_AkMIDIEventCallbackInfo_byValueMsb_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040FA")]
	[Address(RVA = "0xB718B8", Offset = "0xB718B8", VA = "0xB718B8")]
	public static extern byte CSharp_AkMIDIEventCallbackInfo_byAftertouchNote_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040FB")]
	[Address(RVA = "0xB71950", Offset = "0xB71950", VA = "0xB71950")]
	public static extern byte CSharp_AkMIDIEventCallbackInfo_byNoteAftertouchValue_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040FC")]
	[Address(RVA = "0xB719E8", Offset = "0xB719E8", VA = "0xB719E8")]
	public static extern byte CSharp_AkMIDIEventCallbackInfo_byChanAftertouchValue_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040FD")]
	[Address(RVA = "0xB71A80", Offset = "0xB71A80", VA = "0xB71A80")]
	public static extern byte CSharp_AkMIDIEventCallbackInfo_byProgramNum_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60040FE")]
	[Address(RVA = "0xB71B18", Offset = "0xB71B18", VA = "0xB71B18")]
	public static extern IntPtr CSharp_new_AkMIDIEventCallbackInfo();

	[PreserveSig]
	[Token(Token = "0x60040FF")]
	[Address(RVA = "0xB71BA0", Offset = "0xB71BA0", VA = "0xB71BA0")]
	public static extern void CSharp_delete_AkMIDIEventCallbackInfo(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004100")]
	[Address(RVA = "0xB71C38", Offset = "0xB71C38", VA = "0xB71C38")]
	public static extern uint CSharp_AkMarkerCallbackInfo_uIdentifier_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004101")]
	[Address(RVA = "0xB71CD0", Offset = "0xB71CD0", VA = "0xB71CD0")]
	public static extern uint CSharp_AkMarkerCallbackInfo_uPosition_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004102")]
	[Address(RVA = "0xB71D68", Offset = "0xB71D68", VA = "0xB71D68")]
	public static extern IntPtr CSharp_AkMarkerCallbackInfo_strLabel_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004103")]
	[Address(RVA = "0xB71E00", Offset = "0xB71E00", VA = "0xB71E00")]
	public static extern IntPtr CSharp_new_AkMarkerCallbackInfo();

	[PreserveSig]
	[Token(Token = "0x6004104")]
	[Address(RVA = "0xB71E88", Offset = "0xB71E88", VA = "0xB71E88")]
	public static extern void CSharp_delete_AkMarkerCallbackInfo(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004105")]
	[Address(RVA = "0xB71F20", Offset = "0xB71F20", VA = "0xB71F20")]
	public static extern float CSharp_AkDurationCallbackInfo_fDuration_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004106")]
	[Address(RVA = "0xB71FB8", Offset = "0xB71FB8", VA = "0xB71FB8")]
	public static extern float CSharp_AkDurationCallbackInfo_fEstimatedDuration_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004107")]
	[Address(RVA = "0xB72050", Offset = "0xB72050", VA = "0xB72050")]
	public static extern uint CSharp_AkDurationCallbackInfo_audioNodeID_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004108")]
	[Address(RVA = "0xB720E8", Offset = "0xB720E8", VA = "0xB720E8")]
	public static extern uint CSharp_AkDurationCallbackInfo_mediaID_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004109")]
	[Address(RVA = "0xB72180", Offset = "0xB72180", VA = "0xB72180")]
	public static extern bool CSharp_AkDurationCallbackInfo_bStreaming_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600410A")]
	[Address(RVA = "0xB72220", Offset = "0xB72220", VA = "0xB72220")]
	public static extern IntPtr CSharp_new_AkDurationCallbackInfo();

	[PreserveSig]
	[Token(Token = "0x600410B")]
	[Address(RVA = "0xB722A8", Offset = "0xB722A8", VA = "0xB722A8")]
	public static extern void CSharp_delete_AkDurationCallbackInfo(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600410C")]
	[Address(RVA = "0xB72340", Offset = "0xB72340", VA = "0xB72340")]
	public static extern uint CSharp_AkDynamicSequenceItemCallbackInfo_playingID_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600410D")]
	[Address(RVA = "0xB723D8", Offset = "0xB723D8", VA = "0xB723D8")]
	public static extern uint CSharp_AkDynamicSequenceItemCallbackInfo_audioNodeID_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600410E")]
	[Address(RVA = "0xB72470", Offset = "0xB72470", VA = "0xB72470")]
	public static extern IntPtr CSharp_AkDynamicSequenceItemCallbackInfo_pCustomInfo_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600410F")]
	[Address(RVA = "0xB72508", Offset = "0xB72508", VA = "0xB72508")]
	public static extern IntPtr CSharp_new_AkDynamicSequenceItemCallbackInfo();

	[PreserveSig]
	[Token(Token = "0x6004110")]
	[Address(RVA = "0xB72590", Offset = "0xB72590", VA = "0xB72590")]
	public static extern void CSharp_delete_AkDynamicSequenceItemCallbackInfo(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004111")]
	[Address(RVA = "0xB35A34", Offset = "0xB35A34", VA = "0xB35A34")]
	public static extern uint CSharp_AkMusicSyncCallbackInfo_playingID_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004112")]
	[Address(RVA = "0xB35B34", Offset = "0xB35B34", VA = "0xB35B34")]
	public static extern int CSharp_AkMusicSyncCallbackInfo_segmentInfo_iCurrentPosition_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004113")]
	[Address(RVA = "0xB35C34", Offset = "0xB35C34", VA = "0xB35C34")]
	public static extern int CSharp_AkMusicSyncCallbackInfo_segmentInfo_iPreEntryDuration_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004114")]
	[Address(RVA = "0xB35D34", Offset = "0xB35D34", VA = "0xB35D34")]
	public static extern int CSharp_AkMusicSyncCallbackInfo_segmentInfo_iActiveDuration_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004115")]
	[Address(RVA = "0xB35E34", Offset = "0xB35E34", VA = "0xB35E34")]
	public static extern int CSharp_AkMusicSyncCallbackInfo_segmentInfo_iPostExitDuration_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004116")]
	[Address(RVA = "0xB35F34", Offset = "0xB35F34", VA = "0xB35F34")]
	public static extern int CSharp_AkMusicSyncCallbackInfo_segmentInfo_iRemainingLookAheadTime_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004117")]
	[Address(RVA = "0xB36034", Offset = "0xB36034", VA = "0xB36034")]
	public static extern float CSharp_AkMusicSyncCallbackInfo_segmentInfo_fBeatDuration_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004118")]
	[Address(RVA = "0xB36134", Offset = "0xB36134", VA = "0xB36134")]
	public static extern float CSharp_AkMusicSyncCallbackInfo_segmentInfo_fBarDuration_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004119")]
	[Address(RVA = "0xB36234", Offset = "0xB36234", VA = "0xB36234")]
	public static extern float CSharp_AkMusicSyncCallbackInfo_segmentInfo_fGridDuration_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600411A")]
	[Address(RVA = "0xB36334", Offset = "0xB36334", VA = "0xB36334")]
	public static extern float CSharp_AkMusicSyncCallbackInfo_segmentInfo_fGridOffset_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600411B")]
	[Address(RVA = "0xB36434", Offset = "0xB36434", VA = "0xB36434")]
	public static extern int CSharp_AkMusicSyncCallbackInfo_musicSyncType_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600411C")]
	[Address(RVA = "0xB36564", Offset = "0xB36564", VA = "0xB36564")]
	public static extern IntPtr CSharp_AkMusicSyncCallbackInfo_userCueName_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600411D")]
	[Address(RVA = "0xB35658", Offset = "0xB35658", VA = "0xB35658")]
	public static extern IntPtr CSharp_new_AkMusicSyncCallbackInfo();

	[PreserveSig]
	[Token(Token = "0x600411E")]
	[Address(RVA = "0xB35934", Offset = "0xB35934", VA = "0xB35934")]
	public static extern void CSharp_delete_AkMusicSyncCallbackInfo(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600411F")]
	[Address(RVA = "0xB34B34", Offset = "0xB34B34", VA = "0xB34B34")]
	public static extern uint CSharp_AkMusicPlaylistCallbackInfo_playlistID_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004120")]
	[Address(RVA = "0xB34C34", Offset = "0xB34C34", VA = "0xB34C34")]
	public static extern uint CSharp_AkMusicPlaylistCallbackInfo_uNumPlaylistItems_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004121")]
	[Address(RVA = "0xB34D34", Offset = "0xB34D34", VA = "0xB34D34")]
	public static extern uint CSharp_AkMusicPlaylistCallbackInfo_uPlaylistSelection_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004122")]
	[Address(RVA = "0xB34E34", Offset = "0xB34E34", VA = "0xB34E34")]
	public static extern uint CSharp_AkMusicPlaylistCallbackInfo_uPlaylistItemDone_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004123")]
	[Address(RVA = "0xB3474C", Offset = "0xB3474C", VA = "0xB3474C")]
	public static extern IntPtr CSharp_new_AkMusicPlaylistCallbackInfo();

	[PreserveSig]
	[Token(Token = "0x6004124")]
	[Address(RVA = "0xB34A34", Offset = "0xB34A34", VA = "0xB34A34")]
	public static extern void CSharp_delete_AkMusicPlaylistCallbackInfo(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004125")]
	[Address(RVA = "0xB72628", Offset = "0xB72628", VA = "0xB72628")]
	public static extern uint CSharp_AkBankCallbackInfo_bankID_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004126")]
	[Address(RVA = "0xB726C0", Offset = "0xB726C0", VA = "0xB726C0")]
	public static extern IntPtr CSharp_AkBankCallbackInfo_inMemoryBankPtr_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004127")]
	[Address(RVA = "0xB72758", Offset = "0xB72758", VA = "0xB72758")]
	public static extern int CSharp_AkBankCallbackInfo_loadResult_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004128")]
	[Address(RVA = "0xB727F0", Offset = "0xB727F0", VA = "0xB727F0")]
	public static extern int CSharp_AkBankCallbackInfo_memPoolId_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004129")]
	[Address(RVA = "0xB72888", Offset = "0xB72888", VA = "0xB72888")]
	public static extern IntPtr CSharp_new_AkBankCallbackInfo();

	[PreserveSig]
	[Token(Token = "0x600412A")]
	[Address(RVA = "0xB72910", Offset = "0xB72910", VA = "0xB72910")]
	public static extern void CSharp_delete_AkBankCallbackInfo(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600412B")]
	[Address(RVA = "0xB34010", Offset = "0xB34010", VA = "0xB34010")]
	public static extern int CSharp_AkMonitoringCallbackInfo_errorCode_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600412C")]
	[Address(RVA = "0xB34110", Offset = "0xB34110", VA = "0xB34110")]
	public static extern int CSharp_AkMonitoringCallbackInfo_errorLevel_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600412D")]
	[Address(RVA = "0xB34210", Offset = "0xB34210", VA = "0xB34210")]
	public static extern uint CSharp_AkMonitoringCallbackInfo_playingID_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600412E")]
	[Address(RVA = "0xB34310", Offset = "0xB34310", VA = "0xB34310")]
	public static extern ulong CSharp_AkMonitoringCallbackInfo_gameObjID_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600412F")]
	[Address(RVA = "0xB34440", Offset = "0xB34440", VA = "0xB34440")]
	public static extern IntPtr CSharp_AkMonitoringCallbackInfo_message_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004130")]
	[Address(RVA = "0xB33C94", Offset = "0xB33C94", VA = "0xB33C94")]
	public static extern IntPtr CSharp_new_AkMonitoringCallbackInfo();

	[PreserveSig]
	[Token(Token = "0x6004131")]
	[Address(RVA = "0xB33F10", Offset = "0xB33F10", VA = "0xB33F10")]
	public static extern void CSharp_delete_AkMonitoringCallbackInfo(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004132")]
	[Address(RVA = "0xB729A8", Offset = "0xB729A8", VA = "0xB729A8")]
	public static extern bool CSharp_AkAudioInterruptionCallbackInfo_bEnterInterruption_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004133")]
	[Address(RVA = "0xB72A48", Offset = "0xB72A48", VA = "0xB72A48")]
	public static extern IntPtr CSharp_new_AkAudioInterruptionCallbackInfo();

	[PreserveSig]
	[Token(Token = "0x6004134")]
	[Address(RVA = "0xB72AD0", Offset = "0xB72AD0", VA = "0xB72AD0")]
	public static extern void CSharp_delete_AkAudioInterruptionCallbackInfo(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004135")]
	[Address(RVA = "0xB72B68", Offset = "0xB72B68", VA = "0xB72B68")]
	public static extern bool CSharp_AkAudioSourceChangeCallbackInfo_bOtherAudioPlaying_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004136")]
	[Address(RVA = "0xB72C08", Offset = "0xB72C08", VA = "0xB72C08")]
	public static extern IntPtr CSharp_new_AkAudioSourceChangeCallbackInfo();

	[PreserveSig]
	[Token(Token = "0x6004137")]
	[Address(RVA = "0xB72C90", Offset = "0xB72C90", VA = "0xB72C90")]
	public static extern void CSharp_delete_AkAudioSourceChangeCallbackInfo(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004138")]
	[Address(RVA = "0xB72D28", Offset = "0xB72D28", VA = "0xB72D28")]
	public static extern int CSharp_AkCallbackSerializer_Init(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004139")]
	[Address(RVA = "0xB72DD0", Offset = "0xB72DD0", VA = "0xB72DD0")]
	public static extern void CSharp_AkCallbackSerializer_Term();

	[PreserveSig]
	[Token(Token = "0x600413A")]
	[Address(RVA = "0xB72E58", Offset = "0xB72E58", VA = "0xB72E58")]
	public static extern IntPtr CSharp_AkCallbackSerializer_Lock();

	[PreserveSig]
	[Token(Token = "0x600413B")]
	[Address(RVA = "0xB72EE0", Offset = "0xB72EE0", VA = "0xB72EE0")]
	public static extern void CSharp_AkCallbackSerializer_SetLocalOutput(uint jarg1);

	[PreserveSig]
	[Token(Token = "0x600413C")]
	[Address(RVA = "0xB72F78", Offset = "0xB72F78", VA = "0xB72F78")]
	public static extern void CSharp_AkCallbackSerializer_Unlock();

	[PreserveSig]
	[Token(Token = "0x600413D")]
	[Address(RVA = "0xB73000", Offset = "0xB73000", VA = "0xB73000")]
	public static extern int CSharp_AkCallbackSerializer_AudioSourceChangeCallbackFunc(bool jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x600413E")]
	[Address(RVA = "0xB730A8", Offset = "0xB730A8", VA = "0xB730A8")]
	public static extern IntPtr CSharp_new_AkCallbackSerializer();

	[PreserveSig]
	[Token(Token = "0x600413F")]
	[Address(RVA = "0xB73130", Offset = "0xB73130", VA = "0xB73130")]
	public static extern void CSharp_delete_AkCallbackSerializer(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004140")]
	[Address(RVA = "0xB5DB84", Offset = "0xB5DB84", VA = "0xB5DB84")]
	public static extern int CSharp_PostCode__SWIG_0(int jarg1, int jarg2, uint jarg3, ulong jarg4, uint jarg5, bool jarg6);

	[PreserveSig]
	[Token(Token = "0x6004141")]
	[Address(RVA = "0xB5DD28", Offset = "0xB5DD28", VA = "0xB5DD28")]
	public static extern int CSharp_PostCode__SWIG_1(int jarg1, int jarg2, uint jarg3, ulong jarg4, uint jarg5);

	[PreserveSig]
	[Token(Token = "0x6004142")]
	[Address(RVA = "0xB5DEB4", Offset = "0xB5DEB4", VA = "0xB5DEB4")]
	public static extern int CSharp_PostCode__SWIG_2(int jarg1, int jarg2, uint jarg3, ulong jarg4);

	[PreserveSig]
	[Token(Token = "0x6004143")]
	[Address(RVA = "0xB5DFF0", Offset = "0xB5DFF0", VA = "0xB5DFF0")]
	public static extern int CSharp_PostCode__SWIG_3(int jarg1, int jarg2, uint jarg3);

	[PreserveSig]
	[Token(Token = "0x6004144")]
	[Address(RVA = "0xB5E114", Offset = "0xB5E114", VA = "0xB5E114")]
	public static extern int CSharp_PostCode__SWIG_4(int jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x6004145")]
	[Address(RVA = "0xB5E298", Offset = "0xB5E298", VA = "0xB5E298")]
	public static extern int CSharp_PostString__SWIG_0(string jarg1, int jarg2, uint jarg3, ulong jarg4, uint jarg5, bool jarg6);

	[PreserveSig]
	[Token(Token = "0x6004146")]
	[Address(RVA = "0xB5E454", Offset = "0xB5E454", VA = "0xB5E454")]
	public static extern int CSharp_PostString__SWIG_1(string jarg1, int jarg2, uint jarg3, ulong jarg4, uint jarg5);

	[PreserveSig]
	[Token(Token = "0x6004147")]
	[Address(RVA = "0xB5E5F8", Offset = "0xB5E5F8", VA = "0xB5E5F8")]
	public static extern int CSharp_PostString__SWIG_2(string jarg1, int jarg2, uint jarg3, ulong jarg4);

	[PreserveSig]
	[Token(Token = "0x6004148")]
	[Address(RVA = "0xB5E74C", Offset = "0xB5E74C", VA = "0xB5E74C")]
	public static extern int CSharp_PostString__SWIG_3(string jarg1, int jarg2, uint jarg3);

	[PreserveSig]
	[Token(Token = "0x6004149")]
	[Address(RVA = "0xB5E888", Offset = "0xB5E888", VA = "0xB5E888")]
	public static extern int CSharp_PostString__SWIG_4(string jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x600414A")]
	[Address(RVA = "0xB5E9A4", Offset = "0xB5E9A4", VA = "0xB5E9A4")]
	public static extern int CSharp_GetTimeStamp();

	[PreserveSig]
	[Token(Token = "0x600414B")]
	[Address(RVA = "0xB5EA90", Offset = "0xB5EA90", VA = "0xB5EA90")]
	public static extern uint CSharp_GetNumNonZeroBits(uint jarg1);

	[PreserveSig]
	[Token(Token = "0x600414C")]
	[Address(RVA = "0xB5EBB4", Offset = "0xB5EBB4", VA = "0xB5EBB4")]
	public static extern uint CSharp_ResolveDialogueEvent__SWIG_0(uint jarg1, [In] uint[] jarg2, uint jarg3, uint jarg4);

	[PreserveSig]
	[Token(Token = "0x600414D")]
	[Address(RVA = "0xB5ECF8", Offset = "0xB5ECF8", VA = "0xB5ECF8")]
	public static extern uint CSharp_ResolveDialogueEvent__SWIG_1(uint jarg1, [In] uint[] jarg2, uint jarg3);

	[PreserveSig]
	[Token(Token = "0x600414E")]
	[Address(RVA = "0xB5EE2C", Offset = "0xB5EE2C", VA = "0xB5EE2C")]
	public static extern int CSharp_GetDialogueEventCustomPropertyValue__SWIG_0(uint jarg1, uint jarg2, out int jarg3);

	[PreserveSig]
	[Token(Token = "0x600414F")]
	[Address(RVA = "0xB5EF64", Offset = "0xB5EF64", VA = "0xB5EF64")]
	public static extern int CSharp_GetDialogueEventCustomPropertyValue__SWIG_1(uint jarg1, uint jarg2, out float jarg3);

	[PreserveSig]
	[Token(Token = "0x6004150")]
	[Address(RVA = "0xB3F9FC", Offset = "0xB3F9FC", VA = "0xB3F9FC")]
	public static extern void CSharp_AkPositioningInfo_fCenterPct_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6004151")]
	[Address(RVA = "0xB3FB0C", Offset = "0xB3FB0C", VA = "0xB3FB0C")]
	public static extern float CSharp_AkPositioningInfo_fCenterPct_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004152")]
	[Address(RVA = "0xB3FC1C", Offset = "0xB3FC1C", VA = "0xB3FC1C")]
	public static extern void CSharp_AkPositioningInfo_pannerType_set(IntPtr jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x6004153")]
	[Address(RVA = "0xB3FD2C", Offset = "0xB3FD2C", VA = "0xB3FD2C")]
	public static extern int CSharp_AkPositioningInfo_pannerType_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004154")]
	[Address(RVA = "0xB3FE3C", Offset = "0xB3FE3C", VA = "0xB3FE3C")]
	public static extern void CSharp_AkPositioningInfo_posSourceType_set(IntPtr jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x6004155")]
	[Address(RVA = "0xB3FF4C", Offset = "0xB3FF4C", VA = "0xB3FF4C")]
	public static extern int CSharp_AkPositioningInfo_posSourceType_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004156")]
	[Address(RVA = "0xB4005C", Offset = "0xB4005C", VA = "0xB4005C")]
	public static extern void CSharp_AkPositioningInfo_bUpdateEachFrame_set(IntPtr jarg1, bool jarg2);

	[PreserveSig]
	[Token(Token = "0x6004157")]
	[Address(RVA = "0xB4016C", Offset = "0xB4016C", VA = "0xB4016C")]
	public static extern bool CSharp_AkPositioningInfo_bUpdateEachFrame_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004158")]
	[Address(RVA = "0xB40284", Offset = "0xB40284", VA = "0xB40284")]
	public static extern void CSharp_AkPositioningInfo_e3DSpatializationMode_set(IntPtr jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x6004159")]
	[Address(RVA = "0xB40394", Offset = "0xB40394", VA = "0xB40394")]
	public static extern int CSharp_AkPositioningInfo_e3DSpatializationMode_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600415A")]
	[Address(RVA = "0xB404A4", Offset = "0xB404A4", VA = "0xB404A4")]
	public static extern void CSharp_AkPositioningInfo_bUseAttenuation_set(IntPtr jarg1, bool jarg2);

	[PreserveSig]
	[Token(Token = "0x600415B")]
	[Address(RVA = "0xB405B4", Offset = "0xB405B4", VA = "0xB405B4")]
	public static extern bool CSharp_AkPositioningInfo_bUseAttenuation_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600415C")]
	[Address(RVA = "0xB406CC", Offset = "0xB406CC", VA = "0xB406CC")]
	public static extern void CSharp_AkPositioningInfo_bUseConeAttenuation_set(IntPtr jarg1, bool jarg2);

	[PreserveSig]
	[Token(Token = "0x600415D")]
	[Address(RVA = "0xB407DC", Offset = "0xB407DC", VA = "0xB407DC")]
	public static extern bool CSharp_AkPositioningInfo_bUseConeAttenuation_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600415E")]
	[Address(RVA = "0xB408F4", Offset = "0xB408F4", VA = "0xB408F4")]
	public static extern void CSharp_AkPositioningInfo_fInnerAngle_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x600415F")]
	[Address(RVA = "0xB40A04", Offset = "0xB40A04", VA = "0xB40A04")]
	public static extern float CSharp_AkPositioningInfo_fInnerAngle_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004160")]
	[Address(RVA = "0xB40B14", Offset = "0xB40B14", VA = "0xB40B14")]
	public static extern void CSharp_AkPositioningInfo_fOuterAngle_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6004161")]
	[Address(RVA = "0xB40C24", Offset = "0xB40C24", VA = "0xB40C24")]
	public static extern float CSharp_AkPositioningInfo_fOuterAngle_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004162")]
	[Address(RVA = "0xB40D34", Offset = "0xB40D34", VA = "0xB40D34")]
	public static extern void CSharp_AkPositioningInfo_fConeMaxAttenuation_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6004163")]
	[Address(RVA = "0xB40E44", Offset = "0xB40E44", VA = "0xB40E44")]
	public static extern float CSharp_AkPositioningInfo_fConeMaxAttenuation_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004164")]
	[Address(RVA = "0xB40F54", Offset = "0xB40F54", VA = "0xB40F54")]
	public static extern void CSharp_AkPositioningInfo_LPFCone_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6004165")]
	[Address(RVA = "0xB41064", Offset = "0xB41064", VA = "0xB41064")]
	public static extern float CSharp_AkPositioningInfo_LPFCone_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004166")]
	[Address(RVA = "0xB41174", Offset = "0xB41174", VA = "0xB41174")]
	public static extern void CSharp_AkPositioningInfo_HPFCone_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6004167")]
	[Address(RVA = "0xB41284", Offset = "0xB41284", VA = "0xB41284")]
	public static extern float CSharp_AkPositioningInfo_HPFCone_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004168")]
	[Address(RVA = "0xB41394", Offset = "0xB41394", VA = "0xB41394")]
	public static extern void CSharp_AkPositioningInfo_fMaxDistance_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6004169")]
	[Address(RVA = "0xB414A4", Offset = "0xB414A4", VA = "0xB414A4")]
	public static extern float CSharp_AkPositioningInfo_fMaxDistance_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600416A")]
	[Address(RVA = "0xB415B4", Offset = "0xB415B4", VA = "0xB415B4")]
	public static extern void CSharp_AkPositioningInfo_fVolDryAtMaxDist_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x600416B")]
	[Address(RVA = "0xB416C4", Offset = "0xB416C4", VA = "0xB416C4")]
	public static extern float CSharp_AkPositioningInfo_fVolDryAtMaxDist_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600416C")]
	[Address(RVA = "0xB417D4", Offset = "0xB417D4", VA = "0xB417D4")]
	public static extern void CSharp_AkPositioningInfo_fVolAuxGameDefAtMaxDist_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x600416D")]
	[Address(RVA = "0xB418E4", Offset = "0xB418E4", VA = "0xB418E4")]
	public static extern float CSharp_AkPositioningInfo_fVolAuxGameDefAtMaxDist_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600416E")]
	[Address(RVA = "0xB419F4", Offset = "0xB419F4", VA = "0xB419F4")]
	public static extern void CSharp_AkPositioningInfo_fVolAuxUserDefAtMaxDist_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x600416F")]
	[Address(RVA = "0xB41B04", Offset = "0xB41B04", VA = "0xB41B04")]
	public static extern float CSharp_AkPositioningInfo_fVolAuxUserDefAtMaxDist_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004170")]
	[Address(RVA = "0xB41C14", Offset = "0xB41C14", VA = "0xB41C14")]
	public static extern void CSharp_AkPositioningInfo_LPFValueAtMaxDist_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6004171")]
	[Address(RVA = "0xB41D24", Offset = "0xB41D24", VA = "0xB41D24")]
	public static extern float CSharp_AkPositioningInfo_LPFValueAtMaxDist_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004172")]
	[Address(RVA = "0xB41E34", Offset = "0xB41E34", VA = "0xB41E34")]
	public static extern void CSharp_AkPositioningInfo_HPFValueAtMaxDist_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6004173")]
	[Address(RVA = "0xB41F44", Offset = "0xB41F44", VA = "0xB41F44")]
	public static extern float CSharp_AkPositioningInfo_HPFValueAtMaxDist_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004174")]
	[Address(RVA = "0xB3F670", Offset = "0xB3F670", VA = "0xB3F670")]
	public static extern IntPtr CSharp_new_AkPositioningInfo();

	[PreserveSig]
	[Token(Token = "0x6004175")]
	[Address(RVA = "0xB3F8EC", Offset = "0xB3F8EC", VA = "0xB3F8EC")]
	public static extern void CSharp_delete_AkPositioningInfo(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004176")]
	[Address(RVA = "0xB36AB4", Offset = "0xB36AB4", VA = "0xB36AB4")]
	public static extern void CSharp_AkObjectInfo_objID_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004177")]
	[Address(RVA = "0xB36BC4", Offset = "0xB36BC4", VA = "0xB36BC4")]
	public static extern uint CSharp_AkObjectInfo_objID_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004178")]
	[Address(RVA = "0xB36CD4", Offset = "0xB36CD4", VA = "0xB36CD4")]
	public static extern void CSharp_AkObjectInfo_parentID_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004179")]
	[Address(RVA = "0xB36DE4", Offset = "0xB36DE4", VA = "0xB36DE4")]
	public static extern uint CSharp_AkObjectInfo_parentID_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600417A")]
	[Address(RVA = "0xB36EF4", Offset = "0xB36EF4", VA = "0xB36EF4")]
	public static extern void CSharp_AkObjectInfo_iDepth_set(IntPtr jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x600417B")]
	[Address(RVA = "0xB37004", Offset = "0xB37004", VA = "0xB37004")]
	public static extern int CSharp_AkObjectInfo_iDepth_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600417C")]
	[Address(RVA = "0xB36728", Offset = "0xB36728", VA = "0xB36728")]
	public static extern IntPtr CSharp_new_AkObjectInfo();

	[PreserveSig]
	[Token(Token = "0x600417D")]
	[Address(RVA = "0xB369A4", Offset = "0xB369A4", VA = "0xB369A4")]
	public static extern void CSharp_delete_AkObjectInfo(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600417E")]
	[Address(RVA = "0xB5F0D8", Offset = "0xB5F0D8", VA = "0xB5F0D8")]
	public static extern int CSharp_GetPosition(ulong jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x600417F")]
	[Address(RVA = "0xB5F244", Offset = "0xB5F244", VA = "0xB5F244")]
	public static extern int CSharp_GetListenerPosition(ulong jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6004180")]
	[Address(RVA = "0xB5F3B8", Offset = "0xB5F3B8", VA = "0xB5F3B8")]
	public static extern int CSharp_GetRTPCValue__SWIG_0(uint jarg1, ulong jarg2, uint jarg3, out float jarg4, ref int jarg5);

	[PreserveSig]
	[Token(Token = "0x6004181")]
	[Address(RVA = "0xB5F558", Offset = "0xB5F558", VA = "0xB5F558")]
	public static extern int CSharp_GetRTPCValue__SWIG_1(string jarg1, ulong jarg2, uint jarg3, out float jarg4, ref int jarg5);

	[PreserveSig]
	[Token(Token = "0x6004182")]
	[Address(RVA = "0xB5F6F8", Offset = "0xB5F6F8", VA = "0xB5F6F8")]
	public static extern int CSharp_GetSwitch__SWIG_0(uint jarg1, ulong jarg2, out uint jarg3);

	[PreserveSig]
	[Token(Token = "0x6004183")]
	[Address(RVA = "0xB5F860", Offset = "0xB5F860", VA = "0xB5F860")]
	public static extern int CSharp_GetSwitch__SWIG_1(string jarg1, ulong jarg2, out uint jarg3);

	[PreserveSig]
	[Token(Token = "0x6004184")]
	[Address(RVA = "0xB5F9A4", Offset = "0xB5F9A4", VA = "0xB5F9A4")]
	public static extern int CSharp_GetState__SWIG_0(uint jarg1, out uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004185")]
	[Address(RVA = "0xB5FACC", Offset = "0xB5FACC", VA = "0xB5FACC")]
	public static extern int CSharp_GetState__SWIG_1(string jarg1, out uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004186")]
	[Address(RVA = "0xB5FC68", Offset = "0xB5FC68", VA = "0xB5FC68")]
	public static extern int CSharp_GetGameObjectAuxSendValues(ulong jarg1, IntPtr jarg2, ref uint jarg3);

	[PreserveSig]
	[Token(Token = "0x6004187")]
	[Address(RVA = "0xB5FDE4", Offset = "0xB5FDE4", VA = "0xB5FDE4")]
	public static extern int CSharp_GetGameObjectDryLevelValue(ulong jarg1, ulong jarg2, out float jarg3);

	[PreserveSig]
	[Token(Token = "0x6004188")]
	[Address(RVA = "0xB5FF7C", Offset = "0xB5FF7C", VA = "0xB5FF7C")]
	public static extern int CSharp_GetObjectObstructionAndOcclusion(ulong jarg1, ulong jarg2, out float jarg3, out float jarg4);

	[PreserveSig]
	[Token(Token = "0x6004189")]
	[Address(RVA = "0xB60100", Offset = "0xB60100", VA = "0xB60100")]
	public static extern int CSharp_QueryAudioObjectIDs__SWIG_0(uint jarg1, ref uint jarg2, IntPtr jarg3);

	[PreserveSig]
	[Token(Token = "0x600418A")]
	[Address(RVA = "0xB60260", Offset = "0xB60260", VA = "0xB60260")]
	public static extern int CSharp_QueryAudioObjectIDs__SWIG_1(string jarg1, ref uint jarg2, IntPtr jarg3);

	[PreserveSig]
	[Token(Token = "0x600418B")]
	[Address(RVA = "0xB603D0", Offset = "0xB603D0", VA = "0xB603D0")]
	public static extern int CSharp_GetPositioningInfo(uint jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x600418C")]
	[Address(RVA = "0xB60514", Offset = "0xB60514", VA = "0xB60514")]
	public static extern bool CSharp_GetIsGameObjectActive(ulong jarg1);

	[PreserveSig]
	[Token(Token = "0x600418D")]
	[Address(RVA = "0xB60650", Offset = "0xB60650", VA = "0xB60650")]
	public static extern float CSharp_GetMaxRadius(ulong jarg1);

	[PreserveSig]
	[Token(Token = "0x600418E")]
	[Address(RVA = "0xB6074C", Offset = "0xB6074C", VA = "0xB6074C")]
	public static extern uint CSharp_GetEventIDFromPlayingID(uint jarg1);

	[PreserveSig]
	[Token(Token = "0x600418F")]
	[Address(RVA = "0xB60848", Offset = "0xB60848", VA = "0xB60848")]
	public static extern ulong CSharp_GetGameObjectFromPlayingID(uint jarg1);

	[PreserveSig]
	[Token(Token = "0x6004190")]
	[Address(RVA = "0xB60994", Offset = "0xB60994", VA = "0xB60994")]
	public static extern int CSharp_GetPlayingIDsFromGameObject(ulong jarg1, ref uint jarg2, [Out] uint[] jarg3);

	[PreserveSig]
	[Token(Token = "0x6004191")]
	[Address(RVA = "0xB60B44", Offset = "0xB60B44", VA = "0xB60B44")]
	public static extern int CSharp_GetCustomPropertyValue__SWIG_0(uint jarg1, uint jarg2, out int jarg3);

	[PreserveSig]
	[Token(Token = "0x6004192")]
	[Address(RVA = "0xB60C7C", Offset = "0xB60C7C", VA = "0xB60C7C")]
	public static extern int CSharp_GetCustomPropertyValue__SWIG_1(uint jarg1, uint jarg2, out float jarg3);

	[PreserveSig]
	[Token(Token = "0x6004193")]
	[Address(RVA = "0xB60D9C", Offset = "0xB60D9C", VA = "0xB60D9C")]
	public static extern void CSharp_AK_SPEAKER_SETUP_FIX_LEFT_TO_CENTER(ref uint jarg1);

	[PreserveSig]
	[Token(Token = "0x6004194")]
	[Address(RVA = "0xB60E98", Offset = "0xB60E98", VA = "0xB60E98")]
	public static extern void CSharp_AK_SPEAKER_SETUP_FIX_REAR_TO_SIDE(ref uint jarg1);

	[PreserveSig]
	[Token(Token = "0x6004195")]
	[Address(RVA = "0xB60F94", Offset = "0xB60F94", VA = "0xB60F94")]
	public static extern void CSharp_AK_SPEAKER_SETUP_CONVERT_TO_SUPPORTED(ref uint jarg1);

	[PreserveSig]
	[Token(Token = "0x6004196")]
	[Address(RVA = "0xB61090", Offset = "0xB61090", VA = "0xB61090")]
	public static extern byte CSharp_ChannelMaskToNumChannels(uint jarg1);

	[PreserveSig]
	[Token(Token = "0x6004197")]
	[Address(RVA = "0xB6118C", Offset = "0xB6118C", VA = "0xB6118C")]
	public static extern uint CSharp_ChannelMaskFromNumChannels(uint jarg1);

	[PreserveSig]
	[Token(Token = "0x6004198")]
	[Address(RVA = "0xB61298", Offset = "0xB61298", VA = "0xB61298")]
	public static extern byte CSharp_ChannelBitToIndex(uint jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004199")]
	[Address(RVA = "0xB613A4", Offset = "0xB613A4", VA = "0xB613A4")]
	public static extern bool CSharp_HasSurroundChannels(uint jarg1);

	[PreserveSig]
	[Token(Token = "0x600419A")]
	[Address(RVA = "0xB614A8", Offset = "0xB614A8", VA = "0xB614A8")]
	public static extern bool CSharp_HasStrictlyOnePairOfSurroundChannels(uint jarg1);

	[PreserveSig]
	[Token(Token = "0x600419B")]
	[Address(RVA = "0xB615AC", Offset = "0xB615AC", VA = "0xB615AC")]
	public static extern bool CSharp_HasSideAndRearChannels(uint jarg1);

	[PreserveSig]
	[Token(Token = "0x600419C")]
	[Address(RVA = "0xB616B0", Offset = "0xB616B0", VA = "0xB616B0")]
	public static extern bool CSharp_HasHeightChannels(uint jarg1);

	[PreserveSig]
	[Token(Token = "0x600419D")]
	[Address(RVA = "0xB617B4", Offset = "0xB617B4", VA = "0xB617B4")]
	public static extern uint CSharp_BackToSideChannels(uint jarg1);

	[PreserveSig]
	[Token(Token = "0x600419E")]
	[Address(RVA = "0xB618C8", Offset = "0xB618C8", VA = "0xB618C8")]
	public static extern uint CSharp_StdChannelIndexToDisplayIndex(int jarg1, uint jarg2, uint jarg3);

	[PreserveSig]
	[Token(Token = "0x600419F")]
	[Address(RVA = "0xB731C8", Offset = "0xB731C8", VA = "0xB731C8")]
	public static extern void CSharp_AkChannelConfig_uNumChannels_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x60041A0")]
	[Address(RVA = "0xB73270", Offset = "0xB73270", VA = "0xB73270")]
	public static extern uint CSharp_AkChannelConfig_uNumChannels_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041A1")]
	[Address(RVA = "0xB73308", Offset = "0xB73308", VA = "0xB73308")]
	public static extern void CSharp_AkChannelConfig_eConfigType_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x60041A2")]
	[Address(RVA = "0xB733B0", Offset = "0xB733B0", VA = "0xB733B0")]
	public static extern uint CSharp_AkChannelConfig_eConfigType_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041A3")]
	[Address(RVA = "0xB73448", Offset = "0xB73448", VA = "0xB73448")]
	public static extern void CSharp_AkChannelConfig_uChannelMask_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x60041A4")]
	[Address(RVA = "0xB734F0", Offset = "0xB734F0", VA = "0xB734F0")]
	public static extern uint CSharp_AkChannelConfig_uChannelMask_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041A5")]
	[Address(RVA = "0xB73588", Offset = "0xB73588", VA = "0xB73588")]
	public static extern IntPtr CSharp_new_AkChannelConfig__SWIG_0();

	[PreserveSig]
	[Token(Token = "0x60041A6")]
	[Address(RVA = "0xB73610", Offset = "0xB73610", VA = "0xB73610")]
	public static extern IntPtr CSharp_new_AkChannelConfig__SWIG_1(uint jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x60041A7")]
	[Address(RVA = "0xB736B8", Offset = "0xB736B8", VA = "0xB736B8")]
	public static extern void CSharp_AkChannelConfig_Clear(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041A8")]
	[Address(RVA = "0xB73750", Offset = "0xB73750", VA = "0xB73750")]
	public static extern void CSharp_AkChannelConfig_SetStandard(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x60041A9")]
	[Address(RVA = "0xB737F8", Offset = "0xB737F8", VA = "0xB737F8")]
	public static extern void CSharp_AkChannelConfig_SetStandardOrAnonymous(IntPtr jarg1, uint jarg2, uint jarg3);

	[PreserveSig]
	[Token(Token = "0x60041AA")]
	[Address(RVA = "0xB738A8", Offset = "0xB738A8", VA = "0xB738A8")]
	public static extern void CSharp_AkChannelConfig_SetAnonymous(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x60041AB")]
	[Address(RVA = "0xB73950", Offset = "0xB73950", VA = "0xB73950")]
	public static extern void CSharp_AkChannelConfig_SetAmbisonic(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x60041AC")]
	[Address(RVA = "0xB739F8", Offset = "0xB739F8", VA = "0xB739F8")]
	public static extern bool CSharp_AkChannelConfig_IsValid(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041AD")]
	[Address(RVA = "0xB73A98", Offset = "0xB73A98", VA = "0xB73A98")]
	public static extern uint CSharp_AkChannelConfig_Serialize(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041AE")]
	[Address(RVA = "0xB73B30", Offset = "0xB73B30", VA = "0xB73B30")]
	public static extern void CSharp_AkChannelConfig_Deserialize(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x60041AF")]
	[Address(RVA = "0xB73BD8", Offset = "0xB73BD8", VA = "0xB73BD8")]
	public static extern IntPtr CSharp_AkChannelConfig_RemoveLFE(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041B0")]
	[Address(RVA = "0xB73C70", Offset = "0xB73C70", VA = "0xB73C70")]
	public static extern IntPtr CSharp_AkChannelConfig_RemoveCenter(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041B1")]
	[Address(RVA = "0xB73D08", Offset = "0xB73D08", VA = "0xB73D08")]
	public static extern bool CSharp_AkChannelConfig_IsChannelConfigSupported(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041B2")]
	[Address(RVA = "0xB73DA8", Offset = "0xB73DA8", VA = "0xB73DA8")]
	public static extern void CSharp_delete_AkChannelConfig(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041B3")]
	[Address(RVA = "0xB73E40", Offset = "0xB73E40", VA = "0xB73E40")]
	public static extern IntPtr CSharp_new_AkImageSourceParams__SWIG_0();

	[PreserveSig]
	[Token(Token = "0x60041B4")]
	[Address(RVA = "0xB73EC8", Offset = "0xB73EC8", VA = "0xB73EC8")]
	public static extern IntPtr CSharp_new_AkImageSourceParams__SWIG_1(IntPtr jarg1, float jarg2, float jarg3);

	[PreserveSig]
	[Token(Token = "0x60041B5")]
	[Address(RVA = "0xB73F78", Offset = "0xB73F78", VA = "0xB73F78")]
	public static extern void CSharp_AkImageSourceParams_sourcePosition_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x60041B6")]
	[Address(RVA = "0xB74020", Offset = "0xB74020", VA = "0xB74020")]
	public static extern IntPtr CSharp_AkImageSourceParams_sourcePosition_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041B7")]
	[Address(RVA = "0xB740B8", Offset = "0xB740B8", VA = "0xB740B8")]
	public static extern void CSharp_AkImageSourceParams_fDistanceScalingFactor_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x60041B8")]
	[Address(RVA = "0xB74160", Offset = "0xB74160", VA = "0xB74160")]
	public static extern float CSharp_AkImageSourceParams_fDistanceScalingFactor_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041B9")]
	[Address(RVA = "0xB741F8", Offset = "0xB741F8", VA = "0xB741F8")]
	public static extern void CSharp_AkImageSourceParams_fLevel_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x60041BA")]
	[Address(RVA = "0xB742A0", Offset = "0xB742A0", VA = "0xB742A0")]
	public static extern float CSharp_AkImageSourceParams_fLevel_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041BB")]
	[Address(RVA = "0xB74338", Offset = "0xB74338", VA = "0xB74338")]
	public static extern void CSharp_delete_AkImageSourceParams(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041BC")]
	[Address(RVA = "0xB619D4", Offset = "0xB619D4", VA = "0xB619D4")]
	public static extern float CSharp_kDefaultMaxPathLength_get();

	[PreserveSig]
	[Token(Token = "0x60041BD")]
	[Address(RVA = "0xB61AC0", Offset = "0xB61AC0", VA = "0xB61AC0")]
	public static extern void CSharp_g_SpatialAudioPoolId_set(int jarg1);

	[PreserveSig]
	[Token(Token = "0x60041BE")]
	[Address(RVA = "0xB61BB4", Offset = "0xB61BB4", VA = "0xB61BB4")]
	public static extern int CSharp_g_SpatialAudioPoolId_get();

	[PreserveSig]
	[Token(Token = "0x60041BF")]
	[Address(RVA = "0xB743D0", Offset = "0xB743D0", VA = "0xB743D0")]
	public static extern int CSharp__ArrayPoolSpatialAudio_Get();

	[PreserveSig]
	[Token(Token = "0x60041C0")]
	[Address(RVA = "0xB74458", Offset = "0xB74458", VA = "0xB74458")]
	public static extern IntPtr CSharp_new__ArrayPoolSpatialAudio();

	[PreserveSig]
	[Token(Token = "0x60041C1")]
	[Address(RVA = "0xB744E0", Offset = "0xB744E0", VA = "0xB744E0")]
	public static extern void CSharp_delete__ArrayPoolSpatialAudio(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041C2")]
	[Address(RVA = "0xB74578", Offset = "0xB74578", VA = "0xB74578")]
	public static extern IntPtr CSharp_new_AkSpatialAudioInitSettings();

	[PreserveSig]
	[Token(Token = "0x60041C3")]
	[Address(RVA = "0xB74600", Offset = "0xB74600", VA = "0xB74600")]
	public static extern void CSharp_AkSpatialAudioInitSettings_uPoolID_set(IntPtr jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x60041C4")]
	[Address(RVA = "0xB746A8", Offset = "0xB746A8", VA = "0xB746A8")]
	public static extern int CSharp_AkSpatialAudioInitSettings_uPoolID_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041C5")]
	[Address(RVA = "0xB74740", Offset = "0xB74740", VA = "0xB74740")]
	public static extern void CSharp_AkSpatialAudioInitSettings_uPoolSize_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x60041C6")]
	[Address(RVA = "0xB747E8", Offset = "0xB747E8", VA = "0xB747E8")]
	public static extern uint CSharp_AkSpatialAudioInitSettings_uPoolSize_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041C7")]
	[Address(RVA = "0xB74880", Offset = "0xB74880", VA = "0xB74880")]
	public static extern void CSharp_AkSpatialAudioInitSettings_uMaxSoundPropagationDepth_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x60041C8")]
	[Address(RVA = "0xB74928", Offset = "0xB74928", VA = "0xB74928")]
	public static extern uint CSharp_AkSpatialAudioInitSettings_uMaxSoundPropagationDepth_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041C9")]
	[Address(RVA = "0xB749C0", Offset = "0xB749C0", VA = "0xB749C0")]
	public static extern void CSharp_AkSpatialAudioInitSettings_uDiffractionFlags_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x60041CA")]
	[Address(RVA = "0xB74A68", Offset = "0xB74A68", VA = "0xB74A68")]
	public static extern uint CSharp_AkSpatialAudioInitSettings_uDiffractionFlags_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041CB")]
	[Address(RVA = "0xB74B00", Offset = "0xB74B00", VA = "0xB74B00")]
	public static extern void CSharp_AkSpatialAudioInitSettings_fDiffractionShadowAttenFactor_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x60041CC")]
	[Address(RVA = "0xB74BA8", Offset = "0xB74BA8", VA = "0xB74BA8")]
	public static extern float CSharp_AkSpatialAudioInitSettings_fDiffractionShadowAttenFactor_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041CD")]
	[Address(RVA = "0xB74C40", Offset = "0xB74C40", VA = "0xB74C40")]
	public static extern void CSharp_AkSpatialAudioInitSettings_fDiffractionShadowDegrees_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x60041CE")]
	[Address(RVA = "0xB74CE8", Offset = "0xB74CE8", VA = "0xB74CE8")]
	public static extern float CSharp_AkSpatialAudioInitSettings_fDiffractionShadowDegrees_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041CF")]
	[Address(RVA = "0xB74D80", Offset = "0xB74D80", VA = "0xB74D80")]
	public static extern void CSharp_delete_AkSpatialAudioInitSettings(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041D0")]
	[Address(RVA = "0xB74E18", Offset = "0xB74E18", VA = "0xB74E18")]
	public static extern IntPtr CSharp_new_AkImageSourceSettings__SWIG_0();

	[PreserveSig]
	[Token(Token = "0x60041D1")]
	[Address(RVA = "0xB74EA0", Offset = "0xB74EA0", VA = "0xB74EA0")]
	public static extern IntPtr CSharp_new_AkImageSourceSettings__SWIG_1(IntPtr jarg1, float jarg2, float jarg3);

	[PreserveSig]
	[Token(Token = "0x60041D2")]
	[Address(RVA = "0xB74F50", Offset = "0xB74F50", VA = "0xB74F50")]
	public static extern void CSharp_delete_AkImageSourceSettings(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041D3")]
	[Address(RVA = "0xB74FE8", Offset = "0xB74FE8", VA = "0xB74FE8")]
	public static extern void CSharp_AkImageSourceSettings_SetOneTexture(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x60041D4")]
	[Address(RVA = "0xB75090", Offset = "0xB75090", VA = "0xB75090")]
	public static extern void CSharp_AkImageSourceSettings_SetName(IntPtr jarg1, string jarg2);

	[PreserveSig]
	[Token(Token = "0x60041D5")]
	[Address(RVA = "0xB7514C", Offset = "0xB7514C", VA = "0xB7514C")]
	public static extern void CSharp_AkImageSourceSettings_params__set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x60041D6")]
	[Address(RVA = "0xB751F4", Offset = "0xB751F4", VA = "0xB751F4")]
	public static extern IntPtr CSharp_AkImageSourceSettings_params__get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041D7")]
	[Address(RVA = "0xB7528C", Offset = "0xB7528C", VA = "0xB7528C")]
	public static extern IntPtr CSharp_new_AkEmitterSettings();

	[PreserveSig]
	[Token(Token = "0x60041D8")]
	[Address(RVA = "0xB75314", Offset = "0xB75314", VA = "0xB75314")]
	public static extern void CSharp_AkEmitterSettings_reflectAuxBusID_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x60041D9")]
	[Address(RVA = "0xB753BC", Offset = "0xB753BC", VA = "0xB753BC")]
	public static extern uint CSharp_AkEmitterSettings_reflectAuxBusID_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041DA")]
	[Address(RVA = "0xB75454", Offset = "0xB75454", VA = "0xB75454")]
	public static extern void CSharp_AkEmitterSettings_reflectionMaxPathLength_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x60041DB")]
	[Address(RVA = "0xB754FC", Offset = "0xB754FC", VA = "0xB754FC")]
	public static extern float CSharp_AkEmitterSettings_reflectionMaxPathLength_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041DC")]
	[Address(RVA = "0xB75594", Offset = "0xB75594", VA = "0xB75594")]
	public static extern void CSharp_AkEmitterSettings_reflectionsAuxBusGain_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x60041DD")]
	[Address(RVA = "0xB7563C", Offset = "0xB7563C", VA = "0xB7563C")]
	public static extern float CSharp_AkEmitterSettings_reflectionsAuxBusGain_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041DE")]
	[Address(RVA = "0xB756D4", Offset = "0xB756D4", VA = "0xB756D4")]
	public static extern void CSharp_AkEmitterSettings_reflectionsOrder_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x60041DF")]
	[Address(RVA = "0xB7577C", Offset = "0xB7577C", VA = "0xB7577C")]
	public static extern uint CSharp_AkEmitterSettings_reflectionsOrder_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041E0")]
	[Address(RVA = "0xB75814", Offset = "0xB75814", VA = "0xB75814")]
	public static extern void CSharp_AkEmitterSettings_reflectorFilterMask_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x60041E1")]
	[Address(RVA = "0xB758BC", Offset = "0xB758BC", VA = "0xB758BC")]
	public static extern uint CSharp_AkEmitterSettings_reflectorFilterMask_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041E2")]
	[Address(RVA = "0xB75954", Offset = "0xB75954", VA = "0xB75954")]
	public static extern void CSharp_AkEmitterSettings_roomReverbAuxBusGain_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x60041E3")]
	[Address(RVA = "0xB759FC", Offset = "0xB759FC", VA = "0xB759FC")]
	public static extern float CSharp_AkEmitterSettings_roomReverbAuxBusGain_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041E4")]
	[Address(RVA = "0xB75A94", Offset = "0xB75A94", VA = "0xB75A94")]
	public static extern void CSharp_AkEmitterSettings_useImageSources_set(IntPtr jarg1, byte jarg2);

	[PreserveSig]
	[Token(Token = "0x60041E5")]
	[Address(RVA = "0xB75B3C", Offset = "0xB75B3C", VA = "0xB75B3C")]
	public static extern byte CSharp_AkEmitterSettings_useImageSources_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041E6")]
	[Address(RVA = "0xB75BD4", Offset = "0xB75BD4", VA = "0xB75BD4")]
	public static extern void CSharp_delete_AkEmitterSettings(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041E7")]
	[Address(RVA = "0xB75C6C", Offset = "0xB75C6C", VA = "0xB75C6C")]
	public static extern IntPtr CSharp_new_AkTriangle();

	[PreserveSig]
	[Token(Token = "0x60041E8")]
	[Address(RVA = "0xB75CF4", Offset = "0xB75CF4", VA = "0xB75CF4")]
	public static extern void CSharp_AkTriangle_point0_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x60041E9")]
	[Address(RVA = "0xB75D9C", Offset = "0xB75D9C", VA = "0xB75D9C")]
	public static extern IntPtr CSharp_AkTriangle_point0_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041EA")]
	[Address(RVA = "0xB75E34", Offset = "0xB75E34", VA = "0xB75E34")]
	public static extern void CSharp_AkTriangle_point1_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x60041EB")]
	[Address(RVA = "0xB75EDC", Offset = "0xB75EDC", VA = "0xB75EDC")]
	public static extern IntPtr CSharp_AkTriangle_point1_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041EC")]
	[Address(RVA = "0xB75F74", Offset = "0xB75F74", VA = "0xB75F74")]
	public static extern void CSharp_AkTriangle_point2_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x60041ED")]
	[Address(RVA = "0xB7601C", Offset = "0xB7601C", VA = "0xB7601C")]
	public static extern IntPtr CSharp_AkTriangle_point2_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041EE")]
	[Address(RVA = "0xB760B4", Offset = "0xB760B4", VA = "0xB760B4")]
	public static extern void CSharp_AkTriangle_textureID_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x60041EF")]
	[Address(RVA = "0xB7615C", Offset = "0xB7615C", VA = "0xB7615C")]
	public static extern uint CSharp_AkTriangle_textureID_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041F0")]
	[Address(RVA = "0xB761F4", Offset = "0xB761F4", VA = "0xB761F4")]
	public static extern void CSharp_AkTriangle_reflectorChannelMask_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x60041F1")]
	[Address(RVA = "0xB7629C", Offset = "0xB7629C", VA = "0xB7629C")]
	public static extern uint CSharp_AkTriangle_reflectorChannelMask_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041F2")]
	[Address(RVA = "0xB76334", Offset = "0xB76334", VA = "0xB76334")]
	public static extern void CSharp_AkTriangle_strName_set(IntPtr jarg1, string jarg2);

	[PreserveSig]
	[Token(Token = "0x60041F3")]
	[Address(RVA = "0xB763F0", Offset = "0xB763F0", VA = "0xB763F0")]
	public static extern IntPtr CSharp_AkTriangle_strName_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041F4")]
	[Address(RVA = "0xB76488", Offset = "0xB76488", VA = "0xB76488")]
	public static extern void CSharp_delete_AkTriangle(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041F5")]
	[Address(RVA = "0xB76520", Offset = "0xB76520", VA = "0xB76520")]
	public static extern void CSharp_AkSoundPathInfo_imageSource_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x60041F6")]
	[Address(RVA = "0xB765C8", Offset = "0xB765C8", VA = "0xB765C8")]
	public static extern IntPtr CSharp_AkSoundPathInfo_imageSource_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041F7")]
	[Address(RVA = "0xB76660", Offset = "0xB76660", VA = "0xB76660")]
	public static extern void CSharp_AkSoundPathInfo_numReflections_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x60041F8")]
	[Address(RVA = "0xB76708", Offset = "0xB76708", VA = "0xB76708")]
	public static extern uint CSharp_AkSoundPathInfo_numReflections_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041F9")]
	[Address(RVA = "0xB767A0", Offset = "0xB767A0", VA = "0xB767A0")]
	public static extern void CSharp_AkSoundPathInfo_occlusionPoint_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x60041FA")]
	[Address(RVA = "0xB76848", Offset = "0xB76848", VA = "0xB76848")]
	public static extern IntPtr CSharp_AkSoundPathInfo_occlusionPoint_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041FB")]
	[Address(RVA = "0xB768E0", Offset = "0xB768E0", VA = "0xB768E0")]
	public static extern void CSharp_AkSoundPathInfo_isOccluded_set(IntPtr jarg1, bool jarg2);

	[PreserveSig]
	[Token(Token = "0x60041FC")]
	[Address(RVA = "0xB76988", Offset = "0xB76988", VA = "0xB76988")]
	public static extern bool CSharp_AkSoundPathInfo_isOccluded_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041FD")]
	[Address(RVA = "0xB76A28", Offset = "0xB76A28", VA = "0xB76A28")]
	public static extern IntPtr CSharp_new_AkSoundPathInfo();

	[PreserveSig]
	[Token(Token = "0x60041FE")]
	[Address(RVA = "0xB76AB0", Offset = "0xB76AB0", VA = "0xB76AB0")]
	public static extern void CSharp_delete_AkSoundPathInfo(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60041FF")]
	[Address(RVA = "0xB42440", Offset = "0xB42440", VA = "0xB42440")]
	public static extern void CSharp_AkPropagationPathInfo_nodePoint_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6004200")]
	[Address(RVA = "0xB425A0", Offset = "0xB425A0", VA = "0xB425A0")]
	public static extern IntPtr CSharp_AkPropagationPathInfo_nodePoint_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004201")]
	[Address(RVA = "0xB426B0", Offset = "0xB426B0", VA = "0xB426B0")]
	public static extern void CSharp_AkPropagationPathInfo_numNodes_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004202")]
	[Address(RVA = "0xB427C0", Offset = "0xB427C0", VA = "0xB427C0")]
	public static extern uint CSharp_AkPropagationPathInfo_numNodes_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004203")]
	[Address(RVA = "0xB428D0", Offset = "0xB428D0", VA = "0xB428D0")]
	public static extern void CSharp_AkPropagationPathInfo_length_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6004204")]
	[Address(RVA = "0xB429E0", Offset = "0xB429E0", VA = "0xB429E0")]
	public static extern float CSharp_AkPropagationPathInfo_length_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004205")]
	[Address(RVA = "0xB42AF0", Offset = "0xB42AF0", VA = "0xB42AF0")]
	public static extern void CSharp_AkPropagationPathInfo_gain_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6004206")]
	[Address(RVA = "0xB42C00", Offset = "0xB42C00", VA = "0xB42C00")]
	public static extern float CSharp_AkPropagationPathInfo_gain_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004207")]
	[Address(RVA = "0xB42D10", Offset = "0xB42D10", VA = "0xB42D10")]
	public static extern void CSharp_AkPropagationPathInfo_dryDiffractionAngle_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6004208")]
	[Address(RVA = "0xB42E20", Offset = "0xB42E20", VA = "0xB42E20")]
	public static extern float CSharp_AkPropagationPathInfo_dryDiffractionAngle_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004209")]
	[Address(RVA = "0xB42F30", Offset = "0xB42F30", VA = "0xB42F30")]
	public static extern void CSharp_AkPropagationPathInfo_wetDiffractionAngle_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x600420A")]
	[Address(RVA = "0xB43040", Offset = "0xB43040", VA = "0xB43040")]
	public static extern float CSharp_AkPropagationPathInfo_wetDiffractionAngle_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600420B")]
	[Address(RVA = "0xB4209C", Offset = "0xB4209C", VA = "0xB4209C")]
	public static extern IntPtr CSharp_new_AkPropagationPathInfo();

	[PreserveSig]
	[Token(Token = "0x600420C")]
	[Address(RVA = "0xB42318", Offset = "0xB42318", VA = "0xB42318")]
	public static extern void CSharp_delete_AkPropagationPathInfo(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600420D")]
	[Address(RVA = "0xB45588", Offset = "0xB45588", VA = "0xB45588")]
	public static extern IntPtr CSharp_new_AkRoomParams();

	[PreserveSig]
	[Token(Token = "0x600420E")]
	[Address(RVA = "0xB4592C", Offset = "0xB4592C", VA = "0xB4592C")]
	public static extern void CSharp_AkRoomParams_Up_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x600420F")]
	[Address(RVA = "0xB459D4", Offset = "0xB459D4", VA = "0xB459D4")]
	public static extern IntPtr CSharp_AkRoomParams_Up_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004210")]
	[Address(RVA = "0xB45AFC", Offset = "0xB45AFC", VA = "0xB45AFC")]
	public static extern void CSharp_AkRoomParams_Front_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6004211")]
	[Address(RVA = "0xB45BA4", Offset = "0xB45BA4", VA = "0xB45BA4")]
	public static extern IntPtr CSharp_AkRoomParams_Front_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004212")]
	[Address(RVA = "0xB45C3C", Offset = "0xB45C3C", VA = "0xB45C3C")]
	public static extern void CSharp_AkRoomParams_ReverbAuxBus_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004213")]
	[Address(RVA = "0xB45D4C", Offset = "0xB45D4C", VA = "0xB45D4C")]
	public static extern uint CSharp_AkRoomParams_ReverbAuxBus_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004214")]
	[Address(RVA = "0xB45DE4", Offset = "0xB45DE4", VA = "0xB45DE4")]
	public static extern void CSharp_AkRoomParams_ReverbLevel_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6004215")]
	[Address(RVA = "0xB45EF4", Offset = "0xB45EF4", VA = "0xB45EF4")]
	public static extern float CSharp_AkRoomParams_ReverbLevel_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004216")]
	[Address(RVA = "0xB45F8C", Offset = "0xB45F8C", VA = "0xB45F8C")]
	public static extern void CSharp_AkRoomParams_WallOcclusion_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6004217")]
	[Address(RVA = "0xB4609C", Offset = "0xB4609C", VA = "0xB4609C")]
	public static extern float CSharp_AkRoomParams_WallOcclusion_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004218")]
	[Address(RVA = "0xB461AC", Offset = "0xB461AC", VA = "0xB461AC")]
	public static extern void CSharp_AkRoomParams_Priority_set(IntPtr jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x6004219")]
	[Address(RVA = "0xB462BC", Offset = "0xB462BC", VA = "0xB462BC")]
	public static extern int CSharp_AkRoomParams_Priority_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600421A")]
	[Address(RVA = "0xB463CC", Offset = "0xB463CC", VA = "0xB463CC")]
	public static extern void CSharp_AkRoomParams_RoomGameObj_AuxSendLevelToSelf_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x600421B")]
	[Address(RVA = "0xB464DC", Offset = "0xB464DC", VA = "0xB464DC")]
	public static extern float CSharp_AkRoomParams_RoomGameObj_AuxSendLevelToSelf_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600421C")]
	[Address(RVA = "0xB465EC", Offset = "0xB465EC", VA = "0xB465EC")]
	public static extern void CSharp_AkRoomParams_RoomGameObj_KeepRegistered_set(IntPtr jarg1, bool jarg2);

	[PreserveSig]
	[Token(Token = "0x600421D")]
	[Address(RVA = "0xB466FC", Offset = "0xB466FC", VA = "0xB466FC")]
	public static extern bool CSharp_AkRoomParams_RoomGameObj_KeepRegistered_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600421E")]
	[Address(RVA = "0xB45804", Offset = "0xB45804", VA = "0xB45804")]
	public static extern void CSharp_delete_AkRoomParams(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600421F")]
	[Address(RVA = "0xB61C98", Offset = "0xB61C98", VA = "0xB61C98")]
	public static extern int CSharp_GetPoolID();

	[PreserveSig]
	[Token(Token = "0x6004220")]
	[Address(RVA = "0xB61DE4", Offset = "0xB61DE4", VA = "0xB61DE4")]
	public static extern int CSharp_RegisterEmitter(ulong jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6004221")]
	[Address(RVA = "0xB61F28", Offset = "0xB61F28", VA = "0xB61F28")]
	public static extern int CSharp_UnregisterEmitter(ulong jarg1);

	[PreserveSig]
	[Token(Token = "0x6004222")]
	[Address(RVA = "0xB62090", Offset = "0xB62090", VA = "0xB62090")]
	public static extern int CSharp_SetEmitterAuxSendValues(ulong jarg1, IntPtr jarg2, uint jarg3);

	[PreserveSig]
	[Token(Token = "0x6004223")]
	[Address(RVA = "0xB62224", Offset = "0xB62224", VA = "0xB62224")]
	public static extern int CSharp_SetImageSource__SWIG_0(uint jarg1, IntPtr jarg2, uint jarg3, ulong jarg4, ulong jarg5);

	[PreserveSig]
	[Token(Token = "0x6004224")]
	[Address(RVA = "0xB62390", Offset = "0xB62390", VA = "0xB62390")]
	public static extern int CSharp_SetImageSource__SWIG_1(uint jarg1, IntPtr jarg2, uint jarg3, ulong jarg4);

	[PreserveSig]
	[Token(Token = "0x6004225")]
	[Address(RVA = "0xB62504", Offset = "0xB62504", VA = "0xB62504")]
	public static extern int CSharp_RemoveImageSource__SWIG_0(uint jarg1, uint jarg2, ulong jarg3);

	[PreserveSig]
	[Token(Token = "0x6004226")]
	[Address(RVA = "0xB62628", Offset = "0xB62628", VA = "0xB62628")]
	public static extern int CSharp_RemoveImageSource__SWIG_1(uint jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004227")]
	[Address(RVA = "0xB62768", Offset = "0xB62768", VA = "0xB62768")]
	public static extern int CSharp_SetGeometry(ulong jarg1, IntPtr jarg2, uint jarg3);

	[PreserveSig]
	[Token(Token = "0x6004228")]
	[Address(RVA = "0xB6287C", Offset = "0xB6287C", VA = "0xB6287C")]
	public static extern int CSharp_RemoveGeometry(ulong jarg1);

	[PreserveSig]
	[Token(Token = "0x6004229")]
	[Address(RVA = "0xB62914", Offset = "0xB62914", VA = "0xB62914")]
	public static extern int CSharp_RemoveRoom(ulong jarg1);

	[PreserveSig]
	[Token(Token = "0x600422A")]
	[Address(RVA = "0xB62A10", Offset = "0xB62A10", VA = "0xB62A10")]
	public static extern int CSharp_RemovePortal(ulong jarg1);

	[PreserveSig]
	[Token(Token = "0x600422B")]
	[Address(RVA = "0xB62B54", Offset = "0xB62B54", VA = "0xB62B54")]
	public static extern int CSharp_SetGameObjectInRoom(ulong jarg1, ulong jarg2);

	[PreserveSig]
	[Token(Token = "0x600422C")]
	[Address(RVA = "0xB62CA8", Offset = "0xB62CA8", VA = "0xB62CA8")]
	public static extern int CSharp_SetEmitterObstruction(ulong jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x600422D")]
	[Address(RVA = "0xB62D50", Offset = "0xB62D50", VA = "0xB62D50")]
	public static extern int CSharp_SetPortalObstruction(ulong jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x600422E")]
	[Address(RVA = "0xB39C34", Offset = "0xB39C34", VA = "0xB39C34")]
	public static extern void CSharp_AkPlatformInitSettings_threadLEngine_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x600422F")]
	[Address(RVA = "0xB39D94", Offset = "0xB39D94", VA = "0xB39D94")]
	public static extern IntPtr CSharp_AkPlatformInitSettings_threadLEngine_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004230")]
	[Address(RVA = "0xB39EBC", Offset = "0xB39EBC", VA = "0xB39EBC")]
	public static extern void CSharp_AkPlatformInitSettings_threadBankManager_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6004231")]
	[Address(RVA = "0xB3A01C", Offset = "0xB3A01C", VA = "0xB3A01C")]
	public static extern IntPtr CSharp_AkPlatformInitSettings_threadBankManager_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004232")]
	[Address(RVA = "0xB3A144", Offset = "0xB3A144", VA = "0xB3A144")]
	public static extern void CSharp_AkPlatformInitSettings_threadMonitor_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6004233")]
	[Address(RVA = "0xB3A2A4", Offset = "0xB3A2A4", VA = "0xB3A2A4")]
	public static extern IntPtr CSharp_AkPlatformInitSettings_threadMonitor_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004234")]
	[Address(RVA = "0xB3A3B4", Offset = "0xB3A3B4", VA = "0xB3A3B4")]
	public static extern void CSharp_AkPlatformInitSettings_fLEngineDefaultPoolRatioThreshold_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6004235")]
	[Address(RVA = "0xB3A4C4", Offset = "0xB3A4C4", VA = "0xB3A4C4")]
	public static extern float CSharp_AkPlatformInitSettings_fLEngineDefaultPoolRatioThreshold_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004236")]
	[Address(RVA = "0xB3A5D4", Offset = "0xB3A5D4", VA = "0xB3A5D4")]
	public static extern void CSharp_AkPlatformInitSettings_uLEngineDefaultPoolSize_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004237")]
	[Address(RVA = "0xB3A6E4", Offset = "0xB3A6E4", VA = "0xB3A6E4")]
	public static extern uint CSharp_AkPlatformInitSettings_uLEngineDefaultPoolSize_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004238")]
	[Address(RVA = "0xB3A7F4", Offset = "0xB3A7F4", VA = "0xB3A7F4")]
	public static extern void CSharp_AkPlatformInitSettings_uSampleRate_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004239")]
	[Address(RVA = "0xB3A904", Offset = "0xB3A904", VA = "0xB3A904")]
	public static extern uint CSharp_AkPlatformInitSettings_uSampleRate_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600423A")]
	[Address(RVA = "0xB3AA14", Offset = "0xB3AA14", VA = "0xB3AA14")]
	public static extern void CSharp_AkPlatformInitSettings_uNumRefillsInVoice_set(IntPtr jarg1, ushort jarg2);

	[PreserveSig]
	[Token(Token = "0x600423B")]
	[Address(RVA = "0xB3AB24", Offset = "0xB3AB24", VA = "0xB3AB24")]
	public static extern ushort CSharp_AkPlatformInitSettings_uNumRefillsInVoice_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600423C")]
	[Address(RVA = "0xB3AC34", Offset = "0xB3AC34", VA = "0xB3AC34")]
	public static extern void CSharp_AkPlatformInitSettings_uChannelMask_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x600423D")]
	[Address(RVA = "0xB3AD44", Offset = "0xB3AD44", VA = "0xB3AD44")]
	public static extern uint CSharp_AkPlatformInitSettings_uChannelMask_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600423E")]
	[Address(RVA = "0xB3AE54", Offset = "0xB3AE54", VA = "0xB3AE54")]
	public static extern void CSharp_AkPlatformInitSettings_bRoundFrameSizeToHWSize_set(IntPtr jarg1, bool jarg2);

	[PreserveSig]
	[Token(Token = "0x600423F")]
	[Address(RVA = "0xB3AF64", Offset = "0xB3AF64", VA = "0xB3AF64")]
	public static extern bool CSharp_AkPlatformInitSettings_bRoundFrameSizeToHWSize_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004240")]
	[Address(RVA = "0xB39890", Offset = "0xB39890", VA = "0xB39890")]
	public static extern IntPtr CSharp_new_AkPlatformInitSettings();

	[PreserveSig]
	[Token(Token = "0x6004241")]
	[Address(RVA = "0xB39B0C", Offset = "0xB39B0C", VA = "0xB39B0C")]
	public static extern void CSharp_delete_AkPlatformInitSettings(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004242")]
	[Address(RVA = "0xB62EB4", Offset = "0xB62EB4", VA = "0xB62EB4")]
	public static extern int CSharp_GetFastPathSettings(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6004243")]
	[Address(RVA = "0xB76B48", Offset = "0xB76B48", VA = "0xB76B48")]
	public static extern void CSharp_AkStreamMgrSettings_uMemorySize_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004244")]
	[Address(RVA = "0xB76BF0", Offset = "0xB76BF0", VA = "0xB76BF0")]
	public static extern uint CSharp_AkStreamMgrSettings_uMemorySize_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004245")]
	[Address(RVA = "0xB76C88", Offset = "0xB76C88", VA = "0xB76C88")]
	public static extern IntPtr CSharp_new_AkStreamMgrSettings();

	[PreserveSig]
	[Token(Token = "0x6004246")]
	[Address(RVA = "0xB76D10", Offset = "0xB76D10", VA = "0xB76D10")]
	public static extern void CSharp_delete_AkStreamMgrSettings(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004247")]
	[Address(RVA = "0xB76DA8", Offset = "0xB76DA8", VA = "0xB76DA8")]
	public static extern void CSharp_AkDeviceSettings_pIOMemory_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6004248")]
	[Address(RVA = "0xB76E50", Offset = "0xB76E50", VA = "0xB76E50")]
	public static extern IntPtr CSharp_AkDeviceSettings_pIOMemory_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004249")]
	[Address(RVA = "0xB76EE8", Offset = "0xB76EE8", VA = "0xB76EE8")]
	public static extern void CSharp_AkDeviceSettings_uIOMemorySize_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x600424A")]
	[Address(RVA = "0xB76F90", Offset = "0xB76F90", VA = "0xB76F90")]
	public static extern uint CSharp_AkDeviceSettings_uIOMemorySize_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600424B")]
	[Address(RVA = "0xB77028", Offset = "0xB77028", VA = "0xB77028")]
	public static extern void CSharp_AkDeviceSettings_uIOMemoryAlignment_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x600424C")]
	[Address(RVA = "0xB770D0", Offset = "0xB770D0", VA = "0xB770D0")]
	public static extern uint CSharp_AkDeviceSettings_uIOMemoryAlignment_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600424D")]
	[Address(RVA = "0xB77168", Offset = "0xB77168", VA = "0xB77168")]
	public static extern void CSharp_AkDeviceSettings_ePoolAttributes_set(IntPtr jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x600424E")]
	[Address(RVA = "0xB77210", Offset = "0xB77210", VA = "0xB77210")]
	public static extern int CSharp_AkDeviceSettings_ePoolAttributes_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600424F")]
	[Address(RVA = "0xB772A8", Offset = "0xB772A8", VA = "0xB772A8")]
	public static extern void CSharp_AkDeviceSettings_uGranularity_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004250")]
	[Address(RVA = "0xB77350", Offset = "0xB77350", VA = "0xB77350")]
	public static extern uint CSharp_AkDeviceSettings_uGranularity_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004251")]
	[Address(RVA = "0xB773E8", Offset = "0xB773E8", VA = "0xB773E8")]
	public static extern void CSharp_AkDeviceSettings_uSchedulerTypeFlags_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004252")]
	[Address(RVA = "0xB77490", Offset = "0xB77490", VA = "0xB77490")]
	public static extern uint CSharp_AkDeviceSettings_uSchedulerTypeFlags_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004253")]
	[Address(RVA = "0xB77528", Offset = "0xB77528", VA = "0xB77528")]
	public static extern void CSharp_AkDeviceSettings_threadProperties_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x6004254")]
	[Address(RVA = "0xB775D0", Offset = "0xB775D0", VA = "0xB775D0")]
	public static extern IntPtr CSharp_AkDeviceSettings_threadProperties_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004255")]
	[Address(RVA = "0xB77668", Offset = "0xB77668", VA = "0xB77668")]
	public static extern void CSharp_AkDeviceSettings_fTargetAutoStmBufferLength_set(IntPtr jarg1, float jarg2);

	[PreserveSig]
	[Token(Token = "0x6004256")]
	[Address(RVA = "0xB77710", Offset = "0xB77710", VA = "0xB77710")]
	public static extern float CSharp_AkDeviceSettings_fTargetAutoStmBufferLength_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004257")]
	[Address(RVA = "0xB777A8", Offset = "0xB777A8", VA = "0xB777A8")]
	public static extern void CSharp_AkDeviceSettings_uMaxConcurrentIO_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004258")]
	[Address(RVA = "0xB77850", Offset = "0xB77850", VA = "0xB77850")]
	public static extern uint CSharp_AkDeviceSettings_uMaxConcurrentIO_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004259")]
	[Address(RVA = "0xB778E8", Offset = "0xB778E8", VA = "0xB778E8")]
	public static extern void CSharp_AkDeviceSettings_bUseStreamCache_set(IntPtr jarg1, bool jarg2);

	[PreserveSig]
	[Token(Token = "0x600425A")]
	[Address(RVA = "0xB77990", Offset = "0xB77990", VA = "0xB77990")]
	public static extern bool CSharp_AkDeviceSettings_bUseStreamCache_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600425B")]
	[Address(RVA = "0xB77A30", Offset = "0xB77A30", VA = "0xB77A30")]
	public static extern void CSharp_AkDeviceSettings_uMaxCachePinnedBytes_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x600425C")]
	[Address(RVA = "0xB77AD8", Offset = "0xB77AD8", VA = "0xB77AD8")]
	public static extern uint CSharp_AkDeviceSettings_uMaxCachePinnedBytes_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600425D")]
	[Address(RVA = "0xB77B70", Offset = "0xB77B70", VA = "0xB77B70")]
	public static extern IntPtr CSharp_new_AkDeviceSettings();

	[PreserveSig]
	[Token(Token = "0x600425E")]
	[Address(RVA = "0xB77BF8", Offset = "0xB77BF8", VA = "0xB77BF8")]
	public static extern void CSharp_delete_AkDeviceSettings(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600425F")]
	[Address(RVA = "0xB77C90", Offset = "0xB77C90", VA = "0xB77C90")]
	public static extern void CSharp_AkThreadProperties_nPriority_set(IntPtr jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x6004260")]
	[Address(RVA = "0xB77D38", Offset = "0xB77D38", VA = "0xB77D38")]
	public static extern int CSharp_AkThreadProperties_nPriority_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004261")]
	[Address(RVA = "0xB77DD0", Offset = "0xB77DD0", VA = "0xB77DD0")]
	public static extern void CSharp_AkThreadProperties_uStackSize_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004262")]
	[Address(RVA = "0xB77E78", Offset = "0xB77E78", VA = "0xB77E78")]
	public static extern uint CSharp_AkThreadProperties_uStackSize_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004263")]
	[Address(RVA = "0xB77F10", Offset = "0xB77F10", VA = "0xB77F10")]
	public static extern void CSharp_AkThreadProperties_uSchedPolicy_set(IntPtr jarg1, int jarg2);

	[PreserveSig]
	[Token(Token = "0x6004264")]
	[Address(RVA = "0xB77FB8", Offset = "0xB77FB8", VA = "0xB77FB8")]
	public static extern int CSharp_AkThreadProperties_uSchedPolicy_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004265")]
	[Address(RVA = "0xB78050", Offset = "0xB78050", VA = "0xB78050")]
	public static extern void CSharp_AkThreadProperties_dwAffinityMask_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004266")]
	[Address(RVA = "0xB780F8", Offset = "0xB780F8", VA = "0xB780F8")]
	public static extern uint CSharp_AkThreadProperties_dwAffinityMask_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004267")]
	[Address(RVA = "0xB78190", Offset = "0xB78190", VA = "0xB78190")]
	public static extern IntPtr CSharp_new_AkThreadProperties();

	[PreserveSig]
	[Token(Token = "0x6004268")]
	[Address(RVA = "0xB78218", Offset = "0xB78218", VA = "0xB78218")]
	public static extern void CSharp_delete_AkThreadProperties(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004269")]
	[Address(RVA = "0xB62FC0", Offset = "0xB62FC0", VA = "0xB62FC0")]
	public static extern void CSharp_SetErrorLogger__SWIG_0(AkLogger.ErrorLoggerInteropDelegate jarg1);

	[PreserveSig]
	[Token(Token = "0x600426A")]
	[Address(RVA = "0xB630B8", Offset = "0xB630B8", VA = "0xB630B8")]
	public static extern void CSharp_SetErrorLogger__SWIG_1();

	[PreserveSig]
	[Token(Token = "0x600426B")]
	[Address(RVA = "0xB631B4", Offset = "0xB631B4", VA = "0xB631B4")]
	public static extern void CSharp_SetAudioInputCallbacks(AkAudioInputManager.AudioSamplesInteropDelegate jarg1, AkAudioInputManager.AudioFormatInteropDelegate jarg2);

	[PreserveSig]
	[Token(Token = "0x600426C")]
	[Address(RVA = "0xB782B0", Offset = "0xB782B0", VA = "0xB782B0")]
	public static extern void CSharp_AkTriangleProxy_Clear(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600426D")]
	[Address(RVA = "0xB78348", Offset = "0xB78348", VA = "0xB78348")]
	public static extern void CSharp_AkTriangleProxy_DeleteName(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600426E")]
	[Address(RVA = "0xB783E0", Offset = "0xB783E0", VA = "0xB783E0")]
	public static extern int CSharp_AkTriangleProxy_GetSizeOf();

	[PreserveSig]
	[Token(Token = "0x600426F")]
	[Address(RVA = "0xB78468", Offset = "0xB78468", VA = "0xB78468")]
	public static extern IntPtr CSharp_new_AkTriangleProxy();

	[PreserveSig]
	[Token(Token = "0x6004270")]
	[Address(RVA = "0xB784F0", Offset = "0xB784F0", VA = "0xB784F0")]
	public static extern void CSharp_delete_AkTriangleProxy(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004271")]
	[Address(RVA = "0xB78588", Offset = "0xB78588", VA = "0xB78588")]
	public static extern int CSharp_AkSoundPathInfoProxy_GetSizeOf();

	[PreserveSig]
	[Token(Token = "0x6004272")]
	[Address(RVA = "0xB78610", Offset = "0xB78610", VA = "0xB78610")]
	public static extern IntPtr CSharp_AkSoundPathInfoProxy_GetReflectionPoint(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004273")]
	[Address(RVA = "0xB786B8", Offset = "0xB786B8", VA = "0xB786B8")]
	public static extern IntPtr CSharp_AkSoundPathInfoProxy_GetTriangle(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004274")]
	[Address(RVA = "0xB78760", Offset = "0xB78760", VA = "0xB78760")]
	public static extern IntPtr CSharp_new_AkSoundPathInfoProxy();

	[PreserveSig]
	[Token(Token = "0x6004275")]
	[Address(RVA = "0xB787E8", Offset = "0xB787E8", VA = "0xB787E8")]
	public static extern void CSharp_delete_AkSoundPathInfoProxy(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004276")]
	[Address(RVA = "0xB43194", Offset = "0xB43194", VA = "0xB43194")]
	public static extern int CSharp_AkPropagationPathInfoProxy_GetSizeOf();

	[PreserveSig]
	[Token(Token = "0x6004277")]
	[Address(RVA = "0xB43A60", Offset = "0xB43A60", VA = "0xB43A60")]
	public static extern IntPtr CSharp_AkPropagationPathInfoProxy_GetNodePoint(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004278")]
	[Address(RVA = "0xB435CC", Offset = "0xB435CC", VA = "0xB435CC")]
	public static extern IntPtr CSharp_new_AkPropagationPathInfoProxy();

	[PreserveSig]
	[Token(Token = "0x6004279")]
	[Address(RVA = "0xB438A4", Offset = "0xB438A4", VA = "0xB438A4")]
	public static extern void CSharp_delete_AkPropagationPathInfoProxy(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600427A")]
	[Address(RVA = "0xB78880", Offset = "0xB78880", VA = "0xB78880")]
	public static extern void CSharp_AkSoundPropagationPathParams_listenerPos_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x600427B")]
	[Address(RVA = "0xB78928", Offset = "0xB78928", VA = "0xB78928")]
	public static extern IntPtr CSharp_AkSoundPropagationPathParams_listenerPos_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600427C")]
	[Address(RVA = "0xB789C0", Offset = "0xB789C0", VA = "0xB789C0")]
	public static extern void CSharp_AkSoundPropagationPathParams_emitterPos_set(IntPtr jarg1, IntPtr jarg2);

	[PreserveSig]
	[Token(Token = "0x600427D")]
	[Address(RVA = "0xB78A68", Offset = "0xB78A68", VA = "0xB78A68")]
	public static extern IntPtr CSharp_AkSoundPropagationPathParams_emitterPos_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600427E")]
	[Address(RVA = "0xB78B00", Offset = "0xB78B00", VA = "0xB78B00")]
	public static extern void CSharp_AkSoundPropagationPathParams_numValidPaths_set(IntPtr jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x600427F")]
	[Address(RVA = "0xB78BA8", Offset = "0xB78BA8", VA = "0xB78BA8")]
	public static extern uint CSharp_AkSoundPropagationPathParams_numValidPaths_get(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004280")]
	[Address(RVA = "0xB78C40", Offset = "0xB78C40", VA = "0xB78C40")]
	public static extern IntPtr CSharp_new_AkSoundPropagationPathParams();

	[PreserveSig]
	[Token(Token = "0x6004281")]
	[Address(RVA = "0xB78CC8", Offset = "0xB78CC8", VA = "0xB78CC8")]
	public static extern void CSharp_delete_AkSoundPropagationPathParams(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004282")]
	[Address(RVA = "0xB633FC", Offset = "0xB633FC", VA = "0xB633FC")]
	public static extern int CSharp_Init(IntPtr jarg1, IntPtr jarg2, IntPtr jarg3, IntPtr jarg4, IntPtr jarg5, IntPtr jarg6, IntPtr jarg7, uint jarg8);

	[PreserveSig]
	[Token(Token = "0x6004283")]
	[Address(RVA = "0xB6353C", Offset = "0xB6353C", VA = "0xB6353C")]
	public static extern void CSharp_Term();

	[PreserveSig]
	[Token(Token = "0x6004284")]
	[Address(RVA = "0xB63658", Offset = "0xB63658", VA = "0xB63658")]
	public static extern int CSharp_RegisterGameObjInternal(ulong jarg1);

	[PreserveSig]
	[Token(Token = "0x6004285")]
	[Address(RVA = "0xB63784", Offset = "0xB63784", VA = "0xB63784")]
	public static extern int CSharp_UnregisterGameObjInternal(ulong jarg1);

	[PreserveSig]
	[Token(Token = "0x6004286")]
	[Address(RVA = "0xB638C0", Offset = "0xB638C0", VA = "0xB638C0")]
	public static extern int CSharp_RegisterGameObjInternal_WithName(ulong jarg1, string jarg2);

	[PreserveSig]
	[Token(Token = "0x6004287")]
	[Address(RVA = "0xB639E8", Offset = "0xB639E8", VA = "0xB639E8")]
	public static extern int CSharp_SetBasePath(string jarg1);

	[PreserveSig]
	[Token(Token = "0x6004288")]
	[Address(RVA = "0xB63AFC", Offset = "0xB63AFC", VA = "0xB63AFC")]
	public static extern int CSharp_SetCurrentLanguage(string jarg1);

	[PreserveSig]
	[Token(Token = "0x6004289")]
	[Address(RVA = "0xB63C28", Offset = "0xB63C28", VA = "0xB63C28")]
	public static extern int CSharp_LoadFilePackage(string jarg1, out uint jarg2, int jarg3);

	[PreserveSig]
	[Token(Token = "0x600428A")]
	[Address(RVA = "0xB63D60", Offset = "0xB63D60", VA = "0xB63D60")]
	public static extern int CSharp_AddBasePath(string jarg1);

	[PreserveSig]
	[Token(Token = "0x600428B")]
	[Address(RVA = "0xB63E74", Offset = "0xB63E74", VA = "0xB63E74")]
	public static extern int CSharp_SetGameName(string jarg1);

	[PreserveSig]
	[Token(Token = "0x600428C")]
	[Address(RVA = "0xB63F88", Offset = "0xB63F88", VA = "0xB63F88")]
	public static extern int CSharp_SetDecodedBankPath(string jarg1);

	[PreserveSig]
	[Token(Token = "0x600428D")]
	[Address(RVA = "0xB640B4", Offset = "0xB640B4", VA = "0xB640B4")]
	public static extern int CSharp_LoadAndDecodeBank(string jarg1, bool jarg2, out uint jarg3);

	[PreserveSig]
	[Token(Token = "0x600428E")]
	[Address(RVA = "0xB6422C", Offset = "0xB6422C", VA = "0xB6422C")]
	public static extern int CSharp_LoadAndDecodeBankFromMemory(IntPtr jarg1, uint jarg2, bool jarg3, string jarg4, bool jarg5, out uint jarg6);

	[PreserveSig]
	[Token(Token = "0x600428F")]
	[Address(RVA = "0xB643B8", Offset = "0xB643B8", VA = "0xB643B8")]
	public static extern IntPtr CSharp_GetCurrentLanguage();

	[PreserveSig]
	[Token(Token = "0x6004290")]
	[Address(RVA = "0xB644A4", Offset = "0xB644A4", VA = "0xB644A4")]
	public static extern int CSharp_UnloadFilePackage(uint jarg1);

	[PreserveSig]
	[Token(Token = "0x6004291")]
	[Address(RVA = "0xB64598", Offset = "0xB64598", VA = "0xB64598")]
	public static extern int CSharp_UnloadAllFilePackages();

	[PreserveSig]
	[Token(Token = "0x6004292")]
	[Address(RVA = "0xB64724", Offset = "0xB64724", VA = "0xB64724")]
	public static extern int CSharp_SetObjectPosition(ulong jarg1, float jarg2, float jarg3, float jarg4, float jarg5, float jarg6, float jarg7, float jarg8, float jarg9, float jarg10);

	[PreserveSig]
	[Token(Token = "0x6004293")]
	[Address(RVA = "0xB648C8", Offset = "0xB648C8", VA = "0xB648C8")]
	public static extern int CSharp_GetSourceMultiplePlayPositions(uint jarg1, [Out] uint[] jarg2, [Out] uint[] jarg3, [Out] int[] jarg4, ref uint jarg5, bool jarg6);

	[PreserveSig]
	[Token(Token = "0x6004294")]
	[Address(RVA = "0xB64B8C", Offset = "0xB64B8C", VA = "0xB64B8C")]
	public static extern int CSharp_SetListeners(ulong jarg1, ulong[] jarg2, uint jarg3);

	[PreserveSig]
	[Token(Token = "0x6004295")]
	[Address(RVA = "0xB64CB8", Offset = "0xB64CB8", VA = "0xB64CB8")]
	public static extern int CSharp_SetDefaultListeners(ulong[] jarg1, uint jarg2);

	[PreserveSig]
	[Token(Token = "0x6004296")]
	[Address(RVA = "0xB64E28", Offset = "0xB64E28", VA = "0xB64E28")]
	public static extern int CSharp_AddOutput(IntPtr jarg1, out ulong jarg2, ulong[] jarg3, uint jarg4);

	[PreserveSig]
	[Token(Token = "0x6004297")]
	[Address(RVA = "0xB64F78", Offset = "0xB64F78", VA = "0xB64F78")]
	public static extern void CSharp_GetDefaultStreamSettings(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004298")]
	[Address(RVA = "0xB6508C", Offset = "0xB6508C", VA = "0xB6508C")]
	public static extern void CSharp_GetDefaultDeviceSettings(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x6004299")]
	[Address(RVA = "0xB651BC", Offset = "0xB651BC", VA = "0xB651BC")]
	public static extern void CSharp_GetDefaultMusicSettings(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600429A")]
	[Address(RVA = "0xB652D0", Offset = "0xB652D0", VA = "0xB652D0")]
	public static extern void CSharp_GetDefaultInitSettings(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600429B")]
	[Address(RVA = "0xB65400", Offset = "0xB65400", VA = "0xB65400")]
	public static extern void CSharp_GetDefaultPlatformInitSettings(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x600429C")]
	[Address(RVA = "0xB654F4", Offset = "0xB654F4", VA = "0xB654F4")]
	public static extern uint CSharp_GetMajorMinorVersion();

	[PreserveSig]
	[Token(Token = "0x600429D")]
	[Address(RVA = "0xB655D8", Offset = "0xB655D8", VA = "0xB655D8")]
	public static extern uint CSharp_GetSubminorBuildVersion();

	[PreserveSig]
	[Token(Token = "0x600429E")]
	[Address(RVA = "0xB65754", Offset = "0xB65754", VA = "0xB65754")]
	public static extern int CSharp_QueryIndirectPaths(ulong jarg1, IntPtr jarg2, IntPtr jarg3, uint jarg4);

	[PreserveSig]
	[Token(Token = "0x600429F")]
	[Address(RVA = "0xB658F8", Offset = "0xB658F8", VA = "0xB658F8")]
	public static extern int CSharp_QuerySoundPropagationPaths(ulong jarg1, IntPtr jarg2, IntPtr jarg3, uint jarg4);

	[PreserveSig]
	[Token(Token = "0x60042A0")]
	[Address(RVA = "0xB659B8", Offset = "0xB659B8", VA = "0xB659B8")]
	public static extern int CSharp_SetRoomPortal(ulong jarg1, IntPtr jarg2, IntPtr jarg3, bool jarg4, ulong jarg5, ulong jarg6);

	[PreserveSig]
	[Token(Token = "0x60042A1")]
	[Address(RVA = "0xB65A90", Offset = "0xB65A90", VA = "0xB65A90")]
	public static extern int CSharp_SetRoom(ulong jarg1, IntPtr jarg2, string jarg3);

	[PreserveSig]
	[Token(Token = "0x60042A2")]
	[Address(RVA = "0xB65BF8", Offset = "0xB65BF8", VA = "0xB65BF8")]
	public static extern int CSharp_RegisterSpatialAudioListener(ulong jarg1);

	[PreserveSig]
	[Token(Token = "0x60042A3")]
	[Address(RVA = "0xB65D2C", Offset = "0xB65D2C", VA = "0xB65D2C")]
	public static extern int CSharp_UnregisterSpatialAudioListener(ulong jarg1);

	[PreserveSig]
	[Token(Token = "0x60042A4")]
	[Address(RVA = "0xB3B09C", Offset = "0xB3B09C", VA = "0xB3B09C")]
	public static extern IntPtr CSharp_AkPlaylist_SWIGUpcast(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60042A5")]
	[Address(RVA = "0xB32ACC", Offset = "0xB32ACC", VA = "0xB32ACC")]
	public static extern IntPtr CSharp_AkMIDIPost_SWIGUpcast(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60042A6")]
	[Address(RVA = "0xB78D60", Offset = "0xB78D60", VA = "0xB78D60")]
	public static extern IntPtr CSharp_AkEventCallbackInfo_SWIGUpcast(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60042A7")]
	[Address(RVA = "0xB78DF8", Offset = "0xB78DF8", VA = "0xB78DF8")]
	public static extern IntPtr CSharp_AkMIDIEventCallbackInfo_SWIGUpcast(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60042A8")]
	[Address(RVA = "0xB78E90", Offset = "0xB78E90", VA = "0xB78E90")]
	public static extern IntPtr CSharp_AkMarkerCallbackInfo_SWIGUpcast(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60042A9")]
	[Address(RVA = "0xB78F28", Offset = "0xB78F28", VA = "0xB78F28")]
	public static extern IntPtr CSharp_AkDurationCallbackInfo_SWIGUpcast(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60042AA")]
	[Address(RVA = "0xB78FC0", Offset = "0xB78FC0", VA = "0xB78FC0")]
	public static extern IntPtr CSharp_AkDynamicSequenceItemCallbackInfo_SWIGUpcast(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60042AB")]
	[Address(RVA = "0xB35550", Offset = "0xB35550", VA = "0xB35550")]
	public static extern IntPtr CSharp_AkMusicSyncCallbackInfo_SWIGUpcast(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60042AC")]
	[Address(RVA = "0xB34644", Offset = "0xB34644", VA = "0xB34644")]
	public static extern IntPtr CSharp_AkMusicPlaylistCallbackInfo_SWIGUpcast(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60042AD")]
	[Address(RVA = "0xB79058", Offset = "0xB79058", VA = "0xB79058")]
	public static extern IntPtr CSharp_AkTriangleProxy_SWIGUpcast(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60042AE")]
	[Address(RVA = "0xB790F0", Offset = "0xB790F0", VA = "0xB790F0")]
	public static extern IntPtr CSharp_AkSoundPathInfoProxy_SWIGUpcast(IntPtr jarg1);

	[PreserveSig]
	[Token(Token = "0x60042AF")]
	[Address(RVA = "0xB434C4", Offset = "0xB434C4", VA = "0xB434C4")]
	public static extern IntPtr CSharp_AkPropagationPathInfoProxy_SWIGUpcast(IntPtr jarg1);
}
