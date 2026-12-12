using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;

namespace Telerik.Web.UI.PivotGrid.Core.Fields
{
	/// <summary>
	/// An <see cref="T:Telerik.Web.UI.PivotGrid.Core.Fields.IFieldDescriptionProvider" /> for a generic ItemsSource.
	/// </summary>
	// Token: 0x02000CBA RID: 3258
	public class LocalDataSourceFieldDescriptionsProvider : LocalFieldDescriptionsProviderBase
	{
		/// <inheritdoc />
		// Token: 0x1400012D RID: 301
		// (add) Token: 0x060079E2 RID: 31202 RVA: 0x001BF8CC File Offset: 0x001BDACC
		// (remove) Token: 0x060079E3 RID: 31203 RVA: 0x001BF904 File Offset: 0x001BDB04
		public event EventHandler<ContainerNodeEventArgs> AddingContainerNode;

		// Token: 0x060079E4 RID: 31204 RVA: 0x001BF93C File Offset: 0x001BDB3C
		public override void GetDescriptionsDataAsync(object state)
		{
			if (state == null)
			{
				throw new ArgumentNullException("state");
			}
			LocalDataSourceProvider localDataSourceProvider = state as LocalDataSourceProvider;
			LocalDataSourceProvider localDataSourceProvider2 = base.CurrentState as LocalDataSourceProvider;
			if (base.CurrentState != state || localDataSourceProvider2.ItemsSource != localDataSourceProvider.ItemsSource)
			{
				base.CurrentState = state;
				base.GetDescriptionsDataAsync(state);
			}
		}

		/// <inheritdoc />
		// Token: 0x060079E5 RID: 31205 RVA: 0x001BF994 File Offset: 0x001BDB94
		protected override IFieldInfoData GenerateDescriptionsData()
		{
			LocalDataSourceProvider localDataSourceProvider = base.CurrentState as LocalDataSourceProvider;
			object obj = ((localDataSourceProvider != null) ? localDataSourceProvider.ItemsSource : base.CurrentState);
			IFieldInfoExtractor concreteExtractor = LocalDataSourceFieldDescriptionsProvider.GetConcreteExtractor(obj);
			List<IPivotFieldInfo> list = this.GetDescriptions(concreteExtractor).ToList<IPivotFieldInfo>();
			ContainerNode containerNode = ContainerNode.CreateRootNode();
			ContainerNode fieldDescriptionHierarchy = this.GetFieldDescriptionHierarchy(list);
			if (this.AddingContainerNode != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					IPivotFieldInfo pivotFieldInfo = list[i];
					ContainerNode containerNode2 = fieldDescriptionHierarchy.Children[i];
					ContainerNodeEventArgs e = new ContainerNodeEventArgs(containerNode2, pivotFieldInfo);
					this.AddingContainerNode(this, e);
					if (!e.Cancel && e.ContainerNode != null)
					{
						containerNode.Children.Add(e.ContainerNode);
					}
				}
			}
			else
			{
				containerNode = fieldDescriptionHierarchy;
			}
			if (localDataSourceProvider != null && localDataSourceProvider.CalculatedFields.Count > 0)
			{
				ContainerNode containerNode3 = new ContainerNode(PivotLocalizationManager.CalculatedFields, ContainerNodeRole.Folder);
				containerNode.Children.Add(containerNode3);
				for (int j = 0; j < localDataSourceProvider.CalculatedFields.Count; j++)
				{
					CalculatedField calculatedField = localDataSourceProvider.CalculatedFields[j];
					CalculatedPivotFieldInfo calculatedPivotFieldInfo = new CalculatedPivotFieldInfo(calculatedField);
					FieldInfoNode fieldInfoNode = new FieldInfoNode(calculatedPivotFieldInfo);
					containerNode3.Children.Add(fieldInfoNode);
				}
			}
			return new FieldInfoData(containerNode);
		}

		/// <summary>
		/// Gets the <see cref="T:Telerik.Web.UI.PivotGrid.Core.Fields.IPivotFieldInfo" /> for the itemsSource.
		/// </summary>
		/// <returns>The <see cref="T:System.Collections.Generic.IEnumerable`1" /> with all <see cref="T:Telerik.Web.UI.PivotGrid.Core.Fields.IPivotFieldInfo" />s for this provider.</returns>
		// Token: 0x060079E6 RID: 31206 RVA: 0x001BFADE File Offset: 0x001BDCDE
		protected virtual IEnumerable<IPivotFieldInfo> GetDescriptions(IFieldInfoExtractor getter)
		{
			return getter.GetDescriptions();
		}

		// Token: 0x060079E7 RID: 31207 RVA: 0x001BFAE8 File Offset: 0x001BDCE8
		private static IFieldInfoExtractor GetConcreteExtractor(object itemsSource)
		{
			DataSet dataSet = itemsSource as DataSet;
			if (dataSet != null)
			{
				DataTable dataTable = dataSet.Tables[0];
				return new DataTableFieldDescriptionsExtractor(dataTable);
			}
			DataTable dataTable2 = itemsSource as DataTable;
			if (dataTable2 != null)
			{
				return new DataTableFieldDescriptionsExtractor(dataTable2);
			}
			IListSource listSource = itemsSource as IListSource;
			if (listSource != null)
			{
				return new EnumerableFieldDescriptionsExtractor(listSource.GetList());
			}
			IEnumerable enumerable = itemsSource as IEnumerable;
			if (enumerable != null)
			{
				return new EnumerableFieldDescriptionsExtractor(enumerable);
			}
			return new EnumerableFieldDescriptionsExtractor(new List<object>());
		}
	}
}
