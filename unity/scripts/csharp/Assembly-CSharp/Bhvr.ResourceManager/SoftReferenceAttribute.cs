using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Bhvr.ResourceManager;

[Token(Token = "0x2000780")]
public class SoftReferenceAttribute : PropertyAttribute
{
	[Token(Token = "0x400276C")]
	[FieldOffset(Offset = "0x18")]
	public Type ResourceType;

	[Token(Token = "0x400276D")]
	[FieldOffset(Offset = "0x20")]
	public SoftReference.PackageMode? PackageMode;

	[Token(Token = "0x6002AA6")]
	[Address(RVA = "0x195C5A0", Offset = "0x195C5A0", VA = "0x195C5A0")]
	public SoftReferenceAttribute()
	{
	}

	[Token(Token = "0x6002AA7")]
	[Address(RVA = "0x195C628", Offset = "0x195C628", VA = "0x195C628")]
	public SoftReferenceAttribute(Type resourceType)
	{
	}

	[Token(Token = "0x6002AA8")]
	[Address(RVA = "0x195C700", Offset = "0x195C700", VA = "0x195C700")]
	public SoftReferenceAttribute(Type resourceType, SoftReference.PackageMode mode)
	{
	}
}
