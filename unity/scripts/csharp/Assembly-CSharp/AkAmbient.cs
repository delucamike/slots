using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20009F5")]
[Attribute(Name = "AddComponentMenu", RVA = "0x85A9AC", Offset = "0x85A9AC")]
public class AkAmbient : AkEvent
{
	[Token(Token = "0x400326E")]
	[FieldOffset(Offset = "0x0")]
	public static Dictionary<int, AkMultiPosEvent> multiPosEventTree;

	[Token(Token = "0x400326F")]
	[FieldOffset(Offset = "0x60")]
	public List<Vector3> multiPositionArray;

	[Token(Token = "0x4003270")]
	[FieldOffset(Offset = "0x68")]
	public AkMultiPositionType MultiPositionType;

	[Token(Token = "0x4003271")]
	[FieldOffset(Offset = "0x6C")]
	public MultiPositionTypeLabel multiPositionTypeLabel;

	[Token(Token = "0x170008BB")]
	[field: Token(Token = "0x4003272")]
	[field: FieldOffset(Offset = "0x70")]
	[field: Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x85A9E4", Offset = "0x85A9E4")]
	[field: Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x85A9E4", Offset = "0x85A9E4")]
	public AkAmbient ParentAkAmbience
	{
		[Token(Token = "0x6004709")]
		[Address(RVA = "0x197A28C", Offset = "0x197A28C", VA = "0x197A28C")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x85AA20", Offset = "0x85AA20")]
		get
		{
			return null;
		}
		[Token(Token = "0x600470A")]
		[Address(RVA = "0x197A294", Offset = "0x197A294", VA = "0x197A294")]
		[Attribute(Name = "CompilerGeneratedAttribute", RVA = "0x85AA30", Offset = "0x85AA30")]
		set
		{
		}
	}

	[Token(Token = "0x6004708")]
	[Address(RVA = "0x197A1A8", Offset = "0x197A1A8", VA = "0x197A1A8")]
	public AkAmbient()
	{
	}

	[Token(Token = "0x600470B")]
	[Address(RVA = "0x197A29C", Offset = "0x197A29C", VA = "0x197A29C")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x600470C")]
	[Address(RVA = "0x197AB78", Offset = "0x197AB78", VA = "0x197AB78")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x600470D")]
	[Address(RVA = "0x197AD84", Offset = "0x197AD84", VA = "0x197AD84", Slot = "4")]
	public override void HandleEvent(GameObject in_gameObject)
	{
	}

	[Token(Token = "0x600470E")]
	[Address(RVA = "0x197B35C", Offset = "0x197B35C", VA = "0x197B35C")]
	public void OnDrawGizmosSelected()
	{
	}

	[Token(Token = "0x600470F")]
	[Address(RVA = "0x197A918", Offset = "0x197A918", VA = "0x197A918")]
	public AkPositionArray BuildMultiDirectionArray(AkMultiPosEvent eventPosList)
	{
		return null;
	}

	[Token(Token = "0x6004710")]
	[Address(RVA = "0x197A6D8", Offset = "0x197A6D8", VA = "0x197A6D8")]
	private AkPositionArray BuildAkPositionArray()
	{
		return null;
	}
}
