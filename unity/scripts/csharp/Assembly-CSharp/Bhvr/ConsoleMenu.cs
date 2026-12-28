using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace Bhvr;

[Token(Token = "0x20005B2")]
public class ConsoleMenu : MonoBehaviour
{
	[Token(Token = "0x20005B3")]
	public class FieldObjectData
	{
		[Token(Token = "0x4002163")]
		[FieldOffset(Offset = "0x10")]
		public int Id;

		[Token(Token = "0x4002164")]
		[FieldOffset(Offset = "0x18")]
		public GameObject FieldLabelGO;

		[Token(Token = "0x4002165")]
		[FieldOffset(Offset = "0x20")]
		public Text FieldLabel;

		[Token(Token = "0x4002166")]
		[FieldOffset(Offset = "0x28")]
		public Debug.LogInfo LogInfo;

		[Token(Token = "0x6002114")]
		[Address(RVA = "0x1917638", Offset = "0x1917638", VA = "0x1917638")]
		public FieldObjectData(int id, GameObject fieldLabelGO, Text fieldLabel, Debug.LogInfo logInfo)
		{
		}
	}

	[Token(Token = "0x400215A")]
	[FieldOffset(Offset = "0x0")]
	private static int MaxEntriesLogHistory;

	[Token(Token = "0x400215B")]
	[FieldOffset(Offset = "0x4")]
	private static int MaxNumConsoleFields;

	[Token(Token = "0x400215C")]
	[FieldOffset(Offset = "0x8")]
	public static ConsoleMenu Instance;

	[Token(Token = "0x400215D")]
	[FieldOffset(Offset = "0x18")]
	public Transform GeneratedMenu;

	[Token(Token = "0x400215E")]
	[FieldOffset(Offset = "0x20")]
	public Transform GeneratedMenuContent;

	[Token(Token = "0x400215F")]
	[FieldOffset(Offset = "0x28")]
	public ScrollRect MenuContentScrollRect;

	[Token(Token = "0x4002160")]
	[FieldOffset(Offset = "0x30")]
	public GameObject FieldLabelPrefab;

	[Token(Token = "0x4002161")]
	[FieldOffset(Offset = "0x38")]
	private bool _filterLogByType;

	[Token(Token = "0x4002162")]
	[FieldOffset(Offset = "0x40")]
	private Queue<FieldObjectData> _fieldObjects;

	[Token(Token = "0x6002105")]
	[Address(RVA = "0x1916834", Offset = "0x1916834", VA = "0x1916834")]
	public ConsoleMenu()
	{
	}

	[Token(Token = "0x6002106")]
	[Address(RVA = "0x19168AC", Offset = "0x19168AC", VA = "0x19168AC")]
	private void Awake()
	{
	}

	[Token(Token = "0x6002107")]
	[Address(RVA = "0x1916918", Offset = "0x1916918", VA = "0x1916918")]
	private void Start()
	{
	}

	[Token(Token = "0x6002108")]
	[Address(RVA = "0x1916984", Offset = "0x1916984", VA = "0x1916984")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6002109")]
	[Address(RVA = "0x1916CFC", Offset = "0x1916CFC", VA = "0x1916CFC")]
	public void ToggleLogConsole()
	{
	}

	[Token(Token = "0x600210A")]
	[Address(RVA = "0x1916FB8", Offset = "0x1916FB8", VA = "0x1916FB8")]
	public void FilterLogByType(bool filterLogByType)
	{
	}

	[Token(Token = "0x600210B")]
	[Address(RVA = "0x19171D0", Offset = "0x19171D0", VA = "0x19171D0")]
	public bool GetFilterLogByType()
	{
		return default;
	}

	[Token(Token = "0x600210C")]
	[Address(RVA = "0x19171D8", Offset = "0x19171D8", VA = "0x19171D8")]
	private void OnLogMessageReceived(Debug.LogInfo logInfo)
	{
	}

	[Token(Token = "0x600210D")]
	[Address(RVA = "0x1916FE8", Offset = "0x1916FE8", VA = "0x1916FE8")]
	private void UpdateConsoleLog()
	{
	}

	[Token(Token = "0x600210E")]
	[Address(RVA = "0x1916BA4", Offset = "0x1916BA4", VA = "0x1916BA4")]
	private void ClearAllConsoleEntry()
	{
	}

	[Token(Token = "0x600210F")]
	[Address(RVA = "0x191733C", Offset = "0x191733C", VA = "0x191733C")]
	private void CreateNewFieldObject(Debug.LogInfo loginfo)
	{
	}

	[Token(Token = "0x6002110")]
	[Address(RVA = "0x1917688", Offset = "0x1917688", VA = "0x1917688")]
	private void SetTextProperty(FieldObjectData fieldObject)
	{
	}

	[Token(Token = "0x6002111")]
	[Address(RVA = "0x1917210", Offset = "0x1917210", VA = "0x1917210")]
	private bool IsLogObjectExist(int Id)
	{
		return default;
	}

	[Token(Token = "0x6002112")]
	[Address(RVA = "0x19171DC", Offset = "0x19171DC", VA = "0x19171DC")]
	private bool IsLogTypeUse(Debug.LogInfo logInfo)
	{
		return default;
	}
}
