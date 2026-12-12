using System;
using System.Collections;

namespace System.ComponentModel.Design.Data
{
	/// <summary>Provides a type-safe collection of <see cref="T:System.ComponentModel.Design.Data.DataSourceDescriptor" /> objects.</summary>
	// Token: 0x020001F7 RID: 503
	public class DataSourceDescriptorCollection : CollectionBase
	{
		/// <summary>Adds a <see cref="T:System.ComponentModel.Design.Data.DataSourceDescriptor" /> to the collection.</summary>
		/// <param name="value">A <see cref="T:System.ComponentModel.Design.Data.DataSourceDescriptor" /> to add to the collection.</param>
		/// <returns>The index of the <see cref="T:System.ComponentModel.Design.Data.DataSourceDescriptor" /> that was added to the collection.</returns>
		// Token: 0x0600130A RID: 4874 RVA: 0x0005799D File Offset: 0x00055B9D
		public int Add(DataSourceDescriptor value)
		{
			return base.List.Add(value);
		}

		/// <summary>Returns the index of a <see cref="T:System.ComponentModel.Design.Data.DataSourceDescriptor" /> in the <see cref="T:System.ComponentModel.Design.Data.DataSourceDescriptorCollection" />.</summary>
		/// <param name="value">The <see cref="T:System.ComponentModel.Design.Data.DataSourceDescriptor" /> to locate.</param>
		/// <returns>The index of the <see cref="T:System.ComponentModel.Design.Data.DataSourceDescriptor" /> of <paramref name="value" /> in the <see cref="T:System.ComponentModel.Design.Data.DataSourceDescriptorCollection" />, if found; otherwise, -1.</returns>
		// Token: 0x0600130B RID: 4875 RVA: 0x00057A2B File Offset: 0x00055C2B
		public int IndexOf(DataSourceDescriptor value)
		{
			return base.List.IndexOf(value);
		}

		/// <summary>Inserts a <see cref="T:System.ComponentModel.Design.Data.DataSourceDescriptor" /> into the <see cref="T:System.ComponentModel.Design.Data.DataSourceDescriptorCollection" /> at the specified index.</summary>
		/// <param name="index">The zero-based index where <paramref name="value" /> should be inserted.</param>
		/// <param name="value">The <see cref="T:System.ComponentModel.Design.Data.DataSourceDescriptor" /> to insert.</param>
		// Token: 0x0600130C RID: 4876 RVA: 0x00057A1C File Offset: 0x00055C1C
		public void Insert(int index, DataSourceDescriptor value)
		{
			base.List.Insert(index, value);
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.ComponentModel.Design.Data.DataSourceDescriptorCollection" /> contains the specified <see cref="T:System.ComponentModel.Design.Data.DataSourceDescriptor" />.</summary>
		/// <param name="value">The <see cref="T:System.ComponentModel.Design.Data.DataSourceDescriptor" /> to locate.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.ComponentModel.Design.Data.DataSourceDescriptor" /> is contained in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600130D RID: 4877 RVA: 0x00057A39 File Offset: 0x00055C39
		public bool Contains(DataSourceDescriptor value)
		{
			return base.List.Contains(value);
		}

		/// <summary>Copies the <see cref="T:System.ComponentModel.Design.Data.DataSourceDescriptorCollection" /> values to a one-dimensional <see cref="T:System.Array" /> at the specified index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the values copied from the <see cref="T:System.ComponentModel.Design.Data.DataSourceDescriptorCollection" />.</param>
		/// <param name="index">The index in the <paramref name="array" /> where copying begins.</param>
		// Token: 0x0600130E RID: 4878 RVA: 0x00057A55 File Offset: 0x00055C55
		public void CopyTo(DataSourceDescriptor[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		/// <summary>Removes a specific <see cref="T:System.ComponentModel.Design.Data.DataSourceDescriptor" /> from the <see cref="T:System.ComponentModel.Design.Data.DataSourceDescriptorCollection" />.</summary>
		/// <param name="value">The <see cref="T:System.ComponentModel.Design.Data.DataSourceDescriptor" /> to remove from the <see cref="T:System.ComponentModel.Design.Data.DataSourceDescriptorCollection" />.</param>
		// Token: 0x0600130F RID: 4879 RVA: 0x00057A47 File Offset: 0x00055C47
		public void Remove(DataSourceDescriptor value)
		{
			base.List.Remove(value);
		}

		/// <summary>Gets or sets the <see cref="T:System.ComponentModel.Design.Data.DataSourceDescriptor" /> specified.</summary>
		/// <param name="index">The <see cref="T:System.ComponentModel.Design.Data.DataSourceDescriptor" /> specified.</param>
		/// <returns>The specified <see cref="T:System.ComponentModel.Design.Data.DataSourceDescriptor" />.</returns>
		// Token: 0x1700042C RID: 1068
		public DataSourceDescriptor this[int index]
		{
			get
			{
				return (DataSourceDescriptor)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}
	}
}
