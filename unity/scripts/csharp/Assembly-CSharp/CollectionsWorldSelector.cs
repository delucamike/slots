using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000062")]
public class CollectionsWorldSelector : MonoBehaviour
{
	[Token(Token = "0x4000251")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private Animator[] _worldsPreviewAnimators;

	[Token(Token = "0x4000252")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private float _durationDownloadTooltip;

	[Token(Token = "0x4000253")]
	private const int _kNone = -1;

	[Token(Token = "0x4000254")]
	private const string _kAppearTooltipTrigger = "Appear";

	[Token(Token = "0x4000255")]
	private const string _kDisappearTooltipTrigger = "Disappear";

	[Token(Token = "0x4000256")]
	[FieldOffset(Offset = "0x24")]
	private int _activatedTooltipIndex;

	[Token(Token = "0x4000257")]
	[FieldOffset(Offset = "0x28")]
	private float _elapsedTime;

	[Token(Token = "0x6000373")]
	[Address(RVA = "0x94301C", Offset = "0x94301C", VA = "0x94301C")]
	public CollectionsWorldSelector()
	{
	}

	[Token(Token = "0x6000374")]
	[Address(RVA = "0x943030", Offset = "0x943030", VA = "0x943030")]
	private void Update()
	{
	}

	[Token(Token = "0x6000375")]
	[Address(RVA = "0x93F7C4", Offset = "0x93F7C4", VA = "0x93F7C4")]
	public void ShowDownloadTooltip(int worldIndex)
	{
	}

	[Token(Token = "0x6000376")]
	[Address(RVA = "0x943098", Offset = "0x943098", VA = "0x943098")]
	private void HideTooltip()
	{
	}
}
