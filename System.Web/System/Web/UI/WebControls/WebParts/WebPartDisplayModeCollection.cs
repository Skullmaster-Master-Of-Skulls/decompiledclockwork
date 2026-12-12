using System;
using System.Collections;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Contains a collection of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayMode" /> objects. This class cannot be inherited.</summary>
	// Token: 0x02000595 RID: 1429
	public sealed class WebPartDisplayModeCollection : CollectionBase
	{
		// Token: 0x06004807 RID: 18439 RVA: 0x000170A2 File Offset: 0x000152A2
		internal WebPartDisplayModeCollection()
		{
		}

		/// <summary>Gets a value indicating whether the collection is read-only.</summary>
		/// <returns>A Boolean value that indicates whether the collection is read-only. </returns>
		// Token: 0x1700154D RID: 5453
		// (get) Token: 0x06004808 RID: 18440 RVA: 0x000EC96D File Offset: 0x000EAB6D
		public bool IsReadOnly
		{
			get
			{
				return this._readOnly;
			}
		}

		/// <summary>Gets a specific member of the collection according to its index.</summary>
		/// <param name="index">An integer that indicates the index of a member of the collection. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayMode" /> at the specified index in the collection.</returns>
		// Token: 0x1700154E RID: 5454
		public WebPartDisplayMode this[int index]
		{
			get
			{
				return (WebPartDisplayMode)base.List[index];
			}
		}

		/// <summary>Gets a specific member of the collection according to a unique identifier.</summary>
		/// <param name="modeName">A string that contains the name of a particular display mode in the collection. </param>
		/// <returns>The first <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayMode" /> whose mode name matches the value of the <paramref name="modeName" /> parameter.</returns>
		// Token: 0x1700154F RID: 5455
		public WebPartDisplayMode this[string modeName]
		{
			get
			{
				foreach (object obj in base.List)
				{
					WebPartDisplayMode webPartDisplayMode = (WebPartDisplayMode)obj;
					if (string.Equals(webPartDisplayMode.Name, modeName, StringComparison.OrdinalIgnoreCase))
					{
						return webPartDisplayMode;
					}
				}
				return null;
			}
		}

		/// <summary>Adds a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayMode" /> object to the collection.</summary>
		/// <param name="value">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayMode" /> to add to the collection. </param>
		/// <returns>An integer value that indicates where the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayMode" /> was inserted into the collection. </returns>
		// Token: 0x0600480B RID: 18443 RVA: 0x000170DB File Offset: 0x000152DB
		public int Add(WebPartDisplayMode value)
		{
			return base.List.Add(value);
		}

		// Token: 0x0600480C RID: 18444 RVA: 0x000EC9F0 File Offset: 0x000EABF0
		internal int AddInternal(WebPartDisplayMode value)
		{
			bool readOnly = this._readOnly;
			this._readOnly = false;
			int num;
			try
			{
				try
				{
					num = base.List.Add(value);
				}
				finally
				{
					this._readOnly = readOnly;
				}
			}
			catch
			{
				throw;
			}
			return num;
		}

		// Token: 0x0600480D RID: 18445 RVA: 0x000ECA44 File Offset: 0x000EAC44
		private void CheckReadOnly()
		{
			if (this._readOnly)
			{
				throw new InvalidOperationException(SR.GetString(this._readOnlyExceptionMessage));
			}
		}

		/// <summary>Returns a value indicating whether a particular <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayMode" /> object exists in the collection.</summary>
		/// <param name="value">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayMode" /> being checked for its existence in a collection. </param>
		/// <returns>A Boolean value that indicates whether <paramref name="value" /> exists in the collection.</returns>
		// Token: 0x0600480E RID: 18446 RVA: 0x00017184 File Offset: 0x00015384
		public bool Contains(WebPartDisplayMode value)
		{
			return base.List.Contains(value);
		}

		/// <summary>Copies the collection to an array of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayMode" /> objects.</summary>
		/// <param name="array">An array of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayMode" /> objects to contain the copied collection. </param>
		/// <param name="index">An integer that indicates the starting point in the array at which to place the collection contents.  </param>
		// Token: 0x0600480F RID: 18447 RVA: 0x00017192 File Offset: 0x00015392
		public void CopyTo(WebPartDisplayMode[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		/// <summary>Returns the position of a particular member of the collection.</summary>
		/// <param name="value">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayMode" /> that is a member of the collection.  </param>
		/// <returns>An integer that indicates the position of a particular object in the collection.</returns>
		// Token: 0x06004810 RID: 18448 RVA: 0x000171A1 File Offset: 0x000153A1
		public int IndexOf(WebPartDisplayMode value)
		{
			return base.List.IndexOf(value);
		}

		/// <summary>Inserts a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayMode" /> object into the collection at the specified index position.</summary>
		/// <param name="index">An integer indicating the ordinal position in the collection at which a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayMode" /> should be inserted. </param>
		/// <param name="value">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayMode" /> to insert into the collection. </param>
		// Token: 0x06004811 RID: 18449 RVA: 0x000171AF File Offset: 0x000153AF
		public void Insert(int index, WebPartDisplayMode value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06004812 RID: 18450 RVA: 0x000ECA5F File Offset: 0x000EAC5F
		protected override void OnClear()
		{
			throw new InvalidOperationException(SR.GetString("WebPartDisplayModeCollection_CantRemove"));
		}

		// Token: 0x06004813 RID: 18451 RVA: 0x000ECA70 File Offset: 0x000EAC70
		protected override void OnInsert(int index, object value)
		{
			this.CheckReadOnly();
			WebPartDisplayMode webPartDisplayMode = (WebPartDisplayMode)value;
			foreach (object obj in base.List)
			{
				WebPartDisplayMode webPartDisplayMode2 = (WebPartDisplayMode)obj;
				if (webPartDisplayMode.Name == webPartDisplayMode2.Name)
				{
					throw new ArgumentException(SR.GetString("WebPartDisplayModeCollection_DuplicateName", new object[] { webPartDisplayMode.Name }));
				}
			}
			base.OnInsert(index, value);
		}

		// Token: 0x06004814 RID: 18452 RVA: 0x000ECA5F File Offset: 0x000EAC5F
		protected override void OnRemove(int index, object value)
		{
			throw new InvalidOperationException(SR.GetString("WebPartDisplayModeCollection_CantRemove"));
		}

		// Token: 0x06004815 RID: 18453 RVA: 0x000ECB0C File Offset: 0x000EAD0C
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			throw new InvalidOperationException(SR.GetString("WebPartDisplayModeCollection_CantSet"));
		}

		// Token: 0x06004816 RID: 18454 RVA: 0x000ECB20 File Offset: 0x000EAD20
		protected override void OnValidate(object value)
		{
			base.OnValidate(value);
			if (value == null)
			{
				throw new ArgumentNullException("value", SR.GetString("Collection_CantAddNull"));
			}
			if (!(value is WebPartDisplayMode))
			{
				throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[] { "WebPartDisplayMode" }), "value");
			}
		}

		// Token: 0x06004817 RID: 18455 RVA: 0x000ECB77 File Offset: 0x000EAD77
		internal void SetReadOnly(string exceptionMessage)
		{
			this._readOnlyExceptionMessage = exceptionMessage;
			this._readOnly = true;
		}

		// Token: 0x0400271B RID: 10011
		private bool _readOnly;

		// Token: 0x0400271C RID: 10012
		private string _readOnlyExceptionMessage;
	}
}
