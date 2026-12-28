using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004C1")]
public class TopCreditsController : MonoBehaviour
{
	[Token(Token = "0x20004C2")]
	public enum CreditsVFXType
	{
		[Token(Token = "0x4001D25")]
		Coins,
		[Token(Token = "0x4001D26")]
		EllenPoints
	}

	[Token(Token = "0x2000D90")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x840D44", Offset = "0x840D44")]
	private sealed class _003CInstantiateCreditsTrail_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x2000D91")]
		private sealed class _003CInstantiateCreditsTrail_003Ec__AnonStorey2
		{
			[Token(Token = "0x4004403")]
			[FieldOffset(Offset = "0x10")]
			internal GameObject vfxGO;

			[Token(Token = "0x4004404")]
			[FieldOffset(Offset = "0x18")]
			internal _003CInstantiateCreditsTrail_003Ec__Iterator0 _003C_003Ef__ref_00240;

			[Token(Token = "0x6005810")]
			[Address(RVA = "0xAEC240", Offset = "0xAEC240", VA = "0xAEC240")]
			public _003CInstantiateCreditsTrail_003Ec__AnonStorey2()
			{
			}
		}

		[Token(Token = "0x2000D92")]
		private sealed class _003CInstantiateCreditsTrail_003Ec__AnonStorey1
		{
			[Token(Token = "0x4004405")]
			[FieldOffset(Offset = "0x10")]
			internal bool targetReached;

			[Token(Token = "0x4004406")]
			[FieldOffset(Offset = "0x18")]
			internal _003CInstantiateCreditsTrail_003Ec__Iterator0 _003C_003Ef__ref_00240;

			[Token(Token = "0x4004407")]
			[FieldOffset(Offset = "0x20")]
			internal _003CInstantiateCreditsTrail_003Ec__AnonStorey2 _003C_003Ef__ref_00242;

			[Token(Token = "0x6005811")]
			[Address(RVA = "0xAEC248", Offset = "0xAEC248", VA = "0xAEC248")]
			public _003CInstantiateCreditsTrail_003Ec__AnonStorey1()
			{
			}

			[Token(Token = "0x6005812")]
			[Address(RVA = "0xAEC2D8", Offset = "0xAEC2D8", VA = "0xAEC2D8")]
			internal void _003C_003Em__0()
			{
			}

			[Token(Token = "0x6005813")]
			[Address(RVA = "0xAEC3A4", Offset = "0xAEC3A4", VA = "0xAEC3A4")]
			internal bool _003C_003Em__1()
			{
				return default;
			}

			[Token(Token = "0x6005814")]
			[Address(RVA = "0xAEC3F4", Offset = "0xAEC3F4", VA = "0xAEC3F4")]
			internal bool _003C_003Em__2()
			{
				return default;
			}
		}

		[Token(Token = "0x40043FB")]
		[FieldOffset(Offset = "0x10")]
		internal CreditsUpdateVfxData vfxData;

		[Token(Token = "0x40043FC")]
		[FieldOffset(Offset = "0x30")]
		internal bool parentToReference;

		[Token(Token = "0x40043FD")]
		[FieldOffset(Offset = "0x38")]
		internal MoveToTarget _003CmoveToTargetComponent_003E__2;

		[Token(Token = "0x40043FE")]
		[FieldOffset(Offset = "0x40")]
		internal object _0024current;

		[Token(Token = "0x40043FF")]
		[FieldOffset(Offset = "0x48")]
		internal bool _0024disposing;

		[Token(Token = "0x4004400")]
		[FieldOffset(Offset = "0x4C")]
		internal int _0024PC;

		[Token(Token = "0x4004401")]
		[FieldOffset(Offset = "0x50")]
		private _003CInstantiateCreditsTrail_003Ec__AnonStorey2 _0024locvar0;

		[Token(Token = "0x4004402")]
		[FieldOffset(Offset = "0x58")]
		private _003CInstantiateCreditsTrail_003Ec__AnonStorey1 _0024locvar1;

		[Token(Token = "0x17000D1D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600580C")]
			[Address(RVA = "0xAEC250", Offset = "0xAEC250", VA = "0xAEC250", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000D1E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600580D")]
			[Address(RVA = "0xAEC258", Offset = "0xAEC258", VA = "0xAEC258", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600580A")]
		[Address(RVA = "0xAEB9D0", Offset = "0xAEB9D0", VA = "0xAEB9D0")]
		[DebuggerHidden]
		public _003CInstantiateCreditsTrail_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x600580B")]
		[Address(RVA = "0xAEBC2C", Offset = "0xAEBC2C", VA = "0xAEBC2C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600580E")]
		[Address(RVA = "0xAEC260", Offset = "0xAEC260", VA = "0xAEC260", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600580F")]
		[Address(RVA = "0xAEC274", Offset = "0xAEC274", VA = "0xAEC274", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4001D1C")]
	[FieldOffset(Offset = "0x18")]
	public CreditsUpdateVfxData DefaultVFXData;

	[Token(Token = "0x4001D1D")]
	[FieldOffset(Offset = "0x38")]
	public CreditsUpdateVfxData EllenPointsVFXData;

	[Token(Token = "0x4001D1E")]
	[FieldOffset(Offset = "0x58")]
	public RectTransform EllenPointsTarget;

	[Token(Token = "0x4001D1F")]
	[FieldOffset(Offset = "0x60")]
	public RectTransform RegularCreditsTarget;

	[Token(Token = "0x4001D20")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private Transform _creditsUpdateVfxTransform;

	[Token(Token = "0x4001D21")]
	[FieldOffset(Offset = "0x0")]
	private static LinkedList<TopCreditsController> _sInstances;

	[Token(Token = "0x4001D22")]
	[FieldOffset(Offset = "0x70")]
	private ParticleSystem _creditsUpdateVfx;

	[Token(Token = "0x4001D23")]
	[FieldOffset(Offset = "0x8")]
	private static bool _sHasPendingUpdates;

	[Token(Token = "0x170002AB")]
	private ParticleSystem CreditsUpdateVfx
	{
		[Token(Token = "0x6001DBC")]
		[Address(RVA = "0xAEB3D8", Offset = "0xAEB3D8", VA = "0xAEB3D8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001DBB")]
	[Address(RVA = "0xAEB3D0", Offset = "0xAEB3D0", VA = "0xAEB3D0")]
	public TopCreditsController()
	{
	}

	[Token(Token = "0x6001DBD")]
	[Address(RVA = "0xAEB4B8", Offset = "0xAEB4B8", VA = "0xAEB4B8")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001DBE")]
	[Address(RVA = "0xAEB540", Offset = "0xAEB540", VA = "0xAEB540")]
	public static void InstantiateDefaultCreditsUpdaterVfx()
	{
	}

	[Token(Token = "0x6001DBF")]
	[Address(RVA = "0xAEB7C8", Offset = "0xAEB7C8", VA = "0xAEB7C8")]
	public static void InstantiateEllenPointsUpdaterVfx()
	{
	}

	[Token(Token = "0x6001DC0")]
	[Address(RVA = "0xAEB684", Offset = "0xAEB684", VA = "0xAEB684")]
	public static void InstantiateCreditsUpdaterVfx(CreditsUpdateVfxData vfxData, bool parentToReference = false)
	{
	}

	[Token(Token = "0x6001DC1")]
	[Address(RVA = "0xAEB90C", Offset = "0xAEB90C", VA = "0xAEB90C")]
	[DebuggerHidden]
	private static IEnumerator InstantiateCreditsTrail(CreditsUpdateVfxData vfxData, bool parentToReference)
	{
		return null;
	}

	[Token(Token = "0x6001DC2")]
	[Address(RVA = "0xAEB9D8", Offset = "0xAEB9D8", VA = "0xAEB9D8")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001DC3")]
	[Address(RVA = "0xAEBA90", Offset = "0xAEBA90", VA = "0xAEBA90")]
	private void RefreshCredits()
	{
	}
}
