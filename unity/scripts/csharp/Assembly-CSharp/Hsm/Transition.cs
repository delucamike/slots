using System;
using Il2CppDummyDll;

namespace Hsm;

[Token(Token = "0x200038F")]
public struct Transition
{
	[Token(Token = "0x40015C8")]
	[FieldOffset(Offset = "0x0")]
	public TransitionType TransitionType;

	[Token(Token = "0x40015C9")]
	[FieldOffset(Offset = "0x8")]
	public Type TargetStateType;

	[Token(Token = "0x40015CA")]
	[FieldOffset(Offset = "0x10")]
	public object[] Args;

	[Token(Token = "0x60016AE")]
	[Address(RVA = "0x9C4EEC", Offset = "0x9C4EEC", VA = "0x9C4EEC")]
	public Transition(TransitionType aTransitionType, Type aTargetStateType, object[] aArgs)
	{
	}

	[Token(Token = "0x60016AF")]
	[Address(RVA = "0x9C3AD8", Offset = "0x9C3AD8", VA = "0x9C3AD8")]
	public static Transition None()
	{
		return default;
	}

	[Token(Token = "0x60016B0")]
	[Address(RVA = "0x9C4EF8", Offset = "0x9C4EF8", VA = "0x9C4EF8")]
	public static Transition Inner(Type aTargetStateType, params object[] aArgs)
	{
		return default;
	}

	[Token(Token = "0x60016B1")]
	public static Transition Inner<TargetStateType>(params object[] aArgs) where TargetStateType : State
	{
		return default;
	}

	[Token(Token = "0x60016B2")]
	[Address(RVA = "0x9C4F50", Offset = "0x9C4F50", VA = "0x9C4F50")]
	public static Transition InnerEntry(Type aTargetStateType, params object[] aArgs)
	{
		return default;
	}

	[Token(Token = "0x60016B3")]
	public static Transition InnerEntry<TargetStateType>(params object[] aArgs) where TargetStateType : State
	{
		return default;
	}

	[Token(Token = "0x60016B4")]
	[Address(RVA = "0x9C4FA0", Offset = "0x9C4FA0", VA = "0x9C4FA0")]
	public static Transition Sibling(Type aTargetStateType, params object[] aArgs)
	{
		return default;
	}

	[Token(Token = "0x60016B5")]
	public static Transition Sibling<TargetStateType>(params object[] aArgs) where TargetStateType : State
	{
		return default;
	}

	[Token(Token = "0x60016B6")]
	[Address(RVA = "0x9C4FF0", Offset = "0x9C4FF0", VA = "0x9C4FF0", Slot = "3")]
	public override string ToString()
	{
		return null;
	}
}
