using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text.RegularExpressions;
using Databases;
using EncryptionClassLibrary;
using TechnoPro.Common.DAO.Reports.Impl.Legacy;
using TechnoPro.Common.DAO.Reports.Impl.Legacy.Entity;
using TechnoPro.Common.Public.Entities;

namespace TechnoPro.Common.DAO.Reports.Impl
{
	// Token: 0x02000009 RID: 9
	public static class ReportFunctionsLegacy
	{
		// Token: 0x06000058 RID: 88 RVA: 0x0000785C File Offset: 0x00005A5C
		public static DataView DecodeDynamicData(DataView dvOriginal, OperationContext opContext, params string[] uniqueColNames)
		{
			string[] array = new string[]
			{
				"controlid", "controlcode", "setting1", "setting2", "setting3", "setting4", "setting4string", "defaultvalue", "defaultvaluestring", "screennum",
				"valint", "valbytes", "valdate", "controlcaption", "controlvalue"
			};
			DataTable table = dvOriginal.Table;
			DataTable dataTable = table.Clone();
			foreach (string text in array)
			{
				bool flag = dataTable.Columns.Contains(text);
				if (flag)
				{
					dataTable.Columns.Remove(text);
				}
			}
			int count = dataTable.Columns.Count;
			int l;
			for (int j = 0; j < dvOriginal.Count; j = l)
			{
				DataRow row = dvOriginal[j].Row;
				string[] array3 = new string[uniqueColNames.Length];
				for (int k = 0; k < uniqueColNames.Length; k++)
				{
					array3[k] = row[uniqueColNames[k]].ToString();
				}
				for (l = j + 1; l < dvOriginal.Count; l++)
				{
					DataRow row2 = dvOriginal[l].Row;
					string[] array4 = new string[uniqueColNames.Length];
					for (int m = 0; m < uniqueColNames.Length; m++)
					{
						array4[m] = row2[uniqueColNames[m]].ToString();
					}
					bool flag2 = true;
					for (int n = 0; n < array4.Length; n++)
					{
						string text2 = array3[n];
						string text3 = array4[n];
						bool flag3 = text2.CompareTo(text3) != 0;
						if (flag3)
						{
							flag2 = false;
							break;
						}
					}
					bool flag4 = !flag2;
					if (flag4)
					{
						break;
					}
				}
				DataRow dataRow = dataTable.NewRow();
				for (int num = 0; num < count; num++)
				{
					string columnName = dataTable.Columns[num].ColumnName;
					dataRow[columnName] = row[columnName];
				}
				for (int num2 = j; num2 < l; num2++)
				{
					DataRow row3 = dvOriginal[num2].Row;
					DynamicControl dynamicControl = new DynamicControl(row3);
					bool flag5 = dynamicControl.ControlId > 0;
					if (flag5)
					{
						string text4;
						object obj = ReportFunction.DynamicDataToObjectAndString(row3, dynamicControl, "valint", "valbytes", "valdate", "", out text4, opContext);
						string text5 = dynamicControl.ControlCaptionForDisplay.Replace(' ', '_');
						bool flag6 = !dataTable.Columns.Contains(text5);
						if (flag6)
						{
							object[] itemArray = dataRow.ItemArray;
							dataTable.Columns.Add(text5);
							dataRow = dataTable.NewRow();
							for (int num3 = 0; num3 < itemArray.Length; num3++)
							{
								dataRow[num3] = itemArray[num3];
							}
						}
						dataRow[text5] = obj;
					}
				}
				dataTable.Rows.Add(dataRow);
			}
			return dataTable.DefaultView;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00007BC4 File Offset: 0x00005DC4
		public static DataTable PullInData(DataTable t, string sql, OperationContext opContext)
		{
			bool flag = t == null;
			DataTable dataTable;
			if (flag)
			{
				dataTable = null;
			}
			else
			{
				DataView dataView = ReportFunctionsLegacy.PullInData(t.DefaultView, sql, opContext);
				dataTable = ((dataView != null) ? dataView.Table : null);
			}
			return dataTable;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00007BFC File Offset: 0x00005DFC
		private static DataView PullInData(DataView dv, string sql, OperationContext opContext)
		{
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, (opContext != null) ? opContext.TenantId : null);
			IEncryption encryption = databaseLayer.Encryption;
			bool flag = dv == null || dv.Table.Rows.Count < 1;
			DataView dataView;
			if (flag)
			{
				dataView = null;
			}
			else
			{
				bool flag2 = sql.Length < 1;
				if (flag2)
				{
					dataView = null;
				}
				else
				{
					Regex regex = new Regex("@\\b\\w+");
					DataTable dataTable = dv.Table.Copy();
					DataView dataView2 = new DataView
					{
						Table = dataTable
					};
					MatchCollection matchCollection = regex.Matches(sql);
					ColumnIndexCollection columnIndexCollection = new ColumnIndexCollection();
					foreach (object obj in matchCollection)
					{
						Match match = (Match)obj;
						bool flag3 = false;
						string text = match.Value.Trim().ToLower();
						string text2 = text.Substring(1);
						bool flag4 = columnIndexCollection.Contains(text2);
						if (!flag4)
						{
							int num = dataView2.Table.Columns.IndexOf(text.Substring(1));
							bool flag5 = num < 0 && text2 == "personid";
							if (flag5)
							{
								num = dataView2.Table.Columns.IndexOf("student_no");
								bool flag6 = num >= 0;
								if (flag6)
								{
									flag3 = true;
									text2 = "student_no";
								}
							}
							else
							{
								string text3 = text2;
								string text4 = text3;
								if (!(text4 == "firstname"))
								{
									if (!(text4 == "lastname"))
									{
										if (!(text4 == "student_no"))
										{
											if (text4 == "middlename")
											{
												flag3 = true;
											}
										}
										else
										{
											flag3 = true;
										}
									}
									else
									{
										flag3 = true;
									}
								}
								else
								{
									flag3 = true;
								}
							}
							bool flag7 = num < 0;
							if (!flag7)
							{
								bool flag8 = text2.Length > 1 && text2[0] == '*';
								if (flag8)
								{
									flag3 = true;
									text2 = text2.Substring(1);
								}
								ColumnIndexClass columnIndexClass = new ColumnIndexClass(num, text2, text, flag3);
								columnIndexCollection.Add(columnIndexClass);
							}
						}
					}
					byte[] array = new byte[1];
					Type type = array.GetType();
					try
					{
						int num2 = 0;
						string text5 = null;
						for (;;)
						{
							bool flag9 = num2 >= dataView2.Table.Rows.Count;
							if (flag9)
							{
								break;
							}
							List<DbParameter> list = new List<DbParameter>();
							foreach (object obj2 in columnIndexCollection)
							{
								ColumnIndexClass columnIndexClass2 = (ColumnIndexClass)obj2;
								string pName = columnIndexClass2.ParamName;
								string colName = columnIndexClass2.ColName;
								int index = columnIndexClass2.Index;
								bool flag10 = index < 0;
								if (!flag10)
								{
									DataRow dataRow = dataView2.Table.Rows[num2];
									object obj3 = dataRow[index];
									bool encrypted = columnIndexClass2.Encrypted;
									if (encrypted)
									{
										string text6 = obj3.ToString();
										obj3 = encryption.Encrypt(text6);
									}
									bool flag11 = pName.CompareTo("@" + colName) != 0;
									if (flag11)
									{
										string specialPName = "@___x";
										sql = "SELECT personid FROM people WHERE " + colName + "=" + specialPName;
										DbParameter dbParameter = list.FirstOrDefault<DbParameter>((DbParameter g) => g.ParameterName.Equals(specialPName, StringComparison.OrdinalIgnoreCase));
										bool flag12 = dbParameter != null;
										if (flag12)
										{
											dbParameter.Value = obj3;
										}
										else
										{
											list.Add(databaseLayer.GetParameter(specialPName, ReportFunctionsLegacy.GetDbType(obj3), obj3));
										}
										DataTable dataTable2 = databaseLayer.ExecuteQuery(sql, list.ToArray());
										obj3 = ((dataTable2.Rows.Count > 0) ? ((int)dataTable2.Rows[0][0]) : (-1));
										pName = "@personid";
									}
									DbParameter dbParameter2 = list.FirstOrDefault<DbParameter>((DbParameter g) => g.ParameterName.Equals(pName, StringComparison.OrdinalIgnoreCase));
									bool flag13 = dbParameter2 != null;
									if (flag13)
									{
										dbParameter2.Value = obj3;
									}
									else
									{
										DbType dbType = ReportFunctionsLegacy.GetDbType(obj3);
										list.Add(databaseLayer.GetParameter(pName, dbType, obj3));
									}
								}
							}
							DataTable dataTable3 = databaseLayer.ExecuteQuery(sql, list.ToArray());
							bool flag14 = !string.IsNullOrEmpty(text5);
							if (flag14)
							{
								break;
							}
							foreach (object obj4 in dataTable3.Rows)
							{
								DataRow dataRow2 = (DataRow)obj4;
								for (int i = 0; i < dataTable3.Columns.Count; i++)
								{
									string text7 = "_" + dataTable3.Columns[i].ColumnName;
									int num3 = dataView2.Table.Columns.IndexOf(text7);
									bool flag15 = num3 < 0;
									if (flag15)
									{
										Type type2 = dataTable3.Columns[i].DataType;
										bool flag16 = type2 == type;
										if (flag16)
										{
											type2 = Type.GetType("System.String");
										}
										dataView2.Table.Columns.Add(text7, type2);
										num3 = dataView2.Table.Columns.IndexOf(text7);
									}
									bool flag17 = num3 < 0;
									if (!flag17)
									{
										bool flag18 = dataTable3.Columns[i].DataType == type;
										object obj5;
										if (flag18)
										{
											obj5 = ((dataRow2[i] == DBNull.Value) ? null : encryption.Decrypt((byte[])dataRow2[i]));
										}
										else
										{
											obj5 = dataRow2[i];
										}
										dataView2.Table.Rows[num2][num3] = obj5;
									}
								}
							}
							num2++;
						}
						bool flag19 = !string.IsNullOrEmpty(text5);
						if (flag19)
						{
							ReportFunctionsLegacy.MessageBoxShow(text5);
						}
					}
					catch (Exception ex)
					{
						ReportFunctionsLegacy.MessageBoxShow(ex.ToString());
					}
					dataView = dataView2;
				}
			}
			return dataView;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x000082C0 File Offset: 0x000064C0
		private static DbType GetDbType(object o)
		{
			bool flag = o is DateTime;
			DbType dbType;
			if (flag)
			{
				dbType = DbType.DateTime;
			}
			else
			{
				bool flag2 = o is byte[];
				if (flag2)
				{
					dbType = DbType.Binary;
				}
				else
				{
					bool flag3 = o is bool;
					if (flag3)
					{
						dbType = DbType.Boolean;
					}
					else
					{
						bool flag4 = o is int;
						if (flag4)
						{
							dbType = DbType.Int32;
						}
						else
						{
							bool flag5 = o is double;
							if (flag5)
							{
								dbType = DbType.Double;
							}
							else
							{
								dbType = DbType.String;
								o = ((o != null) ? o.ToString() : null) ?? "";
							}
						}
					}
				}
			}
			return dbType;
		}
	}
}
