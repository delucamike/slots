using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000217")]
public class CollectionMultipliersController : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000218")]
	public class CollectionItem
	{
		[Token(Token = "0x4000BC0")]
		[FieldOffset(Offset = "0x10")]
		public Animator CollectionObject;

		[Token(Token = "0x4000BC1")]
		[FieldOffset(Offset = "0x18")]
		public GameObject CollectionObjectVFX;

		[Token(Token = "0x4000BC2")]
		[FieldOffset(Offset = "0x20")]
		public string ActivationAnimationTrigger;

		[Token(Token = "0x4000BC3")]
		[FieldOffset(Offset = "0x28")]
		public string ActivationAnimationState;

		[Token(Token = "0x4000BC4")]
		[FieldOffset(Offset = "0x30")]
		public string DeactivationAnimationTrigger;

		[Token(Token = "0x4000BC5")]
		[FieldOffset(Offset = "0x38")]
		public string DeactivatedAnimationState;

		[Token(Token = "0x4000BC6")]
		[FieldOffset(Offset = "0x40")]
		public string BonusAnimationTrigger;

		[Token(Token = "0x4000BC7")]
		[FieldOffset(Offset = "0x48")]
		public string BonusAnimationState;

		[Token(Token = "0x4000BC8")]
		[FieldOffset(Offset = "0x50")]
		public RectTransform TargetForVFX;

		[Token(Token = "0x4000BC9")]
		[FieldOffset(Offset = "0x58")]
		public AnimationCurve CurveFromCellX;

		[Token(Token = "0x4000BCA")]
		[FieldOffset(Offset = "0x60")]
		public AnimationCurve CurveFromCellY;

		[Token(Token = "0x4000BCB")]
		[FieldOffset(Offset = "0x68")]
		[HideInInspector]
		public int NbSpinsActivated;

		[Token(Token = "0x6000D60")]
		[Address(RVA = "0xA78E84", Offset = "0xA78E84", VA = "0xA78E84")]
		public CollectionItem()
		{
		}
	}

	[Token(Token = "0x2000B2F")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x826B04", Offset = "0x826B04")]
	private sealed class _003CActivateCollectionItems_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003758")]
		[FieldOffset(Offset = "0x10")]
		internal bool forceAllActivations;

		[Token(Token = "0x4003759")]
		[FieldOffset(Offset = "0x18")]
		internal List<Transform> sources;

		[Token(Token = "0x400375A")]
		[FieldOffset(Offset = "0x20")]
		internal int _003CnbActivations_003E__0;

		[Token(Token = "0x400375B")]
		[FieldOffset(Offset = "0x28")]
		internal IEnumerator[] _003Croutines_003E__0;

		[Token(Token = "0x400375C")]
		[FieldOffset(Offset = "0x30")]
		internal CollectionMultipliersController _0024this;

		[Token(Token = "0x400375D")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x400375E")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x400375F")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x170009CD")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004C58")]
			[Address(RVA = "0xA783B0", Offset = "0xA783B0", VA = "0xA783B0", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009CE")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004C59")]
			[Address(RVA = "0xA783B8", Offset = "0xA783B8", VA = "0xA783B8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004C56")]
		[Address(RVA = "0xA76AEC", Offset = "0xA76AEC", VA = "0xA76AEC")]
		[DebuggerHidden]
		public _003CActivateCollectionItems_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6004C57")]
		[Address(RVA = "0xA77E0C", Offset = "0xA77E0C", VA = "0xA77E0C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004C5A")]
		[Address(RVA = "0xA783C0", Offset = "0xA783C0", VA = "0xA783C0", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004C5B")]
		[Address(RVA = "0xA783D4", Offset = "0xA783D4", VA = "0xA783D4", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6004C5C")]
		[Address(RVA = "0xA78438", Offset = "0xA78438", VA = "0xA78438")]
		internal bool _003C_003Em__0(CollectionItem item)
		{
			return default;
		}
	}

	[Token(Token = "0x2000B30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x826B64", Offset = "0x826B64")]
	private sealed class _003CActivateCollectionItem_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000B35")]
		private sealed class _003CActivateCollectionItem_003Ec__AnonStorey6
		{
			[Token(Token = "0x4003782")]
			[FieldOffset(Offset = "0x10")]
			internal bool targetReached;

			[Token(Token = "0x4003783")]
			[FieldOffset(Offset = "0x18")]
			internal _003CActivateCollectionItem_003Ec__Iterator1 _003C_003Ef__ref_00241;

			[Token(Token = "0x6004C7B")]
			[Address(RVA = "0xA77D68", Offset = "0xA77D68", VA = "0xA77D68")]
			public _003CActivateCollectionItem_003Ec__AnonStorey6()
			{
			}

			[Token(Token = "0x6004C7C")]
			[Address(RVA = "0xA77DF8", Offset = "0xA77DF8", VA = "0xA77DF8")]
			internal void _003C_003Em__0()
			{
			}

			[Token(Token = "0x6004C7D")]
			[Address(RVA = "0xA77E04", Offset = "0xA77E04", VA = "0xA77E04")]
			internal bool _003C_003Em__1()
			{
				return default;
			}
		}

		[Token(Token = "0x4003760")]
		[FieldOffset(Offset = "0x10")]
		internal GameObject _003CanticipationVFX_003E__1;

		[Token(Token = "0x4003761")]
		[FieldOffset(Offset = "0x18")]
		internal Transform source;

		[Token(Token = "0x4003762")]
		[FieldOffset(Offset = "0x20")]
		internal Vector3 _003CoriginalScale_003E__1;

		[Token(Token = "0x4003763")]
		[FieldOffset(Offset = "0x30")]
		internal GameObject _003Cvfx_003E__2;

		[Token(Token = "0x4003764")]
		[FieldOffset(Offset = "0x38")]
		internal MoveToTargetXAndY _003CmoveToTarget_003E__2;

		[Token(Token = "0x4003765")]
		[FieldOffset(Offset = "0x40")]
		internal CollectionItem pickedItem;

		[Token(Token = "0x4003766")]
		[FieldOffset(Offset = "0x48")]
		internal CollectionMultipliersController _0024this;

		[Token(Token = "0x4003767")]
		[FieldOffset(Offset = "0x50")]
		internal object _0024current;

		[Token(Token = "0x4003768")]
		[FieldOffset(Offset = "0x58")]
		internal bool _0024disposing;

		[Token(Token = "0x4003769")]
		[FieldOffset(Offset = "0x5C")]
		internal int _0024PC;

		[Token(Token = "0x400376A")]
		[FieldOffset(Offset = "0x60")]
		private _003CActivateCollectionItem_003Ec__AnonStorey6 _0024locvar0;

		[Token(Token = "0x170009CF")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004C5F")]
			[Address(RVA = "0xA77D70", Offset = "0xA77D70", VA = "0xA77D70", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009D0")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004C60")]
			[Address(RVA = "0xA77D78", Offset = "0xA77D78", VA = "0xA77D78", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004C5D")]
		[Address(RVA = "0xA76B94", Offset = "0xA76B94", VA = "0xA76B94")]
		[DebuggerHidden]
		public _003CActivateCollectionItem_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6004C5E")]
		[Address(RVA = "0xA77690", Offset = "0xA77690", VA = "0xA77690", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004C61")]
		[Address(RVA = "0xA77D80", Offset = "0xA77D80", VA = "0xA77D80", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004C62")]
		[Address(RVA = "0xA77D94", Offset = "0xA77D94", VA = "0xA77D94", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B31")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x826BC4", Offset = "0x826BC4")]
	private sealed class _003CActivateBonusAnimationOnCollectionItems_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400376B")]
		[FieldOffset(Offset = "0x10")]
		internal IEnumerator[] _003Croutines_003E__0;

		[Token(Token = "0x400376C")]
		[FieldOffset(Offset = "0x18")]
		internal CollectionMultipliersController _0024this;

		[Token(Token = "0x400376D")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x400376E")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x400376F")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x170009D1")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004C65")]
			[Address(RVA = "0xA77608", Offset = "0xA77608", VA = "0xA77608", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009D2")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004C66")]
			[Address(RVA = "0xA77610", Offset = "0xA77610", VA = "0xA77610", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004C63")]
		[Address(RVA = "0xA76C08", Offset = "0xA76C08", VA = "0xA76C08")]
		[DebuggerHidden]
		public _003CActivateBonusAnimationOnCollectionItems_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6004C64")]
		[Address(RVA = "0xA7732C", Offset = "0xA7732C", VA = "0xA7732C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004C67")]
		[Address(RVA = "0xA77618", Offset = "0xA77618", VA = "0xA77618", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004C68")]
		[Address(RVA = "0xA7762C", Offset = "0xA7762C", VA = "0xA7762C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B32")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x826C24", Offset = "0x826C24")]
	private sealed class _003CPlayBonusAnimationOnCollectionItem_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003770")]
		[FieldOffset(Offset = "0x10")]
		internal CollectionItem item;

		[Token(Token = "0x4003771")]
		[FieldOffset(Offset = "0x18")]
		internal Animator _003CanimatorItem_003E__0;

		[Token(Token = "0x4003772")]
		[FieldOffset(Offset = "0x20")]
		internal CollectionMultipliersController _0024this;

		[Token(Token = "0x4003773")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003774")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003775")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x170009D3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004C6B")]
			[Address(RVA = "0xA78DFC", Offset = "0xA78DFC", VA = "0xA78DFC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009D4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004C6C")]
			[Address(RVA = "0xA78E04", Offset = "0xA78E04", VA = "0xA78E04", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004C69")]
		[Address(RVA = "0xA76C9C", Offset = "0xA76C9C", VA = "0xA76C9C")]
		[DebuggerHidden]
		public _003CPlayBonusAnimationOnCollectionItem_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6004C6A")]
		[Address(RVA = "0xA78BA8", Offset = "0xA78BA8", VA = "0xA78BA8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004C6D")]
		[Address(RVA = "0xA78E0C", Offset = "0xA78E0C", VA = "0xA78E0C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004C6E")]
		[Address(RVA = "0xA78E20", Offset = "0xA78E20", VA = "0xA78E20", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B33")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x826C84", Offset = "0x826C84")]
	private sealed class _003CPlayActivationAnimationOnCollectionItem_003Ec__Iterator4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003776")]
		[FieldOffset(Offset = "0x10")]
		internal CollectionItem item;

		[Token(Token = "0x4003777")]
		[FieldOffset(Offset = "0x18")]
		internal Animator _003CanimatorItemVFX_003E__0;

		[Token(Token = "0x4003778")]
		[FieldOffset(Offset = "0x20")]
		internal CollectionMultipliersController _0024this;

		[Token(Token = "0x4003779")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x400377A")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x400377B")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x170009D5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004C71")]
			[Address(RVA = "0xA78B20", Offset = "0xA78B20", VA = "0xA78B20", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009D6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004C72")]
			[Address(RVA = "0xA78B28", Offset = "0xA78B28", VA = "0xA78B28", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004C6F")]
		[Address(RVA = "0xA76D30", Offset = "0xA76D30", VA = "0xA76D30")]
		[DebuggerHidden]
		public _003CPlayActivationAnimationOnCollectionItem_003Ec__Iterator4()
		{
		}

		[Token(Token = "0x6004C70")]
		[Address(RVA = "0xA788CC", Offset = "0xA788CC", VA = "0xA788CC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004C73")]
		[Address(RVA = "0xA78B30", Offset = "0xA78B30", VA = "0xA78B30", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004C74")]
		[Address(RVA = "0xA78B44", Offset = "0xA78B44", VA = "0xA78B44", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000B34")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x826CE4", Offset = "0x826CE4")]
	private sealed class _003CDeactivateItem_003Ec__Iterator5 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400377C")]
		[FieldOffset(Offset = "0x10")]
		internal CollectionItem item;

		[Token(Token = "0x400377D")]
		[FieldOffset(Offset = "0x18")]
		internal Animator _003CanimatorItem_003E__0;

		[Token(Token = "0x400377E")]
		[FieldOffset(Offset = "0x20")]
		internal CollectionMultipliersController _0024this;

		[Token(Token = "0x400377F")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003780")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003781")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x170009D7")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6004C77")]
			[Address(RVA = "0xA78844", Offset = "0xA78844", VA = "0xA78844", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170009D8")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6004C78")]
			[Address(RVA = "0xA7884C", Offset = "0xA7884C", VA = "0xA7884C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6004C75")]
		[Address(RVA = "0xA771C0", Offset = "0xA771C0", VA = "0xA771C0")]
		[DebuggerHidden]
		public _003CDeactivateItem_003Ec__Iterator5()
		{
		}

		[Token(Token = "0x6004C76")]
		[Address(RVA = "0xA78568", Offset = "0xA78568", VA = "0xA78568", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6004C79")]
		[Address(RVA = "0xA78854", Offset = "0xA78854", VA = "0xA78854", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6004C7A")]
		[Address(RVA = "0xA78868", Offset = "0xA78868", VA = "0xA78868", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4000BB3")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private List<CollectionItem> _items;

	[Token(Token = "0x4000BB4")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Text[] _prizesJackpot;

	[Token(Token = "0x4000BB5")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private GameObject _prefabVfxTrail;

	[Token(Token = "0x4000BB6")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private GameObject _prefabVfxAnticipation;

	[Token(Token = "0x4000BB7")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private GameObject _bonusActivationVFX;

	[Token(Token = "0x4000BB8")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private int _spinsBeforeDeactivateItem;

	[Token(Token = "0x4000BB9")]
	[FieldOffset(Offset = "0x44")]
	[SerializeField]
	private int _maxItemsActivationsPerSpin;

	[Token(Token = "0x4000BBA")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private float _delayBetweenAnticipationAndTrail;

	[Token(Token = "0x4000BBB")]
	[FieldOffset(Offset = "0x4C")]
	[SerializeField]
	private float _delayBeforeTrailDisappearance;

	[Token(Token = "0x4000BBC")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private float _delayBeforeAnticipationDisappearance;

	[Token(Token = "0x4000BBD")]
	[FieldOffset(Offset = "0x58")]
	private Queue<GameObject> _vfxTrailPool;

	[Token(Token = "0x4000BBE")]
	[FieldOffset(Offset = "0x60")]
	private Queue<GameObject> _vfxAnticipationPool;

	[Token(Token = "0x4000BBF")]
	[FieldOffset(Offset = "0x68")]
	private List<int> _itemsIndexesActivatedInSpin;

	[Token(Token = "0x6000D51")]
	[Address(RVA = "0xA766D0", Offset = "0xA766D0", VA = "0xA766D0")]
	public CollectionMultipliersController()
	{
	}

	[Token(Token = "0x6000D52")]
	[Address(RVA = "0xA767A4", Offset = "0xA767A4", VA = "0xA767A4")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000D53")]
	[Address(RVA = "0xA767CC", Offset = "0xA767CC", VA = "0xA767CC")]
	private void ClearPool(Queue<GameObject> pool)
	{
	}

	[Token(Token = "0x6000D54")]
	[Address(RVA = "0xA7692C", Offset = "0xA7692C", VA = "0xA7692C")]
	public void ShowMultiplierPrizes(List<long> prizesJackpot)
	{
	}

	[Token(Token = "0x6000D55")]
	[Address(RVA = "0xA76A44", Offset = "0xA76A44", VA = "0xA76A44")]
	[DebuggerHidden]
	public IEnumerator ActivateCollectionItems(List<Transform> sources, bool forceAllActivations)
	{
		return null;
	}

	[Token(Token = "0x6000D56")]
	[Address(RVA = "0xA76AF4", Offset = "0xA76AF4", VA = "0xA76AF4")]
	[DebuggerHidden]
	private IEnumerator ActivateCollectionItem(CollectionItem pickedItem, Transform source)
	{
		return null;
	}

	[Token(Token = "0x6000D57")]
	[Address(RVA = "0xA76B9C", Offset = "0xA76B9C", VA = "0xA76B9C")]
	[DebuggerHidden]
	public IEnumerator ActivateBonusAnimationOnCollectionItems()
	{
		return null;
	}

	[Token(Token = "0x6000D58")]
	[Address(RVA = "0xA76C10", Offset = "0xA76C10", VA = "0xA76C10")]
	[DebuggerHidden]
	private IEnumerator PlayBonusAnimationOnCollectionItem(CollectionItem item)
	{
		return null;
	}

	[Token(Token = "0x6000D59")]
	[Address(RVA = "0xA76CA4", Offset = "0xA76CA4", VA = "0xA76CA4")]
	[DebuggerHidden]
	private IEnumerator PlayActivationAnimationOnCollectionItem(CollectionItem item)
	{
		return null;
	}

	[Token(Token = "0x6000D5A")]
	[Address(RVA = "0xA76D38", Offset = "0xA76D38", VA = "0xA76D38")]
	private void ResetTriggersOnCollectionItem(CollectionItem item, Animator animatorItem)
	{
	}

	[Token(Token = "0x6000D5B")]
	[Address(RVA = "0xA76DE8", Offset = "0xA76DE8", VA = "0xA76DE8")]
	public void DeactivateAllItems()
	{
	}

	[Token(Token = "0x6000D5C")]
	[Address(RVA = "0xA7700C", Offset = "0xA7700C", VA = "0xA7700C")]
	public void CheckToDeactivateItems()
	{
	}

	[Token(Token = "0x6000D5D")]
	[Address(RVA = "0xA76F80", Offset = "0xA76F80", VA = "0xA76F80")]
	[DebuggerHidden]
	private IEnumerator DeactivateItem(CollectionItem item)
	{
		return null;
	}

	[Token(Token = "0x6000D5E")]
	[Address(RVA = "0xA771C8", Offset = "0xA771C8", VA = "0xA771C8")]
	private void PoolVFX(Queue<GameObject> pool, GameObject vfx)
	{
	}

	[Token(Token = "0x6000D5F")]
	[Address(RVA = "0xA77248", Offset = "0xA77248", VA = "0xA77248")]
	private GameObject UnpoolVFX(Queue<GameObject> pool, GameObject prefab)
	{
		return null;
	}
}
