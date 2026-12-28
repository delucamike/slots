using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Networking;

namespace DDI.Networking;

[Token(Token = "0x20007E1")]
public class DDINetworkController : MonoBehaviour
{
	[Token(Token = "0x2000E27")]
	[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84B938", Offset = "0x84B938")]
	private sealed class _003CInvokeCoroutine_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
	{
		[Token(Token = "0x40046F7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal WWWForm _003CformData_003E__0;

		[Token(Token = "0x40046F8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal string _003CjsonString_003E__0;

		[Token(Token = "0x40046F9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal object data;

		[Token(Token = "0x40046FA")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal string contentType;

		[Token(Token = "0x40046FB")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal UnityWebRequest _003Crequest_003E__0;

		[Token(Token = "0x40046FC")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		internal string methodType;

		[Token(Token = "0x40046FD")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		internal string url;

		[Token(Token = "0x40046FE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		internal NameValueCollection customHeaders;

		[Token(Token = "0x40046FF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		internal HttpHelperResponse _003Cresponse_003E__0;

		[Token(Token = "0x4004700")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		internal Dictionary<string, string>.Enumerator _0024locvar0;

		[Token(Token = "0x4004701")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
		internal OnRequestCompleteDelegate onComplete;

		[Token(Token = "0x4004702")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
		internal object _0024current;

		[Token(Token = "0x4004703")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x88")]
		internal bool _0024disposing;

		[Token(Token = "0x4004704")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
		internal int _0024PC;

		[Token(Token = "0x17000DDB")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
		{
			[Token(Token = "0x6005AD3")]
			[Address(RVA = "0x958D70", Offset = "0x958D70", VA = "0x958D70", Slot = "8")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000DDC")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6005AD4")]
			[Address(RVA = "0x958D78", Offset = "0x958D78", VA = "0x958D78", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6005AD1")]
		[Address(RVA = "0x957CE4", Offset = "0x957CE4", VA = "0x957CE4")]
		[DebuggerHidden]
		public _003CInvokeCoroutine_003Ec__Iterator0()
		{
		}

		[Token(Token = "0x6005AD2")]
		[Address(RVA = "0x958060", Offset = "0x958060", VA = "0x958060", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6005AD5")]
		[Address(RVA = "0x958D80", Offset = "0x958D80", VA = "0x958D80", Slot = "7")]
		[DebuggerHidden]
		public void Dispose()
		{
		}

		[Token(Token = "0x6005AD6")]
		[Address(RVA = "0x958D94", Offset = "0x958D94", VA = "0x958D94", Slot = "6")]
		[DebuggerHidden]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x4002858")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private static DDINetworkController controller;

	[Token(Token = "0x170004A3")]
	private static DDINetworkController instance
	{
		[Token(Token = "0x6002CD0")]
		[Address(RVA = "0x957894", Offset = "0x957894", VA = "0x957894")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002CCF")]
	[Address(RVA = "0x95788C", Offset = "0x95788C", VA = "0x95788C")]
	private DDINetworkController()
	{
	}

	[Token(Token = "0x6002CD1")]
	[Address(RVA = "0x957B20", Offset = "0x957B20", VA = "0x957B20")]
	private void Init()
	{
	}

	[Token(Token = "0x6002CD2")]
	[Address(RVA = "0x957B24", Offset = "0x957B24", VA = "0x957B24")]
	public static void Invoke(string url, [Optional] object data, [Optional][DefaultParameterValue("application/json")] string contentType, [Optional][DefaultParameterValue("POST")] string methodType, [Optional][DefaultParameterValue(3)] EncodingType encodingType, [Optional] ICredentials credentials, [Optional] NameValueCollection customHeaders, [Optional] OnRequestCompleteDelegate onComplete)
	{
	}

	[Token(Token = "0x6002CD3")]
	[Address(RVA = "0x957C00", Offset = "0x957C00", VA = "0x957C00")]
	[DebuggerHidden]
	private IEnumerator InvokeCoroutine(string url, [Optional] object data, [Optional][DefaultParameterValue("application/json")] string contentType, [Optional][DefaultParameterValue("POST")] string methodType, [Optional][DefaultParameterValue(3)] EncodingType encodingType, [Optional] ICredentials credentials, [Optional] NameValueCollection customHeaders, [Optional] OnRequestCompleteDelegate onComplete)
	{
		return null;
	}

	[Token(Token = "0x6002CD4")]
	[Address(RVA = "0x957CEC", Offset = "0x957CEC", VA = "0x957CEC")]
	private static WWWForm DataToUrlEncoding(object data)
	{
		return null;
	}

	[Token(Token = "0x6002CD5")]
	[Address(RVA = "0x957EB4", Offset = "0x957EB4", VA = "0x957EB4")]
	private static string DataToJson(object data)
	{
		return null;
	}

	[Token(Token = "0x6002CD6")]
	[Address(RVA = "0x957EC0", Offset = "0x957EC0", VA = "0x957EC0")]
	public static byte[] GetBytes(EncodingType encodingType, string data)
	{
		return null;
	}

	[Token(Token = "0x6002CD7")]
	[Address(RVA = "0x957F50", Offset = "0x957F50", VA = "0x957F50")]
	public static Encoding GetEncoding(EncodingType encodingType)
	{
		return null;
	}
}
