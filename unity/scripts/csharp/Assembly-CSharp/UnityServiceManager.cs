using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000612")]
public class UnityServiceManager : MonoBehaviour
{
	[Token(Token = "0x4002388")]
	[FieldOffset(Offset = "0x0")]
	private static UnityServiceManager _instance;

	[Token(Token = "0x4002389")]
	[FieldOffset(Offset = "0x18")]
	private List<IUnityService> _services;

	[Token(Token = "0x400238A")]
	[FieldOffset(Offset = "0x20")]
	private List<IUnityService> _servicesToStart;

	[Token(Token = "0x400238B")]
	[FieldOffset(Offset = "0x28")]
	public List<string> Services;

	[Token(Token = "0x17000305")]
	public static UnityServiceManager Instance
	{
		[Token(Token = "0x60022FE")]
		[Address(RVA = "0x8E99E8", Offset = "0x8E99E8", VA = "0x8E99E8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60022FD")]
	[Address(RVA = "0x8E99E0", Offset = "0x8E99E0", VA = "0x8E99E0")]
	public UnityServiceManager()
	{
	}

	[Token(Token = "0x60022FF")]
	[Address(RVA = "0x8E9B00", Offset = "0x8E9B00", VA = "0x8E9B00")]
	protected void Awake()
	{
	}

	[Token(Token = "0x6002300")]
	[Address(RVA = "0x8E9BB0", Offset = "0x8E9BB0", VA = "0x8E9BB0")]
	protected void OnDestroy()
	{
	}

	[Token(Token = "0x6002301")]
	[Address(RVA = "0x8E9D50", Offset = "0x8E9D50", VA = "0x8E9D50")]
	protected void Start()
	{
	}

	[Token(Token = "0x6002302")]
	[Address(RVA = "0x8E9D54", Offset = "0x8E9D54", VA = "0x8E9D54")]
	public void Register(IUnityService service)
	{
	}

	[Token(Token = "0x6002303")]
	[Address(RVA = "0x8E9E58", Offset = "0x8E9E58", VA = "0x8E9E58")]
	private void Update()
	{
	}

	[Token(Token = "0x6002304")]
	[Address(RVA = "0x8EA154", Offset = "0x8EA154", VA = "0x8EA154")]
	private void OnApplicationPause(bool pause)
	{
	}

	[Token(Token = "0x6002305")]
	[Address(RVA = "0x8EA338", Offset = "0x8EA338", VA = "0x8EA338")]
	[GameObjectUtils.IgnoreWebGLWarning]
	private void OnApplicationQuit()
	{
	}

	[Token(Token = "0x6002306")]
	[Address(RVA = "0x8E99EC", Offset = "0x8E99EC", VA = "0x8E99EC")]
	private static UnityServiceManager GetInstance()
	{
		return null;
	}
}
