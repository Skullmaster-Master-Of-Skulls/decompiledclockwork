using System;
using System.Collections;

namespace System.ComponentModel.Design.Data
{
	/// <summary>Provides a type-safe collection of <see cref="T:System.ComponentModel.Design.Data.DataSourceGroup" /> objects.</summary>
	// Token: 0x020001F9 RID: 505
	public class DataSourceGroupCollection : CollectionBase
	{
		/// <summary>Adds a <see cref="T:System.ComponentModel.Design.Data.DataSourceGroup" /> to the collection.</summary>
		/// <param name="value">A <see cref="T:System.ComponentModel.Design.Data.DataSourceGroup" /> to add to the collection.</param>
		/// <returns>The index of the <see cref="T:System.ComponentModel.Design.Data.DataSourceGroup" /> that was added to the collection.</returns>
		// Token: 0x06001318 RID: 4888 RVA: 0x0005799D File Offset: 0x00055B9D
		public int Add(DataSourceGroup value)
		{
			return base.List.Add(value);
		}

		/// <summary>Returns the index of a <see cref="T:System.ComponentModel.Design.Data.DataSourceGroup" /> in the <see cref="T:System.ComponentModel.Design.Data.DataSourceGroupCollection" />.</summary>
		/// <param name="value">The <see cref="T:System.ComponentModel.Design.Data.DataSourceGroup" /> to locate.</param>
		/// <returns>The index of the <see cref="T:System.ComponentModel.Design.Data.DataSourceGroup" /> of <paramref name="value" /> in the <see cref="T:System.ComponentModel.Design.Data.DataSourceGroupCollection" />, if found; otherwise, -1.</returns>
		// Token: 0x06001319 RID: 4889 RVA: 0x00057A2B File Offset: 0x00055C2B
		public int IndexOf(DataSourceGroup value)
		{
			return base.List.IndexOf(value);
		}

		/// <summary>Inserts a <see cref="T:System.ComponentModel.Design.Data.DataSourceGroup" /> into the <see cref="T:System.ComponentModel.Design.Data.DataSourceGroupCollection" /> at the specified index.</summary>
		/// <param name="index">The zero-based index where <paramref name="value" /> should be inserted.</param>
		/// <param name="value">The <see cref="T:System.ComponentModel.Design.Data.DataSourceGroup" /> to insert.</param>
		// Token: 0x0600131A RID: 4890 RVA: 0x00057A1C File Offset: 0x00055C1C
		public void Insert(int index, DataSourceGroup value)
		{
			base.List.Insert(index, value);
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.ComponentModel.Design.Data.DataSourceGroupCollection" /> contains the specified <see cref="T:System.ComponentModel.Design.Data.DataSourceGroup" />.</summary>
		/// <param name="value">The <see cref="T:System.ComponentModel.Design.Data.DataSourceGroup" /> to locate.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.ComponentModel.Design.Data.DataSourceGroup" /> is contained in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600131B RID: 4891 RVA: 0x00057A39 File Offset: 0x00055C39
		public bool Contains(DataSourceGroup value)
		{
			return base.List.Contains(value);
		}

		/// <summary>Copies the <see cref="T:System.ComponentModel.Design.Data.DataSourceGroupCollection" /> values to a one-dimensional <see cref="T:System.Array" /> at the specified index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the values copied from the <see cref="T:System.ComponentModel.Design.Data.DataSourceGroupCollection" />.</param>
		/// <param name="index">The index in the <paramref name="array" /> where copying begins.</param>
		// Token: 0x0600131C RID: 4892 RVA: 0x00057A55 File Offset: 0x00055C55
		public void CopyTo(DataSourceGroup[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		/// <summary>Removes a specific <see cref="T:System.ComponentModel.Design.Data.DataSourceGroup" /> from the <see cref="T:System.ComponentModel.Design.Data.DataSourceGroupCollection" />.</summary>
		/// <param name="value">The <see cref="T:System.ComponentModel.Design.Data.DataSourceGroup" /> to remove from the <see cref="T:System.ComponentModel.Design.Data.DataSourceGroupCollection" />.</param>
		// Token: 0x0600131D RID: 4893 RVA: 0x00057A47 File Offset: 0x00055C47
		public void Remove(DataSourceGroup value)
		{
			base.List.Remove(value);
		}

		/// <summary>Gets or sets the <see cref="T:System.ComponentModel.Design.Data.DataSourceGroup" /> specified.</summary>
		/// <param name="index">The <see cref="T:System.ComponentModel.Design.Data.DataSourceGroup" /> specified.</param>
		/// <returns>The specified <see cref="T:System.ComponentModel.Design.Data.DataSourceGroup" />.</returns>
		// Token: 0x17000431 RID: 1073
		public DataSourceGroup this[int index]
		{
			get
			{
				return (DataSourceGroup)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}
	}
}
