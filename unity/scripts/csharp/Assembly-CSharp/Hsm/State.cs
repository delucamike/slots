using System.Collections.Generic;
using Il2CppDummyDll;

namespace Hsm;

[Token(Token = "0x2000389")]
public class State
{
	[Token(Token = "0x40015BB")]
	[FieldOffset(Offset = "0x10")]
	internal StateMachine mOwnerStateMachine;

	[Token(Token = "0x40015BC")]
	[FieldOffset(Offset = "0x18")]
	internal List<AttributeResetter> mAttributeResetters;

	[Token(Token = "0x40015BD")]
	[FieldOffset(Offset = "0x20")]
	internal int mStackDepth;

	[Token(Token = "0x17000250")]
	public StateMachine OwnerStateMachine
	{
		[Token(Token = "0x6001698")]
		[Address(RVA = "0x9C3AE8", Offset = "0x9C3AE8", VA = "0x9C3AE8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001692")]
	[Address(RVA = "0x9C3A4C", Offset = "0x9C3A4C", VA = "0x9C3A4C")]
	public State()
	{
	}

	[Token(Token = "0x6001693")]
	[Address(RVA = "0x9C3A54", Offset = "0x9C3A54", VA = "0x9C3A54", Slot = "4")]
	public virtual void OnEnter()
	{
	}

	[Token(Token = "0x6001694")]
	[Address(RVA = "0x9C3AC4", Offset = "0x9C3AC4", VA = "0x9C3AC4", Slot = "5")]
	public virtual void OnEnter(object[] aArgs)
	{
	}

	[Token(Token = "0x6001695")]
	[Address(RVA = "0x9C3AC8", Offset = "0x9C3AC8", VA = "0x9C3AC8", Slot = "6")]
	public virtual void OnExit()
	{
	}

	[Token(Token = "0x6001696")]
	[Address(RVA = "0x9C3ACC", Offset = "0x9C3ACC", VA = "0x9C3ACC", Slot = "7")]
	public virtual Transition EvaluateTransitions()
	{
		return default;
	}

	[Token(Token = "0x6001697")]
	[Address(RVA = "0x9C3AE4", Offset = "0x9C3AE4", VA = "0x9C3AE4", Slot = "8")]
	public virtual void PerformStateActions(float aDeltaTime)
	{
	}

	[Token(Token = "0x6001699")]
	public StateType FindState<StateType>() where StateType : State
	{
		return null;
	}

	[Token(Token = "0x600169A")]
	public StateType GetState<StateType>() where StateType : State
	{
		return null;
	}

	[Token(Token = "0x600169B")]
	public bool IsInState<StateType>() where StateType : State
	{
		return default;
	}

	[Token(Token = "0x600169C")]
	public StateType FindOuterState<StateType>() where StateType : State
	{
		return null;
	}

	[Token(Token = "0x600169D")]
	public StateType GetOuterState<StateType>() where StateType : State
	{
		return null;
	}

	[Token(Token = "0x600169E")]
	public StateType FindInnerState<StateType>() where StateType : State
	{
		return null;
	}

	[Token(Token = "0x600169F")]
	public StateType GetInnerState<StateType>() where StateType : State
	{
		return null;
	}

	[Token(Token = "0x60016A0")]
	[Address(RVA = "0x9C3AF0", Offset = "0x9C3AF0", VA = "0x9C3AF0")]
	public State FindImmediateInnerState()
	{
		return null;
	}

	[Token(Token = "0x60016A1")]
	public void SetAttribute<T>(Attribute<T> aAttribute, T aValue) where T : struct
	{
	}

	[Token(Token = "0x60016A2")]
	[Address(RVA = "0x9C3BC4", Offset = "0x9C3BC4", VA = "0x9C3BC4")]
	internal void ResetAllAttributes()
	{
	}

	[Token(Token = "0x60016A3")]
	private bool IsAttributeInResetterList<T>(Attribute<T> aAttribute)
	{
		return default;
	}
}
