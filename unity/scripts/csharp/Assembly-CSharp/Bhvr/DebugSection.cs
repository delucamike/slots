using System.Reflection;
using Il2CppDummyDll;
using UnityEngine;

namespace Bhvr;

[Token(Token = "0x20005CE")]
public class DebugSection : MonoBehaviour
{
	[Token(Token = "0x4002193")]
	[FieldOffset(Offset = "0x18")]
	public string SectionName;

	[Token(Token = "0x6002165")]
	[Address(RVA = "0x191F778", Offset = "0x191F778", VA = "0x191F778")]
	public DebugSection()
	{
	}

	[Token(Token = "0x6002166")]
	[Address(RVA = "0x191F780", Offset = "0x191F780", VA = "0x191F780", Slot = "4")]
	public virtual void Initialize()
	{
	}

	[Token(Token = "0x6002167")]
	[Address(RVA = "0x191F784", Offset = "0x191F784", VA = "0x191F784", Slot = "5")]
	public virtual void OnValueChanged(FieldInfo fieldInfo)
	{
	}
}
