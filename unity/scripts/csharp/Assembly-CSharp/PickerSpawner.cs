using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002A5")]
public class PickerSpawner : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20002A6")]
	public class PickerParents
	{
		[Token(Token = "0x4000FA0")]
		[FieldOffset(Offset = "0x10")]
		public RectTransform StartParent;

		[Token(Token = "0x4000FA1")]
		[FieldOffset(Offset = "0x18")]
		public RectTransform TargetParent;

		[Token(Token = "0x4000FA2")]
		[FieldOffset(Offset = "0x20")]
		public float DelayStart;

		[Token(Token = "0x4000FA3")]
		[FieldOffset(Offset = "0x24")]
		public float DelayBetweenSpawns;

		[NonSerialized]
		[Token(Token = "0x4000FA4")]
		[FieldOffset(Offset = "0x28")]
		public float ElapsedTime;

		[NonSerialized]
		[Token(Token = "0x4000FA5")]
		[FieldOffset(Offset = "0x2C")]
		public bool HasStarted;

		[Token(Token = "0x600108A")]
		[Address(RVA = "0x1874290", Offset = "0x1874290", VA = "0x1874290")]
		public PickerParents()
		{
		}
	}

	[Token(Token = "0x20002A7")]
	public delegate void OnPickerDoneDelegate(string name, GameObject choice);

	[Token(Token = "0x4000F9A")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private GameObjectPool _pickersPool;

	[Token(Token = "0x4000F9B")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private PickerParents[] _pickersParents;

	[Token(Token = "0x4000F9C")]
	[FieldOffset(Offset = "0x28")]
	private bool _spawning;

	[Token(Token = "0x4000F9D")]
	[FieldOffset(Offset = "0x30")]
	private OnPickerDoneDelegate _onPickerSelected;

	[Token(Token = "0x4000F9E")]
	[FieldOffset(Offset = "0x38")]
	private Dictionary<string, List<GameObject>> _spawnedPickers;

	[Token(Token = "0x4000F9F")]
	[FieldOffset(Offset = "0x40")]
	private string _previousPickerName;

	[Token(Token = "0x600107F")]
	[Address(RVA = "0x1872BF4", Offset = "0x1872BF4", VA = "0x1872BF4")]
	public PickerSpawner()
	{
	}

	[Token(Token = "0x6001080")]
	[Address(RVA = "0x1872BFC", Offset = "0x1872BFC", VA = "0x1872BFC")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001081")]
	[Address(RVA = "0x1872C64", Offset = "0x1872C64", VA = "0x1872C64")]
	private void Update()
	{
	}

	[Token(Token = "0x6001082")]
	[Address(RVA = "0x18731FC", Offset = "0x18731FC", VA = "0x18731FC")]
	public void StartSpawn(OnPickerDoneDelegate pickerSelectionCallback)
	{
	}

	[Token(Token = "0x6001083")]
	[Address(RVA = "0x187320C", Offset = "0x187320C", VA = "0x187320C")]
	public void SpawnSingleNewPicker(OnPickerDoneDelegate pickerSelectionCallback)
	{
	}

	[Token(Token = "0x6001084")]
	[Address(RVA = "0x187377C", Offset = "0x187377C", VA = "0x187377C")]
	public void EndSpawn()
	{
	}

	[Token(Token = "0x6001085")]
	[Address(RVA = "0x1873784", Offset = "0x1873784", VA = "0x1873784")]
	public void UnspawnAllPickers()
	{
	}

	[Token(Token = "0x6001086")]
	[Address(RVA = "0x1873A00", Offset = "0x1873A00", VA = "0x1873A00")]
	public void UnspawnPicker(string name, GameObject picker, bool removeFromSave = true)
	{
	}

	[Token(Token = "0x6001087")]
	[Address(RVA = "0x1872D84", Offset = "0x1872D84", VA = "0x1872D84")]
	private void SpawnPicker(PickerParents pickerParent)
	{
	}

	[Token(Token = "0x6001088")]
	[Address(RVA = "0x1873258", Offset = "0x1873258", VA = "0x1873258")]
	private void SpawnPickerDifferentThanPrevious(PickerParents pickerParent)
	{
	}

	[Token(Token = "0x6001089")]
	[Address(RVA = "0x1873C00", Offset = "0x1873C00", VA = "0x1873C00")]
	private void OnPickSelected(string name, GameObject picker)
	{
	}
}
