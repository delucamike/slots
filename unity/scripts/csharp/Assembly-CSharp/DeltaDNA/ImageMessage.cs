using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace DeltaDNA;

[Token(Token = "0x200081D")]
public class ImageMessage
{
	[Token(Token = "0x200081E")]
	public class EventArgs : System.EventArgs
	{
		[Token(Token = "0x17000521")]
		[field: Token(Token = "0x40029B1")]
		[field: FieldOffset(Offset = "0x10")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E9C8", Offset = "0x84E9C8")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84E9C8", Offset = "0x84E9C8")]
		public string ID
		{
			[Token(Token = "0x6002FDF")]
			[Address(RVA = "0xC8EB68", Offset = "0xC8EB68", VA = "0xC8EB68")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EA7C", Offset = "0x84EA7C")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002FE0")]
			[Address(RVA = "0xC8EB50", Offset = "0xC8EB50", VA = "0xC8EB50")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EA8C", Offset = "0x84EA8C")]
			set
			{
			}
		}

		[Token(Token = "0x17000522")]
		[field: Token(Token = "0x40029B2")]
		[field: FieldOffset(Offset = "0x18")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EA04", Offset = "0x84EA04")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84EA04", Offset = "0x84EA04")]
		public string ActionType
		{
			[Token(Token = "0x6002FE1")]
			[Address(RVA = "0xC8EB70", Offset = "0xC8EB70", VA = "0xC8EB70")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EA9C", Offset = "0x84EA9C")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002FE2")]
			[Address(RVA = "0xC8EB58", Offset = "0xC8EB58", VA = "0xC8EB58")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EAAC", Offset = "0x84EAAC")]
			set
			{
			}
		}

		[Token(Token = "0x17000523")]
		[field: Token(Token = "0x40029B3")]
		[field: FieldOffset(Offset = "0x20")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EA40", Offset = "0x84EA40")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84EA40", Offset = "0x84EA40")]
		public string ActionValue
		{
			[Token(Token = "0x6002FE3")]
			[Address(RVA = "0xC8EB78", Offset = "0xC8EB78", VA = "0xC8EB78")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EABC", Offset = "0x84EABC")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002FE4")]
			[Address(RVA = "0xC8EB60", Offset = "0xC8EB60", VA = "0xC8EB60")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EACC", Offset = "0x84EACC")]
			set
			{
			}
		}

		[Token(Token = "0x6002FDE")]
		[Address(RVA = "0xC8EAC0", Offset = "0xC8EAC0", VA = "0xC8EAC0")]
		public EventArgs(string id, string type, string value)
		{
		}

		[Token(Token = "0x6002FE5")]
		[Address(RVA = "0xC8EB80", Offset = "0xC8EB80", VA = "0xC8EB80")]
		internal static EventArgs Create(string platform, string id, string type, object value)
		{
			return null;
		}
	}

	[Token(Token = "0x200081F")]
	public class StoreEventArgs : EventArgs
	{
		[Token(Token = "0x6002FE6")]
		[Address(RVA = "0xC8ECD8", Offset = "0xC8ECD8", VA = "0xC8ECD8")]
		public StoreEventArgs(string platform, string id, string type, object value)
		{
		}
	}

	[Token(Token = "0x2000820")]
	private class SpriteMap : MonoBehaviour
	{
		[Token(Token = "0x40029B4")]
		[FieldOffset(Offset = "0x18")]
		private ImageMessageStore store;

		[Token(Token = "0x40029B5")]
		[FieldOffset(Offset = "0x20")]
		private Dictionary<string, object> configuration;

		[Token(Token = "0x40029B6")]
		[FieldOffset(Offset = "0x28")]
		private Texture2D texture;

		[Token(Token = "0x17000524")]
		[field: Token(Token = "0x40029B7")]
		[field: FieldOffset(Offset = "0x30")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EADC", Offset = "0x84EADC")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84EADC", Offset = "0x84EADC")]
		public string URL
		{
			[Token(Token = "0x6002FE8")]
			[Address(RVA = "0xC8AE70", Offset = "0xC8AE70", VA = "0xC8AE70")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EB90", Offset = "0x84EB90")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002FE9")]
			[Address(RVA = "0xC8F8D8", Offset = "0xC8F8D8", VA = "0xC8F8D8")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EBA0", Offset = "0x84EBA0")]
			private set
			{
			}
		}

		[Token(Token = "0x17000525")]
		[field: Token(Token = "0x40029B8")]
		[field: FieldOffset(Offset = "0x38")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EB18", Offset = "0x84EB18")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84EB18", Offset = "0x84EB18")]
		public int Width
		{
			[Token(Token = "0x6002FEA")]
			[Address(RVA = "0xC8F8E0", Offset = "0xC8F8E0", VA = "0xC8F8E0")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EBB0", Offset = "0x84EBB0")]
			get
			{
				return default;
			}
			[Token(Token = "0x6002FEB")]
			[Address(RVA = "0xC8F8E8", Offset = "0xC8F8E8", VA = "0xC8F8E8")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EBC0", Offset = "0x84EBC0")]
			private set
			{
			}
		}

		[Token(Token = "0x17000526")]
		[field: Token(Token = "0x40029B9")]
		[field: FieldOffset(Offset = "0x3C")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EB54", Offset = "0x84EB54")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84EB54", Offset = "0x84EB54")]
		public int Height
		{
			[Token(Token = "0x6002FEC")]
			[Address(RVA = "0xC8F8F0", Offset = "0xC8F8F0", VA = "0xC8F8F0")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EBD0", Offset = "0x84EBD0")]
			get
			{
				return default;
			}
			[Token(Token = "0x6002FED")]
			[Address(RVA = "0xC8F8F8", Offset = "0xC8F8F8", VA = "0xC8F8F8")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EBE0", Offset = "0x84EBE0")]
			private set
			{
			}
		}

		[Token(Token = "0x17000527")]
		public Texture Texture
		{
			[Token(Token = "0x6002FF0")]
			[Address(RVA = "0xC8AE78", Offset = "0xC8AE78", VA = "0xC8AE78")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000528")]
		public Texture Background
		{
			[Token(Token = "0x6002FF1")]
			[Address(RVA = "0xC8B1A8", Offset = "0xC8B1A8", VA = "0xC8B1A8")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000529")]
		public List<Texture> Buttons
		{
			[Token(Token = "0x6002FF2")]
			[Address(RVA = "0xC8B90C", Offset = "0xC8B90C", VA = "0xC8B90C")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6002FE7")]
		[Address(RVA = "0xC8F8D0", Offset = "0xC8F8D0", VA = "0xC8F8D0")]
		public SpriteMap()
		{
		}

		[Token(Token = "0x6002FEE")]
		[Address(RVA = "0xC89644", Offset = "0xC89644", VA = "0xC89644")]
		public void Build(DDNA ddna, Dictionary<string, object> configuration)
		{
		}

		[Token(Token = "0x6002FEF")]
		[Address(RVA = "0xC8AD60", Offset = "0xC8AD60", VA = "0xC8AD60")]
		public void LoadResource(Action<string> callback)
		{
		}

		[Token(Token = "0x6002FF3")]
		[Address(RVA = "0xC8F9C0", Offset = "0xC8F9C0", VA = "0xC8F9C0")]
		public Texture2D GetSubRegion(int x, int y, int width, int height)
		{
			return null;
		}

		[Token(Token = "0x6002FF4")]
		[Address(RVA = "0xC8FB00", Offset = "0xC8FB00", VA = "0xC8FB00")]
		public Texture2D GetSubRegion(Rect rect)
		{
			return null;
		}
	}

	[Token(Token = "0x2000821")]
	private class Layer : MonoBehaviour
	{
		[Token(Token = "0x40029BA")]
		[FieldOffset(Offset = "0x18")]
		protected DDNA ddna;

		[Token(Token = "0x40029BB")]
		[FieldOffset(Offset = "0x20")]
		protected GameObject parent;

		[Token(Token = "0x40029BC")]
		[FieldOffset(Offset = "0x28")]
		protected ImageMessage imageMessage;

		[Token(Token = "0x40029BD")]
		[FieldOffset(Offset = "0x30")]
		protected List<Action> actions;

		[Token(Token = "0x40029BE")]
		[FieldOffset(Offset = "0x38")]
		protected int depth;

		[Token(Token = "0x40029BF")]
		[FieldOffset(Offset = "0x0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EC00", Offset = "0x84EC00")]
		private static Action _003C_003Ef__am_0024cache0;

		[Token(Token = "0x40029C0")]
		[FieldOffset(Offset = "0x8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EC10", Offset = "0x84EC10")]
		private static Action _003C_003Ef__am_0024cache1;

		[Token(Token = "0x6002FF5")]
		[Address(RVA = "0xC8C868", Offset = "0xC8C868", VA = "0xC8C868")]
		public Layer()
		{
		}

		[Token(Token = "0x6002FF6")]
		[Address(RVA = "0xC8D208", Offset = "0xC8D208", VA = "0xC8D208")]
		protected void RegisterAction()
		{
		}

		[Token(Token = "0x6002FF7")]
		[Address(RVA = "0xC8C8D8", Offset = "0xC8C8D8", VA = "0xC8C8D8")]
		protected void RegisterAction(Dictionary<string, object> action, string id)
		{
		}

		[Token(Token = "0x6002FF8")]
		[Address(RVA = "0xC8E0EC", Offset = "0xC8E0EC", VA = "0xC8E0EC")]
		protected void PositionObject(GameObject obj, Rect position)
		{
		}

		[Token(Token = "0x6002FF9")]
		[Address(RVA = "0xC8EF60", Offset = "0xC8EF60", VA = "0xC8EF60")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EC20", Offset = "0x84EC20")]
		private static void _003CRegisterAction_003Em__0()
		{
		}

		[Token(Token = "0x6002FFA")]
		[Address(RVA = "0xC8EF64", Offset = "0xC8EF64", VA = "0xC8EF64")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EC30", Offset = "0x84EC30")]
		private static void _003CRegisterAction_003Em__1()
		{
		}
	}

	[Token(Token = "0x2000822")]
	private class ShimLayer : Layer
	{
		[Token(Token = "0x40029C1")]
		[FieldOffset(Offset = "0x40")]
		private Texture2D texture;

		[Token(Token = "0x40029C2")]
		[FieldOffset(Offset = "0x48")]
		private readonly byte dimmedMaskAlpha;

		[Token(Token = "0x6002FFB")]
		[Address(RVA = "0xC8F4B4", Offset = "0xC8F4B4", VA = "0xC8F4B4")]
		public ShimLayer()
		{
		}

		[Token(Token = "0x6002FFC")]
		[Address(RVA = "0xC8AE80", Offset = "0xC8AE80", VA = "0xC8AE80")]
		public void Build(DDNA ddna, GameObject parent, ImageMessage imageMessage, Dictionary<string, object> config, int depth)
		{
		}

		[Token(Token = "0x6002FFD")]
		[Address(RVA = "0xC8F4C0", Offset = "0xC8F4C0", VA = "0xC8F4C0")]
		private void Start()
		{
		}

		[Token(Token = "0x6002FFE")]
		[Address(RVA = "0xC8F824", Offset = "0xC8F824", VA = "0xC8F824")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EC60", Offset = "0x84EC60")]
		private void _003CStart_003Em__0()
		{
		}
	}

	[Token(Token = "0x2000823")]
	private class BackgroundLayer : Layer
	{
		[Token(Token = "0x40029C3")]
		[FieldOffset(Offset = "0x40")]
		private Texture texture;

		[Token(Token = "0x40029C4")]
		[FieldOffset(Offset = "0x48")]
		private Rect position;

		[Token(Token = "0x40029C5")]
		[FieldOffset(Offset = "0x58")]
		private float scale;

		[Token(Token = "0x1700052A")]
		public Rect Position
		{
			[Token(Token = "0x6003001")]
			[Address(RVA = "0xC8DD9C", Offset = "0xC8DD9C", VA = "0xC8DD9C")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x1700052B")]
		public float Scale
		{
			[Token(Token = "0x6003002")]
			[Address(RVA = "0xC8DDA8", Offset = "0xC8DDA8", VA = "0xC8DDA8")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x6002FFF")]
		[Address(RVA = "0xC8C864", Offset = "0xC8C864", VA = "0xC8C864")]
		public BackgroundLayer()
		{
		}

		[Token(Token = "0x6003000")]
		[Address(RVA = "0xC8B5C4", Offset = "0xC8B5C4", VA = "0xC8B5C4")]
		public void Build(DDNA ddna, GameObject parent, ImageMessage imageMessage, Dictionary<string, object> layout, Texture texture, int depth)
		{
		}

		[Token(Token = "0x6003003")]
		[Address(RVA = "0xC8DDB0", Offset = "0xC8DDB0", VA = "0xC8DDB0")]
		private void Start()
		{
		}

		[Token(Token = "0x6003004")]
		[Address(RVA = "0xC8D2D0", Offset = "0xC8D2D0", VA = "0xC8D2D0")]
		private Rect RenderAsCover(Dictionary<string, object> rules)
		{
			return default;
		}

		[Token(Token = "0x6003005")]
		[Address(RVA = "0xC8D6B0", Offset = "0xC8D6B0", VA = "0xC8D6B0")]
		private Rect RenderAsContain(Dictionary<string, object> rules)
		{
			return default;
		}

		[Token(Token = "0x6003006")]
		[Address(RVA = "0xC8E37C", Offset = "0xC8E37C", VA = "0xC8E37C")]
		private float GetConstraintPixels(string constraint, float edge)
		{
			return default;
		}

		[Token(Token = "0x6003007")]
		[Address(RVA = "0xC8E52C", Offset = "0xC8E52C", VA = "0xC8E52C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84EC70", Offset = "0x84EC70")]
		private void _003CStart_003Em__0()
		{
		}
	}

	[Token(Token = "0x2000824")]
	private class ButtonsLayer : Layer
	{
		[Token(Token = "0x40029C6")]
		[FieldOffset(Offset = "0x40")]
		private List<Texture> textures;

		[Token(Token = "0x40029C7")]
		[FieldOffset(Offset = "0x48")]
		private List<Rect> positions;

		[Token(Token = "0x6003008")]
		[Address(RVA = "0xC8E5D8", Offset = "0xC8E5D8", VA = "0xC8E5D8")]
		public ButtonsLayer()
		{
		}

		[Token(Token = "0x6003009")]
		[Address(RVA = "0xC8C1A0", Offset = "0xC8C1A0", VA = "0xC8C1A0")]
		public void Build(DDNA ddna, GameObject parent, ImageMessage imageMessage, Dictionary<string, object> orientation, List<Texture> textures, BackgroundLayer content, int depth)
		{
		}

		[Token(Token = "0x600300A")]
		[Address(RVA = "0xC8E66C", Offset = "0xC8E66C", VA = "0xC8E66C")]
		private void Start()
		{
		}
	}

	[Token(Token = "0x40029A2")]
	[FieldOffset(Offset = "0x10")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E810", Offset = "0x84E810")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84E810", Offset = "0x84E810")]
	private Action m_OnDidReceiveResources;

	[Token(Token = "0x40029A3")]
	[FieldOffset(Offset = "0x18")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E84C", Offset = "0x84E84C")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84E84C", Offset = "0x84E84C")]
	private Action<string> m_OnDidFailToReceiveResources;

	[Token(Token = "0x40029A4")]
	[FieldOffset(Offset = "0x20")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E888", Offset = "0x84E888")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84E888", Offset = "0x84E888")]
	private Action<EventArgs> m_OnDismiss;

	[Token(Token = "0x40029A5")]
	[FieldOffset(Offset = "0x28")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E8C4", Offset = "0x84E8C4")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84E8C4", Offset = "0x84E8C4")]
	private Action<EventArgs> m_OnAction;

	[Token(Token = "0x40029A6")]
	[FieldOffset(Offset = "0x30")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E900", Offset = "0x84E900")]
	[AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84E900", Offset = "0x84E900")]
	private Action<EventArgs> m_OnStore;

	[Token(Token = "0x40029A7")]
	[FieldOffset(Offset = "0x38")]
	private readonly DDNA ddna;

	[Token(Token = "0x40029A8")]
	[FieldOffset(Offset = "0x40")]
	private Dictionary<string, object> configuration;

	[Token(Token = "0x40029A9")]
	[FieldOffset(Offset = "0x48")]
	private GameObject gameObject;

	[Token(Token = "0x40029AA")]
	[FieldOffset(Offset = "0x50")]
	private SpriteMap spriteMap;

	[Token(Token = "0x40029AB")]
	[FieldOffset(Offset = "0x58")]
	private int depth;

	[Token(Token = "0x40029AC")]
	[FieldOffset(Offset = "0x5C")]
	private bool showing;

	[Token(Token = "0x40029AD")]
	[FieldOffset(Offset = "0x60")]
	private Engagement engagement;

	[Token(Token = "0x40029AE")]
	[FieldOffset(Offset = "0x68")]
	private string name;

	[Token(Token = "0x40029B0")]
	[FieldOffset(Offset = "0x0")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E978", Offset = "0x84E978")]
	private static Action<string> _003C_003Ef__am_0024cache0;

	[Token(Token = "0x17000520")]
	[field: Token(Token = "0x40029AF")]
	[field: FieldOffset(Offset = "0x70")]
	[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E93C", Offset = "0x84E93C")]
	[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84E93C", Offset = "0x84E93C")]
	public Dictionary<string, object> Parameters
	{
		[Token(Token = "0x6002FDA")]
		[Address(RVA = "0xC8C7C4", Offset = "0xC8C7C4", VA = "0xC8C7C4")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E988", Offset = "0x84E988")]
		get
		{
			return null;
		}
		[Token(Token = "0x6002FDB")]
		[Address(RVA = "0xC8AC28", Offset = "0xC8AC28", VA = "0xC8AC28")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E998", Offset = "0x84E998")]
		private set
		{
		}
	}

	[Token(Token = "0x14000110")]
	public event Action OnDidReceiveResources
	{
		[Token(Token = "0x6002FC6")]
		[Address(RVA = "0xC8999C", Offset = "0xC8999C", VA = "0xC8999C")]
		add
		{
		}
		[Token(Token = "0x6002FC7")]
		[Address(RVA = "0xC89A84", Offset = "0xC89A84", VA = "0xC89A84")]
		remove
		{
		}
	}

	[Token(Token = "0x14000111")]
	public event Action<string> OnDidFailToReceiveResources
	{
		[Token(Token = "0x6002FC8")]
		[Address(RVA = "0xC89B6C", Offset = "0xC89B6C", VA = "0xC89B6C")]
		add
		{
		}
		[Token(Token = "0x6002FC9")]
		[Address(RVA = "0xC89C54", Offset = "0xC89C54", VA = "0xC89C54")]
		remove
		{
		}
	}

	[Token(Token = "0x14000112")]
	public event Action<EventArgs> OnDismiss
	{
		[Token(Token = "0x6002FCA")]
		[Address(RVA = "0xC89D3C", Offset = "0xC89D3C", VA = "0xC89D3C")]
		add
		{
		}
		[Token(Token = "0x6002FCB")]
		[Address(RVA = "0xC89E24", Offset = "0xC89E24", VA = "0xC89E24")]
		remove
		{
		}
	}

	[Token(Token = "0x14000113")]
	public event Action<EventArgs> OnAction
	{
		[Token(Token = "0x6002FCC")]
		[Address(RVA = "0xC89F0C", Offset = "0xC89F0C", VA = "0xC89F0C")]
		add
		{
		}
		[Token(Token = "0x6002FCD")]
		[Address(RVA = "0xC89FF4", Offset = "0xC89FF4", VA = "0xC89FF4")]
		remove
		{
		}
	}

	[Token(Token = "0x14000114")]
	public event Action<EventArgs> OnStore
	{
		[Token(Token = "0x6002FCE")]
		[Address(RVA = "0xC8A0DC", Offset = "0xC8A0DC", VA = "0xC8A0DC")]
		add
		{
		}
		[Token(Token = "0x6002FCF")]
		[Address(RVA = "0xC8A1C4", Offset = "0xC8A1C4", VA = "0xC8A1C4")]
		remove
		{
		}
	}

	[Token(Token = "0x6002FC5")]
	[Address(RVA = "0xC89440", Offset = "0xC89440", VA = "0xC89440")]
	private ImageMessage(DDNA ddna, Dictionary<string, object> configuration, string name, int depth, Engagement engagement)
	{
	}

	[Token(Token = "0x6002FD0")]
	[Address(RVA = "0xC8A2AC", Offset = "0xC8A2AC", VA = "0xC8A2AC")]
	private void redraw()
	{
	}

	[Token(Token = "0x6002FD1")]
	[Address(RVA = "0xC835D0", Offset = "0xC835D0", VA = "0xC835D0")]
	public static ImageMessage Create(Engagement engagement)
	{
		return null;
	}

	[Token(Token = "0x6002FD2")]
	[Address(RVA = "0xC8A958", Offset = "0xC8A958", VA = "0xC8A958")]
	public static ImageMessage Create(Engagement engagement, Dictionary<string, object> options)
	{
		return null;
	}

	[Token(Token = "0x6002FD3")]
	[Address(RVA = "0xC8A4A4", Offset = "0xC8A4A4", VA = "0xC8A4A4")]
	public static ImageMessage Create(DDNA ddna, Engagement engagement, Dictionary<string, object> options)
	{
		return null;
	}

	[Token(Token = "0x6002FD4")]
	[Address(RVA = "0xC8A9E4", Offset = "0xC8A9E4", VA = "0xC8A9E4")]
	private static bool ValidConfiguration(Dictionary<string, object> c)
	{
		return default;
	}

	[Token(Token = "0x6002FD5")]
	[Address(RVA = "0xC8AC30", Offset = "0xC8AC30", VA = "0xC8AC30")]
	public void FetchResources()
	{
	}

	[Token(Token = "0x6002FD6")]
	[Address(RVA = "0xC8ACFC", Offset = "0xC8ACFC", VA = "0xC8ACFC")]
	public bool IsReady()
	{
		return default;
	}

	[Token(Token = "0x6002FD7")]
	[Address(RVA = "0xC70970", Offset = "0xC70970", VA = "0xC70970")]
	public void Show()
	{
	}

	[Token(Token = "0x6002FD8")]
	[Address(RVA = "0xC8C73C", Offset = "0xC8C73C", VA = "0xC8C73C")]
	public bool IsShowing()
	{
		return default;
	}

	[Token(Token = "0x6002FD9")]
	[Address(RVA = "0xC8C744", Offset = "0xC8C744", VA = "0xC8C744")]
	public void Close()
	{
	}

	[Token(Token = "0x6002FDC")]
	[Address(RVA = "0xC8C7CC", Offset = "0xC8C7CC", VA = "0xC8C7CC")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E9A8", Offset = "0x84E9A8")]
	private void _003CFetchResources_003Em__0(string error)
	{
	}

	[Token(Token = "0x6002FDD")]
	[Address(RVA = "0xC8C860", Offset = "0xC8C860", VA = "0xC8C860")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84E9B8", Offset = "0x84E9B8")]
	private static void _003CShow_003Em__1(string e)
	{
	}
}
