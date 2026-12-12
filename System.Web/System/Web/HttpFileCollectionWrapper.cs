using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Web
{
	/// <summary>Encapsulates the HTTP intrinsic object that provides access to files that were uploaded by a client.</summary>
	// Token: 0x0200002B RID: 43
	[TypeForwardedFrom("System.Web.Abstractions, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public class HttpFileCollectionWrapper : HttpFileCollectionBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.HttpFileCollectionWrapper" /> class. </summary>
		/// <param name="httpFileCollection">The object that this wrapper class provides access to.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="httpApplicationState" /> is <see langword="null" />.</exception>
		// Token: 0x060002C4 RID: 708 RVA: 0x00004F84 File Offset: 0x00003184
		public HttpFileCollectionWrapper(HttpFileCollection httpFileCollection)
		{
			if (httpFileCollection == null)
			{
				throw new ArgumentNullException("httpFileCollection");
			}
			this._collection = httpFileCollection;
		}

		/// <summary>Gets an array that contains the keys (names) of all posted file objects in the collection.</summary>
		/// <returns>An array of file names.</returns>
		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x00004FA1 File Offset: 0x000031A1
		public override string[] AllKeys
		{
			get
			{
				return this._collection.AllKeys;
			}
		}

		/// <summary>Gets the number of objects in the collection.</summary>
		/// <returns>The number of objects in the collection.</returns>
		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x00004FAE File Offset: 0x000031AE
		public override int Count
		{
			get
			{
				return ((ICollection)this._collection).Count;
			}
		}

		/// <summary>Gets a value that indicates whether access to the collection is thread-safe.</summary>
		/// <returns>
		///     <see langword="true" /> if access is synchronized (thread-safe); otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x00004FBB File Offset: 0x000031BB
		public override bool IsSynchronized
		{
			get
			{
				return ((ICollection)this._collection).IsSynchronized;
			}
		}

		/// <summary>Gets a <see cref="T:System.Collections.Specialized.NameObjectCollectionBase.KeysCollection" /> instance that contains all the keys in the <see cref="T:System.Web.HttpApplicationStateWrapper" /> instance.</summary>
		/// <returns>A collection that contains all the keys in the collection.</returns>
		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x00004FC8 File Offset: 0x000031C8
		public override NameObjectCollectionBase.KeysCollection Keys
		{
			get
			{
				return this._collection.Keys;
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the collection.</summary>
		/// <returns>An object that can be used to synchronize access to the collection.</returns>
		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060002C9 RID: 713 RVA: 0x00004FD5 File Offset: 0x000031D5
		public override object SyncRoot
		{
			get
			{
				return ((ICollection)this._collection).SyncRoot;
			}
		}

		/// <summary>Gets the posted file object that has the specified name from the collection.</summary>
		/// <param name="name">The name of the object to get.</param>
		/// <returns>The posted file object specified by <paramref name="name" />, if found; otherwise, <see langword="null" />.</returns>
		// Token: 0x17000164 RID: 356
		public override HttpPostedFileBase this[string name]
		{
			get
			{
				HttpPostedFile httpPostedFile = this._collection[name];
				if (httpPostedFile == null)
				{
					return null;
				}
				return new HttpPostedFileWrapper(httpPostedFile);
			}
		}

		/// <summary>Gets the posted file object at the specified index.</summary>
		/// <param name="index">The index of the item to get.</param>
		/// <returns>The posted file object specified by <paramref name="index" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is outside the valid range of indexes for the collection.</exception>
		// Token: 0x17000165 RID: 357
		public override HttpPostedFileBase this[int index]
		{
			get
			{
				HttpPostedFile httpPostedFile = this._collection[index];
				if (httpPostedFile == null)
				{
					return null;
				}
				return new HttpPostedFileWrapper(httpPostedFile);
			}
		}

		/// <summary>Copies the elements of the collection to an array, starting at the specified index in the array.</summary>
		/// <param name="dest">The one-dimensional array that is the destination of the elements copied from the collection. The array must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying starts.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="array" /> is multidimensional.-or-The number of elements in the source <see cref="T:System.Web.HttpFileCollectionWrapper" /> object is greater than the available space from <paramref name="index" /> to the end of the destination array.</exception>
		/// <exception cref="T:System.InvalidCastException">The type of the source <see cref="T:System.Web.HttpFileCollectionWrapper" /> object cannot be cast automatically to the type of the destination array.</exception>
		// Token: 0x060002CC RID: 716 RVA: 0x00005031 File Offset: 0x00003231
		public override void CopyTo(Array dest, int index)
		{
			this._collection.CopyTo(dest, index);
		}

		/// <summary>Returns the posted file object at the specified index.</summary>
		/// <param name="index">The index of the item to return.</param>
		/// <returns>The posted file object specified by <paramref name="index" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is outside the valid range of indexes for the collection.</exception>
		// Token: 0x060002CD RID: 717 RVA: 0x00005040 File Offset: 0x00003240
		public override HttpPostedFileBase Get(int index)
		{
			HttpPostedFile httpPostedFile = this._collection.Get(index);
			if (httpPostedFile == null)
			{
				return null;
			}
			return new HttpPostedFileWrapper(httpPostedFile);
		}

		/// <summary>Returns the posted file object that has the specified name from the collection.</summary>
		/// <param name="name">The name of the object to return.</param>
		/// <returns>The posted file object specified by <paramref name="name" />, if found; otherwise, <see langword="null" />.</returns>
		// Token: 0x060002CE RID: 718 RVA: 0x00005068 File Offset: 0x00003268
		public override HttpPostedFileBase Get(string name)
		{
			HttpPostedFile httpPostedFile = this._collection.Get(name);
			if (httpPostedFile == null)
			{
				return null;
			}
			return new HttpPostedFileWrapper(httpPostedFile);
		}

		/// <summary>Returns all files that match the specified name.</summary>
		/// <param name="name">The name to match.</param>
		/// <returns>The files that match the specified name.</returns>
		// Token: 0x060002CF RID: 719 RVA: 0x00005090 File Offset: 0x00003290
		public override IList<HttpPostedFileBase> GetMultiple(string name)
		{
			ICollection<HttpPostedFile> multiple = this._collection.GetMultiple(name);
			return multiple.Select<HttpPostedFile, HttpPostedFileBase>((HttpPostedFile f) => new HttpPostedFileWrapper(f)).ToList<HttpPostedFileBase>().AsReadOnly();
		}

		/// <summary>Returns an enumerator that can be used to iterate through the collection.</summary>
		/// <returns>An object that can be used to iterate through the collection.</returns>
		// Token: 0x060002D0 RID: 720 RVA: 0x000050D9 File Offset: 0x000032D9
		public override IEnumerator GetEnumerator()
		{
			return ((IEnumerable)this._collection).GetEnumerator();
		}

		/// <summary>Returns the name of the posted file object at the specified index.</summary>
		/// <param name="index">The index of the object name to return.</param>
		/// <returns>The name of the posted file object that is specified by <paramref name="index" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is outside the valid range of indexes for the collection.</exception>
		// Token: 0x060002D1 RID: 721 RVA: 0x000050E6 File Offset: 0x000032E6
		public override string GetKey(int index)
		{
			return this._collection.GetKey(index);
		}

		/// <summary>Returns the data that is required in order to serialize the <see cref="T:System.Web.HttpFileCollectionWrapper" /> object.</summary>
		/// <param name="info">The information that is required in order to serialize the <see cref="T:System.Web.HttpFileCollectionWrapper" /> object.</param>
		/// <param name="context">The source and destination of the serialized stream that is associated with the <see cref="T:System.Web.HttpFileCollectionWrapper" /> object.</param>
		// Token: 0x060002D2 RID: 722 RVA: 0x000050F4 File Offset: 0x000032F4
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			this._collection.GetObjectData(info, context);
		}

		/// <summary>Raises the deserialization event when deserialization is finished.</summary>
		/// <param name="sender">The source of the deserialization event.</param>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that is associated with the current <see cref="T:System.Web.HttpFileCollectionWrapper" /> instance is invalid.</exception>
		// Token: 0x060002D3 RID: 723 RVA: 0x00005103 File Offset: 0x00003303
		public override void OnDeserialization(object sender)
		{
			this._collection.OnDeserialization(sender);
		}

		// Token: 0x0400010B RID: 267
		private HttpFileCollection _collection;
	}
}
