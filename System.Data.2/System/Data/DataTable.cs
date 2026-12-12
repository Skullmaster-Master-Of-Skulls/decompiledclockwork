using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace System.Data
{
	/// <summary>Represents one table of in-memory data.</summary>
	// Token: 0x020000CE RID: 206
	[XmlSchemaProvider("GetDataTableSchema")]
	[Editor("Microsoft.VSDesigner.Data.Design.DataTableEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultEvent("RowChanging")]
	[DesignTimeVisible(false)]
	[DefaultProperty("TableName")]
	[ToolboxItem(false)]
	[Serializable]
	public class DataTable : MarshalByValueComponent, IListSource, ISupportInitializeNotification, ISupportInitialize, ISerializable, IXmlSerializable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataTable" /> class with no arguments.</summary>
		// Token: 0x06000C58 RID: 3160 RVA: 0x00068C30 File Offset: 0x00068030
		public DataTable()
		{
			GC.SuppressFinalize(this);
			Bid.Trace("<ds.DataTable.DataTable|API> %d#\n", this.ObjectID);
			this.nextRowID = 1L;
			this.recordManager = new RecordManager(this);
			this._culture = CultureInfo.CurrentCulture;
			this.columnCollection = new DataColumnCollection(this);
			this.constraintCollection = new ConstraintCollection(this);
			this.rowCollection = new DataRowCollection(this);
			this.indexes = new List<Index>();
			this.rowBuilder = new DataRowBuilder(this, -1);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataTable" /> class with the specified table name.</summary>
		/// <param name="tableName">The name to give the table. If <paramref name="tableName" /> is <see langword="null" /> or an empty string, a default name is given when added to the <see cref="T:System.Data.DataTableCollection" />.</param>
		// Token: 0x06000C59 RID: 3161 RVA: 0x00068D44 File Offset: 0x00068144
		public DataTable(string tableName)
			: this()
		{
			this.tableName = ((tableName == null) ? "" : tableName);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataTable" /> class using the specified table name and namespace.</summary>
		/// <param name="tableName">The name to give the table. If <paramref name="tableName" /> is <see langword="null" /> or an empty string, a default name is given when added to the <see cref="T:System.Data.DataTableCollection" />.</param>
		/// <param name="tableNamespace">The namespace for the XML representation of the data stored in the <see langword="DataTable" />.</param>
		// Token: 0x06000C5A RID: 3162 RVA: 0x00068D68 File Offset: 0x00068168
		public DataTable(string tableName, string tableNamespace)
			: this(tableName)
		{
			this.Namespace = tableNamespace;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataTable" /> class with the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and the <see cref="T:System.Runtime.Serialization.StreamingContext" />.</summary>
		/// <param name="info">The data needed to serialize or deserialize an object.</param>
		/// <param name="context">The source and destination of a given serialized stream.</param>
		// Token: 0x06000C5B RID: 3163 RVA: 0x00068D84 File Offset: 0x00068184
		protected DataTable(SerializationInfo info, StreamingContext context)
			: this()
		{
			bool flag = context.Context == null || Convert.ToBoolean(context.Context, CultureInfo.InvariantCulture);
			SerializationFormat serializationFormat = SerializationFormat.Xml;
			SerializationInfoEnumerator enumerator = info.GetEnumerator();
			while (enumerator.MoveNext())
			{
				string name = enumerator.Name;
				if (name == "DataTable.RemotingFormat")
				{
					serializationFormat = (SerializationFormat)enumerator.Value;
				}
			}
			this.DeserializeDataTable(info, context, flag, serializationFormat);
		}

		/// <summary>Populates a serialization information object with the data needed to serialize the <see cref="T:System.Data.DataTable" />.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that holds the serialized data associated with the <see cref="T:System.Data.DataTable" />.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> object that contains the source and destination of the serialized stream associated with the <see cref="T:System.Data.DataTable" />.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is a null reference (<see langword="Nothing" /> in Visual Basic).</exception>
		// Token: 0x06000C5C RID: 3164 RVA: 0x00068DF4 File Offset: 0x000681F4
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			SerializationFormat remotingFormat = this.RemotingFormat;
			bool flag = context.Context == null || Convert.ToBoolean(context.Context, CultureInfo.InvariantCulture);
			this.SerializeDataTable(info, context, flag, remotingFormat);
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x00068E30 File Offset: 0x00068230
		private void SerializeDataTable(SerializationInfo info, StreamingContext context, bool isSingleTable, SerializationFormat remotingFormat)
		{
			info.AddValue("DataTable.RemotingVersion", new Version(2, 0));
			if (remotingFormat != SerializationFormat.Xml)
			{
				info.AddValue("DataTable.RemotingFormat", remotingFormat);
			}
			if (remotingFormat != SerializationFormat.Xml)
			{
				this.SerializeTableSchema(info, context, isSingleTable);
				if (isSingleTable)
				{
					this.SerializeTableData(info, context, 0);
					return;
				}
			}
			else
			{
				string text = "";
				bool flag = false;
				if (this.dataSet == null)
				{
					DataSet dataSet = new DataSet("tmpDataSet");
					dataSet.SetLocaleValue(this._culture, this._cultureUserSet);
					dataSet.CaseSensitive = this.CaseSensitive;
					dataSet.namespaceURI = this.Namespace;
					dataSet.Tables.Add(this);
					flag = true;
				}
				else
				{
					text = this.DataSet.Namespace;
					this.DataSet.namespaceURI = this.Namespace;
				}
				info.AddValue("XmlSchema", this.dataSet.GetXmlSchemaForRemoting(this));
				info.AddValue("XmlDiffGram", this.dataSet.GetRemotingDiffGram(this));
				if (flag)
				{
					this.dataSet.Tables.Remove(this);
					return;
				}
				this.dataSet.namespaceURI = text;
			}
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x00068F44 File Offset: 0x00068344
		internal void DeserializeDataTable(SerializationInfo info, StreamingContext context, bool isSingleTable, SerializationFormat remotingFormat)
		{
			if (remotingFormat != SerializationFormat.Xml)
			{
				this.DeserializeTableSchema(info, context, isSingleTable);
				if (isSingleTable)
				{
					this.DeserializeTableData(info, context, 0);
					this.ResetIndexes();
					return;
				}
			}
			else
			{
				string text = (string)info.GetValue("XmlSchema", typeof(string));
				string text2 = (string)info.GetValue("XmlDiffGram", typeof(string));
				if (text != null)
				{
					DataSet dataSet = new DataSet();
					dataSet.ReadXmlSchema(new XmlTextReader(new StringReader(text)));
					DataTable dataTable = dataSet.Tables[0];
					dataTable.CloneTo(this, null, false);
					this.Namespace = dataTable.Namespace;
					if (text2 != null)
					{
						dataSet.Tables.Remove(dataSet.Tables[0]);
						dataSet.Tables.Add(this);
						dataSet.ReadXml(new XmlTextReader(new StringReader(text2)), XmlReadMode.DiffGram);
						dataSet.Tables.Remove(this);
					}
				}
			}
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x00069030 File Offset: 0x00068430
		internal void SerializeTableSchema(SerializationInfo info, StreamingContext context, bool isSingleTable)
		{
			info.AddValue("DataTable.TableName", this.TableName);
			info.AddValue("DataTable.Namespace", this.Namespace);
			info.AddValue("DataTable.Prefix", this.Prefix);
			info.AddValue("DataTable.CaseSensitive", this._caseSensitive);
			info.AddValue("DataTable.caseSensitiveAmbient", !this._caseSensitiveUserSet);
			info.AddValue("DataTable.LocaleLCID", this.Locale.LCID);
			info.AddValue("DataTable.MinimumCapacity", this.recordManager.MinimumCapacity);
			info.AddValue("DataTable.NestedInDataSet", this.fNestedInDataset);
			info.AddValue("DataTable.TypeName", this.TypeName.ToString());
			info.AddValue("DataTable.RepeatableElement", this.repeatableElement);
			info.AddValue("DataTable.ExtendedProperties", this.ExtendedProperties);
			info.AddValue("DataTable.Columns.Count", this.Columns.Count);
			if (isSingleTable && !this.CheckForClosureOnExpressionTables(new List<DataTable> { this }))
			{
				throw ExceptionBuilder.CanNotRemoteDataTable();
			}
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			for (int i = 0; i < this.Columns.Count; i++)
			{
				info.AddValue(string.Format(invariantCulture, "DataTable.DataColumn_{0}.ColumnName", new object[] { i }), this.Columns[i].ColumnName);
				info.AddValue(string.Format(invariantCulture, "DataTable.DataColumn_{0}.Namespace", new object[] { i }), this.Columns[i]._columnUri);
				info.AddValue(string.Format(invariantCulture, "DataTable.DataColumn_{0}.Prefix", new object[] { i }), this.Columns[i].Prefix);
				info.AddValue(string.Format(invariantCulture, "DataTable.DataColumn_{0}.ColumnMapping", new object[] { i }), this.Columns[i].ColumnMapping);
				info.AddValue(string.Format(invariantCulture, "DataTable.DataColumn_{0}.AllowDBNull", new object[] { i }), this.Columns[i].AllowDBNull);
				info.AddValue(string.Format(invariantCulture, "DataTable.DataColumn_{0}.AutoIncrement", new object[] { i }), this.Columns[i].AutoIncrement);
				info.AddValue(string.Format(invariantCulture, "DataTable.DataColumn_{0}.AutoIncrementStep", new object[] { i }), this.Columns[i].AutoIncrementStep);
				info.AddValue(string.Format(invariantCulture, "DataTable.DataColumn_{0}.AutoIncrementSeed", new object[] { i }), this.Columns[i].AutoIncrementSeed);
				info.AddValue(string.Format(invariantCulture, "DataTable.DataColumn_{0}.Caption", new object[] { i }), this.Columns[i].Caption);
				info.AddValue(string.Format(invariantCulture, "DataTable.DataColumn_{0}.DefaultValue", new object[] { i }), this.Columns[i].DefaultValue);
				info.AddValue(string.Format(invariantCulture, "DataTable.DataColumn_{0}.ReadOnly", new object[] { i }), this.Columns[i].ReadOnly);
				info.AddValue(string.Format(invariantCulture, "DataTable.DataColumn_{0}.MaxLength", new object[] { i }), this.Columns[i].MaxLength);
				info.AddValue(string.Format(invariantCulture, "DataTable.DataColumn_{0}.DataType", new object[] { i }), this.Columns[i].DataType);
				info.AddValue(string.Format(invariantCulture, "DataTable.DataColumn_{0}.XmlDataType", new object[] { i }), this.Columns[i].XmlDataType);
				info.AddValue(string.Format(invariantCulture, "DataTable.DataColumn_{0}.SimpleType", new object[] { i }), this.Columns[i].SimpleType);
				info.AddValue(string.Format(invariantCulture, "DataTable.DataColumn_{0}.DateTimeMode", new object[] { i }), this.Columns[i].DateTimeMode);
				info.AddValue(string.Format(invariantCulture, "DataTable.DataColumn_{0}.AutoIncrementCurrent", new object[] { i }), this.Columns[i].AutoIncrementCurrent);
				if (isSingleTable)
				{
					info.AddValue(string.Format(invariantCulture, "DataTable.DataColumn_{0}.Expression", new object[] { i }), this.Columns[i].Expression);
				}
				info.AddValue(string.Format(invariantCulture, "DataTable.DataColumn_{0}.ExtendedProperties", new object[] { i }), this.Columns[i].extendedProperties);
			}
			if (isSingleTable)
			{
				this.SerializeConstraints(info, context, 0, false);
			}
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x00069520 File Offset: 0x00068920
		internal void DeserializeTableSchema(SerializationInfo info, StreamingContext context, bool isSingleTable)
		{
			this.tableName = info.GetString("DataTable.TableName");
			this.tableNamespace = info.GetString("DataTable.Namespace");
			this.tablePrefix = info.GetString("DataTable.Prefix");
			bool boolean = info.GetBoolean("DataTable.CaseSensitive");
			this.SetCaseSensitiveValue(boolean, true, false);
			this._caseSensitiveUserSet = !info.GetBoolean("DataTable.caseSensitiveAmbient");
			int num = (int)info.GetValue("DataTable.LocaleLCID", typeof(int));
			CultureInfo cultureInfo = new CultureInfo(num);
			this.SetLocaleValue(cultureInfo, true, false);
			this._cultureUserSet = true;
			this.MinimumCapacity = info.GetInt32("DataTable.MinimumCapacity");
			this.fNestedInDataset = info.GetBoolean("DataTable.NestedInDataSet");
			string @string = info.GetString("DataTable.TypeName");
			this.typeName = new XmlQualifiedName(@string);
			this.repeatableElement = info.GetBoolean("DataTable.RepeatableElement");
			this.extendedProperties = (PropertyCollection)info.GetValue("DataTable.ExtendedProperties", typeof(PropertyCollection));
			int @int = info.GetInt32("DataTable.Columns.Count");
			string[] array = new string[@int];
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			for (int i = 0; i < @int; i++)
			{
				DataColumn dataColumn = new DataColumn();
				dataColumn.ColumnName = info.GetString(string.Format(invariantCulture, "DataTable.DataColumn_{0}.ColumnName", new object[] { i }));
				dataColumn._columnUri = info.GetString(string.Format(invariantCulture, "DataTable.DataColumn_{0}.Namespace", new object[] { i }));
				dataColumn.Prefix = info.GetString(string.Format(invariantCulture, "DataTable.DataColumn_{0}.Prefix", new object[] { i }));
				dataColumn.DataType = (Type)info.GetValue(string.Format(invariantCulture, "DataTable.DataColumn_{0}.DataType", new object[] { i }), typeof(Type));
				dataColumn.XmlDataType = (string)info.GetValue(string.Format(invariantCulture, "DataTable.DataColumn_{0}.XmlDataType", new object[] { i }), typeof(string));
				dataColumn.SimpleType = (SimpleType)info.GetValue(string.Format(invariantCulture, "DataTable.DataColumn_{0}.SimpleType", new object[] { i }), typeof(SimpleType));
				dataColumn.ColumnMapping = (MappingType)info.GetValue(string.Format(invariantCulture, "DataTable.DataColumn_{0}.ColumnMapping", new object[] { i }), typeof(MappingType));
				dataColumn.DateTimeMode = (DataSetDateTime)info.GetValue(string.Format(invariantCulture, "DataTable.DataColumn_{0}.DateTimeMode", new object[] { i }), typeof(DataSetDateTime));
				dataColumn.AllowDBNull = info.GetBoolean(string.Format(invariantCulture, "DataTable.DataColumn_{0}.AllowDBNull", new object[] { i }));
				dataColumn.AutoIncrement = info.GetBoolean(string.Format(invariantCulture, "DataTable.DataColumn_{0}.AutoIncrement", new object[] { i }));
				dataColumn.AutoIncrementStep = info.GetInt64(string.Format(invariantCulture, "DataTable.DataColumn_{0}.AutoIncrementStep", new object[] { i }));
				dataColumn.AutoIncrementSeed = info.GetInt64(string.Format(invariantCulture, "DataTable.DataColumn_{0}.AutoIncrementSeed", new object[] { i }));
				dataColumn.Caption = info.GetString(string.Format(invariantCulture, "DataTable.DataColumn_{0}.Caption", new object[] { i }));
				dataColumn.DefaultValue = info.GetValue(string.Format(invariantCulture, "DataTable.DataColumn_{0}.DefaultValue", new object[] { i }), typeof(object));
				dataColumn.ReadOnly = info.GetBoolean(string.Format(invariantCulture, "DataTable.DataColumn_{0}.ReadOnly", new object[] { i }));
				dataColumn.MaxLength = info.GetInt32(string.Format(invariantCulture, "DataTable.DataColumn_{0}.MaxLength", new object[] { i }));
				dataColumn.AutoIncrementCurrent = info.GetValue(string.Format(invariantCulture, "DataTable.DataColumn_{0}.AutoIncrementCurrent", new object[] { i }), typeof(object));
				if (isSingleTable)
				{
					array[i] = info.GetString(string.Format(invariantCulture, "DataTable.DataColumn_{0}.Expression", new object[] { i }));
				}
				dataColumn.extendedProperties = (PropertyCollection)info.GetValue(string.Format(invariantCulture, "DataTable.DataColumn_{0}.ExtendedProperties", new object[] { i }), typeof(PropertyCollection));
				this.Columns.Add(dataColumn);
			}
			if (isSingleTable)
			{
				for (int j = 0; j < @int; j++)
				{
					if (array[j] != null)
					{
						this.Columns[j].Expression = array[j];
					}
				}
			}
			if (isSingleTable)
			{
				this.DeserializeConstraints(info, context, 0, false);
			}
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x000699EC File Offset: 0x00068DEC
		internal void SerializeConstraints(SerializationInfo info, StreamingContext context, int serIndex, bool allConstraints)
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < this.Constraints.Count; i++)
			{
				Constraint constraint = this.Constraints[i];
				UniqueConstraint uniqueConstraint = constraint as UniqueConstraint;
				if (uniqueConstraint != null)
				{
					int[] array = new int[uniqueConstraint.Columns.Length];
					for (int j = 0; j < array.Length; j++)
					{
						array[j] = uniqueConstraint.Columns[j].Ordinal;
					}
					arrayList.Add(new ArrayList { "U", uniqueConstraint.ConstraintName, array, uniqueConstraint.IsPrimaryKey, uniqueConstraint.ExtendedProperties });
				}
				else
				{
					ForeignKeyConstraint foreignKeyConstraint = constraint as ForeignKeyConstraint;
					bool flag = allConstraints || (foreignKeyConstraint.Table == this && foreignKeyConstraint.RelatedTable == this);
					if (flag)
					{
						int[] array2 = new int[foreignKeyConstraint.RelatedColumns.Length + 1];
						array2[0] = (allConstraints ? this.DataSet.Tables.IndexOf(foreignKeyConstraint.RelatedTable) : 0);
						for (int k = 1; k < array2.Length; k++)
						{
							array2[k] = foreignKeyConstraint.RelatedColumns[k - 1].Ordinal;
						}
						int[] array3 = new int[foreignKeyConstraint.Columns.Length + 1];
						array3[0] = (allConstraints ? this.DataSet.Tables.IndexOf(foreignKeyConstraint.Table) : 0);
						for (int l = 1; l < array3.Length; l++)
						{
							array3[l] = foreignKeyConstraint.Columns[l - 1].Ordinal;
						}
						arrayList.Add(new ArrayList
						{
							"F",
							foreignKeyConstraint.ConstraintName,
							array2,
							array3,
							new int[]
							{
								(int)foreignKeyConstraint.AcceptRejectRule,
								(int)foreignKeyConstraint.UpdateRule,
								(int)foreignKeyConstraint.DeleteRule
							},
							foreignKeyConstraint.ExtendedProperties
						});
					}
				}
			}
			info.AddValue(string.Format(CultureInfo.InvariantCulture, "DataTable_{0}.Constraints", new object[] { serIndex }), arrayList);
		}

		// Token: 0x06000C62 RID: 3170 RVA: 0x00069C40 File Offset: 0x00069040
		internal void DeserializeConstraints(SerializationInfo info, StreamingContext context, int serIndex, bool allConstraints)
		{
			ArrayList arrayList = (ArrayList)info.GetValue(string.Format(CultureInfo.InvariantCulture, "DataTable_{0}.Constraints", new object[] { serIndex }), typeof(ArrayList));
			foreach (object obj in arrayList)
			{
				ArrayList arrayList2 = (ArrayList)obj;
				string text = (string)arrayList2[0];
				if (text.Equals("U"))
				{
					string text2 = (string)arrayList2[1];
					int[] array = (int[])arrayList2[2];
					bool flag = (bool)arrayList2[3];
					PropertyCollection propertyCollection = (PropertyCollection)arrayList2[4];
					DataColumn[] array2 = new DataColumn[array.Length];
					for (int i = 0; i < array.Length; i++)
					{
						array2[i] = this.Columns[array[i]];
					}
					UniqueConstraint uniqueConstraint = new UniqueConstraint(text2, array2, flag);
					uniqueConstraint.extendedProperties = propertyCollection;
					this.Constraints.Add(uniqueConstraint);
				}
				else
				{
					string text3 = (string)arrayList2[1];
					int[] array3 = (int[])arrayList2[2];
					int[] array4 = (int[])arrayList2[3];
					int[] array5 = (int[])arrayList2[4];
					PropertyCollection propertyCollection2 = (PropertyCollection)arrayList2[5];
					DataTable dataTable = ((!allConstraints) ? this : this.DataSet.Tables[array3[0]]);
					DataColumn[] array6 = new DataColumn[array3.Length - 1];
					for (int j = 0; j < array6.Length; j++)
					{
						array6[j] = dataTable.Columns[array3[j + 1]];
					}
					DataTable dataTable2 = ((!allConstraints) ? this : this.DataSet.Tables[array4[0]]);
					DataColumn[] array7 = new DataColumn[array4.Length - 1];
					for (int k = 0; k < array7.Length; k++)
					{
						array7[k] = dataTable2.Columns[array4[k + 1]];
					}
					ForeignKeyConstraint foreignKeyConstraint = new ForeignKeyConstraint(text3, array6, array7);
					foreignKeyConstraint.AcceptRejectRule = (AcceptRejectRule)array5[0];
					foreignKeyConstraint.UpdateRule = (Rule)array5[1];
					foreignKeyConstraint.DeleteRule = (Rule)array5[2];
					foreignKeyConstraint.extendedProperties = propertyCollection2;
					this.Constraints.Add(foreignKeyConstraint, false);
				}
			}
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x00069EB4 File Offset: 0x000692B4
		internal void SerializeExpressionColumns(SerializationInfo info, StreamingContext context, int serIndex)
		{
			int count = this.Columns.Count;
			for (int i = 0; i < count; i++)
			{
				info.AddValue(string.Format(CultureInfo.InvariantCulture, "DataTable_{0}.DataColumn_{1}.Expression", new object[] { serIndex, i }), this.Columns[i].Expression);
			}
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x00069F18 File Offset: 0x00069318
		internal void DeserializeExpressionColumns(SerializationInfo info, StreamingContext context, int serIndex)
		{
			int count = this.Columns.Count;
			for (int i = 0; i < count; i++)
			{
				string @string = info.GetString(string.Format(CultureInfo.InvariantCulture, "DataTable_{0}.DataColumn_{1}.Expression", new object[] { serIndex, i }));
				if (@string.Length != 0)
				{
					this.Columns[i].Expression = @string;
				}
			}
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x00069F88 File Offset: 0x00069388
		internal void SerializeTableData(SerializationInfo info, StreamingContext context, int serIndex)
		{
			int count = this.Columns.Count;
			int count2 = this.Rows.Count;
			int num = 0;
			int num2 = 0;
			BitArray bitArray = new BitArray(count2 * 3, false);
			int i = 0;
			while (i < count2)
			{
				int num3 = i * 3;
				DataRow dataRow = this.Rows[i];
				DataRowState rowState = dataRow.RowState;
				if (rowState <= DataRowState.Added)
				{
					if (rowState != DataRowState.Unchanged)
					{
						if (rowState != DataRowState.Added)
						{
							goto IL_009D;
						}
						bitArray[num3 + 1] = true;
					}
				}
				else if (rowState != DataRowState.Deleted)
				{
					if (rowState != DataRowState.Modified)
					{
						goto IL_009D;
					}
					bitArray[num3] = true;
					num++;
				}
				else
				{
					bitArray[num3] = true;
					bitArray[num3 + 1] = true;
				}
				if (-1 != dataRow.tempRecord)
				{
					bitArray[num3 + 2] = true;
					num2++;
				}
				i++;
				continue;
				IL_009D:
				throw ExceptionBuilder.InvalidRowState(rowState);
			}
			int num4 = count2 + num + num2;
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			if (num4 > 0)
			{
				for (int j = 0; j < count; j++)
				{
					object emptyColumnStore = this.Columns[j].GetEmptyColumnStore(num4);
					arrayList.Add(emptyColumnStore);
					BitArray bitArray2 = new BitArray(num4);
					arrayList2.Add(bitArray2);
				}
			}
			int num5 = 0;
			Hashtable hashtable = new Hashtable();
			Hashtable hashtable2 = new Hashtable();
			for (int k = 0; k < count2; k++)
			{
				int num6 = this.Rows[k].CopyValuesIntoStore(arrayList, arrayList2, num5);
				this.GetRowAndColumnErrors(k, hashtable, hashtable2);
				num5 += num6;
			}
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			info.AddValue(string.Format(invariantCulture, "DataTable_{0}.Rows.Count", new object[] { serIndex }), count2);
			info.AddValue(string.Format(invariantCulture, "DataTable_{0}.Records.Count", new object[] { serIndex }), num4);
			info.AddValue(string.Format(invariantCulture, "DataTable_{0}.RowStates", new object[] { serIndex }), bitArray);
			info.AddValue(string.Format(invariantCulture, "DataTable_{0}.Records", new object[] { serIndex }), arrayList);
			info.AddValue(string.Format(invariantCulture, "DataTable_{0}.NullBits", new object[] { serIndex }), arrayList2);
			info.AddValue(string.Format(invariantCulture, "DataTable_{0}.RowErrors", new object[] { serIndex }), hashtable);
			info.AddValue(string.Format(invariantCulture, "DataTable_{0}.ColumnErrors", new object[] { serIndex }), hashtable2);
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x0006A200 File Offset: 0x00069600
		internal void DeserializeTableData(SerializationInfo info, StreamingContext context, int serIndex)
		{
			bool flag = this.enforceConstraints;
			bool flag2 = this.inDataLoad;
			try
			{
				this.enforceConstraints = false;
				this.inDataLoad = true;
				IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
				int @int = info.GetInt32(string.Format(invariantCulture, "DataTable_{0}.Rows.Count", new object[] { serIndex }));
				int int2 = info.GetInt32(string.Format(invariantCulture, "DataTable_{0}.Records.Count", new object[] { serIndex }));
				BitArray bitArray = (BitArray)info.GetValue(string.Format(invariantCulture, "DataTable_{0}.RowStates", new object[] { serIndex }), typeof(BitArray));
				ArrayList arrayList = (ArrayList)info.GetValue(string.Format(invariantCulture, "DataTable_{0}.Records", new object[] { serIndex }), typeof(ArrayList));
				ArrayList arrayList2 = (ArrayList)info.GetValue(string.Format(invariantCulture, "DataTable_{0}.NullBits", new object[] { serIndex }), typeof(ArrayList));
				Hashtable hashtable = (Hashtable)info.GetValue(string.Format(invariantCulture, "DataTable_{0}.RowErrors", new object[] { serIndex }), typeof(Hashtable));
				hashtable.OnDeserialization(this);
				Hashtable hashtable2 = (Hashtable)info.GetValue(string.Format(invariantCulture, "DataTable_{0}.ColumnErrors", new object[] { serIndex }), typeof(Hashtable));
				hashtable2.OnDeserialization(this);
				if (int2 > 0)
				{
					for (int i = 0; i < this.Columns.Count; i++)
					{
						this.Columns[i].SetStorage(arrayList[i], (BitArray)arrayList2[i]);
					}
					int num = 0;
					DataRow[] array = new DataRow[int2];
					for (int j = 0; j < @int; j++)
					{
						DataRow dataRow = this.NewEmptyRow();
						array[num] = dataRow;
						int num2 = j * 3;
						DataRowState dataRowState = this.ConvertToRowState(bitArray, num2);
						if (dataRowState <= DataRowState.Added)
						{
							if (dataRowState != DataRowState.Unchanged)
							{
								if (dataRowState == DataRowState.Added)
								{
									dataRow.oldRecord = -1;
									dataRow.newRecord = num;
									num++;
								}
							}
							else
							{
								dataRow.oldRecord = num;
								dataRow.newRecord = num;
								num++;
							}
						}
						else if (dataRowState != DataRowState.Deleted)
						{
							if (dataRowState == DataRowState.Modified)
							{
								dataRow.oldRecord = num;
								dataRow.newRecord = num + 1;
								array[num + 1] = dataRow;
								num += 2;
							}
						}
						else
						{
							dataRow.oldRecord = num;
							dataRow.newRecord = -1;
							num++;
						}
						if (bitArray[num2 + 2])
						{
							dataRow.tempRecord = num;
							array[num] = dataRow;
							num++;
						}
						else
						{
							dataRow.tempRecord = -1;
						}
						this.Rows.ArrayAdd(dataRow);
						dataRow.rowID = this.nextRowID;
						this.nextRowID += 1L;
						this.ConvertToRowError(j, hashtable, hashtable2);
					}
					this.recordManager.SetRowCache(array);
					this.ResetIndexes();
				}
			}
			finally
			{
				this.enforceConstraints = flag;
				this.inDataLoad = flag2;
			}
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x0006A510 File Offset: 0x00069910
		private DataRowState ConvertToRowState(BitArray bitStates, int bitIndex)
		{
			bool flag = bitStates[bitIndex];
			bool flag2 = bitStates[bitIndex + 1];
			if (!flag && !flag2)
			{
				return DataRowState.Unchanged;
			}
			if (!flag && flag2)
			{
				return DataRowState.Added;
			}
			if (flag && !flag2)
			{
				return DataRowState.Modified;
			}
			if (flag && flag2)
			{
				return DataRowState.Deleted;
			}
			throw ExceptionBuilder.InvalidRowBitPattern();
		}

		// Token: 0x06000C68 RID: 3176 RVA: 0x0006A558 File Offset: 0x00069958
		internal void GetRowAndColumnErrors(int rowIndex, Hashtable rowErrors, Hashtable colErrors)
		{
			DataRow dataRow = this.Rows[rowIndex];
			if (dataRow.HasErrors)
			{
				rowErrors.Add(rowIndex, dataRow.RowError);
				DataColumn[] columnsInError = dataRow.GetColumnsInError();
				if (columnsInError.Length != 0)
				{
					int[] array = new int[columnsInError.Length];
					string[] array2 = new string[columnsInError.Length];
					for (int i = 0; i < columnsInError.Length; i++)
					{
						array[i] = columnsInError[i].Ordinal;
						array2[i] = dataRow.GetColumnError(columnsInError[i]);
					}
					ArrayList arrayList = new ArrayList();
					arrayList.Add(array);
					arrayList.Add(array2);
					colErrors.Add(rowIndex, arrayList);
				}
			}
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x0006A5FC File Offset: 0x000699FC
		private void ConvertToRowError(int rowIndex, Hashtable rowErrors, Hashtable colErrors)
		{
			DataRow dataRow = this.Rows[rowIndex];
			if (rowErrors.ContainsKey(rowIndex))
			{
				dataRow.RowError = (string)rowErrors[rowIndex];
			}
			if (colErrors.ContainsKey(rowIndex))
			{
				ArrayList arrayList = (ArrayList)colErrors[rowIndex];
				int[] array = (int[])arrayList[0];
				string[] array2 = (string[])arrayList[1];
				for (int i = 0; i < array.Length; i++)
				{
					dataRow.SetColumnError(array[i], array2[i]);
				}
			}
		}

		/// <summary>Indicates whether string comparisons within the table are case-sensitive.</summary>
		/// <returns>
		///   <see langword="true" /> if the comparison is case-sensitive; otherwise <see langword="false" />. The default is set to the parent <see cref="T:System.Data.DataSet" /> object's <see cref="P:System.Data.DataSet.CaseSensitive" /> property, or <see langword="false" /> if the <see cref="T:System.Data.DataTable" /> was created independently of a <see cref="T:System.Data.DataSet" />.</returns>
		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000C6A RID: 3178 RVA: 0x0006A694 File Offset: 0x00069A94
		// (set) Token: 0x06000C6B RID: 3179 RVA: 0x0006A6A8 File Offset: 0x00069AA8
		[ResDescription("DataTableCaseSensitiveDescr")]
		public bool CaseSensitive
		{
			get
			{
				return this._caseSensitive;
			}
			set
			{
				if (this._caseSensitive != value)
				{
					bool caseSensitive = this._caseSensitive;
					bool caseSensitiveUserSet = this._caseSensitiveUserSet;
					this._caseSensitive = value;
					this._caseSensitiveUserSet = true;
					if (this.DataSet != null && !this.DataSet.ValidateCaseConstraint())
					{
						this._caseSensitive = caseSensitive;
						this._caseSensitiveUserSet = caseSensitiveUserSet;
						throw ExceptionBuilder.CannotChangeCaseLocale();
					}
					this.SetCaseSensitiveValue(value, true, true);
				}
				this._caseSensitiveUserSet = true;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000C6C RID: 3180 RVA: 0x0006A714 File Offset: 0x00069B14
		internal bool AreIndexEventsSuspended
		{
			get
			{
				return 0 < this._suspendIndexEvents;
			}
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x0006A72C File Offset: 0x00069B2C
		internal void RestoreIndexEvents(bool forceReset)
		{
			Bid.Trace("<ds.DataTable.RestoreIndexEvents|Info> %d#, %d\n", this.ObjectID, this._suspendIndexEvents);
			if (0 < this._suspendIndexEvents)
			{
				this._suspendIndexEvents--;
				if (this._suspendIndexEvents == 0)
				{
					Exception ex = null;
					this.SetShadowIndexes();
					try
					{
						int count = this.shadowIndexes.Count;
						for (int i = 0; i < count; i++)
						{
							Index index = this.shadowIndexes[i];
							try
							{
								if (forceReset || index.HasRemoteAggregate)
								{
									index.Reset();
								}
								else
								{
									index.FireResetEvent();
								}
							}
							catch (Exception ex2)
							{
								if (!ADP.IsCatchableExceptionType(ex2))
								{
									throw;
								}
								ExceptionBuilder.TraceExceptionWithoutRethrow(ex2);
								if (ex == null)
								{
									ex = ex2;
								}
							}
						}
						if (ex != null)
						{
							throw ex;
						}
					}
					finally
					{
						this.RestoreShadowIndexes();
					}
				}
			}
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x0006A818 File Offset: 0x00069C18
		internal void SuspendIndexEvents()
		{
			Bid.Trace("<ds.DataTable.SuspendIndexEvents|Info> %d#, %d\n", this.ObjectID, this._suspendIndexEvents);
			this._suspendIndexEvents++;
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Data.DataTable" /> is initialized.</summary>
		/// <returns>
		///   <see langword="true" /> to indicate the component has completed initialization; otherwise <see langword="false" />.</returns>
		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000C6F RID: 3183 RVA: 0x0006A84C File Offset: 0x00069C4C
		[Browsable(false)]
		public bool IsInitialized
		{
			get
			{
				return !this.fInitInProgress;
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000C70 RID: 3184 RVA: 0x0006A864 File Offset: 0x00069C64
		private bool IsTypedDataTable
		{
			get
			{
				byte isTypedDataTable = this._isTypedDataTable;
				if (isTypedDataTable != 0)
				{
					return isTypedDataTable == 1;
				}
				this._isTypedDataTable = ((base.GetType() != typeof(DataTable)) ? 1 : 2);
				return 1 == this._isTypedDataTable;
			}
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x0006A8B0 File Offset: 0x00069CB0
		internal bool SetCaseSensitiveValue(bool isCaseSensitive, bool userSet, bool resetIndexes)
		{
			if (userSet || (!this._caseSensitiveUserSet && this._caseSensitive != isCaseSensitive))
			{
				this._caseSensitive = isCaseSensitive;
				if (isCaseSensitive)
				{
					this._compareFlags = CompareOptions.None;
				}
				else
				{
					this._compareFlags = CompareOptions.IgnoreCase | CompareOptions.IgnoreKanaType | CompareOptions.IgnoreWidth;
				}
				if (resetIndexes)
				{
					this.ResetIndexes();
					foreach (object obj in this.Constraints)
					{
						Constraint constraint = (Constraint)obj;
						constraint.CheckConstraint();
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000C72 RID: 3186 RVA: 0x0006A950 File Offset: 0x00069D50
		private void ResetCaseSensitive()
		{
			this.SetCaseSensitiveValue(this.dataSet != null && this.dataSet.CaseSensitive, true, true);
			this._caseSensitiveUserSet = false;
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x0006A984 File Offset: 0x00069D84
		internal bool ShouldSerializeCaseSensitive()
		{
			return this._caseSensitiveUserSet;
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000C74 RID: 3188 RVA: 0x0006A998 File Offset: 0x00069D98
		internal bool SelfNested
		{
			get
			{
				foreach (object obj in this.ParentRelations)
				{
					DataRelation dataRelation = (DataRelation)obj;
					if (dataRelation.Nested && dataRelation.ParentTable == this)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000C75 RID: 3189 RVA: 0x0006AA10 File Offset: 0x00069E10
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal List<Index> LiveIndexes
		{
			get
			{
				if (!this.AreIndexEventsSuspended)
				{
					int num = this.indexes.Count - 1;
					while (0 <= num)
					{
						Index index = this.indexes[num];
						if (index.RefCount <= 1)
						{
							index.RemoveRef();
						}
						num--;
					}
				}
				return this.indexes;
			}
		}

		/// <summary>Gets or sets the serialization format.</summary>
		/// <returns>A <see cref="T:System.Data.SerializationFormat" /> enumeration specifying either <see langword="Binary" /> or <see langword="Xml" /> serialization.</returns>
		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000C76 RID: 3190 RVA: 0x0006AA60 File Offset: 0x00069E60
		// (set) Token: 0x06000C77 RID: 3191 RVA: 0x0006AA74 File Offset: 0x00069E74
		[DefaultValue(SerializationFormat.Xml)]
		public SerializationFormat RemotingFormat
		{
			get
			{
				return this._remotingFormat;
			}
			set
			{
				if (value != SerializationFormat.Binary && value != SerializationFormat.Xml)
				{
					throw ExceptionBuilder.InvalidRemotingFormat(value);
				}
				if (this.DataSet != null && value != this.DataSet.RemotingFormat)
				{
					throw ExceptionBuilder.CanNotSetRemotingFormat();
				}
				this._remotingFormat = value;
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000C78 RID: 3192 RVA: 0x0006AAB4 File Offset: 0x00069EB4
		// (set) Token: 0x06000C79 RID: 3193 RVA: 0x0006AAC8 File Offset: 0x00069EC8
		internal int UKColumnPositionForInference
		{
			get
			{
				return this.ukColumnPositionForInference;
			}
			set
			{
				this.ukColumnPositionForInference = value;
			}
		}

		/// <summary>Gets the collection of child relations for this <see cref="T:System.Data.DataTable" />.</summary>
		/// <returns>A <see cref="T:System.Data.DataRelationCollection" /> that contains the child relations for the table. An empty collection is returned if no <see cref="T:System.Data.DataRelation" /> objects exist.</returns>
		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000C7A RID: 3194 RVA: 0x0006AADC File Offset: 0x00069EDC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[ResDescription("DataTableChildRelationsDescr")]
		[Browsable(false)]
		public DataRelationCollection ChildRelations
		{
			get
			{
				if (this.childRelationsCollection == null)
				{
					this.childRelationsCollection = new DataRelationCollection.DataTableRelationCollection(this, false);
				}
				return this.childRelationsCollection;
			}
		}

		/// <summary>Gets the collection of columns that belong to this table.</summary>
		/// <returns>A <see cref="T:System.Data.DataColumnCollection" /> that contains the collection of <see cref="T:System.Data.DataColumn" /> objects for the table. An empty collection is returned if no <see cref="T:System.Data.DataColumn" /> objects exist.</returns>
		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000C7B RID: 3195 RVA: 0x0006AB04 File Offset: 0x00069F04
		[ResCategory("DataCategory_Data")]
		[ResDescription("DataTableColumnsDescr")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public DataColumnCollection Columns
		{
			get
			{
				return this.columnCollection;
			}
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x0006AB18 File Offset: 0x00069F18
		private void ResetColumns()
		{
			this.Columns.Clear();
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000C7D RID: 3197 RVA: 0x0006AB30 File Offset: 0x00069F30
		private CompareInfo CompareInfo
		{
			get
			{
				if (this._compareInfo == null)
				{
					this._compareInfo = this.Locale.CompareInfo;
				}
				return this._compareInfo;
			}
		}

		/// <summary>Gets the collection of constraints maintained by this table.</summary>
		/// <returns>A <see cref="T:System.Data.ConstraintCollection" /> that contains the collection of <see cref="T:System.Data.Constraint" /> objects for the table. An empty collection is returned if no <see cref="T:System.Data.Constraint" /> objects exist.</returns>
		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000C7E RID: 3198 RVA: 0x0006AB5C File Offset: 0x00069F5C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[ResCategory("DataCategory_Data")]
		[ResDescription("DataTableConstraintsDescr")]
		public ConstraintCollection Constraints
		{
			get
			{
				return this.constraintCollection;
			}
		}

		// Token: 0x06000C7F RID: 3199 RVA: 0x0006AB70 File Offset: 0x00069F70
		private void ResetConstraints()
		{
			this.Constraints.Clear();
		}

		/// <summary>Gets the <see cref="T:System.Data.DataSet" /> to which this table belongs.</summary>
		/// <returns>The <see cref="T:System.Data.DataSet" /> to which this table belongs.</returns>
		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000C80 RID: 3200 RVA: 0x0006AB88 File Offset: 0x00069F88
		[Browsable(false)]
		[ResDescription("DataTableDataSetDescr")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public DataSet DataSet
		{
			get
			{
				return this.dataSet;
			}
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x0006AB9C File Offset: 0x00069F9C
		internal void SetDataSet(DataSet dataSet)
		{
			if (this.dataSet != dataSet)
			{
				this.dataSet = dataSet;
				DataColumnCollection columns = this.Columns;
				for (int i = 0; i < columns.Count; i++)
				{
					columns[i].OnSetDataSet();
				}
				if (this.DataSet != null)
				{
					this.defaultView = null;
				}
				if (dataSet != null)
				{
					this._remotingFormat = dataSet.RemotingFormat;
				}
			}
		}

		/// <summary>Gets a customized view of the table that may include a filtered view, or a cursor position.</summary>
		/// <returns>The <see cref="T:System.Data.DataView" /> associated with the <see cref="T:System.Data.DataTable" />.</returns>
		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000C82 RID: 3202 RVA: 0x0006ABFC File Offset: 0x00069FFC
		[ResDescription("DataTableDefaultViewDescr")]
		[Browsable(false)]
		public DataView DefaultView
		{
			get
			{
				DataView dataView = this.defaultView;
				if (dataView == null)
				{
					if (this.dataSet != null)
					{
						dataView = this.dataSet.DefaultViewManager.CreateDataView(this);
					}
					else
					{
						dataView = new DataView(this, true);
						dataView.SetIndex2("", DataViewRowState.CurrentRows, null, true);
					}
					dataView = Interlocked.CompareExchange<DataView>(ref this.defaultView, dataView, null);
					if (dataView == null)
					{
						dataView = this.defaultView;
					}
				}
				return dataView;
			}
		}

		/// <summary>Gets or sets the expression that returns a value used to represent this table in the user interface. The <see langword="DisplayExpression" /> property lets you display the name of this table in a user interface.</summary>
		/// <returns>A display string.</returns>
		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000C83 RID: 3203 RVA: 0x0006AC60 File Offset: 0x0006A060
		// (set) Token: 0x06000C84 RID: 3204 RVA: 0x0006AC74 File Offset: 0x0006A074
		[ResDescription("DataTableDisplayExpressionDescr")]
		[ResCategory("DataCategory_Data")]
		[DefaultValue("")]
		public string DisplayExpression
		{
			get
			{
				return this.DisplayExpressionInternal;
			}
			set
			{
				if (value != null && value.Length > 0)
				{
					this.displayExpression = new DataExpression(this, value);
					return;
				}
				this.displayExpression = null;
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000C85 RID: 3205 RVA: 0x0006ACA4 File Offset: 0x0006A0A4
		internal string DisplayExpressionInternal
		{
			get
			{
				if (this.displayExpression == null)
				{
					return "";
				}
				return this.displayExpression.Expression;
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000C86 RID: 3206 RVA: 0x0006ACCC File Offset: 0x0006A0CC
		// (set) Token: 0x06000C87 RID: 3207 RVA: 0x0006AD00 File Offset: 0x0006A100
		internal bool EnforceConstraints
		{
			get
			{
				if (this.SuspendEnforceConstraints)
				{
					return false;
				}
				if (this.dataSet != null)
				{
					return this.dataSet.EnforceConstraints;
				}
				return this.enforceConstraints;
			}
			set
			{
				if (this.dataSet == null && this.enforceConstraints != value)
				{
					if (value)
					{
						this.EnableConstraints();
					}
					this.enforceConstraints = value;
				}
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000C88 RID: 3208 RVA: 0x0006AD30 File Offset: 0x0006A130
		// (set) Token: 0x06000C89 RID: 3209 RVA: 0x0006AD44 File Offset: 0x0006A144
		internal bool SuspendEnforceConstraints
		{
			get
			{
				return this._suspendEnforceConstraints;
			}
			set
			{
				this._suspendEnforceConstraints = value;
			}
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x0006AD58 File Offset: 0x0006A158
		internal void EnableConstraints()
		{
			bool flag = false;
			foreach (object obj in this.Constraints)
			{
				Constraint constraint = (Constraint)obj;
				if (constraint is UniqueConstraint)
				{
					flag |= constraint.IsConstraintViolated();
				}
			}
			foreach (object obj2 in this.Columns)
			{
				DataColumn dataColumn = (DataColumn)obj2;
				if (!dataColumn.AllowDBNull)
				{
					flag |= dataColumn.IsNotAllowDBNullViolated();
				}
				if (dataColumn.MaxLength >= 0)
				{
					flag |= dataColumn.IsMaxLengthViolated();
				}
			}
			if (flag)
			{
				this.EnforceConstraints = false;
				throw ExceptionBuilder.EnforceConstraint();
			}
		}

		/// <summary>Gets the collection of customized user information.</summary>
		/// <returns>A <see cref="T:System.Data.PropertyCollection" /> that contains custom user information.</returns>
		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000C8B RID: 3211 RVA: 0x0006AE50 File Offset: 0x0006A250
		[Browsable(false)]
		[ResDescription("ExtendedPropertiesDescr")]
		[ResCategory("DataCategory_Data")]
		public PropertyCollection ExtendedProperties
		{
			get
			{
				if (this.extendedProperties == null)
				{
					this.extendedProperties = new PropertyCollection();
				}
				return this.extendedProperties;
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000C8C RID: 3212 RVA: 0x0006AE78 File Offset: 0x0006A278
		internal IFormatProvider FormatProvider
		{
			get
			{
				if (this._formatProvider == null)
				{
					CultureInfo cultureInfo = this.Locale;
					if (cultureInfo.IsNeutralCulture)
					{
						cultureInfo = CultureInfo.InvariantCulture;
					}
					this._formatProvider = cultureInfo;
				}
				return this._formatProvider;
			}
		}

		/// <summary>Gets a value indicating whether there are errors in any of the rows in any of the tables of the <see cref="T:System.Data.DataSet" /> to which the table belongs.</summary>
		/// <returns>
		///   <see langword="true" /> if errors exist; otherwise <see langword="false" />.</returns>
		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000C8D RID: 3213 RVA: 0x0006AEB0 File Offset: 0x0006A2B0
		[Browsable(false)]
		[ResDescription("DataTableHasErrorsDescr")]
		public bool HasErrors
		{
			get
			{
				for (int i = 0; i < this.Rows.Count; i++)
				{
					if (this.Rows[i].HasErrors)
					{
						return true;
					}
				}
				return false;
			}
		}

		/// <summary>Gets or sets the locale information used to compare strings within the table.</summary>
		/// <returns>A <see cref="T:System.Globalization.CultureInfo" /> that contains data about the user's machine locale. The default is the <see cref="T:System.Data.DataSet" /> object's <see cref="T:System.Globalization.CultureInfo" /> (returned by the <see cref="P:System.Data.DataSet.Locale" /> property) to which the <see cref="T:System.Data.DataTable" /> belongs; if the table doesn't belong to a <see cref="T:System.Data.DataSet" />, the default is the current system <see cref="T:System.Globalization.CultureInfo" />.</returns>
		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000C8E RID: 3214 RVA: 0x0006AEEC File Offset: 0x0006A2EC
		// (set) Token: 0x06000C8F RID: 3215 RVA: 0x0006AF00 File Offset: 0x0006A300
		[ResDescription("DataTableLocaleDescr")]
		public CultureInfo Locale
		{
			get
			{
				return this._culture;
			}
			set
			{
				IntPtr intPtr;
				Bid.ScopeEnter(out intPtr, "<ds.DataTable.set_Locale|API> %d#\n", this.ObjectID);
				try
				{
					bool flag = true;
					if (value == null)
					{
						flag = false;
						value = ((this.dataSet != null) ? this.dataSet.Locale : this._culture);
					}
					if (this._culture != value && !this._culture.Equals(value))
					{
						bool flag2 = false;
						bool flag3 = false;
						CultureInfo culture = this._culture;
						bool cultureUserSet = this._cultureUserSet;
						try
						{
							this._cultureUserSet = true;
							this.SetLocaleValue(value, true, false);
							if (this.DataSet == null || this.DataSet.ValidateLocaleConstraint())
							{
								flag2 = false;
								this.SetLocaleValue(value, true, true);
								flag2 = true;
							}
						}
						catch
						{
							flag3 = true;
							throw;
						}
						finally
						{
							if (!flag2)
							{
								try
								{
									this.SetLocaleValue(culture, true, true);
								}
								catch (Exception ex)
								{
									if (!ADP.IsCatchableExceptionType(ex))
									{
										throw;
									}
									ADP.TraceExceptionWithoutRethrow(ex);
								}
								this._cultureUserSet = cultureUserSet;
								if (!flag3)
								{
									throw ExceptionBuilder.CannotChangeCaseLocale(null);
								}
							}
						}
						this.SetLocaleValue(value, true, true);
					}
					this._cultureUserSet = flag;
				}
				finally
				{
					Bid.ScopeLeave(ref intPtr);
				}
			}
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x0006B068 File Offset: 0x0006A468
		internal bool SetLocaleValue(CultureInfo culture, bool userSet, bool resetIndexes)
		{
			if (userSet || resetIndexes || (!this._cultureUserSet && !this._culture.Equals(culture)))
			{
				this._culture = culture;
				this._compareInfo = null;
				this._formatProvider = null;
				this._hashCodeProvider = null;
				foreach (object obj in this.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					dataColumn._hashCode = this.GetSpecialHashCode(dataColumn.ColumnName);
				}
				if (resetIndexes)
				{
					this.ResetIndexes();
					foreach (object obj2 in this.Constraints)
					{
						Constraint constraint = (Constraint)obj2;
						constraint.CheckConstraint();
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x0006B178 File Offset: 0x0006A578
		internal bool ShouldSerializeLocale()
		{
			return this._cultureUserSet;
		}

		/// <summary>Gets or sets the initial starting size for this table.</summary>
		/// <returns>The initial starting size in rows of this table. The default is 50.</returns>
		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000C92 RID: 3218 RVA: 0x0006B18C File Offset: 0x0006A58C
		// (set) Token: 0x06000C93 RID: 3219 RVA: 0x0006B1A4 File Offset: 0x0006A5A4
		[ResDescription("DataTableMinimumCapacityDescr")]
		[ResCategory("DataCategory_Data")]
		[DefaultValue(50)]
		public int MinimumCapacity
		{
			get
			{
				return this.recordManager.MinimumCapacity;
			}
			set
			{
				if (value != this.recordManager.MinimumCapacity)
				{
					this.recordManager.MinimumCapacity = value;
				}
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000C94 RID: 3220 RVA: 0x0006B1CC File Offset: 0x0006A5CC
		internal int RecordCapacity
		{
			get
			{
				return this.recordManager.RecordCapacity;
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000C95 RID: 3221 RVA: 0x0006B1E4 File Offset: 0x0006A5E4
		// (set) Token: 0x06000C96 RID: 3222 RVA: 0x0006B1F8 File Offset: 0x0006A5F8
		internal int ElementColumnCount
		{
			get
			{
				return this.elementColumnCount;
			}
			set
			{
				if (value > 0 && this.xmlText != null)
				{
					throw ExceptionBuilder.TableCannotAddToSimpleContent();
				}
				this.elementColumnCount = value;
			}
		}

		/// <summary>Gets the collection of parent relations for this <see cref="T:System.Data.DataTable" />.</summary>
		/// <returns>A <see cref="T:System.Data.DataRelationCollection" /> that contains the parent relations for the table. An empty collection is returned if no <see cref="T:System.Data.DataRelation" /> objects exist.</returns>
		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000C97 RID: 3223 RVA: 0x0006B220 File Offset: 0x0006A620
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[ResDescription("DataTableParentRelationsDescr")]
		public DataRelationCollection ParentRelations
		{
			get
			{
				if (this.parentRelationsCollection == null)
				{
					this.parentRelationsCollection = new DataRelationCollection.DataTableRelationCollection(this, true);
				}
				return this.parentRelationsCollection;
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000C98 RID: 3224 RVA: 0x0006B248 File Offset: 0x0006A648
		// (set) Token: 0x06000C99 RID: 3225 RVA: 0x0006B25C File Offset: 0x0006A65C
		internal bool MergingData
		{
			get
			{
				return this.mergingData;
			}
			set
			{
				this.mergingData = value;
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000C9A RID: 3226 RVA: 0x0006B270 File Offset: 0x0006A670
		internal DataRelation[] NestedParentRelations
		{
			get
			{
				return this._nestedParentRelations;
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000C9B RID: 3227 RVA: 0x0006B284 File Offset: 0x0006A684
		internal bool SchemaLoading
		{
			get
			{
				return this.schemaLoading;
			}
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x0006B298 File Offset: 0x0006A698
		internal void CacheNestedParent()
		{
			this._nestedParentRelations = this.FindNestedParentRelations();
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x0006B2B4 File Offset: 0x0006A6B4
		private DataRelation[] FindNestedParentRelations()
		{
			List<DataRelation> list = null;
			foreach (object obj in this.ParentRelations)
			{
				DataRelation dataRelation = (DataRelation)obj;
				if (dataRelation.Nested)
				{
					if (list == null)
					{
						list = new List<DataRelation>();
					}
					list.Add(dataRelation);
				}
			}
			if (list == null || list.Count == 0)
			{
				return DataTable.EmptyArrayDataRelation;
			}
			return list.ToArray();
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000C9E RID: 3230 RVA: 0x0006B344 File Offset: 0x0006A744
		internal int NestedParentsCount
		{
			get
			{
				int num = 0;
				foreach (object obj in this.ParentRelations)
				{
					DataRelation dataRelation = (DataRelation)obj;
					if (dataRelation.Nested)
					{
						num++;
					}
				}
				return num;
			}
		}

		/// <summary>Gets or sets an array of columns that function as primary keys for the data table.</summary>
		/// <returns>An array of <see cref="T:System.Data.DataColumn" /> objects.</returns>
		/// <exception cref="T:System.Data.DataException">The key is a foreign key.</exception>
		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000C9F RID: 3231 RVA: 0x0006B3B4 File Offset: 0x0006A7B4
		// (set) Token: 0x06000CA0 RID: 3232 RVA: 0x0006B3E0 File Offset: 0x0006A7E0
		[TypeConverter(typeof(PrimaryKeyTypeConverter))]
		[ResCategory("DataCategory_Data")]
		[Editor("Microsoft.VSDesigner.Data.Design.PrimaryKeyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[ResDescription("DataTablePrimaryKeyDescr")]
		public DataColumn[] PrimaryKey
		{
			get
			{
				UniqueConstraint uniqueConstraint = this.primaryKey;
				if (uniqueConstraint != null)
				{
					return uniqueConstraint.Key.ToArray();
				}
				return DataTable.zeroColumns;
			}
			set
			{
				UniqueConstraint uniqueConstraint = null;
				if (this.fInitInProgress && value != null)
				{
					this.delayedSetPrimaryKey = value;
					return;
				}
				if (value != null && value.Length != 0)
				{
					int num = 0;
					int num2 = 0;
					while (num2 < value.Length && value[num2] != null)
					{
						num++;
						num2++;
					}
					if (num != 0)
					{
						DataColumn[] array = value;
						if (num != value.Length)
						{
							array = new DataColumn[num];
							for (int i = 0; i < num; i++)
							{
								array[i] = value[i];
							}
						}
						uniqueConstraint = new UniqueConstraint(array);
						if (uniqueConstraint.Table != this)
						{
							throw ExceptionBuilder.TableForeignPrimaryKey();
						}
					}
				}
				if (uniqueConstraint == this.primaryKey || (uniqueConstraint != null && uniqueConstraint.Equals(this.primaryKey)))
				{
					return;
				}
				UniqueConstraint uniqueConstraint2;
				if ((uniqueConstraint2 = (UniqueConstraint)this.Constraints.FindConstraint(uniqueConstraint)) != null)
				{
					uniqueConstraint.ColumnsReference.CopyTo(uniqueConstraint2.Key.ColumnsReference, 0);
					uniqueConstraint = uniqueConstraint2;
				}
				UniqueConstraint uniqueConstraint3 = this.primaryKey;
				this.primaryKey = null;
				if (uniqueConstraint3 != null)
				{
					uniqueConstraint3.ConstraintIndex.RemoveRef();
					if (this.loadIndex != null)
					{
						this.loadIndex.RemoveRef();
						this.loadIndex = null;
					}
					if (this.loadIndexwithOriginalAdded != null)
					{
						this.loadIndexwithOriginalAdded.RemoveRef();
						this.loadIndexwithOriginalAdded = null;
					}
					if (this.loadIndexwithCurrentDeleted != null)
					{
						this.loadIndexwithCurrentDeleted.RemoveRef();
						this.loadIndexwithCurrentDeleted = null;
					}
					this.Constraints.Remove(uniqueConstraint3);
				}
				if (uniqueConstraint != null && uniqueConstraint2 == null)
				{
					this.Constraints.Add(uniqueConstraint);
				}
				this.primaryKey = uniqueConstraint;
				this._primaryIndex = ((uniqueConstraint != null) ? uniqueConstraint.Key.GetIndexDesc() : DataTable.zeroIndexField);
				if (this.primaryKey != null)
				{
					uniqueConstraint.ConstraintIndex.AddRef();
					for (int j = 0; j < uniqueConstraint.ColumnsReference.Length; j++)
					{
						uniqueConstraint.ColumnsReference[j].AllowDBNull = false;
					}
				}
			}
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x0006B5A4 File Offset: 0x0006A9A4
		private bool ShouldSerializePrimaryKey()
		{
			return this.primaryKey != null;
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x0006B5BC File Offset: 0x0006A9BC
		private void ResetPrimaryKey()
		{
			this.PrimaryKey = null;
		}

		/// <summary>Gets the collection of rows that belong to this table.</summary>
		/// <returns>A <see cref="T:System.Data.DataRowCollection" /> that contains <see cref="T:System.Data.DataRow" /> objects; otherwise a null value if no <see cref="T:System.Data.DataRow" /> objects exist.</returns>
		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000CA3 RID: 3235 RVA: 0x0006B5D0 File Offset: 0x0006A9D0
		[ResDescription("DataTableRowsDescr")]
		[Browsable(false)]
		public DataRowCollection Rows
		{
			get
			{
				return this.rowCollection;
			}
		}

		/// <summary>Gets or sets the name of the <see cref="T:System.Data.DataTable" />.</summary>
		/// <returns>The name of the <see cref="T:System.Data.DataTable" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <see langword="null" /> or empty string ("") is passed in and this table belongs to a collection.</exception>
		/// <exception cref="T:System.Data.DuplicateNameException">The table belongs to a collection that already has a table with the same name. (Comparison is case-sensitive).</exception>
		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000CA4 RID: 3236 RVA: 0x0006B5E4 File Offset: 0x0006A9E4
		// (set) Token: 0x06000CA5 RID: 3237 RVA: 0x0006B5F8 File Offset: 0x0006A9F8
		[RefreshProperties(RefreshProperties.All)]
		[ResCategory("DataCategory_Data")]
		[ResDescription("DataTableTableNameDescr")]
		[DefaultValue("")]
		public string TableName
		{
			get
			{
				return this.tableName;
			}
			set
			{
				IntPtr intPtr;
				Bid.ScopeEnter(out intPtr, "<ds.DataTable.set_TableName|API> %d#, value='%ls'\n", this.ObjectID, value);
				try
				{
					if (value == null)
					{
						value = "";
					}
					CultureInfo locale = this.Locale;
					if (string.Compare(this.tableName, value, true, locale) != 0)
					{
						if (this.dataSet != null)
						{
							if (value.Length == 0)
							{
								throw ExceptionBuilder.NoTableName();
							}
							if (string.Compare(value, this.dataSet.DataSetName, true, this.dataSet.Locale) == 0 && !this.fNestedInDataset)
							{
								throw ExceptionBuilder.DatasetConflictingName(this.dataSet.DataSetName);
							}
							DataRelation[] nestedParentRelations = this.NestedParentRelations;
							if (nestedParentRelations.Length == 0)
							{
								this.dataSet.Tables.RegisterName(value, this.Namespace);
							}
							else
							{
								foreach (DataRelation dataRelation in nestedParentRelations)
								{
									if (!dataRelation.ParentTable.Columns.CanRegisterName(value))
									{
										throw ExceptionBuilder.CannotAddDuplicate2(value);
									}
								}
								this.dataSet.Tables.RegisterName(value, this.Namespace);
								foreach (DataRelation dataRelation2 in nestedParentRelations)
								{
									dataRelation2.ParentTable.Columns.RegisterColumnName(value, null);
									dataRelation2.ParentTable.Columns.UnregisterName(this.TableName);
								}
							}
							if (this.tableName.Length != 0)
							{
								this.dataSet.Tables.UnregisterName(this.tableName);
							}
						}
						this.RaisePropertyChanging("TableName");
						this.tableName = value;
						this.encodedTableName = null;
					}
					else if (string.Compare(this.tableName, value, false, locale) != 0)
					{
						this.RaisePropertyChanging("TableName");
						this.tableName = value;
						this.encodedTableName = null;
					}
				}
				finally
				{
					Bid.ScopeLeave(ref intPtr);
				}
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000CA6 RID: 3238 RVA: 0x0006B7D0 File Offset: 0x0006ABD0
		internal string EncodedTableName
		{
			get
			{
				string text = this.encodedTableName;
				if (text == null)
				{
					text = XmlConvert.EncodeLocalName(this.TableName);
					this.encodedTableName = text;
				}
				return text;
			}
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x0006B7FC File Offset: 0x0006ABFC
		private string GetInheritedNamespace(List<DataTable> visitedTables)
		{
			DataRelation[] nestedParentRelations = this.NestedParentRelations;
			if (nestedParentRelations.Length != 0)
			{
				foreach (DataRelation dataRelation in nestedParentRelations)
				{
					if (dataRelation.ParentTable.tableNamespace != null)
					{
						return dataRelation.ParentTable.tableNamespace;
					}
				}
				int num = 0;
				while (num < nestedParentRelations.Length && (nestedParentRelations[num].ParentTable == this || visitedTables.Contains(nestedParentRelations[num].ParentTable)))
				{
					num++;
				}
				if (num < nestedParentRelations.Length)
				{
					DataTable parentTable = nestedParentRelations[num].ParentTable;
					if (!visitedTables.Contains(parentTable))
					{
						visitedTables.Add(parentTable);
					}
					return parentTable.GetInheritedNamespace(visitedTables);
				}
			}
			if (this.DataSet != null)
			{
				return this.DataSet.Namespace;
			}
			return string.Empty;
		}

		/// <summary>Gets or sets the namespace for the XML representation of the data stored in the <see cref="T:System.Data.DataTable" />.</summary>
		/// <returns>The namespace of the <see cref="T:System.Data.DataTable" />.</returns>
		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000CA8 RID: 3240 RVA: 0x0006B8B0 File Offset: 0x0006ACB0
		// (set) Token: 0x06000CA9 RID: 3241 RVA: 0x0006B8D8 File Offset: 0x0006ACD8
		[ResDescription("DataTableNamespaceDescr")]
		[ResCategory("DataCategory_Data")]
		public string Namespace
		{
			get
			{
				if (this.tableNamespace == null)
				{
					return this.GetInheritedNamespace(new List<DataTable>());
				}
				return this.tableNamespace;
			}
			set
			{
				IntPtr intPtr;
				Bid.ScopeEnter(out intPtr, "<ds.DataTable.set_Namespace|API> %d#, value='%ls'\n", this.ObjectID, value);
				try
				{
					if (value != this.tableNamespace)
					{
						if (this.dataSet != null)
						{
							string text = ((value == null) ? this.GetInheritedNamespace(new List<DataTable>()) : value);
							if (text != this.Namespace)
							{
								if (this.dataSet.Tables.Contains(this.TableName, text, true, true))
								{
									throw ExceptionBuilder.DuplicateTableName2(this.TableName, text);
								}
								this.CheckCascadingNamespaceConflict(text);
							}
						}
						this.CheckNamespaceValidityForNestedRelations(value);
						this.DoRaiseNamespaceChange();
					}
					this.tableNamespace = value;
				}
				finally
				{
					Bid.ScopeLeave(ref intPtr);
				}
			}
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x0006B998 File Offset: 0x0006AD98
		internal bool IsNamespaceInherited()
		{
			return this.tableNamespace == null;
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x0006B9B0 File Offset: 0x0006ADB0
		internal void CheckCascadingNamespaceConflict(string realNamespace)
		{
			foreach (object obj in this.ChildRelations)
			{
				DataRelation dataRelation = (DataRelation)obj;
				if (dataRelation.Nested && dataRelation.ChildTable != this && dataRelation.ChildTable.tableNamespace == null)
				{
					DataTable childTable = dataRelation.ChildTable;
					if (this.dataSet.Tables.Contains(childTable.TableName, realNamespace, false, true))
					{
						throw ExceptionBuilder.DuplicateTableName2(this.TableName, realNamespace);
					}
					childTable.CheckCascadingNamespaceConflict(realNamespace);
				}
			}
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x0006BA64 File Offset: 0x0006AE64
		internal void CheckNamespaceValidityForNestedRelations(string realNamespace)
		{
			foreach (object obj in this.ChildRelations)
			{
				DataRelation dataRelation = (DataRelation)obj;
				if (dataRelation.Nested)
				{
					if (realNamespace != null)
					{
						dataRelation.ChildTable.CheckNamespaceValidityForNestedParentRelations(realNamespace, this);
					}
					else
					{
						dataRelation.ChildTable.CheckNamespaceValidityForNestedParentRelations(this.GetInheritedNamespace(new List<DataTable>()), this);
					}
				}
			}
			if (realNamespace == null)
			{
				this.CheckNamespaceValidityForNestedParentRelations(this.GetInheritedNamespace(new List<DataTable>()), this);
			}
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x0006BB08 File Offset: 0x0006AF08
		internal void CheckNamespaceValidityForNestedParentRelations(string ns, DataTable parentTable)
		{
			foreach (object obj in this.ParentRelations)
			{
				DataRelation dataRelation = (DataRelation)obj;
				if (dataRelation.Nested && dataRelation.ParentTable != parentTable && dataRelation.ParentTable.Namespace != ns)
				{
					throw ExceptionBuilder.InValidNestedRelation(this.TableName);
				}
			}
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x0006BB98 File Offset: 0x0006AF98
		internal void DoRaiseNamespaceChange()
		{
			this.RaisePropertyChanging("Namespace");
			foreach (object obj in this.Columns)
			{
				DataColumn dataColumn = (DataColumn)obj;
				if (dataColumn._columnUri == null)
				{
					dataColumn.RaisePropertyChanging("Namespace");
				}
			}
			foreach (object obj2 in this.ChildRelations)
			{
				DataRelation dataRelation = (DataRelation)obj2;
				if (dataRelation.Nested && dataRelation.ChildTable != this)
				{
					DataTable childTable = dataRelation.ChildTable;
					dataRelation.ChildTable.DoRaiseNamespaceChange();
				}
			}
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x0006BC88 File Offset: 0x0006B088
		private bool ShouldSerializeNamespace()
		{
			return this.tableNamespace != null;
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x0006BCA0 File Offset: 0x0006B0A0
		private void ResetNamespace()
		{
			this.Namespace = null;
		}

		/// <summary>Begins the initialization of a <see cref="T:System.Data.DataTable" /> that is used on a form or used by another component. The initialization occurs at run time.</summary>
		// Token: 0x06000CB1 RID: 3249 RVA: 0x0006BCB4 File Offset: 0x0006B0B4
		public virtual void BeginInit()
		{
			this.fInitInProgress = true;
		}

		/// <summary>Ends the initialization of a <see cref="T:System.Data.DataTable" /> that is used on a form or used by another component. The initialization occurs at run time.</summary>
		// Token: 0x06000CB2 RID: 3250 RVA: 0x0006BCC8 File Offset: 0x0006B0C8
		public virtual void EndInit()
		{
			if (this.dataSet == null || !this.dataSet.fInitInProgress)
			{
				this.Columns.FinishInitCollection();
				this.Constraints.FinishInitConstraints();
				foreach (object obj in this.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					if (dataColumn.Computed)
					{
						dataColumn.Expression = dataColumn.Expression;
					}
				}
			}
			this.fInitInProgress = false;
			if (this.delayedSetPrimaryKey != null)
			{
				this.PrimaryKey = this.delayedSetPrimaryKey;
				this.delayedSetPrimaryKey = null;
			}
			if (this.delayedViews.Count > 0)
			{
				foreach (DataView dataView in this.delayedViews)
				{
					dataView.EndInit();
				}
				this.delayedViews.Clear();
			}
			this.OnInitialized();
		}

		/// <summary>Gets or sets the namespace for the XML representation of the data stored in the <see cref="T:System.Data.DataTable" />.</summary>
		/// <returns>The prefix of the <see cref="T:System.Data.DataTable" />.</returns>
		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000CB3 RID: 3251 RVA: 0x0006BDF4 File Offset: 0x0006B1F4
		// (set) Token: 0x06000CB4 RID: 3252 RVA: 0x0006BE08 File Offset: 0x0006B208
		[DefaultValue("")]
		[ResDescription("DataTablePrefixDescr")]
		[ResCategory("DataCategory_Data")]
		public string Prefix
		{
			get
			{
				return this.tablePrefix;
			}
			set
			{
				if (value == null)
				{
					value = "";
				}
				Bid.Trace("<ds.DataTable.set_Prefix|API> %d#, value='%ls'\n", this.ObjectID, value);
				if (XmlConvert.DecodeName(value) == value && XmlConvert.EncodeName(value) != value)
				{
					throw ExceptionBuilder.InvalidPrefix(value);
				}
				this.tablePrefix = value;
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000CB5 RID: 3253 RVA: 0x0006BE5C File Offset: 0x0006B25C
		// (set) Token: 0x06000CB6 RID: 3254 RVA: 0x0006BE70 File Offset: 0x0006B270
		internal DataColumn XmlText
		{
			get
			{
				return this.xmlText;
			}
			set
			{
				if (this.xmlText != value)
				{
					if (this.xmlText != null)
					{
						if (value != null)
						{
							throw ExceptionBuilder.MultipleTextOnlyColumns();
						}
						this.Columns.Remove(this.xmlText);
					}
					else if (value != this.Columns[value.ColumnName])
					{
						this.Columns.Add(value);
					}
					this.xmlText = value;
				}
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000CB7 RID: 3255 RVA: 0x0006BED4 File Offset: 0x0006B2D4
		// (set) Token: 0x06000CB8 RID: 3256 RVA: 0x0006BEE8 File Offset: 0x0006B2E8
		internal decimal MaxOccurs
		{
			get
			{
				return this.maxOccurs;
			}
			set
			{
				this.maxOccurs = value;
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000CB9 RID: 3257 RVA: 0x0006BEFC File Offset: 0x0006B2FC
		// (set) Token: 0x06000CBA RID: 3258 RVA: 0x0006BF10 File Offset: 0x0006B310
		internal decimal MinOccurs
		{
			get
			{
				return this.minOccurs;
			}
			set
			{
				this.minOccurs = value;
			}
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x0006BF24 File Offset: 0x0006B324
		internal void SetKeyValues(DataKey key, object[] keyValues, int record)
		{
			for (int i = 0; i < keyValues.Length; i++)
			{
				key.ColumnsReference[i][record] = keyValues[i];
			}
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x0006BF54 File Offset: 0x0006B354
		internal DataRow FindByIndex(Index ndx, object[] key)
		{
			Range range = ndx.FindRecords(key);
			if (range.IsNull)
			{
				return null;
			}
			return this.recordManager[ndx.GetRecord(range.Min)];
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x0006BF8C File Offset: 0x0006B38C
		internal DataRow FindMergeTarget(DataRow row, DataKey key, Index ndx)
		{
			DataRow dataRow = null;
			if (key.HasValue)
			{
				int num = ((row.oldRecord == -1) ? row.newRecord : row.oldRecord);
				object[] keyValues = key.GetKeyValues(num);
				dataRow = this.FindByIndex(ndx, keyValues);
			}
			return dataRow;
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x0006BFD0 File Offset: 0x0006B3D0
		private void SetMergeRecords(DataRow row, int newRecord, int oldRecord, DataRowAction action)
		{
			if (newRecord != -1)
			{
				this.SetNewRecord(row, newRecord, action, true, true, false);
				this.SetOldRecord(row, oldRecord);
				return;
			}
			this.SetOldRecord(row, oldRecord);
			if (row.newRecord != -1)
			{
				this.SetNewRecord(row, newRecord, action, true, true, false);
			}
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x0006C018 File Offset: 0x0006B418
		internal DataRow MergeRow(DataRow row, DataRow targetRow, bool preserveChanges, Index idxSearch)
		{
			if (targetRow == null)
			{
				targetRow = this.NewEmptyRow();
				targetRow.oldRecord = this.recordManager.ImportRecord(row.Table, row.oldRecord);
				targetRow.newRecord = targetRow.oldRecord;
				if (row.oldRecord != row.newRecord)
				{
					targetRow.newRecord = this.recordManager.ImportRecord(row.Table, row.newRecord);
				}
				this.InsertRow(targetRow, -1L);
			}
			else
			{
				int tempRecord = targetRow.tempRecord;
				targetRow.tempRecord = -1;
				try
				{
					DataRowState rowState = targetRow.RowState;
					int num = ((rowState == DataRowState.Added) ? targetRow.newRecord : targetRow.oldRecord);
					if (targetRow.RowState == DataRowState.Unchanged && row.RowState == DataRowState.Unchanged)
					{
						int num2 = targetRow.oldRecord;
						int num3 = (preserveChanges ? this.recordManager.CopyRecord(this, num2, -1) : targetRow.newRecord);
						num2 = this.recordManager.CopyRecord(row.Table, row.oldRecord, targetRow.oldRecord);
						this.SetMergeRecords(targetRow, num3, num2, DataRowAction.Change);
					}
					else if (row.newRecord == -1)
					{
						int num2 = targetRow.oldRecord;
						int num3;
						if (preserveChanges)
						{
							num3 = ((targetRow.RowState == DataRowState.Unchanged) ? this.recordManager.CopyRecord(this, num2, -1) : targetRow.newRecord);
						}
						else
						{
							num3 = -1;
						}
						num2 = this.recordManager.CopyRecord(row.Table, row.oldRecord, num2);
						if (num != ((rowState == DataRowState.Added) ? num3 : num2))
						{
							this.SetMergeRecords(targetRow, num3, num2, (num3 == -1) ? DataRowAction.Delete : DataRowAction.Change);
							idxSearch.Reset();
							int num4 = ((rowState == DataRowState.Added) ? num3 : num2);
						}
						else
						{
							this.SetMergeRecords(targetRow, num3, num2, (num3 == -1) ? DataRowAction.Delete : DataRowAction.Change);
						}
					}
					else
					{
						int num2 = targetRow.oldRecord;
						int num3 = targetRow.newRecord;
						if (targetRow.RowState == DataRowState.Unchanged)
						{
							num3 = this.recordManager.CopyRecord(this, num2, -1);
						}
						num2 = this.recordManager.CopyRecord(row.Table, row.oldRecord, num2);
						if (!preserveChanges)
						{
							num3 = this.recordManager.CopyRecord(row.Table, row.newRecord, num3);
						}
						this.SetMergeRecords(targetRow, num3, num2, DataRowAction.Change);
					}
					if (rowState == DataRowState.Added && targetRow.oldRecord != -1)
					{
						idxSearch.Reset();
					}
				}
				finally
				{
					targetRow.tempRecord = tempRecord;
				}
			}
			if (row.HasErrors)
			{
				if (targetRow.RowError.Length == 0)
				{
					targetRow.RowError = row.RowError;
				}
				else
				{
					DataRow dataRow = targetRow;
					dataRow.RowError = dataRow.RowError + " ]:[ " + row.RowError;
				}
				DataColumn[] columnsInError = row.GetColumnsInError();
				for (int i = 0; i < columnsInError.Length; i++)
				{
					DataColumn dataColumn = targetRow.Table.Columns[columnsInError[i].ColumnName];
					targetRow.SetColumnError(dataColumn, row.GetColumnError(columnsInError[i]));
				}
			}
			else if (!preserveChanges)
			{
				targetRow.ClearErrors();
			}
			return targetRow;
		}

		/// <summary>Commits all the changes made to this table since the last time <see cref="M:System.Data.DataTable.AcceptChanges" /> was called.</summary>
		// Token: 0x06000CC0 RID: 3264 RVA: 0x0006C2EC File Offset: 0x0006B6EC
		public void AcceptChanges()
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<ds.DataTable.AcceptChanges|API> %d#\n", this.ObjectID);
			try
			{
				DataRow[] array = new DataRow[this.Rows.Count];
				this.Rows.CopyTo(array, 0);
				this.SuspendIndexEvents();
				try
				{
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i].rowID != -1L)
						{
							array[i].AcceptChanges();
						}
					}
				}
				finally
				{
					this.RestoreIndexEvents(false);
				}
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		/// <summary>Creates a new instance of <see cref="T:System.Data.DataTable" />.</summary>
		/// <returns>The new expression.</returns>
		// Token: 0x06000CC1 RID: 3265 RVA: 0x0006C39C File Offset: 0x0006B79C
		[MethodImpl(MethodImplOptions.NoInlining)]
		protected virtual DataTable CreateInstance()
		{
			return (DataTable)Activator.CreateInstance(base.GetType(), true);
		}

		/// <summary>Clones the structure of the <see cref="T:System.Data.DataTable" />, including all <see cref="T:System.Data.DataTable" /> schemas and constraints.</summary>
		/// <returns>A new <see cref="T:System.Data.DataTable" /> with the same schema as the current <see cref="T:System.Data.DataTable" />.</returns>
		// Token: 0x06000CC2 RID: 3266 RVA: 0x0006C3BC File Offset: 0x0006B7BC
		public virtual DataTable Clone()
		{
			return this.Clone(null);
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x0006C3D0 File Offset: 0x0006B7D0
		internal DataTable Clone(DataSet cloneDS)
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<ds.DataTable.Clone|INFO> %d#, cloneDS=%d\n", this.ObjectID, (cloneDS != null) ? cloneDS.ObjectID : 0);
			DataTable dataTable2;
			try
			{
				DataTable dataTable = this.CreateInstance();
				if (dataTable.Columns.Count > 0)
				{
					dataTable.Reset();
				}
				dataTable2 = this.CloneTo(dataTable, cloneDS, false);
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
			return dataTable2;
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x0006C448 File Offset: 0x0006B848
		private DataTable IncrementalCloneTo(DataTable sourceTable, DataTable targetTable)
		{
			foreach (object obj in sourceTable.Columns)
			{
				DataColumn dataColumn = (DataColumn)obj;
				if (targetTable.Columns[dataColumn.ColumnName] == null)
				{
					targetTable.Columns.Add(dataColumn.Clone());
				}
			}
			return targetTable;
		}

		// Token: 0x06000CC5 RID: 3269 RVA: 0x0006C4CC File Offset: 0x0006B8CC
		private DataTable CloneHierarchy(DataTable sourceTable, DataSet ds, Hashtable visitedMap)
		{
			if (visitedMap == null)
			{
				visitedMap = new Hashtable();
			}
			if (visitedMap.Contains(sourceTable))
			{
				return (DataTable)visitedMap[sourceTable];
			}
			DataTable dataTable = ds.Tables[sourceTable.TableName, sourceTable.Namespace];
			if (dataTable != null && dataTable.Columns.Count > 0)
			{
				dataTable = this.IncrementalCloneTo(sourceTable, dataTable);
			}
			else
			{
				if (dataTable == null)
				{
					dataTable = new DataTable();
					ds.Tables.Add(dataTable);
				}
				dataTable = sourceTable.CloneTo(dataTable, ds, true);
			}
			visitedMap[sourceTable] = dataTable;
			foreach (object obj in sourceTable.ChildRelations)
			{
				DataRelation dataRelation = (DataRelation)obj;
				DataTable dataTable2 = this.CloneHierarchy(dataRelation.ChildTable, ds, visitedMap);
			}
			return dataTable;
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x0006C5B8 File Offset: 0x0006B9B8
		private DataTable CloneTo(DataTable clone, DataSet cloneDS, bool skipExpressionColumns)
		{
			clone.tableName = this.tableName;
			clone.tableNamespace = this.tableNamespace;
			clone.tablePrefix = this.tablePrefix;
			clone.fNestedInDataset = this.fNestedInDataset;
			clone._culture = this._culture;
			clone._cultureUserSet = this._cultureUserSet;
			clone._compareInfo = this._compareInfo;
			clone._compareFlags = this._compareFlags;
			clone._formatProvider = this._formatProvider;
			clone._hashCodeProvider = this._hashCodeProvider;
			clone._caseSensitive = this._caseSensitive;
			clone._caseSensitiveUserSet = this._caseSensitiveUserSet;
			clone.displayExpression = this.displayExpression;
			clone.typeName = this.typeName;
			clone.repeatableElement = this.repeatableElement;
			clone.MinimumCapacity = this.MinimumCapacity;
			clone.RemotingFormat = this.RemotingFormat;
			DataColumnCollection columns = this.Columns;
			for (int i = 0; i < columns.Count; i++)
			{
				clone.Columns.Add(columns[i].Clone());
			}
			if (!skipExpressionColumns && cloneDS == null)
			{
				for (int j = 0; j < columns.Count; j++)
				{
					clone.Columns[columns[j].ColumnName].Expression = columns[j].Expression;
				}
			}
			DataColumn[] array = this.PrimaryKey;
			if (array.Length != 0)
			{
				DataColumn[] array2 = new DataColumn[array.Length];
				for (int k = 0; k < array.Length; k++)
				{
					array2[k] = clone.Columns[array[k].Ordinal];
				}
				clone.PrimaryKey = array2;
			}
			for (int l = 0; l < this.Constraints.Count; l++)
			{
				ForeignKeyConstraint foreignKeyConstraint = this.Constraints[l] as ForeignKeyConstraint;
				UniqueConstraint uniqueConstraint = this.Constraints[l] as UniqueConstraint;
				if (foreignKeyConstraint != null)
				{
					if (foreignKeyConstraint.Table == foreignKeyConstraint.RelatedTable)
					{
						ForeignKeyConstraint foreignKeyConstraint2 = foreignKeyConstraint.Clone(clone);
						Constraint constraint = clone.Constraints.FindConstraint(foreignKeyConstraint2);
						if (constraint != null)
						{
							constraint.ConstraintName = this.Constraints[l].ConstraintName;
						}
					}
				}
				else if (uniqueConstraint != null)
				{
					UniqueConstraint uniqueConstraint2 = uniqueConstraint.Clone(clone);
					Constraint constraint2 = clone.Constraints.FindConstraint(uniqueConstraint2);
					if (constraint2 != null)
					{
						constraint2.ConstraintName = this.Constraints[l].ConstraintName;
						foreach (object obj in uniqueConstraint2.ExtendedProperties.Keys)
						{
							constraint2.ExtendedProperties[obj] = uniqueConstraint2.ExtendedProperties[obj];
						}
					}
				}
			}
			for (int m = 0; m < this.Constraints.Count; m++)
			{
				if (!clone.Constraints.Contains(this.Constraints[m].ConstraintName, true))
				{
					ForeignKeyConstraint foreignKeyConstraint3 = this.Constraints[m] as ForeignKeyConstraint;
					UniqueConstraint uniqueConstraint3 = this.Constraints[m] as UniqueConstraint;
					if (foreignKeyConstraint3 != null)
					{
						if (foreignKeyConstraint3.Table == foreignKeyConstraint3.RelatedTable)
						{
							ForeignKeyConstraint foreignKeyConstraint4 = foreignKeyConstraint3.Clone(clone);
							if (foreignKeyConstraint4 != null)
							{
								clone.Constraints.Add(foreignKeyConstraint4);
							}
						}
					}
					else if (uniqueConstraint3 != null)
					{
						clone.Constraints.Add(uniqueConstraint3.Clone(clone));
					}
				}
			}
			if (this.extendedProperties != null)
			{
				foreach (object obj2 in this.extendedProperties.Keys)
				{
					clone.ExtendedProperties[obj2] = this.extendedProperties[obj2];
				}
			}
			return clone;
		}

		/// <summary>Copies both the structure and data for this <see cref="T:System.Data.DataTable" />.</summary>
		/// <returns>A new <see cref="T:System.Data.DataTable" /> with the same structure (table schemas and constraints) and data as this <see cref="T:System.Data.DataTable" />.  
		///  If these classes have been derived, the copy will also be of the same derived classes.  
		///  <see cref="M:System.Data.DataTable.Copy" /> creates a new <see cref="T:System.Data.DataTable" /> with the same structure and data as the original <see cref="T:System.Data.DataTable" />. To copy the structure to a new <see cref="T:System.Data.DataTable" />, but not the data, use <see cref="M:System.Data.DataTable.Clone" />.</returns>
		// Token: 0x06000CC7 RID: 3271 RVA: 0x0006C9BC File Offset: 0x0006BDBC
		public DataTable Copy()
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<ds.DataTable.Copy|API> %d#\n", this.ObjectID);
			DataTable dataTable2;
			try
			{
				DataTable dataTable = this.Clone();
				foreach (object obj in this.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					this.CopyRow(dataTable, dataRow);
				}
				dataTable2 = dataTable;
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
			return dataTable2;
		}

		/// <summary>Occurs when a value is being changed for the specified <see cref="T:System.Data.DataColumn" /> in a <see cref="T:System.Data.DataRow" />.</summary>
		// Token: 0x14000010 RID: 16
		// (add) Token: 0x06000CC8 RID: 3272 RVA: 0x0006CA64 File Offset: 0x0006BE64
		// (remove) Token: 0x06000CC9 RID: 3273 RVA: 0x0006CA98 File Offset: 0x0006BE98
		[ResCategory("DataCategory_Data")]
		[ResDescription("DataTableColumnChangingDescr")]
		public event DataColumnChangeEventHandler ColumnChanging
		{
			add
			{
				Bid.Trace("<ds.DataTable.add_ColumnChanging|API> %d#\n", this.ObjectID);
				this.onColumnChangingDelegate = (DataColumnChangeEventHandler)Delegate.Combine(this.onColumnChangingDelegate, value);
			}
			remove
			{
				Bid.Trace("<ds.DataTable.remove_ColumnChanging|API> %d#\n", this.ObjectID);
				this.onColumnChangingDelegate = (DataColumnChangeEventHandler)Delegate.Remove(this.onColumnChangingDelegate, value);
			}
		}

		/// <summary>Occurs after a value has been changed for the specified <see cref="T:System.Data.DataColumn" /> in a <see cref="T:System.Data.DataRow" />.</summary>
		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06000CCA RID: 3274 RVA: 0x0006CACC File Offset: 0x0006BECC
		// (remove) Token: 0x06000CCB RID: 3275 RVA: 0x0006CB00 File Offset: 0x0006BF00
		[ResCategory("DataCategory_Data")]
		[ResDescription("DataTableColumnChangedDescr")]
		public event DataColumnChangeEventHandler ColumnChanged
		{
			add
			{
				Bid.Trace("<ds.DataTable.add_ColumnChanged|API> %d#\n", this.ObjectID);
				this.onColumnChangedDelegate = (DataColumnChangeEventHandler)Delegate.Combine(this.onColumnChangedDelegate, value);
			}
			remove
			{
				Bid.Trace("<ds.DataTable.remove_ColumnChanged|API> %d#\n", this.ObjectID);
				this.onColumnChangedDelegate = (DataColumnChangeEventHandler)Delegate.Remove(this.onColumnChangedDelegate, value);
			}
		}

		/// <summary>Occurs after the <see cref="T:System.Data.DataTable" /> is initialized.</summary>
		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06000CCC RID: 3276 RVA: 0x0006CB34 File Offset: 0x0006BF34
		// (remove) Token: 0x06000CCD RID: 3277 RVA: 0x0006CB58 File Offset: 0x0006BF58
		[ResCategory("DataCategory_Action")]
		[ResDescription("DataSetInitializedDescr")]
		public event EventHandler Initialized
		{
			add
			{
				this.onInitialized = (EventHandler)Delegate.Combine(this.onInitialized, value);
			}
			remove
			{
				this.onInitialized = (EventHandler)Delegate.Remove(this.onInitialized, value);
			}
		}

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06000CCE RID: 3278 RVA: 0x0006CB7C File Offset: 0x0006BF7C
		// (remove) Token: 0x06000CCF RID: 3279 RVA: 0x0006CBB0 File Offset: 0x0006BFB0
		internal event PropertyChangedEventHandler PropertyChanging
		{
			add
			{
				Bid.Trace("<ds.DataTable.add_PropertyChanging|INFO> %d#\n", this.ObjectID);
				this.onPropertyChangingDelegate = (PropertyChangedEventHandler)Delegate.Combine(this.onPropertyChangingDelegate, value);
			}
			remove
			{
				Bid.Trace("<ds.DataTable.remove_PropertyChanging|INFO> %d#\n", this.ObjectID);
				this.onPropertyChangingDelegate = (PropertyChangedEventHandler)Delegate.Remove(this.onPropertyChangingDelegate, value);
			}
		}

		/// <summary>Occurs after a <see cref="T:System.Data.DataRow" /> has been changed successfully.</summary>
		// Token: 0x14000014 RID: 20
		// (add) Token: 0x06000CD0 RID: 3280 RVA: 0x0006CBE4 File Offset: 0x0006BFE4
		// (remove) Token: 0x06000CD1 RID: 3281 RVA: 0x0006CC18 File Offset: 0x0006C018
		[ResDescription("DataTableRowChangedDescr")]
		[ResCategory("DataCategory_Data")]
		public event DataRowChangeEventHandler RowChanged
		{
			add
			{
				Bid.Trace("<ds.DataTable.add_RowChanged|API> %d#\n", this.ObjectID);
				this.onRowChangedDelegate = (DataRowChangeEventHandler)Delegate.Combine(this.onRowChangedDelegate, value);
			}
			remove
			{
				Bid.Trace("<ds.DataTable.remove_RowChanged|API> %d#\n", this.ObjectID);
				this.onRowChangedDelegate = (DataRowChangeEventHandler)Delegate.Remove(this.onRowChangedDelegate, value);
			}
		}

		/// <summary>Occurs when a <see cref="T:System.Data.DataRow" /> is changing.</summary>
		// Token: 0x14000015 RID: 21
		// (add) Token: 0x06000CD2 RID: 3282 RVA: 0x0006CC4C File Offset: 0x0006C04C
		// (remove) Token: 0x06000CD3 RID: 3283 RVA: 0x0006CC80 File Offset: 0x0006C080
		[ResCategory("DataCategory_Data")]
		[ResDescription("DataTableRowChangingDescr")]
		public event DataRowChangeEventHandler RowChanging
		{
			add
			{
				Bid.Trace("<ds.DataTable.add_RowChanging|API> %d#\n", this.ObjectID);
				this.onRowChangingDelegate = (DataRowChangeEventHandler)Delegate.Combine(this.onRowChangingDelegate, value);
			}
			remove
			{
				Bid.Trace("<ds.DataTable.remove_RowChanging|API> %d#\n", this.ObjectID);
				this.onRowChangingDelegate = (DataRowChangeEventHandler)Delegate.Remove(this.onRowChangingDelegate, value);
			}
		}

		/// <summary>Occurs before a row in the table is about to be deleted.</summary>
		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06000CD4 RID: 3284 RVA: 0x0006CCB4 File Offset: 0x0006C0B4
		// (remove) Token: 0x06000CD5 RID: 3285 RVA: 0x0006CCE8 File Offset: 0x0006C0E8
		[ResDescription("DataTableRowDeletingDescr")]
		[ResCategory("DataCategory_Data")]
		public event DataRowChangeEventHandler RowDeleting
		{
			add
			{
				Bid.Trace("<ds.DataTable.add_RowDeleting|API> %d#\n", this.ObjectID);
				this.onRowDeletingDelegate = (DataRowChangeEventHandler)Delegate.Combine(this.onRowDeletingDelegate, value);
			}
			remove
			{
				Bid.Trace("<ds.DataTable.remove_RowDeleting|API> %d#\n", this.ObjectID);
				this.onRowDeletingDelegate = (DataRowChangeEventHandler)Delegate.Remove(this.onRowDeletingDelegate, value);
			}
		}

		/// <summary>Occurs after a row in the table has been deleted.</summary>
		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06000CD6 RID: 3286 RVA: 0x0006CD1C File Offset: 0x0006C11C
		// (remove) Token: 0x06000CD7 RID: 3287 RVA: 0x0006CD50 File Offset: 0x0006C150
		[ResDescription("DataTableRowDeletedDescr")]
		[ResCategory("DataCategory_Data")]
		public event DataRowChangeEventHandler RowDeleted
		{
			add
			{
				Bid.Trace("<ds.DataTable.add_RowDeleted|API> %d#\n", this.ObjectID);
				this.onRowDeletedDelegate = (DataRowChangeEventHandler)Delegate.Combine(this.onRowDeletedDelegate, value);
			}
			remove
			{
				Bid.Trace("<ds.DataTable.remove_RowDeleted|API> %d#\n", this.ObjectID);
				this.onRowDeletedDelegate = (DataRowChangeEventHandler)Delegate.Remove(this.onRowDeletedDelegate, value);
			}
		}

		/// <summary>Occurs when a <see cref="T:System.Data.DataTable" /> is cleared.</summary>
		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06000CD8 RID: 3288 RVA: 0x0006CD84 File Offset: 0x0006C184
		// (remove) Token: 0x06000CD9 RID: 3289 RVA: 0x0006CDB8 File Offset: 0x0006C1B8
		[ResDescription("DataTableRowsClearingDescr")]
		[ResCategory("DataCategory_Data")]
		public event DataTableClearEventHandler TableClearing
		{
			add
			{
				Bid.Trace("<ds.DataTable.add_TableClearing|API> %d#\n", this.ObjectID);
				this.onTableClearingDelegate = (DataTableClearEventHandler)Delegate.Combine(this.onTableClearingDelegate, value);
			}
			remove
			{
				Bid.Trace("<ds.DataTable.remove_TableClearing|API> %d#\n", this.ObjectID);
				this.onTableClearingDelegate = (DataTableClearEventHandler)Delegate.Remove(this.onTableClearingDelegate, value);
			}
		}

		/// <summary>Occurs after a <see cref="T:System.Data.DataTable" /> is cleared.</summary>
		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06000CDA RID: 3290 RVA: 0x0006CDEC File Offset: 0x0006C1EC
		// (remove) Token: 0x06000CDB RID: 3291 RVA: 0x0006CE20 File Offset: 0x0006C220
		[ResCategory("DataCategory_Data")]
		[ResDescription("DataTableRowsClearedDescr")]
		public event DataTableClearEventHandler TableCleared
		{
			add
			{
				Bid.Trace("<ds.DataTable.add_TableCleared|API> %d#\n", this.ObjectID);
				this.onTableClearedDelegate = (DataTableClearEventHandler)Delegate.Combine(this.onTableClearedDelegate, value);
			}
			remove
			{
				Bid.Trace("<ds.DataTable.remove_TableCleared|API> %d#\n", this.ObjectID);
				this.onTableClearedDelegate = (DataTableClearEventHandler)Delegate.Remove(this.onTableClearedDelegate, value);
			}
		}

		/// <summary>Occurs when a new <see cref="T:System.Data.DataRow" /> is inserted.</summary>
		// Token: 0x1400001A RID: 26
		// (add) Token: 0x06000CDC RID: 3292 RVA: 0x0006CE54 File Offset: 0x0006C254
		// (remove) Token: 0x06000CDD RID: 3293 RVA: 0x0006CE78 File Offset: 0x0006C278
		[ResDescription("DataTableRowsNewRowDescr")]
		[ResCategory("DataCategory_Data")]
		public event DataTableNewRowEventHandler TableNewRow
		{
			add
			{
				this.onTableNewRowDelegate = (DataTableNewRowEventHandler)Delegate.Combine(this.onTableNewRowDelegate, value);
			}
			remove
			{
				this.onTableNewRowDelegate = (DataTableNewRowEventHandler)Delegate.Remove(this.onTableNewRowDelegate, value);
			}
		}

		/// <summary>Gets or sets an <see cref="T:System.ComponentModel.ISite" /> for the <see cref="T:System.Data.DataTable" />.</summary>
		/// <returns>An <see cref="T:System.ComponentModel.ISite" /> for the <see cref="T:System.Data.DataTable" />.</returns>
		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000CDE RID: 3294 RVA: 0x0006CE9C File Offset: 0x0006C29C
		// (set) Token: 0x06000CDF RID: 3295 RVA: 0x0006CEB0 File Offset: 0x0006C2B0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override ISite Site
		{
			get
			{
				return base.Site;
			}
			set
			{
				ISite site = this.Site;
				if (value == null && site != null)
				{
					IContainer container = site.Container;
					if (container != null)
					{
						for (int i = 0; i < this.Columns.Count; i++)
						{
							if (this.Columns[i].Site != null)
							{
								container.Remove(this.Columns[i]);
							}
						}
					}
				}
				base.Site = value;
			}
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x0006CF18 File Offset: 0x0006C318
		internal DataRow AddRecords(int oldRecord, int newRecord)
		{
			DataRow dataRow;
			if (oldRecord == -1 && newRecord == -1)
			{
				dataRow = this.NewRow(-1);
				this.AddRow(dataRow);
			}
			else
			{
				dataRow = this.NewEmptyRow();
				dataRow.oldRecord = oldRecord;
				dataRow.newRecord = newRecord;
				this.InsertRow(dataRow, -1L);
			}
			return dataRow;
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x0006CF60 File Offset: 0x0006C360
		internal void AddRow(DataRow row)
		{
			this.AddRow(row, -1);
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x0006CF78 File Offset: 0x0006C378
		internal void AddRow(DataRow row, int proposedID)
		{
			this.InsertRow(row, proposedID, -1);
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x0006CF90 File Offset: 0x0006C390
		internal void InsertRow(DataRow row, int proposedID, int pos)
		{
			this.InsertRow(row, (long)proposedID, pos, true);
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x0006CFA8 File Offset: 0x0006C3A8
		internal void InsertRow(DataRow row, long proposedID, int pos, bool fireEvent)
		{
			Exception ex = null;
			if (row == null)
			{
				throw ExceptionBuilder.ArgumentNull("row");
			}
			if (row.Table != this)
			{
				throw ExceptionBuilder.RowAlreadyInOtherCollection();
			}
			if (row.rowID != -1L)
			{
				throw ExceptionBuilder.RowAlreadyInTheCollection();
			}
			row.BeginEdit();
			int tempRecord = row.tempRecord;
			row.tempRecord = -1;
			if (proposedID == -1L)
			{
				proposedID = this.nextRowID;
			}
			bool flag;
			if (flag = this.nextRowID <= proposedID)
			{
				this.nextRowID = checked(proposedID + 1L);
			}
			try
			{
				try
				{
					row.rowID = proposedID;
					this.SetNewRecordWorker(row, tempRecord, DataRowAction.Add, false, false, pos, fireEvent, out ex);
				}
				catch
				{
					if (flag && this.nextRowID == proposedID + 1L)
					{
						this.nextRowID = proposedID;
					}
					row.rowID = -1L;
					row.tempRecord = tempRecord;
					throw;
				}
				if (ex != null)
				{
					throw ex;
				}
				if (this.EnforceConstraints && !this.inLoad)
				{
					int count = this.columnCollection.Count;
					for (int i = 0; i < count; i++)
					{
						DataColumn dataColumn = this.columnCollection[i];
						if (dataColumn.Computed)
						{
							dataColumn.CheckColumnConstraint(row, DataRowAction.Add);
						}
					}
				}
			}
			finally
			{
				row.ResetLastChangedColumn();
			}
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x0006D0F0 File Offset: 0x0006C4F0
		internal void CheckNotModifying(DataRow row)
		{
			if (row.tempRecord != -1)
			{
				row.EndEdit();
			}
		}

		/// <summary>Clears the <see cref="T:System.Data.DataTable" /> of all data.</summary>
		// Token: 0x06000CE6 RID: 3302 RVA: 0x0006D10C File Offset: 0x0006C50C
		public void Clear()
		{
			this.Clear(true);
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x0006D120 File Offset: 0x0006C520
		internal void Clear(bool clearAll)
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<ds.DataTable.Clear|INFO> %d#, clearAll=%d{bool}\n", this.ObjectID, clearAll);
			try
			{
				this.rowDiffId = null;
				if (this.dataSet != null)
				{
					this.dataSet.OnClearFunctionCalled(this);
				}
				bool flag = this.Rows.Count != 0;
				DataTableClearEventArgs e = null;
				if (flag)
				{
					e = new DataTableClearEventArgs(this);
					this.OnTableClearing(e);
				}
				if (this.dataSet != null && this.dataSet.EnforceConstraints)
				{
					ParentForeignKeyConstraintEnumerator parentForeignKeyConstraintEnumerator = new ParentForeignKeyConstraintEnumerator(this.dataSet, this);
					while (parentForeignKeyConstraintEnumerator.GetNext())
					{
						ForeignKeyConstraint foreignKeyConstraint = parentForeignKeyConstraintEnumerator.GetForeignKeyConstraint();
						foreignKeyConstraint.CheckCanClearParentTable(this);
					}
				}
				this.recordManager.Clear(clearAll);
				foreach (object obj in this.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow.oldRecord = -1;
					dataRow.newRecord = -1;
					dataRow.tempRecord = -1;
					dataRow.rowID = -1L;
					dataRow.RBTreeNodeId = 0;
				}
				this.Rows.ArrayClear();
				this.ResetIndexes();
				if (flag)
				{
					this.OnTableCleared(e);
				}
				foreach (object obj2 in this.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj2;
					this.EvaluateDependentExpressions(dataColumn);
				}
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x0006D2D8 File Offset: 0x0006C6D8
		internal void CascadeAll(DataRow row, DataRowAction action)
		{
			if (this.DataSet != null && this.DataSet.fEnableCascading)
			{
				ParentForeignKeyConstraintEnumerator parentForeignKeyConstraintEnumerator = new ParentForeignKeyConstraintEnumerator(this.dataSet, this);
				while (parentForeignKeyConstraintEnumerator.GetNext())
				{
					parentForeignKeyConstraintEnumerator.GetForeignKeyConstraint().CheckCascade(row, action);
				}
			}
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x0006D320 File Offset: 0x0006C720
		internal void CommitRow(DataRow row)
		{
			DataRowChangeEventArgs e = this.OnRowChanging(null, row, DataRowAction.Commit);
			if (!this.inDataLoad)
			{
				this.CascadeAll(row, DataRowAction.Commit);
			}
			this.SetOldRecord(row, row.newRecord);
			this.OnRowChanged(e, row, DataRowAction.Commit);
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x0006D360 File Offset: 0x0006C760
		internal int Compare(string s1, string s2)
		{
			return this.Compare(s1, s2, null);
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x0006D378 File Offset: 0x0006C778
		internal int Compare(string s1, string s2, CompareInfo comparer)
		{
			if (s1 == s2)
			{
				return 0;
			}
			if (s1 == null)
			{
				return -1;
			}
			if (s2 == null)
			{
				return 1;
			}
			int i = s1.Length;
			int num = s2.Length;
			while (i > 0)
			{
				if (s1[i - 1] != ' ' && s1[i - 1] != '\u3000')
				{
					IL_006C:
					while (num > 0 && (s2[num - 1] == ' ' || s2[num - 1] == '\u3000'))
					{
						num--;
					}
					return (comparer ?? this.CompareInfo).Compare(s1, 0, i, s2, 0, num, this._compareFlags);
				}
				i--;
			}
			goto IL_006C;
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x0006D414 File Offset: 0x0006C814
		internal int IndexOf(string s1, string s2)
		{
			return this.CompareInfo.IndexOf(s1, s2, this._compareFlags);
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x0006D434 File Offset: 0x0006C834
		internal bool IsSuffix(string s1, string s2)
		{
			return this.CompareInfo.IsSuffix(s1, s2, this._compareFlags);
		}

		/// <summary>Computes the given expression on the current rows that pass the filter criteria.</summary>
		/// <param name="expression">The expression to compute.</param>
		/// <param name="filter">The filter to limit the rows that evaluate in the expression.</param>
		/// <returns>An <see cref="T:System.Object" />, set to the result of the computation. If the expression evaluates to null, the return value will be <see cref="F:System.DBNull.Value" />.</returns>
		// Token: 0x06000CEE RID: 3310 RVA: 0x0006D454 File Offset: 0x0006C854
		public object Compute(string expression, string filter)
		{
			DataRow[] array = this.Select(filter, "", DataViewRowState.CurrentRows);
			DataExpression dataExpression = new DataExpression(this, expression);
			return dataExpression.Evaluate(array);
		}

		/// <summary>For a description of this member, see <see cref="P:System.ComponentModel.IListSource.ContainsListCollection" />.</summary>
		/// <returns>
		///   <see langword="true" /> if the collection is a collection of <see cref="T:System.Collections.IList" /> objects; otherwise, <see langword="false" />.</returns>
		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000CEF RID: 3311 RVA: 0x0006D480 File Offset: 0x0006C880
		bool IListSource.ContainsListCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x0006D490 File Offset: 0x0006C890
		internal void CopyRow(DataTable table, DataRow row)
		{
			int num = -1;
			int num2 = -1;
			if (row == null)
			{
				return;
			}
			if (row.oldRecord != -1)
			{
				num = table.recordManager.ImportRecord(row.Table, row.oldRecord);
			}
			if (row.newRecord != -1)
			{
				if (row.newRecord != row.oldRecord)
				{
					num2 = table.recordManager.ImportRecord(row.Table, row.newRecord);
				}
				else
				{
					num2 = num;
				}
			}
			DataRow dataRow = table.AddRecords(num, num2);
			if (row.HasErrors)
			{
				dataRow.RowError = row.RowError;
				DataColumn[] columnsInError = row.GetColumnsInError();
				for (int i = 0; i < columnsInError.Length; i++)
				{
					DataColumn dataColumn = dataRow.Table.Columns[columnsInError[i].ColumnName];
					dataRow.SetColumnError(dataColumn, row.GetColumnError(columnsInError[i]));
				}
			}
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x0006D55C File Offset: 0x0006C95C
		internal void DeleteRow(DataRow row)
		{
			if (row.newRecord == -1)
			{
				throw ExceptionBuilder.RowAlreadyDeleted();
			}
			this.SetNewRecord(row, -1, DataRowAction.Delete, false, true, false);
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x0006D584 File Offset: 0x0006C984
		private void CheckPrimaryKey()
		{
			if (this.primaryKey == null)
			{
				throw ExceptionBuilder.TableMissingPrimaryKey();
			}
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x0006D5A0 File Offset: 0x0006C9A0
		internal DataRow FindByPrimaryKey(object[] values)
		{
			this.CheckPrimaryKey();
			return this.FindRow(this.primaryKey.Key, values);
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x0006D5C8 File Offset: 0x0006C9C8
		internal DataRow FindByPrimaryKey(object value)
		{
			this.CheckPrimaryKey();
			return this.FindRow(this.primaryKey.Key, value);
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x0006D5F0 File Offset: 0x0006C9F0
		private DataRow FindRow(DataKey key, object[] values)
		{
			Index index = this.GetIndex(this.NewIndexDesc(key));
			Range range = index.FindRecords(values);
			if (range.IsNull)
			{
				return null;
			}
			return this.recordManager[index.GetRecord(range.Min)];
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x0006D638 File Offset: 0x0006CA38
		private DataRow FindRow(DataKey key, object value)
		{
			Index index = this.GetIndex(this.NewIndexDesc(key));
			Range range = index.FindRecords(value);
			if (range.IsNull)
			{
				return null;
			}
			return this.recordManager[index.GetRecord(range.Min)];
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x0006D680 File Offset: 0x0006CA80
		internal string FormatSortString(IndexField[] indexDesc)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (IndexField indexField in indexDesc)
			{
				if (0 < stringBuilder.Length)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(indexField.Column.ColumnName);
				if (indexField.IsDescending)
				{
					stringBuilder.Append(" DESC");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x0006D6EC File Offset: 0x0006CAEC
		internal void FreeRecord(ref int record)
		{
			this.recordManager.FreeRecord(ref record);
		}

		/// <summary>Gets a copy of the <see cref="T:System.Data.DataTable" /> that contains all changes made to it since it was loaded or <see cref="M:System.Data.DataTable.AcceptChanges" /> was last called.</summary>
		/// <returns>A copy of the changes from this <see cref="T:System.Data.DataTable" />, or <see langword="null" /> if no changes are found.</returns>
		// Token: 0x06000CF9 RID: 3321 RVA: 0x0006D708 File Offset: 0x0006CB08
		public DataTable GetChanges()
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<ds.DataTable.GetChanges|API> %d#\n", this.ObjectID);
			DataTable dataTable2;
			try
			{
				DataTable dataTable = this.Clone();
				for (int i = 0; i < this.Rows.Count; i++)
				{
					DataRow dataRow = this.Rows[i];
					if (dataRow.oldRecord != dataRow.newRecord)
					{
						dataTable.ImportRow(dataRow);
					}
				}
				if (dataTable.Rows.Count == 0)
				{
					dataTable2 = null;
				}
				else
				{
					dataTable2 = dataTable;
				}
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
			return dataTable2;
		}

		/// <summary>Gets a copy of the <see cref="T:System.Data.DataTable" /> containing all changes made to it since it was last loaded, or since <see cref="M:System.Data.DataTable.AcceptChanges" /> was called, filtered by <see cref="T:System.Data.DataRowState" />.</summary>
		/// <param name="rowStates">One of the <see cref="T:System.Data.DataRowState" /> values.</param>
		/// <returns>A filtered copy of the <see cref="T:System.Data.DataTable" /> that can have actions performed on it, and later be merged back in the <see cref="T:System.Data.DataTable" /> using <see cref="M:System.Data.DataSet.Merge(System.Data.DataSet)" />. If no rows of the desired <see cref="T:System.Data.DataRowState" /> are found, the method returns <see langword="null" />.</returns>
		// Token: 0x06000CFA RID: 3322 RVA: 0x0006D7A4 File Offset: 0x0006CBA4
		public DataTable GetChanges(DataRowState rowStates)
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<ds.DataTable.GetChanges|API> %d#, rowStates=%d{ds.DataRowState}\n", this.ObjectID, (int)rowStates);
			DataTable dataTable2;
			try
			{
				DataTable dataTable = this.Clone();
				for (int i = 0; i < this.Rows.Count; i++)
				{
					DataRow dataRow = this.Rows[i];
					if ((dataRow.RowState & rowStates) != (DataRowState)0)
					{
						dataTable.ImportRow(dataRow);
					}
				}
				if (dataTable.Rows.Count == 0)
				{
					dataTable2 = null;
				}
				else
				{
					dataTable2 = dataTable;
				}
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
			return dataTable2;
		}

		/// <summary>Gets an array of <see cref="T:System.Data.DataRow" /> objects that contain errors.</summary>
		/// <returns>An array of <see cref="T:System.Data.DataRow" /> objects that have errors.</returns>
		// Token: 0x06000CFB RID: 3323 RVA: 0x0006D83C File Offset: 0x0006CC3C
		public DataRow[] GetErrors()
		{
			List<DataRow> list = new List<DataRow>();
			for (int i = 0; i < this.Rows.Count; i++)
			{
				DataRow dataRow = this.Rows[i];
				if (dataRow.HasErrors)
				{
					list.Add(dataRow);
				}
			}
			DataRow[] array = this.NewRowArray(list.Count);
			list.CopyTo(array);
			return array;
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x0006D898 File Offset: 0x0006CC98
		internal Index GetIndex(IndexField[] indexDesc)
		{
			return this.GetIndex(indexDesc, DataViewRowState.CurrentRows, null);
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x0006D8B0 File Offset: 0x0006CCB0
		internal Index GetIndex(string sort, DataViewRowState recordStates, IFilter rowFilter)
		{
			return this.GetIndex(this.ParseSortString(sort), recordStates, rowFilter);
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x0006D8CC File Offset: 0x0006CCCC
		internal Index GetIndex(IndexField[] indexDesc, DataViewRowState recordStates, IFilter rowFilter)
		{
			this.indexesLock.AcquireReaderLock(-1);
			try
			{
				for (int i = 0; i < this.indexes.Count; i++)
				{
					Index index = this.indexes[i];
					if (index != null && index.Equal(indexDesc, recordStates, rowFilter))
					{
						return index;
					}
				}
			}
			finally
			{
				this.indexesLock.ReleaseReaderLock();
			}
			Index index2 = new Index(this, indexDesc, recordStates, rowFilter);
			index2.AddRef();
			return index2;
		}

		/// <summary>For a description of this member, see <see cref="M:System.ComponentModel.IListSource.GetList" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IList" /> that can be bound to a data source from the object.</returns>
		// Token: 0x06000CFF RID: 3327 RVA: 0x0006D958 File Offset: 0x0006CD58
		IList IListSource.GetList()
		{
			return this.DefaultView;
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x0006D96C File Offset: 0x0006CD6C
		internal List<DataViewListener> GetListeners()
		{
			return this._dataViewListeners;
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x0006D980 File Offset: 0x0006CD80
		internal int GetSpecialHashCode(string name)
		{
			int num = 0;
			while (num < name.Length && '\u3000' > name[num])
			{
				num++;
			}
			if (name.Length == num)
			{
				if (this._hashCodeProvider == null)
				{
					this._hashCodeProvider = StringComparer.Create(this.Locale, true);
				}
				return this._hashCodeProvider.GetHashCode(name);
			}
			return 0;
		}

		/// <summary>Copies a <see cref="T:System.Data.DataRow" /> into a <see cref="T:System.Data.DataTable" />, preserving any property settings, as well as original and current values.</summary>
		/// <param name="row">The <see cref="T:System.Data.DataRow" /> to be imported.</param>
		// Token: 0x06000D02 RID: 3330 RVA: 0x0006D9E0 File Offset: 0x0006CDE0
		public void ImportRow(DataRow row)
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<ds.DataTable.ImportRow|API> %d#\n", this.ObjectID);
			try
			{
				int num = -1;
				int num2 = -1;
				if (row != null)
				{
					if (row.oldRecord != -1)
					{
						num = this.recordManager.ImportRecord(row.Table, row.oldRecord);
					}
					if (row.newRecord != -1)
					{
						if (row.RowState != DataRowState.Unchanged)
						{
							num2 = this.recordManager.ImportRecord(row.Table, row.newRecord);
						}
						else
						{
							num2 = num;
						}
					}
					if (num != -1 || num2 != -1)
					{
						DataRow dataRow = this.AddRecords(num, num2);
						if (row.HasErrors)
						{
							dataRow.RowError = row.RowError;
							DataColumn[] columnsInError = row.GetColumnsInError();
							for (int i = 0; i < columnsInError.Length; i++)
							{
								DataColumn dataColumn = dataRow.Table.Columns[columnsInError[i].ColumnName];
								dataRow.SetColumnError(dataColumn, row.GetColumnError(columnsInError[i]));
							}
						}
					}
				}
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x0006DAEC File Offset: 0x0006CEEC
		internal void InsertRow(DataRow row, long proposedID)
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<ds.DataTable.InsertRow|INFO> %d#, row=%d\n", this.ObjectID, row.ObjectID);
			try
			{
				if (row.Table != this)
				{
					throw ExceptionBuilder.RowAlreadyInOtherCollection();
				}
				if (row.rowID != -1L)
				{
					throw ExceptionBuilder.RowAlreadyInTheCollection();
				}
				if (row.oldRecord == -1 && row.newRecord == -1)
				{
					throw ExceptionBuilder.RowEmpty();
				}
				if (proposedID == -1L)
				{
					proposedID = this.nextRowID;
				}
				row.rowID = proposedID;
				if (this.nextRowID <= proposedID)
				{
					this.nextRowID = checked(proposedID + 1L);
				}
				DataRowChangeEventArgs e = null;
				if (row.newRecord != -1)
				{
					row.tempRecord = row.newRecord;
					row.newRecord = -1;
					try
					{
						e = this.RaiseRowChanging(null, row, DataRowAction.Add, true);
					}
					catch
					{
						row.tempRecord = -1;
						throw;
					}
					row.newRecord = row.tempRecord;
					row.tempRecord = -1;
				}
				if (row.oldRecord != -1)
				{
					this.recordManager[row.oldRecord] = row;
				}
				if (row.newRecord != -1)
				{
					this.recordManager[row.newRecord] = row;
				}
				this.Rows.ArrayAdd(row);
				if (row.RowState == DataRowState.Unchanged)
				{
					this.RecordStateChanged(row.oldRecord, DataViewRowState.None, DataViewRowState.Unchanged);
				}
				else
				{
					this.RecordStateChanged(row.oldRecord, DataViewRowState.None, row.GetRecordState(row.oldRecord), row.newRecord, DataViewRowState.None, row.GetRecordState(row.newRecord));
				}
				if (this.dependentColumns != null && this.dependentColumns.Count > 0)
				{
					this.EvaluateExpressions(row, DataRowAction.Add, null);
				}
				this.RaiseRowChanged(e, row, DataRowAction.Add);
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x0006DCAC File Offset: 0x0006D0AC
		private IndexField[] NewIndexDesc(DataKey key)
		{
			IndexField[] indexDesc = key.GetIndexDesc();
			IndexField[] array = new IndexField[indexDesc.Length];
			Array.Copy(indexDesc, 0, array, 0, indexDesc.Length);
			return array;
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x0006DCD8 File Offset: 0x0006D0D8
		internal int NewRecord()
		{
			return this.NewRecord(-1);
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x0006DCEC File Offset: 0x0006D0EC
		internal int NewUninitializedRecord()
		{
			return this.recordManager.NewRecordBase();
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x0006DD04 File Offset: 0x0006D104
		internal int NewRecordFromArray(object[] value)
		{
			int count = this.columnCollection.Count;
			if (count < value.Length)
			{
				throw ExceptionBuilder.ValueArrayLength();
			}
			int num = this.recordManager.NewRecordBase();
			int num2;
			try
			{
				for (int i = 0; i < value.Length; i++)
				{
					if (value[i] != null)
					{
						this.columnCollection[i][num] = value[i];
					}
					else
					{
						this.columnCollection[i].Init(num);
					}
				}
				for (int j = value.Length; j < count; j++)
				{
					this.columnCollection[j].Init(num);
				}
				num2 = num;
			}
			catch (Exception ex)
			{
				if (ADP.IsCatchableOrSecurityExceptionType(ex))
				{
					this.FreeRecord(ref num);
				}
				throw;
			}
			return num2;
		}

		// Token: 0x06000D08 RID: 3336 RVA: 0x0006DDCC File Offset: 0x0006D1CC
		internal int NewRecord(int sourceRecord)
		{
			int num = this.recordManager.NewRecordBase();
			int count = this.columnCollection.Count;
			if (-1 == sourceRecord)
			{
				for (int i = 0; i < count; i++)
				{
					this.columnCollection[i].Init(num);
				}
			}
			else
			{
				for (int j = 0; j < count; j++)
				{
					this.columnCollection[j].Copy(sourceRecord, num);
				}
			}
			return num;
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x0006DE38 File Offset: 0x0006D238
		internal DataRow NewEmptyRow()
		{
			this.rowBuilder._record = -1;
			DataRow dataRow = this.NewRowFromBuilder(this.rowBuilder);
			if (this.dataSet != null)
			{
				this.DataSet.OnDataRowCreated(dataRow);
			}
			return dataRow;
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x0006DE74 File Offset: 0x0006D274
		private DataRow NewUninitializedRow()
		{
			return this.NewRow(this.NewUninitializedRecord());
		}

		/// <summary>Creates a new <see cref="T:System.Data.DataRow" /> with the same schema as the table.</summary>
		/// <returns>A <see cref="T:System.Data.DataRow" /> with the same schema as the <see cref="T:System.Data.DataTable" />.</returns>
		// Token: 0x06000D0B RID: 3339 RVA: 0x0006DE90 File Offset: 0x0006D290
		public DataRow NewRow()
		{
			DataRow dataRow = this.NewRow(-1);
			this.NewRowCreated(dataRow);
			return dataRow;
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x0006DEB0 File Offset: 0x0006D2B0
		internal DataRow CreateEmptyRow()
		{
			DataRow dataRow = this.NewUninitializedRow();
			foreach (object obj in this.Columns)
			{
				DataColumn dataColumn = (DataColumn)obj;
				if (!XmlToDatasetMap.IsMappedColumn(dataColumn))
				{
					if (!dataColumn.AutoIncrement)
					{
						if (dataColumn.AllowDBNull)
						{
							dataRow[dataColumn] = DBNull.Value;
						}
						else if (dataColumn.DefaultValue != null)
						{
							dataRow[dataColumn] = dataColumn.DefaultValue;
						}
					}
					else
					{
						dataColumn.Init(dataRow.tempRecord);
					}
				}
			}
			return dataRow;
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x0006DF60 File Offset: 0x0006D360
		private void NewRowCreated(DataRow row)
		{
			if (this.onTableNewRowDelegate != null)
			{
				DataTableNewRowEventArgs e = new DataTableNewRowEventArgs(row);
				this.OnTableNewRow(e);
			}
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x0006DF84 File Offset: 0x0006D384
		internal DataRow NewRow(int record)
		{
			if (-1 == record)
			{
				record = this.NewRecord(-1);
			}
			this.rowBuilder._record = record;
			DataRow dataRow = this.NewRowFromBuilder(this.rowBuilder);
			this.recordManager[record] = dataRow;
			if (this.dataSet != null)
			{
				this.DataSet.OnDataRowCreated(dataRow);
			}
			return dataRow;
		}

		/// <summary>Creates a new row from an existing row.</summary>
		/// <param name="builder">A <see cref="T:System.Data.DataRowBuilder" /> object.</param>
		/// <returns>A <see cref="T:System.Data.DataRow" /> derived class.</returns>
		// Token: 0x06000D0F RID: 3343 RVA: 0x0006DFDC File Offset: 0x0006D3DC
		protected virtual DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new DataRow(builder);
		}

		/// <summary>Gets the row type.</summary>
		/// <returns>The type of the <see cref="T:System.Data.DataRow" />.</returns>
		// Token: 0x06000D10 RID: 3344 RVA: 0x0006DFF0 File Offset: 0x0006D3F0
		protected virtual Type GetRowType()
		{
			return typeof(DataRow);
		}

		/// <summary>Returns an array of <see cref="T:System.Data.DataRow" />.</summary>
		/// <param name="size">A <see cref="T:System.Int32" /> value that describes the size of the array.</param>
		/// <returns>The new array.</returns>
		// Token: 0x06000D11 RID: 3345 RVA: 0x0006E008 File Offset: 0x0006D408
		[MethodImpl(MethodImplOptions.NoInlining)]
		protected internal DataRow[] NewRowArray(int size)
		{
			if (this.IsTypedDataTable)
			{
				if (size == 0)
				{
					if (this.EmptyDataRowArray == null)
					{
						this.EmptyDataRowArray = (DataRow[])Array.CreateInstance(this.GetRowType(), 0);
					}
					return this.EmptyDataRowArray;
				}
				return (DataRow[])Array.CreateInstance(this.GetRowType(), size);
			}
			else
			{
				if (size != 0)
				{
					return new DataRow[size];
				}
				return DataTable.zeroRows;
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000D12 RID: 3346 RVA: 0x0006E068 File Offset: 0x0006D468
		internal bool NeedColumnChangeEvents
		{
			get
			{
				return this.IsTypedDataTable || this.onColumnChangingDelegate != null || this.onColumnChangedDelegate != null;
			}
		}

		/// <summary>Raises the <see cref="E:System.Data.DataTable.ColumnChanging" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Data.DataColumnChangeEventArgs" /> that contains the event data.</param>
		// Token: 0x06000D13 RID: 3347 RVA: 0x0006E090 File Offset: 0x0006D490
		protected internal virtual void OnColumnChanging(DataColumnChangeEventArgs e)
		{
			if (this.onColumnChangingDelegate != null)
			{
				Bid.Trace("<ds.DataTable.OnColumnChanging|INFO> %d#\n", this.ObjectID);
				this.onColumnChangingDelegate(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Data.DataTable.ColumnChanged" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Data.DataColumnChangeEventArgs" /> that contains the event data.</param>
		// Token: 0x06000D14 RID: 3348 RVA: 0x0006E0C4 File Offset: 0x0006D4C4
		protected internal virtual void OnColumnChanged(DataColumnChangeEventArgs e)
		{
			if (this.onColumnChangedDelegate != null)
			{
				Bid.Trace("<ds.DataTable.OnColumnChanged|INFO> %d#\n", this.ObjectID);
				this.onColumnChangedDelegate(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.ComponentModel.INotifyPropertyChanged.PropertyChanged" /> event.</summary>
		/// <param name="pcevent">A <see cref="T:System.ComponentModel.PropertyChangedEventArgs" /> that contains the event data.</param>
		// Token: 0x06000D15 RID: 3349 RVA: 0x0006E0F8 File Offset: 0x0006D4F8
		protected virtual void OnPropertyChanging(PropertyChangedEventArgs pcevent)
		{
			if (this.onPropertyChangingDelegate != null)
			{
				Bid.Trace("<ds.DataTable.OnPropertyChanging|INFO> %d#\n", this.ObjectID);
				this.onPropertyChangingDelegate(this, pcevent);
			}
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x0006E12C File Offset: 0x0006D52C
		internal void OnRemoveColumnInternal(DataColumn column)
		{
			this.OnRemoveColumn(column);
		}

		/// <summary>Notifies the <see cref="T:System.Data.DataTable" /> that a <see cref="T:System.Data.DataColumn" /> is being removed.</summary>
		/// <param name="column">The <see cref="T:System.Data.DataColumn" /> being removed.</param>
		// Token: 0x06000D17 RID: 3351 RVA: 0x0006E140 File Offset: 0x0006D540
		protected virtual void OnRemoveColumn(DataColumn column)
		{
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x0006E150 File Offset: 0x0006D550
		private DataRowChangeEventArgs OnRowChanged(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction)
		{
			if (this.onRowChangedDelegate != null || this.IsTypedDataTable)
			{
				if (args == null)
				{
					args = new DataRowChangeEventArgs(eRow, eAction);
				}
				this.OnRowChanged(args);
			}
			return args;
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x0006E184 File Offset: 0x0006D584
		private DataRowChangeEventArgs OnRowChanging(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction)
		{
			if (this.onRowChangingDelegate != null || this.IsTypedDataTable)
			{
				if (args == null)
				{
					args = new DataRowChangeEventArgs(eRow, eAction);
				}
				this.OnRowChanging(args);
			}
			return args;
		}

		/// <summary>Raises the <see cref="E:System.Data.DataTable.RowChanged" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Data.DataRowChangeEventArgs" /> that contains the event data.</param>
		// Token: 0x06000D1A RID: 3354 RVA: 0x0006E1B8 File Offset: 0x0006D5B8
		protected virtual void OnRowChanged(DataRowChangeEventArgs e)
		{
			if (this.onRowChangedDelegate != null)
			{
				Bid.Trace("<ds.DataTable.OnRowChanged|INFO> %d#\n", this.ObjectID);
				this.onRowChangedDelegate(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Data.DataTable.RowChanging" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Data.DataRowChangeEventArgs" /> that contains the event data.</param>
		// Token: 0x06000D1B RID: 3355 RVA: 0x0006E1EC File Offset: 0x0006D5EC
		protected virtual void OnRowChanging(DataRowChangeEventArgs e)
		{
			if (this.onRowChangingDelegate != null)
			{
				Bid.Trace("<ds.DataTable.OnRowChanging|INFO> %d#\n", this.ObjectID);
				this.onRowChangingDelegate(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Data.DataTable.RowDeleting" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Data.DataRowChangeEventArgs" /> that contains the event data.</param>
		// Token: 0x06000D1C RID: 3356 RVA: 0x0006E220 File Offset: 0x0006D620
		protected virtual void OnRowDeleting(DataRowChangeEventArgs e)
		{
			if (this.onRowDeletingDelegate != null)
			{
				Bid.Trace("<ds.DataTable.OnRowDeleting|INFO> %d#\n", this.ObjectID);
				this.onRowDeletingDelegate(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Data.DataTable.RowDeleted" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Data.DataRowChangeEventArgs" /> that contains the event data.</param>
		// Token: 0x06000D1D RID: 3357 RVA: 0x0006E254 File Offset: 0x0006D654
		protected virtual void OnRowDeleted(DataRowChangeEventArgs e)
		{
			if (this.onRowDeletedDelegate != null)
			{
				Bid.Trace("<ds.DataTable.OnRowDeleted|INFO> %d#\n", this.ObjectID);
				this.onRowDeletedDelegate(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Data.DataTable.TableCleared" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Data.DataTableClearEventArgs" /> that contains the event data.</param>
		// Token: 0x06000D1E RID: 3358 RVA: 0x0006E288 File Offset: 0x0006D688
		protected virtual void OnTableCleared(DataTableClearEventArgs e)
		{
			if (this.onTableClearedDelegate != null)
			{
				Bid.Trace("<ds.DataTable.OnTableCleared|INFO> %d#\n", this.ObjectID);
				this.onTableClearedDelegate(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Data.DataTable.TableClearing" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Data.DataTableClearEventArgs" /> that contains the event data.</param>
		// Token: 0x06000D1F RID: 3359 RVA: 0x0006E2BC File Offset: 0x0006D6BC
		protected virtual void OnTableClearing(DataTableClearEventArgs e)
		{
			if (this.onTableClearingDelegate != null)
			{
				Bid.Trace("<ds.DataTable.OnTableClearing|INFO> %d#\n", this.ObjectID);
				this.onTableClearingDelegate(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Data.DataTable.TableNewRow" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Data.DataTableNewRowEventArgs" /> that contains the event data.</param>
		// Token: 0x06000D20 RID: 3360 RVA: 0x0006E2F0 File Offset: 0x0006D6F0
		protected virtual void OnTableNewRow(DataTableNewRowEventArgs e)
		{
			if (this.onTableNewRowDelegate != null)
			{
				Bid.Trace("<ds.DataTable.OnTableNewRow|INFO> %d#\n", this.ObjectID);
				this.onTableNewRowDelegate(this, e);
			}
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x0006E324 File Offset: 0x0006D724
		private void OnInitialized()
		{
			if (this.onInitialized != null)
			{
				Bid.Trace("<ds.DataTable.OnInitialized|INFO> %d#\n", this.ObjectID);
				this.onInitialized(this, EventArgs.Empty);
			}
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x0006E35C File Offset: 0x0006D75C
		internal IndexField[] ParseSortString(string sortString)
		{
			IndexField[] array = DataTable.zeroIndexField;
			if (sortString != null && 0 < sortString.Length)
			{
				string[] array2 = sortString.Split(new char[] { ',' });
				array = new IndexField[array2.Length];
				for (int i = 0; i < array2.Length; i++)
				{
					string text = array2[i].Trim();
					int length = text.Length;
					bool flag = false;
					if (length >= 5 && string.Compare(text, length - 4, " ASC", 0, 4, StringComparison.OrdinalIgnoreCase) == 0)
					{
						text = text.Substring(0, length - 4).Trim();
					}
					else if (length >= 6 && string.Compare(text, length - 5, " DESC", 0, 5, StringComparison.OrdinalIgnoreCase) == 0)
					{
						flag = true;
						text = text.Substring(0, length - 5).Trim();
					}
					if (text.StartsWith("[", StringComparison.Ordinal))
					{
						if (!text.EndsWith("]", StringComparison.Ordinal))
						{
							throw ExceptionBuilder.InvalidSortString(array2[i]);
						}
						text = text.Substring(1, text.Length - 2);
					}
					DataColumn dataColumn = this.Columns[text];
					if (dataColumn == null)
					{
						throw ExceptionBuilder.ColumnOutOfRange(text);
					}
					array[i] = new IndexField(dataColumn, flag);
				}
			}
			return array;
		}

		// Token: 0x06000D23 RID: 3363 RVA: 0x0006E47C File Offset: 0x0006D87C
		internal void RaisePropertyChanging(string name)
		{
			this.OnPropertyChanging(new PropertyChangedEventArgs(name));
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x0006E498 File Offset: 0x0006D898
		internal void RecordChanged(int record)
		{
			this.SetShadowIndexes();
			try
			{
				int count = this.shadowIndexes.Count;
				for (int i = 0; i < count; i++)
				{
					Index index = this.shadowIndexes[i];
					if (0 < index.RefCount)
					{
						index.RecordChanged(record);
					}
				}
			}
			finally
			{
				this.RestoreShadowIndexes();
			}
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x0006E508 File Offset: 0x0006D908
		internal void RecordChanged(int[] oldIndex, int[] newIndex)
		{
			this.SetShadowIndexes();
			try
			{
				int count = this.shadowIndexes.Count;
				for (int i = 0; i < count; i++)
				{
					Index index = this.shadowIndexes[i];
					if (0 < index.RefCount)
					{
						index.RecordChanged(oldIndex[i], newIndex[i]);
					}
				}
			}
			finally
			{
				this.RestoreShadowIndexes();
			}
		}

		// Token: 0x06000D26 RID: 3366 RVA: 0x0006E57C File Offset: 0x0006D97C
		internal void RecordStateChanged(int record, DataViewRowState oldState, DataViewRowState newState)
		{
			this.SetShadowIndexes();
			try
			{
				int count = this.shadowIndexes.Count;
				for (int i = 0; i < count; i++)
				{
					Index index = this.shadowIndexes[i];
					if (0 < index.RefCount)
					{
						index.RecordStateChanged(record, oldState, newState);
					}
				}
			}
			finally
			{
				this.RestoreShadowIndexes();
			}
		}

		// Token: 0x06000D27 RID: 3367 RVA: 0x0006E5EC File Offset: 0x0006D9EC
		internal void RecordStateChanged(int record1, DataViewRowState oldState1, DataViewRowState newState1, int record2, DataViewRowState oldState2, DataViewRowState newState2)
		{
			this.SetShadowIndexes();
			try
			{
				int count = this.shadowIndexes.Count;
				for (int i = 0; i < count; i++)
				{
					Index index = this.shadowIndexes[i];
					if (0 < index.RefCount)
					{
						if (record1 != -1 && record2 != -1)
						{
							index.RecordStateChanged(record1, oldState1, newState1, record2, oldState2, newState2);
						}
						else if (record1 != -1)
						{
							index.RecordStateChanged(record1, oldState1, newState1);
						}
						else if (record2 != -1)
						{
							index.RecordStateChanged(record2, oldState2, newState2);
						}
					}
				}
			}
			finally
			{
				this.RestoreShadowIndexes();
			}
		}

		// Token: 0x06000D28 RID: 3368 RVA: 0x0006E68C File Offset: 0x0006DA8C
		internal int[] RemoveRecordFromIndexes(DataRow row, DataRowVersion version)
		{
			int num = this.LiveIndexes.Count;
			int[] array = new int[num];
			int recordFromVersion = row.GetRecordFromVersion(version);
			DataViewRowState recordState = row.GetRecordState(recordFromVersion);
			while (--num >= 0)
			{
				if (row.HasVersion(version) && (recordState & this.indexes[num].RecordStates) != DataViewRowState.None)
				{
					int index = this.indexes[num].GetIndex(recordFromVersion);
					if (index > -1)
					{
						array[num] = index;
						this.indexes[num].DeleteRecordFromIndex(index);
					}
					else
					{
						array[num] = -1;
					}
				}
				else
				{
					array[num] = -1;
				}
			}
			return array;
		}

		// Token: 0x06000D29 RID: 3369 RVA: 0x0006E720 File Offset: 0x0006DB20
		internal int[] InsertRecordToIndexes(DataRow row, DataRowVersion version)
		{
			int num = this.LiveIndexes.Count;
			int[] array = new int[num];
			int recordFromVersion = row.GetRecordFromVersion(version);
			DataViewRowState recordState = row.GetRecordState(recordFromVersion);
			while (--num >= 0)
			{
				if (row.HasVersion(version))
				{
					if ((recordState & this.indexes[num].RecordStates) != DataViewRowState.None)
					{
						array[num] = this.indexes[num].InsertRecordToIndex(recordFromVersion);
					}
					else
					{
						array[num] = -1;
					}
				}
			}
			return array;
		}

		// Token: 0x06000D2A RID: 3370 RVA: 0x0006E794 File Offset: 0x0006DB94
		internal void SilentlySetValue(DataRow dr, DataColumn dc, DataRowVersion version, object newValue)
		{
			int recordFromVersion = dr.GetRecordFromVersion(version);
			if ((DataStorage.IsTypeCustomType(dc.DataType) && newValue != dc[recordFromVersion]) || !dc.CompareValueTo(recordFromVersion, newValue, true))
			{
				int[] array = dr.Table.RemoveRecordFromIndexes(dr, version);
				dc.SetValue(recordFromVersion, newValue);
				int[] array2 = dr.Table.InsertRecordToIndexes(dr, version);
				if (dr.HasVersion(version))
				{
					if (version != DataRowVersion.Original)
					{
						dr.Table.RecordChanged(array, array2);
					}
					if (dc.dependentColumns != null)
					{
						dc.Table.EvaluateDependentExpressions(dc.dependentColumns, dr, version, null);
					}
				}
			}
			dr.ResetLastChangedColumn();
		}

		/// <summary>Rolls back all changes that have been made to the table since it was loaded, or the last time <see cref="M:System.Data.DataTable.AcceptChanges" /> was called.</summary>
		// Token: 0x06000D2B RID: 3371 RVA: 0x0006E83C File Offset: 0x0006DC3C
		public void RejectChanges()
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<ds.DataTable.RejectChanges|API> %d#\n", this.ObjectID);
			try
			{
				DataRow[] array = new DataRow[this.Rows.Count];
				this.Rows.CopyTo(array, 0);
				for (int i = 0; i < array.Length; i++)
				{
					this.RollbackRow(array[i]);
				}
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x06000D2C RID: 3372 RVA: 0x0006E8B8 File Offset: 0x0006DCB8
		internal void RemoveRow(DataRow row, bool check)
		{
			if (row.rowID == -1L)
			{
				throw ExceptionBuilder.RowAlreadyRemoved();
			}
			if (check && this.dataSet != null)
			{
				ParentForeignKeyConstraintEnumerator parentForeignKeyConstraintEnumerator = new ParentForeignKeyConstraintEnumerator(this.dataSet, this);
				while (parentForeignKeyConstraintEnumerator.GetNext())
				{
					parentForeignKeyConstraintEnumerator.GetForeignKeyConstraint().CheckCanRemoveParentRow(row);
				}
			}
			int num = row.oldRecord;
			int newRecord = row.newRecord;
			DataViewRowState recordState = row.GetRecordState(num);
			DataViewRowState recordState2 = row.GetRecordState(newRecord);
			row.oldRecord = -1;
			row.newRecord = -1;
			if (num == newRecord)
			{
				num = -1;
			}
			this.RecordStateChanged(num, recordState, DataViewRowState.None, newRecord, recordState2, DataViewRowState.None);
			this.FreeRecord(ref num);
			this.FreeRecord(ref newRecord);
			row.rowID = -1L;
			this.Rows.ArrayRemove(row);
		}

		/// <summary>Resets the <see cref="T:System.Data.DataTable" /> to its original state. Reset removes all data, indexes, relations, and columns of the table. If a DataSet includes a DataTable, the table will still be part of the DataSet after the table is reset.</summary>
		// Token: 0x06000D2D RID: 3373 RVA: 0x0006E968 File Offset: 0x0006DD68
		public virtual void Reset()
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<ds.DataTable.Reset|API> %d#\n", this.ObjectID);
			try
			{
				this.Clear();
				this.ResetConstraints();
				DataRelationCollection dataRelationCollection = this.ParentRelations;
				int i = dataRelationCollection.Count;
				while (i > 0)
				{
					i--;
					dataRelationCollection.RemoveAt(i);
				}
				dataRelationCollection = this.ChildRelations;
				i = dataRelationCollection.Count;
				while (i > 0)
				{
					i--;
					dataRelationCollection.RemoveAt(i);
				}
				this.Columns.Clear();
				this.indexes.Clear();
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x06000D2E RID: 3374 RVA: 0x0006EA10 File Offset: 0x0006DE10
		internal void ResetIndexes()
		{
			this.ResetInternalIndexes(null);
		}

		// Token: 0x06000D2F RID: 3375 RVA: 0x0006EA24 File Offset: 0x0006DE24
		internal void ResetInternalIndexes(DataColumn column)
		{
			this.SetShadowIndexes();
			try
			{
				int count = this.shadowIndexes.Count;
				for (int i = 0; i < count; i++)
				{
					Index index = this.shadowIndexes[i];
					if (0 < index.RefCount)
					{
						if (column == null)
						{
							index.Reset();
						}
						else
						{
							bool flag = false;
							foreach (IndexField indexField in index.IndexFields)
							{
								if (column == indexField.Column)
								{
									flag = true;
									break;
								}
							}
							if (flag)
							{
								index.Reset();
							}
						}
					}
				}
			}
			finally
			{
				this.RestoreShadowIndexes();
			}
		}

		// Token: 0x06000D30 RID: 3376 RVA: 0x0006EAD4 File Offset: 0x0006DED4
		internal void RollbackRow(DataRow row)
		{
			row.CancelEdit();
			this.SetNewRecord(row, row.oldRecord, DataRowAction.Rollback, false, true, false);
		}

		// Token: 0x06000D31 RID: 3377 RVA: 0x0006EAF8 File Offset: 0x0006DEF8
		private DataRowChangeEventArgs RaiseRowChanged(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction)
		{
			try
			{
				if (this.UpdatingCurrent(eRow, eAction) && (this.IsTypedDataTable || this.onRowChangedDelegate != null))
				{
					args = this.OnRowChanged(args, eRow, eAction);
				}
				else if (DataRowAction.Delete == eAction && eRow.newRecord == -1 && (this.IsTypedDataTable || this.onRowDeletedDelegate != null))
				{
					if (args == null)
					{
						args = new DataRowChangeEventArgs(eRow, eAction);
					}
					this.OnRowDeleted(args);
				}
			}
			catch (Exception ex)
			{
				if (!ADP.IsCatchableExceptionType(ex))
				{
					throw;
				}
				ExceptionBuilder.TraceExceptionWithoutRethrow(ex);
			}
			return args;
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x0006EB90 File Offset: 0x0006DF90
		private DataRowChangeEventArgs RaiseRowChanging(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction)
		{
			if (this.UpdatingCurrent(eRow, eAction) && (this.IsTypedDataTable || this.onRowChangingDelegate != null))
			{
				eRow.inChangingEvent = true;
				try
				{
					return this.OnRowChanging(args, eRow, eAction);
				}
				finally
				{
					eRow.inChangingEvent = false;
				}
			}
			if (DataRowAction.Delete == eAction && eRow.newRecord != -1 && (this.IsTypedDataTable || this.onRowDeletingDelegate != null))
			{
				eRow.inDeletingEvent = true;
				try
				{
					if (args == null)
					{
						args = new DataRowChangeEventArgs(eRow, eAction);
					}
					this.OnRowDeleting(args);
				}
				finally
				{
					eRow.inDeletingEvent = false;
				}
			}
			return args;
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x0006EC4C File Offset: 0x0006E04C
		private DataRowChangeEventArgs RaiseRowChanging(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction, bool fireEvent)
		{
			if (this.EnforceConstraints && !this.inLoad)
			{
				int count = this.columnCollection.Count;
				for (int i = 0; i < count; i++)
				{
					DataColumn dataColumn = this.columnCollection[i];
					if (!dataColumn.Computed || eAction != DataRowAction.Add)
					{
						dataColumn.CheckColumnConstraint(eRow, eAction);
					}
				}
				int count2 = this.constraintCollection.Count;
				for (int j = 0; j < count2; j++)
				{
					this.constraintCollection[j].CheckConstraint(eRow, eAction);
				}
			}
			if (fireEvent)
			{
				args = this.RaiseRowChanging(args, eRow, eAction);
			}
			if (!this.inDataLoad && !this.MergingData && eAction != DataRowAction.Nothing && eAction != DataRowAction.ChangeOriginal)
			{
				this.CascadeAll(eRow, eAction);
			}
			return args;
		}

		/// <summary>Gets an array of all <see cref="T:System.Data.DataRow" /> objects.</summary>
		/// <returns>An array of <see cref="T:System.Data.DataRow" /> objects.</returns>
		// Token: 0x06000D34 RID: 3380 RVA: 0x0006ED00 File Offset: 0x0006E100
		public DataRow[] Select()
		{
			Bid.Trace("<ds.DataTable.Select|API> %d#\n", this.ObjectID);
			return new Select(this, "", "", DataViewRowState.CurrentRows).SelectRows();
		}

		/// <summary>Gets an array of all <see cref="T:System.Data.DataRow" /> objects that match the filter criteria.</summary>
		/// <param name="filterExpression">The criteria to use to filter the rows. For examples on how to filter rows, see DataView RowFilter Syntax [C#].</param>
		/// <returns>An array of <see cref="T:System.Data.DataRow" /> objects.</returns>
		// Token: 0x06000D35 RID: 3381 RVA: 0x0006ED34 File Offset: 0x0006E134
		public DataRow[] Select(string filterExpression)
		{
			Bid.Trace("<ds.DataTable.Select|API> %d#, filterExpression='%ls'\n", this.ObjectID, filterExpression);
			return new Select(this, filterExpression, "", DataViewRowState.CurrentRows).SelectRows();
		}

		/// <summary>Gets an array of all <see cref="T:System.Data.DataRow" /> objects that match the filter criteria, in the specified sort order.</summary>
		/// <param name="filterExpression">The criteria to use to filter the rows. For examples on how to filter rows, see DataView RowFilter Syntax [C#].</param>
		/// <param name="sort">A string specifying the column and sort direction.</param>
		/// <returns>An array of <see cref="T:System.Data.DataRow" /> objects matching the filter expression.</returns>
		// Token: 0x06000D36 RID: 3382 RVA: 0x0006ED68 File Offset: 0x0006E168
		public DataRow[] Select(string filterExpression, string sort)
		{
			Bid.Trace("<ds.DataTable.Select|API> %d#, filterExpression='%ls', sort='%ls'\n", this.ObjectID, filterExpression, sort);
			return new Select(this, filterExpression, sort, DataViewRowState.CurrentRows).SelectRows();
		}

		/// <summary>Gets an array of all <see cref="T:System.Data.DataRow" /> objects that match the filter in the order of the sort that match the specified state.</summary>
		/// <param name="filterExpression">The criteria to use to filter the rows. For examples on how to filter rows, see DataView RowFilter Syntax [C#].</param>
		/// <param name="sort">A string specifying the column and sort direction.</param>
		/// <param name="recordStates">One of the <see cref="T:System.Data.DataViewRowState" /> values.</param>
		/// <returns>An array of <see cref="T:System.Data.DataRow" /> objects.</returns>
		// Token: 0x06000D37 RID: 3383 RVA: 0x0006ED98 File Offset: 0x0006E198
		public DataRow[] Select(string filterExpression, string sort, DataViewRowState recordStates)
		{
			Bid.Trace("<ds.DataTable.Select|API> %d#, filterExpression='%ls', sort='%ls', recordStates=%d{ds.DataViewRowState}\n", this.ObjectID, filterExpression, sort, (int)recordStates);
			return new Select(this, filterExpression, sort, recordStates).SelectRows();
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x0006EDC8 File Offset: 0x0006E1C8
		internal void SetNewRecord(DataRow row, int proposedRecord, DataRowAction action = DataRowAction.Change, bool isInMerge = false, bool fireEvent = true, bool suppressEnsurePropertyChanged = false)
		{
			Exception ex = null;
			this.SetNewRecordWorker(row, proposedRecord, action, isInMerge, suppressEnsurePropertyChanged, -1, fireEvent, out ex);
			if (ex != null)
			{
				throw ex;
			}
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x0006EDF0 File Offset: 0x0006E1F0
		private void SetNewRecordWorker(DataRow row, int proposedRecord, DataRowAction action, bool isInMerge, bool suppressEnsurePropertyChanged, int position, bool fireEvent, out Exception deferredException)
		{
			deferredException = null;
			if (row.tempRecord != proposedRecord)
			{
				if (!this.inDataLoad)
				{
					row.CheckInTable();
					this.CheckNotModifying(row);
				}
				if (proposedRecord == row.newRecord)
				{
					if (isInMerge)
					{
						this.RaiseRowChanged(null, row, action);
					}
					return;
				}
				row.tempRecord = proposedRecord;
			}
			DataRowChangeEventArgs e = null;
			try
			{
				row._action = action;
				e = this.RaiseRowChanging(null, row, action, fireEvent);
			}
			catch
			{
				row.tempRecord = -1;
				throw;
			}
			finally
			{
				row._action = DataRowAction.Nothing;
			}
			row.tempRecord = -1;
			int num = row.newRecord;
			int num2 = ((proposedRecord != -1) ? proposedRecord : ((row.RowState != DataRowState.Unchanged) ? row.oldRecord : (-1)));
			if (action == DataRowAction.Add)
			{
				if (position == -1)
				{
					this.Rows.ArrayAdd(row);
				}
				else
				{
					this.Rows.ArrayInsert(row, position);
				}
			}
			List<DataRow> list = null;
			if ((action == DataRowAction.Delete || action == DataRowAction.Change) && this.dependentColumns != null && this.dependentColumns.Count > 0)
			{
				list = new List<DataRow>();
				for (int i = 0; i < this.ParentRelations.Count; i++)
				{
					DataRelation dataRelation = this.ParentRelations[i];
					if (dataRelation.ChildTable == row.Table)
					{
						list.InsertRange(list.Count, row.GetParentRows(dataRelation));
					}
				}
				for (int j = 0; j < this.ChildRelations.Count; j++)
				{
					DataRelation dataRelation2 = this.ChildRelations[j];
					if (dataRelation2.ParentTable == row.Table)
					{
						list.InsertRange(list.Count, row.GetChildRows(dataRelation2));
					}
				}
			}
			if (!suppressEnsurePropertyChanged && !row.HasPropertyChanged && row.newRecord != proposedRecord && -1 != proposedRecord && -1 != row.newRecord)
			{
				row.LastChangedColumn = null;
				row.LastChangedColumn = null;
			}
			if (this.LiveIndexes.Count != 0)
			{
				if (-1 == num && -1 != proposedRecord && -1 != row.oldRecord && proposedRecord != row.oldRecord)
				{
					num = row.oldRecord;
				}
				DataViewRowState recordState = row.GetRecordState(num);
				DataViewRowState recordState2 = row.GetRecordState(num2);
				row.newRecord = proposedRecord;
				if (proposedRecord != -1)
				{
					this.recordManager[proposedRecord] = row;
				}
				DataViewRowState recordState3 = row.GetRecordState(num);
				DataViewRowState recordState4 = row.GetRecordState(num2);
				this.RecordStateChanged(num, recordState, recordState3, num2, recordState2, recordState4);
			}
			else
			{
				row.newRecord = proposedRecord;
				if (proposedRecord != -1)
				{
					this.recordManager[proposedRecord] = row;
				}
			}
			row.ResetLastChangedColumn();
			if (-1 != num && num != row.oldRecord && num != row.tempRecord && num != row.newRecord && row == this.recordManager[num])
			{
				this.FreeRecord(ref num);
			}
			if (row.RowState == DataRowState.Detached && row.rowID != -1L)
			{
				this.RemoveRow(row, false);
			}
			if (this.dependentColumns != null && this.dependentColumns.Count > 0)
			{
				try
				{
					this.EvaluateExpressions(row, action, list);
				}
				catch (Exception ex)
				{
					if (action != DataRowAction.Add)
					{
						throw ex;
					}
					deferredException = ex;
				}
			}
			try
			{
				if (fireEvent)
				{
					this.RaiseRowChanged(e, row, action);
				}
			}
			catch (Exception ex2)
			{
				if (!ADP.IsCatchableExceptionType(ex2))
				{
					throw;
				}
				ExceptionBuilder.TraceExceptionWithoutRethrow(ex2);
			}
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x0006F158 File Offset: 0x0006E558
		internal void SetOldRecord(DataRow row, int proposedRecord)
		{
			if (!this.inDataLoad)
			{
				row.CheckInTable();
				this.CheckNotModifying(row);
			}
			if (proposedRecord == row.oldRecord)
			{
				return;
			}
			int num = row.oldRecord;
			try
			{
				if (this.LiveIndexes.Count != 0)
				{
					if (-1 == num && -1 != proposedRecord && -1 != row.newRecord && proposedRecord != row.newRecord)
					{
						num = row.newRecord;
					}
					DataViewRowState recordState = row.GetRecordState(num);
					DataViewRowState recordState2 = row.GetRecordState(proposedRecord);
					row.oldRecord = proposedRecord;
					if (proposedRecord != -1)
					{
						this.recordManager[proposedRecord] = row;
					}
					DataViewRowState recordState3 = row.GetRecordState(num);
					DataViewRowState recordState4 = row.GetRecordState(proposedRecord);
					this.RecordStateChanged(num, recordState, recordState3, proposedRecord, recordState2, recordState4);
				}
				else
				{
					row.oldRecord = proposedRecord;
					if (proposedRecord != -1)
					{
						this.recordManager[proposedRecord] = row;
					}
				}
			}
			finally
			{
				if (num != -1 && num != row.tempRecord && num != row.oldRecord && num != row.newRecord)
				{
					this.FreeRecord(ref num);
				}
				if (row.RowState == DataRowState.Detached && row.rowID != -1L)
				{
					this.RemoveRow(row, false);
				}
			}
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x0006F27C File Offset: 0x0006E67C
		private void RestoreShadowIndexes()
		{
			this.shadowCount--;
			if (this.shadowCount == 0)
			{
				this.shadowIndexes = null;
			}
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x0006F2A8 File Offset: 0x0006E6A8
		private void SetShadowIndexes()
		{
			if (this.shadowIndexes == null)
			{
				this.shadowIndexes = this.LiveIndexes;
				this.shadowCount = 1;
				return;
			}
			this.shadowCount++;
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x0006F2E0 File Offset: 0x0006E6E0
		internal void ShadowIndexCopy()
		{
			if (this.shadowIndexes == this.indexes)
			{
				this.shadowIndexes = new List<Index>(this.indexes);
			}
		}

		/// <summary>Gets the <see cref="P:System.Data.DataTable.TableName" /> and <see cref="P:System.Data.DataTable.DisplayExpression" />, if there is one as a concatenated string.</summary>
		/// <returns>A string consisting of the <see cref="P:System.Data.DataTable.TableName" /> and the <see cref="P:System.Data.DataTable.DisplayExpression" /> values.</returns>
		// Token: 0x06000D3E RID: 3390 RVA: 0x0006F30C File Offset: 0x0006E70C
		public override string ToString()
		{
			if (this.displayExpression == null)
			{
				return this.TableName;
			}
			return this.TableName + " + " + this.DisplayExpressionInternal;
		}

		/// <summary>Turns off notifications, index maintenance, and constraints while loading data.</summary>
		// Token: 0x06000D3F RID: 3391 RVA: 0x0006F340 File Offset: 0x0006E740
		public void BeginLoadData()
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<ds.DataTable.BeginLoadData|API> %d#\n", this.ObjectID);
			try
			{
				if (!this.inDataLoad)
				{
					this.inDataLoad = true;
					this.loadIndex = null;
					this.initialLoad = this.Rows.Count == 0;
					if (this.initialLoad)
					{
						this.SuspendIndexEvents();
					}
					else
					{
						if (this.primaryKey != null)
						{
							this.loadIndex = this.primaryKey.Key.GetSortIndex(DataViewRowState.OriginalRows);
						}
						if (this.loadIndex != null)
						{
							this.loadIndex.AddRef();
						}
					}
					if (this.DataSet != null)
					{
						this.savedEnforceConstraints = this.DataSet.EnforceConstraints;
						this.DataSet.EnforceConstraints = false;
					}
					else
					{
						this.EnforceConstraints = false;
					}
				}
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		/// <summary>Turns on notifications, index maintenance, and constraints after loading data.</summary>
		// Token: 0x06000D40 RID: 3392 RVA: 0x0006F428 File Offset: 0x0006E828
		public void EndLoadData()
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<ds.DataTable.EndLoadData|API> %d#\n", this.ObjectID);
			try
			{
				if (this.inDataLoad)
				{
					if (this.loadIndex != null)
					{
						this.loadIndex.RemoveRef();
					}
					if (this.loadIndexwithOriginalAdded != null)
					{
						this.loadIndexwithOriginalAdded.RemoveRef();
					}
					if (this.loadIndexwithCurrentDeleted != null)
					{
						this.loadIndexwithCurrentDeleted.RemoveRef();
					}
					this.loadIndex = null;
					this.loadIndexwithOriginalAdded = null;
					this.loadIndexwithCurrentDeleted = null;
					this.inDataLoad = false;
					this.RestoreIndexEvents(false);
					if (this.DataSet != null)
					{
						this.DataSet.EnforceConstraints = this.savedEnforceConstraints;
					}
					else
					{
						this.EnforceConstraints = true;
					}
				}
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		/// <summary>Finds and updates a specific row. If no matching row is found, a new row is created using the given values.</summary>
		/// <param name="values">An array of values used to create the new row.</param>
		/// <param name="fAcceptChanges">
		///   <see langword="true" /> to accept changes; otherwise <see langword="false" />.</param>
		/// <returns>The new <see cref="T:System.Data.DataRow" />.</returns>
		/// <exception cref="T:System.ArgumentException">The array is larger than the number of columns in the table.</exception>
		/// <exception cref="T:System.InvalidCastException">A value doesn't match its respective column type.</exception>
		/// <exception cref="T:System.Data.ConstraintException">Adding the row invalidates a constraint.</exception>
		/// <exception cref="T:System.Data.NoNullAllowedException">Attempting to put a null in a column where <see cref="P:System.Data.DataColumn.AllowDBNull" /> is false.</exception>
		// Token: 0x06000D41 RID: 3393 RVA: 0x0006F4FC File Offset: 0x0006E8FC
		public DataRow LoadDataRow(object[] values, bool fAcceptChanges)
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<ds.DataTable.LoadDataRow|API> %d#, fAcceptChanges=%d{bool}\n", this.ObjectID, fAcceptChanges);
			DataRow dataRow2;
			try
			{
				if (this.inDataLoad)
				{
					int num = this.NewRecordFromArray(values);
					DataRow dataRow;
					if (this.loadIndex != null)
					{
						int num2 = this.loadIndex.FindRecord(num);
						if (num2 != -1)
						{
							int record = this.loadIndex.GetRecord(num2);
							dataRow = this.recordManager[record];
							dataRow.CancelEdit();
							if (dataRow.RowState == DataRowState.Deleted)
							{
								this.SetNewRecord(dataRow, dataRow.oldRecord, DataRowAction.Rollback, false, true, false);
							}
							this.SetNewRecord(dataRow, num, DataRowAction.Change, false, true, false);
							if (fAcceptChanges)
							{
								dataRow.AcceptChanges();
							}
							return dataRow;
						}
					}
					dataRow = this.NewRow(num);
					this.AddRow(dataRow);
					if (fAcceptChanges)
					{
						dataRow.AcceptChanges();
					}
					dataRow2 = dataRow;
				}
				else
				{
					DataRow dataRow = this.UpdatingAdd(values);
					if (fAcceptChanges)
					{
						dataRow.AcceptChanges();
					}
					dataRow2 = dataRow;
				}
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
			return dataRow2;
		}

		/// <summary>Finds and updates a specific row. If no matching row is found, a new row is created using the given values.</summary>
		/// <param name="values">An array of values used to create the new row.</param>
		/// <param name="loadOption">Used to determine how the array values are applied to the corresponding values in an existing row.</param>
		/// <returns>The new <see cref="T:System.Data.DataRow" />.</returns>
		// Token: 0x06000D42 RID: 3394 RVA: 0x0006F5F4 File Offset: 0x0006E9F4
		public DataRow LoadDataRow(object[] values, LoadOption loadOption)
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<ds.DataTable.LoadDataRow|API> %d#, loadOption=%d{ds.LoadOption}\n", this.ObjectID, (int)loadOption);
			DataRow dataRow2;
			try
			{
				Index index = null;
				if (this.primaryKey != null)
				{
					if (loadOption == LoadOption.Upsert)
					{
						if (this.loadIndexwithCurrentDeleted == null)
						{
							this.loadIndexwithCurrentDeleted = this.primaryKey.Key.GetSortIndex(DataViewRowState.Unchanged | DataViewRowState.Added | DataViewRowState.Deleted | DataViewRowState.ModifiedCurrent);
							if (this.loadIndexwithCurrentDeleted != null)
							{
								this.loadIndexwithCurrentDeleted.AddRef();
							}
						}
						index = this.loadIndexwithCurrentDeleted;
					}
					else
					{
						if (this.loadIndexwithOriginalAdded == null)
						{
							this.loadIndexwithOriginalAdded = this.primaryKey.Key.GetSortIndex(DataViewRowState.Unchanged | DataViewRowState.Added | DataViewRowState.Deleted | DataViewRowState.ModifiedOriginal);
							if (this.loadIndexwithOriginalAdded != null)
							{
								this.loadIndexwithOriginalAdded.AddRef();
							}
						}
						index = this.loadIndexwithOriginalAdded;
					}
				}
				if (this.inDataLoad && !this.AreIndexEventsSuspended)
				{
					this.SuspendIndexEvents();
				}
				DataRow dataRow = this.LoadRow(values, loadOption, index);
				dataRow2 = dataRow;
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
			return dataRow2;
		}

		// Token: 0x06000D43 RID: 3395 RVA: 0x0006F6EC File Offset: 0x0006EAEC
		internal DataRow UpdatingAdd(object[] values)
		{
			Index index = null;
			if (this.primaryKey != null)
			{
				index = this.primaryKey.Key.GetSortIndex(DataViewRowState.OriginalRows);
			}
			if (index == null)
			{
				return this.Rows.Add(values);
			}
			int num = this.NewRecordFromArray(values);
			int num2 = index.FindRecord(num);
			if (num2 != -1)
			{
				int record = index.GetRecord(num2);
				DataRow dataRow = this.recordManager[record];
				dataRow.RejectChanges();
				this.SetNewRecord(dataRow, num, DataRowAction.Change, false, true, false);
				return dataRow;
			}
			DataRow dataRow2 = this.NewRow(num);
			this.Rows.Add(dataRow2);
			return dataRow2;
		}

		// Token: 0x06000D44 RID: 3396 RVA: 0x0006F784 File Offset: 0x0006EB84
		internal bool UpdatingCurrent(DataRow row, DataRowAction action)
		{
			return action == DataRowAction.Add || action == DataRowAction.Change || action == DataRowAction.Rollback || action == DataRowAction.ChangeOriginal || action == DataRowAction.ChangeCurrentAndOriginal;
		}

		// Token: 0x06000D45 RID: 3397 RVA: 0x0006F7AC File Offset: 0x0006EBAC
		internal DataColumn AddUniqueKey(int position)
		{
			if (this._colUnique != null)
			{
				return this._colUnique;
			}
			DataColumn[] array = this.PrimaryKey;
			if (array.Length == 1)
			{
				return array[0];
			}
			string text = XMLSchema.GenUniqueColumnName(this.TableName + "_Id", this);
			DataColumn dataColumn = new DataColumn(text, typeof(int), null, MappingType.Hidden);
			dataColumn.Prefix = this.tablePrefix;
			dataColumn.AutoIncrement = true;
			dataColumn.AllowDBNull = false;
			dataColumn.Unique = true;
			if (position == -1)
			{
				this.Columns.Add(dataColumn);
			}
			else
			{
				for (int i = this.Columns.Count - 1; i >= position; i--)
				{
					this.Columns[i].SetOrdinalInternal(i + 1);
				}
				this.Columns.AddAt(position, dataColumn);
				dataColumn.SetOrdinalInternal(position);
			}
			if (array.Length == 0)
			{
				this.PrimaryKey = new DataColumn[] { dataColumn };
			}
			this._colUnique = dataColumn;
			return this._colUnique;
		}

		// Token: 0x06000D46 RID: 3398 RVA: 0x0006F898 File Offset: 0x0006EC98
		internal DataColumn AddUniqueKey()
		{
			return this.AddUniqueKey(-1);
		}

		// Token: 0x06000D47 RID: 3399 RVA: 0x0006F8AC File Offset: 0x0006ECAC
		internal DataColumn AddForeignKey(DataColumn parentKey)
		{
			string text = XMLSchema.GenUniqueColumnName(parentKey.ColumnName, this);
			DataColumn dataColumn = new DataColumn(text, parentKey.DataType, null, MappingType.Hidden);
			this.Columns.Add(dataColumn);
			return dataColumn;
		}

		// Token: 0x06000D48 RID: 3400 RVA: 0x0006F8E4 File Offset: 0x0006ECE4
		internal void UpdatePropertyDescriptorCollectionCache()
		{
			this.propertyDescriptorCollectionCache = null;
		}

		// Token: 0x06000D49 RID: 3401 RVA: 0x0006F8F8 File Offset: 0x0006ECF8
		internal PropertyDescriptorCollection GetPropertyDescriptorCollection(Attribute[] attributes)
		{
			if (this.propertyDescriptorCollectionCache == null)
			{
				int count = this.Columns.Count;
				int count2 = this.ChildRelations.Count;
				PropertyDescriptor[] array = new PropertyDescriptor[count + count2];
				for (int i = 0; i < count; i++)
				{
					array[i] = new DataColumnPropertyDescriptor(this.Columns[i]);
				}
				for (int j = 0; j < count2; j++)
				{
					array[count + j] = new DataRelationPropertyDescriptor(this.ChildRelations[j]);
				}
				this.propertyDescriptorCollectionCache = new PropertyDescriptorCollection(array);
			}
			return this.propertyDescriptorCollectionCache;
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000D4A RID: 3402 RVA: 0x0006F988 File Offset: 0x0006ED88
		// (set) Token: 0x06000D4B RID: 3403 RVA: 0x0006F9B0 File Offset: 0x0006EDB0
		internal XmlQualifiedName TypeName
		{
			get
			{
				if (this.typeName != null)
				{
					return (XmlQualifiedName)this.typeName;
				}
				return XmlQualifiedName.Empty;
			}
			set
			{
				this.typeName = value;
			}
		}

		/// <summary>Merge the specified <see cref="T:System.Data.DataTable" /> with the current <see cref="T:System.Data.DataTable" />.</summary>
		/// <param name="table">The <see cref="T:System.Data.DataTable" /> to be merged with the current <see cref="T:System.Data.DataTable" />.</param>
		// Token: 0x06000D4C RID: 3404 RVA: 0x0006F9C4 File Offset: 0x0006EDC4
		public void Merge(DataTable table)
		{
			this.Merge(table, false, MissingSchemaAction.Add);
		}

		/// <summary>Merge the specified <see cref="T:System.Data.DataTable" /> with the current <see langword="DataTable" />, indicating whether to preserve changes in the current <see langword="DataTable" />.</summary>
		/// <param name="table">The <see langword="DataTable" /> to be merged with the current <see langword="DataTable" />.</param>
		/// <param name="preserveChanges">
		///   <see langword="true" />, to preserve changes in the current <see langword="DataTable" />; otherwise <see langword="false" />.</param>
		// Token: 0x06000D4D RID: 3405 RVA: 0x0006F9DC File Offset: 0x0006EDDC
		public void Merge(DataTable table, bool preserveChanges)
		{
			this.Merge(table, preserveChanges, MissingSchemaAction.Add);
		}

		/// <summary>Merge the specified <see cref="T:System.Data.DataTable" /> with the current <see langword="DataTable" />, indicating whether to preserve changes and how to handle missing schema in the current <see langword="DataTable" />.</summary>
		/// <param name="table">The <see cref="T:System.Data.DataTable" /> to be merged with the current <see cref="T:System.Data.DataTable" />.</param>
		/// <param name="preserveChanges">
		///   <see langword="true" />, to preserve changes in the current <see cref="T:System.Data.DataTable" />; otherwise <see langword="false" />.</param>
		/// <param name="missingSchemaAction">One of the <see cref="T:System.Data.MissingSchemaAction" /> values.</param>
		// Token: 0x06000D4E RID: 3406 RVA: 0x0006F9F4 File Offset: 0x0006EDF4
		public void Merge(DataTable table, bool preserveChanges, MissingSchemaAction missingSchemaAction)
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<ds.DataTable.Merge|API> %d#, table=%d, preserveChanges=%d{bool}, missingSchemaAction=%d{ds.MissingSchemaAction}\n", this.ObjectID, (table != null) ? table.ObjectID : 0, preserveChanges, (int)missingSchemaAction);
			try
			{
				if (table == null)
				{
					throw ExceptionBuilder.ArgumentNull("table");
				}
				if (missingSchemaAction - MissingSchemaAction.Add > 3)
				{
					throw ADP.InvalidMissingSchemaAction(missingSchemaAction);
				}
				Merger merger = new Merger(this, preserveChanges, missingSchemaAction);
				merger.MergeTable(table);
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		/// <summary>Fills a <see cref="T:System.Data.DataTable" /> with values from a data source using the supplied <see cref="T:System.Data.IDataReader" />. If the <see cref="T:System.Data.DataTable" /> already contains rows, the incoming data from the data source is merged with the existing rows.</summary>
		/// <param name="reader">An <see cref="T:System.Data.IDataReader" /> that provides a result set.</param>
		// Token: 0x06000D4F RID: 3407 RVA: 0x0006FA74 File Offset: 0x0006EE74
		public void Load(IDataReader reader)
		{
			this.Load(reader, LoadOption.PreserveChanges, null);
		}

		/// <summary>Fills a <see cref="T:System.Data.DataTable" /> with values from a data source using the supplied <see cref="T:System.Data.IDataReader" />. If the <see langword="DataTable" /> already contains rows, the incoming data from the data source is merged with the existing rows according to the value of the <paramref name="loadOption" /> parameter.</summary>
		/// <param name="reader">An <see cref="T:System.Data.IDataReader" /> that provides one or more result sets.</param>
		/// <param name="loadOption">A value from the <see cref="T:System.Data.LoadOption" /> enumeration that indicates how rows already in the <see cref="T:System.Data.DataTable" /> are combined with incoming rows that share the same primary key.</param>
		// Token: 0x06000D50 RID: 3408 RVA: 0x0006FA8C File Offset: 0x0006EE8C
		public void Load(IDataReader reader, LoadOption loadOption)
		{
			this.Load(reader, loadOption, null);
		}

		/// <summary>Fills a <see cref="T:System.Data.DataTable" /> with values from a data source using the supplied <see cref="T:System.Data.IDataReader" /> using an error-handling delegate.</summary>
		/// <param name="reader">A <see cref="T:System.Data.IDataReader" /> that provides a result set.</param>
		/// <param name="loadOption">A value from the <see cref="T:System.Data.LoadOption" /> enumeration that indicates how rows already in the <see cref="T:System.Data.DataTable" /> are combined with incoming rows that share the same primary key.</param>
		/// <param name="errorHandler">A <see cref="T:System.Data.FillErrorEventHandler" /> delegate to call when an error occurs while loading data.</param>
		// Token: 0x06000D51 RID: 3409 RVA: 0x0006FAA4 File Offset: 0x0006EEA4
		public virtual void Load(IDataReader reader, LoadOption loadOption, FillErrorEventHandler errorHandler)
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<ds.DataTable.Load|API> %d#, loadOption=%d{ds.LoadOption}\n", this.ObjectID, (int)loadOption);
			try
			{
				if (this.PrimaryKey.Length == 0)
				{
					DataTableReader dataTableReader = reader as DataTableReader;
					if (dataTableReader != null && dataTableReader.CurrentDataTable == this)
					{
						return;
					}
				}
				LoadAdapter loadAdapter = new LoadAdapter();
				loadAdapter.FillLoadOption = loadOption;
				loadAdapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;
				if (errorHandler != null)
				{
					loadAdapter.FillError += errorHandler;
				}
				loadAdapter.FillFromReader(new DataTable[] { this }, reader, 0, 0);
				if (!reader.IsClosed && !reader.NextResult())
				{
					reader.Close();
				}
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x0006FB50 File Offset: 0x0006EF50
		private DataRow LoadRow(object[] values, LoadOption loadOption, Index searchIndex)
		{
			DataRow dataRow = null;
			int num2;
			if (searchIndex != null)
			{
				int[] array = new int[0];
				if (this.primaryKey != null)
				{
					array = new int[this.primaryKey.ColumnsReference.Length];
					for (int i = 0; i < this.primaryKey.ColumnsReference.Length; i++)
					{
						array[i] = this.primaryKey.ColumnsReference[i].Ordinal;
					}
				}
				object[] array2 = new object[array.Length];
				for (int j = 0; j < array.Length; j++)
				{
					array2[j] = values[array[j]];
				}
				Range range = searchIndex.FindRecords(array2);
				if (!range.IsNull)
				{
					int num = 0;
					for (int k = range.Min; k <= range.Max; k++)
					{
						int record = searchIndex.GetRecord(k);
						dataRow = this.recordManager[record];
						num2 = this.NewRecordFromArray(values);
						for (int l = 0; l < values.Length; l++)
						{
							if (values[l] == null)
							{
								this.columnCollection[l].Copy(record, num2);
							}
						}
						for (int m = values.Length; m < this.columnCollection.Count; m++)
						{
							this.columnCollection[m].Copy(record, num2);
						}
						if (loadOption != LoadOption.Upsert || dataRow.RowState != DataRowState.Deleted)
						{
							this.SetDataRowWithLoadOption(dataRow, num2, loadOption, true);
						}
						else
						{
							num++;
						}
					}
					if (num == 0)
					{
						return dataRow;
					}
				}
			}
			num2 = this.NewRecordFromArray(values);
			dataRow = this.NewRow(num2);
			DataRowAction dataRowAction;
			if (loadOption - LoadOption.OverwriteChanges > 1)
			{
				if (loadOption != LoadOption.Upsert)
				{
					throw ExceptionBuilder.ArgumentOutOfRange("LoadOption");
				}
				dataRowAction = DataRowAction.Add;
			}
			else
			{
				dataRowAction = DataRowAction.ChangeCurrentAndOriginal;
			}
			DataRowChangeEventArgs e = this.RaiseRowChanging(null, dataRow, dataRowAction);
			this.InsertRow(dataRow, -1L, -1, false);
			if (loadOption - LoadOption.OverwriteChanges > 1)
			{
				if (loadOption != LoadOption.Upsert)
				{
					throw ExceptionBuilder.ArgumentOutOfRange("LoadOption");
				}
			}
			else
			{
				this.SetOldRecord(dataRow, num2);
			}
			this.RaiseRowChanged(e, dataRow, dataRowAction);
			return dataRow;
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x0006FD34 File Offset: 0x0006F134
		private void SetDataRowWithLoadOption(DataRow dataRow, int recordNo, LoadOption loadOption, bool checkReadOnly)
		{
			bool flag = false;
			if (checkReadOnly)
			{
				foreach (object obj in this.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					if (dataColumn.ReadOnly && !dataColumn.Computed)
					{
						switch (loadOption)
						{
						case LoadOption.OverwriteChanges:
							if (dataRow[dataColumn, DataRowVersion.Current] != dataColumn[recordNo] || dataRow[dataColumn, DataRowVersion.Original] != dataColumn[recordNo])
							{
								flag = true;
							}
							break;
						case LoadOption.PreserveChanges:
							if (dataRow[dataColumn, DataRowVersion.Original] != dataColumn[recordNo])
							{
								flag = true;
							}
							break;
						case LoadOption.Upsert:
							if (dataRow[dataColumn, DataRowVersion.Current] != dataColumn[recordNo])
							{
								flag = true;
							}
							break;
						}
					}
				}
			}
			DataRowChangeEventArgs e = null;
			DataRowAction dataRowAction = DataRowAction.Nothing;
			int tempRecord = dataRow.tempRecord;
			dataRow.tempRecord = recordNo;
			switch (loadOption)
			{
			case LoadOption.OverwriteChanges:
				dataRowAction = DataRowAction.ChangeCurrentAndOriginal;
				break;
			case LoadOption.PreserveChanges:
			{
				DataRowState rowState = dataRow.RowState;
				if (rowState == DataRowState.Unchanged)
				{
					dataRowAction = DataRowAction.ChangeCurrentAndOriginal;
				}
				else
				{
					dataRowAction = DataRowAction.ChangeOriginal;
				}
				break;
			}
			case LoadOption.Upsert:
			{
				DataRowState rowState2 = dataRow.RowState;
				if (rowState2 != DataRowState.Unchanged)
				{
					if (rowState2 == DataRowState.Deleted)
					{
						break;
					}
				}
				else
				{
					using (IEnumerator enumerator2 = dataRow.Table.Columns.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj2 = enumerator2.Current;
							DataColumn dataColumn2 = (DataColumn)obj2;
							if (dataColumn2.Compare(dataRow.newRecord, recordNo) != 0)
							{
								dataRowAction = DataRowAction.Change;
								break;
							}
						}
						break;
					}
				}
				dataRowAction = DataRowAction.Change;
				break;
			}
			default:
				throw ExceptionBuilder.ArgumentOutOfRange("LoadOption");
			}
			try
			{
				e = this.RaiseRowChanging(null, dataRow, dataRowAction);
				if (dataRowAction == DataRowAction.Nothing)
				{
					dataRow.inChangingEvent = true;
					try
					{
						e = this.OnRowChanging(e, dataRow, dataRowAction);
					}
					finally
					{
						dataRow.inChangingEvent = false;
					}
				}
			}
			finally
			{
				if (DataRowState.Detached == dataRow.RowState)
				{
					if (-1 != tempRecord)
					{
						this.FreeRecord(ref tempRecord);
					}
				}
				else if (dataRow.tempRecord != recordNo)
				{
					if (-1 != tempRecord)
					{
						this.FreeRecord(ref tempRecord);
					}
					if (-1 != recordNo)
					{
						this.FreeRecord(ref recordNo);
					}
					recordNo = dataRow.tempRecord;
				}
				else
				{
					dataRow.tempRecord = tempRecord;
				}
			}
			if (dataRow.tempRecord != -1)
			{
				dataRow.CancelEdit();
			}
			switch (loadOption)
			{
			case LoadOption.OverwriteChanges:
				this.SetNewRecord(dataRow, recordNo, DataRowAction.Change, false, false, false);
				this.SetOldRecord(dataRow, recordNo);
				break;
			case LoadOption.PreserveChanges:
				if (dataRow.RowState == DataRowState.Unchanged)
				{
					this.SetOldRecord(dataRow, recordNo);
					this.SetNewRecord(dataRow, recordNo, DataRowAction.Change, false, false, false);
				}
				else
				{
					this.SetOldRecord(dataRow, recordNo);
				}
				break;
			case LoadOption.Upsert:
				if (dataRow.RowState == DataRowState.Unchanged)
				{
					this.SetNewRecord(dataRow, recordNo, DataRowAction.Change, false, false, false);
					if (!dataRow.HasChanges())
					{
						this.SetOldRecord(dataRow, recordNo);
					}
				}
				else
				{
					if (dataRow.RowState == DataRowState.Deleted)
					{
						dataRow.RejectChanges();
					}
					this.SetNewRecord(dataRow, recordNo, DataRowAction.Change, false, false, false);
				}
				break;
			default:
				throw ExceptionBuilder.ArgumentOutOfRange("LoadOption");
			}
			if (flag)
			{
				string @string = Res.GetString("Load_ReadOnlyDataModified");
				if (dataRow.RowError.Length == 0)
				{
					dataRow.RowError = @string;
				}
				else
				{
					dataRow.RowError = dataRow.RowError + " ]:[ " + @string;
				}
				foreach (object obj3 in this.Columns)
				{
					DataColumn dataColumn3 = (DataColumn)obj3;
					if (dataColumn3.ReadOnly && !dataColumn3.Computed)
					{
						dataRow.SetColumnError(dataColumn3, @string);
					}
				}
			}
			e = this.RaiseRowChanged(e, dataRow, dataRowAction);
			if (dataRowAction == DataRowAction.Nothing)
			{
				dataRow.inChangingEvent = true;
				try
				{
					this.OnRowChanged(e, dataRow, dataRowAction);
				}
				finally
				{
					dataRow.inChangingEvent = false;
				}
			}
		}

		/// <summary>Returns a <see cref="T:System.Data.DataTableReader" /> corresponding to the data within this <see cref="T:System.Data.DataTable" />.</summary>
		/// <returns>A <see cref="T:System.Data.DataTableReader" /> containing one result set, corresponding to the source <see cref="T:System.Data.DataTable" /> instance.</returns>
		// Token: 0x06000D54 RID: 3412 RVA: 0x00070160 File Offset: 0x0006F560
		public DataTableReader CreateDataReader()
		{
			return new DataTableReader(this);
		}

		/// <summary>Writes the current contents of the <see cref="T:System.Data.DataTable" /> as XML using the specified <see cref="T:System.IO.Stream" />.</summary>
		/// <param name="stream">The stream to which the data will be written.</param>
		// Token: 0x06000D55 RID: 3413 RVA: 0x00070174 File Offset: 0x0006F574
		public void WriteXml(Stream stream)
		{
			this.WriteXml(stream, XmlWriteMode.IgnoreSchema, false);
		}

		/// <summary>Writes the current contents of the <see cref="T:System.Data.DataTable" /> as XML using the specified <see cref="T:System.IO.Stream" />. To save the data for the table and all its descendants, set the <paramref name="writeHierarchy" /> parameter to <see langword="true" />.</summary>
		/// <param name="stream">The stream to which the data will be written.</param>
		/// <param name="writeHierarchy">If <see langword="true" />, write the contents of the current table and all its descendants. If <see langword="false" /> (the default value), write the data for the current table only.</param>
		// Token: 0x06000D56 RID: 3414 RVA: 0x0007018C File Offset: 0x0006F58C
		public void WriteXml(Stream stream, bool writeHierarchy)
		{
			this.WriteXml(stream, XmlWriteMode.IgnoreSchema, writeHierarchy);
		}

		/// <summary>Writes the current contents of the <see cref="T:System.Data.DataTable" /> as XML using the specified <see cref="T:System.IO.TextWriter" />.</summary>
		/// <param name="writer">The <see cref="T:System.IO.TextWriter" /> with which to write the content.</param>
		// Token: 0x06000D57 RID: 3415 RVA: 0x000701A4 File Offset: 0x0006F5A4
		public void WriteXml(TextWriter writer)
		{
			this.WriteXml(writer, XmlWriteMode.IgnoreSchema, false);
		}

		/// <summary>Writes the current contents of the <see cref="T:System.Data.DataTable" /> as XML using the specified <see cref="T:System.IO.TextWriter" />. To save the data for the table and all its descendants, set the <paramref name="writeHierarchy" /> parameter to <see langword="true" />.</summary>
		/// <param name="writer">The <see cref="T:System.IO.TextWriter" /> with which to write the content.</param>
		/// <param name="writeHierarchy">If <see langword="true" />, write the contents of the current table and all its descendants. If <see langword="false" /> (the default value), write the data for the current table only.</param>
		// Token: 0x06000D58 RID: 3416 RVA: 0x000701BC File Offset: 0x0006F5BC
		public void WriteXml(TextWriter writer, bool writeHierarchy)
		{
			this.WriteXml(writer, XmlWriteMode.IgnoreSchema, writeHierarchy);
		}

		/// <summary>Writes the current contents of the <see cref="T:System.Data.DataTable" /> as XML using the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="writer">The <see cref="T:System.Xml.XmlWriter" /> with which to write the contents.</param>
		// Token: 0x06000D59 RID: 3417 RVA: 0x000701D4 File Offset: 0x0006F5D4
		public void WriteXml(XmlWriter writer)
		{
			this.WriteXml(writer, XmlWriteMode.IgnoreSchema, false);
		}

		/// <summary>Writes the current contents of the <see cref="T:System.Data.DataTable" /> as XML using the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="writer">The <see cref="T:System.Xml.XmlWriter" /> with which to write the contents.</param>
		/// <param name="writeHierarchy">If <see langword="true" />, write the contents of the current table and all its descendants. If <see langword="false" /> (the default value), write the data for the current table only.</param>
		// Token: 0x06000D5A RID: 3418 RVA: 0x000701EC File Offset: 0x0006F5EC
		public void WriteXml(XmlWriter writer, bool writeHierarchy)
		{
			this.WriteXml(writer, XmlWriteMode.IgnoreSchema, writeHierarchy);
		}

		/// <summary>Writes the current contents of the <see cref="T:System.Data.DataTable" /> as XML using the specified file.</summary>
		/// <param name="fileName">The file to which to write the XML data.</param>
		// Token: 0x06000D5B RID: 3419 RVA: 0x00070204 File Offset: 0x0006F604
		public void WriteXml(string fileName)
		{
			this.WriteXml(fileName, XmlWriteMode.IgnoreSchema, false);
		}

		/// <summary>Writes the current contents of the <see cref="T:System.Data.DataTable" /> as XML using the specified file. To save the data for the table and all its descendants, set the <paramref name="writeHierarchy" /> parameter to <see langword="true" />.</summary>
		/// <param name="fileName">The file to which to write the XML data.</param>
		/// <param name="writeHierarchy">If <see langword="true" />, write the contents of the current table and all its descendants. If <see langword="false" /> (the default value), write the data for the current table only.</param>
		// Token: 0x06000D5C RID: 3420 RVA: 0x0007021C File Offset: 0x0006F61C
		public void WriteXml(string fileName, bool writeHierarchy)
		{
			this.WriteXml(fileName, XmlWriteMode.IgnoreSchema, writeHierarchy);
		}

		/// <summary>Writes the current data, and optionally the schema, for the <see cref="T:System.Data.DataTable" /> to the specified file using the specified <see cref="T:System.Data.XmlWriteMode" />. To write the schema, set the value for the <paramref name="mode" /> parameter to <see langword="WriteSchema" />.</summary>
		/// <param name="stream">The stream to which the data will be written.</param>
		/// <param name="mode">One of the <see cref="T:System.Data.XmlWriteMode" /> values.</param>
		// Token: 0x06000D5D RID: 3421 RVA: 0x00070234 File Offset: 0x0006F634
		public void WriteXml(Stream stream, XmlWriteMode mode)
		{
			this.WriteXml(stream, mode, false);
		}

		/// <summary>Writes the current data, and optionally the schema, for the <see cref="T:System.Data.DataTable" /> to the specified file using the specified <see cref="T:System.Data.XmlWriteMode" />. To write the schema, set the value for the <paramref name="mode" /> parameter to <see langword="WriteSchema" />. To save the data for the table and all its descendants, set the <paramref name="writeHierarchy" /> parameter to <see langword="true" />.</summary>
		/// <param name="stream">The stream to which the data will be written.</param>
		/// <param name="mode">One of the <see cref="T:System.Data.XmlWriteMode" /> values.</param>
		/// <param name="writeHierarchy">If <see langword="true" />, write the contents of the current table and all its descendants. If <see langword="false" /> (the default value), write the data for the current table only.</param>
		// Token: 0x06000D5E RID: 3422 RVA: 0x0007024C File Offset: 0x0006F64C
		public void WriteXml(Stream stream, XmlWriteMode mode, bool writeHierarchy)
		{
			if (stream != null)
			{
				this.WriteXml(new XmlTextWriter(stream, null)
				{
					Formatting = Formatting.Indented
				}, mode, writeHierarchy);
			}
		}

		/// <summary>Writes the current data, and optionally the schema, for the <see cref="T:System.Data.DataTable" /> using the specified <see cref="T:System.IO.TextWriter" /> and <see cref="T:System.Data.XmlWriteMode" />. To write the schema, set the value for the <paramref name="mode" /> parameter to <see langword="WriteSchema" />.</summary>
		/// <param name="writer">The <see cref="T:System.IO.TextWriter" /> used to write the document.</param>
		/// <param name="mode">One of the <see cref="T:System.Data.XmlWriteMode" /> values.</param>
		// Token: 0x06000D5F RID: 3423 RVA: 0x00070274 File Offset: 0x0006F674
		public void WriteXml(TextWriter writer, XmlWriteMode mode)
		{
			this.WriteXml(writer, mode, false);
		}

		/// <summary>Writes the current data, and optionally the schema, for the <see cref="T:System.Data.DataTable" /> using the specified <see cref="T:System.IO.TextWriter" /> and <see cref="T:System.Data.XmlWriteMode" />. To write the schema, set the value for the <paramref name="mode" /> parameter to <see langword="WriteSchema" />. To save the data for the table and all its descendants, set the <paramref name="writeHierarchy" /> parameter to <see langword="true" />.</summary>
		/// <param name="writer">The <see cref="T:System.IO.TextWriter" /> used to write the document.</param>
		/// <param name="mode">One of the <see cref="T:System.Data.XmlWriteMode" /> values.</param>
		/// <param name="writeHierarchy">If <see langword="true" />, write the contents of the current table and all its descendants. If <see langword="false" /> (the default value), write the data for the current table only.</param>
		// Token: 0x06000D60 RID: 3424 RVA: 0x0007028C File Offset: 0x0006F68C
		public void WriteXml(TextWriter writer, XmlWriteMode mode, bool writeHierarchy)
		{
			if (writer != null)
			{
				this.WriteXml(new XmlTextWriter(writer)
				{
					Formatting = Formatting.Indented
				}, mode, writeHierarchy);
			}
		}

		/// <summary>Writes the current data, and optionally the schema, for the <see cref="T:System.Data.DataTable" /> using the specified <see cref="T:System.Xml.XmlWriter" /> and <see cref="T:System.Data.XmlWriteMode" />. To write the schema, set the value for the <paramref name="mode" /> parameter to <see langword="WriteSchema" />.</summary>
		/// <param name="writer">The <see cref="T:System.Xml.XmlWriter" /> used to write the document.</param>
		/// <param name="mode">One of the <see cref="T:System.Data.XmlWriteMode" /> values.</param>
		// Token: 0x06000D61 RID: 3425 RVA: 0x000702B4 File Offset: 0x0006F6B4
		public void WriteXml(XmlWriter writer, XmlWriteMode mode)
		{
			this.WriteXml(writer, mode, false);
		}

		/// <summary>Writes the current data, and optionally the schema, for the <see cref="T:System.Data.DataTable" /> using the specified <see cref="T:System.Xml.XmlWriter" /> and <see cref="T:System.Data.XmlWriteMode" />. To write the schema, set the value for the <paramref name="mode" /> parameter to <see langword="WriteSchema" />. To save the data for the table and all its descendants, set the <paramref name="writeHierarchy" /> parameter to <see langword="true" />.</summary>
		/// <param name="writer">The <see cref="T:System.Xml.XmlWriter" /> used to write the document.</param>
		/// <param name="mode">One of the <see cref="T:System.Data.XmlWriteMode" /> values.</param>
		/// <param name="writeHierarchy">If <see langword="true" />, write the contents of the current table and all its descendants. If <see langword="false" /> (the default value), write the data for the current table only.</param>
		// Token: 0x06000D62 RID: 3426 RVA: 0x000702CC File Offset: 0x0006F6CC
		public void WriteXml(XmlWriter writer, XmlWriteMode mode, bool writeHierarchy)
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<ds.DataTable.WriteXml|API> %d#, mode=%d{ds.XmlWriteMode}\n", this.ObjectID, (int)mode);
			try
			{
				if (this.tableName.Length == 0)
				{
					throw ExceptionBuilder.CanNotSerializeDataTableWithEmptyName();
				}
				if (writer != null)
				{
					if (mode == XmlWriteMode.DiffGram)
					{
						new NewDiffgramGen(this, writeHierarchy).Save(writer, this);
					}
					else if (mode == XmlWriteMode.WriteSchema)
					{
						DataSet dataSet = null;
						string text = this.tableNamespace;
						if (this.DataSet == null)
						{
							dataSet = new DataSet();
							dataSet.SetLocaleValue(this._culture, this._cultureUserSet);
							dataSet.CaseSensitive = this.CaseSensitive;
							dataSet.Namespace = this.Namespace;
							dataSet.RemotingFormat = this.RemotingFormat;
							dataSet.Tables.Add(this);
						}
						if (writer != null)
						{
							XmlDataTreeWriter xmlDataTreeWriter = new XmlDataTreeWriter(this, writeHierarchy);
							xmlDataTreeWriter.Save(writer, true);
						}
						if (dataSet != null)
						{
							dataSet.Tables.Remove(this);
							this.tableNamespace = text;
						}
					}
					else
					{
						XmlDataTreeWriter xmlDataTreeWriter2 = new XmlDataTreeWriter(this, writeHierarchy);
						xmlDataTreeWriter2.Save(writer, false);
					}
				}
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		/// <summary>Writes the current data, and optionally the schema, for the <see cref="T:System.Data.DataTable" /> using the specified file and <see cref="T:System.Data.XmlWriteMode" />. To write the schema, set the value for the <paramref name="mode" /> parameter to <see langword="WriteSchema" />.</summary>
		/// <param name="fileName">The name of the file to which the data will be written.</param>
		/// <param name="mode">One of the <see cref="T:System.Data.XmlWriteMode" /> values.</param>
		// Token: 0x06000D63 RID: 3427 RVA: 0x000703DC File Offset: 0x0006F7DC
		public void WriteXml(string fileName, XmlWriteMode mode)
		{
			this.WriteXml(fileName, mode, false);
		}

		/// <summary>Writes the current data, and optionally the schema, for the <see cref="T:System.Data.DataTable" /> using the specified file and <see cref="T:System.Data.XmlWriteMode" />. To write the schema, set the value for the <paramref name="mode" /> parameter to <see langword="WriteSchema" />. To save the data for the table and all its descendants, set the <paramref name="writeHierarchy" /> parameter to <see langword="true" />.</summary>
		/// <param name="fileName">The name of the file to which the data will be written.</param>
		/// <param name="mode">One of the <see cref="T:System.Data.XmlWriteMode" /> values.</param>
		/// <param name="writeHierarchy">If <see langword="true" />, write the contents of the current table and all its descendants. If <see langword="false" /> (the default value), write the data for the current table only.</param>
		// Token: 0x06000D64 RID: 3428 RVA: 0x000703F4 File Offset: 0x0006F7F4
		public void WriteXml(string fileName, XmlWriteMode mode, bool writeHierarchy)
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<ds.DataTable.WriteXml|API> %d#, fileName='%ls', mode=%d{ds.XmlWriteMode}\n", this.ObjectID, fileName, (int)mode);
			try
			{
				using (XmlTextWriter xmlTextWriter = new XmlTextWriter(fileName, null))
				{
					xmlTextWriter.Formatting = Formatting.Indented;
					xmlTextWriter.WriteStartDocument(true);
					this.WriteXml(xmlTextWriter, mode, writeHierarchy);
					xmlTextWriter.WriteEndDocument();
				}
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		/// <summary>Writes the current data structure of the <see cref="T:System.Data.DataTable" /> as an XML schema to the specified stream.</summary>
		/// <param name="stream">The stream to which the XML schema will be written.</param>
		// Token: 0x06000D65 RID: 3429 RVA: 0x00070484 File Offset: 0x0006F884
		public void WriteXmlSchema(Stream stream)
		{
			this.WriteXmlSchema(stream, false);
		}

		/// <summary>Writes the current data structure of the <see cref="T:System.Data.DataTable" /> as an XML schema to the specified stream. To save the schema for the table and all its descendants, set the <paramref name="writeHierarchy" /> parameter to <see langword="true" />.</summary>
		/// <param name="stream">The stream to which the XML schema will be written.</param>
		/// <param name="writeHierarchy">If <see langword="true" />, write the schema of the current table and all its descendants. If <see langword="false" /> (the default value), write the schema for the current table only.</param>
		// Token: 0x06000D66 RID: 3430 RVA: 0x0007049C File Offset: 0x0006F89C
		public void WriteXmlSchema(Stream stream, bool writeHierarchy)
		{
			if (stream == null)
			{
				return;
			}
			this.WriteXmlSchema(new XmlTextWriter(stream, null)
			{
				Formatting = Formatting.Indented
			}, writeHierarchy);
		}

		/// <summary>Writes the current data structure of the <see cref="T:System.Data.DataTable" /> as an XML schema using the specified <see cref="T:System.IO.TextWriter" />.</summary>
		/// <param name="writer">The <see cref="T:System.IO.TextWriter" /> with which to write.</param>
		// Token: 0x06000D67 RID: 3431 RVA: 0x000704C4 File Offset: 0x0006F8C4
		public void WriteXmlSchema(TextWriter writer)
		{
			this.WriteXmlSchema(writer, false);
		}

		/// <summary>Writes the current data structure of the <see cref="T:System.Data.DataTable" /> as an XML schema using the specified <see cref="T:System.IO.TextWriter" />. To save the schema for the table and all its descendants, set the <paramref name="writeHierarchy" /> parameter to <see langword="true" />.</summary>
		/// <param name="writer">The <see cref="T:System.IO.TextWriter" /> with which to write.</param>
		/// <param name="writeHierarchy">If <see langword="true" />, write the schema of the current table and all its descendants. If <see langword="false" /> (the default value), write the schema for the current table only.</param>
		// Token: 0x06000D68 RID: 3432 RVA: 0x000704DC File Offset: 0x0006F8DC
		public void WriteXmlSchema(TextWriter writer, bool writeHierarchy)
		{
			if (writer == null)
			{
				return;
			}
			this.WriteXmlSchema(new XmlTextWriter(writer)
			{
				Formatting = Formatting.Indented
			}, writeHierarchy);
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x00070504 File Offset: 0x0006F904
		private bool CheckForClosureOnExpressions(DataTable dt, bool writeHierarchy)
		{
			List<DataTable> list = new List<DataTable>();
			list.Add(dt);
			if (writeHierarchy)
			{
				this.CreateTableList(dt, list);
			}
			return this.CheckForClosureOnExpressionTables(list);
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x00070530 File Offset: 0x0006F930
		private bool CheckForClosureOnExpressionTables(List<DataTable> tableList)
		{
			foreach (DataTable dataTable in tableList)
			{
				foreach (object obj in dataTable.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					if (dataColumn.Expression.Length != 0)
					{
						DataColumn[] dependency = dataColumn.DataExpression.GetDependency();
						for (int i = 0; i < dependency.Length; i++)
						{
							if (!tableList.Contains(dependency[i].Table))
							{
								return false;
							}
						}
					}
				}
			}
			return true;
		}

		/// <summary>Writes the current data structure of the <see cref="T:System.Data.DataTable" /> as an XML schema using the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="writer">The <see cref="T:System.Xml.XmlWriter" /> to use.</param>
		// Token: 0x06000D6B RID: 3435 RVA: 0x0007061C File Offset: 0x0006FA1C
		public void WriteXmlSchema(XmlWriter writer)
		{
			this.WriteXmlSchema(writer, false);
		}

		/// <summary>Writes the current data structure of the <see cref="T:System.Data.DataTable" /> as an XML schema using the specified <see cref="T:System.Xml.XmlWriter" />. To save the schema for the table and all its descendants, set the <paramref name="writeHierarchy" /> parameter to <see langword="true" />.</summary>
		/// <param name="writer">The <see cref="T:System.Xml.XmlWriter" /> used to write the document.</param>
		/// <param name="writeHierarchy">If <see langword="true" />, write the schema of the current table and all its descendants. If <see langword="false" /> (the default value), write the schema for the current table only.</param>
		// Token: 0x06000D6C RID: 3436 RVA: 0x00070634 File Offset: 0x0006FA34
		public void WriteXmlSchema(XmlWriter writer, bool writeHierarchy)
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<ds.DataTable.WriteXmlSchema|API> %d#\n", this.ObjectID);
			try
			{
				if (this.tableName.Length == 0)
				{
					throw ExceptionBuilder.CanNotSerializeDataTableWithEmptyName();
				}
				if (!this.CheckForClosureOnExpressions(this, writeHierarchy))
				{
					throw ExceptionBuilder.CanNotSerializeDataTableHierarchy();
				}
				DataSet dataSet = null;
				string text = this.tableNamespace;
				if (this.DataSet == null)
				{
					dataSet = new DataSet();
					dataSet.SetLocaleValue(this._culture, this._cultureUserSet);
					dataSet.CaseSensitive = this.CaseSensitive;
					dataSet.Namespace = this.Namespace;
					dataSet.RemotingFormat = this.RemotingFormat;
					dataSet.Tables.Add(this);
				}
				if (writer != null)
				{
					XmlTreeGen xmlTreeGen = new XmlTreeGen(SchemaFormat.Public);
					xmlTreeGen.Save(null, this, writer, writeHierarchy);
				}
				if (dataSet != null)
				{
					dataSet.Tables.Remove(this);
					this.tableNamespace = text;
				}
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		/// <summary>Writes the current data structure of the <see cref="T:System.Data.DataTable" /> as an XML schema to the specified file.</summary>
		/// <param name="fileName">The name of the file to use.</param>
		// Token: 0x06000D6D RID: 3437 RVA: 0x00070720 File Offset: 0x0006FB20
		public void WriteXmlSchema(string fileName)
		{
			this.WriteXmlSchema(fileName, false);
		}

		/// <summary>Writes the current data structure of the <see cref="T:System.Data.DataTable" /> as an XML schema to the specified file. To save the schema for the table and all its descendants, set the <paramref name="writeHierarchy" /> parameter to <see langword="true" />.</summary>
		/// <param name="fileName">The name of the file to use.</param>
		/// <param name="writeHierarchy">If <see langword="true" />, write the schema of the current table and all its descendants. If <see langword="false" /> (the default value), write the schema for the current table only.</param>
		// Token: 0x06000D6E RID: 3438 RVA: 0x00070738 File Offset: 0x0006FB38
		public void WriteXmlSchema(string fileName, bool writeHierarchy)
		{
			XmlTextWriter xmlTextWriter = new XmlTextWriter(fileName, null);
			try
			{
				xmlTextWriter.Formatting = Formatting.Indented;
				xmlTextWriter.WriteStartDocument(true);
				this.WriteXmlSchema(xmlTextWriter, writeHierarchy);
				xmlTextWriter.WriteEndDocument();
			}
			finally
			{
				xmlTextWriter.Close();
			}
		}

		/// <summary>Reads XML schema and data into the <see cref="T:System.Data.DataTable" /> using the specified <see cref="T:System.IO.Stream" />.</summary>
		/// <param name="stream">An object that derives from <see cref="T:System.IO.Stream" /></param>
		/// <returns>The <see cref="T:System.Data.XmlReadMode" /> used to read the data.</returns>
		// Token: 0x06000D6F RID: 3439 RVA: 0x00070790 File Offset: 0x0006FB90
		public XmlReadMode ReadXml(Stream stream)
		{
			if (stream == null)
			{
				return XmlReadMode.Auto;
			}
			return this.ReadXml(new XmlTextReader(stream)
			{
				XmlResolver = null
			}, false);
		}

		/// <summary>Reads XML schema and data into the <see cref="T:System.Data.DataTable" /> using the specified <see cref="T:System.IO.TextReader" />.</summary>
		/// <param name="reader">The <see cref="T:System.IO.TextReader" /> that will be used to read the data.</param>
		/// <returns>The <see cref="T:System.Data.XmlReadMode" /> used to read the data.</returns>
		// Token: 0x06000D70 RID: 3440 RVA: 0x000707B8 File Offset: 0x0006FBB8
		public XmlReadMode ReadXml(TextReader reader)
		{
			if (reader == null)
			{
				return XmlReadMode.Auto;
			}
			return this.ReadXml(new XmlTextReader(reader)
			{
				XmlResolver = null
			}, false);
		}

		/// <summary>Reads XML schema and data into the <see cref="T:System.Data.DataTable" /> from the specified file.</summary>
		/// <param name="fileName">The name of the file from which to read the data.</param>
		/// <returns>The <see cref="T:System.Data.XmlReadMode" /> used to read the data.</returns>
		// Token: 0x06000D71 RID: 3441 RVA: 0x000707E0 File Offset: 0x0006FBE0
		public XmlReadMode ReadXml(string fileName)
		{
			XmlTextReader xmlTextReader = new XmlTextReader(fileName);
			xmlTextReader.XmlResolver = null;
			XmlReadMode xmlReadMode;
			try
			{
				xmlReadMode = this.ReadXml(xmlTextReader, false);
			}
			finally
			{
				xmlTextReader.Close();
			}
			return xmlReadMode;
		}

		/// <summary>Reads XML Schema and Data into the <see cref="T:System.Data.DataTable" /> using the specified <see cref="T:System.Xml.XmlReader" />.</summary>
		/// <param name="reader">The <see cref="T:System.Xml.XmlReader" /> that will be used to read the data.</param>
		/// <returns>The <see cref="T:System.Data.XmlReadMode" /> used to read the data.</returns>
		// Token: 0x06000D72 RID: 3442 RVA: 0x0007082C File Offset: 0x0006FC2C
		public XmlReadMode ReadXml(XmlReader reader)
		{
			return this.ReadXml(reader, false);
		}

		// Token: 0x06000D73 RID: 3443 RVA: 0x00070844 File Offset: 0x0006FC44
		private void RestoreConstraint(bool originalEnforceConstraint)
		{
			if (this.DataSet != null)
			{
				this.DataSet.EnforceConstraints = originalEnforceConstraint;
				return;
			}
			this.EnforceConstraints = originalEnforceConstraint;
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x00070870 File Offset: 0x0006FC70
		private bool IsEmptyXml(XmlReader reader)
		{
			if (reader.IsEmptyElement)
			{
				if (reader.AttributeCount == 0 || (reader.LocalName == "diffgram" && reader.NamespaceURI == "urn:schemas-microsoft-com:xml-diffgram-v1"))
				{
					return true;
				}
				if (reader.AttributeCount == 1)
				{
					reader.MoveToAttribute(0);
					if (this.Namespace == reader.Value && this.Prefix == reader.LocalName && reader.Prefix == "xmlns" && reader.NamespaceURI == "http://www.w3.org/2000/xmlns/")
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x00070914 File Offset: 0x0006FD14
		internal XmlReadMode ReadXml(XmlReader reader, bool denyResolving)
		{
			IDisposable disposable = null;
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<ds.DataTable.ReadXml|INFO> %d#, denyResolving=%d{bool}\n", this.ObjectID, denyResolving);
			XmlReadMode xmlReadMode2;
			try
			{
				disposable = TypeLimiter.EnterRestrictedScope(this);
				DataTable.RowDiffIdUsageSection rowDiffIdUsageSection = default(DataTable.RowDiffIdUsageSection);
				try
				{
					bool flag = false;
					bool flag2 = false;
					bool flag3 = false;
					XmlReadMode xmlReadMode = XmlReadMode.Auto;
					rowDiffIdUsageSection.Prepare(this);
					if (reader == null)
					{
						xmlReadMode2 = xmlReadMode;
					}
					else
					{
						bool flag4;
						if (this.DataSet != null)
						{
							flag4 = this.DataSet.EnforceConstraints;
							this.DataSet.EnforceConstraints = false;
						}
						else
						{
							flag4 = this.EnforceConstraints;
							this.EnforceConstraints = false;
						}
						if (reader is XmlTextReader)
						{
							((XmlTextReader)reader).WhitespaceHandling = WhitespaceHandling.Significant;
						}
						XmlDocument xmlDocument = new XmlDocument();
						XmlDataLoader xmlDataLoader = null;
						reader.MoveToContent();
						if (this.Columns.Count == 0 && this.IsEmptyXml(reader))
						{
							reader.Read();
							xmlReadMode2 = xmlReadMode;
						}
						else
						{
							if (reader.NodeType == XmlNodeType.Element)
							{
								int depth = reader.Depth;
								if (reader.LocalName == "diffgram" && reader.NamespaceURI == "urn:schemas-microsoft-com:xml-diffgram-v1")
								{
									if (this.Columns.Count != 0)
									{
										this.ReadXmlDiffgram(reader);
										this.ReadEndElement(reader);
										this.RestoreConstraint(flag4);
										return XmlReadMode.DiffGram;
									}
									if (reader.IsEmptyElement)
									{
										reader.Read();
										return XmlReadMode.DiffGram;
									}
									throw ExceptionBuilder.DataTableInferenceNotSupported();
								}
								else
								{
									if (reader.LocalName == "Schema" && reader.NamespaceURI == "urn:schemas-microsoft-com:xml-data")
									{
										this.ReadXDRSchema(reader);
										this.RestoreConstraint(flag4);
										return XmlReadMode.ReadSchema;
									}
									if (reader.LocalName == "schema" && reader.NamespaceURI == "http://www.w3.org/2001/XMLSchema")
									{
										this.ReadXmlSchema(reader, denyResolving);
										this.RestoreConstraint(flag4);
										return XmlReadMode.ReadSchema;
									}
									if (reader.LocalName == "schema" && reader.NamespaceURI.StartsWith("http://www.w3.org/", StringComparison.Ordinal))
									{
										if (this.DataSet != null)
										{
											this.DataSet.RestoreEnforceConstraints(flag4);
										}
										else
										{
											this.enforceConstraints = flag4;
										}
										throw ExceptionBuilder.DataSetUnsupportedSchema("http://www.w3.org/2001/XMLSchema");
									}
									XmlElement xmlElement = xmlDocument.CreateElement(reader.Prefix, reader.LocalName, reader.NamespaceURI);
									if (reader.HasAttributes)
									{
										int attributeCount = reader.AttributeCount;
										for (int i = 0; i < attributeCount; i++)
										{
											reader.MoveToAttribute(i);
											if (reader.NamespaceURI.Equals("http://www.w3.org/2000/xmlns/"))
											{
												xmlElement.SetAttribute(reader.Name, reader.GetAttribute(i));
											}
											else
											{
												XmlAttribute xmlAttribute = xmlElement.SetAttributeNode(reader.LocalName, reader.NamespaceURI);
												xmlAttribute.Prefix = reader.Prefix;
												xmlAttribute.Value = reader.GetAttribute(i);
											}
										}
									}
									reader.Read();
									while (this.MoveToElement(reader, depth))
									{
										if (reader.LocalName == "diffgram" && reader.NamespaceURI == "urn:schemas-microsoft-com:xml-diffgram-v1")
										{
											this.ReadXmlDiffgram(reader);
											this.ReadEndElement(reader);
											this.RestoreConstraint(flag4);
											return XmlReadMode.DiffGram;
										}
										if (!flag2 && !flag && reader.LocalName == "Schema" && reader.NamespaceURI == "urn:schemas-microsoft-com:xml-data")
										{
											this.ReadXDRSchema(reader);
											flag2 = true;
											flag3 = true;
										}
										else if (reader.LocalName == "schema" && reader.NamespaceURI == "http://www.w3.org/2001/XMLSchema")
										{
											this.ReadXmlSchema(reader, denyResolving);
											flag2 = true;
										}
										else
										{
											if (reader.LocalName == "schema" && reader.NamespaceURI.StartsWith("http://www.w3.org/", StringComparison.Ordinal))
											{
												if (this.DataSet != null)
												{
													this.DataSet.RestoreEnforceConstraints(flag4);
												}
												else
												{
													this.enforceConstraints = flag4;
												}
												throw ExceptionBuilder.DataSetUnsupportedSchema("http://www.w3.org/2001/XMLSchema");
											}
											if (reader.LocalName == "diffgram" && reader.NamespaceURI == "urn:schemas-microsoft-com:xml-diffgram-v1")
											{
												this.ReadXmlDiffgram(reader);
												xmlReadMode = XmlReadMode.DiffGram;
											}
											else
											{
												flag = true;
												if (!flag2 && this.Columns.Count == 0)
												{
													XmlNode xmlNode = xmlDocument.ReadNode(reader);
													xmlElement.AppendChild(xmlNode);
												}
												else
												{
													if (xmlDataLoader == null)
													{
														xmlDataLoader = new XmlDataLoader(this, flag3, xmlElement, false);
													}
													xmlDataLoader.LoadData(reader);
													if (flag2)
													{
														xmlReadMode = XmlReadMode.ReadSchema;
													}
													else
													{
														xmlReadMode = XmlReadMode.IgnoreSchema;
													}
												}
											}
										}
									}
									this.ReadEndElement(reader);
									xmlDocument.AppendChild(xmlElement);
									if (!flag2 && this.Columns.Count == 0)
									{
										if (this.IsEmptyXml(reader))
										{
											reader.Read();
											return xmlReadMode;
										}
										throw ExceptionBuilder.DataTableInferenceNotSupported();
									}
									else if (xmlDataLoader == null)
									{
										xmlDataLoader = new XmlDataLoader(this, flag3, false);
									}
								}
							}
							this.RestoreConstraint(flag4);
							xmlReadMode2 = xmlReadMode;
						}
					}
				}
				finally
				{
				}
			}
			finally
			{
				if (disposable != null)
				{
					disposable.Dispose();
				}
				Bid.ScopeLeave(ref intPtr);
			}
			return xmlReadMode2;
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x00070DF8 File Offset: 0x000701F8
		internal XmlReadMode ReadXml(XmlReader reader, XmlReadMode mode, bool denyResolving)
		{
			IDisposable disposable = null;
			DataTable.RowDiffIdUsageSection rowDiffIdUsageSection = default(DataTable.RowDiffIdUsageSection);
			XmlReadMode xmlReadMode2;
			try
			{
				disposable = TypeLimiter.EnterRestrictedScope(this);
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				int num = -1;
				XmlReadMode xmlReadMode = mode;
				rowDiffIdUsageSection.Prepare(this);
				if (reader == null)
				{
					xmlReadMode2 = xmlReadMode;
				}
				else
				{
					bool flag4;
					if (this.DataSet != null)
					{
						flag4 = this.DataSet.EnforceConstraints;
						this.DataSet.EnforceConstraints = false;
					}
					else
					{
						flag4 = this.EnforceConstraints;
						this.EnforceConstraints = false;
					}
					if (reader is XmlTextReader)
					{
						((XmlTextReader)reader).WhitespaceHandling = WhitespaceHandling.Significant;
					}
					XmlDocument xmlDocument = new XmlDocument();
					if (mode != XmlReadMode.Fragment && reader.NodeType == XmlNodeType.Element)
					{
						num = reader.Depth;
					}
					reader.MoveToContent();
					if (this.Columns.Count == 0 && this.IsEmptyXml(reader))
					{
						reader.Read();
						xmlReadMode2 = xmlReadMode;
					}
					else
					{
						XmlDataLoader xmlDataLoader = null;
						if (reader.NodeType == XmlNodeType.Element)
						{
							XmlElement xmlElement;
							if (mode == XmlReadMode.Fragment)
							{
								xmlDocument.AppendChild(xmlDocument.CreateElement("ds_sqlXmlWraPPeR"));
								xmlElement = xmlDocument.DocumentElement;
							}
							else
							{
								if (reader.LocalName == "diffgram" && reader.NamespaceURI == "urn:schemas-microsoft-com:xml-diffgram-v1")
								{
									if (mode == XmlReadMode.DiffGram || mode == XmlReadMode.IgnoreSchema)
									{
										if (this.Columns.Count == 0)
										{
											if (reader.IsEmptyElement)
											{
												reader.Read();
												return XmlReadMode.DiffGram;
											}
											throw ExceptionBuilder.DataTableInferenceNotSupported();
										}
										else
										{
											this.ReadXmlDiffgram(reader);
											this.ReadEndElement(reader);
										}
									}
									else
									{
										reader.Skip();
									}
									this.RestoreConstraint(flag4);
									return xmlReadMode;
								}
								if (reader.LocalName == "Schema" && reader.NamespaceURI == "urn:schemas-microsoft-com:xml-data")
								{
									if (mode != XmlReadMode.IgnoreSchema && mode != XmlReadMode.InferSchema)
									{
										this.ReadXDRSchema(reader);
									}
									else
									{
										reader.Skip();
									}
									this.RestoreConstraint(flag4);
									return xmlReadMode;
								}
								if (reader.LocalName == "schema" && reader.NamespaceURI == "http://www.w3.org/2001/XMLSchema")
								{
									if (mode != XmlReadMode.IgnoreSchema && mode != XmlReadMode.InferSchema)
									{
										this.ReadXmlSchema(reader, denyResolving);
									}
									else
									{
										reader.Skip();
									}
									this.RestoreConstraint(flag4);
									return xmlReadMode;
								}
								if (reader.LocalName == "schema" && reader.NamespaceURI.StartsWith("http://www.w3.org/", StringComparison.Ordinal))
								{
									if (this.DataSet != null)
									{
										this.DataSet.RestoreEnforceConstraints(flag4);
									}
									else
									{
										this.enforceConstraints = flag4;
									}
									throw ExceptionBuilder.DataSetUnsupportedSchema("http://www.w3.org/2001/XMLSchema");
								}
								xmlElement = xmlDocument.CreateElement(reader.Prefix, reader.LocalName, reader.NamespaceURI);
								if (reader.HasAttributes)
								{
									int attributeCount = reader.AttributeCount;
									for (int i = 0; i < attributeCount; i++)
									{
										reader.MoveToAttribute(i);
										if (reader.NamespaceURI.Equals("http://www.w3.org/2000/xmlns/"))
										{
											xmlElement.SetAttribute(reader.Name, reader.GetAttribute(i));
										}
										else
										{
											XmlAttribute xmlAttribute = xmlElement.SetAttributeNode(reader.LocalName, reader.NamespaceURI);
											xmlAttribute.Prefix = reader.Prefix;
											xmlAttribute.Value = reader.GetAttribute(i);
										}
									}
								}
								reader.Read();
							}
							while (this.MoveToElement(reader, num))
							{
								if (reader.LocalName == "Schema" && reader.NamespaceURI == "urn:schemas-microsoft-com:xml-data")
								{
									if (!flag && !flag2 && mode != XmlReadMode.IgnoreSchema && mode != XmlReadMode.InferSchema)
									{
										this.ReadXDRSchema(reader);
										flag = true;
										flag3 = true;
									}
									else
									{
										reader.Skip();
									}
								}
								else if (reader.LocalName == "schema" && reader.NamespaceURI == "http://www.w3.org/2001/XMLSchema")
								{
									if (mode != XmlReadMode.IgnoreSchema && mode != XmlReadMode.InferSchema)
									{
										this.ReadXmlSchema(reader, denyResolving);
										flag = true;
									}
									else
									{
										reader.Skip();
									}
								}
								else if (reader.LocalName == "diffgram" && reader.NamespaceURI == "urn:schemas-microsoft-com:xml-diffgram-v1")
								{
									if (mode == XmlReadMode.DiffGram || mode == XmlReadMode.IgnoreSchema)
									{
										if (this.Columns.Count == 0)
										{
											if (reader.IsEmptyElement)
											{
												reader.Read();
												return XmlReadMode.DiffGram;
											}
											throw ExceptionBuilder.DataTableInferenceNotSupported();
										}
										else
										{
											this.ReadXmlDiffgram(reader);
											xmlReadMode = XmlReadMode.DiffGram;
										}
									}
									else
									{
										reader.Skip();
									}
								}
								else
								{
									if (reader.LocalName == "schema" && reader.NamespaceURI.StartsWith("http://www.w3.org/", StringComparison.Ordinal))
									{
										if (this.DataSet != null)
										{
											this.DataSet.RestoreEnforceConstraints(flag4);
										}
										else
										{
											this.enforceConstraints = flag4;
										}
										throw ExceptionBuilder.DataSetUnsupportedSchema("http://www.w3.org/2001/XMLSchema");
									}
									if (mode == XmlReadMode.DiffGram)
									{
										reader.Skip();
									}
									else
									{
										flag2 = true;
										if (mode == XmlReadMode.InferSchema)
										{
											XmlNode xmlNode = xmlDocument.ReadNode(reader);
											xmlElement.AppendChild(xmlNode);
										}
										else
										{
											if (this.Columns.Count == 0)
											{
												throw ExceptionBuilder.DataTableInferenceNotSupported();
											}
											if (xmlDataLoader == null)
											{
												xmlDataLoader = new XmlDataLoader(this, flag3, xmlElement, mode == XmlReadMode.IgnoreSchema);
											}
											xmlDataLoader.LoadData(reader);
										}
									}
								}
							}
							this.ReadEndElement(reader);
							xmlDocument.AppendChild(xmlElement);
							if (xmlDataLoader == null)
							{
								xmlDataLoader = new XmlDataLoader(this, flag3, mode == XmlReadMode.IgnoreSchema);
							}
							if (mode == XmlReadMode.DiffGram)
							{
								this.RestoreConstraint(flag4);
								return xmlReadMode;
							}
							if (mode == XmlReadMode.InferSchema && this.Columns.Count == 0)
							{
								throw ExceptionBuilder.DataTableInferenceNotSupported();
							}
						}
						this.RestoreConstraint(flag4);
						xmlReadMode2 = xmlReadMode;
					}
				}
			}
			finally
			{
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
			return xmlReadMode2;
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x00071334 File Offset: 0x00070734
		internal void ReadEndElement(XmlReader reader)
		{
			while (reader.NodeType == XmlNodeType.Whitespace)
			{
				reader.Skip();
			}
			if (reader.NodeType == XmlNodeType.None)
			{
				reader.Skip();
				return;
			}
			if (reader.NodeType == XmlNodeType.EndElement)
			{
				reader.ReadEndElement();
			}
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x00071374 File Offset: 0x00070774
		internal void ReadXDRSchema(XmlReader reader)
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlNode xmlNode = xmlDocument.ReadNode(reader);
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x00071390 File Offset: 0x00070790
		internal bool MoveToElement(XmlReader reader, int depth)
		{
			while (!reader.EOF && reader.NodeType != XmlNodeType.EndElement && reader.NodeType != XmlNodeType.Element && reader.Depth > depth)
			{
				reader.Read();
			}
			return reader.NodeType == XmlNodeType.Element;
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x000713D4 File Offset: 0x000707D4
		private void ReadXmlDiffgram(XmlReader reader)
		{
			int depth = reader.Depth;
			bool flag = this.EnforceConstraints;
			this.EnforceConstraints = false;
			bool flag2;
			DataTable dataTable;
			if (this.Rows.Count == 0)
			{
				flag2 = true;
				dataTable = this;
			}
			else
			{
				flag2 = false;
				dataTable = this.Clone();
				dataTable.EnforceConstraints = false;
			}
			dataTable.Rows.nullInList = 0;
			reader.MoveToContent();
			if (reader.LocalName != "diffgram" && reader.NamespaceURI != "urn:schemas-microsoft-com:xml-diffgram-v1")
			{
				return;
			}
			reader.Read();
			if (reader.NodeType == XmlNodeType.Whitespace)
			{
				this.MoveToElement(reader, reader.Depth - 1);
			}
			dataTable.fInLoadDiffgram = true;
			if (reader.Depth > depth)
			{
				if (reader.NamespaceURI != "urn:schemas-microsoft-com:xml-diffgram-v1" && reader.NamespaceURI != "urn:schemas-microsoft-com:xml-msdata")
				{
					XmlDocument xmlDocument = new XmlDocument();
					XmlElement xmlElement = xmlDocument.CreateElement(reader.Prefix, reader.LocalName, reader.NamespaceURI);
					reader.Read();
					if (reader.Depth - 1 > depth)
					{
						new XmlDataLoader(dataTable, false, xmlElement, false)
						{
							isDiffgram = true
						}.LoadData(reader);
					}
					this.ReadEndElement(reader);
				}
				if ((reader.LocalName == "before" && reader.NamespaceURI == "urn:schemas-microsoft-com:xml-diffgram-v1") || (reader.LocalName == "errors" && reader.NamespaceURI == "urn:schemas-microsoft-com:xml-diffgram-v1"))
				{
					XMLDiffLoader xmldiffLoader = new XMLDiffLoader();
					xmldiffLoader.LoadDiffGram(dataTable, reader);
				}
				while (reader.Depth > depth)
				{
					reader.Read();
				}
				this.ReadEndElement(reader);
			}
			if (dataTable.Rows.nullInList > 0)
			{
				throw ExceptionBuilder.RowInsertMissing(dataTable.TableName);
			}
			dataTable.fInLoadDiffgram = false;
			List<DataTable> list = new List<DataTable>();
			list.Add(this);
			this.CreateTableList(this, list);
			for (int i = 0; i < list.Count; i++)
			{
				DataRelation[] nestedParentRelations = list[i].NestedParentRelations;
				foreach (DataRelation dataRelation in nestedParentRelations)
				{
					if (dataRelation != null && dataRelation.ParentTable == list[i])
					{
						foreach (object obj in list[i].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							foreach (DataRelation dataRelation2 in nestedParentRelations)
							{
								dataRow.CheckForLoops(dataRelation2);
							}
						}
					}
				}
			}
			if (!flag2)
			{
				this.Merge(dataTable);
			}
			this.EnforceConstraints = flag;
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x000716A4 File Offset: 0x00070AA4
		internal void ReadXSDSchema(XmlReader reader, bool denyResolving)
		{
			XmlSchemaSet xmlSchemaSet = new XmlSchemaSet();
			while (reader.LocalName == "schema" && reader.NamespaceURI == "http://www.w3.org/2001/XMLSchema")
			{
				XmlSchema xmlSchema = XmlSchema.Read(reader, null);
				xmlSchemaSet.Add(xmlSchema);
				this.ReadEndElement(reader);
			}
			xmlSchemaSet.Compile();
			XSDSchema xsdschema = new XSDSchema();
			xsdschema.LoadSchema(xmlSchemaSet, this);
		}

		/// <summary>Reads an XML schema into the <see cref="T:System.Data.DataTable" /> using the specified stream.</summary>
		/// <param name="stream">The stream used to read the schema.</param>
		// Token: 0x06000D7C RID: 3452 RVA: 0x00071708 File Offset: 0x00070B08
		public void ReadXmlSchema(Stream stream)
		{
			if (stream == null)
			{
				return;
			}
			this.ReadXmlSchema(new XmlTextReader(stream), false);
		}

		/// <summary>Reads an XML schema into the <see cref="T:System.Data.DataTable" /> using the specified <see cref="T:System.IO.TextReader" />.</summary>
		/// <param name="reader">The <see cref="T:System.IO.TextReader" /> used to read the schema information.</param>
		// Token: 0x06000D7D RID: 3453 RVA: 0x00071728 File Offset: 0x00070B28
		public void ReadXmlSchema(TextReader reader)
		{
			if (reader == null)
			{
				return;
			}
			this.ReadXmlSchema(new XmlTextReader(reader), false);
		}

		/// <summary>Reads an XML schema into the <see cref="T:System.Data.DataTable" /> from the specified file.</summary>
		/// <param name="fileName">The name of the file from which to read the schema information.</param>
		// Token: 0x06000D7E RID: 3454 RVA: 0x00071748 File Offset: 0x00070B48
		public void ReadXmlSchema(string fileName)
		{
			XmlTextReader xmlTextReader = new XmlTextReader(fileName);
			try
			{
				this.ReadXmlSchema(xmlTextReader, false);
			}
			finally
			{
				xmlTextReader.Close();
			}
		}

		/// <summary>Reads an XML schema into the <see cref="T:System.Data.DataTable" /> using the specified <see cref="T:System.Xml.XmlReader" />.</summary>
		/// <param name="reader">The <see cref="T:System.Xml.XmlReader" /> used to read the schema information.</param>
		// Token: 0x06000D7F RID: 3455 RVA: 0x0007178C File Offset: 0x00070B8C
		public void ReadXmlSchema(XmlReader reader)
		{
			this.ReadXmlSchema(reader, false);
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x000717A4 File Offset: 0x00070BA4
		internal void ReadXmlSchema(XmlReader reader, bool denyResolving)
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<ds.DataTable.ReadXmlSchema|INFO> %d#, denyResolving=%d{bool}\n", this.ObjectID, denyResolving);
			try
			{
				DataSet dataSet = new DataSet();
				SerializationFormat remotingFormat = this.RemotingFormat;
				dataSet.ReadXmlSchema(reader, denyResolving);
				string mainTableName = dataSet.MainTableName;
				if (!ADP.IsEmpty(this.tableName) || !ADP.IsEmpty(mainTableName))
				{
					DataTable dataTable = null;
					if (!ADP.IsEmpty(this.tableName))
					{
						if (!ADP.IsEmpty(this.Namespace))
						{
							dataTable = dataSet.Tables[this.tableName, this.Namespace];
						}
						else
						{
							int num = dataSet.Tables.InternalIndexOf(this.tableName);
							if (num > -1)
							{
								dataTable = dataSet.Tables[num];
							}
						}
					}
					else
					{
						string text = "";
						int num2 = mainTableName.IndexOf(':');
						if (num2 > -1)
						{
							text = mainTableName.Substring(0, num2);
						}
						string text2 = mainTableName.Substring(num2 + 1, mainTableName.Length - num2 - 1);
						dataTable = dataSet.Tables[text2, text];
					}
					if (dataTable == null)
					{
						string text3 = string.Empty;
						if (!ADP.IsEmpty(this.tableName))
						{
							text3 = ((this.Namespace.Length > 0) ? (this.Namespace + ":" + this.tableName) : this.tableName);
						}
						else
						{
							text3 = mainTableName;
						}
						throw ExceptionBuilder.TableNotFound(text3);
					}
					dataTable._remotingFormat = remotingFormat;
					List<DataTable> list = new List<DataTable>();
					list.Add(dataTable);
					this.CreateTableList(dataTable, list);
					List<DataRelation> list2 = new List<DataRelation>();
					this.CreateRelationList(list, list2);
					if (list2.Count == 0)
					{
						if (this.Columns.Count == 0)
						{
							DataTable dataTable2 = dataTable;
							if (dataTable2 != null)
							{
								dataTable2.CloneTo(this, null, false);
							}
							if (this.DataSet == null && this.tableNamespace == null)
							{
								this.tableNamespace = dataTable2.Namespace;
							}
						}
					}
					else
					{
						if (ADP.IsEmpty(this.TableName))
						{
							this.TableName = dataTable.TableName;
							if (!ADP.IsEmpty(dataTable.Namespace))
							{
								this.Namespace = dataTable.Namespace;
							}
						}
						if (this.DataSet == null)
						{
							DataSet dataSet2 = new DataSet(dataSet.DataSetName);
							dataSet2.SetLocaleValue(dataSet.Locale, dataSet.ShouldSerializeLocale());
							dataSet2.CaseSensitive = dataSet.CaseSensitive;
							dataSet2.Namespace = dataSet.Namespace;
							dataSet2.mainTableName = dataSet.mainTableName;
							dataSet2.RemotingFormat = dataSet.RemotingFormat;
							dataSet2.Tables.Add(this);
						}
						DataTable dataTable3 = this.CloneHierarchy(dataTable, this.DataSet, null);
						foreach (DataTable dataTable4 in list)
						{
							DataTable dataTable5 = this.DataSet.Tables[dataTable4.tableName, dataTable4.Namespace];
							DataTable dataTable6 = dataSet.Tables[dataTable4.tableName, dataTable4.Namespace];
							foreach (object obj in dataTable6.Constraints)
							{
								Constraint constraint = (Constraint)obj;
								ForeignKeyConstraint foreignKeyConstraint = constraint as ForeignKeyConstraint;
								if (foreignKeyConstraint != null && foreignKeyConstraint.Table != foreignKeyConstraint.RelatedTable && list.Contains(foreignKeyConstraint.Table) && list.Contains(foreignKeyConstraint.RelatedTable))
								{
									ForeignKeyConstraint foreignKeyConstraint2 = (ForeignKeyConstraint)foreignKeyConstraint.Clone(dataTable5.DataSet);
									if (!dataTable5.Constraints.Contains(foreignKeyConstraint2.ConstraintName))
									{
										dataTable5.Constraints.Add(foreignKeyConstraint2);
									}
								}
							}
						}
						foreach (DataRelation dataRelation in list2)
						{
							if (!this.DataSet.Relations.Contains(dataRelation.RelationName))
							{
								this.DataSet.Relations.Add(dataRelation.Clone(this.DataSet));
							}
						}
						foreach (DataTable dataTable7 in list)
						{
							foreach (object obj2 in dataTable7.Columns)
							{
								DataColumn dataColumn = (DataColumn)obj2;
								bool flag = false;
								if (dataColumn.Expression.Length != 0)
								{
									DataColumn[] dependency = dataColumn.DataExpression.GetDependency();
									for (int i = 0; i < dependency.Length; i++)
									{
										if (!list.Contains(dependency[i].Table))
										{
											flag = true;
											break;
										}
									}
								}
								if (!flag)
								{
									this.DataSet.Tables[dataTable7.TableName, dataTable7.Namespace].Columns[dataColumn.ColumnName].Expression = dataColumn.Expression;
								}
							}
						}
					}
				}
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x00071D44 File Offset: 0x00071144
		private void CreateTableList(DataTable currentTable, List<DataTable> tableList)
		{
			foreach (object obj in currentTable.ChildRelations)
			{
				DataRelation dataRelation = (DataRelation)obj;
				if (!tableList.Contains(dataRelation.ChildTable))
				{
					tableList.Add(dataRelation.ChildTable);
					this.CreateTableList(dataRelation.ChildTable, tableList);
				}
			}
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x00071DCC File Offset: 0x000711CC
		private void CreateRelationList(List<DataTable> tableList, List<DataRelation> relationList)
		{
			foreach (DataTable dataTable in tableList)
			{
				foreach (object obj in dataTable.ChildRelations)
				{
					DataRelation dataRelation = (DataRelation)obj;
					if (tableList.Contains(dataRelation.ChildTable) && tableList.Contains(dataRelation.ParentTable))
					{
						relationList.Add(dataRelation);
					}
				}
			}
		}

		/// <summary>This method returns an <see cref="T:System.Xml.Schema.XmlSchemaSet" /> instance containing the Web Services Description Language (WSDL) that describes the <see cref="T:System.Data.DataTable" /> for Web Services.</summary>
		/// <param name="schemaSet">An <see cref="T:System.Xml.Schema.XmlSchemaSet" /> instance.</param>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaSet" /> instance.</returns>
		// Token: 0x06000D83 RID: 3459 RVA: 0x00071E90 File Offset: 0x00071290
		public static XmlSchemaComplexType GetDataTableSchema(XmlSchemaSet schemaSet)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			xmlSchemaAny.MinOccurs = 1m;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			return xmlSchemaComplexType;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Serialization.IXmlSerializable.GetSchema" />.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchema" /> that describes the XML representation of the object that is produced by the <see cref="M:System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter)" /> method and consumed by the <see cref="M:System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader)" /> method.</returns>
		// Token: 0x06000D84 RID: 3460 RVA: 0x00071F24 File Offset: 0x00071324
		XmlSchema IXmlSerializable.GetSchema()
		{
			return this.GetSchema();
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Serialization.IXmlSerializable.GetSchema" />.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchema" /> that describes the XML representation of the object that is produced by the <see cref="M:System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter)" /> method and consumed by the <see cref="M:System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader)" /> method.</returns>
		// Token: 0x06000D85 RID: 3461 RVA: 0x00071F38 File Offset: 0x00071338
		protected virtual XmlSchema GetSchema()
		{
			if (base.GetType() == typeof(DataTable))
			{
				return null;
			}
			MemoryStream memoryStream = new MemoryStream();
			XmlWriter xmlWriter = new XmlTextWriter(memoryStream, null);
			if (xmlWriter != null)
			{
				new XmlTreeGen(SchemaFormat.WebService).Save(this, xmlWriter);
			}
			memoryStream.Position = 0L;
			return XmlSchema.Read(new XmlTextReader(memoryStream), null);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader)" />.</summary>
		/// <param name="reader">An XmlReader.</param>
		// Token: 0x06000D86 RID: 3462 RVA: 0x00071F90 File Offset: 0x00071390
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
			IXmlTextParser xmlTextParser = reader as IXmlTextParser;
			bool flag = true;
			if (xmlTextParser != null)
			{
				flag = xmlTextParser.Normalized;
				xmlTextParser.Normalized = false;
			}
			this.ReadXmlSerializable(reader);
			if (xmlTextParser != null)
			{
				xmlTextParser.Normalized = flag;
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter)" />.</summary>
		/// <param name="writer">An XmlWriter.</param>
		// Token: 0x06000D87 RID: 3463 RVA: 0x00071FC8 File Offset: 0x000713C8
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
			this.WriteXmlSchema(writer, false);
			this.WriteXml(writer, XmlWriteMode.DiffGram, false);
		}

		/// <summary>Reads from an XML stream.</summary>
		/// <param name="reader">A <see cref="T:System.Xml.XmlReader" /> object.</param>
		// Token: 0x06000D88 RID: 3464 RVA: 0x00071FE8 File Offset: 0x000713E8
		protected virtual void ReadXmlSerializable(XmlReader reader)
		{
			this.ReadXml(reader, XmlReadMode.DiffGram, true);
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000D89 RID: 3465 RVA: 0x00072000 File Offset: 0x00071400
		internal Hashtable RowDiffId
		{
			get
			{
				if (this.rowDiffId == null)
				{
					this.rowDiffId = new Hashtable();
				}
				return this.rowDiffId;
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000D8A RID: 3466 RVA: 0x00072028 File Offset: 0x00071428
		internal int ObjectID
		{
			get
			{
				return this._objectID;
			}
		}

		// Token: 0x06000D8B RID: 3467 RVA: 0x0007203C File Offset: 0x0007143C
		internal void AddDependentColumn(DataColumn expressionColumn)
		{
			if (this.dependentColumns == null)
			{
				this.dependentColumns = new List<DataColumn>();
			}
			if (!this.dependentColumns.Contains(expressionColumn))
			{
				this.dependentColumns.Add(expressionColumn);
			}
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x00072078 File Offset: 0x00071478
		internal void RemoveDependentColumn(DataColumn expressionColumn)
		{
			if (this.dependentColumns != null && this.dependentColumns.Contains(expressionColumn))
			{
				this.dependentColumns.Remove(expressionColumn);
			}
		}

		// Token: 0x06000D8D RID: 3469 RVA: 0x000720A8 File Offset: 0x000714A8
		internal void EvaluateExpressions()
		{
			if (this.dependentColumns != null && 0 < this.dependentColumns.Count)
			{
				foreach (object obj in this.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow.oldRecord != -1 && dataRow.oldRecord != dataRow.newRecord)
					{
						this.EvaluateDependentExpressions(this.dependentColumns, dataRow, DataRowVersion.Original, null);
					}
					if (dataRow.newRecord != -1)
					{
						this.EvaluateDependentExpressions(this.dependentColumns, dataRow, DataRowVersion.Current, null);
					}
					if (dataRow.tempRecord != -1)
					{
						this.EvaluateDependentExpressions(this.dependentColumns, dataRow, DataRowVersion.Proposed, null);
					}
				}
			}
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x00072184 File Offset: 0x00071584
		internal void EvaluateExpressions(DataRow row, DataRowAction action, List<DataRow> cachedRows)
		{
			if (action == DataRowAction.Add || action == DataRowAction.Change || (action == DataRowAction.Rollback && (row.oldRecord != -1 || row.newRecord != -1)))
			{
				if (row.oldRecord != -1 && row.oldRecord != row.newRecord)
				{
					this.EvaluateDependentExpressions(this.dependentColumns, row, DataRowVersion.Original, cachedRows);
				}
				if (row.newRecord != -1)
				{
					this.EvaluateDependentExpressions(this.dependentColumns, row, DataRowVersion.Current, cachedRows);
				}
				if (row.tempRecord != -1)
				{
					this.EvaluateDependentExpressions(this.dependentColumns, row, DataRowVersion.Proposed, cachedRows);
				}
				return;
			}
			if ((action == DataRowAction.Delete || (action == DataRowAction.Rollback && row.oldRecord == -1 && row.newRecord == -1)) && this.dependentColumns != null)
			{
				foreach (DataColumn dataColumn in this.dependentColumns)
				{
					if (dataColumn.DataExpression != null && dataColumn.DataExpression.HasLocalAggregate() && dataColumn.Table == this)
					{
						for (int i = 0; i < this.Rows.Count; i++)
						{
							DataRow dataRow = this.Rows[i];
							if (dataRow.oldRecord != -1 && dataRow.oldRecord != dataRow.newRecord)
							{
								this.EvaluateDependentExpressions(this.dependentColumns, dataRow, DataRowVersion.Original, null);
							}
						}
						for (int j = 0; j < this.Rows.Count; j++)
						{
							DataRow dataRow2 = this.Rows[j];
							if (dataRow2.tempRecord != -1)
							{
								this.EvaluateDependentExpressions(this.dependentColumns, dataRow2, DataRowVersion.Proposed, null);
							}
						}
						for (int k = 0; k < this.Rows.Count; k++)
						{
							DataRow dataRow3 = this.Rows[k];
							if (dataRow3.newRecord != -1)
							{
								this.EvaluateDependentExpressions(this.dependentColumns, dataRow3, DataRowVersion.Current, null);
							}
						}
						break;
					}
				}
				if (cachedRows != null)
				{
					foreach (DataRow dataRow4 in cachedRows)
					{
						if (dataRow4.oldRecord != -1 && dataRow4.oldRecord != dataRow4.newRecord)
						{
							dataRow4.Table.EvaluateDependentExpressions(dataRow4.Table.dependentColumns, dataRow4, DataRowVersion.Original, null);
						}
						if (dataRow4.newRecord != -1)
						{
							dataRow4.Table.EvaluateDependentExpressions(dataRow4.Table.dependentColumns, dataRow4, DataRowVersion.Current, null);
						}
						if (dataRow4.tempRecord != -1)
						{
							dataRow4.Table.EvaluateDependentExpressions(dataRow4.Table.dependentColumns, dataRow4, DataRowVersion.Proposed, null);
						}
					}
				}
			}
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x00072468 File Offset: 0x00071868
		internal void EvaluateExpressions(DataColumn column)
		{
			int count = column.table.Rows.Count;
			if (column.DataExpression.IsTableAggregate() && count > 0)
			{
				object obj = column.DataExpression.Evaluate();
				for (int i = 0; i < count; i++)
				{
					DataRow dataRow = column.table.Rows[i];
					if (dataRow.oldRecord != -1 && dataRow.oldRecord != dataRow.newRecord)
					{
						column[dataRow.oldRecord] = obj;
					}
					if (dataRow.newRecord != -1)
					{
						column[dataRow.newRecord] = obj;
					}
					if (dataRow.tempRecord != -1)
					{
						column[dataRow.tempRecord] = obj;
					}
				}
			}
			else
			{
				for (int j = 0; j < count; j++)
				{
					DataRow dataRow2 = column.table.Rows[j];
					if (dataRow2.oldRecord != -1 && dataRow2.oldRecord != dataRow2.newRecord)
					{
						column[dataRow2.oldRecord] = column.DataExpression.Evaluate(dataRow2, DataRowVersion.Original);
					}
					if (dataRow2.newRecord != -1)
					{
						column[dataRow2.newRecord] = column.DataExpression.Evaluate(dataRow2, DataRowVersion.Current);
					}
					if (dataRow2.tempRecord != -1)
					{
						column[dataRow2.tempRecord] = column.DataExpression.Evaluate(dataRow2, DataRowVersion.Proposed);
					}
				}
			}
			column.Table.ResetInternalIndexes(column);
			this.EvaluateDependentExpressions(column);
		}

		// Token: 0x06000D90 RID: 3472 RVA: 0x000725DC File Offset: 0x000719DC
		internal void EvaluateDependentExpressions(DataColumn column)
		{
			if (column.dependentColumns != null)
			{
				foreach (DataColumn dataColumn in column.dependentColumns)
				{
					if (dataColumn.table != null && column != dataColumn)
					{
						this.EvaluateExpressions(dataColumn);
					}
				}
			}
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x00072650 File Offset: 0x00071A50
		internal void EvaluateDependentExpressions(List<DataColumn> columns, DataRow row, DataRowVersion version, List<DataRow> cachedRows)
		{
			if (columns == null)
			{
				return;
			}
			int num = columns.Count;
			for (int i = 0; i < num; i++)
			{
				if (columns[i].Table == this)
				{
					DataColumn dataColumn = columns[i];
					if (dataColumn.DataExpression != null && dataColumn.DataExpression.HasLocalAggregate())
					{
						DataRowVersion dataRowVersion = ((version == DataRowVersion.Proposed) ? DataRowVersion.Default : version);
						bool flag = dataColumn.DataExpression.IsTableAggregate();
						object obj = null;
						if (flag)
						{
							obj = dataColumn.DataExpression.Evaluate(row, dataRowVersion);
						}
						for (int j = 0; j < this.Rows.Count; j++)
						{
							DataRow dataRow = this.Rows[j];
							if (dataRow.RowState != DataRowState.Deleted && (dataRowVersion != DataRowVersion.Original || (dataRow.oldRecord != -1 && dataRow.oldRecord != dataRow.newRecord)))
							{
								if (!flag)
								{
									obj = dataColumn.DataExpression.Evaluate(dataRow, dataRowVersion);
								}
								this.SilentlySetValue(dataRow, dataColumn, dataRowVersion, obj);
							}
						}
					}
					else if (row.RowState != DataRowState.Deleted && (version != DataRowVersion.Original || (row.oldRecord != -1 && row.oldRecord != row.newRecord)))
					{
						this.SilentlySetValue(row, dataColumn, version, (dataColumn.DataExpression == null) ? dataColumn.DefaultValue : dataColumn.DataExpression.Evaluate(row, version));
					}
				}
			}
			num = columns.Count;
			for (int k = 0; k < num; k++)
			{
				DataColumn dataColumn2 = columns[k];
				if (dataColumn2.Table != this || (dataColumn2.DataExpression != null && !dataColumn2.DataExpression.HasLocalAggregate()))
				{
					DataRowVersion dataRowVersion2 = ((version == DataRowVersion.Proposed) ? DataRowVersion.Default : version);
					if (cachedRows != null)
					{
						foreach (DataRow dataRow2 in cachedRows)
						{
							if (dataRow2.Table == dataColumn2.Table && (dataRowVersion2 != DataRowVersion.Original || dataRow2.newRecord != dataRow2.oldRecord) && dataRow2 != null && dataRow2.RowState != DataRowState.Deleted && (version != DataRowVersion.Original || dataRow2.oldRecord != -1))
							{
								object obj2 = dataColumn2.DataExpression.Evaluate(dataRow2, dataRowVersion2);
								this.SilentlySetValue(dataRow2, dataColumn2, dataRowVersion2, obj2);
							}
						}
					}
					for (int l = 0; l < this.ParentRelations.Count; l++)
					{
						DataRelation dataRelation = this.ParentRelations[l];
						if (dataRelation.ParentTable == dataColumn2.Table)
						{
							foreach (DataRow dataRow3 in row.GetParentRows(dataRelation, version))
							{
								if ((cachedRows == null || !cachedRows.Contains(dataRow3)) && (dataRowVersion2 != DataRowVersion.Original || dataRow3.newRecord != dataRow3.oldRecord) && dataRow3 != null && dataRow3.RowState != DataRowState.Deleted && (version != DataRowVersion.Original || dataRow3.oldRecord != -1))
								{
									object obj3 = dataColumn2.DataExpression.Evaluate(dataRow3, dataRowVersion2);
									this.SilentlySetValue(dataRow3, dataColumn2, dataRowVersion2, obj3);
								}
							}
						}
					}
					for (int n = 0; n < this.ChildRelations.Count; n++)
					{
						DataRelation dataRelation2 = this.ChildRelations[n];
						if (dataRelation2.ChildTable == dataColumn2.Table)
						{
							foreach (DataRow dataRow4 in row.GetChildRows(dataRelation2, version))
							{
								if ((cachedRows == null || !cachedRows.Contains(dataRow4)) && (dataRowVersion2 != DataRowVersion.Original || dataRow4.newRecord != dataRow4.oldRecord) && dataRow4 != null && dataRow4.RowState != DataRowState.Deleted && (version != DataRowVersion.Original || dataRow4.oldRecord != -1))
								{
									object obj4 = dataColumn2.DataExpression.Evaluate(dataRow4, dataRowVersion2);
									this.SilentlySetValue(dataRow4, dataColumn2, dataRowVersion2, obj4);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x040003A6 RID: 934
		private DataSet dataSet;

		// Token: 0x040003A7 RID: 935
		private DataView defaultView;

		// Token: 0x040003A8 RID: 936
		internal long nextRowID;

		// Token: 0x040003A9 RID: 937
		internal readonly DataRowCollection rowCollection;

		// Token: 0x040003AA RID: 938
		internal readonly DataColumnCollection columnCollection;

		// Token: 0x040003AB RID: 939
		private readonly ConstraintCollection constraintCollection;

		// Token: 0x040003AC RID: 940
		private int elementColumnCount;

		// Token: 0x040003AD RID: 941
		internal DataRelationCollection parentRelationsCollection;

		// Token: 0x040003AE RID: 942
		internal DataRelationCollection childRelationsCollection;

		// Token: 0x040003AF RID: 943
		internal readonly RecordManager recordManager;

		// Token: 0x040003B0 RID: 944
		internal readonly List<Index> indexes;

		// Token: 0x040003B1 RID: 945
		private List<Index> shadowIndexes;

		// Token: 0x040003B2 RID: 946
		private int shadowCount;

		// Token: 0x040003B3 RID: 947
		internal PropertyCollection extendedProperties;

		// Token: 0x040003B4 RID: 948
		private string tableName = "";

		// Token: 0x040003B5 RID: 949
		internal string tableNamespace;

		// Token: 0x040003B6 RID: 950
		private string tablePrefix = "";

		// Token: 0x040003B7 RID: 951
		internal DataExpression displayExpression;

		// Token: 0x040003B8 RID: 952
		internal bool fNestedInDataset = true;

		// Token: 0x040003B9 RID: 953
		private CultureInfo _culture;

		// Token: 0x040003BA RID: 954
		private bool _cultureUserSet;

		// Token: 0x040003BB RID: 955
		private CompareInfo _compareInfo;

		// Token: 0x040003BC RID: 956
		private CompareOptions _compareFlags = CompareOptions.IgnoreCase | CompareOptions.IgnoreKanaType | CompareOptions.IgnoreWidth;

		// Token: 0x040003BD RID: 957
		private IFormatProvider _formatProvider;

		// Token: 0x040003BE RID: 958
		private StringComparer _hashCodeProvider;

		// Token: 0x040003BF RID: 959
		private bool _caseSensitive;

		// Token: 0x040003C0 RID: 960
		private bool _caseSensitiveUserSet;

		// Token: 0x040003C1 RID: 961
		internal string encodedTableName;

		// Token: 0x040003C2 RID: 962
		internal DataColumn xmlText;

		// Token: 0x040003C3 RID: 963
		internal DataColumn _colUnique;

		// Token: 0x040003C4 RID: 964
		internal bool textOnly;

		// Token: 0x040003C5 RID: 965
		internal decimal minOccurs = 1m;

		// Token: 0x040003C6 RID: 966
		internal decimal maxOccurs = 1m;

		// Token: 0x040003C7 RID: 967
		internal bool repeatableElement;

		// Token: 0x040003C8 RID: 968
		private object typeName;

		// Token: 0x040003C9 RID: 969
		private static readonly int[] zeroIntegers = new int[0];

		// Token: 0x040003CA RID: 970
		internal static readonly DataColumn[] zeroColumns = new DataColumn[0];

		// Token: 0x040003CB RID: 971
		internal static readonly DataRow[] zeroRows = new DataRow[0];

		// Token: 0x040003CC RID: 972
		internal UniqueConstraint primaryKey;

		// Token: 0x040003CD RID: 973
		internal static readonly IndexField[] zeroIndexField = new IndexField[0];

		// Token: 0x040003CE RID: 974
		internal IndexField[] _primaryIndex = DataTable.zeroIndexField;

		// Token: 0x040003CF RID: 975
		private DataColumn[] delayedSetPrimaryKey;

		// Token: 0x040003D0 RID: 976
		private Index loadIndex;

		// Token: 0x040003D1 RID: 977
		private Index loadIndexwithOriginalAdded;

		// Token: 0x040003D2 RID: 978
		private Index loadIndexwithCurrentDeleted;

		// Token: 0x040003D3 RID: 979
		private int _suspendIndexEvents;

		// Token: 0x040003D4 RID: 980
		private bool savedEnforceConstraints;

		// Token: 0x040003D5 RID: 981
		private bool inDataLoad;

		// Token: 0x040003D6 RID: 982
		private bool initialLoad;

		// Token: 0x040003D7 RID: 983
		private bool schemaLoading;

		// Token: 0x040003D8 RID: 984
		private bool enforceConstraints = true;

		// Token: 0x040003D9 RID: 985
		internal bool _suspendEnforceConstraints;

		/// <summary>Checks whether initialization is in progress. The initialization occurs at run time.</summary>
		// Token: 0x040003DA RID: 986
		protected internal bool fInitInProgress;

		// Token: 0x040003DB RID: 987
		private bool inLoad;

		// Token: 0x040003DC RID: 988
		internal bool fInLoadDiffgram;

		// Token: 0x040003DD RID: 989
		private byte _isTypedDataTable;

		// Token: 0x040003DE RID: 990
		private DataRow[] EmptyDataRowArray;

		// Token: 0x040003DF RID: 991
		private PropertyDescriptorCollection propertyDescriptorCollectionCache;

		// Token: 0x040003E0 RID: 992
		private static readonly DataRelation[] EmptyArrayDataRelation = new DataRelation[0];

		// Token: 0x040003E1 RID: 993
		private DataRelation[] _nestedParentRelations = DataTable.EmptyArrayDataRelation;

		// Token: 0x040003E2 RID: 994
		internal List<DataColumn> dependentColumns;

		// Token: 0x040003E3 RID: 995
		private bool mergingData;

		// Token: 0x040003E4 RID: 996
		private DataRowChangeEventHandler onRowChangedDelegate;

		// Token: 0x040003E5 RID: 997
		private DataRowChangeEventHandler onRowChangingDelegate;

		// Token: 0x040003E6 RID: 998
		private DataRowChangeEventHandler onRowDeletingDelegate;

		// Token: 0x040003E7 RID: 999
		private DataRowChangeEventHandler onRowDeletedDelegate;

		// Token: 0x040003E8 RID: 1000
		private DataColumnChangeEventHandler onColumnChangedDelegate;

		// Token: 0x040003E9 RID: 1001
		private DataColumnChangeEventHandler onColumnChangingDelegate;

		// Token: 0x040003EA RID: 1002
		private DataTableClearEventHandler onTableClearingDelegate;

		// Token: 0x040003EB RID: 1003
		private DataTableClearEventHandler onTableClearedDelegate;

		// Token: 0x040003EC RID: 1004
		private DataTableNewRowEventHandler onTableNewRowDelegate;

		// Token: 0x040003ED RID: 1005
		private PropertyChangedEventHandler onPropertyChangingDelegate;

		// Token: 0x040003EE RID: 1006
		private EventHandler onInitialized;

		// Token: 0x040003EF RID: 1007
		private readonly DataRowBuilder rowBuilder;

		// Token: 0x040003F0 RID: 1008
		private const string KEY_XMLSCHEMA = "XmlSchema";

		// Token: 0x040003F1 RID: 1009
		private const string KEY_XMLDIFFGRAM = "XmlDiffGram";

		// Token: 0x040003F2 RID: 1010
		private const string KEY_NAME = "TableName";

		// Token: 0x040003F3 RID: 1011
		internal readonly List<DataView> delayedViews = new List<DataView>();

		// Token: 0x040003F4 RID: 1012
		private readonly List<DataViewListener> _dataViewListeners = new List<DataViewListener>();

		// Token: 0x040003F5 RID: 1013
		internal Hashtable rowDiffId;

		// Token: 0x040003F6 RID: 1014
		internal readonly ReaderWriterLock indexesLock = new ReaderWriterLock();

		// Token: 0x040003F7 RID: 1015
		internal int ukColumnPositionForInference = -1;

		// Token: 0x040003F8 RID: 1016
		private SerializationFormat _remotingFormat;

		// Token: 0x040003F9 RID: 1017
		private static int _objectTypeCount;

		// Token: 0x040003FA RID: 1018
		private readonly int _objectID = Interlocked.Increment(ref DataTable._objectTypeCount);

		// Token: 0x0200034B RID: 843
		internal struct RowDiffIdUsageSection
		{
			// Token: 0x060033FE RID: 13310 RVA: 0x0013FD50 File Offset: 0x0013F150
			internal void Prepare(DataTable table)
			{
				this._targetTable = table;
				table.rowDiffId = null;
			}

			// Token: 0x060033FF RID: 13311 RVA: 0x0013FD6C File Offset: 0x0013F16C
			[Conditional("DEBUG")]
			internal void Cleanup()
			{
				if (this._targetTable != null)
				{
					this._targetTable.rowDiffId = null;
				}
			}

			// Token: 0x06003400 RID: 13312 RVA: 0x0013FD90 File Offset: 0x0013F190
			[Conditional("DEBUG")]
			internal static void Assert(string message)
			{
			}

			// Token: 0x04001EB7 RID: 7863
			private DataTable _targetTable;
		}

		// Token: 0x0200034C RID: 844
		internal struct DSRowDiffIdUsageSection
		{
			// Token: 0x06003401 RID: 13313 RVA: 0x0013FDA0 File Offset: 0x0013F1A0
			internal void Prepare(DataSet ds)
			{
				this._targetDS = ds;
				for (int i = 0; i < ds.Tables.Count; i++)
				{
					DataTable dataTable = ds.Tables[i];
					dataTable.rowDiffId = null;
				}
			}

			// Token: 0x06003402 RID: 13314 RVA: 0x0013FDE0 File Offset: 0x0013F1E0
			[Conditional("DEBUG")]
			internal void Cleanup()
			{
				if (this._targetDS != null)
				{
					for (int i = 0; i < this._targetDS.Tables.Count; i++)
					{
						DataTable dataTable = this._targetDS.Tables[i];
						dataTable.rowDiffId = null;
					}
				}
			}

			// Token: 0x04001EB8 RID: 7864
			private DataSet _targetDS;
		}
	}
}
