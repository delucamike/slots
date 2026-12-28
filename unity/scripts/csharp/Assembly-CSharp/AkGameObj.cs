using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000A07")]
[Attribute(Name = "AddComponentMenu", RVA = "0x85AE48", Offset = "0x85AE48")]
[DisallowMultipleComponent]
[ExecuteInEditMode]
public class AkGameObj : MonoBehaviour
{
	[Token(Token = "0x40032C4")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private AkGameObjListenerList m_listeners;

	[Token(Token = "0x40032C5")]
	[FieldOffset(Offset = "0x20")]
	public bool isEnvironmentAware;

	[Token(Token = "0x40032C6")]
	[FieldOffset(Offset = "0x21")]
	[SerializeField]
	private bool isStaticObject;

	[Token(Token = "0x40032C7")]
	[FieldOffset(Offset = "0x28")]
	private Collider m_Collider;

	[Token(Token = "0x40032C8")]
	[FieldOffset(Offset = "0x30")]
	private AkGameObjEnvironmentData m_envData;

	[Token(Token = "0x40032C9")]
	[FieldOffset(Offset = "0x38")]
	private AkGameObjPositionData m_posData;

	[Token(Token = "0x40032CA")]
	[FieldOffset(Offset = "0x40")]
	public AkGameObjPositionOffsetData m_positionOffsetData;

	[Token(Token = "0x40032CB")]
	[FieldOffset(Offset = "0x48")]
	private bool isRegistered;

	[Token(Token = "0x40032CC")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private AkGameObjPosOffsetData m_posOffsetData;

	[Token(Token = "0x40032CD")]
	private const int AK_NUM_LISTENERS = 8;

	[Token(Token = "0x40032CE")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private int listenerMask;

	[Token(Token = "0x170008C1")]
	public bool IsUsingDefaultListeners
	{
		[Token(Token = "0x600476E")]
		[Address(RVA = "0x1989118", Offset = "0x1989118", VA = "0x1989118")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170008C2")]
	public List<AkAudioListener> ListenerList
	{
		[Token(Token = "0x600476F")]
		[Address(RVA = "0x1989140", Offset = "0x1989140", VA = "0x1989140")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600476D")]
	[Address(RVA = "0x198DD2C", Offset = "0x198DD2C", VA = "0x198DD2C")]
	public AkGameObj()
	{
	}

	[Token(Token = "0x6004770")]
	[Address(RVA = "0x197E654", Offset = "0x197E654", VA = "0x197E654")]
	internal void AddListener(AkAudioListener listener)
	{
	}

	[Token(Token = "0x6004771")]
	[Address(RVA = "0x197E68C", Offset = "0x197E68C", VA = "0x197E68C")]
	internal void RemoveListener(AkAudioListener listener)
	{
	}

	[Token(Token = "0x6004772")]
	[Address(RVA = "0x197E2E4", Offset = "0x197E2E4", VA = "0x197E2E4")]
	public AKRESULT Register()
	{
		return default;
	}

	[Token(Token = "0x6004773")]
	[Address(RVA = "0x198DE10", Offset = "0x198DE10", VA = "0x198DE10")]
	private void Awake()
	{
	}

	[Token(Token = "0x6004774")]
	[Address(RVA = "0x198E5C4", Offset = "0x198E5C4", VA = "0x198E5C4")]
	private void CheckStaticStatus()
	{
	}

	[Token(Token = "0x6004775")]
	[Address(RVA = "0x198E5C8", Offset = "0x198E5C8", VA = "0x198E5C8")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6004776")]
	[Address(RVA = "0x198E5DC", Offset = "0x198E5DC", VA = "0x198E5DC")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6004777")]
	[Address(RVA = "0x198E764", Offset = "0x198E764", VA = "0x198E764")]
	private void Update()
	{
	}

	[Token(Token = "0x6004778")]
	[Address(RVA = "0x198EA28", Offset = "0x198EA28", VA = "0x198EA28", Slot = "4")]
	public virtual Vector3 GetPosition()
	{
		return default;
	}

	[Token(Token = "0x6004779")]
	[Address(RVA = "0x198EBCC", Offset = "0x198EBCC", VA = "0x198EBCC", Slot = "5")]
	public virtual Vector3 GetForward()
	{
		return default;
	}

	[Token(Token = "0x600477A")]
	[Address(RVA = "0x198EC00", Offset = "0x198EC00", VA = "0x198EC00", Slot = "6")]
	public virtual Vector3 GetUpward()
	{
		return default;
	}

	[Token(Token = "0x600477B")]
	[Address(RVA = "0x198EC34", Offset = "0x198EC34", VA = "0x198EC34")]
	private void OnTriggerEnter(Collider other)
	{
	}

	[Token(Token = "0x600477C")]
	[Address(RVA = "0x198EC4C", Offset = "0x198EC4C", VA = "0x198EC4C")]
	private void OnTriggerExit(Collider other)
	{
	}
}
