using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004C7")]
public class TutorialTip : MonoBehaviour
{
	[Token(Token = "0x4001D31")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private float _delayBeforeActivation;

	[Token(Token = "0x4001D32")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private GameObject _rootContainer;

	[Token(Token = "0x4001D33")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private GameObject FX_Ftue;

	[Token(Token = "0x4001D34")]
	[FieldOffset(Offset = "0x30")]
	private bool _waitToShow;

	[Token(Token = "0x4001D35")]
	[FieldOffset(Offset = "0x34")]
	private float _elapsedTime;

	[Token(Token = "0x6001DD4")]
	[Address(RVA = "0x8D9500", Offset = "0x8D9500", VA = "0x8D9500")]
	public TutorialTip()
	{
	}

	[Token(Token = "0x6001DD5")]
	[Address(RVA = "0x8D9510", Offset = "0x8D9510", VA = "0x8D9510")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001DD6")]
	[Address(RVA = "0x8D9560", Offset = "0x8D9560", VA = "0x8D9560")]
	private void Update()
	{
	}

	[Token(Token = "0x6001DD7")]
	[Address(RVA = "0x8D742C", Offset = "0x8D742C", VA = "0x8D742C")]
	public void DelayShowTip()
	{
	}

	[Token(Token = "0x6001DD8")]
	[Address(RVA = "0x8D7724", Offset = "0x8D7724", VA = "0x8D7724")]
	public void Hide()
	{
	}
}
