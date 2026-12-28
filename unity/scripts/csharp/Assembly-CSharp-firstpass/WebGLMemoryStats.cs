using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200008E")]
public class WebGLMemoryStats : MonoBehaviour
{
	[Token(Token = "0x4000209")]
	[FieldOffset(Offset = "0x18")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x818084", Offset = "0x818084")]
	public uint LogIntervalSeconds;

	[Token(Token = "0x600036F")]
	[Address(RVA = "0x19C5784", Offset = "0x19C5784", VA = "0x19C5784")]
	public WebGLMemoryStats()
	{
	}

	[Token(Token = "0x6000370")]
	[Address(RVA = "0x19C5794", Offset = "0x19C5794", VA = "0x19C5794")]
	public static uint GetUsedMemorySize()
	{
		return default;
	}

	[Token(Token = "0x6000371")]
	[Address(RVA = "0x19C57B4", Offset = "0x19C57B4", VA = "0x19C57B4")]
	public static uint GetFreeMemorySize()
	{
		return default;
	}

	[Token(Token = "0x6000372")]
	[Address(RVA = "0x19C57BC", Offset = "0x19C57BC", VA = "0x19C57BC")]
	public static uint GetTotalMemorySize()
	{
		return default;
	}

	[Token(Token = "0x6000373")]
	[Address(RVA = "0x19C579C", Offset = "0x19C579C", VA = "0x19C579C")]
	public static uint GetTotalStackSize()
	{
		return default;
	}

	[Token(Token = "0x6000374")]
	[Address(RVA = "0x19C57A4", Offset = "0x19C57A4", VA = "0x19C57A4")]
	public static uint GetStaticMemorySize()
	{
		return default;
	}

	[Token(Token = "0x6000375")]
	[Address(RVA = "0x19C57AC", Offset = "0x19C57AC", VA = "0x19C57AC")]
	public static uint GetDynamicMemorySize()
	{
		return default;
	}
}
