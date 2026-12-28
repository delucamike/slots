using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200054B")]
public static class SpaceConversionUtils
{
	[Token(Token = "0x6001FFF")]
	[Address(RVA = "0xA860B8", Offset = "0xA860B8", VA = "0xA860B8")]
	public static bool IsInsideReelsViewport(Vector3 worldPosition)
	{
		return default;
	}

	[Token(Token = "0x6002000")]
	[Address(RVA = "0xA861FC", Offset = "0xA861FC", VA = "0xA861FC")]
	public static void ConvertFromReelsToMainCameraSpace(Transform objTransform, [Optional] RectTransform referenceRect)
	{
	}

	[Token(Token = "0x6002001")]
	[Address(RVA = "0xA86490", Offset = "0xA86490", VA = "0xA86490")]
	public static void ConvertFromReelsToUICameraSpace(Transform objTransform)
	{
	}

	[Token(Token = "0x6002002")]
	[Address(RVA = "0xA86680", Offset = "0xA86680", VA = "0xA86680")]
	public static void ConvertFromMainCameraToReelsSpace(Transform objTransform, [Optional] RectTransform referenceRect)
	{
	}
}
