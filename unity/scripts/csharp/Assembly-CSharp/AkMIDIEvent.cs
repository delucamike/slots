using System;
using Il2CppDummyDll;

[Token(Token = "0x2000999")]
public class AkMIDIEvent : IDisposable
{
	[Token(Token = "0x200099A")]
	public class tGen : IDisposable
	{
		[Token(Token = "0x40030F5")]
		[FieldOffset(Offset = "0x10")]
		private IntPtr swigCPtr;

		[Token(Token = "0x40030F6")]
		[FieldOffset(Offset = "0x18")]
		protected bool swigCMemOwn;

		[Token(Token = "0x1700082E")]
		public byte byParam1
		{
			[Token(Token = "0x6004446")]
			[Address(RVA = "0x1996A7C", Offset = "0x1996A7C", VA = "0x1996A7C")]
			get
			{
				return default;
			}
			[Token(Token = "0x6004445")]
			[Address(RVA = "0x19969FC", Offset = "0x19969FC", VA = "0x19969FC")]
			set
			{
			}
		}

		[Token(Token = "0x1700082F")]
		public byte byParam2
		{
			[Token(Token = "0x6004448")]
			[Address(RVA = "0x1996B6C", Offset = "0x1996B6C", VA = "0x1996B6C")]
			get
			{
				return default;
			}
			[Token(Token = "0x6004447")]
			[Address(RVA = "0x1996AEC", Offset = "0x1996AEC", VA = "0x1996AEC")]
			set
			{
			}
		}

		[Token(Token = "0x600443F")]
		[Address(RVA = "0x19949E8", Offset = "0x19949E8", VA = "0x19949E8")]
		internal tGen(IntPtr cPtr, bool cMemoryOwn)
		{
		}

		[Token(Token = "0x6004440")]
		[Address(RVA = "0x19967C8", Offset = "0x19967C8", VA = "0x19967C8")]
		public tGen()
		{
		}

		[Token(Token = "0x6004441")]
		[Address(RVA = "0x19948D8", Offset = "0x19948D8", VA = "0x19948D8")]
		internal static IntPtr getCPtr(tGen obj)
		{
			return default;
		}

		[Token(Token = "0x6004442")]
		[Address(RVA = "0x1996850", Offset = "0x1996850", VA = "0x1996850", Slot = "5")]
		internal virtual void setCPtr(IntPtr cPtr)
		{
		}

		[Token(Token = "0x6004443")]
		[Address(RVA = "0x1996884", Offset = "0x1996884", VA = "0x1996884", Slot = "1")]
		~tGen()
		{
		}

		[Token(Token = "0x6004444")]
		[Address(RVA = "0x19968F0", Offset = "0x19968F0", VA = "0x19968F0", Slot = "6")]
		public virtual void Dispose()
		{
		}
	}

	[Token(Token = "0x200099B")]
	public class tNoteOnOff : IDisposable
	{
		[Token(Token = "0x40030F7")]
		[FieldOffset(Offset = "0x10")]
		private IntPtr swigCPtr;

		[Token(Token = "0x40030F8")]
		[FieldOffset(Offset = "0x18")]
		protected bool swigCMemOwn;

		[Token(Token = "0x17000830")]
		public byte byNote
		{
			[Token(Token = "0x6004450")]
			[Address(RVA = "0x19972A4", Offset = "0x19972A4", VA = "0x19972A4")]
			get
			{
				return default;
			}
			[Token(Token = "0x600444F")]
			[Address(RVA = "0x1997224", Offset = "0x1997224", VA = "0x1997224")]
			set
			{
			}
		}

		[Token(Token = "0x17000831")]
		public byte byVelocity
		{
			[Token(Token = "0x6004452")]
			[Address(RVA = "0x1997394", Offset = "0x1997394", VA = "0x1997394")]
			get
			{
				return default;
			}
			[Token(Token = "0x6004451")]
			[Address(RVA = "0x1997314", Offset = "0x1997314", VA = "0x1997314")]
			set
			{
			}
		}

		[Token(Token = "0x6004449")]
		[Address(RVA = "0x1994DF0", Offset = "0x1994DF0", VA = "0x1994DF0")]
		internal tNoteOnOff(IntPtr cPtr, bool cMemoryOwn)
		{
		}

		[Token(Token = "0x600444A")]
		[Address(RVA = "0x1996FF0", Offset = "0x1996FF0", VA = "0x1996FF0")]
		public tNoteOnOff()
		{
		}

		[Token(Token = "0x600444B")]
		[Address(RVA = "0x1994CE0", Offset = "0x1994CE0", VA = "0x1994CE0")]
		internal static IntPtr getCPtr(tNoteOnOff obj)
		{
			return default;
		}

		[Token(Token = "0x600444C")]
		[Address(RVA = "0x1997078", Offset = "0x1997078", VA = "0x1997078", Slot = "5")]
		internal virtual void setCPtr(IntPtr cPtr)
		{
		}

		[Token(Token = "0x600444D")]
		[Address(RVA = "0x19970AC", Offset = "0x19970AC", VA = "0x19970AC", Slot = "1")]
		~tNoteOnOff()
		{
		}

		[Token(Token = "0x600444E")]
		[Address(RVA = "0x1997118", Offset = "0x1997118", VA = "0x1997118", Slot = "6")]
		public virtual void Dispose()
		{
		}
	}

	[Token(Token = "0x200099C")]
	public class tCc : IDisposable
	{
		[Token(Token = "0x40030F9")]
		[FieldOffset(Offset = "0x10")]
		private IntPtr swigCPtr;

		[Token(Token = "0x40030FA")]
		[FieldOffset(Offset = "0x18")]
		protected bool swigCMemOwn;

		[Token(Token = "0x17000832")]
		public byte byCc
		{
			[Token(Token = "0x600445A")]
			[Address(RVA = "0x1996344", Offset = "0x1996344", VA = "0x1996344")]
			get
			{
				return default;
			}
			[Token(Token = "0x6004459")]
			[Address(RVA = "0x19962C4", Offset = "0x19962C4", VA = "0x19962C4")]
			set
			{
			}
		}

		[Token(Token = "0x17000833")]
		public byte byValue
		{
			[Token(Token = "0x600445C")]
			[Address(RVA = "0x1996434", Offset = "0x1996434", VA = "0x1996434")]
			get
			{
				return default;
			}
			[Token(Token = "0x600445B")]
			[Address(RVA = "0x19963B4", Offset = "0x19963B4", VA = "0x19963B4")]
			set
			{
			}
		}

		[Token(Token = "0x6004453")]
		[Address(RVA = "0x1994BEC", Offset = "0x1994BEC", VA = "0x1994BEC")]
		internal tCc(IntPtr cPtr, bool cMemoryOwn)
		{
		}

		[Token(Token = "0x6004454")]
		[Address(RVA = "0x1996090", Offset = "0x1996090", VA = "0x1996090")]
		public tCc()
		{
		}

		[Token(Token = "0x6004455")]
		[Address(RVA = "0x1994ADC", Offset = "0x1994ADC", VA = "0x1994ADC")]
		internal static IntPtr getCPtr(tCc obj)
		{
			return default;
		}

		[Token(Token = "0x6004456")]
		[Address(RVA = "0x1996118", Offset = "0x1996118", VA = "0x1996118", Slot = "5")]
		internal virtual void setCPtr(IntPtr cPtr)
		{
		}

		[Token(Token = "0x6004457")]
		[Address(RVA = "0x199614C", Offset = "0x199614C", VA = "0x199614C", Slot = "1")]
		~tCc()
		{
		}

		[Token(Token = "0x6004458")]
		[Address(RVA = "0x19961B8", Offset = "0x19961B8", VA = "0x19961B8", Slot = "6")]
		public virtual void Dispose()
		{
		}
	}

	[Token(Token = "0x200099D")]
	public class tPitchBend : IDisposable
	{
		[Token(Token = "0x40030FB")]
		[FieldOffset(Offset = "0x10")]
		private IntPtr swigCPtr;

		[Token(Token = "0x40030FC")]
		[FieldOffset(Offset = "0x18")]
		protected bool swigCMemOwn;

		[Token(Token = "0x17000834")]
		public byte byValueLsb
		{
			[Token(Token = "0x6004464")]
			[Address(RVA = "0x19976B8", Offset = "0x19976B8", VA = "0x19976B8")]
			get
			{
				return default;
			}
			[Token(Token = "0x6004463")]
			[Address(RVA = "0x1997638", Offset = "0x1997638", VA = "0x1997638")]
			set
			{
			}
		}

		[Token(Token = "0x17000835")]
		public byte byValueMsb
		{
			[Token(Token = "0x6004466")]
			[Address(RVA = "0x19977A8", Offset = "0x19977A8", VA = "0x19977A8")]
			get
			{
				return default;
			}
			[Token(Token = "0x6004465")]
			[Address(RVA = "0x1997728", Offset = "0x1997728", VA = "0x1997728")]
			set
			{
			}
		}

		[Token(Token = "0x600445D")]
		[Address(RVA = "0x1994FF4", Offset = "0x1994FF4", VA = "0x1994FF4")]
		internal tPitchBend(IntPtr cPtr, bool cMemoryOwn)
		{
		}

		[Token(Token = "0x600445E")]
		[Address(RVA = "0x1997404", Offset = "0x1997404", VA = "0x1997404")]
		public tPitchBend()
		{
		}

		[Token(Token = "0x600445F")]
		[Address(RVA = "0x1994EE4", Offset = "0x1994EE4", VA = "0x1994EE4")]
		internal static IntPtr getCPtr(tPitchBend obj)
		{
			return default;
		}

		[Token(Token = "0x6004460")]
		[Address(RVA = "0x199748C", Offset = "0x199748C", VA = "0x199748C", Slot = "5")]
		internal virtual void setCPtr(IntPtr cPtr)
		{
		}

		[Token(Token = "0x6004461")]
		[Address(RVA = "0x19974C0", Offset = "0x19974C0", VA = "0x19974C0", Slot = "1")]
		~tPitchBend()
		{
		}

		[Token(Token = "0x6004462")]
		[Address(RVA = "0x199752C", Offset = "0x199752C", VA = "0x199752C", Slot = "6")]
		public virtual void Dispose()
		{
		}
	}

	[Token(Token = "0x200099E")]
	public class tNoteAftertouch : IDisposable
	{
		[Token(Token = "0x40030FD")]
		[FieldOffset(Offset = "0x10")]
		private IntPtr swigCPtr;

		[Token(Token = "0x40030FE")]
		[FieldOffset(Offset = "0x18")]
		protected bool swigCMemOwn;

		[Token(Token = "0x17000836")]
		public byte byNote
		{
			[Token(Token = "0x600446E")]
			[Address(RVA = "0x1996E90", Offset = "0x1996E90", VA = "0x1996E90")]
			get
			{
				return default;
			}
			[Token(Token = "0x600446D")]
			[Address(RVA = "0x1996E10", Offset = "0x1996E10", VA = "0x1996E10")]
			set
			{
			}
		}

		[Token(Token = "0x17000837")]
		public byte byValue
		{
			[Token(Token = "0x6004470")]
			[Address(RVA = "0x1996F80", Offset = "0x1996F80", VA = "0x1996F80")]
			get
			{
				return default;
			}
			[Token(Token = "0x600446F")]
			[Address(RVA = "0x1996F00", Offset = "0x1996F00", VA = "0x1996F00")]
			set
			{
			}
		}

		[Token(Token = "0x6004467")]
		[Address(RVA = "0x19951F8", Offset = "0x19951F8", VA = "0x19951F8")]
		internal tNoteAftertouch(IntPtr cPtr, bool cMemoryOwn)
		{
		}

		[Token(Token = "0x6004468")]
		[Address(RVA = "0x1996BDC", Offset = "0x1996BDC", VA = "0x1996BDC")]
		public tNoteAftertouch()
		{
		}

		[Token(Token = "0x6004469")]
		[Address(RVA = "0x19950E8", Offset = "0x19950E8", VA = "0x19950E8")]
		internal static IntPtr getCPtr(tNoteAftertouch obj)
		{
			return default;
		}

		[Token(Token = "0x600446A")]
		[Address(RVA = "0x1996C64", Offset = "0x1996C64", VA = "0x1996C64", Slot = "5")]
		internal virtual void setCPtr(IntPtr cPtr)
		{
		}

		[Token(Token = "0x600446B")]
		[Address(RVA = "0x1996C98", Offset = "0x1996C98", VA = "0x1996C98", Slot = "1")]
		~tNoteAftertouch()
		{
		}

		[Token(Token = "0x600446C")]
		[Address(RVA = "0x1996D04", Offset = "0x1996D04", VA = "0x1996D04", Slot = "6")]
		public virtual void Dispose()
		{
		}
	}

	[Token(Token = "0x200099F")]
	public class tChanAftertouch : IDisposable
	{
		[Token(Token = "0x40030FF")]
		[FieldOffset(Offset = "0x10")]
		private IntPtr swigCPtr;

		[Token(Token = "0x4003100")]
		[FieldOffset(Offset = "0x18")]
		protected bool swigCMemOwn;

		[Token(Token = "0x17000838")]
		public byte byValue
		{
			[Token(Token = "0x6004478")]
			[Address(RVA = "0x1996758", Offset = "0x1996758", VA = "0x1996758")]
			get
			{
				return default;
			}
			[Token(Token = "0x6004477")]
			[Address(RVA = "0x19966D8", Offset = "0x19966D8", VA = "0x19966D8")]
			set
			{
			}
		}

		[Token(Token = "0x6004471")]
		[Address(RVA = "0x19953FC", Offset = "0x19953FC", VA = "0x19953FC")]
		internal tChanAftertouch(IntPtr cPtr, bool cMemoryOwn)
		{
		}

		[Token(Token = "0x6004472")]
		[Address(RVA = "0x19964A4", Offset = "0x19964A4", VA = "0x19964A4")]
		public tChanAftertouch()
		{
		}

		[Token(Token = "0x6004473")]
		[Address(RVA = "0x19952EC", Offset = "0x19952EC", VA = "0x19952EC")]
		internal static IntPtr getCPtr(tChanAftertouch obj)
		{
			return default;
		}

		[Token(Token = "0x6004474")]
		[Address(RVA = "0x199652C", Offset = "0x199652C", VA = "0x199652C", Slot = "5")]
		internal virtual void setCPtr(IntPtr cPtr)
		{
		}

		[Token(Token = "0x6004475")]
		[Address(RVA = "0x1996560", Offset = "0x1996560", VA = "0x1996560", Slot = "1")]
		~tChanAftertouch()
		{
		}

		[Token(Token = "0x6004476")]
		[Address(RVA = "0x19965CC", Offset = "0x19965CC", VA = "0x19965CC", Slot = "6")]
		public virtual void Dispose()
		{
		}
	}

	[Token(Token = "0x20009A0")]
	public class tProgramChange : IDisposable
	{
		[Token(Token = "0x4003101")]
		[FieldOffset(Offset = "0x10")]
		private IntPtr swigCPtr;

		[Token(Token = "0x4003102")]
		[FieldOffset(Offset = "0x18")]
		protected bool swigCMemOwn;

		[Token(Token = "0x17000839")]
		public byte byProgramNum
		{
			[Token(Token = "0x6004480")]
			[Address(RVA = "0x1997ACC", Offset = "0x1997ACC", VA = "0x1997ACC")]
			get
			{
				return default;
			}
			[Token(Token = "0x600447F")]
			[Address(RVA = "0x1997A4C", Offset = "0x1997A4C", VA = "0x1997A4C")]
			set
			{
			}
		}

		[Token(Token = "0x6004479")]
		[Address(RVA = "0x1995600", Offset = "0x1995600", VA = "0x1995600")]
		internal tProgramChange(IntPtr cPtr, bool cMemoryOwn)
		{
		}

		[Token(Token = "0x600447A")]
		[Address(RVA = "0x1997818", Offset = "0x1997818", VA = "0x1997818")]
		public tProgramChange()
		{
		}

		[Token(Token = "0x600447B")]
		[Address(RVA = "0x19954F0", Offset = "0x19954F0", VA = "0x19954F0")]
		internal static IntPtr getCPtr(tProgramChange obj)
		{
			return default;
		}

		[Token(Token = "0x600447C")]
		[Address(RVA = "0x19978A0", Offset = "0x19978A0", VA = "0x19978A0", Slot = "5")]
		internal virtual void setCPtr(IntPtr cPtr)
		{
		}

		[Token(Token = "0x600447D")]
		[Address(RVA = "0x19978D4", Offset = "0x19978D4", VA = "0x19978D4", Slot = "1")]
		~tProgramChange()
		{
		}

		[Token(Token = "0x600447E")]
		[Address(RVA = "0x1997940", Offset = "0x1997940", VA = "0x1997940", Slot = "6")]
		public virtual void Dispose()
		{
		}
	}

	[Token(Token = "0x40030F3")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr swigCPtr;

	[Token(Token = "0x40030F4")]
	[FieldOffset(Offset = "0x18")]
	protected bool swigCMemOwn;

	[Token(Token = "0x1700081B")]
	public byte byChan
	{
		[Token(Token = "0x600441A")]
		[Address(RVA = "0x19947B4", Offset = "0x19947B4", VA = "0x19947B4")]
		get
		{
			return default;
		}
		[Token(Token = "0x6004419")]
		[Address(RVA = "0x1994734", Offset = "0x1994734", VA = "0x1994734")]
		set
		{
		}
	}

	[Token(Token = "0x1700081C")]
	public tGen Gen
	{
		[Token(Token = "0x600441C")]
		[Address(RVA = "0x1994928", Offset = "0x1994928", VA = "0x1994928")]
		get
		{
			return null;
		}
		[Token(Token = "0x600441B")]
		[Address(RVA = "0x1994824", Offset = "0x1994824", VA = "0x1994824")]
		set
		{
		}
	}

	[Token(Token = "0x1700081D")]
	public tCc Cc
	{
		[Token(Token = "0x600441E")]
		[Address(RVA = "0x1994B2C", Offset = "0x1994B2C", VA = "0x1994B2C")]
		get
		{
			return null;
		}
		[Token(Token = "0x600441D")]
		[Address(RVA = "0x1994A28", Offset = "0x1994A28", VA = "0x1994A28")]
		set
		{
		}
	}

	[Token(Token = "0x1700081E")]
	public tNoteOnOff NoteOnOff
	{
		[Token(Token = "0x6004420")]
		[Address(RVA = "0x1994D30", Offset = "0x1994D30", VA = "0x1994D30")]
		get
		{
			return null;
		}
		[Token(Token = "0x600441F")]
		[Address(RVA = "0x1994C2C", Offset = "0x1994C2C", VA = "0x1994C2C")]
		set
		{
		}
	}

	[Token(Token = "0x1700081F")]
	public tPitchBend PitchBend
	{
		[Token(Token = "0x6004422")]
		[Address(RVA = "0x1994F34", Offset = "0x1994F34", VA = "0x1994F34")]
		get
		{
			return null;
		}
		[Token(Token = "0x6004421")]
		[Address(RVA = "0x1994E30", Offset = "0x1994E30", VA = "0x1994E30")]
		set
		{
		}
	}

	[Token(Token = "0x17000820")]
	public tNoteAftertouch NoteAftertouch
	{
		[Token(Token = "0x6004424")]
		[Address(RVA = "0x1995138", Offset = "0x1995138", VA = "0x1995138")]
		get
		{
			return null;
		}
		[Token(Token = "0x6004423")]
		[Address(RVA = "0x1995034", Offset = "0x1995034", VA = "0x1995034")]
		set
		{
		}
	}

	[Token(Token = "0x17000821")]
	public tChanAftertouch ChanAftertouch
	{
		[Token(Token = "0x6004426")]
		[Address(RVA = "0x199533C", Offset = "0x199533C", VA = "0x199533C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6004425")]
		[Address(RVA = "0x1995238", Offset = "0x1995238", VA = "0x1995238")]
		set
		{
		}
	}

	[Token(Token = "0x17000822")]
	public tProgramChange ProgramChange
	{
		[Token(Token = "0x6004428")]
		[Address(RVA = "0x1995540", Offset = "0x1995540", VA = "0x1995540")]
		get
		{
			return null;
		}
		[Token(Token = "0x6004427")]
		[Address(RVA = "0x199543C", Offset = "0x199543C", VA = "0x199543C")]
		set
		{
		}
	}

	[Token(Token = "0x17000823")]
	public AkMIDIEventTypes byType
	{
		[Token(Token = "0x600442A")]
		[Address(RVA = "0x19956C0", Offset = "0x19956C0", VA = "0x19956C0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6004429")]
		[Address(RVA = "0x1995640", Offset = "0x1995640", VA = "0x1995640")]
		set
		{
		}
	}

	[Token(Token = "0x17000824")]
	public byte byOnOffNote
	{
		[Token(Token = "0x600442C")]
		[Address(RVA = "0x19957B0", Offset = "0x19957B0", VA = "0x19957B0")]
		get
		{
			return default;
		}
		[Token(Token = "0x600442B")]
		[Address(RVA = "0x1995730", Offset = "0x1995730", VA = "0x1995730")]
		set
		{
		}
	}

	[Token(Token = "0x17000825")]
	public byte byVelocity
	{
		[Token(Token = "0x600442E")]
		[Address(RVA = "0x19958A0", Offset = "0x19958A0", VA = "0x19958A0")]
		get
		{
			return default;
		}
		[Token(Token = "0x600442D")]
		[Address(RVA = "0x1995820", Offset = "0x1995820", VA = "0x1995820")]
		set
		{
		}
	}

	[Token(Token = "0x17000826")]
	public AkMIDICcTypes byCc
	{
		[Token(Token = "0x6004430")]
		[Address(RVA = "0x1995990", Offset = "0x1995990", VA = "0x1995990")]
		get
		{
			return default;
		}
		[Token(Token = "0x600442F")]
		[Address(RVA = "0x1995910", Offset = "0x1995910", VA = "0x1995910")]
		set
		{
		}
	}

	[Token(Token = "0x17000827")]
	public byte byCcValue
	{
		[Token(Token = "0x6004432")]
		[Address(RVA = "0x1995A80", Offset = "0x1995A80", VA = "0x1995A80")]
		get
		{
			return default;
		}
		[Token(Token = "0x6004431")]
		[Address(RVA = "0x1995A00", Offset = "0x1995A00", VA = "0x1995A00")]
		set
		{
		}
	}

	[Token(Token = "0x17000828")]
	public byte byValueLsb
	{
		[Token(Token = "0x6004434")]
		[Address(RVA = "0x1995B70", Offset = "0x1995B70", VA = "0x1995B70")]
		get
		{
			return default;
		}
		[Token(Token = "0x6004433")]
		[Address(RVA = "0x1995AF0", Offset = "0x1995AF0", VA = "0x1995AF0")]
		set
		{
		}
	}

	[Token(Token = "0x17000829")]
	public byte byValueMsb
	{
		[Token(Token = "0x6004436")]
		[Address(RVA = "0x1995C60", Offset = "0x1995C60", VA = "0x1995C60")]
		get
		{
			return default;
		}
		[Token(Token = "0x6004435")]
		[Address(RVA = "0x1995BE0", Offset = "0x1995BE0", VA = "0x1995BE0")]
		set
		{
		}
	}

	[Token(Token = "0x1700082A")]
	public byte byAftertouchNote
	{
		[Token(Token = "0x6004438")]
		[Address(RVA = "0x1995D50", Offset = "0x1995D50", VA = "0x1995D50")]
		get
		{
			return default;
		}
		[Token(Token = "0x6004437")]
		[Address(RVA = "0x1995CD0", Offset = "0x1995CD0", VA = "0x1995CD0")]
		set
		{
		}
	}

	[Token(Token = "0x1700082B")]
	public byte byNoteAftertouchValue
	{
		[Token(Token = "0x600443A")]
		[Address(RVA = "0x1995E40", Offset = "0x1995E40", VA = "0x1995E40")]
		get
		{
			return default;
		}
		[Token(Token = "0x6004439")]
		[Address(RVA = "0x1995DC0", Offset = "0x1995DC0", VA = "0x1995DC0")]
		set
		{
		}
	}

	[Token(Token = "0x1700082C")]
	public byte byChanAftertouchValue
	{
		[Token(Token = "0x600443C")]
		[Address(RVA = "0x1995F30", Offset = "0x1995F30", VA = "0x1995F30")]
		get
		{
			return default;
		}
		[Token(Token = "0x600443B")]
		[Address(RVA = "0x1995EB0", Offset = "0x1995EB0", VA = "0x1995EB0")]
		set
		{
		}
	}

	[Token(Token = "0x1700082D")]
	public byte byProgramNum
	{
		[Token(Token = "0x600443E")]
		[Address(RVA = "0x1996020", Offset = "0x1996020", VA = "0x1996020")]
		get
		{
			return default;
		}
		[Token(Token = "0x600443D")]
		[Address(RVA = "0x1995FA0", Offset = "0x1995FA0", VA = "0x1995FA0")]
		set
		{
		}
	}

	[Token(Token = "0x6004413")]
	[Address(RVA = "0x1994470", Offset = "0x1994470", VA = "0x1994470")]
	internal AkMIDIEvent(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	[Token(Token = "0x6004414")]
	[Address(RVA = "0x19944B0", Offset = "0x19944B0", VA = "0x19944B0")]
	public AkMIDIEvent()
	{
	}

	[Token(Token = "0x6004415")]
	[Address(RVA = "0x1994538", Offset = "0x1994538", VA = "0x1994538")]
	internal static IntPtr getCPtr(AkMIDIEvent obj)
	{
		return default;
	}

	[Token(Token = "0x6004416")]
	[Address(RVA = "0x1994588", Offset = "0x1994588", VA = "0x1994588", Slot = "5")]
	internal virtual void setCPtr(IntPtr cPtr)
	{
	}

	[Token(Token = "0x6004417")]
	[Address(RVA = "0x19945BC", Offset = "0x19945BC", VA = "0x19945BC", Slot = "1")]
	~AkMIDIEvent()
	{
	}

	[Token(Token = "0x6004418")]
	[Address(RVA = "0x1994628", Offset = "0x1994628", VA = "0x1994628", Slot = "6")]
	public virtual void Dispose()
	{
	}
}
