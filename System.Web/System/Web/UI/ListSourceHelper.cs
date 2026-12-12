using System;
using System.Collections;
using System.ComponentModel;

namespace System.Web.UI
{
	/// <summary>Used by data source controls when implementing the members defined by the <see cref="T:System.ComponentModel.IListSource" /> interface. This class cannot be inherited.</summary>
	// Token: 0x020002BE RID: 702
	public static class ListSourceHelper
	{
		/// <summary>Indicates whether the specified data source control contains a collection of data source view objects.</summary>
		/// <param name="dataSource">An <see cref="T:System.Web.UI.IDataSource" /> that specifies the data source control to test for associated data source view objects.</param>
		/// <returns>
		///     <see langword="true" /> if the data source control contains a collection of data source view objects; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001FD5 RID: 8149 RVA: 0x00065438 File Offset: 0x00063638
		public static bool ContainsListCollection(IDataSource dataSource)
		{
			ICollection viewNames = dataSource.GetViewNames();
			return viewNames != null && viewNames.Count > 0;
		}

		/// <summary>Retrieves an <see cref="T:System.Collections.IList" /> collection of data source objects.</summary>
		/// <param name="dataSource">An <see cref="T:System.Web.UI.IDataSource" /> that contains one or more associated <see cref="T:System.Web.UI.DataSourceView" /> objects, which are retrieved by a call to <see cref="M:System.Web.UI.DataSourceControl.GetViewNames" />.</param>
		/// <returns>An <see cref="T:System.Collections.IList" /> of one <see cref="T:System.Web.UI.IDataSource" />, if the <see cref="T:System.Web.UI.IDataSource" /> has one or more associated <see cref="T:System.Web.UI.DataSourceView" /> objects; otherwise, returns <see langword="null" />. </returns>
		// Token: 0x06001FD6 RID: 8150 RVA: 0x0006545C File Offset: 0x0006365C
		public static IList GetList(IDataSource dataSource)
		{
			ICollection viewNames = dataSource.GetViewNames();
			if (viewNames != null && viewNames.Count > 0)
			{
				return new ListSourceHelper.ListSourceList(dataSource);
			}
			return null;
		}

		// Token: 0x0200096C RID: 2412
		internal sealed class ListSourceList : CollectionBase, ITypedList
		{
			// Token: 0x060069F1 RID: 27121 RVA: 0x00178797 File Offset: 0x00176997
			public ListSourceList(IDataSource dataSource)
			{
				this._dataSource = dataSource;
				((IList)this).Add(new ListSourceHelper.ListSourceRow(this._dataSource));
			}

			// Token: 0x060069F2 RID: 27122 RVA: 0x0002871A File Offset: 0x0002691A
			string ITypedList.GetListName(PropertyDescriptor[] listAccessors)
			{
				return string.Empty;
			}

			// Token: 0x060069F3 RID: 27123 RVA: 0x001787B8 File Offset: 0x001769B8
			PropertyDescriptorCollection ITypedList.GetItemProperties(PropertyDescriptor[] listAccessors)
			{
				if (this._dataSource != null)
				{
					ICollection viewNames = this._dataSource.GetViewNames();
					if (viewNames != null && viewNames.Count > 0)
					{
						string[] array = new string[viewNames.Count];
						viewNames.CopyTo(array, 0);
						PropertyDescriptor[] array2 = new PropertyDescriptor[viewNames.Count];
						for (int i = 0; i < array.Length; i++)
						{
							array2[i] = new ListSourceHelper.ListSourcePropertyDescriptor(array[i]);
						}
						return new PropertyDescriptorCollection(array2);
					}
				}
				return new PropertyDescriptorCollection(null);
			}

			// Token: 0x04003856 RID: 14422
			private IDataSource _dataSource;
		}

		// Token: 0x0200096D RID: 2413
		internal class ListSourceRow
		{
			// Token: 0x060069F4 RID: 27124 RVA: 0x0017882B File Offset: 0x00176A2B
			public ListSourceRow(IDataSource dataSource)
			{
				this._dataSource = dataSource;
			}

			// Token: 0x17001D33 RID: 7475
			// (get) Token: 0x060069F5 RID: 27125 RVA: 0x0017883A File Offset: 0x00176A3A
			public IDataSource DataSource
			{
				get
				{
					return this._dataSource;
				}
			}

			// Token: 0x04003857 RID: 14423
			private IDataSource _dataSource;
		}

		// Token: 0x0200096E RID: 2414
		internal class ListSourcePropertyDescriptor : PropertyDescriptor
		{
			// Token: 0x060069F6 RID: 27126 RVA: 0x00178842 File Offset: 0x00176A42
			public ListSourcePropertyDescriptor(string name)
				: base(name, null)
			{
				this._name = name;
			}

			// Token: 0x17001D34 RID: 7476
			// (get) Token: 0x060069F7 RID: 27127 RVA: 0x00178853 File Offset: 0x00176A53
			public override Type ComponentType
			{
				get
				{
					return typeof(ListSourceHelper.ListSourceRow);
				}
			}

			// Token: 0x17001D35 RID: 7477
			// (get) Token: 0x060069F8 RID: 27128 RVA: 0x000097B7 File Offset: 0x000079B7
			public override bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17001D36 RID: 7478
			// (get) Token: 0x060069F9 RID: 27129 RVA: 0x0017885F File Offset: 0x00176A5F
			public override Type PropertyType
			{
				get
				{
					return typeof(IEnumerable);
				}
			}

			// Token: 0x060069FA RID: 27130 RVA: 0x00007722 File Offset: 0x00005922
			public override bool CanResetValue(object value)
			{
				return false;
			}

			// Token: 0x060069FB RID: 27131 RVA: 0x0017886C File Offset: 0x00176A6C
			public override object GetValue(object source)
			{
				if (source is ListSourceHelper.ListSourceRow)
				{
					ListSourceHelper.ListSourceRow listSourceRow = (ListSourceHelper.ListSourceRow)source;
					IDataSource dataSource = listSourceRow.DataSource;
					return dataSource.GetView(this._name).ExecuteSelect(DataSourceSelectArguments.Empty);
				}
				return null;
			}

			// Token: 0x060069FC RID: 27132 RVA: 0x00010D64 File Offset: 0x0000EF64
			public override void ResetValue(object component)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060069FD RID: 27133 RVA: 0x00010D64 File Offset: 0x0000EF64
			public override void SetValue(object component, object value)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060069FE RID: 27134 RVA: 0x00007722 File Offset: 0x00005922
			public override bool ShouldSerializeValue(object component)
			{
				return false;
			}

			// Token: 0x04003858 RID: 14424
			private string _name;
		}
	}
}
