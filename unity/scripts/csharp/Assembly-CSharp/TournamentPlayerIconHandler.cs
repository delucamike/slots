using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Bhvr;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000322")]
public class TournamentPlayerIconHandler : MonoBehaviour
{
	[Token(Token = "0x2000C55")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x831CFC", Offset = "0x831CFC")]
	private sealed class _003CWaitForRollupAndShowArrows_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003DBB")]
		[FieldOffset(Offset = "0x10")]
		internal bool? isPlayerPositionGoingUp;

		[Token(Token = "0x4003DBC")]
		[FieldOffset(Offset = "0x18")]
		internal TournamentPlayerIconHandler _0024this;

		[Token(Token = "0x4003DBD")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003DBE")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003DBF")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000B69")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60051EF")]
			[Address(RVA = "0xAFE7FC", Offset = "0xAFE7FC", VA = "0xAFE7FC", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B6A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60051F0")]
			[Address(RVA = "0xAFE804", Offset = "0xAFE804", VA = "0xAFE804", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60051ED")]
		[Address(RVA = "0xAFBC24", Offset = "0xAFBC24", VA = "0xAFBC24")]
		[DebuggerHidden]
		public _003CWaitForRollupAndShowArrows_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x60051EE")]
		[Address(RVA = "0xAFE65C", Offset = "0xAFE65C", VA = "0xAFE65C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60051F1")]
		[Address(RVA = "0xAFE80C", Offset = "0xAFE80C", VA = "0xAFE80C", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60051F2")]
		[Address(RVA = "0xAFE820", Offset = "0xAFE820", VA = "0xAFE820", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x60051F3")]
		[Address(RVA = "0xAFE884", Offset = "0xAFE884", VA = "0xAFE884")]
		internal bool _003C_003Em__0()
		{
			return default;
		}
	}

	[Token(Token = "0x2000C56")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x831D5C", Offset = "0x831D5C")]
	private sealed class _003CRollupScore_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003DC0")]
		[FieldOffset(Offset = "0x10")]
		internal long previousScore;

		[Token(Token = "0x4003DC1")]
		[FieldOffset(Offset = "0x18")]
		internal long _003CcurrentAmount_003E__0;

		[Token(Token = "0x4003DC2")]
		[FieldOffset(Offset = "0x20")]
		internal long newScore;

		[Token(Token = "0x4003DC3")]
		[FieldOffset(Offset = "0x28")]
		internal float _003CdeltaAmount_003E__0;

		[Token(Token = "0x4003DC4")]
		[FieldOffset(Offset = "0x2C")]
		internal float _003Ctimer_003E__0;

		[Token(Token = "0x4003DC5")]
		[FieldOffset(Offset = "0x30")]
		internal TournamentPlayerIconHandler _0024this;

		[Token(Token = "0x4003DC6")]
		[FieldOffset(Offset = "0x38")]
		internal object _0024current;

		[Token(Token = "0x4003DC7")]
		[FieldOffset(Offset = "0x40")]
		internal bool _0024disposing;

		[Token(Token = "0x4003DC8")]
		[FieldOffset(Offset = "0x44")]
		internal int _0024PC;

		[Token(Token = "0x17000B6B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60051F6")]
			[Address(RVA = "0xAFC764", Offset = "0xAFC764", VA = "0xAFC764", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B6C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60051F7")]
			[Address(RVA = "0xAFC76C", Offset = "0xAFC76C", VA = "0xAFC76C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60051F4")]
		[Address(RVA = "0xAFBC2C", Offset = "0xAFBC2C", VA = "0xAFBC2C")]
		[DebuggerHidden]
		public _003CRollupScore_003Ec__Iterator1()
		{
		}

		[Token(Token = "0x60051F5")]
		[Address(RVA = "0xAFC580", Offset = "0xAFC580", VA = "0xAFC580", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60051F8")]
		[Address(RVA = "0xAFC774", Offset = "0xAFC774", VA = "0xAFC774", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60051F9")]
		[Address(RVA = "0xAFC788", Offset = "0xAFC788", VA = "0xAFC788", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C57")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x831DBC", Offset = "0x831DBC")]
	private sealed class _003CSetPlayerAvatarImage_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003DC9")]
		[FieldOffset(Offset = "0x10")]
		internal string facebookUserId;

		[Token(Token = "0x4003DCA")]
		[FieldOffset(Offset = "0x18")]
		internal TournamentPlayerIconHandler _0024this;

		[Token(Token = "0x4003DCB")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003DCC")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003DCD")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000B6D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x60051FC")]
			[Address(RVA = "0xAFC9E8", Offset = "0xAFC9E8", VA = "0xAFC9E8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B6E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60051FD")]
			[Address(RVA = "0xAFC9F0", Offset = "0xAFC9F0", VA = "0xAFC9F0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60051FA")]
		[Address(RVA = "0xAFBCC0", Offset = "0xAFBCC0", VA = "0xAFBCC0")]
		[DebuggerHidden]
		public _003CSetPlayerAvatarImage_003Ec__Iterator2()
		{
		}

		[Token(Token = "0x60051FB")]
		[Address(RVA = "0xAFC7EC", Offset = "0xAFC7EC", VA = "0xAFC7EC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60051FE")]
		[Address(RVA = "0xAFC9F8", Offset = "0xAFC9F8", VA = "0xAFC9F8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x60051FF")]
		[Address(RVA = "0xAFCA0C", Offset = "0xAFCA0C", VA = "0xAFCA0C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C58")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x831E1C", Offset = "0x831E1C")]
	private sealed class _003CRemovePlayerAvatarImage_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003DCE")]
		[FieldOffset(Offset = "0x10")]
		internal TournamentPlayerIconHandler _0024this;

		[Token(Token = "0x4003DCF")]
		[FieldOffset(Offset = "0x18")]
		internal object _0024current;

		[Token(Token = "0x4003DD0")]
		[FieldOffset(Offset = "0x20")]
		internal bool _0024disposing;

		[Token(Token = "0x4003DD1")]
		[FieldOffset(Offset = "0x24")]
		internal int _0024PC;

		[Token(Token = "0x17000B6F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005202")]
			[Address(RVA = "0xAFC4F8", Offset = "0xAFC4F8", VA = "0xAFC4F8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B70")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005203")]
			[Address(RVA = "0xAFC500", Offset = "0xAFC500", VA = "0xAFC500", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005200")]
		[Address(RVA = "0xAFBD34", Offset = "0xAFBD34", VA = "0xAFBD34")]
		[DebuggerHidden]
		public _003CRemovePlayerAvatarImage_003Ec__Iterator3()
		{
		}

		[Token(Token = "0x6005201")]
		[Address(RVA = "0xAFC330", Offset = "0xAFC330", VA = "0xAFC330", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005204")]
		[Address(RVA = "0xAFC508", Offset = "0xAFC508", VA = "0xAFC508", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005205")]
		[Address(RVA = "0xAFC51C", Offset = "0xAFC51C", VA = "0xAFC51C", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C59")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x831E7C", Offset = "0x831E7C")]
	private sealed class _003CSetPlayerHighlightFacebookPicAndExplosionVFX_003Ec__Iterator4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003DD2")]
		[FieldOffset(Offset = "0x10")]
		internal string facebookUserId;

		[Token(Token = "0x4003DD3")]
		[FieldOffset(Offset = "0x18")]
		internal int currentPosition;

		[Token(Token = "0x4003DD4")]
		[FieldOffset(Offset = "0x20")]
		internal TournamentPlayerIconHandler _0024this;

		[Token(Token = "0x4003DD5")]
		[FieldOffset(Offset = "0x28")]
		internal object _0024current;

		[Token(Token = "0x4003DD6")]
		[FieldOffset(Offset = "0x30")]
		internal bool _0024disposing;

		[Token(Token = "0x4003DD7")]
		[FieldOffset(Offset = "0x34")]
		internal int _0024PC;

		[Token(Token = "0x17000B71")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005208")]
			[Address(RVA = "0xAFDB24", Offset = "0xAFDB24", VA = "0xAFDB24", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B72")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005209")]
			[Address(RVA = "0xAFDB2C", Offset = "0xAFDB2C", VA = "0xAFDB2C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005206")]
		[Address(RVA = "0xAFBE14", Offset = "0xAFBE14", VA = "0xAFBE14")]
		[DebuggerHidden]
		public _003CSetPlayerHighlightFacebookPicAndExplosionVFX_003Ec__Iterator4()
		{
		}

		[Token(Token = "0x6005207")]
		[Address(RVA = "0xAFD8EC", Offset = "0xAFD8EC", VA = "0xAFD8EC", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600520A")]
		[Address(RVA = "0xAFDB34", Offset = "0xAFDB34", VA = "0xAFDB34", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600520B")]
		[Address(RVA = "0xAFDB48", Offset = "0xAFDB48", VA = "0xAFDB48", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x600520C")]
		[Address(RVA = "0xAFDBAC", Offset = "0xAFDBAC", VA = "0xAFDBAC")]
		internal bool _003C_003Em__0()
		{
			return default;
		}

		[Token(Token = "0x600520D")]
		[Address(RVA = "0xAFDBDC", Offset = "0xAFDBDC", VA = "0xAFDBDC")]
		internal bool _003C_003Em__1()
		{
			return default;
		}
	}

	[Token(Token = "0x2000C5A")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x831EDC", Offset = "0x831EDC")]
	private sealed class _003CCheckCollapsedState_003Ec__Iterator5 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003DD8")]
		[FieldOffset(Offset = "0x10")]
		internal bool _003CisCurrentlyCollapsed_003E__0;

		[Token(Token = "0x4003DD9")]
		[FieldOffset(Offset = "0x18")]
		internal TournamentPlayerIconHandler _0024this;

		[Token(Token = "0x4003DDA")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003DDB")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003DDC")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000B73")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005210")]
			[Address(RVA = "0xAFC2A8", Offset = "0xAFC2A8", VA = "0xAFC2A8", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B74")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005211")]
			[Address(RVA = "0xAFC2B0", Offset = "0xAFC2B0", VA = "0xAFC2B0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600520E")]
		[Address(RVA = "0xAFBE1C", Offset = "0xAFBE1C", VA = "0xAFBE1C")]
		[DebuggerHidden]
		public _003CCheckCollapsedState_003Ec__Iterator5()
		{
		}

		[Token(Token = "0x600520F")]
		[Address(RVA = "0xAFBFE8", Offset = "0xAFBFE8", VA = "0xAFBFE8", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005212")]
		[Address(RVA = "0xAFC2B8", Offset = "0xAFC2B8", VA = "0xAFC2B8", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005213")]
		[Address(RVA = "0xAFC2CC", Offset = "0xAFC2CC", VA = "0xAFC2CC", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C5B")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x831F3C", Offset = "0x831F3C")]
	private sealed class _003CWaitAndCheckCollapsedState_003Ec__Iterator6 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003DDD")]
		[FieldOffset(Offset = "0x10")]
		internal bool isExpanding;

		[Token(Token = "0x4003DDE")]
		[FieldOffset(Offset = "0x18")]
		internal TournamentPlayerIconHandler _0024this;

		[Token(Token = "0x4003DDF")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003DE0")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003DE1")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000B75")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005216")]
			[Address(RVA = "0xAFE5D4", Offset = "0xAFE5D4", VA = "0xAFE5D4", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B76")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005217")]
			[Address(RVA = "0xAFE5DC", Offset = "0xAFE5DC", VA = "0xAFE5DC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005214")]
		[Address(RVA = "0xAFBEB8", Offset = "0xAFBEB8", VA = "0xAFBEB8")]
		[DebuggerHidden]
		public _003CWaitAndCheckCollapsedState_003Ec__Iterator6()
		{
		}

		[Token(Token = "0x6005215")]
		[Address(RVA = "0xAFE390", Offset = "0xAFE390", VA = "0xAFE390", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005218")]
		[Address(RVA = "0xAFE5E4", Offset = "0xAFE5E4", VA = "0xAFE5E4", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005219")]
		[Address(RVA = "0xAFE5F8", Offset = "0xAFE5F8", VA = "0xAFE5F8", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x2000C5C")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x831F9C", Offset = "0x831F9C")]
	private sealed class _003CShowHidePositionArrows_003Ec__Iterator7 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003DE2")]
		[FieldOffset(Offset = "0x10")]
		internal bool? isPlayerPositionGoingUp;

		[Token(Token = "0x4003DE3")]
		[FieldOffset(Offset = "0x18")]
		internal TournamentPlayerIconHandler _0024this;

		[Token(Token = "0x4003DE4")]
		[FieldOffset(Offset = "0x20")]
		internal object _0024current;

		[Token(Token = "0x4003DE5")]
		[FieldOffset(Offset = "0x28")]
		internal bool _0024disposing;

		[Token(Token = "0x4003DE6")]
		[FieldOffset(Offset = "0x2C")]
		internal int _0024PC;

		[Token(Token = "0x17000B77")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x600521C")]
			[Address(RVA = "0xAFE170", Offset = "0xAFE170", VA = "0xAFE170", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B78")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600521D")]
			[Address(RVA = "0xAFE178", Offset = "0xAFE178", VA = "0xAFE178", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600521A")]
		[Address(RVA = "0xAFBF4C", Offset = "0xAFBF4C", VA = "0xAFBF4C")]
		[DebuggerHidden]
		public _003CShowHidePositionArrows_003Ec__Iterator7()
		{
		}

		[Token(Token = "0x600521B")]
		[Address(RVA = "0xAFDC0C", Offset = "0xAFDC0C", VA = "0xAFDC0C", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600521E")]
		[Address(RVA = "0xAFE180", Offset = "0xAFE180", VA = "0xAFE180", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x600521F")]
		[Address(RVA = "0xAFE194", Offset = "0xAFE194", VA = "0xAFE194", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005220")]
		[Address(RVA = "0xAFE1F8", Offset = "0xAFE1F8", VA = "0xAFE1F8")]
		internal bool _003C_003Em__0()
		{
			return default;
		}

		[Token(Token = "0x6005221")]
		[Address(RVA = "0xAFE2C4", Offset = "0xAFE2C4", VA = "0xAFE2C4")]
		internal bool _003C_003Em__1()
		{
			return default;
		}
	}

	[Token(Token = "0x2000C5D")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x831FFC", Offset = "0x831FFC")]
	private sealed class _003CSetPlayerHighlight_003Ec__Iterator8 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x4003DE7")]
		[FieldOffset(Offset = "0x10")]
		internal int _003ClayerIndexToWeighIn_003E__0;

		[Token(Token = "0x4003DE8")]
		[FieldOffset(Offset = "0x14")]
		internal int _003ClayerIndexToWeighOut_003E__0;

		[Token(Token = "0x4003DE9")]
		[FieldOffset(Offset = "0x18")]
		internal string _003CoutAnimationStateName_003E__0;

		[Token(Token = "0x4003DEA")]
		[FieldOffset(Offset = "0x20")]
		internal int currentPosition;

		[Token(Token = "0x4003DEB")]
		[FieldOffset(Offset = "0x28")]
		internal TournamentPlayerIconHandler _0024this;

		[Token(Token = "0x4003DEC")]
		[FieldOffset(Offset = "0x30")]
		internal object _0024current;

		[Token(Token = "0x4003DED")]
		[FieldOffset(Offset = "0x38")]
		internal bool _0024disposing;

		[Token(Token = "0x4003DEE")]
		[FieldOffset(Offset = "0x3C")]
		internal int _0024PC;

		[Token(Token = "0x17000B79")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005224")]
			[Address(RVA = "0xAFD69C", Offset = "0xAFD69C", VA = "0xAFD69C", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000B7A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005225")]
			[Address(RVA = "0xAFD6A4", Offset = "0xAFD6A4", VA = "0xAFD6A4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005222")]
		[Address(RVA = "0xAFBFE0", Offset = "0xAFBFE0", VA = "0xAFBFE0")]
		[DebuggerHidden]
		public _003CSetPlayerHighlight_003Ec__Iterator8()
		{
		}

		[Token(Token = "0x6005223")]
		[Address(RVA = "0xAFCA70", Offset = "0xAFCA70", VA = "0xAFCA70", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005226")]
		[Address(RVA = "0xAFD6AC", Offset = "0xAFD6AC", VA = "0xAFD6AC", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005227")]
		[Address(RVA = "0xAFD6C0", Offset = "0xAFD6C0", VA = "0xAFD6C0", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}

		[Token(Token = "0x6005228")]
		[Address(RVA = "0xAFD724", Offset = "0xAFD724", VA = "0xAFD724")]
		internal bool _003C_003Em__0()
		{
			return default;
		}

		[Token(Token = "0x6005229")]
		[Address(RVA = "0xAFD754", Offset = "0xAFD754", VA = "0xAFD754")]
		internal bool _003C_003Em__1()
		{
			return default;
		}

		[Token(Token = "0x600522A")]
		[Address(RVA = "0xAFD820", Offset = "0xAFD820", VA = "0xAFD820")]
		internal bool _003C_003Em__2()
		{
			return default;
		}
	}

	[Token(Token = "0x4001252")]
	private const string _kCollapseAnimationTriggerName = "Compact";

	[Token(Token = "0x4001253")]
	private const string _kExpandAnimationTriggerName = "Open";

	[Token(Token = "0x4001254")]
	private const string _kPlayerAnimationTriggerName = "Player";

	[Token(Token = "0x4001255")]
	private const string _kAnimationTransitionInTrigger = "In";

	[Token(Token = "0x4001256")]
	private const string _kAnimationTransitionInSmallTrigger = "InSmall";

	[Token(Token = "0x4001257")]
	private const string _kAnimationTransitionOutTrigger = "Out";

	[Token(Token = "0x4001258")]
	private const string _kAnimationTransitionOutSmallTrigger = "OutSmall";

	[Token(Token = "0x4001259")]
	private const string _kInAnimationStateName = "Hidden";

	[Token(Token = "0x400125A")]
	private const string _kOutAnimationStateName = "FadeOut";

	[Token(Token = "0x400125B")]
	private const string _kOutSmallAnimationStateName = "FadeOut_Small";

	[Token(Token = "0x400125C")]
	private const string _kNormalIdleAnimationStateName = "Normal_Idle";

	[Token(Token = "0x400125D")]
	private const string _kSmallIdleAnimationStateName = "Small_Idle";

	[Token(Token = "0x400125E")]
	private const string _kBaseLayerIndexName = "Base Layer";

	[Token(Token = "0x400125F")]
	private const string _kPlayerLayerIndexName = "Player";

	[Token(Token = "0x4001260")]
	private const string _kNotPlayerLayerIndexName = "NotPlayer";

	[Token(Token = "0x4001261")]
	private const string _kFadeInOutLayerIndexName = "FadeIn-Out";

	[Token(Token = "0x4001262")]
	private const float _kSecondsBeforeCheckingCollapsedState = 0.5f;

	[Token(Token = "0x4001263")]
	private const float _kDelayInSecondsBeforeHUDisExpandedOrCollapsed = 0.2f;

	[Token(Token = "0x4001264")]
	[FieldOffset(Offset = "0x18")]
	private TournamentHUDPanel _tournamentHUDPanel;

	[Token(Token = "0x4001265")]
	[FieldOffset(Offset = "0x20")]
	public Image Avatar;

	[Token(Token = "0x4001266")]
	[FieldOffset(Offset = "0x28")]
	public Text PlayerPosition;

	[Token(Token = "0x4001267")]
	[FieldOffset(Offset = "0x30")]
	public Text PlayerScore;

	[Token(Token = "0x4001268")]
	[FieldOffset(Offset = "0x38")]
	public GameObject ArrowUpVFX;

	[Token(Token = "0x4001269")]
	[FieldOffset(Offset = "0x40")]
	public GameObject ArrowDownVFX;

	[Token(Token = "0x400126A")]
	[FieldOffset(Offset = "0x48")]
	public GameObject SmallArrowUpVFX;

	[Token(Token = "0x400126B")]
	[FieldOffset(Offset = "0x50")]
	public GameObject SmallArrowDownVFX;

	[Token(Token = "0x400126C")]
	[FieldOffset(Offset = "0x58")]
	public GameObject ExplosionFirstPlaceVFX;

	[Token(Token = "0x400126D")]
	[FieldOffset(Offset = "0x60")]
	public GameObject SmallExplosionFirstPlaceVFX;

	[Token(Token = "0x400126E")]
	[FieldOffset(Offset = "0x68")]
	public GameObject ExplosionSecondPlaceVFX;

	[Token(Token = "0x400126F")]
	[FieldOffset(Offset = "0x70")]
	public GameObject SmallExplosionSecondPlaceVFX;

	[Token(Token = "0x4001270")]
	[FieldOffset(Offset = "0x78")]
	public GameObject FirstPlaceTrophey;

	[Token(Token = "0x4001271")]
	[FieldOffset(Offset = "0x80")]
	public GameObject SecondPlaceTrophey;

	[Token(Token = "0x4001272")]
	[FieldOffset(Offset = "0x88")]
	public GameObject ThirdPlaceTrophey;

	[Token(Token = "0x4001273")]
	[FieldOffset(Offset = "0x90")]
	private Sprite _originalSprite;

	[Token(Token = "0x4001274")]
	[FieldOffset(Offset = "0x98")]
	private Animator _animator;

	[Token(Token = "0x4001275")]
	[FieldOffset(Offset = "0xA0")]
	private bool _isCurrentPlayer;

	[Token(Token = "0x4001276")]
	[FieldOffset(Offset = "0xA4")]
	private int _currentPosition;

	[Token(Token = "0x4001277")]
	[FieldOffset(Offset = "0xA8")]
	private int _startingStateAnimatorHash;

	[Token(Token = "0x4001278")]
	[FieldOffset(Offset = "0xAC")]
	private bool _isRemovingImage;

	[Token(Token = "0x4001279")]
	[FieldOffset(Offset = "0xAD")]
	private bool _isCollapsingOrExpanding;

	[Token(Token = "0x400127A")]
	[FieldOffset(Offset = "0xB0")]
	private SimpleRoutine _collapseExpandRoutine;

	[Token(Token = "0x400127B")]
	[FieldOffset(Offset = "0xB8")]
	private float _scoreRollupDuration;

	[Token(Token = "0x400127C")]
	[FieldOffset(Offset = "0xBC")]
	private bool _isRollingUpScore;

	[Token(Token = "0x400127D")]
	[FieldOffset(Offset = "0xBD")]
	private bool _isShowingArrowVFX;

	[Token(Token = "0x17000211")]
	private TournamentHUDPanel tournamentHUDPanel
	{
		[Token(Token = "0x600135B")]
		[Address(RVA = "0xAFB574", Offset = "0xAFB574", VA = "0xAFB574")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000212")]
	[field: Token(Token = "0x400127E")]
	[field: FieldOffset(Offset = "0xBE")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x831C10", Offset = "0x831C10")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x831C10", Offset = "0x831C10")]
	public bool IsPlayingAnimations
	{
		[Token(Token = "0x600135C")]
		[Address(RVA = "0xAF735C", Offset = "0xAF735C", VA = "0xAF735C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x831C4C", Offset = "0x831C4C")]
		get
		{
			return default;
		}
		[Token(Token = "0x600135D")]
		[Address(RVA = "0xAFB614", Offset = "0xAFB614", VA = "0xAFB614")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x831C5C", Offset = "0x831C5C")]
		private set
		{
		}
	}

	[Token(Token = "0x600135A")]
	[Address(RVA = "0xAFB55C", Offset = "0xAFB55C", VA = "0xAFB55C")]
	public TournamentPlayerIconHandler()
	{
	}

	[Token(Token = "0x600135E")]
	[Address(RVA = "0xAFB620", Offset = "0xAFB620", VA = "0xAFB620")]
	private void Awake()
	{
	}

	[Token(Token = "0x600135F")]
	[Address(RVA = "0xAFB7A4", Offset = "0xAFB7A4", VA = "0xAFB7A4")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6001360")]
	[Address(RVA = "0xAFB830", Offset = "0xAFB830", VA = "0xAFB830")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6001361")]
	[Address(RVA = "0xAF9CE4", Offset = "0xAF9CE4", VA = "0xAF9CE4")]
	public void SetPlayerIconData(string playerId, string facebookUserId, int position, long score, int currentPosition = -1)
	{
	}

	[Token(Token = "0x6001362")]
	[Address(RVA = "0xAFAC08", Offset = "0xAFAC08", VA = "0xAFAC08")]
	[DebuggerHidden]
	public IEnumerator WaitForRollupAndShowArrows(bool? isPlayerPositionGoingUp)
	{
		return null;
	}

	[Token(Token = "0x6001363")]
	[Address(RVA = "0xAF7D0C", Offset = "0xAF7D0C", VA = "0xAF7D0C")]
	[DebuggerHidden]
	public IEnumerator RollupScore(long previousScore, long newScore)
	{
		return null;
	}

	[Token(Token = "0x6001364")]
	[Address(RVA = "0xAFB918", Offset = "0xAFB918", VA = "0xAFB918")]
	public void SetPlayerScore(long score)
	{
	}

	[Token(Token = "0x6001365")]
	[Address(RVA = "0xAFBC34", Offset = "0xAFBC34", VA = "0xAFBC34")]
	[DebuggerHidden]
	public IEnumerator SetPlayerAvatarImage(string facebookUserId)
	{
		return null;
	}

	[Token(Token = "0x6001366")]
	[Address(RVA = "0xAFBCC8", Offset = "0xAFBCC8", VA = "0xAFBCC8")]
	[DebuggerHidden]
	public IEnumerator RemovePlayerAvatarImage()
	{
		return null;
	}

	[Token(Token = "0x6001367")]
	[Address(RVA = "0xAFBA1C", Offset = "0xAFBA1C", VA = "0xAFBA1C")]
	private void SetPlayerPosition(int position)
	{
	}

	[Token(Token = "0x6001368")]
	[Address(RVA = "0xAFBDA8", Offset = "0xAFBDA8", VA = "0xAFBDA8")]
	private void SetPlayerTropheyIcon(int position)
	{
	}

	[Token(Token = "0x6001369")]
	[Address(RVA = "0xAFBD3C", Offset = "0xAFBD3C", VA = "0xAFBD3C")]
	private void RemoveTropheyIcons()
	{
	}

	[Token(Token = "0x600136A")]
	[Address(RVA = "0xAFBB84", Offset = "0xAFBB84", VA = "0xAFBB84")]
	[DebuggerHidden]
	private IEnumerator SetPlayerHighlightFacebookPicAndExplosionVFX(string facebookUserId, int currentPosition)
	{
		return null;
	}

	[Token(Token = "0x600136B")]
	[Address(RVA = "0xAF4BEC", Offset = "0xAF4BEC", VA = "0xAF4BEC")]
	[DebuggerHidden]
	public IEnumerator CheckCollapsedState()
	{
		return null;
	}

	[Token(Token = "0x600136C")]
	[Address(RVA = "0xAF6910", Offset = "0xAF6910", VA = "0xAF6910")]
	public void ClearIconDisplayInfo()
	{
	}

	[Token(Token = "0x600136D")]
	[Address(RVA = "0xAF6D64", Offset = "0xAF6D64", VA = "0xAF6D64")]
	public void CollapseIcon()
	{
	}

	[Token(Token = "0x600136E")]
	[Address(RVA = "0xAF7044", Offset = "0xAF7044", VA = "0xAF7044")]
	public void ExpandIcon()
	{
	}

	[Token(Token = "0x600136F")]
	[Address(RVA = "0xAFBE24", Offset = "0xAFBE24", VA = "0xAFBE24")]
	[DebuggerHidden]
	private IEnumerator WaitAndCheckCollapsedState(bool isExpanding)
	{
		return null;
	}

	[Token(Token = "0x6001370")]
	[Address(RVA = "0xAFBEC0", Offset = "0xAFBEC0", VA = "0xAFBEC0")]
	[DebuggerHidden]
	private IEnumerator ShowHidePositionArrows(bool? isPlayerPositionGoingUp)
	{
		return null;
	}

	[Token(Token = "0x6001371")]
	[Address(RVA = "0xAFBF54", Offset = "0xAFBF54", VA = "0xAFBF54")]
	[DebuggerHidden]
	private IEnumerator SetPlayerHighlight(int currentPosition)
	{
		return null;
	}
}
