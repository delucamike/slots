using System.Collections;
using System.Collections.Generic;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200049F")]
public abstract class SkinnableElementBase<T> : MonoBehaviour
{
	[Token(Token = "0x4001C76")]
	[FieldOffset(Offset = "0x0")]
	[Attribute(Name = "TooltipAttribute", RVA = "0x83FBA4", Offset = "0x83FBA4")]
	[SerializeField]
	private bool _ignoreSkinUpdate;

	[Token(Token = "0x4001C77")]
	[FieldOffset(Offset = "0x0")]
	public List<T> Skins;

	[Token(Token = "0x4001C78")]
	[FieldOffset(Offset = "0x0")]
	private SimpleRoutine _routine;

	[Token(Token = "0x6001CFD")]
	protected SkinnableElementBase()
	{
	}

	[Token(Token = "0x6001CFE")]
	protected virtual void Start()
	{
	}

	[Token(Token = "0x6001CFF")]
	protected virtual void OnDestroy()
	{
	}

	[Token(Token = "0x6001D00")]
	protected void TryLoadCurrentSkin()
	{
	}

	[Token(Token = "0x6001D01")]
	protected void TryLoadDefaultSkin()
	{
	}

	[Token(Token = "0x6001D02")]
	protected virtual void PrepareForLoading()
	{
	}

	[Token(Token = "0x6001D03")]
	protected abstract T GetSkinByName(string skinName);

	[Token(Token = "0x6001D04")]
	protected abstract IEnumerator TryLoadSkin(T skin);
}
