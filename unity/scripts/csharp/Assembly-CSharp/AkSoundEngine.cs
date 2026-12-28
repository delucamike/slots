using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200096D")]
public class AkSoundEngine
{
	[Token(Token = "0x20009E3")]
	public delegate ulong GameObjectHashFunction(GameObject gameObject);

	[Token(Token = "0x2000A2F")]
	private class AutoObject
	{
		[Token(Token = "0x400334C")]
		[FieldOffset(Offset = "0x10")]
		private readonly GameObject gameObject;

		[Token(Token = "0x6004833")]
		[Address(RVA = "0xB66C10", Offset = "0xB66C10", VA = "0xB66C10")]
		public AutoObject(GameObject go)
		{
		}

		[Token(Token = "0x6004834")]
		[Address(RVA = "0xB66EF8", Offset = "0xB66EF8", VA = "0xB66EF8", Slot = "1")]
		~AutoObject()
		{
		}
	}

	[Token(Token = "0x4002EB9")]
	public const int AK_SIMD_ALIGNMENT = 16;

	[Token(Token = "0x4002EBA")]
	public const int AK_BUFFER_ALIGNMENT = 16;

	[Token(Token = "0x4002EBB")]
	public const int AK_MAX_PATH = 260;

	[Token(Token = "0x4002EBC")]
	public const int AK_BANK_PLATFORM_DATA_ALIGNMENT = 16;

	[Token(Token = "0x4002EBD")]
	public const uint AK_INVALID_PLUGINID = uint.MaxValue;

	[Token(Token = "0x4002EBE")]
	public const ulong AK_INVALID_GAME_OBJECT = ulong.MaxValue;

	[Token(Token = "0x4002EBF")]
	public const uint AK_INVALID_UNIQUE_ID = 0u;

	[Token(Token = "0x4002EC0")]
	public const uint AK_INVALID_RTPC_ID = 0u;

	[Token(Token = "0x4002EC1")]
	public const uint AK_INVALID_LISTENER_INDEX = uint.MaxValue;

	[Token(Token = "0x4002EC2")]
	public const uint AK_INVALID_PLAYING_ID = 0u;

	[Token(Token = "0x4002EC3")]
	public const uint AK_DEFAULT_SWITCH_STATE = 0u;

	[Token(Token = "0x4002EC4")]
	public const int AK_INVALID_POOL_ID = -1;

	[Token(Token = "0x4002EC5")]
	public const int AK_DEFAULT_POOL_ID = -1;

	[Token(Token = "0x4002EC6")]
	public const uint AK_INVALID_AUX_ID = 0u;

	[Token(Token = "0x4002EC7")]
	public const uint AK_INVALID_FILE_ID = uint.MaxValue;

	[Token(Token = "0x4002EC8")]
	public const uint AK_INVALID_DEVICE_ID = uint.MaxValue;

	[Token(Token = "0x4002EC9")]
	public const uint AK_INVALID_BANK_ID = 0u;

	[Token(Token = "0x4002ECA")]
	public const uint AK_FALLBACK_ARGUMENTVALUE_ID = 0u;

	[Token(Token = "0x4002ECB")]
	public const uint AK_INVALID_CHANNELMASK = 0u;

	[Token(Token = "0x4002ECC")]
	public const uint AK_INVALID_OUTPUT_DEVICE_ID = 0u;

	[Token(Token = "0x4002ECD")]
	public const uint AK_MIXER_FX_SLOT = uint.MaxValue;

	[Token(Token = "0x4002ECE")]
	public const ulong AK_DEFAULT_LISTENER_OBJ = 0uL;

	[Token(Token = "0x4002ECF")]
	public const uint AK_DEFAULT_PRIORITY = 50u;

	[Token(Token = "0x4002ED0")]
	public const uint AK_MIN_PRIORITY = 0u;

	[Token(Token = "0x4002ED1")]
	public const uint AK_MAX_PRIORITY = 100u;

	[Token(Token = "0x4002ED2")]
	public const uint AK_DEFAULT_BANK_IO_PRIORITY = 50u;

	[Token(Token = "0x4002ED3")]
	public const double AK_DEFAULT_BANK_THROUGHPUT = 1048.576;

	[Token(Token = "0x4002ED4")]
	public const uint AKCOMPANYID_AUDIOKINETIC = 0u;

	[Token(Token = "0x4002ED5")]
	public const uint AK_LISTENERS_MASK_ALL = uint.MaxValue;

	[Token(Token = "0x4002ED6")]
	public const int NULL = 0;

	[Token(Token = "0x4002ED7")]
	public const int AKCURVEINTERPOLATION_NUM_STORAGE_BIT = 5;

	[Token(Token = "0x4002ED8")]
	public const int AK_MAX_LANGUAGE_NAME_SIZE = 32;

	[Token(Token = "0x4002ED9")]
	public const int AKCOMPANYID_AUDIOKINETIC_EXTERNAL = 1;

	[Token(Token = "0x4002EDA")]
	public const int AKCOMPANYID_MCDSP = 256;

	[Token(Token = "0x4002EDB")]
	public const int AKCOMPANYID_WAVEARTS = 257;

	[Token(Token = "0x4002EDC")]
	public const int AKCOMPANYID_PHONETICARTS = 258;

	[Token(Token = "0x4002EDD")]
	public const int AKCOMPANYID_IZOTOPE = 259;

	[Token(Token = "0x4002EDE")]
	public const int AKCOMPANYID_GENAUDIO = 260;

	[Token(Token = "0x4002EDF")]
	public const int AKCOMPANYID_CRANKCASEAUDIO = 261;

	[Token(Token = "0x4002EE0")]
	public const int AKCOMPANYID_IOSONO = 262;

	[Token(Token = "0x4002EE1")]
	public const int AKCOMPANYID_AUROTECHNOLOGIES = 263;

	[Token(Token = "0x4002EE2")]
	public const int AKCOMPANYID_DOLBY = 264;

	[Token(Token = "0x4002EE3")]
	public const int AKCOMPANYID_TWOBIGEARS = 265;

	[Token(Token = "0x4002EE4")]
	public const int AKCOMPANYID_OCULUS = 266;

	[Token(Token = "0x4002EE5")]
	public const int AKCOMPANYID_BLUERIPPLESOUND = 267;

	[Token(Token = "0x4002EE6")]
	public const int AKCOMPANYID_ENZIEN = 268;

	[Token(Token = "0x4002EE7")]
	public const int AKCOMPANYID_KROTOS = 269;

	[Token(Token = "0x4002EE8")]
	public const int AKCOMPANYID_NURULIZE = 270;

	[Token(Token = "0x4002EE9")]
	public const int AKCOMPANYID_SUPERPOWERED = 271;

	[Token(Token = "0x4002EEA")]
	public const int AKCOMPANYID_GOOGLE = 272;

	[Token(Token = "0x4002EEB")]
	public const int AKCOMPANYID_VISISONICS = 277;

	[Token(Token = "0x4002EEC")]
	public const int AKCODECID_BANK = 0;

	[Token(Token = "0x4002EED")]
	public const int AKCODECID_PCM = 1;

	[Token(Token = "0x4002EEE")]
	public const int AKCODECID_ADPCM = 2;

	[Token(Token = "0x4002EEF")]
	public const int AKCODECID_XMA = 3;

	[Token(Token = "0x4002EF0")]
	public const int AKCODECID_VORBIS = 4;

	[Token(Token = "0x4002EF1")]
	public const int AKCODECID_WIIADPCM = 5;

	[Token(Token = "0x4002EF2")]
	public const int AKCODECID_PCMEX = 7;

	[Token(Token = "0x4002EF3")]
	public const int AKCODECID_EXTERNAL_SOURCE = 8;

	[Token(Token = "0x4002EF4")]
	public const int AKCODECID_XWMA = 9;

	[Token(Token = "0x4002EF5")]
	public const int AKCODECID_AAC = 10;

	[Token(Token = "0x4002EF6")]
	public const int AKCODECID_FILE_PACKAGE = 11;

	[Token(Token = "0x4002EF7")]
	public const int AKCODECID_ATRAC9 = 12;

	[Token(Token = "0x4002EF8")]
	public const int AKCODECID_VAG = 13;

	[Token(Token = "0x4002EF9")]
	public const int AKCODECID_PROFILERCAPTURE = 14;

	[Token(Token = "0x4002EFA")]
	public const int AKCODECID_ANALYSISFILE = 15;

	[Token(Token = "0x4002EFB")]
	public const int AKCODECID_MIDI = 16;

	[Token(Token = "0x4002EFC")]
	public const int AKCODECID_OPUS = 17;

	[Token(Token = "0x4002EFD")]
	public const int AKCODECID_CAF = 18;

	[Token(Token = "0x4002EFE")]
	public const int AK_WAVE_FORMAT_VAG = 65531;

	[Token(Token = "0x4002EFF")]
	public const int AK_WAVE_FORMAT_AT9 = 65532;

	[Token(Token = "0x4002F00")]
	public const int AK_WAVE_FORMAT_VORBIS = 65535;

	[Token(Token = "0x4002F01")]
	public const int AK_WAVE_FORMAT_AAC = 43712;

	[Token(Token = "0x4002F02")]
	public const int AK_WAVE_FORMAT_OPUS = 12345;

	[Token(Token = "0x4002F03")]
	public const int WAVE_FORMAT_XMA2 = 358;

	[Token(Token = "0x4002F04")]
	public const int PANNER_NUM_STORAGE_BITS = 2;

	[Token(Token = "0x4002F05")]
	public const int POSSOURCE_NUM_STORAGE_BITS = 2;

	[Token(Token = "0x4002F06")]
	public const int AK_MAX_BITS_METERING_FLAGS = 5;

	[Token(Token = "0x4002F07")]
	public const int AK_OS_STRUCT_ALIGN = 4;

	[Token(Token = "0x4002F08")]
	public const int AK_64B_OS_STRUCT_ALIGN = 8;

	[Token(Token = "0x4002F09")]
	public const bool AK_ASYNC_OPEN_DEFAULT = false;

	[Token(Token = "0x4002F0A")]
	public const int AK_COMM_DEFAULT_DISCOVERY_PORT = 24024;

	[Token(Token = "0x4002F0B")]
	public const int AK_MIDI_EVENT_TYPE_INVALID = 0;

	[Token(Token = "0x4002F0C")]
	public const int AK_MIDI_EVENT_TYPE_NOTE_OFF = 128;

	[Token(Token = "0x4002F0D")]
	public const int AK_MIDI_EVENT_TYPE_NOTE_ON = 144;

	[Token(Token = "0x4002F0E")]
	public const int AK_MIDI_EVENT_TYPE_NOTE_AFTERTOUCH = 160;

	[Token(Token = "0x4002F0F")]
	public const int AK_MIDI_EVENT_TYPE_CONTROLLER = 176;

	[Token(Token = "0x4002F10")]
	public const int AK_MIDI_EVENT_TYPE_PROGRAM_CHANGE = 192;

	[Token(Token = "0x4002F11")]
	public const int AK_MIDI_EVENT_TYPE_CHANNEL_AFTERTOUCH = 208;

	[Token(Token = "0x4002F12")]
	public const int AK_MIDI_EVENT_TYPE_PITCH_BEND = 224;

	[Token(Token = "0x4002F13")]
	public const int AK_MIDI_EVENT_TYPE_SYSEX = 240;

	[Token(Token = "0x4002F14")]
	public const int AK_MIDI_EVENT_TYPE_ESCAPE = 247;

	[Token(Token = "0x4002F15")]
	public const int AK_MIDI_EVENT_TYPE_META = 255;

	[Token(Token = "0x4002F16")]
	public const int AK_MIDI_CC_BANK_SELECT_COARSE = 0;

	[Token(Token = "0x4002F17")]
	public const int AK_MIDI_CC_MOD_WHEEL_COARSE = 1;

	[Token(Token = "0x4002F18")]
	public const int AK_MIDI_CC_BREATH_CTRL_COARSE = 2;

	[Token(Token = "0x4002F19")]
	public const int AK_MIDI_CC_CTRL_3_COARSE = 3;

	[Token(Token = "0x4002F1A")]
	public const int AK_MIDI_CC_FOOT_PEDAL_COARSE = 4;

	[Token(Token = "0x4002F1B")]
	public const int AK_MIDI_CC_PORTAMENTO_COARSE = 5;

	[Token(Token = "0x4002F1C")]
	public const int AK_MIDI_CC_DATA_ENTRY_COARSE = 6;

	[Token(Token = "0x4002F1D")]
	public const int AK_MIDI_CC_VOLUME_COARSE = 7;

	[Token(Token = "0x4002F1E")]
	public const int AK_MIDI_CC_BALANCE_COARSE = 8;

	[Token(Token = "0x4002F1F")]
	public const int AK_MIDI_CC_CTRL_9_COARSE = 9;

	[Token(Token = "0x4002F20")]
	public const int AK_MIDI_CC_PAN_POSITION_COARSE = 10;

	[Token(Token = "0x4002F21")]
	public const int AK_MIDI_CC_EXPRESSION_COARSE = 11;

	[Token(Token = "0x4002F22")]
	public const int AK_MIDI_CC_EFFECT_CTRL_1_COARSE = 12;

	[Token(Token = "0x4002F23")]
	public const int AK_MIDI_CC_EFFECT_CTRL_2_COARSE = 13;

	[Token(Token = "0x4002F24")]
	public const int AK_MIDI_CC_CTRL_14_COARSE = 14;

	[Token(Token = "0x4002F25")]
	public const int AK_MIDI_CC_CTRL_15_COARSE = 15;

	[Token(Token = "0x4002F26")]
	public const int AK_MIDI_CC_GEN_SLIDER_1 = 16;

	[Token(Token = "0x4002F27")]
	public const int AK_MIDI_CC_GEN_SLIDER_2 = 17;

	[Token(Token = "0x4002F28")]
	public const int AK_MIDI_CC_GEN_SLIDER_3 = 18;

	[Token(Token = "0x4002F29")]
	public const int AK_MIDI_CC_GEN_SLIDER_4 = 19;

	[Token(Token = "0x4002F2A")]
	public const int AK_MIDI_CC_CTRL_20_COARSE = 20;

	[Token(Token = "0x4002F2B")]
	public const int AK_MIDI_CC_CTRL_21_COARSE = 21;

	[Token(Token = "0x4002F2C")]
	public const int AK_MIDI_CC_CTRL_22_COARSE = 22;

	[Token(Token = "0x4002F2D")]
	public const int AK_MIDI_CC_CTRL_23_COARSE = 23;

	[Token(Token = "0x4002F2E")]
	public const int AK_MIDI_CC_CTRL_24_COARSE = 24;

	[Token(Token = "0x4002F2F")]
	public const int AK_MIDI_CC_CTRL_25_COARSE = 25;

	[Token(Token = "0x4002F30")]
	public const int AK_MIDI_CC_CTRL_26_COARSE = 26;

	[Token(Token = "0x4002F31")]
	public const int AK_MIDI_CC_CTRL_27_COARSE = 27;

	[Token(Token = "0x4002F32")]
	public const int AK_MIDI_CC_CTRL_28_COARSE = 28;

	[Token(Token = "0x4002F33")]
	public const int AK_MIDI_CC_CTRL_29_COARSE = 29;

	[Token(Token = "0x4002F34")]
	public const int AK_MIDI_CC_CTRL_30_COARSE = 30;

	[Token(Token = "0x4002F35")]
	public const int AK_MIDI_CC_CTRL_31_COARSE = 31;

	[Token(Token = "0x4002F36")]
	public const int AK_MIDI_CC_BANK_SELECT_FINE = 32;

	[Token(Token = "0x4002F37")]
	public const int AK_MIDI_CC_MOD_WHEEL_FINE = 33;

	[Token(Token = "0x4002F38")]
	public const int AK_MIDI_CC_BREATH_CTRL_FINE = 34;

	[Token(Token = "0x4002F39")]
	public const int AK_MIDI_CC_CTRL_3_FINE = 35;

	[Token(Token = "0x4002F3A")]
	public const int AK_MIDI_CC_FOOT_PEDAL_FINE = 36;

	[Token(Token = "0x4002F3B")]
	public const int AK_MIDI_CC_PORTAMENTO_FINE = 37;

	[Token(Token = "0x4002F3C")]
	public const int AK_MIDI_CC_DATA_ENTRY_FINE = 38;

	[Token(Token = "0x4002F3D")]
	public const int AK_MIDI_CC_VOLUME_FINE = 39;

	[Token(Token = "0x4002F3E")]
	public const int AK_MIDI_CC_BALANCE_FINE = 40;

	[Token(Token = "0x4002F3F")]
	public const int AK_MIDI_CC_CTRL_9_FINE = 41;

	[Token(Token = "0x4002F40")]
	public const int AK_MIDI_CC_PAN_POSITION_FINE = 42;

	[Token(Token = "0x4002F41")]
	public const int AK_MIDI_CC_EXPRESSION_FINE = 43;

	[Token(Token = "0x4002F42")]
	public const int AK_MIDI_CC_EFFECT_CTRL_1_FINE = 44;

	[Token(Token = "0x4002F43")]
	public const int AK_MIDI_CC_EFFECT_CTRL_2_FINE = 45;

	[Token(Token = "0x4002F44")]
	public const int AK_MIDI_CC_CTRL_14_FINE = 46;

	[Token(Token = "0x4002F45")]
	public const int AK_MIDI_CC_CTRL_15_FINE = 47;

	[Token(Token = "0x4002F46")]
	public const int AK_MIDI_CC_CTRL_20_FINE = 52;

	[Token(Token = "0x4002F47")]
	public const int AK_MIDI_CC_CTRL_21_FINE = 53;

	[Token(Token = "0x4002F48")]
	public const int AK_MIDI_CC_CTRL_22_FINE = 54;

	[Token(Token = "0x4002F49")]
	public const int AK_MIDI_CC_CTRL_23_FINE = 55;

	[Token(Token = "0x4002F4A")]
	public const int AK_MIDI_CC_CTRL_24_FINE = 56;

	[Token(Token = "0x4002F4B")]
	public const int AK_MIDI_CC_CTRL_25_FINE = 57;

	[Token(Token = "0x4002F4C")]
	public const int AK_MIDI_CC_CTRL_26_FINE = 58;

	[Token(Token = "0x4002F4D")]
	public const int AK_MIDI_CC_CTRL_27_FINE = 59;

	[Token(Token = "0x4002F4E")]
	public const int AK_MIDI_CC_CTRL_28_FINE = 60;

	[Token(Token = "0x4002F4F")]
	public const int AK_MIDI_CC_CTRL_29_FINE = 61;

	[Token(Token = "0x4002F50")]
	public const int AK_MIDI_CC_CTRL_30_FINE = 62;

	[Token(Token = "0x4002F51")]
	public const int AK_MIDI_CC_CTRL_31_FINE = 63;

	[Token(Token = "0x4002F52")]
	public const int AK_MIDI_CC_HOLD_PEDAL = 64;

	[Token(Token = "0x4002F53")]
	public const int AK_MIDI_CC_PORTAMENTO_ON_OFF = 65;

	[Token(Token = "0x4002F54")]
	public const int AK_MIDI_CC_SUSTENUTO_PEDAL = 66;

	[Token(Token = "0x4002F55")]
	public const int AK_MIDI_CC_SOFT_PEDAL = 67;

	[Token(Token = "0x4002F56")]
	public const int AK_MIDI_CC_LEGATO_PEDAL = 68;

	[Token(Token = "0x4002F57")]
	public const int AK_MIDI_CC_HOLD_PEDAL_2 = 69;

	[Token(Token = "0x4002F58")]
	public const int AK_MIDI_CC_SOUND_VARIATION = 70;

	[Token(Token = "0x4002F59")]
	public const int AK_MIDI_CC_SOUND_TIMBRE = 71;

	[Token(Token = "0x4002F5A")]
	public const int AK_MIDI_CC_SOUND_RELEASE_TIME = 72;

	[Token(Token = "0x4002F5B")]
	public const int AK_MIDI_CC_SOUND_ATTACK_TIME = 73;

	[Token(Token = "0x4002F5C")]
	public const int AK_MIDI_CC_SOUND_BRIGHTNESS = 74;

	[Token(Token = "0x4002F5D")]
	public const int AK_MIDI_CC_SOUND_CTRL_6 = 75;

	[Token(Token = "0x4002F5E")]
	public const int AK_MIDI_CC_SOUND_CTRL_7 = 76;

	[Token(Token = "0x4002F5F")]
	public const int AK_MIDI_CC_SOUND_CTRL_8 = 77;

	[Token(Token = "0x4002F60")]
	public const int AK_MIDI_CC_SOUND_CTRL_9 = 78;

	[Token(Token = "0x4002F61")]
	public const int AK_MIDI_CC_SOUND_CTRL_10 = 79;

	[Token(Token = "0x4002F62")]
	public const int AK_MIDI_CC_GENERAL_BUTTON_1 = 80;

	[Token(Token = "0x4002F63")]
	public const int AK_MIDI_CC_GENERAL_BUTTON_2 = 81;

	[Token(Token = "0x4002F64")]
	public const int AK_MIDI_CC_GENERAL_BUTTON_3 = 82;

	[Token(Token = "0x4002F65")]
	public const int AK_MIDI_CC_GENERAL_BUTTON_4 = 83;

	[Token(Token = "0x4002F66")]
	public const int AK_MIDI_CC_REVERB_LEVEL = 91;

	[Token(Token = "0x4002F67")]
	public const int AK_MIDI_CC_TREMOLO_LEVEL = 92;

	[Token(Token = "0x4002F68")]
	public const int AK_MIDI_CC_CHORUS_LEVEL = 93;

	[Token(Token = "0x4002F69")]
	public const int AK_MIDI_CC_CELESTE_LEVEL = 94;

	[Token(Token = "0x4002F6A")]
	public const int AK_MIDI_CC_PHASER_LEVEL = 95;

	[Token(Token = "0x4002F6B")]
	public const int AK_MIDI_CC_DATA_BUTTON_P1 = 96;

	[Token(Token = "0x4002F6C")]
	public const int AK_MIDI_CC_DATA_BUTTON_M1 = 97;

	[Token(Token = "0x4002F6D")]
	public const int AK_MIDI_CC_NON_REGISTER_COARSE = 98;

	[Token(Token = "0x4002F6E")]
	public const int AK_MIDI_CC_NON_REGISTER_FINE = 99;

	[Token(Token = "0x4002F6F")]
	public const int AK_MIDI_CC_ALL_SOUND_OFF = 120;

	[Token(Token = "0x4002F70")]
	public const int AK_MIDI_CC_ALL_CONTROLLERS_OFF = 121;

	[Token(Token = "0x4002F71")]
	public const int AK_MIDI_CC_LOCAL_KEYBOARD = 122;

	[Token(Token = "0x4002F72")]
	public const int AK_MIDI_CC_ALL_NOTES_OFF = 123;

	[Token(Token = "0x4002F73")]
	public const int AK_MIDI_CC_OMNI_MODE_OFF = 124;

	[Token(Token = "0x4002F74")]
	public const int AK_MIDI_CC_OMNI_MODE_ON = 125;

	[Token(Token = "0x4002F75")]
	public const int AK_MIDI_CC_OMNI_MONOPHONIC_ON = 126;

	[Token(Token = "0x4002F76")]
	public const int AK_MIDI_CC_OMNI_POLYPHONIC_ON = 127;

	[Token(Token = "0x4002F77")]
	public const int AK_SPEAKER_FRONT_LEFT = 1;

	[Token(Token = "0x4002F78")]
	public const int AK_SPEAKER_FRONT_RIGHT = 2;

	[Token(Token = "0x4002F79")]
	public const int AK_SPEAKER_FRONT_CENTER = 4;

	[Token(Token = "0x4002F7A")]
	public const int AK_SPEAKER_LOW_FREQUENCY = 8;

	[Token(Token = "0x4002F7B")]
	public const int AK_SPEAKER_BACK_LEFT = 16;

	[Token(Token = "0x4002F7C")]
	public const int AK_SPEAKER_BACK_RIGHT = 32;

	[Token(Token = "0x4002F7D")]
	public const int AK_SPEAKER_BACK_CENTER = 256;

	[Token(Token = "0x4002F7E")]
	public const int AK_SPEAKER_SIDE_LEFT = 512;

	[Token(Token = "0x4002F7F")]
	public const int AK_SPEAKER_SIDE_RIGHT = 1024;

	[Token(Token = "0x4002F80")]
	public const int AK_SPEAKER_TOP = 2048;

	[Token(Token = "0x4002F81")]
	public const int AK_SPEAKER_HEIGHT_FRONT_LEFT = 4096;

	[Token(Token = "0x4002F82")]
	public const int AK_SPEAKER_HEIGHT_FRONT_CENTER = 8192;

	[Token(Token = "0x4002F83")]
	public const int AK_SPEAKER_HEIGHT_FRONT_RIGHT = 16384;

	[Token(Token = "0x4002F84")]
	public const int AK_SPEAKER_HEIGHT_BACK_LEFT = 32768;

	[Token(Token = "0x4002F85")]
	public const int AK_SPEAKER_HEIGHT_BACK_CENTER = 65536;

	[Token(Token = "0x4002F86")]
	public const int AK_SPEAKER_HEIGHT_BACK_RIGHT = 131072;

	[Token(Token = "0x4002F87")]
	public const int AK_SPEAKER_SETUP_MONO = 4;

	[Token(Token = "0x4002F88")]
	public const int AK_SPEAKER_SETUP_0POINT1 = 8;

	[Token(Token = "0x4002F89")]
	public const int AK_SPEAKER_SETUP_1POINT1 = 12;

	[Token(Token = "0x4002F8A")]
	public const int AK_SPEAKER_SETUP_STEREO = 3;

	[Token(Token = "0x4002F8B")]
	public const int AK_SPEAKER_SETUP_2POINT1 = 11;

	[Token(Token = "0x4002F8C")]
	public const int AK_SPEAKER_SETUP_3STEREO = 7;

	[Token(Token = "0x4002F8D")]
	public const int AK_SPEAKER_SETUP_3POINT1 = 15;

	[Token(Token = "0x4002F8E")]
	public const int AK_SPEAKER_SETUP_4 = 1539;

	[Token(Token = "0x4002F8F")]
	public const int AK_SPEAKER_SETUP_4POINT1 = 1547;

	[Token(Token = "0x4002F90")]
	public const int AK_SPEAKER_SETUP_5 = 1543;

	[Token(Token = "0x4002F91")]
	public const int AK_SPEAKER_SETUP_5POINT1 = 1551;

	[Token(Token = "0x4002F92")]
	public const int AK_SPEAKER_SETUP_6 = 1587;

	[Token(Token = "0x4002F93")]
	public const int AK_SPEAKER_SETUP_6POINT1 = 1595;

	[Token(Token = "0x4002F94")]
	public const int AK_SPEAKER_SETUP_7 = 1591;

	[Token(Token = "0x4002F95")]
	public const int AK_SPEAKER_SETUP_7POINT1 = 1599;

	[Token(Token = "0x4002F96")]
	public const int AK_SPEAKER_SETUP_SURROUND = 259;

	[Token(Token = "0x4002F97")]
	public const int AK_SPEAKER_SETUP_DPL2 = 1539;

	[Token(Token = "0x4002F98")]
	public const int AK_SPEAKER_SETUP_HEIGHT_4 = 184320;

	[Token(Token = "0x4002F99")]
	public const int AK_SPEAKER_SETUP_HEIGHT_5 = 192512;

	[Token(Token = "0x4002F9A")]
	public const int AK_SPEAKER_SETUP_HEIGHT_ALL = 258048;

	[Token(Token = "0x4002F9B")]
	public const int AK_SPEAKER_SETUP_AURO_222 = 22019;

	[Token(Token = "0x4002F9C")]
	public const int AK_SPEAKER_SETUP_AURO_8 = 185859;

	[Token(Token = "0x4002F9D")]
	public const int AK_SPEAKER_SETUP_AURO_9 = 185863;

	[Token(Token = "0x4002F9E")]
	public const int AK_SPEAKER_SETUP_AURO_9POINT1 = 185871;

	[Token(Token = "0x4002F9F")]
	public const int AK_SPEAKER_SETUP_AURO_10 = 187911;

	[Token(Token = "0x4002FA0")]
	public const int AK_SPEAKER_SETUP_AURO_10POINT1 = 187919;

	[Token(Token = "0x4002FA1")]
	public const int AK_SPEAKER_SETUP_AURO_11 = 196103;

	[Token(Token = "0x4002FA2")]
	public const int AK_SPEAKER_SETUP_AURO_11POINT1 = 196111;

	[Token(Token = "0x4002FA3")]
	public const int AK_SPEAKER_SETUP_AURO_11_740 = 185911;

	[Token(Token = "0x4002FA4")]
	public const int AK_SPEAKER_SETUP_AURO_11POINT1_740 = 185919;

	[Token(Token = "0x4002FA5")]
	public const int AK_SPEAKER_SETUP_AURO_13_751 = 196151;

	[Token(Token = "0x4002FA6")]
	public const int AK_SPEAKER_SETUP_AURO_13POINT1_751 = 196159;

	[Token(Token = "0x4002FA7")]
	public const int AK_SPEAKER_SETUP_DOLBY_5_0_2 = 22023;

	[Token(Token = "0x4002FA8")]
	public const int AK_SPEAKER_SETUP_DOLBY_5_1_2 = 22031;

	[Token(Token = "0x4002FA9")]
	public const int AK_SPEAKER_SETUP_DOLBY_6_0_2 = 22067;

	[Token(Token = "0x4002FAA")]
	public const int AK_SPEAKER_SETUP_DOLBY_6_1_2 = 22075;

	[Token(Token = "0x4002FAB")]
	public const int AK_SPEAKER_SETUP_DOLBY_6_0_4 = 185907;

	[Token(Token = "0x4002FAC")]
	public const int AK_SPEAKER_SETUP_DOLBY_6_1_4 = 185915;

	[Token(Token = "0x4002FAD")]
	public const int AK_SPEAKER_SETUP_DOLBY_7_0_2 = 22071;

	[Token(Token = "0x4002FAE")]
	public const int AK_SPEAKER_SETUP_DOLBY_7_1_2 = 22079;

	[Token(Token = "0x4002FAF")]
	public const int AK_SPEAKER_SETUP_DOLBY_7_0_4 = 185911;

	[Token(Token = "0x4002FB0")]
	public const int AK_SPEAKER_SETUP_DOLBY_7_1_4 = 185919;

	[Token(Token = "0x4002FB1")]
	public const int AK_SPEAKER_SETUP_ALL_SPEAKERS = 261951;

	[Token(Token = "0x4002FB2")]
	public const int AK_IDX_SETUP_FRONT_LEFT = 0;

	[Token(Token = "0x4002FB3")]
	public const int AK_IDX_SETUP_FRONT_RIGHT = 1;

	[Token(Token = "0x4002FB4")]
	public const int AK_IDX_SETUP_CENTER = 2;

	[Token(Token = "0x4002FB5")]
	public const int AK_IDX_SETUP_NOCENTER_BACK_LEFT = 2;

	[Token(Token = "0x4002FB6")]
	public const int AK_IDX_SETUP_NOCENTER_BACK_RIGHT = 3;

	[Token(Token = "0x4002FB7")]
	public const int AK_IDX_SETUP_NOCENTER_SIDE_LEFT = 4;

	[Token(Token = "0x4002FB8")]
	public const int AK_IDX_SETUP_NOCENTER_SIDE_RIGHT = 5;

	[Token(Token = "0x4002FB9")]
	public const int AK_IDX_SETUP_WITHCENTER_BACK_LEFT = 3;

	[Token(Token = "0x4002FBA")]
	public const int AK_IDX_SETUP_WITHCENTER_BACK_RIGHT = 4;

	[Token(Token = "0x4002FBB")]
	public const int AK_IDX_SETUP_WITHCENTER_SIDE_LEFT = 5;

	[Token(Token = "0x4002FBC")]
	public const int AK_IDX_SETUP_WITHCENTER_SIDE_RIGHT = 6;

	[Token(Token = "0x4002FBD")]
	public const int AK_IDX_SETUP_0_LFE = 0;

	[Token(Token = "0x4002FBE")]
	public const int AK_IDX_SETUP_1_CENTER = 0;

	[Token(Token = "0x4002FBF")]
	public const int AK_IDX_SETUP_1_LFE = 1;

	[Token(Token = "0x4002FC0")]
	public const int AK_IDX_SETUP_2_LEFT = 0;

	[Token(Token = "0x4002FC1")]
	public const int AK_IDX_SETUP_2_RIGHT = 1;

	[Token(Token = "0x4002FC2")]
	public const int AK_IDX_SETUP_2_LFE = 2;

	[Token(Token = "0x4002FC3")]
	public const int AK_IDX_SETUP_3_LEFT = 0;

	[Token(Token = "0x4002FC4")]
	public const int AK_IDX_SETUP_3_RIGHT = 1;

	[Token(Token = "0x4002FC5")]
	public const int AK_IDX_SETUP_3_CENTER = 2;

	[Token(Token = "0x4002FC6")]
	public const int AK_IDX_SETUP_3_LFE = 3;

	[Token(Token = "0x4002FC7")]
	public const int AK_IDX_SETUP_4_FRONTLEFT = 0;

	[Token(Token = "0x4002FC8")]
	public const int AK_IDX_SETUP_4_FRONTRIGHT = 1;

	[Token(Token = "0x4002FC9")]
	public const int AK_IDX_SETUP_4_REARLEFT = 2;

	[Token(Token = "0x4002FCA")]
	public const int AK_IDX_SETUP_4_REARRIGHT = 3;

	[Token(Token = "0x4002FCB")]
	public const int AK_IDX_SETUP_4_LFE = 4;

	[Token(Token = "0x4002FCC")]
	public const int AK_IDX_SETUP_5_FRONTLEFT = 0;

	[Token(Token = "0x4002FCD")]
	public const int AK_IDX_SETUP_5_FRONTRIGHT = 1;

	[Token(Token = "0x4002FCE")]
	public const int AK_IDX_SETUP_5_CENTER = 2;

	[Token(Token = "0x4002FCF")]
	public const int AK_IDX_SETUP_5_REARLEFT = 3;

	[Token(Token = "0x4002FD0")]
	public const int AK_IDX_SETUP_5_REARRIGHT = 4;

	[Token(Token = "0x4002FD1")]
	public const int AK_IDX_SETUP_5_LFE = 5;

	[Token(Token = "0x4002FD2")]
	public const int AK_IDX_SETUP_6_FRONTLEFT = 0;

	[Token(Token = "0x4002FD3")]
	public const int AK_IDX_SETUP_6_FRONTRIGHT = 1;

	[Token(Token = "0x4002FD4")]
	public const int AK_IDX_SETUP_6_REARLEFT = 2;

	[Token(Token = "0x4002FD5")]
	public const int AK_IDX_SETUP_6_REARRIGHT = 3;

	[Token(Token = "0x4002FD6")]
	public const int AK_IDX_SETUP_6_SIDELEFT = 4;

	[Token(Token = "0x4002FD7")]
	public const int AK_IDX_SETUP_6_SIDERIGHT = 5;

	[Token(Token = "0x4002FD8")]
	public const int AK_IDX_SETUP_6_LFE = 6;

	[Token(Token = "0x4002FD9")]
	public const int AK_IDX_SETUP_7_FRONTLEFT = 0;

	[Token(Token = "0x4002FDA")]
	public const int AK_IDX_SETUP_7_FRONTRIGHT = 1;

	[Token(Token = "0x4002FDB")]
	public const int AK_IDX_SETUP_7_CENTER = 2;

	[Token(Token = "0x4002FDC")]
	public const int AK_IDX_SETUP_7_REARLEFT = 3;

	[Token(Token = "0x4002FDD")]
	public const int AK_IDX_SETUP_7_REARRIGHT = 4;

	[Token(Token = "0x4002FDE")]
	public const int AK_IDX_SETUP_7_SIDELEFT = 5;

	[Token(Token = "0x4002FDF")]
	public const int AK_IDX_SETUP_7_SIDERIGHT = 6;

	[Token(Token = "0x4002FE0")]
	public const int AK_IDX_SETUP_7_LFE = 7;

	[Token(Token = "0x4002FE1")]
	public const int AK_SPEAKER_SETUP_0_1 = 8;

	[Token(Token = "0x4002FE2")]
	public const int AK_SPEAKER_SETUP_1_0_CENTER = 4;

	[Token(Token = "0x4002FE3")]
	public const int AK_SPEAKER_SETUP_1_1_CENTER = 12;

	[Token(Token = "0x4002FE4")]
	public const int AK_SPEAKER_SETUP_2_0 = 3;

	[Token(Token = "0x4002FE5")]
	public const int AK_SPEAKER_SETUP_2_1 = 11;

	[Token(Token = "0x4002FE6")]
	public const int AK_SPEAKER_SETUP_3_0 = 7;

	[Token(Token = "0x4002FE7")]
	public const int AK_SPEAKER_SETUP_3_1 = 15;

	[Token(Token = "0x4002FE8")]
	public const int AK_SPEAKER_SETUP_FRONT = 7;

	[Token(Token = "0x4002FE9")]
	public const int AK_SPEAKER_SETUP_4_0 = 1539;

	[Token(Token = "0x4002FEA")]
	public const int AK_SPEAKER_SETUP_4_1 = 1547;

	[Token(Token = "0x4002FEB")]
	public const int AK_SPEAKER_SETUP_5_0 = 1543;

	[Token(Token = "0x4002FEC")]
	public const int AK_SPEAKER_SETUP_5_1 = 1551;

	[Token(Token = "0x4002FED")]
	public const int AK_SPEAKER_SETUP_6_0 = 1587;

	[Token(Token = "0x4002FEE")]
	public const int AK_SPEAKER_SETUP_6_1 = 1595;

	[Token(Token = "0x4002FEF")]
	public const int AK_SPEAKER_SETUP_7_0 = 1591;

	[Token(Token = "0x4002FF0")]
	public const int AK_SPEAKER_SETUP_7_1 = 1599;

	[Token(Token = "0x4002FF1")]
	public const int AK_SPEAKER_SETUP_DEFAULT_PLANE = 1599;

	[Token(Token = "0x4002FF2")]
	public const int AK_SUPPORTED_STANDARD_CHANNEL_MASK = 261951;

	[Token(Token = "0x4002FF3")]
	public const int AK_STANDARD_MAX_NUM_CHANNELS = 8;

	[Token(Token = "0x4002FF4")]
	public const int AK_MAX_NUM_TEXTURE = 4;

	[Token(Token = "0x4002FF5")]
	public const int AK_MAX_REFLECT_ORDER = 4;

	[Token(Token = "0x4002FF6")]
	public const int AK_MAX_SOUND_PROPAGATION_DEPTH = 8;

	[Token(Token = "0x4002FF7")]
	public const double AK_DEFAULT_DIFFR_SHADOW_DEGREES = 30.0;

	[Token(Token = "0x4002FF8")]
	public const double AK_DEFAULT_DIFFR_SHADOW_ATTEN = 2.0;

	[Token(Token = "0x4002FF9")]
	[FieldOffset(Offset = "0x0")]
	private static GameObjectHashFunction gameObjectHash;

	[Token(Token = "0x4002FFA")]
	[FieldOffset(Offset = "0x8")]
	private static readonly HashSet<ulong> RegisteredGameObjects;

	[Token(Token = "0x4002FFB")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A630", Offset = "0x85A630")]
	private static GameObjectHashFunction _003C_003Ef__mg_0024cache0;

	[Token(Token = "0x4002FFC")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A640", Offset = "0x85A640")]
	private static GameObjectHashFunction _003C_003Ef__mg_0024cache1;

	[Token(Token = "0x170007B6")]
	public static uint AK_SOUNDBANK_VERSION
	{
		[Token(Token = "0x6003D66")]
		[Address(RVA = "0xB4ABD0", Offset = "0xB4ABD0", VA = "0xB4ABD0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170007B7")]
	public static ushort AK_INT
	{
		[Token(Token = "0x6003D67")]
		[Address(RVA = "0xB4ACB4", Offset = "0xB4ACB4", VA = "0xB4ACB4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170007B8")]
	public static ushort AK_FLOAT
	{
		[Token(Token = "0x6003D68")]
		[Address(RVA = "0xB4AD98", Offset = "0xB4AD98", VA = "0xB4AD98")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170007B9")]
	public static byte AK_INTERLEAVED
	{
		[Token(Token = "0x6003D69")]
		[Address(RVA = "0xB4AE7C", Offset = "0xB4AE7C", VA = "0xB4AE7C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170007BA")]
	public static byte AK_NONINTERLEAVED
	{
		[Token(Token = "0x6003D6A")]
		[Address(RVA = "0xB4AF60", Offset = "0xB4AF60", VA = "0xB4AF60")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170007BB")]
	public static uint AK_LE_NATIVE_BITSPERSAMPLE
	{
		[Token(Token = "0x6003D6B")]
		[Address(RVA = "0xB4B044", Offset = "0xB4B044", VA = "0xB4B044")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170007BC")]
	public static uint AK_LE_NATIVE_SAMPLETYPE
	{
		[Token(Token = "0x6003D6C")]
		[Address(RVA = "0xB4B128", Offset = "0xB4B128", VA = "0xB4B128")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170007BD")]
	public static uint AK_LE_NATIVE_INTERLEAVE
	{
		[Token(Token = "0x6003D6D")]
		[Address(RVA = "0xB4B20C", Offset = "0xB4B20C", VA = "0xB4B20C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170007BE")]
	public static byte AK_INVALID_MIDI_CHANNEL
	{
		[Token(Token = "0x6003E3D")]
		[Address(RVA = "0xB5D630", Offset = "0xB5D630", VA = "0xB5D630")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170007BF")]
	public static byte AK_INVALID_MIDI_NOTE
	{
		[Token(Token = "0x6003E3E")]
		[Address(RVA = "0xB5D714", Offset = "0xB5D714", VA = "0xB5D714")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170007C0")]
	public static float kDefaultMaxPathLength
	{
		[Token(Token = "0x6003E72")]
		[Address(RVA = "0xB61978", Offset = "0xB61978", VA = "0xB61978")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170007C1")]
	public static int g_SpatialAudioPoolId
	{
		[Token(Token = "0x6003E74")]
		[Address(RVA = "0xB61B58", Offset = "0xB61B58", VA = "0xB61B58")]
		get
		{
			return default;
		}
		[Token(Token = "0x6003E73")]
		[Address(RVA = "0xB61A5C", Offset = "0xB61A5C", VA = "0xB61A5C")]
		set
		{
		}
	}

	[Token(Token = "0x170007C2")]
	public static GameObjectHashFunction GameObjectHash
	{
		[Token(Token = "0x6003EAE")]
		[Address(RVA = "0xB65ECC", Offset = "0xB65ECC", VA = "0xB65ECC")]
		set
		{
		}
	}

	[Token(Token = "0x6003D65")]
	[Address(RVA = "0xB4ABC8", Offset = "0xB4ABC8", VA = "0xB4ABC8")]
	public AkSoundEngine()
	{
	}

	[Token(Token = "0x6003D6E")]
	[Address(RVA = "0xB4B2F0", Offset = "0xB4B2F0", VA = "0xB4B2F0")]
	public static uint DynamicSequenceOpen(GameObject in_gameObjectID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie, AkDynamicSequenceType in_eDynamicSequenceType)
	{
		return default;
	}

	[Token(Token = "0x6003D6F")]
	[Address(RVA = "0xB4B540", Offset = "0xB4B540", VA = "0xB4B540")]
	public static uint DynamicSequenceOpen(GameObject in_gameObjectID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie)
	{
		return default;
	}

	[Token(Token = "0x6003D70")]
	[Address(RVA = "0xB4B778", Offset = "0xB4B778", VA = "0xB4B778")]
	public static uint DynamicSequenceOpen(GameObject in_gameObjectID, uint in_uFlags)
	{
		return default;
	}

	[Token(Token = "0x6003D71")]
	[Address(RVA = "0xB4B90C", Offset = "0xB4B90C", VA = "0xB4B90C")]
	public static uint DynamicSequenceOpen(GameObject in_gameObjectID)
	{
		return default;
	}

	[Token(Token = "0x6003D72")]
	[Address(RVA = "0xB4BA80", Offset = "0xB4BA80", VA = "0xB4BA80")]
	public static AKRESULT DynamicSequenceClose(uint in_playingID)
	{
		return default;
	}

	[Token(Token = "0x6003D73")]
	[Address(RVA = "0xB4BB7C", Offset = "0xB4BB7C", VA = "0xB4BB7C")]
	public static AKRESULT DynamicSequencePlay(uint in_playingID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve)
	{
		return default;
	}

	[Token(Token = "0x6003D74")]
	[Address(RVA = "0xB4BCA8", Offset = "0xB4BCA8", VA = "0xB4BCA8")]
	public static AKRESULT DynamicSequencePlay(uint in_playingID, int in_uTransitionDuration)
	{
		return default;
	}

	[Token(Token = "0x6003D75")]
	[Address(RVA = "0xB4BDC4", Offset = "0xB4BDC4", VA = "0xB4BDC4")]
	public static AKRESULT DynamicSequencePlay(uint in_playingID)
	{
		return default;
	}

	[Token(Token = "0x6003D76")]
	[Address(RVA = "0xB4BEC0", Offset = "0xB4BEC0", VA = "0xB4BEC0")]
	public static AKRESULT DynamicSequencePause(uint in_playingID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve)
	{
		return default;
	}

	[Token(Token = "0x6003D77")]
	[Address(RVA = "0xB4BFEC", Offset = "0xB4BFEC", VA = "0xB4BFEC")]
	public static AKRESULT DynamicSequencePause(uint in_playingID, int in_uTransitionDuration)
	{
		return default;
	}

	[Token(Token = "0x6003D78")]
	[Address(RVA = "0xB4C108", Offset = "0xB4C108", VA = "0xB4C108")]
	public static AKRESULT DynamicSequencePause(uint in_playingID)
	{
		return default;
	}

	[Token(Token = "0x6003D79")]
	[Address(RVA = "0xB4C204", Offset = "0xB4C204", VA = "0xB4C204")]
	public static AKRESULT DynamicSequenceResume(uint in_playingID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve)
	{
		return default;
	}

	[Token(Token = "0x6003D7A")]
	[Address(RVA = "0xB4C330", Offset = "0xB4C330", VA = "0xB4C330")]
	public static AKRESULT DynamicSequenceResume(uint in_playingID, int in_uTransitionDuration)
	{
		return default;
	}

	[Token(Token = "0x6003D7B")]
	[Address(RVA = "0xB4C44C", Offset = "0xB4C44C", VA = "0xB4C44C")]
	public static AKRESULT DynamicSequenceResume(uint in_playingID)
	{
		return default;
	}

	[Token(Token = "0x6003D7C")]
	[Address(RVA = "0xB4C548", Offset = "0xB4C548", VA = "0xB4C548")]
	public static AKRESULT DynamicSequenceStop(uint in_playingID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve)
	{
		return default;
	}

	[Token(Token = "0x6003D7D")]
	[Address(RVA = "0xB4C674", Offset = "0xB4C674", VA = "0xB4C674")]
	public static AKRESULT DynamicSequenceStop(uint in_playingID, int in_uTransitionDuration)
	{
		return default;
	}

	[Token(Token = "0x6003D7E")]
	[Address(RVA = "0xB4C790", Offset = "0xB4C790", VA = "0xB4C790")]
	public static AKRESULT DynamicSequenceStop(uint in_playingID)
	{
		return default;
	}

	[Token(Token = "0x6003D7F")]
	[Address(RVA = "0xB4C88C", Offset = "0xB4C88C", VA = "0xB4C88C")]
	public static AKRESULT DynamicSequenceBreak(uint in_playingID)
	{
		return default;
	}

	[Token(Token = "0x6003D80")]
	[Address(RVA = "0xB4C988", Offset = "0xB4C988", VA = "0xB4C988")]
	public static AKRESULT DynamicSequenceGetPauseTimes(uint in_playingID, out uint out_uTime, out uint out_uDuration)
	{
		return default;
	}

	[Token(Token = "0x6003D81")]
	[Address(RVA = "0xB4CAC8", Offset = "0xB4CAC8", VA = "0xB4CAC8")]
	public static AkPlaylist DynamicSequenceLockPlaylist(uint in_playingID)
	{
		return null;
	}

	[Token(Token = "0x6003D82")]
	[Address(RVA = "0xB4CC10", Offset = "0xB4CC10", VA = "0xB4CC10")]
	public static AKRESULT DynamicSequenceUnlockPlaylist(uint in_playingID)
	{
		return default;
	}

	[Token(Token = "0x6003D83")]
	[Address(RVA = "0xB4CD0C", Offset = "0xB4CD0C", VA = "0xB4CD0C")]
	public static bool IsInitialized()
	{
		return default;
	}

	[Token(Token = "0x6003D84")]
	[Address(RVA = "0xB4CDF8", Offset = "0xB4CDF8", VA = "0xB4CDF8")]
	public static AKRESULT GetAudioSettings(AkAudioSettings out_audioSettings)
	{
		return default;
	}

	[Token(Token = "0x6003D85")]
	[Address(RVA = "0xB4CF0C", Offset = "0xB4CF0C", VA = "0xB4CF0C")]
	public static AkChannelConfig GetSpeakerConfiguration(ulong in_idOutput)
	{
		return null;
	}

	[Token(Token = "0x6003D86")]
	[Address(RVA = "0xB4D03C", Offset = "0xB4D03C", VA = "0xB4D03C")]
	public static AkChannelConfig GetSpeakerConfiguration()
	{
		return null;
	}

	[Token(Token = "0x6003D87")]
	[Address(RVA = "0xB4D154", Offset = "0xB4D154", VA = "0xB4D154")]
	public static AKRESULT GetPanningRule(out int out_ePanningRule, ulong in_idOutput)
	{
		return default;
	}

	[Token(Token = "0x6003D88")]
	[Address(RVA = "0xB4D27C", Offset = "0xB4D27C", VA = "0xB4D27C")]
	public static AKRESULT GetPanningRule(out int out_ePanningRule)
	{
		return default;
	}

	[Token(Token = "0x6003D89")]
	[Address(RVA = "0xB4D384", Offset = "0xB4D384", VA = "0xB4D384")]
	public static AKRESULT SetPanningRule(AkPanningRule in_ePanningRule, ulong in_idOutput)
	{
		return default;
	}

	[Token(Token = "0x6003D8A")]
	[Address(RVA = "0xB4D4A0", Offset = "0xB4D4A0", VA = "0xB4D4A0")]
	public static AKRESULT SetPanningRule(AkPanningRule in_ePanningRule)
	{
		return default;
	}

	[Token(Token = "0x6003D8B")]
	[Address(RVA = "0xB4D59C", Offset = "0xB4D59C", VA = "0xB4D59C")]
	public static AKRESULT GetSpeakerAngles(float[] io_pfSpeakerAngles, ref uint io_uNumAngles, out float out_fHeightAngle, ulong in_idOutput)
	{
		return default;
	}

	[Token(Token = "0x6003D8C")]
	[Address(RVA = "0xB4D6FC", Offset = "0xB4D6FC", VA = "0xB4D6FC")]
	public static AKRESULT GetSpeakerAngles(float[] io_pfSpeakerAngles, ref uint io_uNumAngles, out float out_fHeightAngle)
	{
		return default;
	}

	[Token(Token = "0x6003D8D")]
	[Address(RVA = "0xB4D83C", Offset = "0xB4D83C", VA = "0xB4D83C")]
	public static AKRESULT SetSpeakerAngles(float[] in_pfSpeakerAngles, uint in_uNumAngles, float in_fHeightAngle, ulong in_idOutput)
	{
		return default;
	}

	[Token(Token = "0x6003D8E")]
	[Address(RVA = "0xB4D990", Offset = "0xB4D990", VA = "0xB4D990")]
	public static AKRESULT SetSpeakerAngles(float[] in_pfSpeakerAngles, uint in_uNumAngles, float in_fHeightAngle)
	{
		return default;
	}

	[Token(Token = "0x6003D8F")]
	[Address(RVA = "0xB4DAD4", Offset = "0xB4DAD4", VA = "0xB4DAD4")]
	public static AKRESULT SetVolumeThreshold(float in_fVolumeThresholdDB)
	{
		return default;
	}

	[Token(Token = "0x6003D90")]
	[Address(RVA = "0xB4DBDC", Offset = "0xB4DBDC", VA = "0xB4DBDC")]
	public static AKRESULT SetMaxNumVoicesLimit(ushort in_maxNumberVoices)
	{
		return default;
	}

	[Token(Token = "0x6003D91")]
	[Address(RVA = "0xB4DCD8", Offset = "0xB4DCD8", VA = "0xB4DCD8")]
	public static AKRESULT RenderAudio(bool in_bAllowSyncRender)
	{
		return default;
	}

	[Token(Token = "0x6003D92")]
	[Address(RVA = "0xB4DDD4", Offset = "0xB4DDD4", VA = "0xB4DDD4")]
	public static AKRESULT RenderAudio()
	{
		return default;
	}

	[Token(Token = "0x6003D93")]
	[Address(RVA = "0xB4DEB8", Offset = "0xB4DEB8", VA = "0xB4DEB8")]
	public static AKRESULT RegisterPluginDLL(string in_DllName)
	{
		return default;
	}

	[Token(Token = "0x6003D94")]
	[Address(RVA = "0xB4DFCC", Offset = "0xB4DFCC", VA = "0xB4DFCC")]
	public static uint GetIDFromString(string in_pszString)
	{
		return default;
	}

	[Token(Token = "0x6003D95")]
	[Address(RVA = "0xB4E0E0", Offset = "0xB4E0E0", VA = "0xB4E0E0")]
	public static uint PostEvent(uint in_eventID, GameObject in_gameObjectID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals, AkExternalSourceInfo in_pExternalSources, uint in_PlayingID)
	{
		return default;
	}

	[Token(Token = "0x6003D96")]
	[Address(RVA = "0xB4E384", Offset = "0xB4E384", VA = "0xB4E384")]
	public static uint PostEvent(uint in_eventID, GameObject in_gameObjectID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals, AkExternalSourceInfo in_pExternalSources)
	{
		return default;
	}

	[Token(Token = "0x6003D97")]
	[Address(RVA = "0xB4E61C", Offset = "0xB4E61C", VA = "0xB4E61C")]
	public static uint PostEvent(uint in_eventID, GameObject in_gameObjectID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals)
	{
		return default;
	}

	[Token(Token = "0x6003D98")]
	[Address(RVA = "0xB4E884", Offset = "0xB4E884", VA = "0xB4E884")]
	public static uint PostEvent(uint in_eventID, GameObject in_gameObjectID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie)
	{
		return default;
	}

	[Token(Token = "0x6003D99")]
	[Address(RVA = "0xB4EAD4", Offset = "0xB4EAD4", VA = "0xB4EAD4")]
	public static uint PostEvent(uint in_eventID, GameObject in_gameObjectID, uint in_uFlags)
	{
		return default;
	}

	[Token(Token = "0x6003D9A")]
	[Address(RVA = "0xB4EC78", Offset = "0xB4EC78", VA = "0xB4EC78")]
	public static uint PostEvent(uint in_eventID, GameObject in_gameObjectID)
	{
		return default;
	}

	[Token(Token = "0x6003D9B")]
	[Address(RVA = "0xB4EE0C", Offset = "0xB4EE0C", VA = "0xB4EE0C")]
	public static uint PostEvent(string in_pszEventName, GameObject in_gameObjectID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals, AkExternalSourceInfo in_pExternalSources, uint in_PlayingID)
	{
		return default;
	}

	[Token(Token = "0x6003D9C")]
	[Address(RVA = "0xB4F0D4", Offset = "0xB4F0D4", VA = "0xB4F0D4")]
	public static uint PostEvent(string in_pszEventName, GameObject in_gameObjectID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals, AkExternalSourceInfo in_pExternalSources)
	{
		return default;
	}

	[Token(Token = "0x6003D9D")]
	[Address(RVA = "0xB4F384", Offset = "0xB4F384", VA = "0xB4F384")]
	public static uint PostEvent(string in_pszEventName, GameObject in_gameObjectID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals)
	{
		return default;
	}

	[Token(Token = "0x6003D9E")]
	[Address(RVA = "0xB4F604", Offset = "0xB4F604", VA = "0xB4F604")]
	public static uint PostEvent(string in_pszEventName, GameObject in_gameObjectID, uint in_uFlags, AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie)
	{
		return default;
	}

	[Token(Token = "0x6003D9F")]
	[Address(RVA = "0xB4F86C", Offset = "0xB4F86C", VA = "0xB4F86C")]
	public static uint PostEvent(string in_pszEventName, GameObject in_gameObjectID, uint in_uFlags)
	{
		return default;
	}

	[Token(Token = "0x6003DA0")]
	[Address(RVA = "0xB4FA28", Offset = "0xB4FA28", VA = "0xB4FA28")]
	public static uint PostEvent(string in_pszEventName, GameObject in_gameObjectID)
	{
		return default;
	}

	[Token(Token = "0x6003DA1")]
	[Address(RVA = "0xB4FBD4", Offset = "0xB4FBD4", VA = "0xB4FBD4")]
	public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType, GameObject in_gameObjectID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve, uint in_PlayingID)
	{
		return default;
	}

	[Token(Token = "0x6003DA2")]
	[Address(RVA = "0xB4FD88", Offset = "0xB4FD88", VA = "0xB4FD88")]
	public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType, GameObject in_gameObjectID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve)
	{
		return default;
	}

	[Token(Token = "0x6003DA3")]
	[Address(RVA = "0xB4FF1C", Offset = "0xB4FF1C", VA = "0xB4FF1C")]
	public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType, GameObject in_gameObjectID, int in_uTransitionDuration)
	{
		return default;
	}

	[Token(Token = "0x6003DA4")]
	[Address(RVA = "0xB500A0", Offset = "0xB500A0", VA = "0xB500A0")]
	public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType, GameObject in_gameObjectID)
	{
		return default;
	}

	[Token(Token = "0x6003DA5")]
	[Address(RVA = "0xB50204", Offset = "0xB50204", VA = "0xB50204")]
	public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType)
	{
		return default;
	}

	[Token(Token = "0x6003DA6")]
	[Address(RVA = "0xB50320", Offset = "0xB50320", VA = "0xB50320")]
	public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType, GameObject in_gameObjectID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve, uint in_PlayingID)
	{
		return default;
	}

	[Token(Token = "0x6003DA7")]
	[Address(RVA = "0xB504EC", Offset = "0xB504EC", VA = "0xB504EC")]
	public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType, GameObject in_gameObjectID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve)
	{
		return default;
	}

	[Token(Token = "0x6003DA8")]
	[Address(RVA = "0xB50698", Offset = "0xB50698", VA = "0xB50698")]
	public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType, GameObject in_gameObjectID, int in_uTransitionDuration)
	{
		return default;
	}

	[Token(Token = "0x6003DA9")]
	[Address(RVA = "0xB50834", Offset = "0xB50834", VA = "0xB50834")]
	public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType, GameObject in_gameObjectID)
	{
		return default;
	}

	[Token(Token = "0x6003DAA")]
	[Address(RVA = "0xB509B0", Offset = "0xB509B0", VA = "0xB509B0")]
	public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType)
	{
		return default;
	}

	[Token(Token = "0x6003DAB")]
	[Address(RVA = "0xB50AE4", Offset = "0xB50AE4", VA = "0xB50AE4")]
	public static AKRESULT PostMIDIOnEvent(uint in_eventID, GameObject in_gameObjectID, AkMIDIPostArray in_pPosts, ushort in_uNumPosts)
	{
		return default;
	}

	[Token(Token = "0x6003DAC")]
	[Address(RVA = "0xB50C74", Offset = "0xB50C74", VA = "0xB50C74")]
	public static AKRESULT StopMIDIOnEvent(uint in_eventID, GameObject in_gameObjectID)
	{
		return default;
	}

	[Token(Token = "0x6003DAD")]
	[Address(RVA = "0xB50DC8", Offset = "0xB50DC8", VA = "0xB50DC8")]
	public static AKRESULT StopMIDIOnEvent(uint in_eventID)
	{
		return default;
	}

	[Token(Token = "0x6003DAE")]
	[Address(RVA = "0xB50EC4", Offset = "0xB50EC4", VA = "0xB50EC4")]
	public static AKRESULT StopMIDIOnEvent()
	{
		return default;
	}

	[Token(Token = "0x6003DAF")]
	[Address(RVA = "0xB50FA8", Offset = "0xB50FA8", VA = "0xB50FA8")]
	public static AKRESULT PinEventInStreamCache(uint in_eventID, sbyte in_uActivePriority, sbyte in_uInactivePriority)
	{
		return default;
	}

	[Token(Token = "0x6003DB0")]
	[Address(RVA = "0xB510D4", Offset = "0xB510D4", VA = "0xB510D4")]
	public static AKRESULT PinEventInStreamCache(string in_pszEventName, sbyte in_uActivePriority, sbyte in_uInactivePriority)
	{
		return default;
	}

	[Token(Token = "0x6003DB1")]
	[Address(RVA = "0xB51218", Offset = "0xB51218", VA = "0xB51218")]
	public static AKRESULT UnpinEventInStreamCache(uint in_eventID)
	{
		return default;
	}

	[Token(Token = "0x6003DB2")]
	[Address(RVA = "0xB51314", Offset = "0xB51314", VA = "0xB51314")]
	public static AKRESULT UnpinEventInStreamCache(string in_pszEventName)
	{
		return default;
	}

	[Token(Token = "0x6003DB3")]
	[Address(RVA = "0xB51428", Offset = "0xB51428", VA = "0xB51428")]
	public static AKRESULT GetBufferStatusForPinnedEvent(uint in_eventID, out float out_fPercentBuffered, out int out_bCachePinnedMemoryFull)
	{
		return default;
	}

	[Token(Token = "0x6003DB4")]
	[Address(RVA = "0xB51568", Offset = "0xB51568", VA = "0xB51568")]
	public static AKRESULT GetBufferStatusForPinnedEvent(string in_pszEventName, out float out_fPercentBuffered, out int out_bCachePinnedMemoryFull)
	{
		return default;
	}

	[Token(Token = "0x6003DB5")]
	[Address(RVA = "0xB516C0", Offset = "0xB516C0", VA = "0xB516C0")]
	public static AKRESULT SeekOnEvent(uint in_eventID, GameObject in_gameObjectID, int in_iPosition, bool in_bSeekToNearestMarker, uint in_PlayingID)
	{
		return default;
	}

	[Token(Token = "0x6003DB6")]
	[Address(RVA = "0xB51854", Offset = "0xB51854", VA = "0xB51854")]
	public static AKRESULT SeekOnEvent(uint in_eventID, GameObject in_gameObjectID, int in_iPosition, bool in_bSeekToNearestMarker)
	{
		return default;
	}

	[Token(Token = "0x6003DB7")]
	[Address(RVA = "0xB519D8", Offset = "0xB519D8", VA = "0xB519D8")]
	public static AKRESULT SeekOnEvent(uint in_eventID, GameObject in_gameObjectID, int in_iPosition)
	{
		return default;
	}

	[Token(Token = "0x6003DB8")]
	[Address(RVA = "0xB51B3C", Offset = "0xB51B3C", VA = "0xB51B3C")]
	public static AKRESULT SeekOnEvent(string in_pszEventName, GameObject in_gameObjectID, int in_iPosition, bool in_bSeekToNearestMarker, uint in_PlayingID)
	{
		return default;
	}

	[Token(Token = "0x6003DB9")]
	[Address(RVA = "0xB51CE8", Offset = "0xB51CE8", VA = "0xB51CE8")]
	public static AKRESULT SeekOnEvent(string in_pszEventName, GameObject in_gameObjectID, int in_iPosition, bool in_bSeekToNearestMarker)
	{
		return default;
	}

	[Token(Token = "0x6003DBA")]
	[Address(RVA = "0xB51E84", Offset = "0xB51E84", VA = "0xB51E84")]
	public static AKRESULT SeekOnEvent(string in_pszEventName, GameObject in_gameObjectID, int in_iPosition)
	{
		return default;
	}

	[Token(Token = "0x6003DBB")]
	[Address(RVA = "0xB52000", Offset = "0xB52000", VA = "0xB52000")]
	public static AKRESULT SeekOnEvent(uint in_eventID, GameObject in_gameObjectID, float in_fPercent, bool in_bSeekToNearestMarker, uint in_PlayingID)
	{
		return default;
	}

	[Token(Token = "0x6003DBC")]
	[Address(RVA = "0xB521A4", Offset = "0xB521A4", VA = "0xB521A4")]
	public static AKRESULT SeekOnEvent(uint in_eventID, GameObject in_gameObjectID, float in_fPercent, bool in_bSeekToNearestMarker)
	{
		return default;
	}

	[Token(Token = "0x6003DBD")]
	[Address(RVA = "0xB52328", Offset = "0xB52328", VA = "0xB52328")]
	public static AKRESULT SeekOnEvent(uint in_eventID, GameObject in_gameObjectID, float in_fPercent)
	{
		return default;
	}

	[Token(Token = "0x6003DBE")]
	[Address(RVA = "0xB5249C", Offset = "0xB5249C", VA = "0xB5249C")]
	public static AKRESULT SeekOnEvent(string in_pszEventName, GameObject in_gameObjectID, float in_fPercent, bool in_bSeekToNearestMarker, uint in_PlayingID)
	{
		return default;
	}

	[Token(Token = "0x6003DBF")]
	[Address(RVA = "0xB52658", Offset = "0xB52658", VA = "0xB52658")]
	public static AKRESULT SeekOnEvent(string in_pszEventName, GameObject in_gameObjectID, float in_fPercent, bool in_bSeekToNearestMarker)
	{
		return default;
	}

	[Token(Token = "0x6003DC0")]
	[Address(RVA = "0xB527F4", Offset = "0xB527F4", VA = "0xB527F4")]
	public static AKRESULT SeekOnEvent(string in_pszEventName, GameObject in_gameObjectID, float in_fPercent)
	{
		return default;
	}

	[Token(Token = "0x6003DC1")]
	[Address(RVA = "0xB52980", Offset = "0xB52980", VA = "0xB52980")]
	public static void CancelEventCallbackCookie(object in_pCookie)
	{
	}

	[Token(Token = "0x6003DC2")]
	[Address(RVA = "0xB529EC", Offset = "0xB529EC", VA = "0xB529EC")]
	public static void CancelEventCallbackGameObject(GameObject in_gameObjectID)
	{
	}

	[Token(Token = "0x6003DC3")]
	[Address(RVA = "0xB52B20", Offset = "0xB52B20", VA = "0xB52B20")]
	public static void CancelEventCallback(uint in_playingID)
	{
	}

	[Token(Token = "0x6003DC4")]
	[Address(RVA = "0xB52B8C", Offset = "0xB52B8C", VA = "0xB52B8C")]
	public static AKRESULT GetSourcePlayPosition(uint in_PlayingID, out int out_puPosition, bool in_bExtrapolate)
	{
		return default;
	}

	[Token(Token = "0x6003DC5")]
	[Address(RVA = "0xB52CC4", Offset = "0xB52CC4", VA = "0xB52CC4")]
	public static AKRESULT GetSourcePlayPosition(uint in_PlayingID, out int out_puPosition)
	{
		return default;
	}

	[Token(Token = "0x6003DC6")]
	[Address(RVA = "0xB52DEC", Offset = "0xB52DEC", VA = "0xB52DEC")]
	public static AKRESULT GetSourceStreamBuffering(uint in_PlayingID, out int out_buffering, out int out_bIsBuffering)
	{
		return default;
	}

	[Token(Token = "0x6003DC7")]
	[Address(RVA = "0xB52F2C", Offset = "0xB52F2C", VA = "0xB52F2C")]
	public static void StopAll(GameObject in_gameObjectID)
	{
	}

	[Token(Token = "0x6003DC8")]
	[Address(RVA = "0xB53060", Offset = "0xB53060", VA = "0xB53060")]
	public static void StopAll()
	{
	}

	[Token(Token = "0x6003DC9")]
	[Address(RVA = "0xB53144", Offset = "0xB53144", VA = "0xB53144")]
	public static void StopPlayingID(uint in_playingID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve)
	{
	}

	[Token(Token = "0x6003DCA")]
	[Address(RVA = "0xB53270", Offset = "0xB53270", VA = "0xB53270")]
	public static void StopPlayingID(uint in_playingID, int in_uTransitionDuration)
	{
	}

	[Token(Token = "0x6003DCB")]
	[Address(RVA = "0xB5338C", Offset = "0xB5338C", VA = "0xB5338C")]
	public static void StopPlayingID(uint in_playingID)
	{
	}

	[Token(Token = "0x6003DCC")]
	[Address(RVA = "0xB53488", Offset = "0xB53488", VA = "0xB53488")]
	public static void SetRandomSeed(uint in_uSeed)
	{
	}

	[Token(Token = "0x6003DCD")]
	[Address(RVA = "0xB53584", Offset = "0xB53584", VA = "0xB53584")]
	public static void MuteBackgroundMusic(bool in_bMute)
	{
	}

	[Token(Token = "0x6003DCE")]
	[Address(RVA = "0xB53680", Offset = "0xB53680", VA = "0xB53680")]
	public static bool GetBackgroundMusicMute()
	{
		return default;
	}

	[Token(Token = "0x6003DCF")]
	[Address(RVA = "0xB5376C", Offset = "0xB5376C", VA = "0xB5376C")]
	public static AKRESULT SendPluginCustomGameData(uint in_busID, GameObject in_busObjectID, AkPluginType in_eType, uint in_uCompanyID, uint in_uPluginID, IntPtr in_pData, uint in_uSizeInBytes)
	{
		return default;
	}

	[Token(Token = "0x6003DD0")]
	[Address(RVA = "0xB53930", Offset = "0xB53930", VA = "0xB53930")]
	public static AKRESULT UnregisterAllGameObj()
	{
		return default;
	}

	[Token(Token = "0x6003DD1")]
	[Address(RVA = "0xB53A14", Offset = "0xB53A14", VA = "0xB53A14")]
	public static AKRESULT SetMultiplePositions(GameObject in_GameObjectID, AkPositionArray in_pPositions, ushort in_NumPositions, AkMultiPositionType in_eMultiPositionType)
	{
		return default;
	}

	[Token(Token = "0x6003DD2")]
	[Address(RVA = "0xB53B98", Offset = "0xB53B98", VA = "0xB53B98")]
	public static AKRESULT SetMultiplePositions(GameObject in_GameObjectID, AkPositionArray in_pPositions, ushort in_NumPositions)
	{
		return default;
	}

	[Token(Token = "0x6003DD3")]
	[Address(RVA = "0xB53CFC", Offset = "0xB53CFC", VA = "0xB53CFC")]
	public static AKRESULT SetMultiplePositions(GameObject in_GameObjectID, AkChannelEmitterArray in_pPositions, ushort in_NumPositions, AkMultiPositionType in_eMultiPositionType)
	{
		return default;
	}

	[Token(Token = "0x6003DD4")]
	[Address(RVA = "0xB53E80", Offset = "0xB53E80", VA = "0xB53E80")]
	public static AKRESULT SetMultiplePositions(GameObject in_GameObjectID, AkChannelEmitterArray in_pPositions, ushort in_NumPositions)
	{
		return default;
	}

	[Token(Token = "0x6003DD5")]
	[Address(RVA = "0xB53FE4", Offset = "0xB53FE4", VA = "0xB53FE4")]
	public static AKRESULT SetScalingFactor(GameObject in_GameObjectID, float in_fAttenuationScalingFactor)
	{
		return default;
	}

	[Token(Token = "0x6003DD6")]
	[Address(RVA = "0xB54130", Offset = "0xB54130", VA = "0xB54130")]
	public static AKRESULT ClearBanks()
	{
		return default;
	}

	[Token(Token = "0x6003DD7")]
	[Address(RVA = "0xB54214", Offset = "0xB54214", VA = "0xB54214")]
	public static AKRESULT SetBankLoadIOSettings(float in_fThroughput, sbyte in_priority)
	{
		return default;
	}

	[Token(Token = "0x6003DD8")]
	[Address(RVA = "0xB54330", Offset = "0xB54330", VA = "0xB54330")]
	public static AKRESULT LoadBank(string in_pszString, int in_memPoolId, out uint out_bankID)
	{
		return default;
	}

	[Token(Token = "0x6003DD9")]
	[Address(RVA = "0xB54480", Offset = "0xB54480", VA = "0xB54480")]
	public static AKRESULT LoadBank(uint in_bankID, int in_memPoolId)
	{
		return default;
	}

	[Token(Token = "0x6003DDA")]
	[Address(RVA = "0xB5459C", Offset = "0xB5459C", VA = "0xB5459C")]
	public static AKRESULT LoadBank(IntPtr in_pInMemoryBankPtr, uint in_uInMemoryBankSize, out uint out_bankID)
	{
		return default;
	}

	[Token(Token = "0x6003DDB")]
	[Address(RVA = "0xB546D4", Offset = "0xB546D4", VA = "0xB546D4")]
	public static AKRESULT LoadBank(IntPtr in_pInMemoryBankPtr, uint in_uInMemoryBankSize, int in_uPoolForBankMedia, out uint out_bankID)
	{
		return default;
	}

	[Token(Token = "0x6003DDC")]
	[Address(RVA = "0xB5482C", Offset = "0xB5482C", VA = "0xB5482C")]
	public static AKRESULT LoadBank(string in_pszString, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie, int in_memPoolId, out uint out_bankID)
	{
		return default;
	}

	[Token(Token = "0x6003DDD")]
	[Address(RVA = "0xB549FC", Offset = "0xB549FC", VA = "0xB549FC")]
	public static AKRESULT LoadBank(uint in_bankID, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie, int in_memPoolId)
	{
		return default;
	}

	[Token(Token = "0x6003DDE")]
	[Address(RVA = "0xB54B98", Offset = "0xB54B98", VA = "0xB54B98")]
	public static AKRESULT LoadBank(IntPtr in_pInMemoryBankPtr, uint in_uInMemoryBankSize, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie, out uint out_bankID)
	{
		return default;
	}

	[Token(Token = "0x6003DDF")]
	[Address(RVA = "0xB54D50", Offset = "0xB54D50", VA = "0xB54D50")]
	public static AKRESULT LoadBank(IntPtr in_pInMemoryBankPtr, uint in_uInMemoryBankSize, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie, int in_uPoolForBankMedia, out uint out_bankID)
	{
		return default;
	}

	[Token(Token = "0x6003DE0")]
	[Address(RVA = "0xB54F28", Offset = "0xB54F28", VA = "0xB54F28")]
	public static AKRESULT UnloadBank(string in_pszString, IntPtr in_pInMemoryBankPtr, out int out_pMemPoolId)
	{
		return default;
	}

	[Token(Token = "0x6003DE1")]
	[Address(RVA = "0xB55078", Offset = "0xB55078", VA = "0xB55078")]
	public static AKRESULT UnloadBank(string in_pszString, IntPtr in_pInMemoryBankPtr)
	{
		return default;
	}

	[Token(Token = "0x6003DE2")]
	[Address(RVA = "0xB551AC", Offset = "0xB551AC", VA = "0xB551AC")]
	public static AKRESULT UnloadBank(uint in_bankID, IntPtr in_pInMemoryBankPtr, out int out_pMemPoolId)
	{
		return default;
	}

	[Token(Token = "0x6003DE3")]
	[Address(RVA = "0xB552E4", Offset = "0xB552E4", VA = "0xB552E4")]
	public static AKRESULT UnloadBank(uint in_bankID, IntPtr in_pInMemoryBankPtr)
	{
		return default;
	}

	[Token(Token = "0x6003DE4")]
	[Address(RVA = "0xB55400", Offset = "0xB55400", VA = "0xB55400")]
	public static AKRESULT UnloadBank(string in_pszString, IntPtr in_pInMemoryBankPtr, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie)
	{
		return default;
	}

	[Token(Token = "0x6003DE5")]
	[Address(RVA = "0xB555B4", Offset = "0xB555B4", VA = "0xB555B4")]
	public static AKRESULT UnloadBank(uint in_bankID, IntPtr in_pInMemoryBankPtr, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie)
	{
		return default;
	}

	[Token(Token = "0x6003DE6")]
	[Address(RVA = "0xB55750", Offset = "0xB55750", VA = "0xB55750")]
	public static void CancelBankCallbackCookie(object in_pCookie)
	{
	}

	[Token(Token = "0x6003DE7")]
	[Address(RVA = "0xB557BC", Offset = "0xB557BC", VA = "0xB557BC")]
	public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, string in_pszString, AkBankContent in_uFlags)
	{
		return default;
	}

	[Token(Token = "0x6003DE8")]
	[Address(RVA = "0xB55904", Offset = "0xB55904", VA = "0xB55904")]
	public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, string in_pszString)
	{
		return default;
	}

	[Token(Token = "0x6003DE9")]
	[Address(RVA = "0xB55A3C", Offset = "0xB55A3C", VA = "0xB55A3C")]
	public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, uint in_bankID, AkBankContent in_uFlags)
	{
		return default;
	}

	[Token(Token = "0x6003DEA")]
	[Address(RVA = "0xB55B68", Offset = "0xB55B68", VA = "0xB55B68")]
	public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, uint in_bankID)
	{
		return default;
	}

	[Token(Token = "0x6003DEB")]
	[Address(RVA = "0xB55C84", Offset = "0xB55C84", VA = "0xB55C84")]
	public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, string in_pszString, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie, AkBankContent in_uFlags)
	{
		return default;
	}

	[Token(Token = "0x6003DEC")]
	[Address(RVA = "0xB55E4C", Offset = "0xB55E4C", VA = "0xB55E4C")]
	public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, string in_pszString, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie)
	{
		return default;
	}

	[Token(Token = "0x6003DED")]
	[Address(RVA = "0xB56004", Offset = "0xB56004", VA = "0xB56004")]
	public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, uint in_bankID, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie, AkBankContent in_uFlags)
	{
		return default;
	}

	[Token(Token = "0x6003DEE")]
	[Address(RVA = "0xB561B0", Offset = "0xB561B0", VA = "0xB561B0")]
	public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, uint in_bankID, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie)
	{
		return default;
	}

	[Token(Token = "0x6003DEF")]
	[Address(RVA = "0xB5634C", Offset = "0xB5634C", VA = "0xB5634C")]
	public static AKRESULT ClearPreparedEvents()
	{
		return default;
	}

	[Token(Token = "0x6003DF0")]
	[Address(RVA = "0xB56430", Offset = "0xB56430", VA = "0xB56430")]
	public static AKRESULT PrepareEvent(AkPreparationType in_PreparationType, string[] in_ppszString, uint in_uNumEvent)
	{
		return default;
	}

	[Token(Token = "0x6003DF1")]
	[Address(RVA = "0xB56800", Offset = "0xB56800", VA = "0xB56800")]
	public static AKRESULT PrepareEvent(AkPreparationType in_PreparationType, uint[] in_pEventID, uint in_uNumEvent)
	{
		return default;
	}

	[Token(Token = "0x6003DF2")]
	[Address(RVA = "0xB56934", Offset = "0xB56934", VA = "0xB56934")]
	public static AKRESULT PrepareEvent(AkPreparationType in_PreparationType, string[] in_ppszString, uint in_uNumEvent, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie)
	{
		return default;
	}

	[Token(Token = "0x6003DF3")]
	[Address(RVA = "0xB56D7C", Offset = "0xB56D7C", VA = "0xB56D7C")]
	public static AKRESULT PrepareEvent(AkPreparationType in_PreparationType, uint[] in_pEventID, uint in_uNumEvent, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie)
	{
		return default;
	}

	[Token(Token = "0x6003DF4")]
	[Address(RVA = "0xB56F30", Offset = "0xB56F30", VA = "0xB56F30")]
	public static AKRESULT SetMedia(AkSourceSettings in_pSourceSettings, uint in_uNumSourceSettings)
	{
		return default;
	}

	[Token(Token = "0x6003DF5")]
	[Address(RVA = "0xB57064", Offset = "0xB57064", VA = "0xB57064")]
	public static AKRESULT UnsetMedia(AkSourceSettings in_pSourceSettings, uint in_uNumSourceSettings)
	{
		return default;
	}

	[Token(Token = "0x6003DF6")]
	[Address(RVA = "0xB57198", Offset = "0xB57198", VA = "0xB57198")]
	public static AKRESULT PrepareGameSyncs(AkPreparationType in_PreparationType, AkGroupType in_eGameSyncType, string in_pszGroupName, string[] in_ppszGameSyncName, uint in_uNumGameSyncs)
	{
		return default;
	}

	[Token(Token = "0x6003DF7")]
	[Address(RVA = "0xB575AC", Offset = "0xB575AC", VA = "0xB575AC")]
	public static AKRESULT PrepareGameSyncs(AkPreparationType in_PreparationType, AkGroupType in_eGameSyncType, uint in_GroupID, uint[] in_paGameSyncID, uint in_uNumGameSyncs)
	{
		return default;
	}

	[Token(Token = "0x6003DF8")]
	[Address(RVA = "0xB57710", Offset = "0xB57710", VA = "0xB57710")]
	public static AKRESULT PrepareGameSyncs(AkPreparationType in_PreparationType, AkGroupType in_eGameSyncType, string in_pszGroupName, string[] in_ppszGameSyncName, uint in_uNumGameSyncs, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie)
	{
		return default;
	}

	[Token(Token = "0x6003DF9")]
	[Address(RVA = "0xB57B9C", Offset = "0xB57B9C", VA = "0xB57B9C")]
	public static AKRESULT PrepareGameSyncs(AkPreparationType in_PreparationType, AkGroupType in_eGameSyncType, uint in_GroupID, uint[] in_paGameSyncID, uint in_uNumGameSyncs, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie)
	{
		return default;
	}

	[Token(Token = "0x6003DFA")]
	[Address(RVA = "0xB57D80", Offset = "0xB57D80", VA = "0xB57D80")]
	public static AKRESULT AddListener(GameObject in_emitterGameObj, GameObject in_listenerGameObj)
	{
		return default;
	}

	[Token(Token = "0x6003DFB")]
	[Address(RVA = "0xB57EEC", Offset = "0xB57EEC", VA = "0xB57EEC")]
	public static AKRESULT RemoveListener(GameObject in_emitterGameObj, GameObject in_listenerGameObj)
	{
		return default;
	}

	[Token(Token = "0x6003DFC")]
	[Address(RVA = "0xB58058", Offset = "0xB58058", VA = "0xB58058")]
	public static AKRESULT AddDefaultListener(GameObject in_listenerGameObj)
	{
		return default;
	}

	[Token(Token = "0x6003DFD")]
	[Address(RVA = "0xB5818C", Offset = "0xB5818C", VA = "0xB5818C")]
	public static AKRESULT RemoveDefaultListener(GameObject in_listenerGameObj)
	{
		return default;
	}

	[Token(Token = "0x6003DFE")]
	[Address(RVA = "0xB582C0", Offset = "0xB582C0", VA = "0xB582C0")]
	public static AKRESULT ResetListenersToDefault(GameObject in_emitterGameObj)
	{
		return default;
	}

	[Token(Token = "0x6003DFF")]
	[Address(RVA = "0xB583F4", Offset = "0xB583F4", VA = "0xB583F4")]
	public static AKRESULT SetListenerSpatialization(GameObject in_uListenerID, bool in_bSpatialized, AkChannelConfig in_channelConfig, float[] in_pVolumeOffsets)
	{
		return default;
	}

	[Token(Token = "0x6003E00")]
	[Address(RVA = "0xB58598", Offset = "0xB58598", VA = "0xB58598")]
	public static AKRESULT SetListenerSpatialization(GameObject in_uListenerID, bool in_bSpatialized, AkChannelConfig in_channelConfig)
	{
		return default;
	}

	[Token(Token = "0x6003E01")]
	[Address(RVA = "0xB58714", Offset = "0xB58714", VA = "0xB58714")]
	public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value, GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation)
	{
		return default;
	}

	[Token(Token = "0x6003E02")]
	[Address(RVA = "0xB588C8", Offset = "0xB588C8", VA = "0xB588C8")]
	public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value, GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve)
	{
		return default;
	}

	[Token(Token = "0x6003E03")]
	[Address(RVA = "0xB58A6C", Offset = "0xB58A6C", VA = "0xB58A6C")]
	public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value, GameObject in_gameObjectID, int in_uValueChangeDuration)
	{
		return default;
	}

	[Token(Token = "0x6003E04")]
	[Address(RVA = "0xB58BF0", Offset = "0xB58BF0", VA = "0xB58BF0")]
	public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value, GameObject in_gameObjectID)
	{
		return default;
	}

	[Token(Token = "0x6003E05")]
	[Address(RVA = "0xB58D64", Offset = "0xB58D64", VA = "0xB58D64")]
	public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value)
	{
		return default;
	}

	[Token(Token = "0x6003E06")]
	[Address(RVA = "0xB58E80", Offset = "0xB58E80", VA = "0xB58E80")]
	public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value, GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation)
	{
		return default;
	}

	[Token(Token = "0x6003E07")]
	[Address(RVA = "0xB5904C", Offset = "0xB5904C", VA = "0xB5904C")]
	public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value, GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve)
	{
		return default;
	}

	[Token(Token = "0x6003E08")]
	[Address(RVA = "0xB59208", Offset = "0xB59208", VA = "0xB59208")]
	public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value, GameObject in_gameObjectID, int in_uValueChangeDuration)
	{
		return default;
	}

	[Token(Token = "0x6003E09")]
	[Address(RVA = "0xB593A4", Offset = "0xB593A4", VA = "0xB593A4")]
	public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value, GameObject in_gameObjectID)
	{
		return default;
	}

	[Token(Token = "0x6003E0A")]
	[Address(RVA = "0xB59530", Offset = "0xB59530", VA = "0xB59530")]
	public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value)
	{
		return default;
	}

	[Token(Token = "0x6003E0B")]
	[Address(RVA = "0xB59664", Offset = "0xB59664", VA = "0xB59664")]
	public static AKRESULT SetRTPCValueByPlayingID(uint in_rtpcID, float in_value, uint in_playingID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation)
	{
		return default;
	}

	[Token(Token = "0x6003E0C")]
	[Address(RVA = "0xB597E0", Offset = "0xB597E0", VA = "0xB597E0")]
	public static AKRESULT SetRTPCValueByPlayingID(uint in_rtpcID, float in_value, uint in_playingID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve)
	{
		return default;
	}

	[Token(Token = "0x6003E0D")]
	[Address(RVA = "0xB5994C", Offset = "0xB5994C", VA = "0xB5994C")]
	public static AKRESULT SetRTPCValueByPlayingID(uint in_rtpcID, float in_value, uint in_playingID, int in_uValueChangeDuration)
	{
		return default;
	}

	[Token(Token = "0x6003E0E")]
	[Address(RVA = "0xB59A98", Offset = "0xB59A98", VA = "0xB59A98")]
	public static AKRESULT SetRTPCValueByPlayingID(uint in_rtpcID, float in_value, uint in_playingID)
	{
		return default;
	}

	[Token(Token = "0x6003E0F")]
	[Address(RVA = "0xB59BD4", Offset = "0xB59BD4", VA = "0xB59BD4")]
	public static AKRESULT SetRTPCValueByPlayingID(string in_pszRtpcName, float in_value, uint in_playingID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation)
	{
		return default;
	}

	[Token(Token = "0x6003E10")]
	[Address(RVA = "0xB59D68", Offset = "0xB59D68", VA = "0xB59D68")]
	public static AKRESULT SetRTPCValueByPlayingID(string in_pszRtpcName, float in_value, uint in_playingID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve)
	{
		return default;
	}

	[Token(Token = "0x6003E11")]
	[Address(RVA = "0xB59EEC", Offset = "0xB59EEC", VA = "0xB59EEC")]
	public static AKRESULT SetRTPCValueByPlayingID(string in_pszRtpcName, float in_value, uint in_playingID, int in_uValueChangeDuration)
	{
		return default;
	}

	[Token(Token = "0x6003E12")]
	[Address(RVA = "0xB5A050", Offset = "0xB5A050", VA = "0xB5A050")]
	public static AKRESULT SetRTPCValueByPlayingID(string in_pszRtpcName, float in_value, uint in_playingID)
	{
		return default;
	}

	[Token(Token = "0x6003E13")]
	[Address(RVA = "0xB5A1A4", Offset = "0xB5A1A4", VA = "0xB5A1A4")]
	public static AKRESULT ResetRTPCValue(uint in_rtpcID, GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation)
	{
		return default;
	}

	[Token(Token = "0x6003E14")]
	[Address(RVA = "0xB5A338", Offset = "0xB5A338", VA = "0xB5A338")]
	public static AKRESULT ResetRTPCValue(uint in_rtpcID, GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve)
	{
		return default;
	}

	[Token(Token = "0x6003E15")]
	[Address(RVA = "0xB5A4BC", Offset = "0xB5A4BC", VA = "0xB5A4BC")]
	public static AKRESULT ResetRTPCValue(uint in_rtpcID, GameObject in_gameObjectID, int in_uValueChangeDuration)
	{
		return default;
	}

	[Token(Token = "0x6003E16")]
	[Address(RVA = "0xB5A620", Offset = "0xB5A620", VA = "0xB5A620")]
	public static AKRESULT ResetRTPCValue(uint in_rtpcID, GameObject in_gameObjectID)
	{
		return default;
	}

	[Token(Token = "0x6003E17")]
	[Address(RVA = "0xB5A774", Offset = "0xB5A774", VA = "0xB5A774")]
	public static AKRESULT ResetRTPCValue(uint in_rtpcID)
	{
		return default;
	}

	[Token(Token = "0x6003E18")]
	[Address(RVA = "0xB5A870", Offset = "0xB5A870", VA = "0xB5A870")]
	public static AKRESULT ResetRTPCValue(string in_pszRtpcName, GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation)
	{
		return default;
	}

	[Token(Token = "0x6003E19")]
	[Address(RVA = "0xB5AA1C", Offset = "0xB5AA1C", VA = "0xB5AA1C")]
	public static AKRESULT ResetRTPCValue(string in_pszRtpcName, GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve)
	{
		return default;
	}

	[Token(Token = "0x6003E1A")]
	[Address(RVA = "0xB5ABB8", Offset = "0xB5ABB8", VA = "0xB5ABB8")]
	public static AKRESULT ResetRTPCValue(string in_pszRtpcName, GameObject in_gameObjectID, int in_uValueChangeDuration)
	{
		return default;
	}

	[Token(Token = "0x6003E1B")]
	[Address(RVA = "0xB5AD34", Offset = "0xB5AD34", VA = "0xB5AD34")]
	public static AKRESULT ResetRTPCValue(string in_pszRtpcName, GameObject in_gameObjectID)
	{
		return default;
	}

	[Token(Token = "0x6003E1C")]
	[Address(RVA = "0xB5AEA0", Offset = "0xB5AEA0", VA = "0xB5AEA0")]
	public static AKRESULT ResetRTPCValue(string in_pszRtpcName)
	{
		return default;
	}

	[Token(Token = "0x6003E1D")]
	[Address(RVA = "0xB5AFB4", Offset = "0xB5AFB4", VA = "0xB5AFB4")]
	public static AKRESULT SetSwitch(uint in_switchGroup, uint in_switchState, GameObject in_gameObjectID)
	{
		return default;
	}

	[Token(Token = "0x6003E1E")]
	[Address(RVA = "0xB5B118", Offset = "0xB5B118", VA = "0xB5B118")]
	public static AKRESULT SetSwitch(string in_pszSwitchGroup, string in_pszSwitchState, GameObject in_gameObjectID)
	{
		return default;
	}

	[Token(Token = "0x6003E1F")]
	[Address(RVA = "0xB5B2A8", Offset = "0xB5B2A8", VA = "0xB5B2A8")]
	public static AKRESULT PostTrigger(uint in_triggerID, GameObject in_gameObjectID)
	{
		return default;
	}

	[Token(Token = "0x6003E20")]
	[Address(RVA = "0xB5B3FC", Offset = "0xB5B3FC", VA = "0xB5B3FC")]
	public static AKRESULT PostTrigger(string in_pszTrigger, GameObject in_gameObjectID)
	{
		return default;
	}

	[Token(Token = "0x6003E21")]
	[Address(RVA = "0xB5B568", Offset = "0xB5B568", VA = "0xB5B568")]
	public static AKRESULT SetState(uint in_stateGroup, uint in_state)
	{
		return default;
	}

	[Token(Token = "0x6003E22")]
	[Address(RVA = "0xB5B684", Offset = "0xB5B684", VA = "0xB5B684")]
	public static AKRESULT SetState(string in_pszStateGroup, string in_pszState)
	{
		return default;
	}

	[Token(Token = "0x6003E23")]
	[Address(RVA = "0xB5B7D0", Offset = "0xB5B7D0", VA = "0xB5B7D0")]
	public static AKRESULT SetGameObjectAuxSendValues(GameObject in_gameObjectID, AkAuxSendArray in_aAuxSendValues, uint in_uNumSendValues)
	{
		return default;
	}

	[Token(Token = "0x6003E24")]
	[Address(RVA = "0xB5B950", Offset = "0xB5B950", VA = "0xB5B950")]
	public static AKRESULT SetGameObjectOutputBusVolume(GameObject in_emitterObjID, GameObject in_listenerObjID, float in_fControlValue)
	{
		return default;
	}

	[Token(Token = "0x6003E25")]
	[Address(RVA = "0xB5BADC", Offset = "0xB5BADC", VA = "0xB5BADC")]
	public static AKRESULT SetActorMixerEffect(uint in_audioNodeID, uint in_uFXIndex, uint in_shareSetID)
	{
		return default;
	}

	[Token(Token = "0x6003E26")]
	[Address(RVA = "0xB5BC08", Offset = "0xB5BC08", VA = "0xB5BC08")]
	public static AKRESULT SetBusEffect(uint in_audioNodeID, uint in_uFXIndex, uint in_shareSetID)
	{
		return default;
	}

	[Token(Token = "0x6003E27")]
	[Address(RVA = "0xB5BD34", Offset = "0xB5BD34", VA = "0xB5BD34")]
	public static AKRESULT SetBusEffect(string in_pszBusName, uint in_uFXIndex, uint in_shareSetID)
	{
		return default;
	}

	[Token(Token = "0x6003E28")]
	[Address(RVA = "0xB5BE78", Offset = "0xB5BE78", VA = "0xB5BE78")]
	public static AKRESULT SetMixer(uint in_audioNodeID, uint in_shareSetID)
	{
		return default;
	}

	[Token(Token = "0x6003E29")]
	[Address(RVA = "0xB5BF94", Offset = "0xB5BF94", VA = "0xB5BF94")]
	public static AKRESULT SetMixer(string in_pszBusName, uint in_shareSetID)
	{
		return default;
	}

	[Token(Token = "0x6003E2A")]
	[Address(RVA = "0xB5C0C8", Offset = "0xB5C0C8", VA = "0xB5C0C8")]
	public static AKRESULT SetBusConfig(uint in_audioNodeID, AkChannelConfig in_channelConfig)
	{
		return default;
	}

	[Token(Token = "0x6003E2B")]
	[Address(RVA = "0xB5C1FC", Offset = "0xB5C1FC", VA = "0xB5C1FC")]
	public static AKRESULT SetBusConfig(string in_pszBusName, AkChannelConfig in_channelConfig)
	{
		return default;
	}

	[Token(Token = "0x6003E2C")]
	[Address(RVA = "0xB5C348", Offset = "0xB5C348", VA = "0xB5C348")]
	public static AKRESULT SetObjectObstructionAndOcclusion(GameObject in_EmitterID, GameObject in_ListenerID, float in_fObstructionLevel, float in_fOcclusionLevel)
	{
		return default;
	}

	[Token(Token = "0x6003E2D")]
	[Address(RVA = "0xB5C4E4", Offset = "0xB5C4E4", VA = "0xB5C4E4")]
	public static AKRESULT SetMultipleObstructionAndOcclusion(GameObject in_EmitterID, GameObject in_uListenerID, AkObstructionOcclusionValues in_fObstructionOcclusionValues, uint in_uNumOcclusionObstruction)
	{
		return default;
	}

	[Token(Token = "0x6003E2E")]
	[Address(RVA = "0xB5C6B4", Offset = "0xB5C6B4", VA = "0xB5C6B4")]
	public static AKRESULT StartOutputCapture(string in_CaptureFileName)
	{
		return default;
	}

	[Token(Token = "0x6003E2F")]
	[Address(RVA = "0xB5C7C8", Offset = "0xB5C7C8", VA = "0xB5C7C8")]
	public static AKRESULT StopOutputCapture()
	{
		return default;
	}

	[Token(Token = "0x6003E30")]
	[Address(RVA = "0xB5C8AC", Offset = "0xB5C8AC", VA = "0xB5C8AC")]
	public static AKRESULT AddOutputCaptureMarker(string in_MarkerText)
	{
		return default;
	}

	[Token(Token = "0x6003E31")]
	[Address(RVA = "0xB5C9C0", Offset = "0xB5C9C0", VA = "0xB5C9C0")]
	public static AKRESULT StartProfilerCapture(string in_CaptureFileName)
	{
		return default;
	}

	[Token(Token = "0x6003E32")]
	[Address(RVA = "0xB5CAD4", Offset = "0xB5CAD4", VA = "0xB5CAD4")]
	public static AKRESULT StopProfilerCapture()
	{
		return default;
	}

	[Token(Token = "0x6003E33")]
	[Address(RVA = "0xB5CBB8", Offset = "0xB5CBB8", VA = "0xB5CBB8")]
	public static AKRESULT RemoveOutput(ulong in_idOutput)
	{
		return default;
	}

	[Token(Token = "0x6003E34")]
	[Address(RVA = "0xB5CCB4", Offset = "0xB5CCB4", VA = "0xB5CCB4")]
	public static ulong GetOutputID(uint in_idShareset, uint in_idDevice)
	{
		return default;
	}

	[Token(Token = "0x6003E35")]
	[Address(RVA = "0xB5CDD0", Offset = "0xB5CDD0", VA = "0xB5CDD0")]
	public static ulong GetOutputID(string in_szShareSet, uint in_idDevice)
	{
		return default;
	}

	[Token(Token = "0x6003E36")]
	[Address(RVA = "0xB5CF04", Offset = "0xB5CF04", VA = "0xB5CF04")]
	public static AKRESULT SetBusDevice(uint in_idBus, uint in_idNewDevice)
	{
		return default;
	}

	[Token(Token = "0x6003E37")]
	[Address(RVA = "0xB5D020", Offset = "0xB5D020", VA = "0xB5D020")]
	public static AKRESULT SetBusDevice(string in_BusName, string in_DeviceName)
	{
		return default;
	}

	[Token(Token = "0x6003E38")]
	[Address(RVA = "0xB5D16C", Offset = "0xB5D16C", VA = "0xB5D16C")]
	public static AKRESULT SetOutputVolume(ulong in_idOutput, float in_fVolume)
	{
		return default;
	}

	[Token(Token = "0x6003E39")]
	[Address(RVA = "0xB5D288", Offset = "0xB5D288", VA = "0xB5D288")]
	public static AKRESULT Suspend(bool in_bRenderAnyway)
	{
		return default;
	}

	[Token(Token = "0x6003E3A")]
	[Address(RVA = "0xB5D384", Offset = "0xB5D384", VA = "0xB5D384")]
	public static AKRESULT Suspend()
	{
		return default;
	}

	[Token(Token = "0x6003E3B")]
	[Address(RVA = "0xB5D468", Offset = "0xB5D468", VA = "0xB5D468")]
	public static AKRESULT WakeupFromSuspend()
	{
		return default;
	}

	[Token(Token = "0x6003E3C")]
	[Address(RVA = "0xB5D54C", Offset = "0xB5D54C", VA = "0xB5D54C")]
	public static uint GetBufferTick()
	{
		return default;
	}

	[Token(Token = "0x6003E3F")]
	[Address(RVA = "0xB5D7F8", Offset = "0xB5D7F8", VA = "0xB5D7F8")]
	public static AKRESULT GetPlayingSegmentInfo(uint in_PlayingID, AkSegmentInfo out_segmentInfo, bool in_bExtrapolate)
	{
		return default;
	}

	[Token(Token = "0x6003E40")]
	[Address(RVA = "0xB5D958", Offset = "0xB5D958", VA = "0xB5D958")]
	public static AKRESULT GetPlayingSegmentInfo(uint in_PlayingID, AkSegmentInfo out_segmentInfo)
	{
		return default;
	}

	[Token(Token = "0x6003E41")]
	[Address(RVA = "0xB5DAA8", Offset = "0xB5DAA8", VA = "0xB5DAA8")]
	public static AKRESULT PostCode(AkMonitorErrorCode in_eError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, GameObject in_gameObjID, uint in_audioNodeID, bool in_bIsBus)
	{
		return default;
	}

	[Token(Token = "0x6003E42")]
	[Address(RVA = "0xB5DC5C", Offset = "0xB5DC5C", VA = "0xB5DC5C")]
	public static AKRESULT PostCode(AkMonitorErrorCode in_eError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, GameObject in_gameObjID, uint in_audioNodeID)
	{
		return default;
	}

	[Token(Token = "0x6003E43")]
	[Address(RVA = "0xB5DDF0", Offset = "0xB5DDF0", VA = "0xB5DDF0")]
	public static AKRESULT PostCode(AkMonitorErrorCode in_eError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, GameObject in_gameObjID)
	{
		return default;
	}

	[Token(Token = "0x6003E44")]
	[Address(RVA = "0xB5DF74", Offset = "0xB5DF74", VA = "0xB5DF74")]
	public static AKRESULT PostCode(AkMonitorErrorCode in_eError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID)
	{
		return default;
	}

	[Token(Token = "0x6003E45")]
	[Address(RVA = "0xB5E0A0", Offset = "0xB5E0A0", VA = "0xB5E0A0")]
	public static AKRESULT PostCode(AkMonitorErrorCode in_eError, AkMonitorErrorLevel in_eErrorLevel)
	{
		return default;
	}

	[Token(Token = "0x6003E46")]
	[Address(RVA = "0xB5E1BC", Offset = "0xB5E1BC", VA = "0xB5E1BC")]
	public static AKRESULT PostString(string in_pszError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, GameObject in_gameObjID, uint in_audioNodeID, bool in_bIsBus)
	{
		return default;
	}

	[Token(Token = "0x6003E47")]
	[Address(RVA = "0xB5E388", Offset = "0xB5E388", VA = "0xB5E388")]
	public static AKRESULT PostString(string in_pszError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, GameObject in_gameObjID, uint in_audioNodeID)
	{
		return default;
	}

	[Token(Token = "0x6003E48")]
	[Address(RVA = "0xB5E534", Offset = "0xB5E534", VA = "0xB5E534")]
	public static AKRESULT PostString(string in_pszError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, GameObject in_gameObjID)
	{
		return default;
	}

	[Token(Token = "0x6003E49")]
	[Address(RVA = "0xB5E6D0", Offset = "0xB5E6D0", VA = "0xB5E6D0")]
	public static AKRESULT PostString(string in_pszError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID)
	{
		return default;
	}

	[Token(Token = "0x6003E4A")]
	[Address(RVA = "0xB5E814", Offset = "0xB5E814", VA = "0xB5E814")]
	public static AKRESULT PostString(string in_pszError, AkMonitorErrorLevel in_eErrorLevel)
	{
		return default;
	}

	[Token(Token = "0x6003E4B")]
	[Address(RVA = "0xB5E948", Offset = "0xB5E948", VA = "0xB5E948")]
	public static int GetTimeStamp()
	{
		return default;
	}

	[Token(Token = "0x6003E4C")]
	[Address(RVA = "0xB5EA2C", Offset = "0xB5EA2C", VA = "0xB5EA2C")]
	public static uint GetNumNonZeroBits(uint in_uWord)
	{
		return default;
	}

	[Token(Token = "0x6003E4D")]
	[Address(RVA = "0xB5EB28", Offset = "0xB5EB28", VA = "0xB5EB28")]
	public static uint ResolveDialogueEvent(uint in_eventID, uint[] in_aArgumentValues, uint in_uNumArguments, uint in_idSequence)
	{
		return default;
	}

	[Token(Token = "0x6003E4E")]
	[Address(RVA = "0xB5EC7C", Offset = "0xB5EC7C", VA = "0xB5EC7C")]
	public static uint ResolveDialogueEvent(uint in_eventID, uint[] in_aArgumentValues, uint in_uNumArguments)
	{
		return default;
	}

	[Token(Token = "0x6003E4F")]
	[Address(RVA = "0xB5EDB0", Offset = "0xB5EDB0", VA = "0xB5EDB0")]
	public static AKRESULT GetDialogueEventCustomPropertyValue(uint in_eventID, uint in_uPropID, out int out_iValue)
	{
		return default;
	}

	[Token(Token = "0x6003E50")]
	[Address(RVA = "0xB5EEE8", Offset = "0xB5EEE8", VA = "0xB5EEE8")]
	public static AKRESULT GetDialogueEventCustomPropertyValue(uint in_eventID, uint in_uPropID, out float out_fValue)
	{
		return default;
	}

	[Token(Token = "0x6003E51")]
	[Address(RVA = "0xB5F020", Offset = "0xB5F020", VA = "0xB5F020")]
	public static AKRESULT GetPosition(GameObject in_GameObjectID, AkTransform out_rPosition)
	{
		return default;
	}

	[Token(Token = "0x6003E52")]
	[Address(RVA = "0xB5F180", Offset = "0xB5F180", VA = "0xB5F180")]
	public static AKRESULT GetListenerPosition(GameObject in_uIndex, AkTransform out_rPosition)
	{
		return default;
	}

	[Token(Token = "0x6003E53")]
	[Address(RVA = "0xB5F2EC", Offset = "0xB5F2EC", VA = "0xB5F2EC")]
	public static AKRESULT GetRTPCValue(uint in_rtpcID, GameObject in_gameObjectID, uint in_playingID, out float out_rValue, ref int io_rValueType)
	{
		return default;
	}

	[Token(Token = "0x6003E54")]
	[Address(RVA = "0xB5F48C", Offset = "0xB5F48C", VA = "0xB5F48C")]
	public static AKRESULT GetRTPCValue(string in_pszRtpcName, GameObject in_gameObjectID, uint in_playingID, out float out_rValue, ref int io_rValueType)
	{
		return default;
	}

	[Token(Token = "0x6003E55")]
	[Address(RVA = "0xB5F644", Offset = "0xB5F644", VA = "0xB5F644")]
	public static AKRESULT GetSwitch(uint in_switchGroup, GameObject in_gameObjectID, out uint out_rSwitchState)
	{
		return default;
	}

	[Token(Token = "0x6003E56")]
	[Address(RVA = "0xB5F7B4", Offset = "0xB5F7B4", VA = "0xB5F7B4")]
	public static AKRESULT GetSwitch(string in_pstrSwitchGroupName, GameObject in_GameObj, out uint out_rSwitchState)
	{
		return default;
	}

	[Token(Token = "0x6003E57")]
	[Address(RVA = "0xB5F930", Offset = "0xB5F930", VA = "0xB5F930")]
	public static AKRESULT GetState(uint in_stateGroup, out uint out_rState)
	{
		return default;
	}

	[Token(Token = "0x6003E58")]
	[Address(RVA = "0xB5FA58", Offset = "0xB5FA58", VA = "0xB5FA58")]
	public static AKRESULT GetState(string in_pstrStateGroupName, out uint out_rState)
	{
		return default;
	}

	[Token(Token = "0x6003E59")]
	[Address(RVA = "0xB5FB98", Offset = "0xB5FB98", VA = "0xB5FB98")]
	public static AKRESULT GetGameObjectAuxSendValues(GameObject in_gameObjectID, AkAuxSendArray out_paAuxSendValues, ref uint io_ruNumSendValues)
	{
		return default;
	}

	[Token(Token = "0x6003E5A")]
	[Address(RVA = "0xB5FD18", Offset = "0xB5FD18", VA = "0xB5FD18")]
	public static AKRESULT GetGameObjectDryLevelValue(GameObject in_EmitterID, GameObject in_ListenerID, out float out_rfControlValue)
	{
		return default;
	}

	[Token(Token = "0x6003E5B")]
	[Address(RVA = "0xB5FEA0", Offset = "0xB5FEA0", VA = "0xB5FEA0")]
	public static AKRESULT GetObjectObstructionAndOcclusion(GameObject in_EmitterID, GameObject in_ListenerID, out float out_rfObstructionLevel, out float out_rfOcclusionLevel)
	{
		return default;
	}

	[Token(Token = "0x6003E5C")]
	[Address(RVA = "0xB60050", Offset = "0xB60050", VA = "0xB60050")]
	public static AKRESULT QueryAudioObjectIDs(uint in_eventID, ref uint io_ruNumItems, AkObjectInfo out_aObjectInfos)
	{
		return default;
	}

	[Token(Token = "0x6003E5D")]
	[Address(RVA = "0xB601B0", Offset = "0xB601B0", VA = "0xB601B0")]
	public static AKRESULT QueryAudioObjectIDs(string in_pszEventName, ref uint io_ruNumItems, AkObjectInfo out_aObjectInfos)
	{
		return default;
	}

	[Token(Token = "0x6003E5E")]
	[Address(RVA = "0xB60328", Offset = "0xB60328", VA = "0xB60328")]
	public static AKRESULT GetPositioningInfo(uint in_ObjectID, AkPositioningInfo out_rPositioningInfo)
	{
		return default;
	}

	[Token(Token = "0x6003E5F")]
	[Address(RVA = "0xB60478", Offset = "0xB60478", VA = "0xB60478")]
	public static bool GetIsGameObjectActive(GameObject in_GameObjId)
	{
		return default;
	}

	[Token(Token = "0x6003E60")]
	[Address(RVA = "0xB605B4", Offset = "0xB605B4", VA = "0xB605B4")]
	public static float GetMaxRadius(GameObject in_GameObjId)
	{
		return default;
	}

	[Token(Token = "0x6003E61")]
	[Address(RVA = "0xB606E8", Offset = "0xB606E8", VA = "0xB606E8")]
	public static uint GetEventIDFromPlayingID(uint in_playingID)
	{
		return default;
	}

	[Token(Token = "0x6003E62")]
	[Address(RVA = "0xB607E4", Offset = "0xB607E4", VA = "0xB607E4")]
	public static ulong GetGameObjectFromPlayingID(uint in_playingID)
	{
		return default;
	}

	[Token(Token = "0x6003E63")]
	[Address(RVA = "0xB608E0", Offset = "0xB608E0", VA = "0xB608E0")]
	public static AKRESULT GetPlayingIDsFromGameObject(GameObject in_GameObjId, ref uint io_ruNumIDs, uint[] out_aPlayingIDs)
	{
		return default;
	}

	[Token(Token = "0x6003E64")]
	[Address(RVA = "0xB60AC8", Offset = "0xB60AC8", VA = "0xB60AC8")]
	public static AKRESULT GetCustomPropertyValue(uint in_ObjectID, uint in_uPropID, out int out_iValue)
	{
		return default;
	}

	[Token(Token = "0x6003E65")]
	[Address(RVA = "0xB60C00", Offset = "0xB60C00", VA = "0xB60C00")]
	public static AKRESULT GetCustomPropertyValue(uint in_ObjectID, uint in_uPropID, out float out_fValue)
	{
		return default;
	}

	[Token(Token = "0x6003E66")]
	[Address(RVA = "0xB60D38", Offset = "0xB60D38", VA = "0xB60D38")]
	public static void AK_SPEAKER_SETUP_FIX_LEFT_TO_CENTER(ref uint io_uChannelMask)
	{
	}

	[Token(Token = "0x6003E67")]
	[Address(RVA = "0xB60E34", Offset = "0xB60E34", VA = "0xB60E34")]
	public static void AK_SPEAKER_SETUP_FIX_REAR_TO_SIDE(ref uint io_uChannelMask)
	{
	}

	[Token(Token = "0x6003E68")]
	[Address(RVA = "0xB60F30", Offset = "0xB60F30", VA = "0xB60F30")]
	public static void AK_SPEAKER_SETUP_CONVERT_TO_SUPPORTED(ref uint io_uChannelMask)
	{
	}

	[Token(Token = "0x6003E69")]
	[Address(RVA = "0xB6102C", Offset = "0xB6102C", VA = "0xB6102C")]
	public static byte ChannelMaskToNumChannels(uint in_uChannelMask)
	{
		return default;
	}

	[Token(Token = "0x6003E6A")]
	[Address(RVA = "0xB61128", Offset = "0xB61128", VA = "0xB61128")]
	public static uint ChannelMaskFromNumChannels(uint in_uNumChannels)
	{
		return default;
	}

	[Token(Token = "0x6003E6B")]
	[Address(RVA = "0xB61224", Offset = "0xB61224", VA = "0xB61224")]
	public static byte ChannelBitToIndex(uint in_uChannelBit, uint in_uChannelMask)
	{
		return default;
	}

	[Token(Token = "0x6003E6C")]
	[Address(RVA = "0xB61340", Offset = "0xB61340", VA = "0xB61340")]
	public static bool HasSurroundChannels(uint in_uChannelMask)
	{
		return default;
	}

	[Token(Token = "0x6003E6D")]
	[Address(RVA = "0xB61444", Offset = "0xB61444", VA = "0xB61444")]
	public static bool HasStrictlyOnePairOfSurroundChannels(uint in_uChannelMask)
	{
		return default;
	}

	[Token(Token = "0x6003E6E")]
	[Address(RVA = "0xB61548", Offset = "0xB61548", VA = "0xB61548")]
	public static bool HasSideAndRearChannels(uint in_uChannelMask)
	{
		return default;
	}

	[Token(Token = "0x6003E6F")]
	[Address(RVA = "0xB6164C", Offset = "0xB6164C", VA = "0xB6164C")]
	public static bool HasHeightChannels(uint in_uChannelMask)
	{
		return default;
	}

	[Token(Token = "0x6003E70")]
	[Address(RVA = "0xB61750", Offset = "0xB61750", VA = "0xB61750")]
	public static uint BackToSideChannels(uint in_uChannelMask)
	{
		return default;
	}

	[Token(Token = "0x6003E71")]
	[Address(RVA = "0xB6184C", Offset = "0xB6184C", VA = "0xB6184C")]
	public static uint StdChannelIndexToDisplayIndex(AkChannelOrdering in_eOrdering, uint in_uChannelMask, uint in_uChannelIdx)
	{
		return default;
	}

	[Token(Token = "0x6003E75")]
	[Address(RVA = "0xB61C3C", Offset = "0xB61C3C", VA = "0xB61C3C")]
	public static int GetPoolID()
	{
		return default;
	}

	[Token(Token = "0x6003E76")]
	[Address(RVA = "0xB61D20", Offset = "0xB61D20", VA = "0xB61D20")]
	public static AKRESULT RegisterEmitter(GameObject in_gameObjectID, AkEmitterSettings in_settings)
	{
		return default;
	}

	[Token(Token = "0x6003E77")]
	[Address(RVA = "0xB61E8C", Offset = "0xB61E8C", VA = "0xB61E8C")]
	public static AKRESULT UnregisterEmitter(GameObject in_gameObjectID)
	{
		return default;
	}

	[Token(Token = "0x6003E78")]
	[Address(RVA = "0xB61FC0", Offset = "0xB61FC0", VA = "0xB61FC0")]
	public static AKRESULT SetEmitterAuxSendValues(GameObject in_gameObjectID, AkAuxSendArray in_pAuxSends, uint in_uNumAux)
	{
		return default;
	}

	[Token(Token = "0x6003E79")]
	[Address(RVA = "0xB62140", Offset = "0xB62140", VA = "0xB62140")]
	public static AKRESULT SetImageSource(uint in_srcID, AkImageSourceSettings in_info, uint in_AuxBusID, ulong in_roomID, GameObject in_gameObjectID)
	{
		return default;
	}

	[Token(Token = "0x6003E7A")]
	[Address(RVA = "0xB622EC", Offset = "0xB622EC", VA = "0xB622EC")]
	public static AKRESULT SetImageSource(uint in_srcID, AkImageSourceSettings in_info, uint in_AuxBusID, ulong in_roomID)
	{
		return default;
	}

	[Token(Token = "0x6003E7B")]
	[Address(RVA = "0xB62450", Offset = "0xB62450", VA = "0xB62450")]
	public static AKRESULT RemoveImageSource(uint in_srcID, uint in_AuxBusID, GameObject in_gameObjectID)
	{
		return default;
	}

	[Token(Token = "0x6003E7C")]
	[Address(RVA = "0xB625B4", Offset = "0xB625B4", VA = "0xB625B4")]
	public static AKRESULT RemoveImageSource(uint in_srcID, uint in_AuxBusID)
	{
		return default;
	}

	[Token(Token = "0x6003E7D")]
	[Address(RVA = "0xB626D0", Offset = "0xB626D0", VA = "0xB626D0")]
	public static AKRESULT SetGeometry(ulong in_GeomSetID, AkTriangleArray in_pTriangles, uint in_uNumTriangles)
	{
		return default;
	}

	[Token(Token = "0x6003E7E")]
	[Address(RVA = "0xB62818", Offset = "0xB62818", VA = "0xB62818")]
	public static AKRESULT RemoveGeometry(ulong in_SetID)
	{
		return default;
	}

	[Token(Token = "0x6003E7F")]
	[Address(RVA = "0xB44D6C", Offset = "0xB44D6C", VA = "0xB44D6C")]
	public static AKRESULT RemoveRoom(ulong in_RoomID)
	{
		return default;
	}

	[Token(Token = "0x6003E80")]
	[Address(RVA = "0xB629AC", Offset = "0xB629AC", VA = "0xB629AC")]
	public static AKRESULT RemovePortal(ulong in_PortalID)
	{
		return default;
	}

	[Token(Token = "0x6003E81")]
	[Address(RVA = "0xB62AA8", Offset = "0xB62AA8", VA = "0xB62AA8")]
	public static AKRESULT SetGameObjectInRoom(GameObject in_gameObjectID, ulong in_CurrentRoomID)
	{
		return default;
	}

	[Token(Token = "0x6003E82")]
	[Address(RVA = "0xB62BFC", Offset = "0xB62BFC", VA = "0xB62BFC")]
	public static AKRESULT SetEmitterObstruction(GameObject in_gameObjectID, float in_fObstruction)
	{
		return default;
	}

	[Token(Token = "0x6003E83")]
	[Address(RVA = "0xB4807C", Offset = "0xB4807C", VA = "0xB4807C")]
	public static AKRESULT SetPortalObstruction(ulong in_PortalID, float in_fObstruction)
	{
		return default;
	}

	[Token(Token = "0x6003E84")]
	[Address(RVA = "0xB62DF8", Offset = "0xB62DF8", VA = "0xB62DF8")]
	public static AKRESULT GetFastPathSettings(AkInitSettings in_settings, AkPlatformInitSettings in_pfSettings)
	{
		return default;
	}

	[Token(Token = "0x6003E85")]
	[Address(RVA = "0xB62F5C", Offset = "0xB62F5C", VA = "0xB62F5C")]
	public static void SetErrorLogger(AkLogger.ErrorLoggerInteropDelegate logger)
	{
	}

	[Token(Token = "0x6003E86")]
	[Address(RVA = "0xB6305C", Offset = "0xB6305C", VA = "0xB6305C")]
	public static void SetErrorLogger()
	{
	}

	[Token(Token = "0x6003E87")]
	[Address(RVA = "0xB63140", Offset = "0xB63140", VA = "0xB63140")]
	public static void SetAudioInputCallbacks(AkAudioInputManager.AudioSamplesInteropDelegate getAudioSamples, AkAudioInputManager.AudioFormatInteropDelegate getAudioFormat)
	{
	}

	[Token(Token = "0x6003E88")]
	[Address(RVA = "0xB63270", Offset = "0xB63270", VA = "0xB63270")]
	public static AKRESULT Init(AkMemSettings in_pMemSettings, AkStreamMgrSettings in_pStmSettings, AkDeviceSettings in_pDefaultDeviceSettings, AkInitSettings in_pSettings, AkPlatformInitSettings in_pPlatformSettings, AkMusicSettings in_pMusicSettings, AkSpatialAudioInitSettings in_pSpatialAudioSettings, uint in_preparePoolSizeByte)
	{
		return default;
	}

	[Token(Token = "0x6003E89")]
	[Address(RVA = "0xB634E0", Offset = "0xB634E0", VA = "0xB634E0")]
	public static void Term()
	{
	}

	[Token(Token = "0x6003E8A")]
	[Address(RVA = "0xB635C4", Offset = "0xB635C4", VA = "0xB635C4")]
	public static AKRESULT RegisterGameObjInternal(GameObject in_GameObj)
	{
		return default;
	}

	[Token(Token = "0x6003E8B")]
	[Address(RVA = "0xB636F0", Offset = "0xB636F0", VA = "0xB636F0")]
	public static AKRESULT UnregisterGameObjInternal(GameObject in_GameObj)
	{
		return default;
	}

	[Token(Token = "0x6003E8C")]
	[Address(RVA = "0xB6381C", Offset = "0xB6381C", VA = "0xB6381C")]
	public static AKRESULT RegisterGameObjInternal_WithName(GameObject in_GameObj, string in_pszObjName)
	{
		return default;
	}

	[Token(Token = "0x6003E8D")]
	[Address(RVA = "0xB63984", Offset = "0xB63984", VA = "0xB63984")]
	public static AKRESULT SetBasePath(string in_pszBasePath)
	{
		return default;
	}

	[Token(Token = "0x6003E8E")]
	[Address(RVA = "0xB63A98", Offset = "0xB63A98", VA = "0xB63A98")]
	public static AKRESULT SetCurrentLanguage(string in_pszAudioSrcPath)
	{
		return default;
	}

	[Token(Token = "0x6003E8F")]
	[Address(RVA = "0xB63BAC", Offset = "0xB63BAC", VA = "0xB63BAC")]
	public static AKRESULT LoadFilePackage(string in_pszFilePackageName, out uint out_uPackageID, int in_memPoolID)
	{
		return default;
	}

	[Token(Token = "0x6003E90")]
	[Address(RVA = "0xB63CFC", Offset = "0xB63CFC", VA = "0xB63CFC")]
	public static AKRESULT AddBasePath(string in_pszBasePath)
	{
		return default;
	}

	[Token(Token = "0x6003E91")]
	[Address(RVA = "0xB63E10", Offset = "0xB63E10", VA = "0xB63E10")]
	public static AKRESULT SetGameName(string in_GameName)
	{
		return default;
	}

	[Token(Token = "0x6003E92")]
	[Address(RVA = "0xB63F24", Offset = "0xB63F24", VA = "0xB63F24")]
	public static AKRESULT SetDecodedBankPath(string in_DecodedPath)
	{
		return default;
	}

	[Token(Token = "0x6003E93")]
	[Address(RVA = "0xB64038", Offset = "0xB64038", VA = "0xB64038")]
	public static AKRESULT LoadAndDecodeBank(string in_pszString, bool in_bSaveDecodedBank, out uint out_bankID)
	{
		return default;
	}

	[Token(Token = "0x6003E94")]
	[Address(RVA = "0xB64188", Offset = "0xB64188", VA = "0xB64188")]
	public static AKRESULT LoadAndDecodeBankFromMemory(IntPtr in_BankData, uint in_BankDataSize, bool in_bSaveDecodedBank, string in_DecodedBankName, bool in_bIsLanguageSpecific, out uint out_bankID)
	{
		return default;
	}

	[Token(Token = "0x6003E95")]
	[Address(RVA = "0xB6432C", Offset = "0xB6432C", VA = "0xB6432C")]
	public static string GetCurrentLanguage()
	{
		return null;
	}

	[Token(Token = "0x6003E96")]
	[Address(RVA = "0xB64440", Offset = "0xB64440", VA = "0xB64440")]
	public static AKRESULT UnloadFilePackage(uint in_uPackageID)
	{
		return default;
	}

	[Token(Token = "0x6003E97")]
	[Address(RVA = "0xB6453C", Offset = "0xB6453C", VA = "0xB6453C")]
	public static AKRESULT UnloadAllFilePackages()
	{
		return default;
	}

	[Token(Token = "0x6003E98")]
	[Address(RVA = "0xB64620", Offset = "0xB64620", VA = "0xB64620")]
	public static AKRESULT SetObjectPosition(GameObject in_GameObjectID, float PosX, float PosY, float PosZ, float FrontX, float FrontY, float FrontZ, float TopX, float TopY, float TopZ)
	{
		return default;
	}

	[Token(Token = "0x6003E99")]
	[Address(RVA = "0xB64824", Offset = "0xB64824", VA = "0xB64824")]
	public static AKRESULT GetSourceMultiplePlayPositions(uint in_PlayingID, uint[] out_audioNodeID, uint[] out_mediaID, int[] out_msTime, ref uint io_pcPositions, bool in_bExtrapolate)
	{
		return default;
	}

	[Token(Token = "0x6003E9A")]
	[Address(RVA = "0xB64AD8", Offset = "0xB64AD8", VA = "0xB64AD8")]
	public static AKRESULT SetListeners(GameObject in_emitterGameObj, ulong[] in_pListenerGameObjs, uint in_uNumListeners)
	{
		return default;
	}

	[Token(Token = "0x6003E9B")]
	[Address(RVA = "0xB64C44", Offset = "0xB64C44", VA = "0xB64C44")]
	public static AKRESULT SetDefaultListeners(ulong[] in_pListenerObjs, uint in_uNumListeners)
	{
		return default;
	}

	[Token(Token = "0x6003E9C")]
	[Address(RVA = "0xB64D68", Offset = "0xB64D68", VA = "0xB64D68")]
	public static AKRESULT AddOutput(AkOutputSettings in_Settings, out ulong out_pDeviceID, ulong[] in_pListenerIDs, uint in_uNumListeners)
	{
		return default;
	}

	[Token(Token = "0x6003E9D")]
	[Address(RVA = "0xB64EFC", Offset = "0xB64EFC", VA = "0xB64EFC")]
	public static void GetDefaultStreamSettings(AkStreamMgrSettings out_settings)
	{
	}

	[Token(Token = "0x6003E9E")]
	[Address(RVA = "0xB65010", Offset = "0xB65010", VA = "0xB65010")]
	public static void GetDefaultDeviceSettings(AkDeviceSettings out_settings)
	{
	}

	[Token(Token = "0x6003E9F")]
	[Address(RVA = "0xB65124", Offset = "0xB65124", VA = "0xB65124")]
	public static void GetDefaultMusicSettings(AkMusicSettings out_settings)
	{
	}

	[Token(Token = "0x6003EA0")]
	[Address(RVA = "0xB65254", Offset = "0xB65254", VA = "0xB65254")]
	public static void GetDefaultInitSettings(AkInitSettings out_settings)
	{
	}

	[Token(Token = "0x6003EA1")]
	[Address(RVA = "0xB65368", Offset = "0xB65368", VA = "0xB65368")]
	public static void GetDefaultPlatformInitSettings(AkPlatformInitSettings out_settings)
	{
	}

	[Token(Token = "0x6003EA2")]
	[Address(RVA = "0xB65498", Offset = "0xB65498", VA = "0xB65498")]
	public static uint GetMajorMinorVersion()
	{
		return default;
	}

	[Token(Token = "0x6003EA3")]
	[Address(RVA = "0xB6557C", Offset = "0xB6557C", VA = "0xB6557C")]
	public static uint GetSubminorBuildVersion()
	{
		return default;
	}

	[Token(Token = "0x6003EA4")]
	[Address(RVA = "0xB65660", Offset = "0xB65660", VA = "0xB65660")]
	public static AKRESULT QueryIndirectPaths(GameObject in_gameObjectID, AkSoundPropagationPathParams arg1, AkSoundPathInfoArray paths, uint numPaths)
	{
		return default;
	}

	[Token(Token = "0x6003EA5")]
	[Address(RVA = "0xB65814", Offset = "0xB65814", VA = "0xB65814")]
	public static AKRESULT QuerySoundPropagationPaths(GameObject in_gameObjectID, AkSoundPropagationPathParams arg1, AkPropagationPathInfoArray paths, uint numPaths)
	{
		return default;
	}

	[Token(Token = "0x6003EA6")]
	[Address(RVA = "0xB47218", Offset = "0xB47218", VA = "0xB47218")]
	public static AKRESULT SetRoomPortal(ulong in_PortalID, AkTransform Transform, AkVector Extent, bool bEnabled, ulong FrontRoom, ulong BackRoom)
	{
		return default;
	}

	[Token(Token = "0x6003EA7")]
	[Address(RVA = "0xB44C10", Offset = "0xB44C10", VA = "0xB44C10")]
	public static AKRESULT SetRoom(ulong in_RoomID, AkRoomParams in_roomParams, string in_pName)
	{
		return default;
	}

	[Token(Token = "0x6003EA8")]
	[Address(RVA = "0xB65B5C", Offset = "0xB65B5C", VA = "0xB65B5C")]
	public static AKRESULT RegisterSpatialAudioListener(GameObject in_gameObjectID)
	{
		return default;
	}

	[Token(Token = "0x6003EA9")]
	[Address(RVA = "0xB65C90", Offset = "0xB65C90", VA = "0xB65C90")]
	public static AKRESULT UnregisterSpatialAudioListener(GameObject in_gameObjectID)
	{
		return default;
	}

	[Token(Token = "0x6003EAA")]
	[Address(RVA = "0xB365FC", Offset = "0xB365FC", VA = "0xB365FC")]
	public static string StringFromIntPtrString(IntPtr ptr)
	{
		return null;
	}

	[Token(Token = "0x6003EAB")]
	[Address(RVA = "0xB65DC4", Offset = "0xB65DC4", VA = "0xB65DC4")]
	public static string StringFromIntPtrWString(IntPtr ptr)
	{
		return null;
	}

	[Token(Token = "0x6003EAC")]
	[Address(RVA = "0xB344D8", Offset = "0xB344D8", VA = "0xB344D8")]
	public static string StringFromIntPtrOSString(IntPtr ptr)
	{
		return null;
	}

	[Token(Token = "0x6003EAD")]
	[Address(RVA = "0xB65E30", Offset = "0xB65E30", VA = "0xB65E30")]
	private static ulong InternalGameObjectHash(GameObject gameObject)
	{
		return default;
	}

	[Token(Token = "0x6003EAF")]
	[Address(RVA = "0xB33230", Offset = "0xB33230", VA = "0xB33230")]
	public static ulong GetAkGameObjectID(GameObject gameObject)
	{
		return default;
	}

	[Token(Token = "0x6003EB0")]
	[Address(RVA = "0xB66384", Offset = "0xB66384", VA = "0xB66384")]
	public static AKRESULT RegisterGameObj(GameObject gameObject)
	{
		return default;
	}

	[Token(Token = "0x6003EB1")]
	[Address(RVA = "0xB664DC", Offset = "0xB664DC", VA = "0xB664DC")]
	public static AKRESULT RegisterGameObj(GameObject gameObject, string name)
	{
		return default;
	}

	[Token(Token = "0x6003EB2")]
	[Address(RVA = "0xB66598", Offset = "0xB66598", VA = "0xB66598")]
	public static AKRESULT UnregisterGameObj(GameObject gameObject)
	{
		return default;
	}

	[Token(Token = "0x6003EB3")]
	[Address(RVA = "0xB666F0", Offset = "0xB666F0", VA = "0xB666F0")]
	public static AKRESULT SetObjectPosition(GameObject gameObject, Transform transform)
	{
		return default;
	}

	[Token(Token = "0x6003EB4")]
	[Address(RVA = "0xB66918", Offset = "0xB66918", VA = "0xB66918")]
	public static AKRESULT SetObjectPosition(GameObject gameObject, Vector3 position, Vector3 forward, Vector3 up)
	{
		return default;
	}

	[Token(Token = "0x6003EB5")]
	[Address(RVA = "0xB332B0", Offset = "0xB332B0", VA = "0xB332B0")]
	public static void PreGameObjectAPICall(GameObject gameObject, ulong id)
	{
	}

	[Token(Token = "0x6003EB6")]
	[Address(RVA = "0xB66AE0", Offset = "0xB66AE0", VA = "0xB66AE0")]
	private static void AutoRegister(GameObject gameObject, ulong id)
	{
	}

	[Token(Token = "0x6003EB7")]
	[Address(RVA = "0xB66A18", Offset = "0xB66A18", VA = "0xB66A18")]
	private static void PreGameObjectAPICallUserHook(GameObject gameObject, ulong id)
	{
	}

	[Token(Token = "0x6003EB8")]
	[Address(RVA = "0xB66430", Offset = "0xB66430", VA = "0xB66430")]
	private static void PostRegisterGameObjUserHook(AKRESULT result, GameObject gameObject, ulong id)
	{
	}

	[Token(Token = "0x6003EB9")]
	[Address(RVA = "0xB66644", Offset = "0xB66644", VA = "0xB66644")]
	private static void PostUnregisterGameObjUserHook(AKRESULT result, GameObject gameObject, ulong id)
	{
	}

	[Token(Token = "0x6003EBA")]
	[Address(RVA = "0xB66D3C", Offset = "0xB66D3C", VA = "0xB66D3C")]
	private static bool IsInRegisteredList(ulong id)
	{
		return default;
	}

	[Token(Token = "0x6003EBB")]
	[Address(RVA = "0xB66DC4", Offset = "0xB66DC4", VA = "0xB66DC4")]
	public static bool IsGameObjectRegistered(GameObject in_gameObject)
	{
		return default;
	}
}
