using System;
using System.Collections;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Web
{
	/// <summary>Encapsulates the HTTP intrinsic object that enables information to be shared across multiple requests and sessions within an ASP.NET application.</summary>
	// Token: 0x02000023 RID: 35
	[TypeForwardedFrom("System.Web.Abstractions, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public class HttpApplicationStateWrapper : HttpApplicationStateBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.HttpApplicationStateWrapper" /> class. </summary>
		/// <param name="httpApplicationState">The object that this wrapper class provides access to.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="httpApplicationState" /> is <see langword="null" />.</exception>
		// Token: 0x06000106 RID: 262 RVA: 0x0000430B File Offset: 0x0000250B
		public HttpApplicationStateWrapper(HttpApplicationState httpApplicationState)
		{
			if (httpApplicationState == null)
			{
				throw new ArgumentNullException("httpApplicationState");
			}
			this._application = httpApplicationState;
		}

		/// <summary>Gets the keys for the objects in the collection.</summary>
		/// <returns>An array of state object keys.</returns>
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00004328 File Offset: 0x00002528
		public override string[] AllKeys
		{
			get
			{
				return this._application.AllKeys;
			}
		}

		/// <summary>Gets a reference to the <see cref="T:System.Web.HttpApplicationStateBase" /> object.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.HttpApplicationState" /> object.</returns>
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00004335 File Offset: 0x00002535
		public override HttpApplicationStateBase Contents
		{
			get
			{
				return this;
			}
		}

		/// <summary>Gets the number of objects in the collection.</summary>
		/// <returns>The number of objects in the collection.</returns>
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00004338 File Offset: 0x00002538
		public override int Count
		{
			get
			{
				return this._application.Count;
			}
		}

		/// <summary>Gets a value that indicates whether access to the collection is thread-safe.</summary>
		/// <returns>
		///     <see langword="true" /> if access is synchronized (thread-safe); otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00004345 File Offset: 0x00002545
		public override bool IsSynchronized
		{
			get
			{
				return ((ICollection)this._application).IsSynchronized;
			}
		}

		/// <summary>Gets a <see cref="T:System.Collections.Specialized.NameObjectCollectionBase.KeysCollection" /> instance that contains all the keys in the <see cref="T:System.Web.HttpApplicationStateWrapper" /> instance.</summary>
		/// <returns>A collection of all the keys in the collection.</returns>
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00004352 File Offset: 0x00002552
		public override NameObjectCollectionBase.KeysCollection Keys
		{
			get
			{
				return this._application.Keys;
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the collection.</summary>
		/// <returns>An object that can be used to synchronize access to the collection.</returns>
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600010C RID: 268 RVA: 0x0000435F File Offset: 0x0000255F
		public override object SyncRoot
		{
			get
			{
				return ((ICollection)this._application).SyncRoot;
			}
		}

		/// <summary>Gets a state object by index.</summary>
		/// <param name="index">The index of the object in the collection.</param>
		/// <returns>The object referenced by <paramref name="index" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is outside the valid range of indexes for the collection.</exception>
		// Token: 0x17000032 RID: 50
		public override object this[int index]
		{
			get
			{
				return this._application[index];
			}
		}

		/// <summary>Gets a state object by name.</summary>
		/// <param name="name">The name of the object in the collection.</param>
		/// <returns>The object referenced by <paramref name="name" />, if found; otherwise, <see langword="null" />.</returns>
		// Token: 0x17000033 RID: 51
		public override object this[string name]
		{
			get
			{
				return this._application[name];
			}
			set
			{
				this._application[name] = value;
			}
		}

		/// <summary>Gets all objects that are declared by an <see langword="object" /> element where the scope is set to "Application" in the ASP.NET application.</summary>
		/// <returns>A collection of objects in the application.</returns>
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00004397 File Offset: 0x00002597
		public override HttpStaticObjectsCollectionBase StaticObjects
		{
			get
			{
				return new HttpStaticObjectsCollectionWrapper(this._application.StaticObjects);
			}
		}

		/// <summary>Adds an object to the collection.</summary>
		/// <param name="name">The name of the object to add to the collection.</param>
		/// <param name="value">The value of the object.</param>
		// Token: 0x06000111 RID: 273 RVA: 0x000043A9 File Offset: 0x000025A9
		public override void Add(string name, object value)
		{
			this._application.Add(name, value);
		}

		/// <summary>Removes all objects from the collection.</summary>
		// Token: 0x06000112 RID: 274 RVA: 0x000043B8 File Offset: 0x000025B8
		public override void Clear()
		{
			this._application.Clear();
		}

		/// <summary>Copies the elements of the collection to an array, starting at the specified index in the array.</summary>
		/// <param name="array">The one-dimensional array that is the destination for the elements that are copied from the collection. The array must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which to begin copying.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="array" /> is multidimensional.-or-The number of elements in the source <see cref="T:System.Web.HttpApplicationStateWrapper" /> object is greater than the available space from <paramref name="index" /> to the end of the destination array.</exception>
		/// <exception cref="T:System.InvalidCastException">The type of the source <see cref="T:System.Web.HttpApplicationStateWrapper" /> object cannot be cast to the type of the destination array.</exception>
		// Token: 0x06000113 RID: 275 RVA: 0x000043C5 File Offset: 0x000025C5
		public override void CopyTo(Array array, int index)
		{
			((ICollection)this._application).CopyTo(array, index);
		}

		/// <summary>Returns a state object by index.</summary>
		/// <param name="index">The index of the application state object to get.</param>
		/// <returns>The object referenced by <paramref name="index" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is outside the valid range of indexes for the collection.</exception>
		// Token: 0x06000114 RID: 276 RVA: 0x000043D4 File Offset: 0x000025D4
		public override object Get(int index)
		{
			return this._application.Get(index);
		}

		/// <summary>Returns a state object by name.</summary>
		/// <param name="name">The name of the object to get.</param>
		/// <returns>The object referenced by <paramref name="name" />, if found; otherwise, <see langword="null" />.</returns>
		// Token: 0x06000115 RID: 277 RVA: 0x000043E2 File Offset: 0x000025E2
		public override object Get(string name)
		{
			return this._application.Get(name);
		}

		/// <summary>Returns an enumerator that can be used to iterate through a collection.</summary>
		/// <returns>An object that can be used to iterate through the collection.</returns>
		// Token: 0x06000116 RID: 278 RVA: 0x000043F0 File Offset: 0x000025F0
		public override IEnumerator GetEnumerator()
		{
			return ((IEnumerable)this._application).GetEnumerator();
		}

		/// <summary>Returns the name of a state object by index.</summary>
		/// <param name="index">The index of the application state object to get.</param>
		/// <returns>The name of the application state object.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is outside the valid range of indexes for the collection.</exception>
		// Token: 0x06000117 RID: 279 RVA: 0x000043FD File Offset: 0x000025FD
		public override string GetKey(int index)
		{
			return this._application.GetKey(index);
		}

		/// <summary>Returns the data that is necessary to serialize the <see cref="T:System.Web.HttpApplicationStateWrapper" /> object.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that contains the information that is required to serialize the <see cref="T:System.Web.HttpApplicationStateWrapper" /> object.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> object that contains the source and destination of the serialized stream that is associated with the <see cref="T:System.Web.HttpApplicationStateWrapper" /> object.</param>
		// Token: 0x06000118 RID: 280 RVA: 0x0000440B File Offset: 0x0000260B
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			this._application.GetObjectData(info, context);
		}

		/// <summary>Locks access to objects in the collection in order to enable synchronized access.</summary>
		// Token: 0x06000119 RID: 281 RVA: 0x0000441A File Offset: 0x0000261A
		public override void Lock()
		{
			this._application.Lock();
		}

		/// <summary>Raises the deserialization event when deserialization is finished.</summary>
		/// <param name="sender">The source of the deserialization event.</param>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that is associated with the current <see cref="T:System.Web.HttpApplicationStateWrapper" /> instance is invalid.</exception>
		// Token: 0x0600011A RID: 282 RVA: 0x00004427 File Offset: 0x00002627
		public override void OnDeserialization(object sender)
		{
			this._application.OnDeserialization(sender);
		}

		/// <summary>Removes the object specified by name from the collection.</summary>
		/// <param name="name">The name of the object to remove from the collection.</param>
		// Token: 0x0600011B RID: 283 RVA: 0x00004435 File Offset: 0x00002635
		public override void Remove(string name)
		{
			this._application.Remove(name);
		}

		/// <summary>Removes all objects from the collection.</summary>
		// Token: 0x0600011C RID: 284 RVA: 0x00004443 File Offset: 0x00002643
		public override void RemoveAll()
		{
			this._application.RemoveAll();
		}

		/// <summary>Removes the object specified by index from the collection.</summary>
		/// <param name="index">The position in the collection of the item to remove.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is outside the valid range of indexes for the collection.</exception>
		// Token: 0x0600011D RID: 285 RVA: 0x00004450 File Offset: 0x00002650
		public override void RemoveAt(int index)
		{
			this._application.RemoveAt(index);
		}

		/// <summary>Updates the value of an object in the collection.</summary>
		/// <param name="name">The name of the object to update.</param>
		/// <param name="value">The updated value of the object.</param>
		// Token: 0x0600011E RID: 286 RVA: 0x0000445E File Offset: 0x0000265E
		public override void Set(string name, object value)
		{
			this._application.Set(name, value);
		}

		/// <summary>Unlocks access to objects in the collection to enable synchronized access.</summary>
		// Token: 0x0600011F RID: 287 RVA: 0x0000446D File Offset: 0x0000266D
		public override void UnLock()
		{
			this._application.UnLock();
		}

		// Token: 0x04000107 RID: 263
		private HttpApplicationState _application;
	}
}
