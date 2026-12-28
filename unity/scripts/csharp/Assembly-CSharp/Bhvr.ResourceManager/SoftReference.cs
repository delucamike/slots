using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Bhvr.ResourceManager.Editor;
using Il2CppDummyDll;
using UnityEngine;

namespace Bhvr.ResourceManager;

[Serializable]
[Token(Token = "0x2000778")]
public sealed class SoftReference : SoftReferenceEditor
{
	[Token(Token = "0x2000779")]
	public sealed class Resources : Resources<Resources>
	{
		[Token(Token = "0x400275A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private Dictionary<string, UnityEngine.Object> _resources;

		[Token(Token = "0x6002A7D")]
		[Address(RVA = "0x195B540", Offset = "0x195B540", VA = "0x195B540")]
		private Resources()
		{
		}

		[Token(Token = "0x6002A7E")]
		[Address(RVA = "0x195B4B0", Offset = "0x195B4B0", VA = "0x195B4B0")]
		public UnityEngine.Object GetResource(SoftReference softReference)
		{
			return null;
		}

		[Token(Token = "0x6002A7F")]
		public T GetResource<T>(SoftReference id) where T : UnityEngine.Object
		{
			return null;
		}

		[Token(Token = "0x6002A80")]
		[Address(RVA = "0x195B5B8", Offset = "0x195B5B8", VA = "0x195B5B8")]
		public new static Resources GetResources(ResourceAccess[] resourcesAccesses)
		{
			return null;
		}
	}

	[Token(Token = "0x200077A")]
	public class SoftReferenceAsyncRequest : ResourcesAsyncRequest<Resources>
	{
		[Token(Token = "0x6002A81")]
		[Address(RVA = "0x195B3CC", Offset = "0x195B3CC", VA = "0x195B3CC")]
		public SoftReferenceAsyncRequest(Context context, HashSet<string> resourceKey, [Optional] ResourceDatabaseNotification callback)
		{
		}

		[Token(Token = "0x6002A82")]
		[Address(RVA = "0x195C59C", Offset = "0x195C59C", VA = "0x195C59C", Slot = "7")]
		internal override Resources CreateResources(ResourceAccess[] resourceAccesses)
		{
			return null;
		}
	}

	[Token(Token = "0x200077B")]
	internal sealed class WaitForLoadSoftReferenceAsync : WaitForLoadResourcesAsync<SoftReferenceAsyncRequest, Resources>
	{
		[Token(Token = "0x6002A83")]
		[Address(RVA = "0x195A624", Offset = "0x195A624", VA = "0x195A624")]
		public WaitForLoadSoftReferenceAsync(ResourcesDefinition definition, SoftReferenceAsyncRequest asyncResult)
		{
		}
	}

	[Token(Token = "0x200077C")]
	public sealed class ResourceAsyncRequest : SoftReferenceAsyncRequest
	{
		[Token(Token = "0x400275B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		private SoftReference _softReference;

		[Token(Token = "0x6002A84")]
		[Address(RVA = "0x195A560", Offset = "0x195A560", VA = "0x195A560")]
		public ResourceAsyncRequest(SoftReference softReference, Context context, [Optional] ResourceDatabaseNotification callback)
		{
		}

		[Token(Token = "0x6002A85")]
		[Address(RVA = "0x195B444", Offset = "0x195B444", VA = "0x195B444")]
		public UnityEngine.Object GetResource()
		{
			return null;
		}

		[Token(Token = "0x6002A86")]
		public T GetResource<T>() where T : UnityEngine.Object
		{
			return null;
		}
	}

	[Token(Token = "0x200077D")]
	[AttributeAttribute(Name = "DefaultMemberAttribute", RVA = "0x8496DC", Offset = "0x8496DC")]
	public sealed class ResourcesAsyncRequest : IEnumerator
	{
		[Token(Token = "0x2000E05")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8499B8", Offset = "0x8499B8")]
		private sealed class _003CLoadAsync_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
		{
			[Token(Token = "0x4004627")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal IEnumerator[] _003Crequests_003E__0;

			[Token(Token = "0x4004628")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			internal float _003Cduration_003E__0;

			[Token(Token = "0x4004629")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
			internal IEnumerable<SoftReference> softReferences;

			[Token(Token = "0x400462A")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
			internal ResourcesAsyncRequest _0024this;

			[Token(Token = "0x400462B")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
			internal object _0024current;

			[Token(Token = "0x400462C")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
			internal bool _0024disposing;

			[Token(Token = "0x400462D")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
			internal int _0024PC;

			[Token(Token = "0x17000DA5")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
			{
				[Token(Token = "0x6005A13")]
				[Address(RVA = "0x195C34C", Offset = "0x195C34C", VA = "0x195C34C", Slot = "8")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x17000DA6")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x6005A14")]
				[Address(RVA = "0x195C354", Offset = "0x195C354", VA = "0x195C354", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x6005A11")]
			[Address(RVA = "0x195B804", Offset = "0x195B804", VA = "0x195B804")]
			[DebuggerHidden]
			public _003CLoadAsync_003Ec__Iterator0()
			{
			}

			[Token(Token = "0x6005A12")]
			[Address(RVA = "0x195C244", Offset = "0x195C244", VA = "0x195C244", Slot = "5")]
			public bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x6005A15")]
			[Address(RVA = "0x195C35C", Offset = "0x195C35C", VA = "0x195C35C", Slot = "7")]
			[DebuggerHidden]
			public void Dispose()
			{
			}

			[Token(Token = "0x6005A16")]
			[Address(RVA = "0x195C370", Offset = "0x195C370", VA = "0x195C370", Slot = "6")]
			[DebuggerHidden]
			public void Reset()
			{
			}
		}

		[Token(Token = "0x2000E06")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849A18", Offset = "0x849A18")]
		private sealed class _003CLoadAsyncResourcesDefinition_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
		{
			[Token(Token = "0x400462E")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal HashSet<string> resourceKeys;

			[Token(Token = "0x400462F")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			internal SoftReferenceAsyncRequest _003Crequest_003E__0;

			[Token(Token = "0x4004630")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
			internal ResourcesDefinition definition;

			[Token(Token = "0x4004631")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
			internal HashSet<SoftReference> softReferences;

			[Token(Token = "0x4004632")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
			internal ResourcesAsyncRequest _0024this;

			[Token(Token = "0x4004633")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
			internal object _0024current;

			[Token(Token = "0x4004634")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
			internal bool _0024disposing;

			[Token(Token = "0x4004635")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x44")]
			internal int _0024PC;

			[Token(Token = "0x17000DA7")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
			{
				[Token(Token = "0x6005A19")]
				[Address(RVA = "0x195C514", Offset = "0x195C514", VA = "0x195C514", Slot = "8")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x17000DA8")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x6005A1A")]
				[Address(RVA = "0x195C51C", Offset = "0x195C51C", VA = "0x195C51C", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x6005A17")]
			[Address(RVA = "0x195BDAC", Offset = "0x195BDAC", VA = "0x195BDAC")]
			[DebuggerHidden]
			public _003CLoadAsyncResourcesDefinition_003Ec__Iterator1()
			{
			}

			[Token(Token = "0x6005A18")]
			[Address(RVA = "0x195C3D4", Offset = "0x195C3D4", VA = "0x195C3D4", Slot = "5")]
			public bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x6005A1B")]
			[Address(RVA = "0x195C524", Offset = "0x195C524", VA = "0x195C524", Slot = "7")]
			[DebuggerHidden]
			public void Dispose()
			{
			}

			[Token(Token = "0x6005A1C")]
			[Address(RVA = "0x195C538", Offset = "0x195C538", VA = "0x195C538", Slot = "6")]
			[DebuggerHidden]
			public void Reset()
			{
			}
		}

		[Token(Token = "0x400275C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private Dictionary<SoftReference, UnityEngine.Object> _softReferenceToResource;

		[Token(Token = "0x400275D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private float _requestCount;

		[Token(Token = "0x17000450")]
		[field: Token(Token = "0x400275E")]
		[field: Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849714", Offset = "0x849714")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x849714", Offset = "0x849714")]
		public Context Context
		{
			[Token(Token = "0x6002A88")]
			[Address(RVA = "0x195B79C", Offset = "0x195B79C", VA = "0x195B79C")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8498B8", Offset = "0x8498B8")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002A89")]
			[Address(RVA = "0x195B700", Offset = "0x195B700", VA = "0x195B700")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8498C8", Offset = "0x8498C8")]
			private set
			{
			}
		}

		[Token(Token = "0x17000451")]
		[field: Token(Token = "0x400275F")]
		[field: Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849750", Offset = "0x849750")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x849750", Offset = "0x849750")]
		public bool IsDone
		{
			[Token(Token = "0x6002A8A")]
			[Address(RVA = "0x195B7A4", Offset = "0x195B7A4", VA = "0x195B7A4")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8498D8", Offset = "0x8498D8")]
			get
			{
				return default;
			}
			[Token(Token = "0x6002A8B")]
			[Address(RVA = "0x195B7AC", Offset = "0x195B7AC", VA = "0x195B7AC")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8498E8", Offset = "0x8498E8")]
			private set
			{
			}
		}

		[Token(Token = "0x17000452")]
		[field: Token(Token = "0x4002760")]
		[field: Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84978C", Offset = "0x84978C")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84978C", Offset = "0x84978C")]
		public float TotalLoadingTime
		{
			[Token(Token = "0x6002A8C")]
			[Address(RVA = "0x195B7B8", Offset = "0x195B7B8", VA = "0x195B7B8")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8498F8", Offset = "0x8498F8")]
			get
			{
				return default;
			}
			[Token(Token = "0x6002A8D")]
			[Address(RVA = "0x195B7C0", Offset = "0x195B7C0", VA = "0x195B7C0")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849908", Offset = "0x849908")]
			private set
			{
			}
		}

		[Token(Token = "0x17000453")]
		[field: Token(Token = "0x4002761")]
		[field: Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8497C8", Offset = "0x8497C8")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x8497C8", Offset = "0x8497C8")]
		public bool IsError
		{
			[Token(Token = "0x6002A8E")]
			[Address(RVA = "0x195B7C8", Offset = "0x195B7C8", VA = "0x195B7C8")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849918", Offset = "0x849918")]
			get
			{
				return default;
			}
			[Token(Token = "0x6002A8F")]
			[Address(RVA = "0x195B7D0", Offset = "0x195B7D0", VA = "0x195B7D0")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849928", Offset = "0x849928")]
			private set
			{
			}
		}

		[Token(Token = "0x17000454")]
		[field: Token(Token = "0x4002762")]
		[field: Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849804", Offset = "0x849804")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x849804", Offset = "0x849804")]
		public string Error
		{
			[Token(Token = "0x6002A90")]
			[Address(RVA = "0x195B7DC", Offset = "0x195B7DC", VA = "0x195B7DC")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849938", Offset = "0x849938")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002A91")]
			[Address(RVA = "0x195B7E4", Offset = "0x195B7E4", VA = "0x195B7E4")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849948", Offset = "0x849948")]
			private set
			{
			}
		}

		[Token(Token = "0x17000455")]
		[field: Token(Token = "0x4002763")]
		[field: Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849840", Offset = "0x849840")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x849840", Offset = "0x849840")]
		public float Progression
		{
			[Token(Token = "0x6002A92")]
			[Address(RVA = "0x195B7EC", Offset = "0x195B7EC", VA = "0x195B7EC")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849958", Offset = "0x849958")]
			get
			{
				return default;
			}
			[Token(Token = "0x6002A93")]
			[Address(RVA = "0x195B7F4", Offset = "0x195B7F4", VA = "0x195B7F4")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849968", Offset = "0x849968")]
			private set
			{
			}
		}

		[Token(Token = "0x17000456")]
		[field: Token(Token = "0x4002764")]
		[field: Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		[field: AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x84987C", Offset = "0x84987C")]
		[field: AttributeAttribute(Name = "DebuggerBrowsableAttribute", RVA = "0x84987C", Offset = "0x84987C")]
		public ResourceDatabaseNotification Callback
		{
			[Token(Token = "0x6002A94")]
			[Address(RVA = "0x195B7FC", Offset = "0x195B7FC", VA = "0x195B7FC")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849978", Offset = "0x849978")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002A95")]
			[Address(RVA = "0x195B708", Offset = "0x195B708", VA = "0x195B708")]
			[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x849988", Offset = "0x849988")]
			private set
			{
			}
		}

		// C# has no syntax for parameterized property 'Item'.
		// Its 'property:' attributes below are ignored by the compiler (CS0657).
		[property: Token(Token = "0x17000457")]
		[Token(Token = "0x6002A9A")]
		[Address(RVA = "0x195BFA4", Offset = "0x195BFA4", VA = "0x195BFA4")]
		public UnityEngine.Object get_Item(SoftReference key)
		{
			return null;
		}

		[Token(Token = "0x17000458")]
		public int Count
		{
			[Token(Token = "0x6002A9D")]
			[Address(RVA = "0x195C034", Offset = "0x195C034", VA = "0x195C034")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x17000459")]
		public object Current
		{
			[Token(Token = "0x6002A9E")]
			[Address(RVA = "0x195C090", Offset = "0x195C090", VA = "0x195C090", Slot = "4")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700045A")]
		public ICollection<SoftReference> Keys
		{
			[Token(Token = "0x6002A9F")]
			[Address(RVA = "0x195C098", Offset = "0x195C098", VA = "0x195C098")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700045B")]
		public ICollection<UnityEngine.Object> Values
		{
			[Token(Token = "0x6002AA0")]
			[Address(RVA = "0x195C0F4", Offset = "0x195C0F4", VA = "0x195C0F4")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6002A87")]
		[Address(RVA = "0x195A704", Offset = "0x195A704", VA = "0x195A704")]
		public ResourcesAsyncRequest(IEnumerable<SoftReference> softReferences, Context context, [Optional] ResourceDatabaseNotification callback)
		{
		}

		[Token(Token = "0x6002A96")]
		[Address(RVA = "0x195B710", Offset = "0x195B710", VA = "0x195B710")]
		[DebuggerHidden]
		private IEnumerator LoadAsync(IEnumerable<SoftReference> softReferences, Context context)
		{
			return null;
		}

		[Token(Token = "0x6002A97")]
		[Address(RVA = "0x195B80C", Offset = "0x195B80C", VA = "0x195B80C")]
		private IEnumerator[] GetAsyncRequest(IEnumerable<SoftReference> softReferences)
		{
			return null;
		}

		[Token(Token = "0x6002A98")]
		[Address(RVA = "0x195BCF4", Offset = "0x195BCF4", VA = "0x195BCF4")]
		[DebuggerHidden]
		private IEnumerator LoadAsyncResourcesDefinition(ResourcesDefinition definition, HashSet<string> resourceKeys, HashSet<SoftReference> softReferences)
		{
			return null;
		}

		[Token(Token = "0x6002A99")]
		[Address(RVA = "0x195BDB4", Offset = "0x195BDB4", VA = "0x195BDB4")]
		private void GetSoftReferencesResources(HashSet<SoftReference> softReferences, SoftReferenceAsyncRequest request)
		{
		}

		[Token(Token = "0x6002A9B")]
		public T GetResource<T>(SoftReference key) where T : UnityEngine.Object
		{
			return null;
		}

		[Token(Token = "0x6002A9C")]
		[Address(RVA = "0x195C030", Offset = "0x195C030", VA = "0x195C030")]
		public UnityEngine.Object GetResource(SoftReference key)
		{
			return null;
		}

		[Token(Token = "0x6002AA1")]
		[Address(RVA = "0x195C150", Offset = "0x195C150", VA = "0x195C150")]
		public bool ContainsKey(SoftReference key)
		{
			return default;
		}

		[Token(Token = "0x6002AA2")]
		[Address(RVA = "0x195C1BC", Offset = "0x195C1BC", VA = "0x195C1BC")]
		public bool TryGetValue(SoftReference key, out UnityEngine.Object value)
		{
			return default;
		}

		[Token(Token = "0x6002AA3")]
		[Address(RVA = "0x195C230", Offset = "0x195C230", VA = "0x195C230", Slot = "5")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6002AA4")]
		[Address(RVA = "0x195C240", Offset = "0x195C240", VA = "0x195C240", Slot = "6")]
		public void Reset()
		{
		}
	}

	[Token(Token = "0x200077E")]
	public enum PackageMode
	{
		[Token(Token = "0x4002766")]
		Grouped,
		[Token(Token = "0x4002767")]
		Alone,
		[Token(Token = "0x4002768")]
		Custom
	}

	[Token(Token = "0x200077F")]
	private class ChildrenDefinitionsRecursiveHelper
	{
		[Token(Token = "0x4002769")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public HashSet<ResourcesDefinition> Definitions;

		[Token(Token = "0x400276A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public HashSet<SoftReferenceData> Owners;

		[Token(Token = "0x400276B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public HashSet<ResourcesDatabase.PackageInfo> Packages;

		[Token(Token = "0x6002AA5")]
		[Address(RVA = "0x195AAA4", Offset = "0x195AAA4", VA = "0x195AAA4")]
		public ChildrenDefinitionsRecursiveHelper()
		{
		}
	}

	[Token(Token = "0x4002754")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	[SerializeField]
	private PackageMode _mode;

	[Token(Token = "0x4002755")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	[SerializeField]
	private string _softReference;

	[Token(Token = "0x4002756")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	[SerializeField]
	private string _customPackageName;

	[Token(Token = "0x4002757")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	[SerializeField]
	private string _parentReference;

	[Token(Token = "0x4002758")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	private string _packageNameCached;

	[Token(Token = "0x4002759")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	private ResourcesDefinition _ResourcesDefinitionCached;

	[Token(Token = "0x1700044C")]
	public PackageMode Mode
	{
		[Token(Token = "0x6002A6C")]
		[Address(RVA = "0x195A154", Offset = "0x195A154", VA = "0x195A154")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700044D")]
	public string PackageName
	{
		[Token(Token = "0x6002A6D")]
		[Address(RVA = "0x195A15C", Offset = "0x195A15C", VA = "0x195A15C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700044E")]
	public bool IsEmpty
	{
		[Token(Token = "0x6002A6E")]
		[Address(RVA = "0x195A24C", Offset = "0x195A24C", VA = "0x195A24C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700044F")]
	public ResourcesDefinition ResourcesDefinition
	{
		[Token(Token = "0x6002A6F")]
		[Address(RVA = "0x195A2BC", Offset = "0x195A2BC", VA = "0x195A2BC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002A6B")]
	[Address(RVA = "0x195A14C", Offset = "0x195A14C", VA = "0x195A14C")]
	public SoftReference()
	{
	}

	[Token(Token = "0x6002A70")]
	[Address(RVA = "0x195A408", Offset = "0x195A408", VA = "0x195A408")]
	public DownloadResourcesRequest DownloadAsync()
	{
		return null;
	}

	[Token(Token = "0x6002A71")]
	[Address(RVA = "0x195A42C", Offset = "0x195A42C", VA = "0x195A42C")]
	public bool IsCached()
	{
		return default;
	}

	[Token(Token = "0x6002A72")]
	[Address(RVA = "0x195A478", Offset = "0x195A478", VA = "0x195A478")]
	public ResourceAsyncRequest LoadAsync(Context context, [Optional] ResourceDatabaseNotification callback)
	{
		return null;
	}

	[Token(Token = "0x6002A73")]
	[Address(RVA = "0x195A68C", Offset = "0x195A68C", VA = "0x195A68C")]
	public static ResourcesAsyncRequest LoadAsync(IEnumerable<SoftReference> softReferences, Context context, [Optional] ResourceDatabaseNotification callback)
	{
		return null;
	}

	[Token(Token = "0x6002A74")]
	[Address(RVA = "0x195A7D8", Offset = "0x195A7D8", VA = "0x195A7D8")]
	public ResourcesDefinition[] GetChildrenDefinitions(bool fromParent = true, bool recursive = false)
	{
		return null;
	}

	[Token(Token = "0x6002A75")]
	[Address(RVA = "0x195A93C", Offset = "0x195A93C", VA = "0x195A93C")]
	private static ResourcesDefinition[] GetDirectChildrenDefinitions(string id)
	{
		return null;
	}

	[Token(Token = "0x6002A76")]
	[Address(RVA = "0x195A7F8", Offset = "0x195A7F8", VA = "0x195A7F8")]
	private static ResourcesDefinition[] GetAllChildrenDefinitions(string id)
	{
		return null;
	}

	[Token(Token = "0x6002A77")]
	[Address(RVA = "0x195AB64", Offset = "0x195AB64", VA = "0x195AB64")]
	private static void GetAllChildrenRecursive(ResourcesDefinition resourcesDefinition, ChildrenDefinitionsRecursiveHelper recursiveHelper)
	{
	}

	[Token(Token = "0x6002A78")]
	[Address(RVA = "0x195AFE8", Offset = "0x195AFE8", VA = "0x195AFE8", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6002A79")]
	[Address(RVA = "0x195B21C", Offset = "0x195B21C", VA = "0x195B21C", Slot = "0")]
	public override bool Equals(object obj)
	{
		return default;
	}

	[Token(Token = "0x6002A7A")]
	[Address(RVA = "0x195B2D0", Offset = "0x195B2D0", VA = "0x195B2D0", Slot = "2")]
	public override int GetHashCode()
	{
		return default;
	}

	[Token(Token = "0x6002A7B")]
	[Address(RVA = "0x195B2EC", Offset = "0x195B2EC", VA = "0x195B2EC")]
	public static bool operator ==(SoftReference a, SoftReference b)
	{
		return default;
	}

	[Token(Token = "0x6002A7C")]
	[Address(RVA = "0x195B3B0", Offset = "0x195B3B0", VA = "0x195B3B0")]
	public static bool operator !=(SoftReference a, SoftReference b)
	{
		return default;
	}
}
