using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Security;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Networking;

namespace Bhvr.ResourceManager;

[Token(Token = "0x2000755")]
public class ResourcesDatabase : ScriptableObject
{
	[Serializable]
	[Token(Token = "0x2000756")]
	public class PackageInfo : SerializedDictionary.Data<string>
	{
		[Serializable]
		[Token(Token = "0x2000757")]
		public new class Dictionary : Dictionary<PackageInfo>
		{
			[Token(Token = "0x600299F")]
			[Address(RVA = "0x195114C", Offset = "0x195114C", VA = "0x195114C")]
			public Dictionary()
			{
			}
		}

		[Token(Token = "0x40026E4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public int Index;

		[Token(Token = "0x40026E5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public string Name;

		[Token(Token = "0x40026E6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public string[] MainAssets;

		[Token(Token = "0x40026E7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public string[] SubAssets;

		[Token(Token = "0x40026E8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public string[] AccessedAssets;

		[Token(Token = "0x40026E9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		private HashSet<string> _ResourcesHashSet;

		[Token(Token = "0x40026EA")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		private HashSet<string> _MainResourcesHashSet;

		[Token(Token = "0x40026EB")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		private HashSet<string> _AccessedResourcesHashSet;

		[Token(Token = "0x17000411")]
		public HashSet<string> ResourcesHashSet
		{
			[Token(Token = "0x600299C")]
			[Address(RVA = "0x1950F34", Offset = "0x1950F34", VA = "0x1950F34")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000412")]
		public HashSet<string> MainResourcesHashSet
		{
			[Token(Token = "0x600299D")]
			[Address(RVA = "0x1951004", Offset = "0x1951004", VA = "0x1951004")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000413")]
		public HashSet<string> AccessedResourcesHashSet
		{
			[Token(Token = "0x600299E")]
			[Address(RVA = "0x19510A8", Offset = "0x19510A8", VA = "0x19510A8")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600299B")]
		[Address(RVA = "0x1950EE4", Offset = "0x1950EE4", VA = "0x1950EE4")]
		public PackageInfo()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000758")]
	public sealed class AssetBundleVersion : SerializedDictionary.Data<string>
	{
		[Serializable]
		[Token(Token = "0x2000759")]
		public sealed class Manifest : Dictionary<AssetBundleVersion>
		{
			[Token(Token = "0x60029A1")]
			[Address(RVA = "0x19509A0", Offset = "0x19509A0", VA = "0x19509A0")]
			public Manifest()
			{
			}
		}

		[Token(Token = "0x40026EC")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public string Hash;

		[Token(Token = "0x40026ED")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public long Size;

		[Token(Token = "0x40026EE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public bool IsLocal;

		[Token(Token = "0x60029A0")]
		[Address(RVA = "0x1950950", Offset = "0x1950950", VA = "0x1950950")]
		public AssetBundleVersion()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200075A")]
	public sealed class AssetBundleDependencies : SerializedDictionary.Data<string, string[]>
	{
		[Serializable]
		[Token(Token = "0x200075B")]
		public sealed class Manifest : Dictionary<AssetBundleDependencies>
		{
			[Token(Token = "0x60029A3")]
			[Address(RVA = "0x1950900", Offset = "0x1950900", VA = "0x1950900")]
			public Manifest()
			{
			}
		}

		[Token(Token = "0x60029A2")]
		[Address(RVA = "0x1950888", Offset = "0x1950888", VA = "0x1950888")]
		public AssetBundleDependencies()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200075C")]
	[AttributeAttribute(Name = "DefaultMemberAttribute", RVA = "0x848238", Offset = "0x848238")]
	public abstract class Owner
	{
		[Token(Token = "0x40026EF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		[ReadOnly]
		public string Name;

		[Token(Token = "0x40026F0")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		[SerializeField]
		[ReadOnly]
		private List<int> ResourcesDefinitionsIdList;

		[Token(Token = "0x40026F1")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		private Dictionary<string, ResourcesDefinition> _ResourcesDefinitions;

		[Token(Token = "0x17000414")]
		private Dictionary<string, ResourcesDefinition> ResourcesDefinitions
		{
			[Token(Token = "0x60029A5")]
			[Address(RVA = "0x1950A60", Offset = "0x1950A60", VA = "0x1950A60")]
			get
			{
				return null;
			}
		}

		// C# has no syntax for parameterized property 'Item'.
		// Its 'property:' attributes below are ignored by the compiler (CS0657).
		[property: Token(Token = "0x17000415")]
		[Token(Token = "0x60029A6")]
		[Address(RVA = "0x1950C54", Offset = "0x1950C54", VA = "0x1950C54")]
		public ResourcesDefinition get_Item(string definition)
		{
			return null;
		}

		[Token(Token = "0x17000416")]
		public int Count
		{
			[Token(Token = "0x60029A7")]
			[Address(RVA = "0x1950CC8", Offset = "0x1950CC8", VA = "0x1950CC8")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x17000417")]
		public Dictionary<string, ResourcesDefinition>.ValueCollection Definitions
		{
			[Token(Token = "0x60029A8")]
			[Address(RVA = "0x1950D2C", Offset = "0x1950D2C", VA = "0x1950D2C")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000418")]
		public Dictionary<string, ResourcesDefinition>.KeyCollection DefinitionNames
		{
			[Token(Token = "0x60029A9")]
			[Address(RVA = "0x1950D90", Offset = "0x1950D90", VA = "0x1950D90")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60029A4")]
		[Address(RVA = "0x19509F0", Offset = "0x19509F0", VA = "0x19509F0")]
		protected Owner()
		{
		}

		[Token(Token = "0x60029AA")]
		[Address(RVA = "0x1950DF4", Offset = "0x1950DF4", VA = "0x1950DF4")]
		public bool ContainsDefinition(string definitionName)
		{
			return default;
		}

		[Token(Token = "0x60029AB")]
		[Address(RVA = "0x1950E68", Offset = "0x1950E68", VA = "0x1950E68")]
		public bool TryGetDefinition(string definitionName, out ResourcesDefinition definition)
		{
			return default;
		}
	}

	[Serializable]
	[Token(Token = "0x200075D")]
	[AttributeAttribute(Name = "DefaultMemberAttribute", RVA = "0x8482B8", Offset = "0x8482B8")]
	public abstract class OwnerTable<T> where T : Owner
	{
		[Token(Token = "0x40026F2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		[SerializeField]
		[ReadOnly]
		private List<T> _owners;

		[Token(Token = "0x40026F3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		private Dictionary<string, T> _ownerResourcesDataCached;

		[Token(Token = "0x40026F4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x848328", Offset = "0x848328")]
		private static Predicate<T> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x40026F5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x848338", Offset = "0x848338")]
		private static Func<T, string> _003C_003Ef__am_0024cache1;

		[Token(Token = "0x17000419")]
		private Dictionary<string, T> _ownerResourcesData
		{
			[Token(Token = "0x60029AE")]
			get
			{
				return null;
			}
		}

		// C# has no syntax for parameterized property 'Item'.
		// Its 'property:' attributes below are ignored by the compiler (CS0657).
		[property: Token(Token = "0x1700041A")]
		[Token(Token = "0x60029AF")]
		public T get_Item(string key)
		{
			return null;
		}

		[Token(Token = "0x1700041B")]
		public int Count
		{
			[Token(Token = "0x60029B0")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x1700041C")]
		public Dictionary<string, T>.ValueCollection Owners
		{
			[Token(Token = "0x60029B2")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700041D")]
		public Dictionary<string, T>.KeyCollection OwnerNames
		{
			[Token(Token = "0x60029B3")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60029AC")]
		protected OwnerTable()
		{
		}

		[Token(Token = "0x60029AD")]
		protected virtual string GetSourceFileName()
		{
			return null;
		}

		[Token(Token = "0x60029B1")]
		public bool TryGetOwner(string key, out T value)
		{
			return default;
		}

		[Token(Token = "0x60029B4")]
		public bool ContainsOwner(string key)
		{
			return default;
		}

		[Token(Token = "0x60029B5")]
		public bool TryGetDefinition(string ownerKey, string definitionKey, out ResourcesDefinition result)
		{
			return default;
		}

		[Token(Token = "0x60029B6")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x848348", Offset = "0x848348")]
		private static bool _003Cget__ownerResourcesData_003Em__0(T a)
		{
			return default;
		}

		[Token(Token = "0x60029B7")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x848358", Offset = "0x848358")]
		private static string _003Cget__ownerResourcesData_003Em__1(T a)
		{
			return null;
		}
	}

	[Serializable]
	[Token(Token = "0x200075E")]
	[AttributeAttribute(Name = "DefaultMemberAttribute", RVA = "0x848368", Offset = "0x848368")]
	public class ResourcesDefinitionTable
	{
		[Token(Token = "0x40026F6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		[SerializeField]
		[ReadOnly]
		private List<ResourcesDefinition> _resourcesDefinitions;

		[Token(Token = "0x40026F7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private Dictionary<int, ResourcesDefinition> _resourcesDefinitionsDataCached;

		[Token(Token = "0x40026F8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8483D8", Offset = "0x8483D8")]
		private static Predicate<ResourcesDefinition> _003C_003Ef__am_0024cache0;

		[Token(Token = "0x40026F9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8483E8", Offset = "0x8483E8")]
		private static Func<ResourcesDefinition, int> _003C_003Ef__am_0024cache1;

		[Token(Token = "0x1700041E")]
		private Dictionary<int, ResourcesDefinition> _resourcesDefinitionData
		{
			[Token(Token = "0x60029B9")]
			[Address(RVA = "0x195120C", Offset = "0x195120C", VA = "0x195120C")]
			get
			{
				return null;
			}
		}

		// C# has no syntax for parameterized property 'Item'.
		// Its 'property:' attributes below are ignored by the compiler (CS0657).
		[property: Token(Token = "0x1700041F")]
		[Token(Token = "0x60029BA")]
		[Address(RVA = "0x1950BE0", Offset = "0x1950BE0", VA = "0x1950BE0")]
		public ResourcesDefinition get_Item(int key)
		{
			return null;
		}

		[Token(Token = "0x17000420")]
		public int Count
		{
			[Token(Token = "0x60029BB")]
			[Address(RVA = "0x1951370", Offset = "0x1951370", VA = "0x1951370")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x17000421")]
		public Dictionary<int, ResourcesDefinition>.ValueCollection Values
		{
			[Token(Token = "0x60029BD")]
			[Address(RVA = "0x1951450", Offset = "0x1951450", VA = "0x1951450")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000422")]
		public Dictionary<int, ResourcesDefinition>.KeyCollection Keys
		{
			[Token(Token = "0x60029BE")]
			[Address(RVA = "0x19514B4", Offset = "0x19514B4", VA = "0x19514B4")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60029B8")]
		[Address(RVA = "0x195119C", Offset = "0x195119C", VA = "0x195119C")]
		public ResourcesDefinitionTable()
		{
		}

		[Token(Token = "0x60029BC")]
		[Address(RVA = "0x19513D4", Offset = "0x19513D4", VA = "0x19513D4")]
		public bool TryGetValue(int key, out ResourcesDefinition value)
		{
			return default;
		}

		[Token(Token = "0x60029BF")]
		[Address(RVA = "0x1951518", Offset = "0x1951518", VA = "0x1951518")]
		public bool ContainsKey(int key)
		{
			return default;
		}

		[Token(Token = "0x60029C0")]
		[Address(RVA = "0x195158C", Offset = "0x195158C", VA = "0x195158C")]
		public void Add(ResourcesDefinition owner)
		{
		}

		[Token(Token = "0x60029C1")]
		[Address(RVA = "0x1951590", Offset = "0x1951590", VA = "0x1951590")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8483F8", Offset = "0x8483F8")]
		private static bool _003Cget__resourcesDefinitionData_003Em__0(ResourcesDefinition a)
		{
			return default;
		}

		[Token(Token = "0x60029C2")]
		[Address(RVA = "0x195159C", Offset = "0x195159C", VA = "0x195159C")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x848408", Offset = "0x848408")]
		private static int _003Cget__resourcesDefinitionData_003Em__1(ResourcesDefinition a)
		{
			return default;
		}
	}

	[Token(Token = "0x200075F")]
	internal class WaitForUpdateResourcesDatabase : CustomRoutine
	{
		[Token(Token = "0x2000DF5")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x848438", Offset = "0x848438")]
		private sealed class _003CUpdateResourcesDatabaseAsync_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
		{
			[Token(Token = "0x4004585")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal float _003Cduration_003E__0;

			[Token(Token = "0x4004586")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			internal WaitForUpdateResourcesDatabase _0024this;

			[Token(Token = "0x4004587")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
			internal object _0024current;

			[Token(Token = "0x4004588")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
			internal bool _0024disposing;

			[Token(Token = "0x4004589")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
			internal int _0024PC;

			[Token(Token = "0x17000D85")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
			{
				[Token(Token = "0x60059B3")]
				[Address(RVA = "0x1957924", Offset = "0x1957924", VA = "0x1957924", Slot = "8")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x17000D86")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x60059B4")]
				[Address(RVA = "0x195792C", Offset = "0x195792C", VA = "0x195792C", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x60059B1")]
			[Address(RVA = "0x1957788", Offset = "0x1957788", VA = "0x1957788")]
			[DebuggerHidden]
			public _003CUpdateResourcesDatabaseAsync_003Ec__Iterator0()
			{
			}

			[Token(Token = "0x60059B2")]
			[Address(RVA = "0x1957804", Offset = "0x1957804", VA = "0x1957804", Slot = "5")]
			public bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x60059B5")]
			[Address(RVA = "0x1957934", Offset = "0x1957934", VA = "0x1957934", Slot = "7")]
			[DebuggerHidden]
			public void Dispose()
			{
			}

			[Token(Token = "0x60059B6")]
			[Address(RVA = "0x1957948", Offset = "0x1957948", VA = "0x1957948", Slot = "6")]
			[DebuggerHidden]
			public void Reset()
			{
			}
		}

		[Token(Token = "0x2000DF6")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x848498", Offset = "0x848498")]
		private sealed class _003CUpdateResourcesDatabaseWithServer_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
		{
			[Token(Token = "0x400458A")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal WaitForReceiveCDNVersion _003CversionRequest_003E__1;

			[Token(Token = "0x400458B")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			internal int _003Cversion_003E__1;

			[Token(Token = "0x400458C")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
			internal UnityWebRequest _003CwebDatabaseRequest_003E__0;

			[Token(Token = "0x400458D")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
			internal string _003CjsonedDatabase_003E__0;

			[Token(Token = "0x400458E")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
			internal ResourcesDatabase _003CnewDatabase_003E__0;

			[Token(Token = "0x400458F")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
			internal string _003Cpath_003E__0;

			[Token(Token = "0x4004590")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
			internal WaitForUpdateResourcesDatabase _0024this;

			[Token(Token = "0x4004591")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
			internal object _0024current;

			[Token(Token = "0x4004592")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
			internal bool _0024disposing;

			[Token(Token = "0x4004593")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x54")]
			internal int _0024PC;

			[Token(Token = "0x17000D87")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
			{
				[Token(Token = "0x60059B9")]
				[Address(RVA = "0x19584F8", Offset = "0x19584F8", VA = "0x19584F8", Slot = "8")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x17000D88")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x60059BA")]
				[Address(RVA = "0x1958500", Offset = "0x1958500", VA = "0x1958500", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x60059B7")]
			[Address(RVA = "0x19577FC", Offset = "0x19577FC", VA = "0x19577FC")]
			[DebuggerHidden]
			public _003CUpdateResourcesDatabaseWithServer_003Ec__Iterator1()
			{
			}

			[Token(Token = "0x60059B8")]
			[Address(RVA = "0x19579AC", Offset = "0x19579AC", VA = "0x19579AC", Slot = "5")]
			public bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x60059BB")]
			[Address(RVA = "0x1958508", Offset = "0x1958508", VA = "0x1958508", Slot = "7")]
			[DebuggerHidden]
			public void Dispose()
			{
			}

			[Token(Token = "0x60059BC")]
			[Address(RVA = "0x195851C", Offset = "0x195851C", VA = "0x195851C", Slot = "6")]
			[DebuggerHidden]
			public void Reset()
			{
			}
		}

		[Token(Token = "0x40026FA")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		private UpdateResourcesDatabaseRequest _request;

		[Token(Token = "0x60029C3")]
		[Address(RVA = "0x1957674", Offset = "0x1957674", VA = "0x1957674")]
		public WaitForUpdateResourcesDatabase(UpdateResourcesDatabaseRequest request)
		{
		}

		[Token(Token = "0x60029C4")]
		[Address(RVA = "0x19576A4", Offset = "0x19576A4", VA = "0x19576A4", Slot = "11")]
		protected override void OnStarted()
		{
		}

		[Token(Token = "0x60029C5")]
		[Address(RVA = "0x195771C", Offset = "0x195771C", VA = "0x195771C")]
		[DebuggerHidden]
		private IEnumerator UpdateResourcesDatabaseAsync()
		{
			return null;
		}

		[Token(Token = "0x60029C6")]
		[Address(RVA = "0x1957790", Offset = "0x1957790", VA = "0x1957790")]
		[DebuggerHidden]
		private IEnumerator UpdateResourcesDatabaseWithServer()
		{
			return null;
		}
	}

	[Token(Token = "0x2000760")]
	internal class WaitForLoadResourcesPackageAsync : CustomRoutine
	{
		[Token(Token = "0x2000DF7")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x848588", Offset = "0x848588")]
		private sealed class _003CWaitForPendingResourceAccesses_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
		{
			[Token(Token = "0x4004594")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal bool _003CnothingLoading_003E__1;

			[Token(Token = "0x4004595")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			internal HashSet<string> resourceAccesses;

			[Token(Token = "0x4004596")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
			internal HashSet<string>.Enumerator _0024locvar0;

			[Token(Token = "0x4004597")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
			internal object _0024current;

			[Token(Token = "0x4004598")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
			internal bool _0024disposing;

			[Token(Token = "0x4004599")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x44")]
			internal int _0024PC;

			[Token(Token = "0x17000D89")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
			{
				[Token(Token = "0x60059BF")]
				[Address(RVA = "0x1956334", Offset = "0x1956334", VA = "0x1956334", Slot = "8")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x17000D8A")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x60059C0")]
				[Address(RVA = "0x195633C", Offset = "0x195633C", VA = "0x195633C", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x60059BD")]
			[Address(RVA = "0x1952A30", Offset = "0x1952A30", VA = "0x1952A30")]
			[DebuggerHidden]
			public _003CWaitForPendingResourceAccesses_003Ec__Iterator0()
			{
			}

			[Token(Token = "0x60059BE")]
			[Address(RVA = "0x195615C", Offset = "0x195615C", VA = "0x195615C", Slot = "5")]
			public bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x60059C1")]
			[Address(RVA = "0x1956344", Offset = "0x1956344", VA = "0x1956344", Slot = "7")]
			[DebuggerHidden]
			public void Dispose()
			{
			}

			[Token(Token = "0x60059C2")]
			[Address(RVA = "0x1956358", Offset = "0x1956358", VA = "0x1956358", Slot = "6")]
			[DebuggerHidden]
			public void Reset()
			{
			}
		}

		[Token(Token = "0x2000DF8")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8485E8", Offset = "0x8485E8")]
		private sealed class _003CLoadResourcesAsync_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
		{
			[Token(Token = "0x400459A")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal HashSet<string> _003CresourceAccessesKey_003E__0;

			[Token(Token = "0x400459B")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			internal HashSet<string> _003CresourceAccessesKeyToLoad_003E__0;

			[Token(Token = "0x400459C")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
			internal HashSet<ResourceAccess> _003CloadedResourceAccesses_003E__0;

			[Token(Token = "0x400459D")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
			internal HashSet<string>.Enumerator _0024locvar0;

			[Token(Token = "0x400459E")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
			internal AssetBundle _003CassetBundle_003E__0;

			[Token(Token = "0x400459F")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
			internal IEnumerator[] _003CresourcesRequests_003E__1;

			[Token(Token = "0x40045A0")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
			internal int _003Ci_003E__1;

			[Token(Token = "0x40045A1")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
			internal HashSet<string>.Enumerator _0024locvar1;

			[Token(Token = "0x40045A2")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
			internal HashSet<ResourceAccess>.Enumerator _0024locvar2;

			[Token(Token = "0x40045A3")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x88")]
			internal string _003CbundleName_003E__2;

			[Token(Token = "0x40045A4")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x90")]
			internal Dictionary<string, HashSet<string>> _003CdependencyToParents_003E__2;

			[Token(Token = "0x40045A5")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x98")]
			internal HashSet<string> _003CleafDependencies_003E__2;

			[Token(Token = "0x40045A6")]
			[Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
			internal HashSet<string> _003Cdependencies_003E__2;

			[Token(Token = "0x40045A7")]
			[Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
			internal IEnumerator[] _003CparallelBundleDownloadingRoutine_003E__2;

			[Token(Token = "0x40045A8")]
			[Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
			internal ResourceDatabaseNotification _003CnewChildCallback_003E__2;

			[Token(Token = "0x40045A9")]
			[Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
			internal int _003Ci_003E__2;

			[Token(Token = "0x40045AA")]
			[Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
			internal HashSet<string>.Enumerator _0024locvar3;

			[Token(Token = "0x40045AB")]
			[Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
			internal Reference<AssetBundle> _003CassetBundleReference_003E__3;

			[Token(Token = "0x40045AC")]
			[Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
			internal AssetBundleRequest _003CassetBundleRequest_003E__4;

			[Token(Token = "0x40045AD")]
			[Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
			internal UnityEngine.Object[] _003Cresult_003E__4;

			[Token(Token = "0x40045AE")]
			[Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
			internal IEnumerator[] _003CbundleRequests_003E__5;

			[Token(Token = "0x40045AF")]
			[Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
			internal int _003Ci_003E__5;

			[Token(Token = "0x40045B0")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x100")]
			internal HashSet<string>.Enumerator _0024locvar4;

			[Token(Token = "0x40045B1")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x118")]
			internal HashSet<ResourceAccess>.Enumerator _0024locvar5;

			[Token(Token = "0x40045B2")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x130")]
			internal WaitForLoadResourcesPackageAsync _0024this;

			[Token(Token = "0x40045B3")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x138")]
			internal object _0024current;

			[Token(Token = "0x40045B4")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x140")]
			internal bool _0024disposing;

			[Token(Token = "0x40045B5")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x144")]
			internal int _0024PC;

			[Token(Token = "0x17000D8B")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
			{
				[Token(Token = "0x60059C5")]
				[Address(RVA = "0x19550CC", Offset = "0x19550CC", VA = "0x19550CC", Slot = "8")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x17000D8C")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x60059C6")]
				[Address(RVA = "0x19550D4", Offset = "0x19550D4", VA = "0x19550D4", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x60059C3")]
			[Address(RVA = "0x1952A38", Offset = "0x1952A38", VA = "0x1952A38")]
			[DebuggerHidden]
			public _003CLoadResourcesAsync_003Ec__Iterator1()
			{
			}

			[Token(Token = "0x60059C4")]
			[Address(RVA = "0x1953D58", Offset = "0x1953D58", VA = "0x1953D58", Slot = "5")]
			public bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x60059C7")]
			[Address(RVA = "0x19550DC", Offset = "0x19550DC", VA = "0x19550DC", Slot = "7")]
			[DebuggerHidden]
			public void Dispose()
			{
			}

			[Token(Token = "0x60059C8")]
			[Address(RVA = "0x19550F0", Offset = "0x19550F0", VA = "0x19550F0", Slot = "6")]
			[DebuggerHidden]
			public void Reset()
			{
			}
		}

		[Token(Token = "0x2000DF9")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x848648", Offset = "0x848648")]
		private sealed class _003CPreloadAssetBundleDependencyGraph_003Ec__Iterator2 : IEnumerator, IDisposable, IEnumerator<object>
		{
			[Token(Token = "0x40045B6")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal Dictionary<string, HashSet<string>> _003CparentToDependencies_003E__0;

			[Token(Token = "0x40045B7")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			internal Dictionary<string, HashSet<string>> dependencyToParents;

			[Token(Token = "0x40045B8")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
			internal Dictionary<string, HashSet<string>>.Enumerator _0024locvar0;

			[Token(Token = "0x40045B9")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
			internal HashSet<string> leafDependencies;

			[Token(Token = "0x40045BA")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
			internal HashSet<string> _003CdependencyToLoad_003E__0;

			[Token(Token = "0x40045BB")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
			internal HashSet<string> _003CpreloadedDependencies_003E__0;

			[Token(Token = "0x40045BC")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
			internal HashSet<string> _003Cparents_003E__0;

			[Token(Token = "0x40045BD")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
			internal HashSet<string> _003CanalyzedDependencies_003E__0;

			[Token(Token = "0x40045BE")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
			internal Queue<string> _003Cdependencies_003E__0;

			[Token(Token = "0x40045BF")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
			internal HashSet<string>.Enumerator _0024locvar2;

			[Token(Token = "0x40045C0")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x88")]
			internal HashSet<string>.Enumerator _0024locvar3;

			[Token(Token = "0x40045C1")]
			[Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
			internal string bundleName;

			[Token(Token = "0x40045C2")]
			[Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
			internal object _0024current;

			[Token(Token = "0x40045C3")]
			[Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
			internal bool _0024disposing;

			[Token(Token = "0x40045C4")]
			[Il2CppDummyDll.FieldOffset(Offset = "0xB4")]
			internal int _0024PC;

			[Token(Token = "0x17000D8D")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
			{
				[Token(Token = "0x60059CB")]
				[Address(RVA = "0x19560D4", Offset = "0x19560D4", VA = "0x19560D4", Slot = "8")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x17000D8E")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x60059CC")]
				[Address(RVA = "0x19560DC", Offset = "0x19560DC", VA = "0x19560DC", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x60059C9")]
			[Address(RVA = "0x1952EF8", Offset = "0x1952EF8", VA = "0x1952EF8")]
			[DebuggerHidden]
			public _003CPreloadAssetBundleDependencyGraph_003Ec__Iterator2()
			{
			}

			[Token(Token = "0x60059CA")]
			[Address(RVA = "0x19555F0", Offset = "0x19555F0", VA = "0x19555F0", Slot = "5")]
			public bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x60059CD")]
			[Address(RVA = "0x19560E4", Offset = "0x19560E4", VA = "0x19560E4", Slot = "7")]
			[DebuggerHidden]
			public void Dispose()
			{
			}

			[Token(Token = "0x60059CE")]
			[Address(RVA = "0x19560F8", Offset = "0x19560F8", VA = "0x19560F8", Slot = "6")]
			[DebuggerHidden]
			public void Reset()
			{
			}
		}

		[Token(Token = "0x2000DFA")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8486A8", Offset = "0x8486A8")]
		private sealed class _003CPreLoadAssetBundleDependencies_003Ec__Iterator3 : IEnumerator, IDisposable, IEnumerator<object>
		{
			[Token(Token = "0x40045C5")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal HashSet<string> dependencies;

			[Token(Token = "0x40045C6")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			internal IEnumerator[] _003Croutines_003E__0;

			[Token(Token = "0x40045C7")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
			internal int _003Ci_003E__0;

			[Token(Token = "0x40045C8")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
			internal HashSet<string>.Enumerator _0024locvar0;

			[Token(Token = "0x40045C9")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
			internal object _0024current;

			[Token(Token = "0x40045CA")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
			internal bool _0024disposing;

			[Token(Token = "0x40045CB")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
			internal int _0024PC;

			[Token(Token = "0x17000D8F")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
			{
				[Token(Token = "0x60059D1")]
				[Address(RVA = "0x19553AC", Offset = "0x19553AC", VA = "0x19553AC", Slot = "8")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x17000D90")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x60059D2")]
				[Address(RVA = "0x19553B4", Offset = "0x19553B4", VA = "0x19553B4", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x60059CF")]
			[Address(RVA = "0x1952F6C", Offset = "0x1952F6C", VA = "0x1952F6C")]
			[DebuggerHidden]
			public _003CPreLoadAssetBundleDependencies_003Ec__Iterator3()
			{
			}

			[Token(Token = "0x60059D0")]
			[Address(RVA = "0x1955154", Offset = "0x1955154", VA = "0x1955154", Slot = "5")]
			public bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x60059D3")]
			[Address(RVA = "0x19553BC", Offset = "0x19553BC", VA = "0x19553BC", Slot = "7")]
			[DebuggerHidden]
			public void Dispose()
			{
			}

			[Token(Token = "0x60059D4")]
			[Address(RVA = "0x19553D0", Offset = "0x19553D0", VA = "0x19553D0", Slot = "6")]
			[DebuggerHidden]
			public void Reset()
			{
			}
		}

		[Token(Token = "0x2000DFB")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x848708", Offset = "0x848708")]
		private sealed class _003CPreLoadAssetBundleDependency_003Ec__Iterator4 : IEnumerator, IDisposable, IEnumerator<object>
		{
			[Token(Token = "0x40045CC")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal string dependency;

			[Token(Token = "0x40045CD")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			internal AssetBundle _003CassetBundle_003E__0;

			[Token(Token = "0x40045CE")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
			internal object _0024current;

			[Token(Token = "0x40045CF")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
			internal bool _0024disposing;

			[Token(Token = "0x40045D0")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
			internal int _0024PC;

			[Token(Token = "0x17000D91")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
			{
				[Token(Token = "0x60059D7")]
				[Address(RVA = "0x1955568", Offset = "0x1955568", VA = "0x1955568", Slot = "8")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x17000D92")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x60059D8")]
				[Address(RVA = "0x1955570", Offset = "0x1955570", VA = "0x1955570", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x60059D5")]
			[Address(RVA = "0x1952FE0", Offset = "0x1952FE0", VA = "0x1952FE0")]
			[DebuggerHidden]
			public _003CPreLoadAssetBundleDependency_003Ec__Iterator4()
			{
			}

			[Token(Token = "0x60059D6")]
			[Address(RVA = "0x1955434", Offset = "0x1955434", VA = "0x1955434", Slot = "5")]
			public bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x60059D9")]
			[Address(RVA = "0x1955578", Offset = "0x1955578", VA = "0x1955578", Slot = "7")]
			[DebuggerHidden]
			public void Dispose()
			{
			}

			[Token(Token = "0x60059DA")]
			[Address(RVA = "0x195558C", Offset = "0x195558C", VA = "0x195558C", Slot = "6")]
			[DebuggerHidden]
			public void Reset()
			{
			}
		}

		[Token(Token = "0x2000DFC")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x848768", Offset = "0x848768")]
		private sealed class _003CLoadAssetBundleDependency_003Ec__Iterator5 : IEnumerator, IDisposable, IEnumerator<object>
		{
			[Token(Token = "0x40045D1")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal Reference<AssetBundle> _003CassetBundleReference_003E__0;

			[Token(Token = "0x40045D2")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			internal string bundleName;

			[Token(Token = "0x40045D3")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
			internal ResourceDatabaseNotification callback;

			[Token(Token = "0x40045D4")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
			internal WaitForLoadResourcesPackageAsync _0024this;

			[Token(Token = "0x40045D5")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
			internal object _0024current;

			[Token(Token = "0x40045D6")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
			internal bool _0024disposing;

			[Token(Token = "0x40045D7")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
			internal int _0024PC;

			[Token(Token = "0x17000D93")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
			{
				[Token(Token = "0x60059DD")]
				[Address(RVA = "0x19538C4", Offset = "0x19538C4", VA = "0x19538C4", Slot = "8")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x17000D94")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x60059DE")]
				[Address(RVA = "0x19538CC", Offset = "0x19538CC", VA = "0x19538CC", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x60059DB")]
			[Address(RVA = "0x1953084", Offset = "0x1953084", VA = "0x1953084")]
			[DebuggerHidden]
			public _003CLoadAssetBundleDependency_003Ec__Iterator5()
			{
			}

			[Token(Token = "0x60059DC")]
			[Address(RVA = "0x19537D0", Offset = "0x19537D0", VA = "0x19537D0", Slot = "5")]
			public bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x60059DF")]
			[Address(RVA = "0x19538D4", Offset = "0x19538D4", VA = "0x19538D4", Slot = "7")]
			[DebuggerHidden]
			public void Dispose()
			{
			}

			[Token(Token = "0x60059E0")]
			[Address(RVA = "0x19538E8", Offset = "0x19538E8", VA = "0x19538E8", Slot = "6")]
			[DebuggerHidden]
			public void Reset()
			{
			}
		}

		[Token(Token = "0x2000DFD")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8487C8", Offset = "0x8487C8")]
		private sealed class _003CLoadAssetBundle_003Ec__Iterator6 : IEnumerator, IDisposable, IEnumerator<object>
		{
			[Token(Token = "0x40045D8")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal ResourceDatabaseNotification callback;

			[Token(Token = "0x40045D9")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			internal string bundleName;

			[Token(Token = "0x40045DA")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
			internal Reference<AssetBundle> assetBundleReference;

			[Token(Token = "0x40045DB")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
			internal WaitForLoadResourcesPackageAsync _0024this;

			[Token(Token = "0x40045DC")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
			internal object _0024current;

			[Token(Token = "0x40045DD")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
			internal bool _0024disposing;

			[Token(Token = "0x40045DE")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
			internal int _0024PC;

			[Token(Token = "0x17000D95")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
			{
				[Token(Token = "0x60059E3")]
				[Address(RVA = "0x1953748", Offset = "0x1953748", VA = "0x1953748", Slot = "8")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x17000D96")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x60059E4")]
				[Address(RVA = "0x1953750", Offset = "0x1953750", VA = "0x1953750", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x60059E1")]
			[Address(RVA = "0x1953144", Offset = "0x1953144", VA = "0x1953144")]
			[DebuggerHidden]
			public _003CLoadAssetBundle_003Ec__Iterator6()
			{
			}

			[Token(Token = "0x60059E2")]
			[Address(RVA = "0x1953288", Offset = "0x1953288", VA = "0x1953288", Slot = "5")]
			public bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x60059E5")]
			[Address(RVA = "0x1953758", Offset = "0x1953758", VA = "0x1953758", Slot = "7")]
			[DebuggerHidden]
			public void Dispose()
			{
			}

			[Token(Token = "0x60059E6")]
			[Address(RVA = "0x195376C", Offset = "0x195376C", VA = "0x195376C", Slot = "6")]
			[DebuggerHidden]
			public void Reset()
			{
			}
		}

		[Token(Token = "0x2000DFE")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x848828", Offset = "0x848828")]
		private sealed class _003CLoadResourceAccessFromResources_003Ec__Iterator7 : IEnumerator, IDisposable, IEnumerator<object>
		{
			[Token(Token = "0x40045DF")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal string path;

			[Token(Token = "0x40045E0")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			internal ResourceRequest _003CresourceRequest_003E__0;

			[Token(Token = "0x40045E1")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
			internal ResourceAccess _003CresourceAccess_003E__0;

			[Token(Token = "0x40045E2")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
			internal HashSet<ResourceAccess> result;

			[Token(Token = "0x40045E3")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
			internal object _0024current;

			[Token(Token = "0x40045E4")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
			internal bool _0024disposing;

			[Token(Token = "0x40045E5")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
			internal int _0024PC;

			[Token(Token = "0x17000D97")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
			{
				[Token(Token = "0x60059E9")]
				[Address(RVA = "0x1953CD0", Offset = "0x1953CD0", VA = "0x1953CD0", Slot = "8")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x17000D98")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x60059EA")]
				[Address(RVA = "0x1953CD8", Offset = "0x1953CD8", VA = "0x1953CD8", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x60059E7")]
			[Address(RVA = "0x19531D8", Offset = "0x19531D8", VA = "0x19531D8")]
			[DebuggerHidden]
			public _003CLoadResourceAccessFromResources_003Ec__Iterator7()
			{
			}

			[Token(Token = "0x60059E8")]
			[Address(RVA = "0x1953B58", Offset = "0x1953B58", VA = "0x1953B58", Slot = "5")]
			public bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x60059EB")]
			[Address(RVA = "0x1953CE0", Offset = "0x1953CE0", VA = "0x1953CE0", Slot = "7")]
			[DebuggerHidden]
			public void Dispose()
			{
			}

			[Token(Token = "0x60059EC")]
			[Address(RVA = "0x1953CF4", Offset = "0x1953CF4", VA = "0x1953CF4", Slot = "6")]
			[DebuggerHidden]
			public void Reset()
			{
			}
		}

		[Token(Token = "0x2000DFF")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x848888", Offset = "0x848888")]
		private sealed class _003CLoadResourceAccessFromAssetBundle_003Ec__Iterator8 : IEnumerator, IDisposable, IEnumerator<object>
		{
			[Token(Token = "0x40045E6")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal AssetBundle bundle;

			[Token(Token = "0x40045E7")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			internal string path;

			[Token(Token = "0x40045E8")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
			internal AssetBundleRequest _003CbundleRequest_003E__0;

			[Token(Token = "0x40045E9")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
			internal ResourceAccess _003CresourceAccess_003E__0;

			[Token(Token = "0x40045EA")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
			internal HashSet<ResourceAccess> result;

			[Token(Token = "0x40045EB")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
			internal object _0024current;

			[Token(Token = "0x40045EC")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
			internal bool _0024disposing;

			[Token(Token = "0x40045ED")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x44")]
			internal int _0024PC;

			[Token(Token = "0x17000D99")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
			{
				[Token(Token = "0x60059EF")]
				[Address(RVA = "0x1953AD0", Offset = "0x1953AD0", VA = "0x1953AD0", Slot = "8")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x17000D9A")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x60059F0")]
				[Address(RVA = "0x1953AD8", Offset = "0x1953AD8", VA = "0x1953AD8", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x60059ED")]
			[Address(RVA = "0x195327C", Offset = "0x195327C", VA = "0x195327C")]
			[DebuggerHidden]
			public _003CLoadResourceAccessFromAssetBundle_003Ec__Iterator8()
			{
			}

			[Token(Token = "0x60059EE")]
			[Address(RVA = "0x195394C", Offset = "0x195394C", VA = "0x195394C", Slot = "5")]
			public bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x60059F1")]
			[Address(RVA = "0x1953AE0", Offset = "0x1953AE0", VA = "0x1953AE0", Slot = "7")]
			[DebuggerHidden]
			public void Dispose()
			{
			}

			[Token(Token = "0x60059F2")]
			[Address(RVA = "0x1953AF4", Offset = "0x1953AF4", VA = "0x1953AF4", Slot = "6")]
			[DebuggerHidden]
			public void Reset()
			{
			}
		}

		[Token(Token = "0x40026FB")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		protected static int _sActiveLoading;

		[Token(Token = "0x40026FC")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		private string _id;

		[Token(Token = "0x40026FD")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		private HashSet<ResourceAccess> _resourceAccesses;

		[Token(Token = "0x40026FE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		private ResourcesAsyncRequest _request;

		[Token(Token = "0x40026FF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		private int _assetBundleCount;

		[Token(Token = "0x4002700")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
		private int _totalPackages;

		[Token(Token = "0x60029C7")]
		[Address(RVA = "0x1952818", Offset = "0x1952818", VA = "0x1952818")]
		internal WaitForLoadResourcesPackageAsync(string id, HashSet<ResourceAccess> resourceAccesses, ResourcesAsyncRequest request, int totalPackages)
		{
		}

		[Token(Token = "0x60029C8")]
		[Address(RVA = "0x195286C", Offset = "0x195286C", VA = "0x195286C", Slot = "11")]
		protected override void OnStarted()
		{
		}

		[Token(Token = "0x60029C9")]
		[Address(RVA = "0x1952950", Offset = "0x1952950", VA = "0x1952950", Slot = "13")]
		protected override void OnFinished()
		{
		}

		[Token(Token = "0x60029CA")]
		[Address(RVA = "0x19529C4", Offset = "0x19529C4", VA = "0x19529C4")]
		[DebuggerHidden]
		private IEnumerator WaitForPendingResourceAccesses(HashSet<string> resourceAccesses)
		{
			return null;
		}

		[Token(Token = "0x60029CB")]
		[Address(RVA = "0x19528E4", Offset = "0x19528E4", VA = "0x19528E4")]
		[DebuggerHidden]
		private IEnumerator LoadResourcesAsync()
		{
			return null;
		}

		[Token(Token = "0x60029CC")]
		[Address(RVA = "0x1952A40", Offset = "0x1952A40", VA = "0x1952A40")]
		private static HashSet<string> GetDependencyGraph(string bundleName, out Dictionary<string, HashSet<string>> dependencyToParents, out HashSet<string> leafDependencies)
		{
			return null;
		}

		[Token(Token = "0x60029CD")]
		[Address(RVA = "0x1952E58", Offset = "0x1952E58", VA = "0x1952E58")]
		[DebuggerHidden]
		private static IEnumerator PreloadAssetBundleDependencyGraph(string bundleName, HashSet<string> leafDependencies, Dictionary<string, HashSet<string>> dependencyToParents)
		{
			return null;
		}

		[Token(Token = "0x60029CE")]
		[Address(RVA = "0x1952F00", Offset = "0x1952F00", VA = "0x1952F00")]
		[DebuggerHidden]
		private static IEnumerator PreLoadAssetBundleDependencies(HashSet<string> dependencies)
		{
			return null;
		}

		[Token(Token = "0x60029CF")]
		[Address(RVA = "0x1952F74", Offset = "0x1952F74", VA = "0x1952F74")]
		[DebuggerHidden]
		private static IEnumerator PreLoadAssetBundleDependency(string dependency)
		{
			return null;
		}

		[Token(Token = "0x60029D0")]
		[Address(RVA = "0x1952FE8", Offset = "0x1952FE8", VA = "0x1952FE8")]
		[DebuggerHidden]
		private IEnumerator LoadAssetBundleDependency(string bundleName, [Optional] ResourceDatabaseNotification callback)
		{
			return null;
		}

		[Token(Token = "0x60029D1")]
		[Address(RVA = "0x195308C", Offset = "0x195308C", VA = "0x195308C")]
		[DebuggerHidden]
		private IEnumerator LoadAssetBundle(string bundleName, Reference<AssetBundle> assetBundleReference, [Optional] ResourceDatabaseNotification callback)
		{
			return null;
		}

		[Token(Token = "0x60029D2")]
		[Address(RVA = "0x195314C", Offset = "0x195314C", VA = "0x195314C")]
		[DebuggerHidden]
		private IEnumerator LoadResourceAccessFromResources(string path, HashSet<ResourceAccess> result)
		{
			return null;
		}

		[Token(Token = "0x60029D3")]
		[Address(RVA = "0x19531E0", Offset = "0x19531E0", VA = "0x19531E0")]
		[DebuggerHidden]
		private IEnumerator LoadResourceAccessFromAssetBundle(string path, AssetBundle bundle, HashSet<ResourceAccess> result)
		{
			return null;
		}
	}

	[Token(Token = "0x2000761")]
	internal class WaitForDownloadAssetBundleAsync : CustomRoutine
	{
		[Token(Token = "0x2000E00")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x848908", Offset = "0x848908")]
		private sealed class _003CDownloadAssetBundle_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
		{
			[Token(Token = "0x40045EE")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal string _003CbundleName_003E__0;

			[Token(Token = "0x40045EF")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			internal HashSet<string> _003Cdependencies_003E__0;

			[Token(Token = "0x40045F0")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
			internal IEnumerator[] _003CparallelBundleDownloadingRoutine_003E__0;

			[Token(Token = "0x40045F1")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
			internal int _003Ci_003E__0;

			[Token(Token = "0x40045F2")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
			internal HashSet<string>.Enumerator _0024locvar0;

			[Token(Token = "0x40045F3")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
			internal WaitForDownloadAssetBundleAsync _0024this;

			[Token(Token = "0x40045F4")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
			internal object _0024current;

			[Token(Token = "0x40045F5")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
			internal bool _0024disposing;

			[Token(Token = "0x40045F6")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
			internal int _0024PC;

			[Token(Token = "0x17000D9B")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
			{
				[Token(Token = "0x60059F5")]
				[Address(RVA = "0x1951CFC", Offset = "0x1951CFC", VA = "0x1951CFC", Slot = "8")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x17000D9C")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x60059F6")]
				[Address(RVA = "0x1951D04", Offset = "0x1951D04", VA = "0x1951D04", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x60059F3")]
			[Address(RVA = "0x195177C", Offset = "0x195177C", VA = "0x195177C")]
			[DebuggerHidden]
			public _003CDownloadAssetBundle_003Ec__Iterator0()
			{
			}

			[Token(Token = "0x60059F4")]
			[Address(RVA = "0x1951988", Offset = "0x1951988", VA = "0x1951988", Slot = "5")]
			public bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x60059F7")]
			[Address(RVA = "0x1951D0C", Offset = "0x1951D0C", VA = "0x1951D0C", Slot = "7")]
			[DebuggerHidden]
			public void Dispose()
			{
			}

			[Token(Token = "0x60059F8")]
			[Address(RVA = "0x1951D20", Offset = "0x1951D20", VA = "0x1951D20", Slot = "6")]
			[DebuggerHidden]
			public void Reset()
			{
			}
		}

		[Token(Token = "0x2000E01")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x848968", Offset = "0x848968")]
		private sealed class _003CDownloadAssetBundle_003Ec__Iterator1 : IEnumerator, IDisposable, IEnumerator<object>
		{
			[Token(Token = "0x40045F7")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal bool _003CfollowProgression_003E__0;

			[Token(Token = "0x40045F8")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
			internal string bundleName;

			[Token(Token = "0x40045F9")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
			internal long _003CprogressionLastValue_003E__0;

			[Token(Token = "0x40045FA")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
			internal long _003CprogressionCacheOrDownload_003E__0;

			[Token(Token = "0x40045FB")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
			internal Hash128 _003CbundleHash_003E__0;

			[Token(Token = "0x40045FC")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
			internal Reference<AssetBundle> _003CassetBundleReference_003E__1;

			[Token(Token = "0x40045FD")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
			internal Reference<long> _003CassetBundleSizeReference_003E__1;

			[Token(Token = "0x40045FE")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
			internal WaitForRetrieveAssetBundleAsync _003CasyncRequest_003E__1;

			[Token(Token = "0x40045FF")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
			internal SimpleRoutine _003Cr_003E__1;

			[Token(Token = "0x4004600")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
			internal WaitForDownloadAssetBundleAsync _0024this;

			[Token(Token = "0x4004601")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
			internal object _0024current;

			[Token(Token = "0x4004602")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
			internal bool _0024disposing;

			[Token(Token = "0x4004603")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x74")]
			internal int _0024PC;

			[Token(Token = "0x17000D9D")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
			{
				[Token(Token = "0x60059FB")]
				[Address(RVA = "0x1952474", Offset = "0x1952474", VA = "0x1952474", Slot = "8")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x17000D9E")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x60059FC")]
				[Address(RVA = "0x195247C", Offset = "0x195247C", VA = "0x195247C", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x60059F9")]
			[Address(RVA = "0x1951810", Offset = "0x1951810", VA = "0x1951810")]
			[DebuggerHidden]
			public _003CDownloadAssetBundle_003Ec__Iterator1()
			{
			}

			[Token(Token = "0x60059FA")]
			[Address(RVA = "0x1951D84", Offset = "0x1951D84", VA = "0x1951D84", Slot = "5")]
			public bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x60059FD")]
			[Address(RVA = "0x1952484", Offset = "0x1952484", VA = "0x1952484", Slot = "7")]
			[DebuggerHidden]
			public void Dispose()
			{
			}

			[Token(Token = "0x60059FE")]
			[Address(RVA = "0x1952498", Offset = "0x1952498", VA = "0x1952498", Slot = "6")]
			[DebuggerHidden]
			public void Reset()
			{
			}
		}

		[Token(Token = "0x4002701")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		private string _id;

		[Token(Token = "0x4002702")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		private WaitForDownloadResourcesAsync.CommonData _commonData;

		[Token(Token = "0x60029D5")]
		[Address(RVA = "0x19515C4", Offset = "0x19515C4", VA = "0x19515C4")]
		internal WaitForDownloadAssetBundleAsync(string id, WaitForDownloadResourcesAsync.CommonData commonData)
		{
		}

		[Token(Token = "0x60029D6")]
		[Address(RVA = "0x1951600", Offset = "0x1951600", VA = "0x1951600", Slot = "11")]
		protected override void OnStarted()
		{
		}

		[Token(Token = "0x60029D7")]
		[Address(RVA = "0x1951678", Offset = "0x1951678", VA = "0x1951678")]
		[DebuggerHidden]
		private IEnumerator DownloadAssetBundle()
		{
			return null;
		}

		[Token(Token = "0x60029D8")]
		[Address(RVA = "0x1951784", Offset = "0x1951784", VA = "0x1951784")]
		[DebuggerHidden]
		private IEnumerator DownloadAssetBundle(string bundleName)
		{
			return null;
		}

		[Token(Token = "0x60029D9")]
		[Address(RVA = "0x1951818", Offset = "0x1951818", VA = "0x1951818")]
		private void UpdateProgression(bool followProgression, ref long progressionLastValue, long assetBundleSize, ref long cacheOrDownloadLastValue, string bundleName)
		{
		}
	}

	[Token(Token = "0x2000762")]
	internal abstract class WaitForLoadResourcesAsync : CustomRoutine
	{
		[Token(Token = "0x4002703")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		protected static HashSet<WaitForLoadResourcesAsync> _sActiveLoading;

		[Token(Token = "0x4002704")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public static Dictionary<string, int> sLoadingResourceAccess;

		[Token(Token = "0x60029DA")]
		[Address(RVA = "0x19524FC", Offset = "0x19524FC", VA = "0x19524FC")]
		protected WaitForLoadResourcesAsync()
		{
		}

		[Token(Token = "0x60029DB")]
		[Address(RVA = "0x1952508", Offset = "0x1952508", VA = "0x1952508")]
		public static void UnloadResourceAccess(ResourceAccess resourceAccess, Context context)
		{
		}
	}

	[Token(Token = "0x2000763")]
	private class WaitForRetrieveAssetBundleAsync : CustomRoutine
	{
		[Token(Token = "0x2000E02")]
		[AttributeAttribute(Name = "CompilerGeneratedAttribute", RVA = "0x8489D8", Offset = "0x8489D8")]
		private sealed class _003CRetrieveAssetBundle_003Ec__Iterator0 : IEnumerator, IDisposable, IEnumerator<object>
		{
			[Token(Token = "0x4004604")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
			internal Hash128 _003Chash_003E__0;

			[Token(Token = "0x4004605")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
			internal string _003CbundleUrl_003E__0;

			[Token(Token = "0x4004606")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
			internal bool _003CisLocal_003E__0;

			[Token(Token = "0x4004607")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
			internal long _003CbundleSize_003E__0;

			[Token(Token = "0x4004608")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
			internal int _003CretryAttempt_003E__0;

			[Token(Token = "0x4004609")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
			internal bool _003Cfailure_003E__0;

			[Token(Token = "0x400460A")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
			internal string _003CcoreFolder_003E__1;

			[Token(Token = "0x400460B")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
			internal string _003CsubFolder_003E__1;

			[Token(Token = "0x400460C")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
			internal bool _003CisWebServer_003E__1;

			[Token(Token = "0x400460D")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
			internal UnityWebRequest _003CwebRequest_003E__2;

			[Token(Token = "0x400460E")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
			internal AssetBundleCreateRequest _003ClocalRequest_003E__3;

			[Token(Token = "0x400460F")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
			internal bool _003CisCached_003E__4;

			[Token(Token = "0x4004610")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
			internal UnityWebRequest _003CwebRequest_003E__5;

			[Token(Token = "0x4004611")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
			internal WaitForRetrieveAssetBundleAsync _0024this;

			[Token(Token = "0x4004612")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
			internal object _0024current;

			[Token(Token = "0x4004613")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x88")]
			internal bool _0024disposing;

			[Token(Token = "0x4004614")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
			internal int _0024PC;

			[Token(Token = "0x17000D9F")]
			private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002ECurrent
			{
				[Token(Token = "0x6005A01")]
				[Address(RVA = "0x19575EC", Offset = "0x19575EC", VA = "0x19575EC", Slot = "8")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x17000DA0")]
			private object System_002ECollections_002EIEnumerator_002ECurrent
			{
				[Token(Token = "0x6005A02")]
				[Address(RVA = "0x19575F4", Offset = "0x19575F4", VA = "0x19575F4", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[Token(Token = "0x60059FF")]
			[Address(RVA = "0x19564A0", Offset = "0x19564A0", VA = "0x19564A0")]
			[DebuggerHidden]
			public _003CRetrieveAssetBundle_003Ec__Iterator0()
			{
			}

			[Token(Token = "0x6005A00")]
			[Address(RVA = "0x1956538", Offset = "0x1956538", VA = "0x1956538", Slot = "5")]
			public bool MoveNext()
			{
				return default;
			}

			[Token(Token = "0x6005A03")]
			[Address(RVA = "0x19575FC", Offset = "0x19575FC", VA = "0x19575FC", Slot = "7")]
			[DebuggerHidden]
			public void Dispose()
			{
			}

			[Token(Token = "0x6005A04")]
			[Address(RVA = "0x1957610", Offset = "0x1957610", VA = "0x1957610", Slot = "6")]
			[DebuggerHidden]
			public void Reset()
			{
			}
		}

		[Token(Token = "0x4002705")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		private string _bundleName;

		[Token(Token = "0x4002706")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		private Reference<AssetBundle> _assetBundleReference;

		[Token(Token = "0x4002707")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		private Reference<long> _sizeProgressionReference;

		[Token(Token = "0x4002708")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		private static readonly float[] kRetryAttemptTime;

		[Token(Token = "0x60029DD")]
		[Address(RVA = "0x19523A0", Offset = "0x19523A0", VA = "0x19523A0")]
		public WaitForRetrieveAssetBundleAsync(string bundleName, Reference<AssetBundle> assetBundleReference, [Optional] Reference<long> sizeProgressionReference, [Optional] string name)
		{
		}

		[Token(Token = "0x60029DE")]
		[Address(RVA = "0x19563BC", Offset = "0x19563BC", VA = "0x19563BC", Slot = "11")]
		protected override void OnStarted()
		{
		}

		[Token(Token = "0x60029DF")]
		[Address(RVA = "0x1956434", Offset = "0x1956434", VA = "0x1956434")]
		[DebuggerHidden]
		private IEnumerator RetrieveAssetBundle()
		{
			return null;
		}
	}

	[Token(Token = "0x40026CB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	public static readonly Debug.ToggleLogStyle Logger;

	[Token(Token = "0x40026CC")]
	public const char kSeparator = ';';

	[Token(Token = "0x40026CD")]
	public const char kIdSeparator = '_';

	[Token(Token = "0x40026CE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	private static int _sBumpMapId;

	[Token(Token = "0x40026CF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC")]
	private static int _sCubeMapId;

	[Token(Token = "0x40026D0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	private static Dictionary<string, AssetBundle> _sPackageIdToAssetBundle;

	[Token(Token = "0x40026D1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	private static Dictionary<Context, HashSet<string>> _sContextToPackageId;

	[Token(Token = "0x40026D2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	private static Dictionary<string, HashSet<Context>> _sPackageIdToContext;

	[Token(Token = "0x40026D3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	private static Dictionary<Context, HashSet<string>> _sContextToResourceKey;

	[Token(Token = "0x40026D4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	private static Dictionary<string, HashSet<Context>> _sResourceKeyToContext;

	[Token(Token = "0x40026D5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	private static Dictionary<string, WeakReference> _sResourceKeyToWeakReference;

	[Token(Token = "0x40026D6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	private static Dictionary<AssetBundle, HashSet<string>> _sAssetBundleDependencyToPackageId;

	[Token(Token = "0x40026D7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	private static Dictionary<string, HashSet<AssetBundle>> _sPackageIdToAssetBundleDependency;

	[Token(Token = "0x40026D8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	private static Dictionary<string, AssetBundle> _sNameToAssetBundle;

	[Token(Token = "0x40026D9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	private static Dictionary<AssetBundle, string> _sAssetBundleToName;

	[Token(Token = "0x40026DA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	private static HashSet<string> _sDownloadingAssetBundle;

	[Token(Token = "0x40026DB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	[ReadOnly]
	public int Version;

	[Token(Token = "0x40026DC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	[ReadOnly]
	public string GameVersion;

	[Token(Token = "0x40026DD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	[ReadOnly]
	public PackageInfo.Dictionary SerializedPackagesInfos;

	[Token(Token = "0x40026DE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
	private static ResourcesDatabase _sInstanceCached;

	[Token(Token = "0x40026DF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	[SerializeField]
	[ReadOnly]
	private ResourcesDefinitionTable _resourcesDefinitionTable;

	[Token(Token = "0x40026E0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	[SerializeField]
	[ReadOnly]
	private AssetBundleVersion.Manifest _assetBundleVersionManifest;

	[Token(Token = "0x40026E1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	[SerializeField]
	[ReadOnly]
	private AssetBundleDependencies.Manifest _assetBundleDependenciesManifest;

	[Token(Token = "0x40026E2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	[ReadOnly]
	public AudioTable SerializedAudioTable;

	[Token(Token = "0x40026E3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	[ReadOnly]
	public SoftReferenceDataTable SerializedSoftReferenceDataTable;

	[Token(Token = "0x1700040C")]
	public static PackageInfo.Dictionary sPackagesInfos
	{
		[Token(Token = "0x6002985")]
		[Address(RVA = "0x192CDC0", Offset = "0x192CDC0", VA = "0x192CDC0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700040D")]
	private static ResourcesDatabase _sInstance
	{
		[Token(Token = "0x6002986")]
		[Address(RVA = "0x192C65C", Offset = "0x192C65C", VA = "0x192C65C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700040E")]
	private static string _sStreamingAssetsBundlesUrl
	{
		[Token(Token = "0x6002996")]
		[Address(RVA = "0x192E6AC", Offset = "0x192E6AC", VA = "0x192E6AC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700040F")]
	public static AudioTable sAudioTable
	{
		[Token(Token = "0x6002998")]
		[Address(RVA = "0x192E734", Offset = "0x192E734", VA = "0x192E734")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000410")]
	public static SoftReferenceDataTable sSoftReferenceDataTable
	{
		[Token(Token = "0x6002999")]
		[Address(RVA = "0x192E7A4", Offset = "0x192E7A4", VA = "0x192E7A4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6002980")]
	[Address(RVA = "0x192C4E8", Offset = "0x192C4E8", VA = "0x192C4E8")]
	public ResourcesDatabase()
	{
	}

	[Token(Token = "0x6002981")]
	[Address(RVA = "0x192C5EC", Offset = "0x192C5EC", VA = "0x192C5EC")]
	public static int GetVersion()
	{
		return default;
	}

	[Token(Token = "0x6002982")]
	[Address(RVA = "0x192CC18", Offset = "0x192CC18", VA = "0x192CC18")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6002983")]
	[Address(RVA = "0x192CD30", Offset = "0x192CD30", VA = "0x192CD30")]
	public bool IsCompatibleWithGameVersion()
	{
		return default;
	}

	[Token(Token = "0x6002984")]
	[Address(RVA = "0x192CDB8", Offset = "0x192CDB8", VA = "0x192CDB8")]
	private bool ValidServerCertificate(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
	{
		return default;
	}

	[Token(Token = "0x6002987")]
	[Address(RVA = "0x192D1E4", Offset = "0x192D1E4", VA = "0x192D1E4")]
	public static UpdateResourcesDatabaseRequest Update(int specificVersion = -1, bool onlyGetVersion = false)
	{
		return null;
	}

	[Token(Token = "0x6002988")]
	[Address(RVA = "0x192D2AC", Offset = "0x192D2AC", VA = "0x192D2AC")]
	public static void UnloadContext(Context context)
	{
	}

	[Token(Token = "0x6002989")]
	[Address(RVA = "0x192DC1C", Offset = "0x192DC1C", VA = "0x192DC1C")]
	public static void UnloadAllContexts()
	{
	}

	[Token(Token = "0x600298A")]
	public static void UnloadAsset<T>(T asset) where T : UnityEngine.Object
	{
	}

	[Token(Token = "0x600298B")]
	public static void UnloadAssetFull<T>(T asset) where T : UnityEngine.Object
	{
	}

	[Token(Token = "0x600298C")]
	[Address(RVA = "0x192DD18", Offset = "0x192DD18", VA = "0x192DD18")]
	private static void UnloadGameObject(GameObject gameObject)
	{
	}

	[Token(Token = "0x600298D")]
	[Address(RVA = "0x192DEA0", Offset = "0x192DEA0", VA = "0x192DEA0")]
	private static void UnloadMeshFilter(MeshFilter mf)
	{
	}

	[Token(Token = "0x600298E")]
	[Address(RVA = "0x192DEDC", Offset = "0x192DEDC", VA = "0x192DEDC")]
	private static void UnloadRenderer(Renderer renderer)
	{
	}

	[Token(Token = "0x600298F")]
	[Address(RVA = "0x192DFB8", Offset = "0x192DFB8", VA = "0x192DFB8")]
	private static void UnloadMaterial(Material material)
	{
	}

	[Token(Token = "0x6002990")]
	[Address(RVA = "0x192E150", Offset = "0x192E150", VA = "0x192E150")]
	public static HashSet<string> GetAllDependencies(string bundleName)
	{
		return null;
	}

	[Token(Token = "0x6002991")]
	[Address(RVA = "0x192E204", Offset = "0x192E204", VA = "0x192E204")]
	private static void GetAllDependenciesRecursive(string bundleName, HashSet<string> dependencies, HashSet<string> analysedAssetBundles)
	{
	}

	[Token(Token = "0x6002992")]
	[Address(RVA = "0x192E3F4", Offset = "0x192E3F4", VA = "0x192E3F4")]
	internal static bool IsAssetBundle(string id)
	{
		return default;
	}

	[Token(Token = "0x6002993")]
	[Address(RVA = "0x192E484", Offset = "0x192E484", VA = "0x192E484")]
	internal static Hash128 GetHash(string id)
	{
		return default;
	}

	[Token(Token = "0x6002994")]
	[Address(RVA = "0x192E530", Offset = "0x192E530", VA = "0x192E530")]
	internal static long GetSize(string id)
	{
		return default;
	}

	[Token(Token = "0x6002995")]
	[Address(RVA = "0x192E5D4", Offset = "0x192E5D4", VA = "0x192E5D4")]
	internal static bool IsLocal(string id)
	{
		return default;
	}

	[Token(Token = "0x6002997")]
	[Address(RVA = "0x192CE30", Offset = "0x192CE30", VA = "0x192CE30")]
	private static bool MergeResourcesDatabase(ResourcesDatabase oldDatabase, ResourcesDatabase newDatabase)
	{
		return default;
	}
}
