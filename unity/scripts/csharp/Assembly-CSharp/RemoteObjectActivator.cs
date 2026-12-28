using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000032")]
public class RemoteObjectActivator : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000033")]
	public class ObjectActivationData
	{
		[Token(Token = "0x40000EF")]
		[FieldOffset(Offset = "0x10")]
		public GameObject Object;

		[Token(Token = "0x40000F0")]
		[FieldOffset(Offset = "0x18")]
		public bool ShouldActivate;

		[Token(Token = "0x600010D")]
		[Address(RVA = "0xA21224", Offset = "0xA21224", VA = "0xA21224")]
		public ObjectActivationData()
		{
		}
	}

	[Token(Token = "0x40000ED")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x818FA4", Offset = "0x818FA4")]
	[SerializeField]
	private ObjectActivationData[] _onEnableItems;

	[Token(Token = "0x40000EE")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x818FF0", Offset = "0x818FF0")]
	[SerializeField]
	private ObjectActivationData[] _onDisableItems;

	[Token(Token = "0x6000109")]
	[Address(RVA = "0xA210F0", Offset = "0xA210F0", VA = "0xA210F0")]
	public RemoteObjectActivator()
	{
	}

	[Token(Token = "0x600010A")]
	[Address(RVA = "0xA210F8", Offset = "0xA210F8", VA = "0xA210F8")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x600010B")]
	[Address(RVA = "0xA2121C", Offset = "0xA2121C", VA = "0xA2121C")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x600010C")]
	[Address(RVA = "0xA21100", Offset = "0xA21100", VA = "0xA21100")]
	private void HandleObjectsActivation(ObjectActivationData[] objectsData)
	{
	}
}
