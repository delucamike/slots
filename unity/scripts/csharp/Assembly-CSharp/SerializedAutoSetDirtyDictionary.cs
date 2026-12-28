using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20007CA")]
public static class SerializedAutoSetDirtyDictionary
{
	[Serializable]
	[Token(Token = "0x20007CB")]
	public abstract class Data<T> : SerializedDictionary.Data<T> where T : IComparable
	{
		[Serializable]
		[Token(Token = "0x20007CC")]
		public abstract class AutoSetDirtyDictionary<U> : Dictionary<U> where U : Data<T>, new()
		{
			[Token(Token = "0x6002C9C")]
			public AutoSetDirtyDictionary(ScriptableObject asset)
			{
			}

			[Token(Token = "0x6002C9D")]
			public virtual void SetDirty()
			{
			}

			[Token(Token = "0x6002C9E")]
			protected override void ListAdd(U value)
			{
			}

			[Token(Token = "0x6002C9F")]
			protected override void ListAssign(List<U> distinctList)
			{
			}

			[Token(Token = "0x6002CA0")]
			protected override void ListClear()
			{
			}

			[Token(Token = "0x6002CA1")]
			protected override void ListRemove(U alreadyExistingValue)
			{
			}

			[Token(Token = "0x6002CA2")]
			public override void OnAfterDeserialize()
			{
			}

			[Token(Token = "0x6002CA3")]
			private void AttachValueChanged(U value, bool attach = true)
			{
			}

			[Token(Token = "0x6002CA4")]
			private void AttachAllValuesChanged(bool attach = true)
			{
			}
		}

		[Token(Token = "0x400284A")]
		[FieldOffset(Offset = "0x0")]
		private Action _onValueChanged;

		[Token(Token = "0x6002C9A")]
		protected Data()
		{
		}

		[Token(Token = "0x6002C9B")]
		public void SetDirty()
		{
		}
	}
}
