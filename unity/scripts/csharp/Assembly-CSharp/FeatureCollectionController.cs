using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Token(Token = "0x20003DD")]
public class FeatureCollectionController : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20003DE")]
	public class FeatureUI
	{
		[Serializable]
		[Token(Token = "0x20003DF")]
		public struct ImageModifier
		{
			[Token(Token = "0x4001703")]
			[FieldOffset(Offset = "0x0")]
			public Image ImageToModify;

			[Token(Token = "0x4001704")]
			[FieldOffset(Offset = "0x8")]
			public Color OriginalColor;

			[Token(Token = "0x4001705")]
			[FieldOffset(Offset = "0x18")]
			public Color ModifiedColor;
		}

		[Serializable]
		[Token(Token = "0x20003E0")]
		public struct EffectModifier
		{
			[Token(Token = "0x4001706")]
			[FieldOffset(Offset = "0x0")]
			public GameObject Effect;

			[Token(Token = "0x4001707")]
			[FieldOffset(Offset = "0x8")]
			public bool ActiveState;
		}

		[Token(Token = "0x40016F8")]
		[FieldOffset(Offset = "0x10")]
		public FeatureCollectionHandler.Feature.Type Type;

		[Token(Token = "0x40016F9")]
		[FieldOffset(Offset = "0x18")]
		public GameObject[] Levels;

		[Token(Token = "0x40016FA")]
		[FieldOffset(Offset = "0x20")]
		public Text PickResult;

		[Token(Token = "0x40016FB")]
		[FieldOffset(Offset = "0x28")]
		public ImageModifier[] GreyOutModifiers;

		[Token(Token = "0x40016FC")]
		[FieldOffset(Offset = "0x30")]
		public EffectModifier[] GryOutEffects;

		[Token(Token = "0x40016FD")]
		[FieldOffset(Offset = "0x38")]
		[AttributeAttribute(Name = "HeaderAttribute", RVA = "0x837E24", Offset = "0x837E24")]
		public string IntroAnimName;

		[Token(Token = "0x40016FE")]
		[FieldOffset(Offset = "0x40")]
		public string OutroAnimName;

		[Token(Token = "0x40016FF")]
		[FieldOffset(Offset = "0x48")]
		public string OutroFreeSpinAnimName;

		[Token(Token = "0x4001700")]
		[FieldOffset(Offset = "0x50")]
		public UnityEvent OnIntroAnimStarted;

		[Token(Token = "0x4001701")]
		[FieldOffset(Offset = "0x58")]
		public UnityEvent OnOutroAnimStarted;

		[Token(Token = "0x4001702")]
		[FieldOffset(Offset = "0x60")]
		public UnityEvent OnOutroFreeSpinAnimStarted;

		[Token(Token = "0x6001837")]
		[Address(RVA = "0xA0A3DC", Offset = "0xA0A3DC", VA = "0xA0A3DC")]
		public FeatureUI()
		{
		}

		[Token(Token = "0x6001838")]
		[Address(RVA = "0xA09020", Offset = "0xA09020", VA = "0xA09020")]
		public void Enable()
		{
		}

		[Token(Token = "0x6001839")]
		[Address(RVA = "0xA09144", Offset = "0xA09144", VA = "0xA09144")]
		public void Disable()
		{
		}
	}

	[Token(Token = "0x2000CD8")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x837E7C", Offset = "0x837E7C")]
	private sealed class _003CPlayIntroAnimation_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000CDC")]
		private sealed class _003CPlayIntroAnimation_003Ec__AnonStorey5
		{
			[Token(Token = "0x4004046")]
			[FieldOffset(Offset = "0x10")]
			internal FeatureCollectionHandler.Feature.Type featureType;

			[Token(Token = "0x4004047")]
			[FieldOffset(Offset = "0x18")]
			internal _003CPlayIntroAnimation_003Ec__Iterator0 _003C_003Ef__ref_00240;

			[Token(Token = "0x6005476")]
			[Address(RVA = "0xA09FD4", Offset = "0xA09FD4", VA = "0xA09FD4")]
			public _003CPlayIntroAnimation_003Ec__AnonStorey5()
			{
			}

			[Token(Token = "0x6005477")]
			[Address(RVA = "0xA0A064", Offset = "0xA0A064", VA = "0xA0A064")]
			internal bool _003C_003Em__0(FeatureUI x)
			{
				return default;
			}
		}

		[Token(Token = "0x400402B")]
		[FieldOffset(Offset = "0x10")]
		internal FeatureCollectionHandler.Feature.Type featureType;

		[Token(Token = "0x400402C")]
		[FieldOffset(Offset = "0x18")]
		internal FeatureUI _003Cfeature_003E__0;

		[Token(Token = "0x400402D")]
		[FieldOffset(Offset = "0x20")]
		internal FeatureCollectionController _0024this;

		[Token(Token = "0x400402E")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x400402F")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4004030")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x4004031")]
		[FieldOffset(Offset = "0x38")]
		private _003CPlayIntroAnimation_003Ec__AnonStorey5 _0024locvar0;

		[Token(Token = "0x17000C11")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005464")]
			[Address(RVA = "0xA09FDC", Offset = "0xA09FDC", VA = "0xA09FDC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C12")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005465")]
			[Address(RVA = "0xA09FE4", Offset = "0xA09FE4", VA = "0xA09FE4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005462")]
		[Address(RVA = "0xA08DA8", Offset = "0xA08DA8", VA = "0xA08DA8")]
		[DebuggerHidden]
		public _003CPlayIntroAnimation_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005463")]
		[Address(RVA = "0xA09D64", Offset = "0xA09D64", VA = "0xA09D64", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005466")]
		[Address(RVA = "0xA09FEC", Offset = "0xA09FEC", VA = "0xA09FEC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005467")]
		[Address(RVA = "0xA0A000", Offset = "0xA0A000", VA = "0xA0A000", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000CD9")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x837EDC", Offset = "0x837EDC")]
	private sealed class _003CPlayOutroAnimation_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000CDD")]
		private sealed class _003CPlayOutroAnimation_003Ec__AnonStorey6
		{
			[Token(Token = "0x4004048")]
			[FieldOffset(Offset = "0x10")]
			internal FeatureCollectionHandler.Feature.Type featureType;

			[Token(Token = "0x4004049")]
			[FieldOffset(Offset = "0x18")]
			internal _003CPlayOutroAnimation_003Ec__Iterator1 _003C_003Ef__ref_00241;

			[Token(Token = "0x6005478")]
			[Address(RVA = "0xA0A2A4", Offset = "0xA0A2A4", VA = "0xA0A2A4")]
			public _003CPlayOutroAnimation_003Ec__AnonStorey6()
			{
			}

			[Token(Token = "0x6005479")]
			[Address(RVA = "0xA0A334", Offset = "0xA0A334", VA = "0xA0A334")]
			internal bool _003C_003Em__0(FeatureUI x)
			{
				return default;
			}
		}

		[Token(Token = "0x4004032")]
		[FieldOffset(Offset = "0x10")]
		internal FeatureCollectionHandler.Feature.Type featureType;

		[Token(Token = "0x4004033")]
		[FieldOffset(Offset = "0x18")]
		internal FeatureUI _003Cfeature_003E__0;

		[Token(Token = "0x4004034")]
		[FieldOffset(Offset = "0x20")]
		internal bool isFreeSpin;

		[Token(Token = "0x4004035")]
		[FieldOffset(Offset = "0x28")]
		internal FeatureCollectionController _0024this;

		[Token(Token = "0x4004036")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4004037")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4004038")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x4004039")]
		[FieldOffset(Offset = "0x40")]
		private _003CPlayOutroAnimation_003Ec__AnonStorey6 _0024locvar0;

		[Token(Token = "0x17000C13")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600546A")]
			[Address(RVA = "0xA0A2AC", Offset = "0xA0A2AC", VA = "0xA0A2AC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C14")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600546B")]
			[Address(RVA = "0xA0A2B4", Offset = "0xA0A2B4", VA = "0xA0A2B4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005468")]
		[Address(RVA = "0xA08E58", Offset = "0xA08E58", VA = "0xA08E58")]
		[DebuggerHidden]
		public _003CPlayOutroAnimation_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x6005469")]
		[Address(RVA = "0xA0A09C", Offset = "0xA0A09C", VA = "0xA0A09C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600546C")]
		[Address(RVA = "0xA0A2BC", Offset = "0xA0A2BC", VA = "0xA0A2BC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600546D")]
		[Address(RVA = "0xA0A2D0", Offset = "0xA0A2D0", VA = "0xA0A2D0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000CDB")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x837F4C", Offset = "0x837F4C")]
	private sealed class _003CPlaceRandomWilds_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x400403B")]
		[FieldOffset(Offset = "0x10")]
		internal List<Vector3> cellsPosition;

		[Token(Token = "0x400403C")]
		[FieldOffset(Offset = "0x18")]
		internal List<Vector3>.Enumerator _0024locvar0;

		[Token(Token = "0x400403D")]
		[FieldOffset(Offset = "0x38")]
		internal Vector3 _003CcellPos_003E__1;

		[Token(Token = "0x400403E")]
		[FieldOffset(Offset = "0x48")]
		internal GameObject _003Cvfx_003E__2;

		[Token(Token = "0x400403F")]
		[FieldOffset(Offset = "0x50")]
		internal Transform _003CvfxTransform_003E__2;

		[Token(Token = "0x4004040")]
		[FieldOffset(Offset = "0x58")]
		internal float _003Cspeed_003E__2;

		[Token(Token = "0x4004041")]
		[FieldOffset(Offset = "0x60")]
		internal GameObject _003Cwild_003E__2;

		[Token(Token = "0x4004042")]
		[FieldOffset(Offset = "0x68")]
		internal FeatureCollectionController _0024this;

		[Token(Token = "0x4004043")]
		[FieldOffset(Offset = "0x70")]
		internal object _0024current;

		[Token(Token = "0x4004044")]
		[FieldOffset(Offset = "0x78")]
		internal bool _0024disposing;

		[Token(Token = "0x4004045")]
		[FieldOffset(Offset = "0x7C")]
		internal int _0024PC;

		[Token(Token = "0x17000C15")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005472")]
			[Address(RVA = "0xA09C78", Offset = "0xA09C78", VA = "0xA09C78", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000C16")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005473")]
			[Address(RVA = "0xA09C80", Offset = "0xA09C80", VA = "0xA09C80", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005470")]
		[Address(RVA = "0xA092F4", Offset = "0xA092F4", VA = "0xA092F4")]
		[DebuggerHidden]
		public _003CPlaceRandomWilds_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x6005471")]
		[Address(RVA = "0xA09670", Offset = "0xA09670", VA = "0xA09670", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005474")]
		[Address(RVA = "0xA09C88", Offset = "0xA09C88", VA = "0xA09C88", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005475")]
		[Address(RVA = "0xA09D00", Offset = "0xA09D00", VA = "0xA09D00", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x40016EC")]
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	private FeatureUI[] _features;

	[Token(Token = "0x40016ED")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Animator _rootAnimator;

	[Token(Token = "0x40016EE")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[ReadOnly]
	private string _featureTriggerIntroTrigger;

	[Token(Token = "0x40016EF")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private string _featureIntroState;

	[Token(Token = "0x40016F0")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private Transform _wildsParent;

	[Token(Token = "0x40016F1")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private GameObject _wildPrefab;

	[Token(Token = "0x40016F2")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private GameObject _vfxWildAppearance;

	[Token(Token = "0x40016F3")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private Transform _wildfeatureUI;

	[Token(Token = "0x40016F4")]
	[FieldOffset(Offset = "0x58")]
	private int _featureIntroStateHash;

	[Token(Token = "0x40016F5")]
	[FieldOffset(Offset = "0x60")]
	private List<GameObject> _randomWilds;

	[Token(Token = "0x40016F6")]
	[FieldOffset(Offset = "0x68")]
	private Stack<GameObject> _vfxStack;

	[Token(Token = "0x40016F7")]
	[FieldOffset(Offset = "0x70")]
	private Transform _dummyTransform;

	[Token(Token = "0x17000273")]
	private Transform DummyTransform
	{
		[Token(Token = "0x600182B")]
		[Address(RVA = "0xA08908", Offset = "0xA08908", VA = "0xA08908")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600182A")]
	[Address(RVA = "0xA088A0", Offset = "0xA088A0", VA = "0xA088A0")]
	public FeatureCollectionController()
	{
	}

	[Token(Token = "0x600182C")]
	[Address(RVA = "0xA089C4", Offset = "0xA089C4", VA = "0xA089C4")]
	private void Awake()
	{
	}

	[Token(Token = "0x600182D")]
	[Address(RVA = "0xA08A68", Offset = "0xA08A68", VA = "0xA08A68")]
	public void SetInitialLevel(FeatureCollectionHandler.Feature.Type featureType, int levelZeroBased)
	{
	}

	[Token(Token = "0x600182E")]
	[Address(RVA = "0xA08BD0", Offset = "0xA08BD0", VA = "0xA08BD0")]
	public void LevelUp(FeatureCollectionHandler.Feature.Type featureType, int levelZeroBased)
	{
	}

	[Token(Token = "0x600182F")]
	[Address(RVA = "0xA08D1C", Offset = "0xA08D1C", VA = "0xA08D1C")]
	[DebuggerHidden]
	public IEnumerator PlayIntroAnimation(FeatureCollectionHandler.Feature.Type featureType)
	{
		return null;
	}

	[Token(Token = "0x6001830")]
	[Address(RVA = "0xA08DB0", Offset = "0xA08DB0", VA = "0xA08DB0")]
	[DebuggerHidden]
	public IEnumerator PlayOutroAnimation(FeatureCollectionHandler.Feature.Type featureType, bool isFreeSpin)
	{
		return null;
	}

	[Token(Token = "0x6001831")]
	[Address(RVA = "0xA08E60", Offset = "0xA08E60", VA = "0xA08E60")]
	public void SetPickResult(FeatureCollectionHandler.Feature.Type featureType, string result)
	{
	}

	[Token(Token = "0x6001832")]
	[Address(RVA = "0xA08F6C", Offset = "0xA08F6C", VA = "0xA08F6C")]
	public void EnableOneFeature(FeatureCollectionHandler.Feature.Type featureToEnable)
	{
	}

	[Token(Token = "0x6001833")]
	[Address(RVA = "0xA09268", Offset = "0xA09268", VA = "0xA09268")]
	[DebuggerHidden]
	public IEnumerator PlaceRandomWilds(List<Vector3> cellsPosition)
	{
		return null;
	}

	[Token(Token = "0x6001834")]
	[Address(RVA = "0xA092FC", Offset = "0xA092FC", VA = "0xA092FC")]
	public void RemoveRandomWilds()
	{
	}

	[Token(Token = "0x6001835")]
	[Address(RVA = "0xA0944C", Offset = "0xA0944C", VA = "0xA0944C")]
	private GameObject UnpoolVFX()
	{
		return null;
	}

	[Token(Token = "0x6001836")]
	[Address(RVA = "0xA09534", Offset = "0xA09534", VA = "0xA09534")]
	private void PoolVFX(GameObject vfxGO)
	{
	}
}
