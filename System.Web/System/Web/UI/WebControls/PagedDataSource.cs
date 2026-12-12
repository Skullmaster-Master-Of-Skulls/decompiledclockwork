using System;
using System.Collections;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Encapsulates the paging-related properties of a data-bound control (such as <see cref="T:System.Web.UI.WebControls.DataGrid" />, <see cref="T:System.Web.UI.WebControls.GridView" />, <see cref="T:System.Web.UI.WebControls.DetailsView" />, and <see cref="T:System.Web.UI.WebControls.FormView" />) that allow it to perform paging. This class cannot be inherited.</summary>
	// Token: 0x02000493 RID: 1171
	public sealed class PagedDataSource : ICollection, IEnumerable, ITypedList
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.PagedDataSource" /> class.</summary>
		// Token: 0x06003A35 RID: 14901 RVA: 0x000BCF41 File Offset: 0x000BB141
		public PagedDataSource()
		{
			this.pageSize = 10;
			this.allowPaging = false;
			this.currentPageIndex = 0;
			this.allowCustomPaging = false;
			this.allowServerPaging = false;
			this.virtualCount = 0;
		}

		/// <summary>Gets or sets a value indicating whether custom paging is enabled in a data-bound control.</summary>
		/// <returns>
		///     <see langword="true" /> if custom paging is enabled; otherwise, <see langword="false" />.</returns>
		// Token: 0x170010EF RID: 4335
		// (get) Token: 0x06003A36 RID: 14902 RVA: 0x000BCF74 File Offset: 0x000BB174
		// (set) Token: 0x06003A37 RID: 14903 RVA: 0x000BCF7C File Offset: 0x000BB17C
		public bool AllowCustomPaging
		{
			get
			{
				return this.allowCustomPaging;
			}
			set
			{
				this.allowCustomPaging = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether paging is enabled in a data-bound control.</summary>
		/// <returns>
		///     <see langword="true" /> if paging is enabled; otherwise, <see langword="false" />.</returns>
		// Token: 0x170010F0 RID: 4336
		// (get) Token: 0x06003A38 RID: 14904 RVA: 0x000BCF85 File Offset: 0x000BB185
		// (set) Token: 0x06003A39 RID: 14905 RVA: 0x000BCF8D File Offset: 0x000BB18D
		public bool AllowPaging
		{
			get
			{
				return this.allowPaging;
			}
			set
			{
				this.allowPaging = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether server-side paging is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if server-side paging is enabled; otherwise, <see langword="false" />.</returns>
		// Token: 0x170010F1 RID: 4337
		// (get) Token: 0x06003A3A RID: 14906 RVA: 0x000BCF96 File Offset: 0x000BB196
		// (set) Token: 0x06003A3B RID: 14907 RVA: 0x000BCF9E File Offset: 0x000BB19E
		public bool AllowServerPaging
		{
			get
			{
				return this.allowServerPaging;
			}
			set
			{
				this.allowServerPaging = value;
			}
		}

		/// <summary>Gets the number of items to be used from the data source.</summary>
		/// <returns>The number of items to be used from the data source.</returns>
		// Token: 0x170010F2 RID: 4338
		// (get) Token: 0x06003A3C RID: 14908 RVA: 0x000BCFA7 File Offset: 0x000BB1A7
		public int Count
		{
			get
			{
				if (this.dataSource == null)
				{
					return 0;
				}
				if (!this.IsPagingEnabled)
				{
					return this.DataSourceCount;
				}
				if (this.IsCustomPagingEnabled || !this.IsLastPage)
				{
					return this.pageSize;
				}
				return this.DataSourceCount - this.FirstIndexInPage;
			}
		}

		/// <summary>Gets or sets the index of the current page.</summary>
		/// <returns>The index of the current page.</returns>
		// Token: 0x170010F3 RID: 4339
		// (get) Token: 0x06003A3D RID: 14909 RVA: 0x000BCFE6 File Offset: 0x000BB1E6
		// (set) Token: 0x06003A3E RID: 14910 RVA: 0x000BCFEE File Offset: 0x000BB1EE
		public int CurrentPageIndex
		{
			get
			{
				return this.currentPageIndex;
			}
			set
			{
				this.currentPageIndex = value;
			}
		}

		/// <summary>Gets or sets the data source.</summary>
		/// <returns>A <see cref="T:System.Collections.IEnumerable" /> implemented object that represents the data source.</returns>
		// Token: 0x170010F4 RID: 4340
		// (get) Token: 0x06003A3F RID: 14911 RVA: 0x000BCFF7 File Offset: 0x000BB1F7
		// (set) Token: 0x06003A40 RID: 14912 RVA: 0x000BCFFF File Offset: 0x000BB1FF
		public IEnumerable DataSource
		{
			get
			{
				return this.dataSource;
			}
			set
			{
				this.dataSource = value;
			}
		}

		/// <summary>Gets the number of items in the data source.</summary>
		/// <returns>The number of items in the data source.</returns>
		/// <exception cref="T:System.Web.HttpException">The data source is not an <see cref="T:System.Collections.ICollection" /> implemented object.</exception>
		// Token: 0x170010F5 RID: 4341
		// (get) Token: 0x06003A41 RID: 14913 RVA: 0x000BD008 File Offset: 0x000BB208
		public int DataSourceCount
		{
			get
			{
				if (this.dataSource == null)
				{
					return 0;
				}
				if (this.IsCustomPagingEnabled || this.IsServerPagingEnabled)
				{
					return this.virtualCount;
				}
				if (this.dataSource is ICollection)
				{
					return ((ICollection)this.dataSource).Count;
				}
				throw new HttpException(SR.GetString("PagedDataSource_Cannot_Get_Count"));
			}
		}

		/// <summary>Gets the index of the first record displayed on the page.</summary>
		/// <returns>The index of the first record displayed on the page.</returns>
		// Token: 0x170010F6 RID: 4342
		// (get) Token: 0x06003A42 RID: 14914 RVA: 0x000BD063 File Offset: 0x000BB263
		public int FirstIndexInPage
		{
			get
			{
				if (this.dataSource == null || !this.IsPagingEnabled)
				{
					return 0;
				}
				if (this.IsCustomPagingEnabled || this.IsServerPagingEnabled)
				{
					return 0;
				}
				return this.currentPageIndex * this.pageSize;
			}
		}

		/// <summary>Gets a value indicating whether custom paging is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if custom paging is enabled; otherwise, <see langword="false" />.</returns>
		// Token: 0x170010F7 RID: 4343
		// (get) Token: 0x06003A43 RID: 14915 RVA: 0x000BD096 File Offset: 0x000BB296
		public bool IsCustomPagingEnabled
		{
			get
			{
				return this.IsPagingEnabled && this.allowCustomPaging;
			}
		}

		/// <summary>Gets a value indicating whether the current page is the first page.</summary>
		/// <returns>
		///     <see langword="true" /> if the current page is the first page; otherwise, <see langword="false" />.</returns>
		// Token: 0x170010F8 RID: 4344
		// (get) Token: 0x06003A44 RID: 14916 RVA: 0x000BD0A8 File Offset: 0x000BB2A8
		public bool IsFirstPage
		{
			get
			{
				return !this.IsPagingEnabled || this.CurrentPageIndex == 0;
			}
		}

		/// <summary>Gets a value indicating whether the current page is the last page.</summary>
		/// <returns>
		///     <see langword="true" /> if the current page is the last page; otherwise, <see langword="false" />.</returns>
		// Token: 0x170010F9 RID: 4345
		// (get) Token: 0x06003A45 RID: 14917 RVA: 0x000BD0BD File Offset: 0x000BB2BD
		public bool IsLastPage
		{
			get
			{
				return !this.IsPagingEnabled || this.CurrentPageIndex == this.PageCount - 1;
			}
		}

		/// <summary>Gets a value indicating whether paging is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if paging is enabled; otherwise, <see langword="false" />.</returns>
		// Token: 0x170010FA RID: 4346
		// (get) Token: 0x06003A46 RID: 14918 RVA: 0x000BD0D9 File Offset: 0x000BB2D9
		public bool IsPagingEnabled
		{
			get
			{
				return this.allowPaging && this.pageSize != 0;
			}
		}

		/// <summary>Gets a value indicating whether the data source is read-only.</summary>
		/// <returns>
		///     <see langword="false" /> for all cases.</returns>
		// Token: 0x170010FB RID: 4347
		// (get) Token: 0x06003A47 RID: 14919 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether server-side paging support is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if paging is enabled and server-side paging is indicated using the <see cref="P:System.Web.UI.WebControls.PagedDataSource.AllowServerPaging" /> property; otherwise, <see langword="false" />.</returns>
		// Token: 0x170010FC RID: 4348
		// (get) Token: 0x06003A48 RID: 14920 RVA: 0x000BD0EE File Offset: 0x000BB2EE
		public bool IsServerPagingEnabled
		{
			get
			{
				return this.IsPagingEnabled && this.allowServerPaging;
			}
		}

		/// <summary>Gets a value indicating whether access to the data source is synchronized (thread-safe).</summary>
		/// <returns>
		///     <see langword="false" /> for all cases.</returns>
		// Token: 0x170010FD RID: 4349
		// (get) Token: 0x06003A49 RID: 14921 RVA: 0x00007722 File Offset: 0x00005922
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets the total number of pages necessary to display all items in the data source.</summary>
		/// <returns>The number of pages necessary to display all items in the data source.</returns>
		// Token: 0x170010FE RID: 4350
		// (get) Token: 0x06003A4A RID: 14922 RVA: 0x000BD100 File Offset: 0x000BB300
		public int PageCount
		{
			get
			{
				if (this.dataSource == null)
				{
					return 0;
				}
				int dataSourceCount = this.DataSourceCount;
				if (!this.IsPagingEnabled || dataSourceCount <= 0)
				{
					return 1;
				}
				int num = dataSourceCount + this.pageSize - 1;
				if (num < 0)
				{
					return 1;
				}
				return num / this.pageSize;
			}
		}

		/// <summary>Gets or sets the number of items to display on a single page.</summary>
		/// <returns>The number of items to display on a single page.</returns>
		// Token: 0x170010FF RID: 4351
		// (get) Token: 0x06003A4B RID: 14923 RVA: 0x000BD145 File Offset: 0x000BB345
		// (set) Token: 0x06003A4C RID: 14924 RVA: 0x000BD14D File Offset: 0x000BB34D
		public int PageSize
		{
			get
			{
				return this.pageSize;
			}
			set
			{
				this.pageSize = value;
			}
		}

		/// <summary>Gets the object that can be used to synchronize access to the collection.</summary>
		/// <returns>An object that can be used to synchronize access to the collection.</returns>
		// Token: 0x17001100 RID: 4352
		// (get) Token: 0x06003A4D RID: 14925 RVA: 0x00004335 File Offset: 0x00002535
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		/// <summary>Gets or sets the virtual number of items in the data source when custom paging is used.</summary>
		/// <returns>The virtual number of items in the data source when custom paging is used.</returns>
		// Token: 0x17001101 RID: 4353
		// (get) Token: 0x06003A4E RID: 14926 RVA: 0x000BD156 File Offset: 0x000BB356
		// (set) Token: 0x06003A4F RID: 14927 RVA: 0x000BD15E File Offset: 0x000BB35E
		public int VirtualCount
		{
			get
			{
				return this.virtualCount;
			}
			set
			{
				this.virtualCount = value;
			}
		}

		/// <summary>Copies all the items from the data source to the specified <see cref="T:System.Array" />, starting at the specified index in the <see cref="T:System.Array" />.</summary>
		/// <param name="array">A zero-based <see cref="T:System.Array" /> that receives the copied items from the data source. </param>
		/// <param name="index">The first position in the specified <see cref="T:System.Array" /> to receive the copied contents. </param>
		// Token: 0x06003A50 RID: 14928 RVA: 0x000BD168 File Offset: 0x000BB368
		public void CopyTo(Array array, int index)
		{
			foreach (object obj in this)
			{
				array.SetValue(obj, index++);
			}
		}

		/// <summary>Returns a <see cref="T:System.Collections.IEnumerator" /> implemented object that contains all items in the data source.</summary>
		/// <returns>A <see cref="T:System.Collections.IEnumerator" /> implemented object that contains all items in the data source.</returns>
		// Token: 0x06003A51 RID: 14929 RVA: 0x000BD198 File Offset: 0x000BB398
		public IEnumerator GetEnumerator()
		{
			int firstIndexInPage = this.FirstIndexInPage;
			int num = -1;
			if (this.dataSource is ICollection)
			{
				num = this.Count;
			}
			if (this.dataSource is IList)
			{
				return new PagedDataSource.EnumeratorOnIList((IList)this.dataSource, firstIndexInPage, num);
			}
			if (this.dataSource is Array)
			{
				return new PagedDataSource.EnumeratorOnArray((object[])this.dataSource, firstIndexInPage, num);
			}
			if (this.dataSource is ICollection)
			{
				return new PagedDataSource.EnumeratorOnICollection((ICollection)this.dataSource, firstIndexInPage, num);
			}
			if (this.allowCustomPaging || this.allowServerPaging)
			{
				return new PagedDataSource.EnumeratorOnIEnumerator(this.dataSource.GetEnumerator(), this.Count);
			}
			return this.dataSource.GetEnumerator();
		}

		/// <summary>Returns the <see cref="T:System.ComponentModel.PropertyDescriptorCollection" /> that represents the properties on each item used to bind data.</summary>
		/// <param name="listAccessors">An array of <see cref="T:System.ComponentModel.PropertyDescriptor" /> objects that contains the list name returned. This can be <see langword="null" />.</param>
		/// <returns>The <see cref="T:System.ComponentModel.PropertyDescriptorCollection" /> that represents the properties on each item used to bind data.</returns>
		// Token: 0x06003A52 RID: 14930 RVA: 0x000BD254 File Offset: 0x000BB454
		public PropertyDescriptorCollection GetItemProperties(PropertyDescriptor[] listAccessors)
		{
			if (this.dataSource == null)
			{
				return null;
			}
			if (this.dataSource is ITypedList)
			{
				return ((ITypedList)this.dataSource).GetItemProperties(listAccessors);
			}
			return null;
		}

		/// <summary>Returns the name of the list. This method does not apply to this class.</summary>
		/// <param name="listAccessors">An array of <see cref="T:System.ComponentModel.PropertyDescriptor" /> objects that contains the list name returned. This can be <see langword="null" />. </param>
		/// <returns>
		///     <see cref="F:System.String.Empty" /> for all cases.</returns>
		// Token: 0x06003A53 RID: 14931 RVA: 0x0002871A File Offset: 0x0002691A
		public string GetListName(PropertyDescriptor[] listAccessors)
		{
			return string.Empty;
		}

		// Token: 0x040022E7 RID: 8935
		private IEnumerable dataSource;

		// Token: 0x040022E8 RID: 8936
		private int currentPageIndex;

		// Token: 0x040022E9 RID: 8937
		private int pageSize;

		// Token: 0x040022EA RID: 8938
		private bool allowPaging;

		// Token: 0x040022EB RID: 8939
		private bool allowCustomPaging;

		// Token: 0x040022EC RID: 8940
		private bool allowServerPaging;

		// Token: 0x040022ED RID: 8941
		private int virtualCount;

		// Token: 0x020009B9 RID: 2489
		private sealed class EnumeratorOnIEnumerator : IEnumerator
		{
			// Token: 0x06006BF3 RID: 27635 RVA: 0x00181F8C File Offset: 0x0018018C
			public EnumeratorOnIEnumerator(IEnumerator realEnum, int count)
			{
				this.realEnum = realEnum;
				this.index = -1;
				this.indexBounds = count;
			}

			// Token: 0x17001DBF RID: 7615
			// (get) Token: 0x06006BF4 RID: 27636 RVA: 0x00181FA9 File Offset: 0x001801A9
			public object Current
			{
				get
				{
					return this.realEnum.Current;
				}
			}

			// Token: 0x06006BF5 RID: 27637 RVA: 0x00181FB8 File Offset: 0x001801B8
			public bool MoveNext()
			{
				bool flag = this.realEnum.MoveNext();
				this.index++;
				return flag && this.index < this.indexBounds;
			}

			// Token: 0x06006BF6 RID: 27638 RVA: 0x00181FF2 File Offset: 0x001801F2
			public void Reset()
			{
				this.realEnum.Reset();
				this.index = -1;
			}

			// Token: 0x04003976 RID: 14710
			private IEnumerator realEnum;

			// Token: 0x04003977 RID: 14711
			private int index;

			// Token: 0x04003978 RID: 14712
			private int indexBounds;
		}

		// Token: 0x020009BA RID: 2490
		private sealed class EnumeratorOnICollection : IEnumerator
		{
			// Token: 0x06006BF7 RID: 27639 RVA: 0x00182006 File Offset: 0x00180206
			public EnumeratorOnICollection(ICollection collection, int startIndex, int count)
			{
				this.collection = collection;
				this.startIndex = startIndex;
				this.index = -1;
				this.indexBounds = startIndex + count;
				if (this.indexBounds > collection.Count)
				{
					this.indexBounds = collection.Count;
				}
			}

			// Token: 0x17001DC0 RID: 7616
			// (get) Token: 0x06006BF8 RID: 27640 RVA: 0x00182046 File Offset: 0x00180246
			public object Current
			{
				get
				{
					return this.collectionEnum.Current;
				}
			}

			// Token: 0x06006BF9 RID: 27641 RVA: 0x00182054 File Offset: 0x00180254
			public bool MoveNext()
			{
				if (this.collectionEnum == null)
				{
					this.collectionEnum = this.collection.GetEnumerator();
					for (int i = 0; i < this.startIndex; i++)
					{
						this.collectionEnum.MoveNext();
					}
				}
				this.collectionEnum.MoveNext();
				this.index++;
				return this.startIndex + this.index < this.indexBounds;
			}

			// Token: 0x06006BFA RID: 27642 RVA: 0x001820C6 File Offset: 0x001802C6
			public void Reset()
			{
				this.collectionEnum = null;
				this.index = -1;
			}

			// Token: 0x04003979 RID: 14713
			private ICollection collection;

			// Token: 0x0400397A RID: 14714
			private IEnumerator collectionEnum;

			// Token: 0x0400397B RID: 14715
			private int startIndex;

			// Token: 0x0400397C RID: 14716
			private int index;

			// Token: 0x0400397D RID: 14717
			private int indexBounds;
		}

		// Token: 0x020009BB RID: 2491
		private sealed class EnumeratorOnIList : IEnumerator
		{
			// Token: 0x06006BFB RID: 27643 RVA: 0x001820D6 File Offset: 0x001802D6
			public EnumeratorOnIList(IList collection, int startIndex, int count)
			{
				this.collection = collection;
				this.startIndex = startIndex;
				this.index = -1;
				this.indexBounds = startIndex + count;
				if (this.indexBounds > collection.Count)
				{
					this.indexBounds = collection.Count;
				}
			}

			// Token: 0x17001DC1 RID: 7617
			// (get) Token: 0x06006BFC RID: 27644 RVA: 0x00182116 File Offset: 0x00180316
			public object Current
			{
				get
				{
					if (this.index < 0)
					{
						throw new InvalidOperationException(SR.GetString("Enumerator_MoveNext_Not_Called"));
					}
					return this.collection[this.startIndex + this.index];
				}
			}

			// Token: 0x06006BFD RID: 27645 RVA: 0x00182149 File Offset: 0x00180349
			public bool MoveNext()
			{
				this.index++;
				return this.startIndex + this.index < this.indexBounds;
			}

			// Token: 0x06006BFE RID: 27646 RVA: 0x0018216E File Offset: 0x0018036E
			public void Reset()
			{
				this.index = -1;
			}

			// Token: 0x0400397E RID: 14718
			private IList collection;

			// Token: 0x0400397F RID: 14719
			private int startIndex;

			// Token: 0x04003980 RID: 14720
			private int index;

			// Token: 0x04003981 RID: 14721
			private int indexBounds;
		}

		// Token: 0x020009BC RID: 2492
		private sealed class EnumeratorOnArray : IEnumerator
		{
			// Token: 0x06006BFF RID: 27647 RVA: 0x00182177 File Offset: 0x00180377
			public EnumeratorOnArray(object[] array, int startIndex, int count)
			{
				this.array = array;
				this.startIndex = startIndex;
				this.index = -1;
				this.indexBounds = startIndex + count;
				if (this.indexBounds > array.Length)
				{
					this.indexBounds = array.Length;
				}
			}

			// Token: 0x17001DC2 RID: 7618
			// (get) Token: 0x06006C00 RID: 27648 RVA: 0x001821B1 File Offset: 0x001803B1
			public object Current
			{
				get
				{
					if (this.index < 0)
					{
						throw new InvalidOperationException(SR.GetString("Enumerator_MoveNext_Not_Called"));
					}
					return this.array[this.startIndex + this.index];
				}
			}

			// Token: 0x06006C01 RID: 27649 RVA: 0x001821E0 File Offset: 0x001803E0
			public bool MoveNext()
			{
				this.index++;
				return this.startIndex + this.index < this.indexBounds;
			}

			// Token: 0x06006C02 RID: 27650 RVA: 0x00182205 File Offset: 0x00180405
			public void Reset()
			{
				this.index = -1;
			}

			// Token: 0x04003982 RID: 14722
			private object[] array;

			// Token: 0x04003983 RID: 14723
			private int startIndex;

			// Token: 0x04003984 RID: 14724
			private int index;

			// Token: 0x04003985 RID: 14725
			private int indexBounds;
		}
	}
}
