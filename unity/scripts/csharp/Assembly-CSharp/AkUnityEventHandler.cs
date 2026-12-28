using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000A2E")]
public abstract class AkUnityEventHandler : MonoBehaviour
{
	[Token(Token = "0x4003344")]
	public const int AWAKE_TRIGGER_ID = 1151176110;

	[Token(Token = "0x4003345")]
	public const int START_TRIGGER_ID = 1281810935;

	[Token(Token = "0x4003346")]
	public const int DESTROY_TRIGGER_ID = -358577003;

	[Token(Token = "0x4003347")]
	public const int MAX_NB_TRIGGERS = 32;

	[Token(Token = "0x4003348")]
	[FieldOffset(Offset = "0x0")]
	public static Dictionary<uint, string> triggerTypes;

	[Token(Token = "0x4003349")]
	[FieldOffset(Offset = "0x18")]
	private bool didDestroy;

	[Token(Token = "0x400334A")]
	[FieldOffset(Offset = "0x20")]
	public List<int> triggerList;

	[Token(Token = "0x400334B")]
	[FieldOffset(Offset = "0x28")]
	public bool useOtherObject;

	[Token(Token = "0x600482A")]
	[Address(RVA = "0x18C46AC", Offset = "0x18C46AC", VA = "0x18C46AC")]
	protected AkUnityEventHandler()
	{
	}

	[Token(Token = "0x600482B")]
	public abstract void HandleEvent(GameObject in_gameObject);

	[Token(Token = "0x600482C")]
	[Address(RVA = "0x18C89B8", Offset = "0x18C89B8", VA = "0x18C89B8", Slot = "5")]
	protected virtual void Awake()
	{
	}

	[Token(Token = "0x600482D")]
	[Address(RVA = "0x18C8FB8", Offset = "0x18C8FB8", VA = "0x18C8FB8", Slot = "6")]
	protected virtual void Start()
	{
	}

	[Token(Token = "0x600482E")]
	[Address(RVA = "0x18C9040", Offset = "0x18C9040", VA = "0x18C9040", Slot = "7")]
	protected virtual void OnDestroy()
	{
	}

	[Token(Token = "0x600482F")]
	[Address(RVA = "0x18C9050", Offset = "0x18C9050", VA = "0x18C9050")]
	public void DoDestroy()
	{
	}

	[Token(Token = "0x6004830")]
	[Address(RVA = "0x18C8A90", Offset = "0x18C8A90", VA = "0x18C8A90")]
	protected void RegisterTriggers(List<int> in_triggerList, AkTriggerBase.Trigger in_delegate)
	{
	}

	[Token(Token = "0x6004831")]
	[Address(RVA = "0x18C9130", Offset = "0x18C9130", VA = "0x18C9130")]
	protected void UnregisterTriggers(List<int> in_triggerList, AkTriggerBase.Trigger in_delegate)
	{
	}
}
