using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20005F2")]
public class ParticleSystemData
{
	[Token(Token = "0x20005F3")]
	public static class ID
	{
		[Token(Token = "0x4002244")]
		public const int COLLISION_BOUNCE = 0;

		[Token(Token = "0x4002245")]
		public const int COLLISION_COLLIDESWITH = 1;

		[Token(Token = "0x4002246")]
		public const int COLLISION_DAMPEN = 2;

		[Token(Token = "0x4002247")]
		public const int COLLISION_ENABLED = 3;

		[Token(Token = "0x4002248")]
		public const int COLLISION_ENABLE_DYNAMIC_COLLIDERS = 4;

		[Token(Token = "0x4002249")]
		public const int COLLISION_ENABLE_INTERIOR_COLLISION = 5;

		[Token(Token = "0x400224A")]
		public const int COLLISION_LIFETIME_LOSS = 6;

		[Token(Token = "0x400224B")]
		public const int COLLISION_MAX_COLLISION_SHAPES = 7;

		[Token(Token = "0x400224C")]
		public const int COLLISION_MAX_KILL_SPEED = 8;

		[Token(Token = "0x400224D")]
		public const int COLLISION_MIN_KILL_SPEED = 9;

		[Token(Token = "0x400224E")]
		public const int COLLISION_MODE = 10;

		[Token(Token = "0x400224F")]
		public const int COLLISION_QUALITY = 11;

		[Token(Token = "0x4002250")]
		public const int COLLISION_RADIUS_SCALE = 12;

		[Token(Token = "0x4002251")]
		public const int COLLISION_SEND_COLLISION_MESSAGES = 13;

		[Token(Token = "0x4002252")]
		public const int COLLISION_TYPE = 14;

		[Token(Token = "0x4002253")]
		public const int COLLISION_VOXEL_SIZE = 15;

		[Token(Token = "0x4002254")]
		public const int COLORBYSPEED_COLOR = 16;

		[Token(Token = "0x4002255")]
		public const int COLORBYSPEED_ENABLED = 17;

		[Token(Token = "0x4002256")]
		public const int COLORBYSPEED_RANGE = 18;

		[Token(Token = "0x4002257")]
		public const int COLOROVERLIFETIME_COLOR = 19;

		[Token(Token = "0x4002258")]
		public const int COLOROVERLIFETIME_ENABLED = 20;

		[Token(Token = "0x4002259")]
		public const int EMISSION_ENABLED = 21;

		[Token(Token = "0x400225A")]
		public const int EMISSION_RATE = 22;

		[Token(Token = "0x400225B")]
		public const int EMISSION_TYPE = 23;

		[Token(Token = "0x400225C")]
		public const int EMISSION_BURSTS = 24;

		[Token(Token = "0x400225D")]
		public const int EXTERNALFORCES_ENABLED = 25;

		[Token(Token = "0x400225E")]
		public const int EXTERNALFORCES_MULTIPLIER = 26;

		[Token(Token = "0x400225F")]
		public const int FORCEOVERLIFETIME_ENABLED = 27;

		[Token(Token = "0x4002260")]
		public const int FORCEOVERLIFETIME_RANDOMIZED = 28;

		[Token(Token = "0x4002261")]
		public const int FORCEOVERLIFETIME_SPACE = 29;

		[Token(Token = "0x4002262")]
		public const int FORCEOVERLIFETIME_X = 30;

		[Token(Token = "0x4002263")]
		public const int FORCEOVERLIFETIME_Y = 31;

		[Token(Token = "0x4002264")]
		public const int FORCEOVERLIFETIME_Z = 32;

		[Token(Token = "0x4002265")]
		public const int INHERITVELOCITY_CURVE = 33;

		[Token(Token = "0x4002266")]
		public const int INHERITVELOCITY_ENABLED = 34;

		[Token(Token = "0x4002267")]
		public const int INHERITVELOCITY_MODE = 35;

		[Token(Token = "0x4002268")]
		public const int LIMITVELOCITYOVERLIFETIME_DAMPEN = 36;

		[Token(Token = "0x4002269")]
		public const int LIMITVELOCITYOVERLIFETIME_ENABLED = 37;

		[Token(Token = "0x400226A")]
		public const int LIMITVELOCITYOVERLIFETIME_LIMIT = 38;

		[Token(Token = "0x400226B")]
		public const int LIMITVELOCITYOVERLIFETIME_LIMIT_X = 39;

		[Token(Token = "0x400226C")]
		public const int LIMITVELOCITYOVERLIFETIME_LIMIT_Y = 40;

		[Token(Token = "0x400226D")]
		public const int LIMITVELOCITYOVERLIFETIME_LIMIT_Z = 41;

		[Token(Token = "0x400226E")]
		public const int LIMITVELOCITYOVERLIFETIME_SEPARATE_AXES = 42;

		[Token(Token = "0x400226F")]
		public const int LIMITVELOCITYOVERLIFETIME_SPACE = 43;

		[Token(Token = "0x4002270")]
		public const int ROTATIONBYSPEED_ENABLED = 44;

		[Token(Token = "0x4002271")]
		public const int ROTATIONBYSPEED_RANGE = 45;

		[Token(Token = "0x4002272")]
		public const int ROTATIONBYSPEED_SEPARATE_AXES = 46;

		[Token(Token = "0x4002273")]
		public const int ROTATIONBYSPEED_X = 47;

		[Token(Token = "0x4002274")]
		public const int ROTATIONBYSPEED_Y = 48;

		[Token(Token = "0x4002275")]
		public const int ROTATIONBYSPEED_Z = 49;

		[Token(Token = "0x4002276")]
		public const int ROTATIONOVERLIFETIME_ENABLED = 50;

		[Token(Token = "0x4002277")]
		public const int ROTATIONOVERLIFETIME_SEPARATE_AXES = 51;

		[Token(Token = "0x4002278")]
		public const int ROTATIONOVERLIFETIME_X = 52;

		[Token(Token = "0x4002279")]
		public const int ROTATIONOVERLIFETIME_Y = 53;

		[Token(Token = "0x400227A")]
		public const int ROTATIONOVERLIFETIME_Z = 54;

		[Token(Token = "0x400227B")]
		public const int SHAPE_ANGLE = 55;

		[Token(Token = "0x400227C")]
		public const int SHAPE_ARC = 56;

		[Token(Token = "0x400227D")]
		public const int SHAPE_BOX = 57;

		[Token(Token = "0x400227E")]
		public const int SHAPE_ENABLED = 58;

		[Token(Token = "0x400227F")]
		public const int SHAPE_LENGTH = 59;

		[Token(Token = "0x4002280")]
		public const int SHAPE_MESH = 60;

		[Token(Token = "0x4002281")]
		public const int SHAPE_MESH_MATERIAL_INDEX = 61;

		[Token(Token = "0x4002282")]
		public const int SHAPE_MESH_RENDERER = 62;

		[Token(Token = "0x4002283")]
		public const int SHAPE_MESH_SHAPE_TYPE = 63;

		[Token(Token = "0x4002284")]
		public const int SHAPE_NORMAL_OFFSET = 64;

		[Token(Token = "0x4002285")]
		public const int SHAPE_RADIUS = 65;

		[Token(Token = "0x4002286")]
		public const int SHAPE_RANDOM_DIRECTION = 66;

		[Token(Token = "0x4002287")]
		public const int SHAPE_SHAPE_TYPE = 67;

		[Token(Token = "0x4002288")]
		public const int SHAPE_SKINNED_MESH_RENDERER = 68;

		[Token(Token = "0x4002289")]
		public const int SHAPE_USE_MESH_COLORS = 69;

		[Token(Token = "0x400228A")]
		public const int SHAPE_USE_MESH_MATERIAL_INDEX = 70;

		[Token(Token = "0x400228B")]
		public const int SIZEBYSPEED_ENABLED = 71;

		[Token(Token = "0x400228C")]
		public const int SIZEBYSPEED_RANGE = 72;

		[Token(Token = "0x400228D")]
		public const int SIZEBYSPEED_SEPARATE_AXES = 73;

		[Token(Token = "0x400228E")]
		public const int SIZEBYSPEED_SIZE = 74;

		[Token(Token = "0x400228F")]
		public const int SIZEBYSPEED_X = 75;

		[Token(Token = "0x4002290")]
		public const int SIZEBYSPEED_Y = 76;

		[Token(Token = "0x4002291")]
		public const int SIZEBYSPEED_Z = 77;

		[Token(Token = "0x4002292")]
		public const int SIZEOVERLIFETIME_ENABLED = 78;

		[Token(Token = "0x4002293")]
		public const int SIZEOVERLIFETIME_SEPARATE_AXES = 79;

		[Token(Token = "0x4002294")]
		public const int SIZEOVERLIFETIME_SIZE = 80;

		[Token(Token = "0x4002295")]
		public const int SIZEOVERLIFETIME_X = 81;

		[Token(Token = "0x4002296")]
		public const int SIZEOVERLIFETIME_Y = 82;

		[Token(Token = "0x4002297")]
		public const int SIZEOVERLIFETIME_Z = 83;

		[Token(Token = "0x4002298")]
		public const int SUBEMITTERS_BIRTH_0 = 84;

		[Token(Token = "0x4002299")]
		public const int SUBEMITTERS_BIRTH_1 = 85;

		[Token(Token = "0x400229A")]
		public const int SUBEMITTERS_COLLISION_0 = 86;

		[Token(Token = "0x400229B")]
		public const int SUBEMITTERS_COLLISION_1 = 87;

		[Token(Token = "0x400229C")]
		public const int SUBEMITTERS_DEATH_0 = 88;

		[Token(Token = "0x400229D")]
		public const int SUBEMITTERS_DEATH_1 = 89;

		[Token(Token = "0x400229E")]
		public const int SUBEMITTERS_ENABLED = 90;

		[Token(Token = "0x400229F")]
		public const int TEXTURESHEETANIMATION_ANIMATION = 91;

		[Token(Token = "0x40022A0")]
		public const int TEXTURESHEETANIMATION_CYCLE_COUNT = 92;

		[Token(Token = "0x40022A1")]
		public const int TEXTURESHEETANIMATION_ENABLED = 93;

		[Token(Token = "0x40022A2")]
		public const int TEXTURESHEETANIMATION_FRAME_OVER_TIME = 94;

		[Token(Token = "0x40022A3")]
		public const int TEXTURESHEETANIMATION_NUM_TILES_X = 95;

		[Token(Token = "0x40022A4")]
		public const int TEXTURESHEETANIMATION_NUM_TILES_Y = 96;

		[Token(Token = "0x40022A5")]
		public const int TEXTURESHEETANIMATION_ROW_INDEX = 97;

		[Token(Token = "0x40022A6")]
		public const int TEXTURESHEETANIMATION_START_FRAME = 98;

		[Token(Token = "0x40022A7")]
		public const int TEXTURESHEETANIMATION_USE_RANDOM_ROW = 99;

		[Token(Token = "0x40022A8")]
		public const int TEXTURESHEETANIMATION_UV_CHANNEL_MASK = 100;

		[Token(Token = "0x40022A9")]
		public const int TRIGGER_ENABLED = 101;

		[Token(Token = "0x40022AA")]
		public const int TRIGGER_ENTER = 102;

		[Token(Token = "0x40022AB")]
		public const int TRIGGER_EXIT = 103;

		[Token(Token = "0x40022AC")]
		public const int TRIGGER_INSIDE = 104;

		[Token(Token = "0x40022AD")]
		public const int TRIGGER_OUTSIDE = 105;

		[Token(Token = "0x40022AE")]
		public const int TRIGGER_RADIUS_SCALE = 106;

		[Token(Token = "0x40022AF")]
		public const int VELOCITYOVERLIFETIME_ENABLED = 107;

		[Token(Token = "0x40022B0")]
		public const int VELOCITYOVERLIFETIME_SPACE = 108;

		[Token(Token = "0x40022B1")]
		public const int VELOCITYOVERLIFETIME_X = 109;

		[Token(Token = "0x40022B2")]
		public const int VELOCITYOVERLIFETIME_Y = 110;

		[Token(Token = "0x40022B3")]
		public const int VELOCITYOVERLIFETIME_Z = 111;

		[Token(Token = "0x40022B4")]
		public const int GLOBAL_GRAVITY_MODIFIER = 114;

		[Token(Token = "0x40022B5")]
		public const int GLOBAL_LOOP = 115;

		[Token(Token = "0x40022B6")]
		public const int GLOBAL_MAX_PARTICLES = 116;

		[Token(Token = "0x40022B7")]
		public const int GLOBAL_PLAYBACK_SPEED = 117;

		[Token(Token = "0x40022B8")]
		public const int GLOBAL_PLAY_ON_AWAKE = 118;

		[Token(Token = "0x40022B9")]
		public const int GLOBAL_RANDOM_SEED = 119;

		[Token(Token = "0x40022BA")]
		public const int GLOBAL_SCALING_MODE = 120;

		[Token(Token = "0x40022BB")]
		public const int GLOBAL_SIMULATION_SPACE = 121;

		[Token(Token = "0x40022BC")]
		public const int GLOBAL_START_COLOR = 122;

		[Token(Token = "0x40022BD")]
		public const int GLOBAL_START_DELAY = 123;

		[Token(Token = "0x40022BE")]
		public const int GLOBAL_START_LIFETIME = 124;

		[Token(Token = "0x40022BF")]
		public const int GLOBAL_START_ROTATION = 125;

		[Token(Token = "0x40022C0")]
		public const int GLOBAL_START_ROTATION_3D = 126;

		[Token(Token = "0x40022C1")]
		public const int GLOBAL_START_SIZE = 127;

		[Token(Token = "0x40022C2")]
		public const int GLOBAL_START_SPEED = 128;

		[Token(Token = "0x40022C3")]
		public const int GLOBAL_TIME = 129;

		[Token(Token = "0x40022C4")]
		public const int GLOBAL_USE_AUTO_RANDOM_SEED = 130;

		[Token(Token = "0x40022C5")]
		public const int LIGHTS_ALPHA_AFFECTS_INTENSITY = 140;

		[Token(Token = "0x40022C6")]
		public const int LIGHTS_ENABLED = 141;

		[Token(Token = "0x40022C7")]
		public const int LIGHTS_INTENSITY = 142;

		[Token(Token = "0x40022C8")]
		public const int LIGHTS_INTENSITY_MULTIPLIER = 143;

		[Token(Token = "0x40022C9")]
		public const int LIGHTS_LIGHT = 144;

		[Token(Token = "0x40022CA")]
		public const int LIGHTS_MAX_LIGHTS = 145;

		[Token(Token = "0x40022CB")]
		public const int LIGHTS_RANGE = 146;

		[Token(Token = "0x40022CC")]
		public const int LIGHTS_RANGE_MULTIPLIER = 147;

		[Token(Token = "0x40022CD")]
		public const int LIGHTS_RATIO = 148;

		[Token(Token = "0x40022CE")]
		public const int LIGHTS_SIZE_AFFECTS_RANGE = 149;

		[Token(Token = "0x40022CF")]
		public const int LIGHTS_USE_PARTICLE_COLOR = 150;

		[Token(Token = "0x40022D0")]
		public const int LIGHTS_USE_RANDOM_DISTRIBUTION = 151;

		[Token(Token = "0x40022D1")]
		public const int MAIN_CUSTOM_SIMULATION_SPACE = 152;

		[Token(Token = "0x40022D2")]
		public const int MAIN_DURATION = 153;

		[Token(Token = "0x40022D3")]
		public const int MAIN_GRAVITY_MODIFIER = 154;

		[Token(Token = "0x40022D4")]
		public const int MAIN_GRAVITY_MODIFIER_MULTIPLIER = 155;

		[Token(Token = "0x40022D5")]
		public const int MAIN_LOOP = 156;

		[Token(Token = "0x40022D6")]
		public const int MAIN_MAX_PARTICLES = 157;

		[Token(Token = "0x40022D7")]
		public const int MAIN_PLAY_ON_AWAKE = 158;

		[Token(Token = "0x40022D8")]
		public const int MAIN_PREWARM = 159;

		[Token(Token = "0x40022D9")]
		public const int MAIN_RANDOMIZE_ROTATION_DIRECTION = 160;

		[Token(Token = "0x40022DA")]
		public const int MAIN_SCALING_MODE = 161;

		[Token(Token = "0x40022DB")]
		public const int MAIN_SIMULATION_SPACE = 162;

		[Token(Token = "0x40022DC")]
		public const int MAIN_SIMULATION_SPEED = 163;

		[Token(Token = "0x40022DD")]
		public const int MAIN_START_COLOR = 164;

		[Token(Token = "0x40022DE")]
		public const int MAIN_START_DELAY = 165;

		[Token(Token = "0x40022DF")]
		public const int MAIN_START_DELAY_MULTIPLIER = 166;

		[Token(Token = "0x40022E0")]
		public const int MAIN_START_LIFETIME = 167;

		[Token(Token = "0x40022E1")]
		public const int MAIN_START_LIFETIME_MULTIPLIER = 168;

		[Token(Token = "0x40022E2")]
		public const int MAIN_START_ROTATION = 169;

		[Token(Token = "0x40022E3")]
		public const int MAIN_START_ROTATION_3D = 170;

		[Token(Token = "0x40022E4")]
		public const int MAIN_START_ROTATION_MULTIPLIER = 171;

		[Token(Token = "0x40022E5")]
		public const int MAIN_START_ROTATION_X = 172;

		[Token(Token = "0x40022E6")]
		public const int MAIN_START_ROTATION_X_MULTIPLIER = 173;

		[Token(Token = "0x40022E7")]
		public const int MAIN_START_ROTATION_Y = 174;

		[Token(Token = "0x40022E8")]
		public const int MAIN_START_ROTATION_Y_MULTIPLIER = 175;

		[Token(Token = "0x40022E9")]
		public const int MAIN_START_ROTATION_Z = 176;

		[Token(Token = "0x40022EA")]
		public const int MAIN_START_ROTATION_Z_MULTIPLIER = 177;

		[Token(Token = "0x40022EB")]
		public const int MAIN_START_SIZE = 178;

		[Token(Token = "0x40022EC")]
		public const int MAIN_START_SIZE_3D = 179;

		[Token(Token = "0x40022ED")]
		public const int MAIN_START_SIZE_MULTIPLIER = 180;

		[Token(Token = "0x40022EE")]
		public const int MAIN_START_SIZE_X = 181;

		[Token(Token = "0x40022EF")]
		public const int MAIN_START_SIZE_X_MULTIPLIER = 182;

		[Token(Token = "0x40022F0")]
		public const int MAIN_START_SIZE_Y = 183;

		[Token(Token = "0x40022F1")]
		public const int MAIN_START_SIZE_Y_MULTIPLIER = 184;

		[Token(Token = "0x40022F2")]
		public const int MAIN_START_SIZE_Z = 185;

		[Token(Token = "0x40022F3")]
		public const int MAIN_START_SIZE_Z_MULTIPLIER = 186;

		[Token(Token = "0x40022F4")]
		public const int MAIN_START_SPEED = 187;

		[Token(Token = "0x40022F5")]
		public const int MAIN_START_SPEED_MULTIPLIER = 188;

		[Token(Token = "0x40022F6")]
		public const int NOISE_DAMPING = 189;

		[Token(Token = "0x40022F7")]
		public const int NOISE_ENABLED = 190;

		[Token(Token = "0x40022F8")]
		public const int NOISE_FREQUENCY = 191;

		[Token(Token = "0x40022F9")]
		public const int NOISE_OCTAVE_COUNT = 192;

		[Token(Token = "0x40022FA")]
		public const int NOISE_OCTAVE_MULTIPLIER = 193;

		[Token(Token = "0x40022FB")]
		public const int NOISE_OCTAVE_SCALE = 194;

		[Token(Token = "0x40022FC")]
		public const int NOISE_QUALITY = 195;

		[Token(Token = "0x40022FD")]
		public const int NOISE_REMAP = 196;

		[Token(Token = "0x40022FE")]
		public const int NOISE_REMAP_ENABLED = 197;

		[Token(Token = "0x40022FF")]
		public const int NOISE_REMAP_MULTIPLIER = 198;

		[Token(Token = "0x4002300")]
		public const int NOISE_REMAP_X = 199;

		[Token(Token = "0x4002301")]
		public const int NOISE_REMAP_X_MULTIPLIER = 200;

		[Token(Token = "0x4002302")]
		public const int NOISE_REMAP_Y = 2001;

		[Token(Token = "0x4002303")]
		public const int NOISE_REMAP_Y_MULTIPLIER = 202;

		[Token(Token = "0x4002304")]
		public const int NOISE_REMAP_Z = 203;

		[Token(Token = "0x4002305")]
		public const int NOISE_REMAP_Z_MULTIPLIER = 204;

		[Token(Token = "0x4002306")]
		public const int NOISE_SCROLL_SPEED = 205;

		[Token(Token = "0x4002307")]
		public const int NOISE_SCROLL_SPEED_MULTIPLIER = 206;

		[Token(Token = "0x4002308")]
		public const int NOISE_SEPARATE_AXES = 207;

		[Token(Token = "0x4002309")]
		public const int NOISE_STRENGTH = 208;

		[Token(Token = "0x400230A")]
		public const int NOISE_STRENGTH_MULTIPLIER = 209;

		[Token(Token = "0x400230B")]
		public const int NOISE_STRENGTH_X = 210;

		[Token(Token = "0x400230C")]
		public const int NOISE_STRENGTH_X_MULTIPLIER = 211;

		[Token(Token = "0x400230D")]
		public const int NOISE_STRENGTH_Y = 211;

		[Token(Token = "0x400230E")]
		public const int NOISE_STRENGTH_Y_MULTIPLIER = 212;

		[Token(Token = "0x400230F")]
		public const int NOISE_STRENGTH_Z = 213;

		[Token(Token = "0x4002310")]
		public const int NOISE_STRENGTH_Z_MULTIPLIER = 214;

		[Token(Token = "0x4002311")]
		public const int TRAIL_COLOR_OVER_LIFETIME = 215;

		[Token(Token = "0x4002312")]
		public const int TRAIL_COLOR_OVER_TRAIL = 216;

		[Token(Token = "0x4002313")]
		public const int TRAIL_DIE_WITH_PARTICLE = 217;

		[Token(Token = "0x4002314")]
		public const int TRAIL_ENABLED = 218;

		[Token(Token = "0x4002315")]
		public const int TRAIL_INHERIT_PARTICLE_COLOR = 219;

		[Token(Token = "0x4002316")]
		public const int TRAIL_LIFETIME = 220;

		[Token(Token = "0x4002317")]
		public const int TRAIL_LIFETIME_MULTIPLIER = 221;

		[Token(Token = "0x4002318")]
		public const int TRAIL_MIN_VERTEX_DISTANCE = 222;

		[Token(Token = "0x4002319")]
		public const int TRAIL_RATIO = 223;

		[Token(Token = "0x400231A")]
		public const int TRAIL_SIZE_AFFECTS_LIFETIME = 224;

		[Token(Token = "0x400231B")]
		public const int TRAIL_SIZE_AFFECTS_WIDTH = 225;

		[Token(Token = "0x400231C")]
		public const int TRAIL_TEXTURE_MODE = 226;

		[Token(Token = "0x400231D")]
		public const int TRAIL_WIDTH_OVER_TRAIL = 227;

		[Token(Token = "0x400231E")]
		public const int TRAIL_WIDTH_OVER_TRAIL_MULTIPLIER = 228;

		[Token(Token = "0x400231F")]
		public const int TRAIL_WORLDSPACE = 229;

		[Token(Token = "0x4002320")]
		public const int COLLISION_BOUNCE_MULTIPLIER = 230;

		[Token(Token = "0x4002321")]
		public const int COLLISION_DAMPEN_MULTIPLIER = 231;

		[Token(Token = "0x4002322")]
		public const int COLLISION_LIFETIME_LOSS_MULTIPLIER = 232;

		[Token(Token = "0x4002323")]
		public const int EMISSION_RATE_OVER_DISTANCE = 234;

		[Token(Token = "0x4002324")]
		public const int EMISSION_RATE_OVER_DISTANCE_MULTIPLIER = 235;

		[Token(Token = "0x4002325")]
		public const int EMISSION_RATE_OVER_TIME = 236;

		[Token(Token = "0x4002326")]
		public const int EMISSION_RATE_OVER_TIME_MULTIPLIER = 237;

		[Token(Token = "0x4002327")]
		public const int FORCEOVERLIFETIME_X_MULTIPLIER = 238;

		[Token(Token = "0x4002328")]
		public const int FORCEOVERLIFETIME_Y_MULTIPLIER = 239;

		[Token(Token = "0x4002329")]
		public const int FORCEOVERLIFETIME_Z_MULTIPLIER = 240;

		[Token(Token = "0x400232A")]
		public const int INHERITVELOCITY_CURVE_MULTIPLIER = 241;

		[Token(Token = "0x400232B")]
		public const int LIMITVELOCITYOVERLIFETIME_LIMIT_MULTIPLIER = 242;

		[Token(Token = "0x400232C")]
		public const int LIMITVELOCITYOVERLIFETIME_LIMIT_X_MULTIPLIER = 243;

		[Token(Token = "0x400232D")]
		public const int LIMITVELOCITYOVERLIFETIME_LIMIT_Y_MULTIPLIER = 244;

		[Token(Token = "0x400232E")]
		public const int LIMITVELOCITYOVERLIFETIME_LIMIT_Z_MULTIPLIER = 245;

		[Token(Token = "0x400232F")]
		public const int ROTATIONBYSPEED_X_MULTIPLIER = 246;

		[Token(Token = "0x4002330")]
		public const int ROTATIONBYSPEED_Y_MULTIPLIER = 247;

		[Token(Token = "0x4002331")]
		public const int ROTATIONBYSPEED_Z_MULTIPLIER = 248;

		[Token(Token = "0x4002332")]
		public const int ROTATIONOVERLIFETIME_X_MULTIPLIER = 249;

		[Token(Token = "0x4002333")]
		public const int ROTATIONOVERLIFETIME_Y_MULTIPLIER = 250;

		[Token(Token = "0x4002334")]
		public const int ROTATIONOVERLIFETIME_Z_MULTIPLIER = 251;

		[Token(Token = "0x4002335")]
		public const int SHAPE_ALIGN_TO_DIRECTION = 252;

		[Token(Token = "0x4002336")]
		public const int SHAPE_MESH_SCALE = 253;

		[Token(Token = "0x4002337")]
		public const int SHAPE_RANDOM_DIRECTION_AMOUNT = 254;

		[Token(Token = "0x4002338")]
		public const int SHAPE_SPHERICAL_DIRECTION_AMOUNT = 255;

		[Token(Token = "0x4002339")]
		public const int SIZEBYSPEED_SIZE_MULTIPLIER = 256;

		[Token(Token = "0x400233A")]
		public const int SIZEBYSPEED_X_MULTIPLIER = 257;

		[Token(Token = "0x400233B")]
		public const int SIZEBYSPEED_Y_MULTIPLIER = 258;

		[Token(Token = "0x400233C")]
		public const int SIZEBYSPEED_Z_MULTIPLIER = 259;

		[Token(Token = "0x400233D")]
		public const int SIZEOVERLIFETIME_SIZE_MULTIPLIER = 260;

		[Token(Token = "0x400233E")]
		public const int SIZEOVERLIFETIME_X_MULTIPLIER = 261;

		[Token(Token = "0x400233F")]
		public const int SIZEOVERLIFETIME_Y_MULTIPLIER = 262;

		[Token(Token = "0x4002340")]
		public const int SIZEOVERLIFETIME_Z_MULTIPLIER = 263;

		[Token(Token = "0x4002341")]
		public const int TEXTURESHEETANIMATION_FLIP_U = 264;

		[Token(Token = "0x4002342")]
		public const int TEXTURESHEETANIMATION_FLIP_V = 265;

		[Token(Token = "0x4002343")]
		public const int TEXTURESHEETANIMATION_FRAME_OVER_TIME_MULTIPLIER = 266;

		[Token(Token = "0x4002344")]
		public const int TEXTURESHEETANIMATION_START_FRAME_MULTIPLIER = 267;

		[Token(Token = "0x4002345")]
		public const int VELOCITYOVERLIFETIME_X_MULTIPLIER = 268;

		[Token(Token = "0x4002346")]
		public const int VELOCITYOVERLIFETIME_Y_MULTIPLIER = 269;

		[Token(Token = "0x4002347")]
		public const int VELOCITYOVERLIFETIME_Z_MULTIPLIER = 270;

		[Token(Token = "0x4002348")]
		public const int COLLISION_PLANES = 271;

		[Token(Token = "0x4002349")]
		public const int SHAPE_RADIUS_THICKNESS = 272;

		[Token(Token = "0x400234A")]
		public const int SHAPE_BOX_THICKNESS = 273;

		[Token(Token = "0x400234B")]
		public const int SHAPE_SCALE = 274;

		[Token(Token = "0x400234C")]
		public const int SHAPE_POSITION = 275;

		[Token(Token = "0x400234D")]
		public const int SHAPE_ROTATION = 276;

		[Token(Token = "0x400234E")]
		public const int DELTA_TIME = 277;

		[Token(Token = "0x400234F")]
		public const int EMITTER_VELOCITY_MODE = 278;

		[Token(Token = "0x4002350")]
		public const int STOP_ACTION = 279;

		[Token(Token = "0x4002351")]
		public const int VELOCITYOVERLIFETIME_DRAG_MULTIPLIER = 280;
	}

	[Serializable]
	[Token(Token = "0x20005F4")]
	public class MinMaxCurve
	{
		[Token(Token = "0x4002352")]
		[FieldOffset(Offset = "0x10")]
		public float constant;

		[Token(Token = "0x4002353")]
		[FieldOffset(Offset = "0x14")]
		public float constantMax;

		[Token(Token = "0x4002354")]
		[FieldOffset(Offset = "0x18")]
		public float constantMin;

		[Token(Token = "0x4002355")]
		[FieldOffset(Offset = "0x20")]
		public AnimationCurve curve;

		[Token(Token = "0x4002356")]
		[FieldOffset(Offset = "0x28")]
		public AnimationCurve curveMax;

		[Token(Token = "0x4002357")]
		[FieldOffset(Offset = "0x30")]
		public AnimationCurve curveMin;

		[Token(Token = "0x4002358")]
		[FieldOffset(Offset = "0x38")]
		public float curveScalar;

		[Token(Token = "0x4002359")]
		[FieldOffset(Offset = "0x3C")]
		public ParticleSystemCurveMode mode;

		[Token(Token = "0x600226E")]
		[Address(RVA = "0x1869428", Offset = "0x1869428", VA = "0x1869428")]
		public MinMaxCurve()
		{
		}

		[Token(Token = "0x600226F")]
		[Address(RVA = "0x1869430", Offset = "0x1869430", VA = "0x1869430")]
		public static implicit operator MinMaxCurve(ParticleSystem.MinMaxCurve minMaxCurve)
		{
			return null;
		}

		[Token(Token = "0x6002270")]
		[Address(RVA = "0x18696BC", Offset = "0x18696BC", VA = "0x18696BC")]
		public static implicit operator ParticleSystem.MinMaxCurve(MinMaxCurve minMaxCurve)
		{
			return default;
		}
	}

	[Serializable]
	[Token(Token = "0x20005F5")]
	public class MinMaxGradient
	{
		[Token(Token = "0x400235A")]
		[FieldOffset(Offset = "0x10")]
		public Color color;

		[Token(Token = "0x400235B")]
		[FieldOffset(Offset = "0x20")]
		public Color colorMax;

		[Token(Token = "0x400235C")]
		[FieldOffset(Offset = "0x30")]
		public Color colorMin;

		[Token(Token = "0x400235D")]
		[FieldOffset(Offset = "0x40")]
		public Gradient gradient;

		[Token(Token = "0x400235E")]
		[FieldOffset(Offset = "0x48")]
		public Gradient gradientMax;

		[Token(Token = "0x400235F")]
		[FieldOffset(Offset = "0x50")]
		public Gradient gradientMin;

		[Token(Token = "0x4002360")]
		[FieldOffset(Offset = "0x58")]
		public ParticleSystemGradientMode mode;

		[Token(Token = "0x6002271")]
		[Address(RVA = "0x18697E0", Offset = "0x18697E0", VA = "0x18697E0")]
		public MinMaxGradient()
		{
		}

		[Token(Token = "0x6002272")]
		[Address(RVA = "0x18697E8", Offset = "0x18697E8", VA = "0x18697E8")]
		public static implicit operator MinMaxGradient(ParticleSystem.MinMaxGradient minMaxGradient)
		{
			return null;
		}

		[Token(Token = "0x6002273")]
		[Address(RVA = "0x1869B28", Offset = "0x1869B28", VA = "0x1869B28")]
		public static implicit operator ParticleSystem.MinMaxGradient(MinMaxGradient minMaxGradient)
		{
			return default;
		}
	}

	[Serializable]
	[Token(Token = "0x20005F6")]
	public class Burst
	{
		[Token(Token = "0x4002361")]
		[FieldOffset(Offset = "0x10")]
		public short maxCount;

		[Token(Token = "0x4002362")]
		[FieldOffset(Offset = "0x12")]
		public short minCount;

		[Token(Token = "0x4002363")]
		[FieldOffset(Offset = "0x14")]
		public float time;

		[Token(Token = "0x6002274")]
		[Address(RVA = "0x1869130", Offset = "0x1869130", VA = "0x1869130")]
		public Burst()
		{
		}

		[Token(Token = "0x6002275")]
		[Address(RVA = "0x1869138", Offset = "0x1869138", VA = "0x1869138")]
		public static implicit operator Burst(ParticleSystem.Burst burst)
		{
			return null;
		}

		[Token(Token = "0x6002276")]
		[Address(RVA = "0x1869220", Offset = "0x1869220", VA = "0x1869220")]
		public static implicit operator ParticleSystem.Burst(Burst burst)
		{
			return default;
		}
	}

	[Serializable]
	[Token(Token = "0x20005F7")]
	public class IntValue : SerializedDictionary.Data<int, int>
	{
		[Serializable]
		[Token(Token = "0x20005F8")]
		public new class Dictionary : Dictionary<IntValue>
		{
			[Token(Token = "0x6002278")]
			[Address(RVA = "0x1864F54", Offset = "0x1864F54", VA = "0x1864F54")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x6002277")]
		[Address(RVA = "0x18693D8", Offset = "0x18693D8", VA = "0x18693D8")]
		public IntValue()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20005F9")]
	public class FloatValue : SerializedDictionary.Data<int, float>
	{
		[Serializable]
		[Token(Token = "0x20005FA")]
		public new class Dictionary : Dictionary<FloatValue>
		{
			[Token(Token = "0x600227A")]
			[Address(RVA = "0x1864FA4", Offset = "0x1864FA4", VA = "0x1864FA4")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x6002279")]
		[Address(RVA = "0x1869388", Offset = "0x1869388", VA = "0x1869388")]
		public FloatValue()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20005FB")]
	public class BoolValue : SerializedDictionary.Data<int, bool>
	{
		[Serializable]
		[Token(Token = "0x20005FC")]
		public new class Dictionary : Dictionary<BoolValue>
		{
			[Token(Token = "0x600227C")]
			[Address(RVA = "0x1864FF4", Offset = "0x1864FF4", VA = "0x1864FF4")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x600227B")]
		[Address(RVA = "0x18690E0", Offset = "0x18690E0", VA = "0x18690E0")]
		public BoolValue()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20005FD")]
	public class Vector2Value : SerializedDictionary.Data<int, Vector2>
	{
		[Serializable]
		[Token(Token = "0x20005FE")]
		public new class Dictionary : Dictionary<Vector2Value>
		{
			[Token(Token = "0x600227E")]
			[Address(RVA = "0x1865044", Offset = "0x1865044", VA = "0x1865044")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x600227D")]
		[Address(RVA = "0x1869D04", Offset = "0x1869D04", VA = "0x1869D04")]
		public Vector2Value()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20005FF")]
	public class Vector3Value : SerializedDictionary.Data<int, Vector3>
	{
		[Serializable]
		[Token(Token = "0x2000600")]
		public new class Dictionary : Dictionary<Vector3Value>
		{
			[Token(Token = "0x6002280")]
			[Address(RVA = "0x1865094", Offset = "0x1865094", VA = "0x1865094")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x600227F")]
		[Address(RVA = "0x1869D54", Offset = "0x1869D54", VA = "0x1869D54")]
		public Vector3Value()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000601")]
	public class ColorValue : SerializedDictionary.Data<int, Color>
	{
		[Serializable]
		[Token(Token = "0x2000602")]
		public new class Dictionary : Dictionary<ColorValue>
		{
			[Token(Token = "0x6002282")]
			[Address(RVA = "0x1869338", Offset = "0x1869338", VA = "0x1869338")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x6002281")]
		[Address(RVA = "0x18692E8", Offset = "0x18692E8", VA = "0x18692E8")]
		public ColorValue()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000603")]
	public class ObjectValue : SerializedDictionary.Data<int, UnityEngine.Object>
	{
		[Serializable]
		[Token(Token = "0x2000604")]
		public new class Dictionary : Dictionary<ObjectValue>
		{
			[Token(Token = "0x6002284")]
			[Address(RVA = "0x18650E4", Offset = "0x18650E4", VA = "0x18650E4")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x6002283")]
		[Address(RVA = "0x1869CB4", Offset = "0x1869CB4", VA = "0x1869CB4")]
		public ObjectValue()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000605")]
	public class ObjectsValue : SerializedDictionary.Data<int, UnityEngine.Object[]>
	{
		[Serializable]
		[Token(Token = "0x2000606")]
		public new class Dictionary : Dictionary<ObjectsValue>
		{
			[Token(Token = "0x6002286")]
			[Address(RVA = "0x1865134", Offset = "0x1865134", VA = "0x1865134")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x6002285")]
		[Address(RVA = "0x1869C64", Offset = "0x1869C64", VA = "0x1869C64")]
		public ObjectsValue()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000607")]
	public class MinMaxCurveValue : SerializedDictionary.Data<int, MinMaxCurve>
	{
		[Serializable]
		[Token(Token = "0x2000608")]
		public new class Dictionary : Dictionary<MinMaxCurveValue>
		{
			[Token(Token = "0x6002288")]
			[Address(RVA = "0x1865184", Offset = "0x1865184", VA = "0x1865184")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x6002287")]
		[Address(RVA = "0x1869790", Offset = "0x1869790", VA = "0x1869790")]
		public MinMaxCurveValue()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000609")]
	public class MinMaxGradientValue : SerializedDictionary.Data<int, MinMaxGradient>
	{
		[Serializable]
		[Token(Token = "0x200060A")]
		public new class Dictionary : Dictionary<MinMaxGradientValue>
		{
			[Token(Token = "0x600228A")]
			[Address(RVA = "0x18651D4", Offset = "0x18651D4", VA = "0x18651D4")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x6002289")]
		[Address(RVA = "0x1869C14", Offset = "0x1869C14", VA = "0x1869C14")]
		public MinMaxGradientValue()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200060B")]
	public class BurstsValue : SerializedDictionary.Data<int, Burst[]>
	{
		[Serializable]
		[Token(Token = "0x200060C")]
		public new class Dictionary : Dictionary<BurstsValue>
		{
			[Token(Token = "0x600228C")]
			[Address(RVA = "0x1865224", Offset = "0x1865224", VA = "0x1865224")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x600228B")]
		[Address(RVA = "0x1869298", Offset = "0x1869298", VA = "0x1869298")]
		public BurstsValue()
		{
		}
	}

	[Token(Token = "0x400223A")]
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	private IntValue.Dictionary _intValues;

	[Token(Token = "0x400223B")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private FloatValue.Dictionary _floatValues;

	[Token(Token = "0x400223C")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private BoolValue.Dictionary _boolValues;

	[Token(Token = "0x400223D")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Vector2Value.Dictionary _vector2Values;

	[Token(Token = "0x400223E")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Vector3Value.Dictionary _vector3Values;

	[Token(Token = "0x400223F")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private ObjectValue.Dictionary _objectValues;

	[Token(Token = "0x4002240")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private ObjectsValue.Dictionary _objectsValues;

	[Token(Token = "0x4002241")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private MinMaxCurveValue.Dictionary _minMaxCurveValues;

	[Token(Token = "0x4002242")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private MinMaxGradientValue.Dictionary _minMaxGradientValues;

	[Token(Token = "0x4002243")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private BurstsValue.Dictionary _burstsValues;

	[Token(Token = "0x6002255")]
	[Address(RVA = "0x1864DF4", Offset = "0x1864DF4", VA = "0x1864DF4")]
	public ParticleSystemData()
	{
	}

	[Token(Token = "0x6002256")]
	[Address(RVA = "0x1865274", Offset = "0x1865274", VA = "0x1865274")]
	public void OverrideParticleSystem(ParticleSystem ps)
	{
	}

	[Token(Token = "0x6002257")]
	[Address(RVA = "0x1868828", Offset = "0x1868828", VA = "0x1868828")]
	public void OverrideParticleSystem_SecondPass(ParticleSystem ps)
	{
	}

	[Token(Token = "0x6002258")]
	[Address(RVA = "0x1865384", Offset = "0x1865384", VA = "0x1865384")]
	private void OverrideGlobal(ParticleSystem ps)
	{
	}

	[Token(Token = "0x6002259")]
	[Address(RVA = "0x1865498", Offset = "0x1865498", VA = "0x1865498")]
	private void OverrideCollisionModule(ParticleSystem ps)
	{
	}

	[Token(Token = "0x600225A")]
	[Address(RVA = "0x1865948", Offset = "0x1865948", VA = "0x1865948")]
	private void OverrideColorBySpeedModule(ParticleSystem ps)
	{
	}

	[Token(Token = "0x600225B")]
	[Address(RVA = "0x1865A3C", Offset = "0x1865A3C", VA = "0x1865A3C")]
	private void OverrideColorOverLifetimeModule(ParticleSystem ps)
	{
	}

	[Token(Token = "0x600225C")]
	[Address(RVA = "0x1865B0C", Offset = "0x1865B0C", VA = "0x1865B0C")]
	private void OverrideEmissionModule(ParticleSystem ps)
	{
	}

	[Token(Token = "0x600225D")]
	[Address(RVA = "0x1865C78", Offset = "0x1865C78", VA = "0x1865C78")]
	private void OverrideExternalForcesModule(ParticleSystem ps)
	{
	}

	[Token(Token = "0x600225E")]
	[Address(RVA = "0x1865D1C", Offset = "0x1865D1C", VA = "0x1865D1C")]
	private void OverrideForceOverLifetimeModule(ParticleSystem ps)
	{
	}

	[Token(Token = "0x600225F")]
	[Address(RVA = "0x1865EE8", Offset = "0x1865EE8", VA = "0x1865EE8")]
	private void OverrideInheritVelocityModule(ParticleSystem ps)
	{
	}

	[Token(Token = "0x6002260")]
	[Address(RVA = "0x1866034", Offset = "0x1866034", VA = "0x1866034")]
	private void OverrideLimitVelocityOverLifetimeModule(ParticleSystem ps)
	{
	}

	[Token(Token = "0x6002261")]
	[Address(RVA = "0x18662A8", Offset = "0x18662A8", VA = "0x18662A8")]
	private void OverrideRotationBySpeedModule(ParticleSystem ps)
	{
	}

	[Token(Token = "0x6002262")]
	[Address(RVA = "0x1866438", Offset = "0x1866438", VA = "0x1866438")]
	private void OverrideRotationOverLifetimeModule(ParticleSystem ps)
	{
	}

	[Token(Token = "0x6002263")]
	[Address(RVA = "0x18665A4", Offset = "0x18665A4", VA = "0x18665A4")]
	private void OverrideShapeModule(ParticleSystem ps)
	{
	}

	[Token(Token = "0x6002264")]
	[Address(RVA = "0x1866A90", Offset = "0x1866A90", VA = "0x1866A90")]
	private void OverrideSizeBySpeedModule(ParticleSystem ps)
	{
	}

	[Token(Token = "0x6002265")]
	[Address(RVA = "0x1866C80", Offset = "0x1866C80", VA = "0x1866C80")]
	private void OverrideSizeOverLifetimeModule(ParticleSystem ps)
	{
	}

	[Token(Token = "0x6002266")]
	[Address(RVA = "0x186882C", Offset = "0x186882C", VA = "0x186882C")]
	private void OverrideSubEmittersModule(ParticleSystem ps)
	{
	}

	[Token(Token = "0x6002267")]
	[Address(RVA = "0x1866E4C", Offset = "0x1866E4C", VA = "0x1866E4C")]
	private void OverrideTextureSheetAnimationModule(ParticleSystem ps)
	{
	}

	[Token(Token = "0x6002268")]
	[Address(RVA = "0x1867158", Offset = "0x1867158", VA = "0x1867158")]
	private void OverrideTriggerModule(ParticleSystem ps)
	{
	}

	[Token(Token = "0x6002269")]
	[Address(RVA = "0x1867300", Offset = "0x1867300", VA = "0x1867300")]
	private void OverrideVelocityOverLifetimeModule(ParticleSystem ps)
	{
	}

	[Token(Token = "0x600226A")]
	[Address(RVA = "0x18674A0", Offset = "0x18674A0", VA = "0x18674A0")]
	private void OverrideMainModule(ParticleSystem ps)
	{
	}

	[Token(Token = "0x600226B")]
	[Address(RVA = "0x1867CAC", Offset = "0x1867CAC", VA = "0x1867CAC")]
	private void OverrideLightsModule(ParticleSystem ps)
	{
	}

	[Token(Token = "0x600226C")]
	[Address(RVA = "0x1867F58", Offset = "0x1867F58", VA = "0x1867F58")]
	private void OverrideNoiseModule(ParticleSystem ps)
	{
	}

	[Token(Token = "0x600226D")]
	[Address(RVA = "0x18684C0", Offset = "0x18684C0", VA = "0x18684C0")]
	private void OverrideTrailModule(ParticleSystem ps)
	{
	}
}
