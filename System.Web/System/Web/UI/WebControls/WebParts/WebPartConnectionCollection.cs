using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Represents a collection of connections for a control in a Web Parts zone. This class cannot be inherited.</summary>
	// Token: 0x02000584 RID: 1412
	[Editor("System.ComponentModel.Design.CollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	public sealed class WebPartConnectionCollection : CollectionBase
	{
		// Token: 0x0600479A RID: 18330 RVA: 0x000EC0B4 File Offset: 0x000EA2B4
		internal WebPartConnectionCollection(WebPartManager webPartManager)
		{
			this._webPartManager = webPartManager;
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnectionCollection" /> collection is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnectionCollection" /> is read-only; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001521 RID: 5409
		// (get) Token: 0x0600479B RID: 18331 RVA: 0x000EC0C3 File Offset: 0x000EA2C3
		public bool IsReadOnly
		{
			get
			{
				return this._readOnly;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> object at the specified index.</summary>
		/// <param name="index">The zero-based index location at which to get the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" />.</param>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> at the index specified.</returns>
		// Token: 0x17001522 RID: 5410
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

		/// <summary>Gets a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> object with the specified connection ID.</summary>
		/// <param name="id">The connection ID of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> to be retrieved.</param>
		/// <returns>The first occurrence of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> with the specified connection ID in the collection.</returns>
		// Token: 0x17001523 RID: 5411
		public WebPartConnection this[string id]
		{
			get
			{
				foreach (object obj in base.List)
				{
					WebPartConnection webPartConnection = (WebPartConnection)obj;
					if (string.Equals(webPartConnection.ID, id, StringComparison.OrdinalIgnoreCase))
					{
						return webPartConnection;
					}
				}
				return null;
			}
		}

		/// <summary>Adds a member to the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnectionCollection" /> collection.</summary>
		/// <param name="value">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" />  to be added to the collection.</param>
		/// <returns>An integer indicating the index where the connection will be added to the collection.</returns>
		// Token: 0x0600479F RID: 18335 RVA: 0x000170DB File Offset: 0x000152DB
		public int Add(WebPartConnection value)
		{
			return base.List.Add(value);
		}

		// Token: 0x060047A0 RID: 18336 RVA: 0x000EC134 File Offset: 0x000EA334
		private void CheckReadOnly()
		{
			if (this._readOnly)
			{
				throw new InvalidOperationException(SR.GetString(this._readOnlyExceptionMessage));
			}
		}

		/// <summary>Determines whether the specified <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> object is in the collection.</summary>
		/// <param name="value">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> to search for.</param>
		/// <returns>
		///     <see langword="true" /> if the object is in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x060047A1 RID: 18337 RVA: 0x00017184 File Offset: 0x00015384
		public bool Contains(WebPartConnection value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x060047A2 RID: 18338 RVA: 0x000EC150 File Offset: 0x000EA350
		internal bool ContainsProvider(WebPart provider)
		{
			foreach (object obj in base.List)
			{
				WebPartConnection webPartConnection = (WebPartConnection)obj;
				if (webPartConnection.Provider == provider)
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>Copies the elements of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnectionCollection" /> collection to an array, starting at a particular array index.</summary>
		/// <param name="array">The one-dimensional array into which the elements from the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnectionCollection" /> are copied. The array must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index " />is less than zero.</exception>
		// Token: 0x060047A3 RID: 18339 RVA: 0x00017192 File Offset: 0x00015392
		public void CopyTo(WebPartConnection[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		/// <summary>Determines the index of the specified <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> object in the collection.</summary>
		/// <param name="value">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> to determine the index of.</param>
		/// <returns>The zero-based index of the first occurrence of <paramref name="value" /> within the collection, if found; otherwise, -1.</returns>
		// Token: 0x060047A4 RID: 18340 RVA: 0x000171A1 File Offset: 0x000153A1
		public int IndexOf(WebPartConnection value)
		{
			return base.List.IndexOf(value);
		}

		/// <summary>Adds the specified <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> object to the collection at the specified index location.</summary>
		/// <param name="index">The zero-based index location at which to insert the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" />.</param>
		/// <param name="value">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> to insert.</param>
		// Token: 0x060047A5 RID: 18341 RVA: 0x000171AF File Offset: 0x000153AF
		public void Insert(int index, WebPartConnection value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x060047A6 RID: 18342 RVA: 0x000EC1B4 File Offset: 0x000EA3B4
		protected override void OnClear()
		{
			this.CheckReadOnly();
			base.OnClear();
		}

		// Token: 0x060047A7 RID: 18343 RVA: 0x000EC1C2 File Offset: 0x000EA3C2
		protected override void OnInsert(int index, object value)
		{
			this.CheckReadOnly();
			((WebPartConnection)value).SetWebPartManager(this._webPartManager);
			base.OnInsert(index, value);
		}

		// Token: 0x060047A8 RID: 18344 RVA: 0x000EC1E3 File Offset: 0x000EA3E3
		protected override void OnRemove(int index, object value)
		{
			this.CheckReadOnly();
			((WebPartConnection)value).SetWebPartManager(null);
			base.OnRemove(index, value);
		}

		// Token: 0x060047A9 RID: 18345 RVA: 0x000EC1FF File Offset: 0x000EA3FF
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			this.CheckReadOnly();
			((WebPartConnection)oldValue).SetWebPartManager(null);
			((WebPartConnection)newValue).SetWebPartManager(this._webPartManager);
			base.OnSet(index, oldValue, newValue);
		}

		// Token: 0x060047AA RID: 18346 RVA: 0x000EC230 File Offset: 0x000EA430
		protected override void OnValidate(object value)
		{
			base.OnValidate(value);
			if (value == null)
			{
				throw new ArgumentNullException("value", SR.GetString("Collection_CantAddNull"));
			}
			if (!(value is WebPartConnection))
			{
				throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[] { "WebPartConnection" }), "value");
			}
		}

		/// <summary>Removes the specified <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> object from the collection.</summary>
		/// <param name="value">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> to be removed.</param>
		// Token: 0x060047AB RID: 18347 RVA: 0x000171BE File Offset: 0x000153BE
		public void Remove(WebPartConnection value)
		{
			base.List.Remove(value);
		}

		// Token: 0x060047AC RID: 18348 RVA: 0x000EC287 File Offset: 0x000EA487
		internal void SetReadOnly(string exceptionMessage)
		{
			this._readOnlyExceptionMessage = exceptionMessage;
			this._readOnly = true;
		}

		// Token: 0x04002702 RID: 9986
		private bool _readOnly;

		// Token: 0x04002703 RID: 9987
		private string _readOnlyExceptionMessage;

		// Token: 0x04002704 RID: 9988
		private WebPartManager _webPartManager;
	}
}
