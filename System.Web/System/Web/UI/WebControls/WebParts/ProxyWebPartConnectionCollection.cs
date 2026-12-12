using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Contains a collection of static <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> objects, which is used when the connections are declared in content pages and the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control is declared in a master page. This class cannot be inherited.</summary>
	// Token: 0x02000565 RID: 1381
	[Editor("System.ComponentModel.Design.CollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	public sealed class ProxyWebPartConnectionCollection : CollectionBase
	{
		/// <summary>Gets a value indicating whether <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> objects can be added to the collection.</summary>
		/// <returns>
		///     <see langword="true" /> if connection objects cannot be added to the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x170014A7 RID: 5287
		// (get) Token: 0x06004617 RID: 17943 RVA: 0x000E7114 File Offset: 0x000E5314
		public bool IsReadOnly
		{
			get
			{
				return this._webPartManager != null && this._webPartManager.StaticConnections.IsReadOnly;
			}
		}

		/// <summary>Gets or sets a connection item within the collection, based on an index number indicating the item's location in the collection.</summary>
		/// <param name="index">An integer that indicates the index of a member of the collection.  </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> at the specified index in the collection.</returns>
		// Token: 0x170014A8 RID: 5288
		public WebPartConnection this[int index]
		{
			get
			{
				return (WebPartConnection)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		/// <summary>Returns a specific member of the collection according to a unique identifier.</summary>
		/// <param name="id">A string that contains the ID of a particular connection in the collection. </param>
		/// <returns>The first <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> whose ID matches the value of the <paramref name="id" /> parameter. Returns <see langword="null" /> if no match is found.</returns>
		// Token: 0x170014A9 RID: 5289
		public WebPartConnection this[string id]
		{
			get
			{
				foreach (object obj in base.List)
				{
					WebPartConnection webPartConnection = (WebPartConnection)obj;
					if (webPartConnection != null && string.Equals(webPartConnection.ID, id, StringComparison.OrdinalIgnoreCase))
					{
						return webPartConnection;
					}
				}
				return null;
			}
		}

		/// <summary>Adds a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> object to the collection.</summary>
		/// <param name="value">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> to add to the collection. </param>
		/// <returns>An integer value that indicates where the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> was inserted into the collection.</returns>
		// Token: 0x0600461B RID: 17947 RVA: 0x000170DB File Offset: 0x000152DB
		public int Add(WebPartConnection value)
		{
			return base.List.Add(value);
		}

		// Token: 0x0600461C RID: 17948 RVA: 0x000E71B0 File Offset: 0x000E53B0
		private void CheckReadOnly()
		{
			if (this.IsReadOnly)
			{
				throw new InvalidOperationException(SR.GetString("ProxyWebPartConnectionCollection_ReadOnly"));
			}
		}

		/// <summary>Returns a value indicating whether a particular <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> object exists in the collection.</summary>
		/// <param name="value">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> being checked for its existence in a collection. </param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="value" /> exists in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600461D RID: 17949 RVA: 0x00017184 File Offset: 0x00015384
		public bool Contains(WebPartConnection value)
		{
			return base.List.Contains(value);
		}

		/// <summary>Copies the collection to an array of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> objects.</summary>
		/// <param name="array">An array of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> objects to contain the copied collection. </param>
		/// <param name="index">An integer that indicates the starting point in the array at which to place the collection contents. </param>
		// Token: 0x0600461E RID: 17950 RVA: 0x00017192 File Offset: 0x00015392
		public void CopyTo(WebPartConnection[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		/// <summary>Returns the position of a particular member of the collection.</summary>
		/// <param name="value">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> that is a member of the collection. </param>
		/// <returns>An integer that indicates the position of a particular object in the collection.</returns>
		// Token: 0x0600461F RID: 17951 RVA: 0x000171A1 File Offset: 0x000153A1
		public int IndexOf(WebPartConnection value)
		{
			return base.List.IndexOf(value);
		}

		/// <summary>Inserts a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> object into the collection at the specified index.</summary>
		/// <param name="index">An integer indicating the ordinal position in the collection at which a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> should be inserted. </param>
		/// <param name="value">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> to insert into the collection.  </param>
		// Token: 0x06004620 RID: 17952 RVA: 0x000171AF File Offset: 0x000153AF
		public void Insert(int index, WebPartConnection value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06004621 RID: 17953 RVA: 0x000E71CC File Offset: 0x000E53CC
		protected override void OnClear()
		{
			this.CheckReadOnly();
			if (this._webPartManager != null)
			{
				foreach (object obj in this)
				{
					WebPartConnection webPartConnection = (WebPartConnection)obj;
					this._webPartManager.StaticConnections.Remove(webPartConnection);
				}
			}
			base.OnClear();
		}

		// Token: 0x06004622 RID: 17954 RVA: 0x000E7240 File Offset: 0x000E5440
		protected override void OnInsert(int index, object value)
		{
			this.CheckReadOnly();
			if (this._webPartManager != null)
			{
				this._webPartManager.StaticConnections.Insert(index, (WebPartConnection)value);
			}
			base.OnInsert(index, value);
		}

		// Token: 0x06004623 RID: 17955 RVA: 0x000E726F File Offset: 0x000E546F
		protected override void OnRemove(int index, object value)
		{
			this.CheckReadOnly();
			if (this._webPartManager != null)
			{
				this._webPartManager.StaticConnections.Remove((WebPartConnection)value);
			}
			base.OnRemove(index, value);
		}

		// Token: 0x06004624 RID: 17956 RVA: 0x000E72A0 File Offset: 0x000E54A0
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			this.CheckReadOnly();
			if (this._webPartManager != null)
			{
				int num = this._webPartManager.StaticConnections.IndexOf((WebPartConnection)oldValue);
				this._webPartManager.StaticConnections[num] = (WebPartConnection)newValue;
			}
			base.OnSet(index, oldValue, newValue);
		}

		// Token: 0x06004625 RID: 17957 RVA: 0x000E72F4 File Offset: 0x000E54F4
		protected override void OnValidate(object value)
		{
			base.OnValidate(value);
			if (value == null)
			{
				throw new ArgumentNullException("value", SR.GetString("Collection_CantAddNull"));
			}
			if (!(value is WebPartConnection))
			{
				throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[] { "WebPartConnection" }));
			}
		}

		/// <summary>Removes the specified <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> object from the collection.</summary>
		/// <param name="value">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> to be removed. </param>
		// Token: 0x06004626 RID: 17958 RVA: 0x000171BE File Offset: 0x000153BE
		public void Remove(WebPartConnection value)
		{
			base.List.Remove(value);
		}

		// Token: 0x06004627 RID: 17959 RVA: 0x000E7348 File Offset: 0x000E5548
		internal void SetWebPartManager(WebPartManager webPartManager)
		{
			this._webPartManager = webPartManager;
			foreach (object obj in this)
			{
				WebPartConnection webPartConnection = (WebPartConnection)obj;
				this._webPartManager.StaticConnections.Add(webPartConnection);
			}
		}

		// Token: 0x0400268F RID: 9871
		private WebPartManager _webPartManager;
	}
}
