using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Bhvr;

[Token(Token = "0x20005A5")]
public class DebugMenu : MonoBehaviour
{
	[Token(Token = "0x40020D8")]
	[FieldOffset(Offset = "0x0")]
	public static DebugMenu Instance;

	[Token(Token = "0x40020D9")]
	[FieldOffset(Offset = "0x8")]
	private static GameObject _sGameSpecificInstance;

	[Token(Token = "0x40020DA")]
	[FieldOffset(Offset = "0x18")]
	public GameObject ConsoleMenuPrefab;

	[Token(Token = "0x40020DB")]
	[FieldOffset(Offset = "0x20")]
	public GameObject GameSpecificPrefab;

	[Token(Token = "0x40020DC")]
	[FieldOffset(Offset = "0x28")]
	public Transform GeneratedMenu;

	[Token(Token = "0x40020DD")]
	[FieldOffset(Offset = "0x30")]
	public Transform GeneratedMenuContent;

	[Token(Token = "0x40020DE")]
	[FieldOffset(Offset = "0x38")]
	public GameObject HeaderObject;

	[Token(Token = "0x40020DF")]
	[FieldOffset(Offset = "0x40")]
	public GameObject FieldSlider;

	[Token(Token = "0x40020E0")]
	[FieldOffset(Offset = "0x48")]
	public GameObject FieldBool;

	[Token(Token = "0x40020E1")]
	[FieldOffset(Offset = "0x50")]
	public GameObject FieldButton;

	[Token(Token = "0x40020E2")]
	[FieldOffset(Offset = "0x58")]
	public GameObject FieldInput;

	[Token(Token = "0x40020E3")]
	[FieldOffset(Offset = "0x60")]
	public GameObject FieldLong;

	[Token(Token = "0x40020E4")]
	[FieldOffset(Offset = "0x68")]
	public GameObject FieldLabel;

	[Token(Token = "0x40020E5")]
	[FieldOffset(Offset = "0x70")]
	public GameObject FieldMultitoggle;

	[Token(Token = "0x40020E6")]
	[FieldOffset(Offset = "0x78")]
	public GameObject FieldDropdown;

	[Token(Token = "0x40020E7")]
	[FieldOffset(Offset = "0x80")]
	public GameObject FieldTextInput;

	[Token(Token = "0x40020E8")]
	[FieldOffset(Offset = "0x88")]
	private DebugSection[] _sections;

	[Token(Token = "0x40020E9")]
	[FieldOffset(Offset = "0x90")]
	private List<DebugField> _fieldList;

	[Token(Token = "0x40020EA")]
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	private GameObject _root;

	[Token(Token = "0x40020EB")]
	[FieldOffset(Offset = "0xA0")]
	private bool _touchDownStarted;

	[Token(Token = "0x40020EC")]
	[FieldOffset(Offset = "0xA1")]
	private bool _waitingForRelease;

	[Token(Token = "0x40020ED")]
	[FieldOffset(Offset = "0xA4")]
	private float _touchAllTime;

	[Token(Token = "0x40020EE")]
	[FieldOffset(Offset = "0xA8")]
	public bool ShowOSMessage;

	[NonSerialized]
	[Token(Token = "0x40020EF")]
	[FieldOffset(Offset = "0xB0")]
	public string LastOSMessage;

	[Token(Token = "0x170002EA")]
	public List<DebugField> FieldList
	{
		[Token(Token = "0x60020C6")]
		[Address(RVA = "0x191D444", Offset = "0x191D444", VA = "0x191D444")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60020C2")]
	[Address(RVA = "0x191D010", Offset = "0x191D010", VA = "0x191D010")]
	public DebugMenu()
	{
	}

	[Token(Token = "0x60020C3")]
	[Address(RVA = "0x191D088", Offset = "0x191D088", VA = "0x191D088")]
	private void Awake_GameSpecific()
	{
	}

	[Token(Token = "0x60020C4")]
	[Address(RVA = "0x191D43C", Offset = "0x191D43C", VA = "0x191D43C")]
	private void OnDestroy_GameSpecific()
	{
	}

	[Token(Token = "0x60020C5")]
	[Address(RVA = "0x191D440", Offset = "0x191D440", VA = "0x191D440")]
	private void Update_GameSpecific()
	{
	}

	[Token(Token = "0x60020C7")]
	[Address(RVA = "0x191D44C", Offset = "0x191D44C", VA = "0x191D44C")]
	private void Awake()
	{
	}

	[Token(Token = "0x60020C8")]
	[Address(RVA = "0x191D670", Offset = "0x191D670", VA = "0x191D670")]
	private void SetOSMessage(string message)
	{
	}

	[Token(Token = "0x60020C9")]
	[Address(RVA = "0x191D678", Offset = "0x191D678", VA = "0x191D678")]
	private void Start()
	{
	}

	[Token(Token = "0x60020CA")]
	[Address(RVA = "0x191F160", Offset = "0x191F160", VA = "0x191F160")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60020CB")]
	[Address(RVA = "0x191F278", Offset = "0x191F278", VA = "0x191F278")]
	public void OnDebugClick()
	{
	}

	[Token(Token = "0x60020CC")]
	[Address(RVA = "0x191F2FC", Offset = "0x191F2FC", VA = "0x191F2FC")]
	public void OnDebugClick(bool active)
	{
	}

	[Token(Token = "0x60020CD")]
	[Address(RVA = "0x191F348", Offset = "0x191F348", VA = "0x191F348")]
	public void EnableDebugMenu(bool enable)
	{
	}

	[Token(Token = "0x60020CE")]
	[Address(RVA = "0x191F37C", Offset = "0x191F37C", VA = "0x191F37C")]
	private void Update()
	{
	}
}
