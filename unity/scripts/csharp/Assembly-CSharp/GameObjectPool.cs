using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200050E")]
public class GameObjectPool : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x200050F")]
	public struct ModelObject
	{
		[Token(Token = "0x4001E3C")]
		[FieldOffset(Offset = "0x0")]
		public string Name;

		[Token(Token = "0x4001E3D")]
		[FieldOffset(Offset = "0x8")]
		public GameObject Prefab;

		[Token(Token = "0x4001E3E")]
		[FieldOffset(Offset = "0x10")]
		public int Count;

		[Token(Token = "0x4001E3F")]
		[FieldOffset(Offset = "0x14")]
		public bool ActivateOnInstantiate;
	}

	[Token(Token = "0x4001E3A")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private ModelObject[] _objectsToPool;

	[Token(Token = "0x4001E3B")]
	[FieldOffset(Offset = "0x20")]
	private Dictionary<string, Queue<GameObject>> _availableObjects;

	[Token(Token = "0x6001F42")]
	[Address(RVA = "0x1901914", Offset = "0x1901914", VA = "0x1901914")]
	public GameObjectPool()
	{
	}

	[Token(Token = "0x6001F43")]
	[Address(RVA = "0x190191C", Offset = "0x190191C", VA = "0x190191C")]
	private void Start()
	{
	}

	[Token(Token = "0x6001F44")]
	[Address(RVA = "0x1901C64", Offset = "0x1901C64", VA = "0x1901C64")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001F45")]
	[Address(RVA = "0x1901ED4", Offset = "0x1901ED4", VA = "0x1901ED4")]
	public GameObject GetAvailableObject(string name)
	{
		return null;
	}

	[Token(Token = "0x6001F46")]
	[Address(RVA = "0x1902058", Offset = "0x1902058", VA = "0x1902058")]
	public GameObject GetRandomAvailableObject(out string name)
	{
		return null;
	}

	[Token(Token = "0x6001F47")]
	[Address(RVA = "0x190208C", Offset = "0x190208C", VA = "0x190208C")]
	public string GetRandomObjectName()
	{
		return null;
	}

	[Token(Token = "0x6001F48")]
	[Address(RVA = "0x1902100", Offset = "0x1902100", VA = "0x1902100")]
	public void MakeObjectAvailable(string name, GameObject gameObject)
	{
	}

	[Token(Token = "0x6001F49")]
	[Address(RVA = "0x1901AA0", Offset = "0x1901AA0", VA = "0x1901AA0")]
	private GameObject InstantiateObject(ModelObject model)
	{
		return null;
	}
}
