using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace Telerik.Charting
{
	/// <summary>
	/// Common helper class. Implements most of ICommonDataHelper members
	/// </summary>
	// Token: 0x020016EC RID: 5868
	internal abstract class DataHelper : ICommonDataHelper
	{
		/// <summary>
		/// Returns the data source rows count
		/// </summary>
		// Token: 0x1700458D RID: 17805
		// (get) Token: 0x0600E3D2 RID: 58322
		public abstract int RowsCount { get; }

		/// <summary>
		/// Returns the data source columns count
		/// </summary>
		// Token: 0x1700458E RID: 17806
		// (get) Token: 0x0600E3D3 RID: 58323
		public abstract int ColumnsCount { get; }

		/// <summary>
		/// Return the double value at the given row and column
		/// </summary>
		/// <param name="rowIndex">Row position index</param>
		/// <param name="columnIndex">Column index</param>
		/// <returns>Double value at given column and row</returns>
		// Token: 0x0600E3D4 RID: 58324 RVA: 0x00328554 File Offset: 0x00326754
		public double GetDoubleValue(int rowIndex, int columnIndex)
		{
			double num = double.NaN;
			if (rowIndex >= 0 && rowIndex < this.RowsCount && columnIndex >= 0 && columnIndex < this.ColumnsCount)
			{
				object objectValue = this.GetObjectValue(rowIndex, columnIndex);
				if (objectValue != null)
				{
					if (this.IsItemNumeric(rowIndex, columnIndex))
					{
						NumberFormatInfo numberFormatInfo = CultureInfo.CurrentCulture.NumberFormat.Clone() as NumberFormatInfo;
						numberFormatInfo.NumberGroupSeparator = "";
						try
						{
							return double.Parse(objectValue.ToString(), numberFormatInfo);
						}
						catch
						{
							numberFormatInfo.NumberDecimalSeparator = ((numberFormatInfo.NumberDecimalSeparator == ".") ? "," : ".");
							return double.Parse(objectValue.ToString(), numberFormatInfo);
						}
					}
					if (!double.TryParse(objectValue.ToString(), NumberStyles.Any, null, out num))
					{
						num = 0.0;
					}
				}
			}
			return num;
		}

		/// <summary>
		/// Return the object value at the given row and column
		/// </summary>
		/// <param name="rowIndex">Row position index</param>
		/// <param name="columnIndex">Column index</param>
		/// <returns>Object value at given column and row from data source</returns>
		// Token: 0x0600E3D5 RID: 58325
		public abstract object GetObjectValue(int rowIndex, int columnIndex);

		/// <summary>
		/// Return the string value at the given row and column
		/// </summary>
		/// <param name="rowIndex">Row position index</param>
		/// <param name="columnIndex">Column index</param>
		/// <returns>String value at given column and row of a data source</returns>
		// Token: 0x0600E3D6 RID: 58326 RVA: 0x00328640 File Offset: 0x00326840
		public string GetStringValue(int rowIndex, int columnIndex)
		{
			object objectValue = this.GetObjectValue(rowIndex, columnIndex);
			if (objectValue == null || objectValue == DBNull.Value)
			{
				return "Null";
			}
			if (this.IsColumnString(columnIndex))
			{
				return (string)objectValue;
			}
			return objectValue.ToString();
		}

		/// <summary>
		/// Returns true if given column contains numeric values
		/// </summary>
		/// <param name="columnIndex">Column index</param>
		/// <returns>True if data source column contains numeric values</returns>
		// Token: 0x0600E3D7 RID: 58327
		public abstract bool IsColumnNumeric(int columnIndex);

		/// <summary>
		/// Returns true if given column contains string type values
		/// </summary>
		/// <param name="columnIndex">Column index</param>
		/// <returns>True if data source column contains string values</returns>
		// Token: 0x0600E3D8 RID: 58328
		public abstract bool IsColumnString(int columnIndex);

		/// <summary>
		/// Gets the column index by column name in the Data Source object 
		/// </summary>
		/// <param name="columnName">Column name</param>
		/// <returns>Column index if column found or -1 if column not found</returns>
		/// <remarks>This method is not supported by all data sources</remarks>
		// Token: 0x0600E3D9 RID: 58329
		public abstract int GetColumnIndex(string columnName);

		/// <summary>
		/// Gets the column name if it is supported by data source
		/// </summary>
		/// <param name="columnIndex">Column index</param>
		/// <returns>Column name if supported by a data source</returns>
		// Token: 0x0600E3DA RID: 58330
		public abstract string GetColumnName(int columnIndex);

		/// <summary>
		/// Returns true if data source supports columns naming or false in other cases
		/// </summary>
		// Token: 0x1700458F RID: 17807
		// (get) Token: 0x0600E3DB RID: 58331
		public abstract bool ColumnNameSupported { get; }

		/// <summary>
		/// Returns true if value at the given position is numeric
		/// </summary>
		/// <param name="rowIndex">Row position index of data item in a data source</param>
		/// <param name="columnIndex">Column index of data item in a data source</param>
		/// <returns>True if data item contains numeric value at given row and column</returns>
		// Token: 0x0600E3DC RID: 58332 RVA: 0x0032867D File Offset: 0x0032687D
		public bool IsItemNumeric(int rowIndex, int columnIndex)
		{
			return rowIndex >= 0 && rowIndex < this.RowsCount && columnIndex >= 0 && columnIndex < this.ColumnsCount && DataHelper.IsValueNumeric(this.GetObjectValue(rowIndex, columnIndex));
		}

		/// <summary>
		/// Returns possible column used as labels source when group column present
		/// </summary>
		/// <param name="groupColumn">DataGroupColumn index in a data source</param>
		/// <returns>Column index that can be used as a series item labels source</returns>
		// Token: 0x0600E3DD RID: 58333 RVA: 0x003286A8 File Offset: 0x003268A8
		public int GetLabelsColumnIndex(int groupColumn)
		{
			for (int i = this.ColumnsCount - 1; i > -1; i--)
			{
				if (i != groupColumn && !this.IsColumnNumeric(i) && this.IsColumnString(i))
				{
					this.dataHelperLabelsColumnIndex = i;
					return i;
				}
			}
			this.dataHelperLabelsColumnIndex = -1;
			return -1;
		}

		/// <summary>
		/// Returns possible groups column used for automatic data binding
		/// </summary>
		/// <returns>Automatically found possible column with repeating values for a data grouping</returns>
		/// <remarks>Only the first found numeric column will be checked. 
		/// If such column is not found or does not contain repeatable values the -1 will be returned
		/// </remarks>
		// Token: 0x0600E3DE RID: 58334 RVA: 0x003286F0 File Offset: 0x003268F0
		public int GetGroupsColumnIndex()
		{
			this.dataHelperGroupsColumnIndex = -1;
			if (this.ColumnsCount < 2)
			{
				return -1;
			}
			object[] sortedAndFilteredColumn = this.GetSortedAndFilteredColumn(0);
			if (sortedAndFilteredColumn.Length < this.RowsCount)
			{
				this.dataHelperGroupsColumnIndex = 0;
				return 0;
			}
			return -1;
		}

		/// <summary>
		/// Return unique column's content
		/// </summary>
		/// <param name="columnIndex">Column index</param>
		/// <returns>Objects array with unique column values</returns>
		// Token: 0x0600E3DF RID: 58335 RVA: 0x0032872C File Offset: 0x0032692C
		public object[] GetFilteredColumn(int columnIndex)
		{
			ArrayList arrayList = new ArrayList();
			if (columnIndex >= 0 && columnIndex < this.ColumnsCount)
			{
				for (int i = 0; i < this.RowsCount; i++)
				{
					object objectValue = this.GetObjectValue(i, columnIndex);
					if (objectValue != null && DBNull.Value != objectValue && !arrayList.Contains(objectValue))
					{
						arrayList.Add(objectValue);
					}
				}
			}
			return (object[])arrayList.ToArray(typeof(object));
		}

		/// <summary>
		/// Return sorted unique column's content
		/// </summary>
		/// <param name="columnIndex">Column index</param>
		/// <returns>Objects array with unique column values sorted ascending</returns>
		// Token: 0x0600E3E0 RID: 58336 RVA: 0x00328798 File Offset: 0x00326998
		public object[] GetSortedAndFilteredColumn(int columnIndex)
		{
			ArrayList arrayList = new ArrayList();
			if (columnIndex >= 0 && columnIndex < this.ColumnsCount)
			{
				arrayList.AddRange(this.GetFilteredColumn(columnIndex));
				try
				{
					arrayList.Sort();
				}
				catch
				{
					return (object[])arrayList.ToArray(typeof(object));
				}
			}
			return (object[])arrayList.ToArray(typeof(object));
		}

		/// <summary>
		/// Gets possible series items X values column
		/// </summary>
		/// <returns>Possible series items X values column's index or -1 if no proper column found</returns>      
		// Token: 0x0600E3E1 RID: 58337 RVA: 0x00328810 File Offset: 0x00326A10
		public int GetValuesXColumnIndex()
		{
			int num = this.dataHelperGroupsColumnIndex;
			int num2 = ((this.dataHelperValuesYColumnIndex == -2) ? this.GetValuesYColumnIndex() : this.dataHelperValuesYColumnIndex);
			int num3 = ((this.dataHelperLabelsColumnIndex == -2) ? this.GetLabelsColumnIndex(num) : this.dataHelperLabelsColumnIndex);
			for (int i = 0; i < this.ColumnsCount; i++)
			{
				if (this.IsColumnNumeric(i) && i != num && i != num2 && i != num3)
				{
					return i;
				}
			}
			return -1;
		}

		/// <summary>
		/// Gets possible series items Y values column
		/// </summary>
		/// <returns>Possible series items Y values column's index or -1 if no proper column found</returns>
		// Token: 0x0600E3E2 RID: 58338 RVA: 0x00328880 File Offset: 0x00326A80
		public int GetValuesYColumnIndex()
		{
			int num = this.dataHelperGroupsColumnIndex;
			for (int i = this.ColumnsCount - 1; i > -1; i--)
			{
				if (this.IsColumnNumeric(i) && i != num)
				{
					return i;
				}
			}
			return -1;
		}

		/// <summary>
		/// Returns all possible series items Y values columns
		/// </summary>
		/// <returns>Possible numeric columns array available for a data binding</returns>
		// Token: 0x0600E3E3 RID: 58339 RVA: 0x003288B8 File Offset: 0x00326AB8
		public int[] GetValuesYColumns()
		{
			int num = this.dataHelperGroupsColumnIndex;
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < this.ColumnsCount; i++)
			{
				if (this.IsColumnNumeric(i) && i != num)
				{
					arrayList.Add(i);
				}
			}
			return (int[])arrayList.ToArray(typeof(int));
		}

		/// <summary>
		/// Returns all possible data source columns that could be used as Gantt series items
		/// </summary>
		/// <returns>Data source columns array available for a Gantt series data binding</returns>
		// Token: 0x0600E3E4 RID: 58340 RVA: 0x00328914 File Offset: 0x00326B14
		public int[] GetGanttValuesColumns()
		{
			int num = this.dataHelperGroupsColumnIndex;
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			for (int i = 0; i < this.ColumnsCount; i++)
			{
				if (this.IsColumnNumeric(i) && i != num)
				{
					arrayList2.Add(i);
				}
			}
			switch (arrayList2.Count)
			{
			case 0:
				break;
			case 1:
				arrayList.Add(arrayList2[0]);
				arrayList.Add(arrayList2[0]);
				arrayList.Add(arrayList2[0]);
				arrayList.Add(arrayList2[0]);
				break;
			case 2:
				arrayList.Add(arrayList2[0]);
				arrayList.Add(arrayList2[1]);
				arrayList.Add(arrayList2[0]);
				arrayList.Add(arrayList2[1]);
				break;
			case 3:
				arrayList.Add(arrayList2[0]);
				arrayList.Add(arrayList2[1]);
				arrayList.Add(arrayList2[2]);
				arrayList.Add(arrayList2[0]);
				break;
			default:
				arrayList.Add(arrayList2[0]);
				arrayList.Add(arrayList2[1]);
				arrayList.Add(arrayList2[2]);
				arrayList.Add(arrayList2[3]);
				break;
			}
			return (int[])arrayList.ToArray(typeof(int));
		}

		/// <summary>
		/// Checks is given type is Nullable
		/// </summary>
		/// <param name="type">Type to check</param>
		/// <returns>True if type is Nullable, or False</returns>
		// Token: 0x0600E3E5 RID: 58341 RVA: 0x00328A81 File Offset: 0x00326C81
		protected static bool IsNullableType(Type type)
		{
			return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>);
		}

		/// <summary>
		/// Checks whether the type given is numeric
		/// </summary>
		/// <param name="type">Type to check</param>
		/// <returns>True if Type is numeric</returns>
		// Token: 0x0600E3E6 RID: 58342 RVA: 0x00328AA4 File Offset: 0x00326CA4
		protected static bool IsTypeNumeric(Type type)
		{
			return type == typeof(byte) || type == typeof(int) || type == typeof(short) || type == typeof(long) || type == typeof(float) || type == typeof(double) || type == typeof(decimal) || type == typeof(SqlDecimal) || type == typeof(SqlDouble) || type == typeof(SqlInt16) || type == typeof(SqlInt32) || type == typeof(SqlInt64) || type == typeof(SqlMoney) || type == typeof(SqlSingle) || type == typeof(SqlByte);
		}

		/// <summary>
		/// Checks whether the value's type is numeric
		/// </summary>
		/// <param name="obj">Value to check</param>
		/// <returns>True if given object can be converted to number</returns>
		// Token: 0x0600E3E7 RID: 58343 RVA: 0x00328BD8 File Offset: 0x00326DD8
		internal static bool IsValueNumeric(object obj)
		{
			if (obj != null)
			{
				NumberFormatInfo numberFormatInfo = CultureInfo.CurrentCulture.NumberFormat.Clone() as NumberFormatInfo;
				numberFormatInfo.NumberGroupSeparator = "";
				if (DataHelper.IsTypeNumeric(obj.GetType()))
				{
					return true;
				}
				double num;
				if (double.TryParse(obj.ToString(), NumberStyles.Number, numberFormatInfo, out num))
				{
					return true;
				}
				numberFormatInfo.NumberDecimalSeparator = ((numberFormatInfo.NumberDecimalSeparator == ".") ? "," : ".");
				if (double.TryParse(obj.ToString(), NumberStyles.Number, numberFormatInfo, out num))
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>
		/// Checks whether the type given is string type
		/// </summary>
		/// <param name="type">Type to check</param>
		/// <returns>True if given type is string</returns>
		// Token: 0x0600E3E8 RID: 58344 RVA: 0x00328C64 File Offset: 0x00326E64
		protected static bool IsTypeString(Type type)
		{
			return type == typeof(string) || type == typeof(DateTime);
		}

		/// <summary>
		/// Checks whether the value's type is String
		/// </summary>
		/// <param name="obj">Object to check</param>
		/// <returns>True if object can be converted to string</returns>
		// Token: 0x0600E3E9 RID: 58345 RVA: 0x00328C8D File Offset: 0x00326E8D
		protected static bool IsValueString(object obj)
		{
			return DataHelper.IsTypeString(obj.GetType());
		}

		/// <summary>
		/// Returns the data helper class accordingly to the data source type 
		/// </summary>
		/// <param name="dataSource">Data source</param>
		/// <param name="dataMember">Data Member (i.e. Table name)</param>
		/// <param name="isDesign">Design mode pointer</param>
		/// <returns>ICommonDataHelper-compartable object</returns>
		// Token: 0x0600E3EA RID: 58346 RVA: 0x00328CA0 File Offset: 0x00326EA0
		[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily")]
		internal static ICommonDataHelper CreateDataHelper(object dataSource, string dataMember, bool isDesign)
		{
			ICommonDataHelper commonDataHelper = null;
			object obj = dataSource;
			BindingSource bindingSource = dataSource as BindingSource;
			if (bindingSource != null)
			{
				if (bindingSource.Count <= 0 && !isDesign)
				{
					return null;
				}
				obj = bindingSource.List;
			}
			if (obj is DataSet)
			{
				DataSet dataSet = (DataSet)obj;
				DataTable dataTable = null;
				if (dataSet.Tables.Count > 0)
				{
					if (!string.IsNullOrEmpty(dataMember))
					{
						if (dataSet.Tables.Contains(dataMember))
						{
							dataTable = dataSet.Tables[dataMember];
						}
					}
					else
					{
						dataTable = dataSet.Tables[0];
					}
				}
				commonDataHelper = new DataTableDataHelper(dataTable);
			}
			else if (obj is DataViewManager)
			{
				DataSet dataSet2 = ((DataViewManager)obj).DataSet;
				DataTable dataTable2 = null;
				if (dataSet2.Tables.Count > 0)
				{
					if (!string.IsNullOrEmpty(dataMember) && dataSet2.Tables.Contains(dataMember))
					{
						dataTable2 = dataSet2.Tables[dataMember];
					}
					else
					{
						dataTable2 = dataSet2.Tables[0];
					}
				}
				commonDataHelper = new DataTableDataHelper(dataTable2);
			}
			else if (obj is DataView)
			{
				DataTable dataTable3 = ((DataView)obj).ToTable();
				commonDataHelper = new DataTableDataHelper(dataTable3);
			}
			else if (obj is DataTable)
			{
				commonDataHelper = new DataTableDataHelper((DataTable)obj);
			}
			else if (obj is IDataReader)
			{
				DataTable dataTable4 = new DataTable();
				dataTable4.Load((IDataReader)obj);
				commonDataHelper = new DataTableDataHelper(dataTable4);
			}
			else if (obj is Array)
			{
				commonDataHelper = new ArrayDataHelper((Array)obj);
			}
			else if (obj is string)
			{
				string text = (string)obj;
				if (File.Exists(text))
				{
					if (text.EndsWith(".xml"))
					{
						DataSet dataSet3 = new DataSet();
						dataSet3.ReadXml(text);
						commonDataHelper = new DataTableDataHelper(dataSet3.Tables[0]);
					}
					else
					{
						DataTable dataTable5 = new DataTable();
						ArrayList arrayList = new ArrayList();
						StreamReader streamReader = new StreamReader(text);
						string text2;
						while (!string.IsNullOrEmpty(text2 = streamReader.ReadLine()))
						{
							arrayList.Add(text2.Split(new char[] { ',', '|', ';', '\t' }));
						}
						streamReader.Close();
						if (arrayList.Count > 0)
						{
							int num = ((string[])arrayList[0]).Length;
							foreach (string text3 in (string[])arrayList[0])
							{
								dataTable5.Columns.Add(text3.ToString());
							}
							if (dataTable5.Columns.Count > 0)
							{
								for (int j = 1; j < arrayList.Count; j++)
								{
									ArrayList arrayList2 = new ArrayList();
									string[] array2 = (string[])arrayList[j];
									for (int k = 0; k < num; k++)
									{
										try
										{
											arrayList2.Add(array2[k]);
										}
										catch
										{
											arrayList2.Add("");
										}
									}
									dataTable5.Rows.Add((string[])arrayList2.ToArray(typeof(string)));
								}
							}
							commonDataHelper = new DataTableDataHelper(dataTable5);
						}
					}
				}
			}
			else if (obj is IEnumerable)
			{
				DataTable dataTable6 = new DataTable();
				IEnumerable enumerable = (IEnumerable)obj;
				IEnumerator enumerator = enumerable.GetEnumerator();
				PropertyDescriptorCollection propertyDescriptorCollection = null;
				if (!isDesign)
				{
					try
					{
						enumerator.Reset();
					}
					catch
					{
						enumerator = enumerable.GetEnumerator();
					}
					try
					{
						enumerator.MoveNext();
						propertyDescriptorCollection = TypeDescriptor.GetProperties(enumerator.Current);
						goto IL_03CA;
					}
					catch
					{
						propertyDescriptorCollection = null;
						goto IL_03CA;
					}
				}
				try
				{
					try
					{
						enumerator.Reset();
					}
					catch
					{
						enumerator = enumerable.GetEnumerator();
					}
					enumerator.MoveNext();
					propertyDescriptorCollection = TypeDescriptor.GetProperties(enumerator.Current);
				}
				catch
				{
					CurrencyManager currencyManager = (CurrencyManager)new BindingContext()[dataSource, dataMember];
					if (currencyManager != null)
					{
						propertyDescriptorCollection = currencyManager.GetItemProperties();
					}
				}
				IL_03CA:
				if (propertyDescriptorCollection != null)
				{
					if (propertyDescriptorCollection.Count > 0)
					{
						for (int l = 0; l < propertyDescriptorCollection.Count; l++)
						{
							Type propertyType = propertyDescriptorCollection[l].PropertyType;
							if (DataHelper.IsNullableType(propertyType))
							{
								NullableConverter nullableConverter = new NullableConverter(propertyType);
								dataTable6.Columns.Add(propertyDescriptorCollection[l].Name, nullableConverter.UnderlyingType);
							}
							else
							{
								dataTable6.Columns.Add(propertyDescriptorCollection[l].Name, propertyType);
							}
						}
						do
						{
							propertyDescriptorCollection = TypeDescriptor.GetProperties(enumerator.Current);
							DataRow dataRow = dataTable6.NewRow();
							for (int m = 0; m < propertyDescriptorCollection.Count; m++)
							{
								object value = propertyDescriptorCollection[m].GetValue(enumerator.Current);
								if (DataHelper.IsNullableType(propertyDescriptorCollection[m].PropertyType) && value == null)
								{
									dataRow[propertyDescriptorCollection[m].Name] = DBNull.Value;
								}
								else
								{
									dataRow[propertyDescriptorCollection[m].Name] = value;
								}
							}
							dataTable6.Rows.Add(dataRow);
						}
						while (enumerator.MoveNext());
						commonDataHelper = new DataTableDataHelper(dataTable6);
					}
					else if (!isDesign && enumerator.Current is ValueType)
					{
						commonDataHelper = new ListDataHelper((IList)obj);
					}
				}
			}
			return commonDataHelper;
		}

		// Token: 0x040041B9 RID: 16825
		private int dataHelperGroupsColumnIndex = -2;

		// Token: 0x040041BA RID: 16826
		private int dataHelperLabelsColumnIndex = -2;

		// Token: 0x040041BB RID: 16827
		private int dataHelperValuesYColumnIndex = -2;
	}
}
