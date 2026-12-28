using System;
using Analytics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace DDI.Utility;

[Token(Token = "0x20004F4")]
public class ChangeSceneTransition : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20004F5")]
	public class UnityEventFloat : UnityEvent<float>
	{
		[Token(Token = "0x6001EED")]
		[Address(RVA = "0x95A520", Offset = "0x95A520", VA = "0x95A520")]
		public UnityEventFloat()
		{
		}
	}

	[Token(Token = "0x4001E03")]
	[FieldOffset(Offset = "0x18")]
	public UnityEvent OnStartSceneChange;

	[Token(Token = "0x4001E04")]
	[FieldOffset(Offset = "0x20")]
	public UnityEvent OnStartSceneLoad;

	[Token(Token = "0x4001E05")]
	[FieldOffset(Offset = "0x28")]
	public UnityEventFloat OnProgressSceneLoad;

	[Token(Token = "0x4001E06")]
	[FieldOffset(Offset = "0x30")]
	public UnityEvent OnEndSceneLoad;

	[Token(Token = "0x4001E07")]
	[FieldOffset(Offset = "0x38")]
	public string SlotID;

	[Token(Token = "0x4001E08")]
	[FieldOffset(Offset = "0x40")]
	public NavigationSources NavigationSource;

	[Token(Token = "0x6001EE5")]
	[Address(RVA = "0x959D68", Offset = "0x959D68", VA = "0x959D68")]
	public ChangeSceneTransition()
	{
	}

	[Token(Token = "0x6001EE6")]
	[Address(RVA = "0x959D70", Offset = "0x959D70", VA = "0x959D70")]
	public void LoadScene()
	{
	}

	[Token(Token = "0x6001EE7")]
	[Address(RVA = "0x95A158", Offset = "0x95A158", VA = "0x95A158")]
	public void Back()
	{
	}

	[Token(Token = "0x6001EE8")]
	[Address(RVA = "0x95A1DC", Offset = "0x95A1DC", VA = "0x95A1DC")]
	private void DispatchOnStartSceneChange(string sceneId)
	{
	}

	[Token(Token = "0x6001EE9")]
	[Address(RVA = "0x95A24C", Offset = "0x95A24C", VA = "0x95A24C")]
	private void DispatchOnStartSceneLoad()
	{
	}

	[Token(Token = "0x6001EEA")]
	[Address(RVA = "0x95A2BC", Offset = "0x95A2BC", VA = "0x95A2BC")]
	private void DispatchOnProgressSceneLoad(float progress)
	{
	}

	[Token(Token = "0x6001EEB")]
	[Address(RVA = "0x95A330", Offset = "0x95A330", VA = "0x95A330")]
	private void DispatchOnEndSceneLoad()
	{
	}

	[Token(Token = "0x6001EEC")]
	[Address(RVA = "0x95A3A0", Offset = "0x95A3A0", VA = "0x95A3A0")]
	private void HandleOnSceneLoadExit(string sceneId)
	{
	}
}
