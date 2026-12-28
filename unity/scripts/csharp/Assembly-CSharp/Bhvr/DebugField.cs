using System;
using System.Reflection;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace Bhvr;

[Token(Token = "0x20005C2")]
public class DebugField : MonoBehaviour
{
	[Token(Token = "0x4002176")]
	[FieldOffset(Offset = "0x18")]
	public Text Label;

	[Token(Token = "0x4002177")]
	[FieldOffset(Offset = "0x20")]
	protected FieldInfo _fieldInfo;

	[Token(Token = "0x4002178")]
	[FieldOffset(Offset = "0x28")]
	protected object _fieldInstance;

	[Token(Token = "0x400217A")]
	[FieldOffset(Offset = "0x38")]
	protected string _formattedFieldName;

	[Token(Token = "0x170002EC")]
	public FieldInfo FieldInfo
	{
		[Token(Token = "0x600212C")]
		[Address(RVA = "0x191AFF0", Offset = "0x191AFF0", VA = "0x191AFF0")]
		get
		{
			return null;
		}
		[Token(Token = "0x600212D")]
		[Address(RVA = "0x191AFF8", Offset = "0x191AFF8", VA = "0x191AFF8")]
		set
		{
		}
	}

	[Token(Token = "0x170002ED")]
	public object FieldInstance
	{
		[Token(Token = "0x600212E")]
		[Address(RVA = "0x191B008", Offset = "0x191B008", VA = "0x191B008")]
		get
		{
			return null;
		}
		[Token(Token = "0x600212F")]
		[Address(RVA = "0x191B010", Offset = "0x191B010", VA = "0x191B010")]
		set
		{
		}
	}

	[Token(Token = "0x170002EE")]
	[field: Token(Token = "0x4002179")]
	[field: FieldOffset(Offset = "0x30")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8441A0", Offset = "0x8441A0")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8441A0", Offset = "0x8441A0")]
	public Action<FieldInfo> OnChangedCallback
	{
		[Token(Token = "0x6002130")]
		[Address(RVA = "0x191B020", Offset = "0x191B020", VA = "0x191B020")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8441DC", Offset = "0x8441DC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002131")]
		[Address(RVA = "0x191B028", Offset = "0x191B028", VA = "0x191B028")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8441EC", Offset = "0x8441EC")]
		set
		{
		}
	}

	[Token(Token = "0x600212B")]
	[Address(RVA = "0x191AFE8", Offset = "0x191AFE8", VA = "0x191AFE8")]
	public DebugField()
	{
	}

	[Token(Token = "0x6002132")]
	[Address(RVA = "0x191B030", Offset = "0x191B030", VA = "0x191B030", Slot = "4")]
	public virtual void UpdateVisual()
	{
	}

	[Token(Token = "0x6002133")]
	[Address(RVA = "0x191B110", Offset = "0x191B110", VA = "0x191B110")]
	protected string AddSpacesBeforeCaps(string text, bool preserveAcronyms)
	{
		return null;
	}
}
