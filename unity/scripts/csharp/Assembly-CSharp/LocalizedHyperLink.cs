using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[Token(Token = "0x20003FC")]
[Attribute(Name = "RequireComponent", RVA = "0x838BDC", Offset = "0x838BDC")]
public class LocalizedHyperLink : MonoBehaviour
{
	[Token(Token = "0x20003FD")]
	private class PointerDownTrigger : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
	{
		[Token(Token = "0x40017B5")]
		[FieldOffset(Offset = "0x18")]
		private LocalizedHyperLink _target;

		[Token(Token = "0x60018BC")]
		[Address(RVA = "0x192F9AC", Offset = "0x192F9AC", VA = "0x192F9AC")]
		public PointerDownTrigger()
		{
		}

		[Token(Token = "0x60018BD")]
		[Address(RVA = "0x192F7E8", Offset = "0x192F7E8", VA = "0x192F7E8")]
		public void SetTarget(LocalizedHyperLink target)
		{
		}

		[Token(Token = "0x60018BE")]
		[Address(RVA = "0x192F9B4", Offset = "0x192F9B4", VA = "0x192F9B4", Slot = "4")]
		public void OnPointerDown(PointerEventData eventData)
		{
		}
	}

	[Token(Token = "0x40017B3")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _urlLocalizationKey;

	[Token(Token = "0x40017B4")]
	[FieldOffset(Offset = "0x20")]
	private Button _button;

	[Token(Token = "0x60018B7")]
	[Address(RVA = "0x192F6D0", Offset = "0x192F6D0", VA = "0x192F6D0")]
	public LocalizedHyperLink()
	{
	}

	[Token(Token = "0x60018B8")]
	[Address(RVA = "0x192F6D8", Offset = "0x192F6D8", VA = "0x192F6D8")]
	private void Awake()
	{
	}

	[Token(Token = "0x60018B9")]
	[Address(RVA = "0x192F7F0", Offset = "0x192F7F0", VA = "0x192F7F0")]
	private void OnButtonClick()
	{
	}

	[Token(Token = "0x60018BA")]
	[Address(RVA = "0x192F8B0", Offset = "0x192F8B0", VA = "0x192F8B0")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60018BB")]
	[Address(RVA = "0x192F9A8", Offset = "0x192F9A8", VA = "0x192F9A8")]
	public void PointerDown()
	{
	}
}
