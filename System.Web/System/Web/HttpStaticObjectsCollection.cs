using System;
using System.Collections;
using System.IO;
using System.Web.Util;

namespace System.Web
{
	/// <summary>Provides a collection of application-scoped objects for the <see cref="P:System.Web.HttpApplicationState.StaticObjects" /> property.</summary>
	// Token: 0x020000BC RID: 188
	public sealed class HttpStaticObjectsCollection : ICollection, IEnumerable
	{
		// Token: 0x06000D21 RID: 3361 RVA: 0x00024CCD File Offset: 0x00022ECD
		internal void Add(string name, Type t, bool lateBound)
		{
			this._objects.Add(name, new HttpStaticObjectsEntry(name, t, lateBound));
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06000D22 RID: 3362 RVA: 0x00024CE3 File Offset: 0x00022EE3
		internal IDictionary Objects
		{
			get
			{
				return this._objects;
			}
		}

		// Token: 0x06000D23 RID: 3363 RVA: 0x00024CEC File Offset: 0x00022EEC
		internal HttpStaticObjectsCollection Clone()
		{
			HttpStaticObjectsCollection httpStaticObjectsCollection = new HttpStaticObjectsCollection();
			IDictionaryEnumerator enumerator = this._objects.GetEnumerator();
			while (enumerator.MoveNext())
			{
				HttpStaticObjectsEntry httpStaticObjectsEntry = (HttpStaticObjectsEntry)enumerator.Value;
				httpStaticObjectsCollection.Add(httpStaticObjectsEntry.Name, httpStaticObjectsEntry.ObjectType, httpStaticObjectsEntry.LateBound);
			}
			return httpStaticObjectsCollection;
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x00024D3C File Offset: 0x00022F3C
		internal int GetInstanceCount()
		{
			int num = 0;
			IDictionaryEnumerator enumerator = this._objects.GetEnumerator();
			while (enumerator.MoveNext())
			{
				HttpStaticObjectsEntry httpStaticObjectsEntry = (HttpStaticObjectsEntry)enumerator.Value;
				if (httpStaticObjectsEntry.HasInstance)
				{
					num++;
				}
			}
			return num;
		}

		/// <summary>Gets a Boolean value indicating whether the collection has been accessed before.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.HttpStaticObjectsCollection" /> has never been accessed; otherwise, <see langword="false" />.</returns>
		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06000D25 RID: 3365 RVA: 0x00024D7A File Offset: 0x00022F7A
		public bool NeverAccessed
		{
			get
			{
				return this.GetInstanceCount() == 0;
			}
		}

		/// <summary>Gets the object with the specified name from the collection.</summary>
		/// <param name="name">The case-insensitive name of the object to get. </param>
		/// <returns>An object from the collection.</returns>
		// Token: 0x170004BE RID: 1214
		public object this[string name]
		{
			get
			{
				HttpStaticObjectsEntry httpStaticObjectsEntry = (HttpStaticObjectsEntry)this._objects[name];
				if (httpStaticObjectsEntry == null)
				{
					return null;
				}
				return httpStaticObjectsEntry.Instance;
			}
		}

		/// <summary>Returns the object with the specified name from the collection. This property is an alternative to the <see langword="this" /> accessor.</summary>
		/// <param name="name">The case-insensitive name of the object to return. </param>
		/// <returns>An object from the collection.</returns>
		// Token: 0x06000D27 RID: 3367 RVA: 0x00024DB2 File Offset: 0x00022FB2
		public object GetObject(string name)
		{
			return this[name];
		}

		/// <summary>Gets the number of objects in the collection.</summary>
		/// <returns>The number of objects in the collection.</returns>
		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06000D28 RID: 3368 RVA: 0x00024DBB File Offset: 0x00022FBB
		public int Count
		{
			get
			{
				return this._objects.Count;
			}
		}

		/// <summary>Returns a dictionary enumerator used for iterating through the key-and-value pairs contained in the collection.</summary>
		/// <returns>The enumerator for the collection.</returns>
		// Token: 0x06000D29 RID: 3369 RVA: 0x00024DC8 File Offset: 0x00022FC8
		public IEnumerator GetEnumerator()
		{
			return new HttpStaticObjectsEnumerator(this._objects.GetEnumerator());
		}

		/// <summary>Copies members of an <see cref="T:System.Web.HttpStaticObjectsCollection" /> into an array.</summary>
		/// <param name="array">The array to copy the <see cref="T:System.Web.HttpStaticObjectsCollection" /> into. </param>
		/// <param name="index">The member of the collection where copying starts. </param>
		// Token: 0x06000D2A RID: 3370 RVA: 0x00024DDC File Offset: 0x00022FDC
		public void CopyTo(Array array, int index)
		{
			foreach (object obj in this)
			{
				array.SetValue(obj, index++);
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the collection.</summary>
		/// <returns>The current <see cref="T:System.Web.HttpStaticObjectsCollection" />.</returns>
		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06000D2B RID: 3371 RVA: 0x00004335 File Offset: 0x00002535
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>Gets a value indicating whether the collection is read-only.</summary>
		/// <returns>Always returns <see langword="true" />.</returns>
		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06000D2C RID: 3372 RVA: 0x000097B7 File Offset: 0x000079B7
		public bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets a value indicating whether the collection is synchronized (that is, thread-safe).</summary>
		/// <returns>In this implementation, this property always returns <see langword="false" />.</returns>
		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06000D2D RID: 3373 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Writes the contents of the collection to a <see cref="T:System.IO.BinaryWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.IO.BinaryWriter" /> used to write the serialized collection to a stream or encoded string.</param>
		// Token: 0x06000D2E RID: 3374 RVA: 0x00024E0C File Offset: 0x0002300C
		public void Serialize(BinaryWriter writer)
		{
			writer.Write(this.Count);
			IDictionaryEnumerator enumerator = this._objects.GetEnumerator();
			while (enumerator.MoveNext())
			{
				HttpStaticObjectsEntry httpStaticObjectsEntry = (HttpStaticObjectsEntry)enumerator.Value;
				writer.Write(httpStaticObjectsEntry.Name);
				bool hasInstance = httpStaticObjectsEntry.HasInstance;
				writer.Write(hasInstance);
				if (hasInstance)
				{
					AltSerialization.WriteValueToStream(httpStaticObjectsEntry.Instance, writer);
				}
				else
				{
					writer.Write(httpStaticObjectsEntry.ObjectType.FullName);
					writer.Write(httpStaticObjectsEntry.LateBound);
				}
			}
		}

		/// <summary>Creates an <see cref="T:System.Web.HttpStaticObjectsCollection" /> object from a binary file that was written by using the <see cref="M:System.Web.HttpStaticObjectsCollection.Serialize(System.IO.BinaryWriter)" /> method.</summary>
		/// <param name="reader">The <see cref="T:System.IO.BinaryReader" /> used to read the serialized collection from a stream or encoded string.</param>
		/// <returns>An <see cref="T:System.Web.HttpStaticObjectsCollection" /> populated with the contents from a binary file written using the <see cref="M:System.Web.HttpStaticObjectsCollection.Serialize(System.IO.BinaryWriter)" /> method.</returns>
		// Token: 0x06000D2F RID: 3375 RVA: 0x00024E90 File Offset: 0x00023090
		public static HttpStaticObjectsCollection Deserialize(BinaryReader reader)
		{
			HttpStaticObjectsCollection httpStaticObjectsCollection = new HttpStaticObjectsCollection();
			int num = reader.ReadInt32();
			while (num-- > 0)
			{
				string text = reader.ReadString();
				bool flag = reader.ReadBoolean();
				HttpStaticObjectsEntry httpStaticObjectsEntry;
				if (flag)
				{
					object obj = AltSerialization.ReadValueFromStream(reader);
					httpStaticObjectsEntry = new HttpStaticObjectsEntry(text, obj, 0);
				}
				else
				{
					string text2 = reader.ReadString();
					bool flag2 = reader.ReadBoolean();
					httpStaticObjectsEntry = new HttpStaticObjectsEntry(text, Type.GetType(text2), flag2);
				}
				httpStaticObjectsCollection._objects.Add(text, httpStaticObjectsEntry);
			}
			return httpStaticObjectsCollection;
		}

		// Token: 0x040004E3 RID: 1251
		private IDictionary _objects = new Hashtable(StringComparer.OrdinalIgnoreCase);
	}
}
