using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr.ResourceManager;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200049D")]
[AttributeAttribute(Name = "RequireComponent", RVA = "0x83FA00", Offset = "0x83FA00")]
public class SkinnableElement : SkinnableElementBase<SkinnableElement.Skin>
{
	[Serializable]
	[Token(Token = "0x200049E")]
	public class Skin
	{
		[Token(Token = "0x4001C74")]
		[FieldOffset(Offset = "0x10")]
		public string Name;

		[Token(Token = "0x4001C75")]
		[FieldOffset(Offset = "0x18")]
		[AttributeAttribute(Name = "SoftReferenceAttribute", RVA = "0x83FAD0", Offset = "0x83FAD0")]
		public SoftReference Prefab;

		[Token(Token = "0x6001CFC")]
		[Address(RVA = "0x1881EA8", Offset = "0x1881EA8", VA = "0x1881EA8")]
		public Skin()
		{
		}
	}

	[Token(Token = "0x2000D7A")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83FB44", Offset = "0x83FB44")]
	private sealed class _003CTryLoadSkin_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400438D")]
		[FieldOffset(Offset = "0x10")]
		internal SoftReference.ResourceAsyncRequest _003Crequest_003E__0;

		[Token(Token = "0x400438E")]
		[FieldOffset(Offset = "0x18")]
		internal Skin currentSkin;

		[Token(Token = "0x400438F")]
		[FieldOffset(Offset = "0x20")]
		internal GameObject _003CnewSkinPrefab_003E__0;

		[Token(Token = "0x4004390")]
		[FieldOffset(Offset = "0x28")]
		internal SkinnableElement _0024this;

		[Token(Token = "0x4004391")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4004392")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4004393")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000D01")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60057A6")]
			[Address(RVA = "0x1881E20", Offset = "0x1881E20", VA = "0x1881E20", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D02")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60057A7")]
			[Address(RVA = "0x1881E28", Offset = "0x1881E28", VA = "0x1881E28", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60057A4")]
		[Address(RVA = "0x1881830", Offset = "0x1881830", VA = "0x1881830")]
		[DebuggerHidden]
		public _003CTryLoadSkin_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60057A5")]
		[Address(RVA = "0x1881948", Offset = "0x1881948", VA = "0x1881948", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60057A8")]
		[Address(RVA = "0x1881E30", Offset = "0x1881E30", VA = "0x1881E30", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60057A9")]
		[Address(RVA = "0x1881E44", Offset = "0x1881E44", VA = "0x1881E44", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001C70")]
	[FieldOffset(Offset = "0x30")]
	public bool AlwaysDeletePreviousSkin;

	[Token(Token = "0x4001C71")]
	[FieldOffset(Offset = "0x38")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83FA64", Offset = "0x83FA64")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x83FA64", Offset = "0x83FA64")]
	private Action<GameObject> m_OnNewSkinLoaded;

	[Token(Token = "0x4001C72")]
	[FieldOffset(Offset = "0x40")]
	protected PrefabSpawner _prefabSpawner;

	[Token(Token = "0x4001C73")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83FAA0", Offset = "0x83FAA0")]
	private static Predicate<Skin> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x140000C8")]
	public event Action<GameObject> OnNewSkinLoaded
	{
		[Token(Token = "0x6001CF5")]
		[Address(RVA = "0x1880CA8", Offset = "0x1880CA8", VA = "0x1880CA8")]
		add
		{
		}
		[Token(Token = "0x6001CF6")]
		[Address(RVA = "0x1880E70", Offset = "0x1880E70", VA = "0x1880E70")]
		remove
		{
		}
	}

	[Token(Token = "0x6001CF4")]
	[Address(RVA = "0x1881498", Offset = "0x1881498", VA = "0x1881498")]
	public SkinnableElement()
	{
	}

	[Token(Token = "0x6001CF7")]
	[Address(RVA = "0x18814E8", Offset = "0x18814E8", VA = "0x18814E8", Slot = "9")]
	protected virtual void Awake()
	{
	}

	[Token(Token = "0x6001CF8")]
	[Address(RVA = "0x1881540", Offset = "0x1881540", VA = "0x1881540", Slot = "6")]
	protected override void PrepareForLoading()
	{
	}

	[Token(Token = "0x6001CF9")]
	[Address(RVA = "0x188163C", Offset = "0x188163C", VA = "0x188163C", Slot = "7")]
	protected override Skin GetSkinByName(string name)
	{
		return null;
	}

	[Token(Token = "0x6001CFA")]
	[Address(RVA = "0x18817A4", Offset = "0x18817A4", VA = "0x18817A4", Slot = "8")]
	[DebuggerHidden]
	protected override IEnumerator TryLoadSkin(Skin currentSkin)
	{
		return null;
	}

	[Token(Token = "0x6001CFB")]
	[Address(RVA = "0x1881838", Offset = "0x1881838", VA = "0x1881838")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x83FAC0", Offset = "0x83FAC0")]
	private static bool _003CGetSkinByName_003Em__0(Skin s)
	{
		return default;
	}
}
