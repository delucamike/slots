using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x20003E5")]
public class FeatureLockComponent : MonoBehaviour
{
	[Token(Token = "0x4001717")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private GameConfig.LevelLockedFeature _feature;

	[Token(Token = "0x4001718")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private UnityEvent _onEnable;

	[Token(Token = "0x4001719")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private UnityEvent _onDisable;

	[Token(Token = "0x6001840")]
	[Address(RVA = "0xA0EC3C", Offset = "0xA0EC3C", VA = "0xA0EC3C")]
	public FeatureLockComponent()
	{
	}

	[Token(Token = "0x6001841")]
	[Address(RVA = "0xA0EC44", Offset = "0xA0EC44", VA = "0xA0EC44")]
	private void Start()
	{
	}
}
