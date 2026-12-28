using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20007A3")]
[ExecuteInEditMode]
public class UIStateController : MonoBehaviour
{
	[Token(Token = "0x20007A4")]
	private class UIFlagImpl : UIFlag
	{
		[Token(Token = "0x4002802")]
		[FieldOffset(Offset = "0x20")]
		private readonly List<GameObject> _objects;

		[Token(Token = "0x1700047B")]
		[field: Token(Token = "0x4002800")]
		[field: FieldOffset(Offset = "0x10")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84AA2C", Offset = "0x84AA2C")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84AA2C", Offset = "0x84AA2C")]
		public string Name
		{
			[Token(Token = "0x6002BAD")]
			[Address(RVA = "0x8E55F4", Offset = "0x8E55F4", VA = "0x8E55F4", Slot = "4")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84AAA4", Offset = "0x84AAA4")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002BAE")]
			[Address(RVA = "0x8E5B30", Offset = "0x8E5B30", VA = "0x8E5B30")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84AAB4", Offset = "0x84AAB4")]
			private set
			{
			}
		}

		[Token(Token = "0x1700047C")]
		[field: Token(Token = "0x4002801")]
		[field: FieldOffset(Offset = "0x18")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84AA68", Offset = "0x84AA68")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84AA68", Offset = "0x84AA68")]
		public bool Active
		{
			[Token(Token = "0x6002BAF")]
			[Address(RVA = "0x8E5B38", Offset = "0x8E5B38", VA = "0x8E5B38", Slot = "6")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84AAC4", Offset = "0x84AAC4")]
			get
			{
				return default;
			}
			[Token(Token = "0x6002BB0")]
			[Address(RVA = "0x8E5B40", Offset = "0x8E5B40", VA = "0x8E5B40")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84AAD4", Offset = "0x84AAD4")]
			private set
			{
			}
		}

		[Token(Token = "0x1700047D")]
		public IEnumerable<GameObject> Objects
		{
			[Token(Token = "0x6002BB1")]
			[Address(RVA = "0x8E5B4C", Offset = "0x8E5B4C", VA = "0x8E5B4C", Slot = "5")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6002BAC")]
		[Address(RVA = "0x8E4860", Offset = "0x8E4860", VA = "0x8E4860")]
		public UIFlagImpl(string name)
		{
		}

		[Token(Token = "0x6002BB2")]
		[Address(RVA = "0x8E5BD8", Offset = "0x8E5BD8", VA = "0x8E5BD8", Slot = "7")]
		public void Activate(bool activate)
		{
		}

		[Token(Token = "0x6002BB3")]
		[Address(RVA = "0x8E4C24", Offset = "0x8E4C24", VA = "0x8E4C24")]
		public void AddObject(GameObject go)
		{
		}
	}

	[Token(Token = "0x20007A7")]
	private class UIStateGroupImpl : UIStateGroup
	{
		[Token(Token = "0x4002805")]
		[FieldOffset(Offset = "0x20")]
		private readonly List<UIStateImpl> _states;

		[Token(Token = "0x17000484")]
		[field: Token(Token = "0x4002803")]
		[field: FieldOffset(Offset = "0x10")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84AB64", Offset = "0x84AB64")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84AB64", Offset = "0x84AB64")]
		public string Name
		{
			[Token(Token = "0x6002BBD")]
			[Address(RVA = "0x8E55EC", Offset = "0x8E55EC", VA = "0x8E55EC", Slot = "4")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84ABDC", Offset = "0x84ABDC")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002BBE")]
			[Address(RVA = "0x8E5EFC", Offset = "0x8E5EFC", VA = "0x8E5EFC")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84ABEC", Offset = "0x84ABEC")]
			private set
			{
			}
		}

		[Token(Token = "0x17000485")]
		public IEnumerable<UIState> States
		{
			[Token(Token = "0x6002BBF")]
			[Address(RVA = "0x8E5F04", Offset = "0x8E5F04", VA = "0x8E5F04", Slot = "5")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000486")]
		[field: Token(Token = "0x4002804")]
		[field: FieldOffset(Offset = "0x18")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84ABA0", Offset = "0x84ABA0")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84ABA0", Offset = "0x84ABA0")]
		public UIState ActiveState
		{
			[Token(Token = "0x6002BC0")]
			[Address(RVA = "0x8E5F90", Offset = "0x8E5F90", VA = "0x8E5F90", Slot = "6")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84ABFC", Offset = "0x84ABFC")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002BC1")]
			[Address(RVA = "0x8E5F98", Offset = "0x8E5F98", VA = "0x8E5F98")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84AC0C", Offset = "0x84AC0C")]
			set
			{
			}
		}

		[Token(Token = "0x6002BBC")]
		[Address(RVA = "0x8E4544", Offset = "0x8E4544", VA = "0x8E4544")]
		public UIStateGroupImpl(string name)
		{
		}

		[Token(Token = "0x6002BC2")]
		[Address(RVA = "0x8E5FA0", Offset = "0x8E5FA0", VA = "0x8E5FA0", Slot = "7")]
		public UIState GetState(string name)
		{
			return null;
		}

		[Token(Token = "0x6002BC3")]
		[Address(RVA = "0x8E60F0", Offset = "0x8E60F0", VA = "0x8E60F0")]
		public UIStateImpl AddState(string name)
		{
			return null;
		}

		[Token(Token = "0x6002BC4")]
		[Address(RVA = "0x8E4C90", Offset = "0x8E4C90", VA = "0x8E4C90")]
		public UIStateImpl TouchState(string name)
		{
			return null;
		}

		[Token(Token = "0x6002BC5")]
		[Address(RVA = "0x8E620C", Offset = "0x8E620C", VA = "0x8E620C")]
		private void RemoveState(UIStateImpl state)
		{
		}
	}

	[Token(Token = "0x20007A8")]
	private class UIStateImpl : UIState
	{
		[Token(Token = "0x4002807")]
		[FieldOffset(Offset = "0x18")]
		private UIStateGroupImpl _group;

		[Token(Token = "0x4002808")]
		[FieldOffset(Offset = "0x20")]
		private readonly List<GameObject> _objects;

		[Token(Token = "0x17000487")]
		[field: Token(Token = "0x4002806")]
		[field: FieldOffset(Offset = "0x10")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84AC9C", Offset = "0x84AC9C")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84AC9C", Offset = "0x84AC9C")]
		public string Name
		{
			[Token(Token = "0x6002BC7")]
			[Address(RVA = "0x8E60E8", Offset = "0x8E60E8", VA = "0x8E60E8", Slot = "5")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84ACD8", Offset = "0x84ACD8")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002BC8")]
			[Address(RVA = "0x8E64C8", Offset = "0x8E64C8", VA = "0x8E64C8")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84ACE8", Offset = "0x84ACE8")]
			private set
			{
			}
		}

		[Token(Token = "0x17000488")]
		public IEnumerable<GameObject> Objects
		{
			[Token(Token = "0x6002BC9")]
			[Address(RVA = "0x8E64D0", Offset = "0x8E64D0", VA = "0x8E64D0", Slot = "6")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000489")]
		public UIStateGroup Group
		{
			[Token(Token = "0x6002BCA")]
			[Address(RVA = "0x8E655C", Offset = "0x8E655C", VA = "0x8E655C", Slot = "4")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6002BC6")]
		[Address(RVA = "0x8E6184", Offset = "0x8E6184", VA = "0x8E6184")]
		public UIStateImpl(UIStateGroupImpl group, string name)
		{
		}

		[Token(Token = "0x6002BCB")]
		[Address(RVA = "0x8E5340", Offset = "0x8E5340", VA = "0x8E5340")]
		public void ActivateState(bool activate)
		{
		}

		[Token(Token = "0x6002BCC")]
		[Address(RVA = "0x8E4D4C", Offset = "0x8E4D4C", VA = "0x8E4D4C")]
		public void Add(GameObject go)
		{
		}

		[Token(Token = "0x6002BCD")]
		[Address(RVA = "0x8E6564", Offset = "0x8E6564", VA = "0x8E6564")]
		public void Remove(GameObject go)
		{
		}

		[Token(Token = "0x6002BCE")]
		[Address(RVA = "0x8E65D0", Offset = "0x8E65D0", VA = "0x8E65D0", Slot = "7")]
		public void Activate()
		{
		}
	}

	[Token(Token = "0x40027FC")]
	[FieldOffset(Offset = "0x18")]
	private readonly List<UIStateGroupImpl> _stateGroups;

	[Token(Token = "0x40027FD")]
	[FieldOffset(Offset = "0x20")]
	private readonly List<UIFlagImpl> _flags;

	[Token(Token = "0x40027FE")]
	[FieldOffset(Offset = "0x28")]
	private readonly List<Action> _preparedStates;

	[Token(Token = "0x40027FF")]
	[FieldOffset(Offset = "0x30")]
	private bool _enabled;

	[Token(Token = "0x17000477")]
	public int NumStateGroups
	{
		[Token(Token = "0x6002B9B")]
		[Address(RVA = "0x8E3DB0", Offset = "0x8E3DB0", VA = "0x8E3DB0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000478")]
	public IEnumerable<UIStateGroup> StateGroups
	{
		[Token(Token = "0x6002B9C")]
		[Address(RVA = "0x8E3E0C", Offset = "0x8E3E0C", VA = "0x8E3E0C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000479")]
	public int NumFlags
	{
		[Token(Token = "0x6002B9D")]
		[Address(RVA = "0x8E3E98", Offset = "0x8E3E98", VA = "0x8E3E98")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700047A")]
	public IEnumerable<UIFlag> Flags
	{
		[Token(Token = "0x6002B9E")]
		[Address(RVA = "0x8E3EF4", Offset = "0x8E3EF4", VA = "0x8E3EF4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002B9A")]
	[Address(RVA = "0x8E3CF0", Offset = "0x8E3CF0", VA = "0x8E3CF0")]
	public UIStateController()
	{
	}

	[Token(Token = "0x6002B9F")]
	[Address(RVA = "0x8E3F80", Offset = "0x8E3F80", VA = "0x8E3F80")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6002BA0")]
	[Address(RVA = "0x8E4490", Offset = "0x8E4490", VA = "0x8E4490")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6002BA1")]
	[Address(RVA = "0x8E4498", Offset = "0x8E4498", VA = "0x8E4498")]
	private UIStateGroupImpl AddStateGroup(string name)
	{
		return null;
	}

	[Token(Token = "0x6002BA2")]
	[Address(RVA = "0x8E45C8", Offset = "0x8E45C8", VA = "0x8E45C8")]
	private UIStateGroupImpl TouchStateGroup(string name)
	{
		return null;
	}

	[Token(Token = "0x6002BA3")]
	[Address(RVA = "0x8E47D0", Offset = "0x8E47D0", VA = "0x8E47D0")]
	private UIFlagImpl AddFlag(string name)
	{
		return null;
	}

	[Token(Token = "0x6002BA4")]
	[Address(RVA = "0x8E48E4", Offset = "0x8E48E4", VA = "0x8E48E4")]
	private UIFlagImpl TouchFlag(string name)
	{
		return null;
	}

	[Token(Token = "0x6002BA5")]
	[Address(RVA = "0x8E4070", Offset = "0x8E4070", VA = "0x8E4070")]
	private void Clear()
	{
	}

	[Token(Token = "0x6002BA6")]
	[Address(RVA = "0x8E40EC", Offset = "0x8E40EC", VA = "0x8E40EC")]
	private void FindStateGroupsAndFlags()
	{
	}

	[Token(Token = "0x6002BA7")]
	[Address(RVA = "0x8E4AD4", Offset = "0x8E4AD4", VA = "0x8E4AD4")]
	private void AddStates(UIStateGroupImpl group, Transform parent)
	{
	}

	[Token(Token = "0x6002BA8")]
	[Address(RVA = "0x8E4DB8", Offset = "0x8E4DB8", VA = "0x8E4DB8")]
	public void SetState(string groupName, string stateName, bool isAcceptingNullStates = false)
	{
	}

	[Token(Token = "0x6002BA9")]
	[Address(RVA = "0x8E5410", Offset = "0x8E5410", VA = "0x8E5410")]
	public void SetFlag(string flagName, bool value, bool isAcceptingNullFlags = false)
	{
	}

	[Token(Token = "0x6002BAA")]
	[Address(RVA = "0x8E4688", Offset = "0x8E4688", VA = "0x8E4688")]
	public UIStateGroup GetStateGroup(string name)
	{
		return null;
	}

	[Token(Token = "0x6002BAB")]
	[Address(RVA = "0x8E498C", Offset = "0x8E498C", VA = "0x8E498C")]
	public UIFlag GetFlag(string name)
	{
		return null;
	}
}
