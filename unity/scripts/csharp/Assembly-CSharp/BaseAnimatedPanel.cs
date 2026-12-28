using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000410")]
public abstract class BaseAnimatedPanel<T> : BasePanel<T> where T : BasePanel, new()
{
	[Token(Token = "0x4001828")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	protected List<string> _sceneOpenAnimEventNames;

	[Token(Token = "0x4001829")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	protected List<string> _bonusOpenAnimEventNames;

	[Token(Token = "0x400182A")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	protected List<string> _bonusCloseAnimEventNames;

	[Token(Token = "0x400182B")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	protected List<string> _freeSpinsOpenAnimEventNames;

	[Token(Token = "0x400182C")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	protected List<string> _freeSpinsCloseAnimEventNames;

	[Token(Token = "0x400182D")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	protected List<string> _pickerAnimEventNames;

	[Token(Token = "0x400182E")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	protected string _freeSpinsCountdownEventName;

	[Token(Token = "0x400182F")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	protected string _appearAnimTriggerName;

	[Token(Token = "0x4001830")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	protected string _disappearAnimTriggerName;

	[Token(Token = "0x6001922")]
	protected BaseAnimatedPanel()
	{
	}
}
