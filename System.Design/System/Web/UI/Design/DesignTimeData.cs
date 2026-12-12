using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Design;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;

namespace System.Web.UI.Design
{
	/// <summary>Provides helper methods that can be used by control designers to generate sample data for data-bound properties at design time. This class cannot be inherited.</summary>
	// Token: 0x02000037 RID: 55
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public sealed class DesignTimeData
	{
		// Token: 0x060001EA RID: 490 RVA: 0x0000362F File Offset: 0x0000182F
		private DesignTimeData()
		{
		}

		/// <summary>Creates a <see cref="T:System.Data.DataTable" /> object that contains three columns with names that indicate that the columns contain sample data.</summary>
		/// <returns>A new <see cref="T:System.Data.DataTable" /> with three columns. These columns can contain data of type string.</returns>
		// Token: 0x060001EB RID: 491 RVA: 0x0000D120 File Offset: 0x0000B320
		public static DataTable CreateDummyDataTable()
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			DataColumnCollection columns = dataTable.Columns;
			columns.Add(SR.GetString("Sample_Column", new object[] { 0 }), typeof(string));
			columns.Add(SR.GetString("Sample_Column", new object[] { 1 }), typeof(string));
			columns.Add(SR.GetString("Sample_Column", new object[] { 2 }), typeof(string));
			return dataTable;
		}

		/// <summary>Creates a <see cref="T:System.Data.DataTable" /> object that contains three columns with names indicating that the columns are connected to a data source.</summary>
		/// <returns>A new <see cref="T:System.Data.DataTable" /> object with three columns and no data.</returns>
		// Token: 0x060001EC RID: 492 RVA: 0x0000D1C4 File Offset: 0x0000B3C4
		public static DataTable CreateDummyDataBoundDataTable()
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			DataColumnCollection columns = dataTable.Columns;
			columns.Add(SR.GetString("Sample_Databound_Column", new object[] { 0 }), typeof(string));
			columns.Add(SR.GetString("Sample_Databound_Column", new object[] { 1 }), typeof(int));
			columns.Add(SR.GetString("Sample_Databound_Column", new object[] { 2 }), typeof(string));
			return dataTable;
		}

		/// <summary>Creates a sample <see cref="T:System.Data.DataTable" /> object with the same schema as the provided data.</summary>
		/// <param name="referenceData">A data source with the desired schema to use as the format for the sample <see cref="T:System.Data.DataTable" /> object.</param>
		/// <returns>A <see cref="T:System.Data.DataTable" /> object that contains columns with the same names and data types as the provided <paramref name="referenceData" />.</returns>
		// Token: 0x060001ED RID: 493 RVA: 0x0000D268 File Offset: 0x0000B468
		public static DataTable CreateSampleDataTable(IEnumerable referenceData)
		{
			return DesignTimeData.CreateSampleDataTableInternal(referenceData, false);
		}

		/// <summary>Creates a <see cref="T:System.Data.DataTable" /> object with the same schema as the provided data and optionally containing column names indicating that the data is bound data.</summary>
		/// <param name="referenceData">An <see cref="T:System.Collections.IEnumerable" /> object containing data.</param>
		/// <param name="useDataBoundData">If <see langword="true" />, the column names indicate that they contain bound data.</param>
		/// <returns>A <see cref="T:System.Data.DataTable" /> object.</returns>
		// Token: 0x060001EE RID: 494 RVA: 0x0000D271 File Offset: 0x0000B471
		public static DataTable CreateSampleDataTable(IEnumerable referenceData, bool useDataBoundData)
		{
			return DesignTimeData.CreateSampleDataTableInternal(referenceData, useDataBoundData);
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000D27C File Offset: 0x0000B47C
		private static DataTable CreateSampleDataTableInternal(IEnumerable referenceData, bool useDataBoundData)
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			DataColumnCollection columns = dataTable.Columns;
			PropertyDescriptorCollection dataFields = DesignTimeData.GetDataFields(referenceData);
			if (dataFields != null)
			{
				foreach (object obj in dataFields)
				{
					PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
					Type type = propertyDescriptor.PropertyType;
					if (!type.IsPrimitive && type != typeof(DateTime) && type != typeof(decimal) && type != typeof(DateTimeOffset) && type != typeof(TimeSpan))
					{
						type = typeof(string);
					}
					columns.Add(propertyDescriptor.Name, type);
				}
			}
			if (columns.Count != 0)
			{
				return dataTable;
			}
			if (useDataBoundData)
			{
				return DesignTimeData.CreateDummyDataBoundDataTable();
			}
			return DesignTimeData.CreateDummyDataTable();
		}

		/// <summary>Gets a collection of property descriptors for the data fields of the specified data source.</summary>
		/// <param name="dataSource">The data source from which to retrieve the data fields.</param>
		/// <returns>A <see cref="T:System.ComponentModel.PropertyDescriptorCollection" /> object that describes the data fields of the specified data source.</returns>
		// Token: 0x060001F0 RID: 496 RVA: 0x0000D38C File Offset: 0x0000B58C
		public static PropertyDescriptorCollection GetDataFields(IEnumerable dataSource)
		{
			if (dataSource is ITypedList)
			{
				return ((ITypedList)dataSource).GetItemProperties(new PropertyDescriptor[0]);
			}
			Type type = dataSource.GetType();
			PropertyInfo property = type.GetProperty("Item", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, null, new Type[] { typeof(int) }, null);
			if (property != null && property.PropertyType != typeof(object))
			{
				return TypeDescriptor.GetProperties(property.PropertyType);
			}
			return null;
		}

		/// <summary>Gets the names of the data members in the specified data source.</summary>
		/// <param name="dataSource">The data source from which to retrieve the names of the members.</param>
		/// <returns>An array of type <see langword="String" /> that contains the names of the data members in the specified data source.</returns>
		// Token: 0x060001F1 RID: 497 RVA: 0x0000D40C File Offset: 0x0000B60C
		public static string[] GetDataMembers(object dataSource)
		{
			IListSource listSource = dataSource as IListSource;
			if (listSource != null && listSource.ContainsListCollection)
			{
				IList list = ((IListSource)dataSource).GetList();
				ITypedList typedList = list as ITypedList;
				if (typedList != null)
				{
					PropertyDescriptorCollection itemProperties = typedList.GetItemProperties(new PropertyDescriptor[0]);
					if (itemProperties != null)
					{
						ArrayList arrayList = new ArrayList(itemProperties.Count);
						foreach (object obj in itemProperties)
						{
							PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
							arrayList.Add(propertyDescriptor.Name);
						}
						return (string[])arrayList.ToArray(typeof(string));
					}
				}
			}
			return null;
		}

		/// <summary>Gets the specified data member from the specified data source.</summary>
		/// <param name="dataSource">An <see cref="T:System.ComponentModel.IListSource" /> that contains the data in which to find the member.</param>
		/// <param name="dataMember">The name of the data member to retrieve.</param>
		/// <returns>An object implementing <see cref="T:System.Collections.IEnumerable" /> containing the specified data member from the specified data source, if it exists.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="dataSource" /> is <see langword="null" />  
		/// -or-  
		/// <paramref name="dataMember" /> is <see langword="null" />.</exception>
		// Token: 0x060001F2 RID: 498 RVA: 0x0000D4D4 File Offset: 0x0000B6D4
		public static IEnumerable GetDataMember(IListSource dataSource, string dataMember)
		{
			IEnumerable enumerable = null;
			IList list = dataSource.GetList();
			if (list != null && list is ITypedList)
			{
				if (!dataSource.ContainsListCollection)
				{
					if (dataMember != null && dataMember.Length != 0)
					{
						throw new ArgumentException(SR.GetString("DesignTimeData_BadDataMember"));
					}
					enumerable = list;
				}
				else
				{
					ITypedList typedList = (ITypedList)list;
					PropertyDescriptorCollection itemProperties = typedList.GetItemProperties(new PropertyDescriptor[0]);
					if (itemProperties != null && itemProperties.Count != 0)
					{
						PropertyDescriptor propertyDescriptor;
						if (dataMember == null || dataMember.Length == 0)
						{
							propertyDescriptor = itemProperties[0];
						}
						else
						{
							propertyDescriptor = itemProperties.Find(dataMember, true);
						}
						if (propertyDescriptor != null)
						{
							object obj = list[0];
							object value = propertyDescriptor.GetValue(obj);
							if (value != null && value is IEnumerable)
							{
								enumerable = (IEnumerable)value;
							}
						}
					}
				}
			}
			return enumerable;
		}

		/// <summary>Adds the specified number of sample rows to the specified data table.</summary>
		/// <param name="dataTable">The <see cref="T:System.Data.DataTable" /> object to which the sample rows are added.</param>
		/// <param name="minimumRows">The minimum number of rows to add.</param>
		/// <returns>An object implementing <see cref="T:System.Collections.IEnumerable" /> containing sample data for use at design time.</returns>
		// Token: 0x060001F3 RID: 499 RVA: 0x0000D594 File Offset: 0x0000B794
		public static IEnumerable GetDesignTimeDataSource(DataTable dataTable, int minimumRows)
		{
			int count = dataTable.Rows.Count;
			if (count < minimumRows)
			{
				int num = minimumRows - count;
				DataRowCollection rows = dataTable.Rows;
				DataColumnCollection columns = dataTable.Columns;
				int count2 = columns.Count;
				DataRow[] array = new DataRow[num];
				for (int i = 0; i < num; i++)
				{
					DataRow dataRow = dataTable.NewRow();
					int num2 = count + i;
					for (int j = 0; j < count2; j++)
					{
						Type dataType = columns[j].DataType;
						object obj;
						if (dataType == typeof(string))
						{
							obj = SR.GetString("Sample_Databound_Text_Alt");
						}
						else if (dataType == typeof(int) || dataType == typeof(short) || dataType == typeof(long) || dataType == typeof(uint) || dataType == typeof(ushort) || dataType == typeof(ulong))
						{
							obj = num2;
						}
						else if (dataType == typeof(byte) || dataType == typeof(sbyte))
						{
							obj = ((num2 % 2 != 0) ? 1 : 0);
						}
						else if (dataType == typeof(bool))
						{
							obj = num2 % 2 != 0;
						}
						else if (dataType == typeof(DateTime))
						{
							obj = DateTime.Today;
						}
						else if (dataType == typeof(double) || dataType == typeof(float) || dataType == typeof(decimal))
						{
							obj = (double)i / 10.0;
						}
						else if (dataType == typeof(char))
						{
							obj = 'x';
						}
						else if (dataType == typeof(TimeSpan))
						{
							obj = TimeSpan.Zero;
						}
						else if (dataType == typeof(DateTimeOffset))
						{
							obj = DateTimeOffset.Now;
						}
						else
						{
							obj = DBNull.Value;
						}
						dataRow[j] = obj;
					}
					rows.Add(dataRow);
				}
			}
			return new DataView(dataTable);
		}

		/// <summary>Gets a data source selected by name in the design host, represented by the specified component's site property and identified by the specified data source name.</summary>
		/// <param name="component">The <see cref="T:System.ComponentModel.IComponent" /> object that contains the data source.</param>
		/// <param name="dataSource">The name of the data source to retrieve.</param>
		/// <returns>An object implementing either <see cref="T:System.ComponentModel.IListSource" /> or <see cref="T:System.Collections.IEnumerable" /> representing the selected data source, or <see langword="null" /> if the data source or the designer host could not be accessed.</returns>
		// Token: 0x060001F4 RID: 500 RVA: 0x0000D828 File Offset: 0x0000BA28
		public static object GetSelectedDataSource(IComponent component, string dataSource)
		{
			object obj = null;
			ISite site = component.Site;
			if (site != null)
			{
				IContainer container = (IContainer)site.GetService(typeof(IContainer));
				if (container != null)
				{
					IComponent component2 = container.Components[dataSource];
					if (component2 is IEnumerable || component2 is IListSource)
					{
						obj = component2;
					}
				}
			}
			return obj;
		}

		/// <summary>Gets a data source selected by name in the design host, represented by the specified component's site property and identified by the specified data-source name and member name.</summary>
		/// <param name="component">The object implementing <see cref="T:System.ComponentModel.IComponent" /> that contains the data sourced property.</param>
		/// <param name="dataSource">The data source to retrieve.</param>
		/// <param name="dataMember">The data member to retrieve.</param>
		/// <returns>An object implementing <see cref="T:System.Collections.IEnumerable" /> containing the data member, or <see langword="null" /> if the data source, member, or component's site could not be accessed.</returns>
		// Token: 0x060001F5 RID: 501 RVA: 0x0000D87C File Offset: 0x0000BA7C
		public static IEnumerable GetSelectedDataSource(IComponent component, string dataSource, string dataMember)
		{
			IEnumerable enumerable = null;
			object selectedDataSource = DesignTimeData.GetSelectedDataSource(component, dataSource);
			if (selectedDataSource != null)
			{
				IListSource listSource = selectedDataSource as IListSource;
				if (listSource != null)
				{
					if (!listSource.ContainsListCollection)
					{
						enumerable = listSource.GetList();
					}
					else
					{
						enumerable = DesignTimeData.GetDataMember(listSource, dataMember);
					}
				}
				else
				{
					enumerable = (IEnumerable)selectedDataSource;
				}
			}
			return enumerable;
		}

		/// <summary>Gets an event handler for data binding.</summary>
		// Token: 0x0400012F RID: 303
		public static readonly EventHandler DataBindingHandler = new EventHandler(GlobalDataBindingHandler.OnDataBind);
	}
}
