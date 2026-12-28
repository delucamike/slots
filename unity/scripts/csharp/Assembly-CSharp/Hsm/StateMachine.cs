using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace Hsm;

[Token(Token = "0x2000390")]
public class StateMachine
{
	[Token(Token = "0x2000391")]
	public delegate bool VisitState<StateType>(StateType aState);

	[Token(Token = "0x2000CCD")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x836A20", Offset = "0x836A20")]
	private sealed class _003CCreateReverseIterator_003Ec__Iterator0<T> : IEnumerable, IEnumerable<T>, IEnumerator, IDisposable, IEnumerator<T>
	{
		[Token(Token = "0x4003FF0")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		internal IList<T> aList;

		[Token(Token = "0x4003FF1")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		internal int _003Ccount_003E__0;

		[Token(Token = "0x4003FF2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		internal int _003Ci_003E__1;

		[Token(Token = "0x4003FF3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		internal T _0024current;

		[Token(Token = "0x4003FF4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		internal bool _0024disposing;

		[Token(Token = "0x4003FF5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		internal int _0024PC;

		[Token(Token = "0x17000BFF")]
		private T System_002ECollections_002EGeneric_002EIEnumerator_003CT_003E_002ECurrent
		{
			[Token(Token = "0x6005427")]
			[DebuggerHidden]
			get
			{
				//IL_0002: Expected VT, but got Obj
				return (T)null;
			}
		}

		[Token(Token = "0x17000C00")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005428")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005425")]
		[DebuggerHidden]
		public _003CCreateReverseIterator_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005426")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005429")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600542A")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x600542B")]
		[DebuggerHidden]
		private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
		{
			return null;
		}

		[Token(Token = "0x600542C")]
		[DebuggerHidden]
		private IEnumerator<T> System_002ECollections_002EGeneric_002EIEnumerable_003CT_003E_002EGetEnumerator()
		{
			return null;
		}
	}

	[Token(Token = "0x40015CB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	private List<State> mStateStack;

	[Token(Token = "0x40015CC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	private object mOwner;

	[Token(Token = "0x40015CD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	private object mStateData;

	[Token(Token = "0x40015CE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	private int mDebugLogLevel;

	[Token(Token = "0x40015CF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	private Type mInitialStateType;

	[Token(Token = "0x17000254")]
	public object Owner
	{
		[Token(Token = "0x60016C0")]
		[Address(RVA = "0x9C4310", Offset = "0x9C4310", VA = "0x9C4310")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000255")]
	public object StateData
	{
		[Token(Token = "0x60016C1")]
		[Address(RVA = "0x9C4318", Offset = "0x9C4318", VA = "0x9C4318")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000256")]
	public int DebugLogLevel
	{
		[Token(Token = "0x60016C2")]
		[Address(RVA = "0x9C4320", Offset = "0x9C4320", VA = "0x9C4320")]
		get
		{
			return default;
		}
		[Token(Token = "0x60016C3")]
		[Address(RVA = "0x9C4328", Offset = "0x9C4328", VA = "0x9C4328")]
		set
		{
		}
	}

	[Token(Token = "0x60016B7")]
	[Address(RVA = "0x9C3CEC", Offset = "0x9C3CEC", VA = "0x9C3CEC")]
	public StateMachine()
	{
	}

	[Token(Token = "0x60016B8")]
	public void Init<InitialStateType>([Optional] object aOwner, [Optional] object aStateData) where InitialStateType : State
	{
	}

	[Token(Token = "0x60016B9")]
	[Address(RVA = "0x9C3D5C", Offset = "0x9C3D5C", VA = "0x9C3D5C")]
	public void Init(Type aInitialStateType, [Optional] object aOwner, [Optional] object aStateData)
	{
	}

	[Token(Token = "0x60016BA")]
	[Address(RVA = "0x9C3D68", Offset = "0x9C3D68", VA = "0x9C3D68")]
	public void Shutdown()
	{
	}

	[Token(Token = "0x60016BB")]
	[Address(RVA = "0x9C3D70", Offset = "0x9C3D70", VA = "0x9C3D70")]
	public void Stop()
	{
	}

	[Token(Token = "0x60016BC")]
	[Address(RVA = "0x9C3EB4", Offset = "0x9C3EB4", VA = "0x9C3EB4")]
	public bool IsStarted()
	{
		return default;
	}

	[Token(Token = "0x60016BD")]
	[Address(RVA = "0x9C3F1C", Offset = "0x9C3F1C", VA = "0x9C3F1C")]
	public void Update(float aDeltaTime)
	{
	}

	[Token(Token = "0x60016BE")]
	[Address(RVA = "0x9C3F50", Offset = "0x9C3F50", VA = "0x9C3F50")]
	public void EvaluateStateTransitions()
	{
	}

	[Token(Token = "0x60016BF")]
	[Address(RVA = "0x9C3FC8", Offset = "0x9C3FC8", VA = "0x9C3FC8")]
	public void PerformStateActions(float aDeltaTime)
	{
	}

	[Token(Token = "0x60016C4")]
	public StateType FindState<StateType>() where StateType : State
	{
		return null;
	}

	[Token(Token = "0x60016C5")]
	public StateType GetState<StateType>() where StateType : State
	{
		return null;
	}

	[Token(Token = "0x60016C6")]
	public bool IsInState<StateType>() where StateType : State
	{
		return default;
	}

	[Token(Token = "0x60016C7")]
	[Address(RVA = "0x9C3B20", Offset = "0x9C3B20", VA = "0x9C3B20")]
	public State FindStateAtDepth(int aDepth)
	{
		return null;
	}

	[Token(Token = "0x60016C8")]
	public StateType FindOuterStateFromDepth<StateType>(int aDepth) where StateType : State
	{
		return null;
	}

	[Token(Token = "0x60016C9")]
	public StateType FindInnerStateFromDepth<StateType>(int aDepth) where StateType : State
	{
		return null;
	}

	[Token(Token = "0x60016CA")]
	[Address(RVA = "0x9C4330", Offset = "0x9C4330", VA = "0x9C4330")]
	public string GetStateStackAsString()
	{
		return null;
	}

	[Token(Token = "0x60016CB")]
	[Address(RVA = "0x9C44EC", Offset = "0x9C44EC", VA = "0x9C44EC")]
	public List<State> GetStateStack()
	{
		return null;
	}

	[Token(Token = "0x60016CC")]
	public void VisitOuterToInner<StateType>(VisitState<StateType> aVisitor) where StateType : State
	{
	}

	[Token(Token = "0x60016CD")]
	public void VisitInnerToOuter<StateType>(VisitState<StateType> aVisitor) where StateType : State
	{
	}

	[Token(Token = "0x60016CE")]
	[Address(RVA = "0x9C44F4", Offset = "0x9C44F4", VA = "0x9C44F4")]
	public void InvokeOuterToInner(string aMethodName, params object[] aArgs)
	{
	}

	[Token(Token = "0x60016CF")]
	[Address(RVA = "0x9C483C", Offset = "0x9C483C", VA = "0x9C483C")]
	public void InvokeInnerToOuter(string aMethodName, params object[] aArgs)
	{
	}

	[Token(Token = "0x60016D0")]
	[DebuggerHidden]
	private static IEnumerable<T> CreateReverseIterator<T>(IList<T> aList)
	{
		return null;
	}

	[Token(Token = "0x60016D1")]
	private void VisitStates<StateType>(VisitState<StateType> aVisitor, IEnumerable<State> aEnumerable) where StateType : State
	{
	}

	[Token(Token = "0x60016D2")]
	[Address(RVA = "0x9C44FC", Offset = "0x9C44FC", VA = "0x9C44FC")]
	private void InvokeStates(string aMethodName, object[] aArgs, IEnumerable<State> aEnumerable)
	{
	}

	[Token(Token = "0x60016D3")]
	[Address(RVA = "0x9C48B0", Offset = "0x9C48B0", VA = "0x9C48B0")]
	private void LogTransition(int aLogLevel, int aDepth, string aTransitionName, Type aTargetStateType)
	{
	}

	[Token(Token = "0x60016D4")]
	[Address(RVA = "0x9C4AC4", Offset = "0x9C4AC4", VA = "0x9C4AC4")]
	private State CreateState(Type aStateType, int aStackDepth)
	{
		return null;
	}

	[Token(Token = "0x60016D5")]
	[Address(RVA = "0x9C4BB4", Offset = "0x9C4BB4", VA = "0x9C4BB4")]
	private void EnterState(State aState, object[] aArgs)
	{
	}

	[Token(Token = "0x60016D6")]
	[Address(RVA = "0x9C4C04", Offset = "0x9C4C04", VA = "0x9C4C04")]
	private void ExitState(State aState)
	{
	}

	[Token(Token = "0x60016D7")]
	[Address(RVA = "0x9C4C40", Offset = "0x9C4C40", VA = "0x9C4C40")]
	private void PushState(Type aStateType, object[] aArgs, int aStackDepth)
	{
	}

	[Token(Token = "0x60016D8")]
	[Address(RVA = "0x9C3D78", Offset = "0x9C3D78", VA = "0x9C3D78")]
	private void PopStatesFromDepth(int aStartDepthInclusive)
	{
	}

	[Token(Token = "0x60016D9")]
	[Address(RVA = "0x9C4CFC", Offset = "0x9C4CFC", VA = "0x9C4CFC")]
	private bool HasStateAtDepth(int aDepth)
	{
		return default;
	}

	[Token(Token = "0x60016DA")]
	[Address(RVA = "0x9C4D70", Offset = "0x9C4D70", VA = "0x9C4D70")]
	private State GetStateAtDepth(int aDepth)
	{
		return null;
	}

	[Token(Token = "0x60016DB")]
	[Address(RVA = "0x9C40A4", Offset = "0x9C40A4", VA = "0x9C40A4")]
	private bool EvaluateTransitionsOnce()
	{
		return default;
	}
}
