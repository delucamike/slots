using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20003F7")]
public abstract class LevelLockFeatureBaseComponent : MonoBehaviour
{
	[Token(Token = "0x20003F8")]
	private enum State
	{
		[Token(Token = "0x400179B")]
		None,
		[Token(Token = "0x400179C")]
		Locked,
		[Token(Token = "0x400179D")]
		Unlocked
	}

	[Token(Token = "0x4001794")]
	[FieldOffset(Offset = "0x18")]
	public GameConfig.LevelLockedFeature Feature;

	[Token(Token = "0x4001795")]
	[FieldOffset(Offset = "0x20")]
	public Text LevelRequirement;

	[Token(Token = "0x4001796")]
	[FieldOffset(Offset = "0x28")]
	private int _level;

	[Token(Token = "0x4001797")]
	[FieldOffset(Offset = "0x2C")]
	private bool _started;

	[Token(Token = "0x4001798")]
	[FieldOffset(Offset = "0x30")]
	private State _state;

	[Token(Token = "0x4001799")]
	private const string _kLockedFeatureString = "Label_Unlock_Requirement";

	[Token(Token = "0x6001895")]
	[Address(RVA = "0x90DAC4", Offset = "0x90DAC4", VA = "0x90DAC4")]
	protected LevelLockFeatureBaseComponent()
	{
	}

	[Token(Token = "0x6001896")]
	[Address(RVA = "0x90DACC", Offset = "0x90DACC", VA = "0x90DACC", Slot = "4")]
	public virtual void Start()
	{
	}

	[Token(Token = "0x6001897")]
	[Address(RVA = "0x90DBF4", Offset = "0x90DBF4", VA = "0x90DBF4", Slot = "5")]
	protected virtual void OnDestroy()
	{
	}

	[Token(Token = "0x6001898")]
	[Address(RVA = "0x90DD18", Offset = "0x90DD18", VA = "0x90DD18")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6001899")]
	[Address(RVA = "0x90DBEC", Offset = "0x90DBEC", VA = "0x90DBEC")]
	private void CheckLockState(int level)
	{
	}

	[Token(Token = "0x600189A")]
	[Address(RVA = "0x90DFD4", Offset = "0x90DFD4", VA = "0x90DFD4")]
	private void CheckLockState()
	{
	}

	[Token(Token = "0x600189B")]
	[Address(RVA = "0x90DD2C", Offset = "0x90DD2C", VA = "0x90DD2C")]
	private void CheckLockState(bool force)
	{
	}

	[Token(Token = "0x600189C")]
	protected abstract void Lock();

	[Token(Token = "0x600189D")]
	protected abstract void Unlock();
}
