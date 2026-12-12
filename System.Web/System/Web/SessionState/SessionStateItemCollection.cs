using System;
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using System.Security.Permissions;
using System.Web.Util;

namespace System.Web.SessionState
{
	/// <summary>A collection of objects stored in session state. This class cannot be inherited.</summary>
	// Token: 0x02000130 RID: 304
	public sealed class SessionStateItemCollection : NameObjectCollectionBase, ISessionStateItemCollection, ICollection, IEnumerable
	{
		/// <summary>Creates a new, empty <see cref="T:System.Web.SessionState.SessionStateItemCollection" /> object.</summary>
		// Token: 0x06001236 RID: 4662 RVA: 0x00032578 File Offset: 0x00030778
		public SessionStateItemCollection()
			: base(Misc.CaseInsensitiveInvariantKeyComparer)
		{
		}

		// Token: 0x06001237 RID: 4663 RVA: 0x00032590 File Offset: 0x00030790
		static SessionStateItemCollection()
		{
			Type type = typeof(string);
			SessionStateItemCollection.s_immutableTypes.Add(type, type);
			type = typeof(int);
			SessionStateItemCollection.s_immutableTypes.Add(type, type);
			type = typeof(bool);
			SessionStateItemCollection.s_immutableTypes.Add(type, type);
			type = typeof(DateTime);
			SessionStateItemCollection.s_immutableTypes.Add(type, type);
			type = typeof(decimal);
			SessionStateItemCollection.s_immutableTypes.Add(type, type);
			type = typeof(byte);
			SessionStateItemCollection.s_immutableTypes.Add(type, type);
			type = typeof(char);
			SessionStateItemCollection.s_immutableTypes.Add(type, type);
			type = typeof(float);
			SessionStateItemCollection.s_immutableTypes.Add(type, type);
			type = typeof(double);
			SessionStateItemCollection.s_immutableTypes.Add(type, type);
			type = typeof(sbyte);
			SessionStateItemCollection.s_immutableTypes.Add(type, type);
			type = typeof(short);
			SessionStateItemCollection.s_immutableTypes.Add(type, type);
			type = typeof(long);
			SessionStateItemCollection.s_immutableTypes.Add(type, type);
			type = typeof(ushort);
			SessionStateItemCollection.s_immutableTypes.Add(type, type);
			type = typeof(uint);
			SessionStateItemCollection.s_immutableTypes.Add(type, type);
			type = typeof(ulong);
			SessionStateItemCollection.s_immutableTypes.Add(type, type);
			type = typeof(TimeSpan);
			SessionStateItemCollection.s_immutableTypes.Add(type, type);
			type = typeof(Guid);
			SessionStateItemCollection.s_immutableTypes.Add(type, type);
			type = typeof(IntPtr);
			SessionStateItemCollection.s_immutableTypes.Add(type, type);
			type = typeof(UIntPtr);
			SessionStateItemCollection.s_immutableTypes.Add(type, type);
		}

		// Token: 0x06001238 RID: 4664 RVA: 0x0003275E File Offset: 0x0003095E
		internal static bool IsImmutable(object o)
		{
			return SessionStateItemCollection.s_immutableTypes[o.GetType()] != null;
		}

		// Token: 0x06001239 RID: 4665 RVA: 0x00032774 File Offset: 0x00030974
		internal void DeserializeAllItems()
		{
			if (this._serializedItems == null)
			{
				return;
			}
			object serializedItemsLock = this._serializedItemsLock;
			lock (serializedItemsLock)
			{
				for (int i = 0; i < this._serializedItems.Count; i++)
				{
					this.DeserializeItem(this._serializedItems.GetKey(i), false);
				}
			}
		}

		// Token: 0x0600123A RID: 4666 RVA: 0x000327E0 File Offset: 0x000309E0
		private void DeserializeItem(int index)
		{
			if (this._serializedItems == null)
			{
				return;
			}
			object serializedItemsLock = this._serializedItemsLock;
			lock (serializedItemsLock)
			{
				if (index < this._serializedItems.Count)
				{
					this.DeserializeItem(this._serializedItems.GetKey(index), false);
				}
			}
		}

		// Token: 0x0600123B RID: 4667 RVA: 0x00032848 File Offset: 0x00030A48
		[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.SerializationFormatter)]
		private object ReadValueFromStreamWithAssert()
		{
			return AltSerialization.ReadValueFromStream(new BinaryReader(this._stream));
		}

		// Token: 0x0600123C RID: 4668 RVA: 0x0003285C File Offset: 0x00030A5C
		private void DeserializeItem(string name, bool check)
		{
			object serializedItemsLock = this._serializedItemsLock;
			lock (serializedItemsLock)
			{
				if (check)
				{
					if (this._serializedItems == null)
					{
						return;
					}
					if (!this._serializedItems.ContainsKey(name))
					{
						return;
					}
				}
				SessionStateItemCollection.SerializedItemPosition serializedItemPosition = (SessionStateItemCollection.SerializedItemPosition)this._serializedItems[name];
				if (!serializedItemPosition.IsDeserialized)
				{
					this._stream.Seek((long)serializedItemPosition.Offset, SeekOrigin.Begin);
					if (!HttpRuntime.DisableProcessRequestInApplicationTrust && HttpRuntime.NamedPermissionSet != null && HttpRuntime.ProcessRequestInApplicationTrust)
					{
						HttpRuntime.NamedPermissionSet.PermitOnly();
					}
					object obj = this.ReadValueFromStreamWithAssert();
					base.BaseSet(name, obj);
					serializedItemPosition.MarkDeserializedOffsetAndCheck();
				}
			}
		}

		// Token: 0x0600123D RID: 4669 RVA: 0x0003291C File Offset: 0x00030B1C
		private void MarkItemDeserialized(string name)
		{
			if (this._serializedItems == null)
			{
				return;
			}
			object serializedItemsLock = this._serializedItemsLock;
			lock (serializedItemsLock)
			{
				if (this._serializedItems.ContainsKey(name))
				{
					((SessionStateItemCollection.SerializedItemPosition)this._serializedItems[name]).MarkDeserializedOffset();
				}
			}
		}

		// Token: 0x0600123E RID: 4670 RVA: 0x00032984 File Offset: 0x00030B84
		private void MarkItemDeserialized(int index)
		{
			if (this._serializedItems == null)
			{
				return;
			}
			object serializedItemsLock = this._serializedItemsLock;
			lock (serializedItemsLock)
			{
				if (index < this._serializedItems.Count)
				{
					((SessionStateItemCollection.SerializedItemPosition)this._serializedItems[index]).MarkDeserializedOffset();
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether the collection has been marked as changed.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.SessionState.SessionStateItemCollection" /> contents have been changed; otherwise, <see langword="false" />.</returns>
		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x0600123F RID: 4671 RVA: 0x000329F0 File Offset: 0x00030BF0
		// (set) Token: 0x06001240 RID: 4672 RVA: 0x000329F8 File Offset: 0x00030BF8
		public bool Dirty
		{
			get
			{
				return this._dirty;
			}
			set
			{
				this._dirty = value;
			}
		}

		/// <summary>Gets or sets a value in the collection by name.</summary>
		/// <param name="name">The key name of the value in the collection.</param>
		/// <returns>The value in the collection with the specified name. If the specified key is not found, attempting to get it returns <see langword="null" />, and attempting to set it creates a new element using the specified key.</returns>
		// Token: 0x170005BD RID: 1469
		public object this[string name]
		{
			get
			{
				this.DeserializeItem(name, true);
				object obj = base.BaseGet(name);
				if (obj != null && !SessionStateItemCollection.IsImmutable(obj))
				{
					this._dirty = true;
				}
				return obj;
			}
			set
			{
				this.MarkItemDeserialized(name);
				base.BaseSet(name, value);
				this._dirty = true;
			}
		}

		/// <summary>Gets or sets a value in the collection by numerical index.</summary>
		/// <param name="index">The numerical index of the value in the collection.</param>
		/// <returns>The value in the collection stored at the specified index. If the specified key is not found, attempting to get it returns <see langword="null" />, and attempting to set it creates a new element using the specified key.</returns>
		// Token: 0x170005BE RID: 1470
		public object this[int index]
		{
			get
			{
				this.DeserializeItem(index);
				object obj = base.BaseGet(index);
				if (obj != null && !SessionStateItemCollection.IsImmutable(obj))
				{
					this._dirty = true;
				}
				return obj;
			}
			set
			{
				this.MarkItemDeserialized(index);
				base.BaseSet(index, value);
				this._dirty = true;
			}
		}

		/// <summary>Deletes an item from the collection.</summary>
		/// <param name="name">The name of the item to delete from the collection. </param>
		// Token: 0x06001245 RID: 4677 RVA: 0x00032A94 File Offset: 0x00030C94
		public void Remove(string name)
		{
			object serializedItemsLock = this._serializedItemsLock;
			lock (serializedItemsLock)
			{
				if (this._serializedItems != null)
				{
					this._serializedItems.Remove(name);
				}
				base.BaseRemove(name);
				this._dirty = true;
			}
		}

		/// <summary>Deletes an item at a specified index from the collection.</summary>
		/// <param name="index">The index of the item to remove from the collection. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is less than zero.- or -
		///         <paramref name="index" /> is equal to or greater than <see cref="P:System.Collections.ICollection.Count" />.</exception>
		// Token: 0x06001246 RID: 4678 RVA: 0x00032AF0 File Offset: 0x00030CF0
		public void RemoveAt(int index)
		{
			object serializedItemsLock = this._serializedItemsLock;
			lock (serializedItemsLock)
			{
				if (this._serializedItems != null && index < this._serializedItems.Count)
				{
					this._serializedItems.RemoveAt(index);
				}
				base.BaseRemoveAt(index);
				this._dirty = true;
			}
		}

		/// <summary>Removes all values and keys from the session-state collection.</summary>
		// Token: 0x06001247 RID: 4679 RVA: 0x00032B5C File Offset: 0x00030D5C
		public void Clear()
		{
			object serializedItemsLock = this._serializedItemsLock;
			lock (serializedItemsLock)
			{
				if (this._serializedItems != null)
				{
					this._serializedItems.Clear();
				}
				base.BaseClear();
				this._dirty = true;
			}
		}

		/// <summary>Returns an enumerator that can be used to read all the key names in the collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can iterate through the variable names in the session-state collection.</returns>
		// Token: 0x06001248 RID: 4680 RVA: 0x00032BB8 File Offset: 0x00030DB8
		public override IEnumerator GetEnumerator()
		{
			this.DeserializeAllItems();
			return base.GetEnumerator();
		}

		/// <summary>Gets a collection of the variable names for all values stored in the collection.</summary>
		/// <returns>The <see cref="T:System.Collections.Specialized.NameObjectCollectionBase.KeysCollection" /> collection that contains all the collection keys. </returns>
		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06001249 RID: 4681 RVA: 0x00032BC6 File Offset: 0x00030DC6
		public override NameObjectCollectionBase.KeysCollection Keys
		{
			get
			{
				this.DeserializeAllItems();
				return base.Keys;
			}
		}

		// Token: 0x0600124A RID: 4682 RVA: 0x00032BD4 File Offset: 0x00030DD4
		[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.SerializationFormatter)]
		private void WriteValueToStreamWithAssert(object value, BinaryWriter writer)
		{
			AltSerialization.WriteValueToStream(value, writer);
		}

		/// <summary>Writes the contents of the collection to a <see cref="T:System.IO.BinaryWriter" />.</summary>
		/// <param name="writer">The <see cref="T:System.IO.BinaryWriter" /> used to write the serialized collection to a stream or encoded string.</param>
		// Token: 0x0600124B RID: 4683 RVA: 0x00032BE0 File Offset: 0x00030DE0
		public void Serialize(BinaryWriter writer)
		{
			byte[] array = null;
			Stream baseStream = writer.BaseStream;
			if (!HttpRuntime.DisableProcessRequestInApplicationTrust && HttpRuntime.NamedPermissionSet != null && HttpRuntime.ProcessRequestInApplicationTrust)
			{
				HttpRuntime.NamedPermissionSet.PermitOnly();
			}
			object serializedItemsLock = this._serializedItemsLock;
			lock (serializedItemsLock)
			{
				int count = this.Count;
				writer.Write(count);
				if (count > 0)
				{
					if (base.BaseGet(null) != null)
					{
						for (int i = 0; i < count; i++)
						{
							if (base.BaseGetKey(i) == null)
							{
								writer.Write(i);
								break;
							}
						}
					}
					else
					{
						writer.Write(-1);
					}
					for (int i = 0; i < count; i++)
					{
						string text = base.BaseGetKey(i);
						if (text != null)
						{
							writer.Write(text);
						}
					}
					long position = baseStream.Position;
					baseStream.Seek((long)(4 * count), SeekOrigin.Current);
					long position2 = baseStream.Position;
					for (int i = 0; i < count; i++)
					{
						if (this._serializedItems != null && i < this._serializedItems.Count && !((SessionStateItemCollection.SerializedItemPosition)this._serializedItems[i]).IsDeserialized)
						{
							SessionStateItemCollection.SerializedItemPosition serializedItemPosition = (SessionStateItemCollection.SerializedItemPosition)this._serializedItems[i];
							this._stream.Seek((long)serializedItemPosition.Offset, SeekOrigin.Begin);
							if (array == null || array.Length < serializedItemPosition.DataLength)
							{
								array = new byte[serializedItemPosition.DataLength];
							}
							this._stream.Read(array, 0, serializedItemPosition.DataLength);
							baseStream.Write(array, 0, serializedItemPosition.DataLength);
						}
						else
						{
							object obj = base.BaseGet(i);
							this.WriteValueToStreamWithAssert(obj, writer);
						}
						long position3 = baseStream.Position;
						baseStream.Seek((long)(i * 4) + position, SeekOrigin.Begin);
						writer.Write((int)(position3 - position2));
						baseStream.Seek(position3, SeekOrigin.Begin);
					}
				}
			}
		}

		/// <summary>Creates a <see cref="T:System.Web.SessionState.SessionStateItemCollection" /> collection from a storage location that is written to using the <see cref="M:System.Web.SessionState.SessionStateItemCollection.Serialize(System.IO.BinaryWriter)" /> method.</summary>
		/// <param name="reader">The <see cref="T:System.IO.BinaryReader" /> used to read the serialized collection from a stream or encoded string.</param>
		/// <returns>A <see cref="T:System.Web.SessionState.SessionStateItemCollection" /> collection populated with the contents from a storage location that is written to using the <see cref="M:System.Web.SessionState.SessionStateItemCollection.Serialize(System.IO.BinaryWriter)" /> method.</returns>
		/// <exception cref="T:System.Web.HttpException">The session state information is invalid or corrupted</exception>
		// Token: 0x0600124C RID: 4684 RVA: 0x00032DD4 File Offset: 0x00030FD4
		public static SessionStateItemCollection Deserialize(BinaryReader reader)
		{
			SessionStateItemCollection sessionStateItemCollection = new SessionStateItemCollection();
			int num = reader.ReadInt32();
			if (num > 0)
			{
				int num2 = reader.ReadInt32();
				sessionStateItemCollection._serializedItems = new SessionStateItemCollection.KeyedCollection(num);
				for (int i = 0; i < num; i++)
				{
					string text;
					if (i == num2)
					{
						text = null;
					}
					else
					{
						text = reader.ReadString();
					}
					sessionStateItemCollection.BaseSet(text, null);
				}
				int num3 = reader.ReadInt32();
				sessionStateItemCollection._serializedItems[sessionStateItemCollection.BaseGetKey(0)] = new SessionStateItemCollection.SerializedItemPosition(0, num3);
				for (int i = 1; i < num; i++)
				{
					int num4 = reader.ReadInt32();
					sessionStateItemCollection._serializedItems[sessionStateItemCollection.BaseGetKey(i)] = new SessionStateItemCollection.SerializedItemPosition(num3, num4 - num3);
					num3 = num4;
				}
				sessionStateItemCollection._iLastOffset = num3;
				byte[] array = new byte[sessionStateItemCollection._iLastOffset];
				int num5 = reader.BaseStream.Read(array, 0, sessionStateItemCollection._iLastOffset);
				if (num5 != sessionStateItemCollection._iLastOffset)
				{
					throw new HttpException(SR.GetString("Invalid_session_state"));
				}
				sessionStateItemCollection._stream = new MemoryStream(array);
			}
			sessionStateItemCollection._dirty = false;
			return sessionStateItemCollection;
		}

		// Token: 0x0400142C RID: 5164
		private static Hashtable s_immutableTypes = new Hashtable(19);

		// Token: 0x0400142D RID: 5165
		private const int NO_NULL_KEY = -1;

		// Token: 0x0400142E RID: 5166
		private const int SIZE_OF_INT32 = 4;

		// Token: 0x0400142F RID: 5167
		private bool _dirty;

		// Token: 0x04001430 RID: 5168
		private SessionStateItemCollection.KeyedCollection _serializedItems;

		// Token: 0x04001431 RID: 5169
		private Stream _stream;

		// Token: 0x04001432 RID: 5170
		private int _iLastOffset;

		// Token: 0x04001433 RID: 5171
		private object _serializedItemsLock = new object();

		// Token: 0x020008FD RID: 2301
		private class KeyedCollection : NameObjectCollectionBase
		{
			// Token: 0x0600689D RID: 26781 RVA: 0x00174772 File Offset: 0x00172972
			internal KeyedCollection(int count)
				: base(count, Misc.CaseInsensitiveInvariantKeyComparer)
			{
			}

			// Token: 0x17001D06 RID: 7430
			internal object this[string name]
			{
				get
				{
					return base.BaseGet(name);
				}
				set
				{
					if (base.BaseGet(name) == null && value == null)
					{
						return;
					}
					base.BaseSet(name, value);
				}
			}

			// Token: 0x17001D07 RID: 7431
			internal object this[int index]
			{
				get
				{
					return base.BaseGet(index);
				}
			}

			// Token: 0x060068A1 RID: 26785 RVA: 0x001747A4 File Offset: 0x001729A4
			internal void Remove(string name)
			{
				base.BaseRemove(name);
			}

			// Token: 0x060068A2 RID: 26786 RVA: 0x0013D76A File Offset: 0x0013B96A
			internal void RemoveAt(int index)
			{
				base.BaseRemoveAt(index);
			}

			// Token: 0x060068A3 RID: 26787 RVA: 0x0013D6D9 File Offset: 0x0013B8D9
			internal void Clear()
			{
				base.BaseClear();
			}

			// Token: 0x060068A4 RID: 26788 RVA: 0x000166A9 File Offset: 0x000148A9
			internal string GetKey(int index)
			{
				return base.BaseGetKey(index);
			}

			// Token: 0x060068A5 RID: 26789 RVA: 0x001747AD File Offset: 0x001729AD
			internal bool ContainsKey(string name)
			{
				return base.BaseGet(name) != null;
			}
		}

		// Token: 0x020008FE RID: 2302
		private class SerializedItemPosition
		{
			// Token: 0x060068A6 RID: 26790 RVA: 0x001747B9 File Offset: 0x001729B9
			internal SerializedItemPosition(int offset, int dataLength)
			{
				this._offset = offset;
				this._dataLength = dataLength;
			}

			// Token: 0x17001D08 RID: 7432
			// (get) Token: 0x060068A7 RID: 26791 RVA: 0x001747CF File Offset: 0x001729CF
			internal int Offset
			{
				get
				{
					return this._offset;
				}
			}

			// Token: 0x17001D09 RID: 7433
			// (get) Token: 0x060068A8 RID: 26792 RVA: 0x001747D7 File Offset: 0x001729D7
			internal int DataLength
			{
				get
				{
					return this._dataLength;
				}
			}

			// Token: 0x060068A9 RID: 26793 RVA: 0x001747DF File Offset: 0x001729DF
			internal void MarkDeserializedOffset()
			{
				this._offset = -1;
			}

			// Token: 0x060068AA RID: 26794 RVA: 0x001747E8 File Offset: 0x001729E8
			internal void MarkDeserializedOffsetAndCheck()
			{
				if (this._offset >= 0)
				{
					this.MarkDeserializedOffset();
				}
			}

			// Token: 0x17001D0A RID: 7434
			// (get) Token: 0x060068AB RID: 26795 RVA: 0x001747F9 File Offset: 0x001729F9
			internal bool IsDeserialized
			{
				get
				{
					return this._offset < 0;
				}
			}

			// Token: 0x040036E4 RID: 14052
			private int _offset;

			// Token: 0x040036E5 RID: 14053
			private int _dataLength;
		}
	}
}
