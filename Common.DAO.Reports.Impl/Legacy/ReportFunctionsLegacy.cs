using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Text;
using System.Xml;
using ClockWorkLogger;
using Databases;
using EncryptionClassLibrary;
using TechnoPro.Common.DAO.Reports.Impl.Legacy.Entity;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.Reports;

namespace TechnoPro.Common.DAO.Reports.Impl.Legacy
{
	// Token: 0x0200000E RID: 14
	public static class ReportFunctionsLegacy
	{
		// Token: 0x0600010F RID: 271 RVA: 0x00020644 File Offset: 0x0001E844
		private static object DynamicDataToObjectAndString(DataRow dr, DynamicControl dc, string controlValIntColName, string controlValBytesColName, string controlValDateColName, string extraInfo, out string objectStringValue, OperationContext opContext)
		{
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, (opContext != null) ? opContext.TenantId : null);
			DynamicDataExtraInfoCollection dynamicDataExtraInfoCollection = new DynamicDataExtraInfoCollection();
			bool flag = extraInfo.Length > 0;
			if (flag)
			{
				string[] array = extraInfo.Split(new char[] { '~' });
				foreach (string text in array)
				{
					dynamicDataExtraInfoCollection.Add(new DynamicDataExtraInfo(text));
				}
			}
			int controlCode = dc.ControlCode;
			DataSet dataSet = new DataSet();
			DataSet dataSet2 = new DataSet();
			string text2 = "";
			object obj = null;
			int setting = dc.Setting3;
			int num = controlCode;
			int num2 = num;
			byte[] array3;
			if (num2 <= 14)
			{
				switch (num2)
				{
				case 1:
					break;
				case 2:
				case 4:
				{
					bool flag2 = dr[controlValIntColName] == DBNull.Value;
					if (flag2)
					{
						text2 = "";
						obj = null;
					}
					else
					{
						bool flag3 = (int)dr[controlValIntColName] == 1;
						if (flag3)
						{
							text2 = "Yes";
							obj = true;
						}
						else
						{
							text2 = "No";
							obj = false;
						}
					}
					goto IL_05DD;
				}
				case 3:
				{
					int setting2 = dc.Setting1;
					bool flag4 = setting == 0 || setting == 2;
					if (flag4)
					{
						DataTable lookupList = ReportFunctionsLegacy.GetLookupList(setting2, false, -1, ref dataSet, false, opContext);
						bool flag5 = lookupList == null;
						if (flag5)
						{
							text2 = "";
							obj = null;
						}
						else
						{
							bool flag6 = dr[controlValIntColName] != DBNull.Value;
							if (flag6)
							{
								int num3 = (int)dr[controlValIntColName];
								text2 = ReportFunctionsLegacy.GetLookupListValue(lookupList, num3);
								obj = text2;
							}
							else
							{
								text2 = "";
								obj = null;
							}
						}
					}
					else
					{
						bool flag7 = dr[controlValBytesColName] == DBNull.Value;
						if (flag7)
						{
							array3 = null;
						}
						else
						{
							array3 = (byte[])dr[controlValBytesColName];
						}
						bool flag8 = array3 == null;
						if (flag8)
						{
							obj = null;
							text2 = "";
						}
						else
						{
							bool flag9 = (controlCode == 3 && setting == 1) || (controlCode == 1 && setting == 0);
							if (flag9)
							{
								text2 = Encoding.ASCII.GetString(array3);
							}
							else
							{
								bool flag10 = (controlCode == 3 && setting == -1) || (controlCode == 1 && setting == 1);
								if (flag10)
								{
									text2 = databaseLayer.Encryption.Decrypt(array3);
								}
							}
							obj = text2;
						}
					}
					goto IL_05DD;
				}
				case 5:
				case 7:
				case 8:
				case 9:
					goto IL_05D1;
				case 6:
				{
					bool flag11 = dr[controlValDateColName] == DBNull.Value;
					if (flag11)
					{
						text2 = "";
						obj = DateTime.MinValue;
					}
					else
					{
						DateTime dateTime = (DateTime)dr[controlValDateColName];
						obj = dateTime;
						DynamicDataExtraInfo dateFormatExtraInfo = dynamicDataExtraInfoCollection.GetDateFormatExtraInfo();
						text2 = ReportFunctionsLegacy.FormatDate(dateFormatExtraInfo, dateTime, "yyyy-MM-dd");
					}
					goto IL_05DD;
				}
				case 10:
				{
					bool flag12 = dr[controlValBytesColName] == DBNull.Value;
					if (flag12)
					{
						array3 = null;
					}
					else
					{
						array3 = (byte[])dr[controlValBytesColName];
					}
					bool flag13 = array3 == null;
					if (flag13)
					{
						text2 = "";
						obj = null;
					}
					else
					{
						text2 = Encoding.ASCII.GetString(array3);
						obj = text2;
					}
					goto IL_05DD;
				}
				default:
				{
					if (num2 != 14)
					{
						goto IL_05D1;
					}
					bool flag14 = dr[controlValIntColName] == DBNull.Value;
					if (flag14)
					{
						obj = null;
						text2 = "";
					}
					else
					{
						int num4 = (int)dr[controlValIntColName];
						int setting3 = dc.Setting3;
						bool flag15 = dc.Setting4 == 1;
						bool flag16 = flag15;
						if (flag16)
						{
							string text3 = "SELECT controlcaption FROM dynamiccontrols WHERE controlid=" + num4.ToString();
							DataTable dataTable = databaseLayer.ExecuteQuery(text3);
							bool flag17 = dataTable.Rows.Count > 0;
							if (flag17)
							{
								text2 = (string)dataTable.Rows[0][0];
								obj = text2;
							}
							else
							{
								text2 = "";
								obj = null;
							}
						}
						else
						{
							DataTable lookupList2 = ReportFunctionsLegacy.GetLookupList(dc.Setting1, false, -1, ref dataSet, false, opContext);
							bool flag18 = lookupList2 == null;
							if (flag18)
							{
								text2 = "";
								obj = null;
							}
							else
							{
								text2 = ReportFunctionsLegacy.GetLookupListValue(lookupList2, num4);
								obj = text2;
							}
						}
					}
					goto IL_05DD;
				}
				}
			}
			else
			{
				if (num2 == 100)
				{
					bool flag19 = dr[controlValIntColName] != DBNull.Value;
					if (flag19)
					{
						int num5 = ((dc.Setting1 > 0) ? dc.Setting1 : 2);
						string text4 = "stafflookup" + num5.ToString();
						bool flag20 = dataSet2.Tables.Contains(text4);
						DataTable dataTable2;
						if (flag20)
						{
							dataTable2 = dataSet2.Tables[text4];
						}
						else
						{
							dataTable2 = ReportFunctionsLegacy.LoadStaffNames(num5, opContext);
							dataTable2.TableName = text4;
							dataSet2.Tables.Add(dataTable2);
						}
						int num6 = (int)dr[controlValIntColName];
						string staffName = ReportFunctionsLegacy.GetStaffName(dataTable2, num6);
						text2 = staffName;
						obj = num6;
					}
					else
					{
						obj = null;
						text2 = "";
					}
					goto IL_05DD;
				}
				if (num2 != 510)
				{
					goto IL_05D1;
				}
			}
			bool flag21 = dr[controlValBytesColName] == DBNull.Value;
			if (flag21)
			{
				array3 = null;
			}
			else
			{
				array3 = (byte[])dr[controlValBytesColName];
			}
			bool flag22 = array3 == null;
			if (flag22)
			{
				text2 = "";
				obj = null;
			}
			else
			{
				bool flag23 = setting != 1;
				if (flag23)
				{
					text2 = Encoding.ASCII.GetString(array3);
				}
				else
				{
					text2 = databaseLayer.Encryption.Decrypt(array3);
				}
				obj = text2;
			}
			DynamicDataExtraInfo dateFormatExtraInfo2 = dynamicDataExtraInfoCollection.GetDateFormatExtraInfo();
			bool flag24 = dateFormatExtraInfo2 != null;
			if (flag24)
			{
				try
				{
					obj = DateTime.Parse(text2);
					text2 = ReportFunctionsLegacy.FormatDate(dateFormatExtraInfo2, (DateTime)obj, "yyyy-MM-dd");
				}
				catch
				{
					obj = text2;
				}
			}
			goto IL_05DD;
			IL_05D1:
			obj = null;
			text2 = "";
			IL_05DD:
			objectStringValue = text2;
			return obj;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00020C4C File Offset: 0x0001EE4C
		public static string FormatDate(DynamicDataExtraInfo ei, DateTime dt, string defaultFormat)
		{
			bool flag = ei != null && ei.CodeParams.Length > 0;
			string text;
			if (flag)
			{
				text = dt.ToString(ei.CodeParams);
			}
			else
			{
				text = dt.ToString(defaultFormat);
			}
			return text;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00020C90 File Offset: 0x0001EE90
		public static DataTable GetLookupList(int lookupGroupID, bool shouldAddBlankFirstItem, int defaultIndex, ref DataSet comboBoxData, bool useFrench, OperationContext opContext)
		{
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, (opContext != null) ? opContext.TenantId : null);
			string text = (useFrench ? "lookupvalue" : "lookuptext");
			string text2 = "d" + lookupGroupID.ToString();
			DataTable dataTable = comboBoxData.Tables[text2];
			bool flag = dataTable != null;
			DataTable dataTable2;
			if (flag)
			{
				dataTable2 = dataTable.Copy();
			}
			else
			{
				string text3 = string.Concat(new string[]
				{
					"SELECT lookuplistid,lookupgroupid,",
					text,
					" AS lookuptext,children FROM lookuplists WHERE lookupgroupid=",
					lookupGroupID.ToString(),
					" ORDER BY ordernum,lookuptext"
				});
				DbParameter[] array = new DbParameter[] { databaseLayer.GetParameter("@lookupgroupid", DbType.Int32, lookupGroupID) };
				try
				{
					dataTable = databaseLayer.ExecuteQuery(text3, array);
				}
				catch (Exception ex)
				{
					CWLogger.Logger.Error("Common.DAO.Reports.Impl.Legacy.ReportFunctionsLegacy.GetLookupList:err={0}", ex.ToString());
					dataTable = new DataTable("t");
				}
				if (shouldAddBlankFirstItem)
				{
					comboBoxData.Tables.Add(dataTable);
				}
				bool flag2 = !comboBoxData.Tables.Contains("child");
				DataTable dataTable3;
				if (flag2)
				{
					dataTable3 = new DataTable("child");
					dataTable3.Columns.Add("tablename");
					dataTable3.Columns.Add("childlookupgroupid", typeof(int));
					comboBoxData.Tables.Add(dataTable3);
				}
				else
				{
					dataTable3 = comboBoxData.Tables["child"];
				}
				text3 = "SELECT childlist FROM lookupgroups WHERE lookupgroupid=" + lookupGroupID.ToString();
				DataTable dataTable4 = databaseLayer.ExecuteQuery(text3);
				bool flag3 = dataTable4.Rows.Count > 0 && dataTable4.Rows[0][0] != DBNull.Value;
				if (flag3)
				{
					DataRow dataRow = dataTable3.NewRow();
					dataRow[0] = dataTable.TableName;
					dataRow[1] = (int)dataTable4.Rows[0][0];
					dataTable3.Rows.Add(dataRow);
				}
				dataTable2 = dataTable.Copy();
			}
			return dataTable2;
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00020ED4 File Offset: 0x0001F0D4
		private static DataTable GetDataTable(ArrayList tables, string tableName)
		{
			string text = tableName.Trim().ToLower();
			foreach (object obj in tables)
			{
				DataTable dataTable = (DataTable)obj;
				string text2 = dataTable.TableName.ToLower().Trim();
				bool flag = text2.CompareTo(text) == 0;
				if (flag)
				{
					return dataTable;
				}
			}
			return null;
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00020F64 File Offset: 0x0001F164
		public static string CReplace(string strExpression, string strSearch, string strReplace, int intMode)
		{
			bool flag = intMode == 1;
			string text;
			if (flag)
			{
				text = "";
				strSearch = strSearch.ToUpper();
				string text2 = strExpression.ToUpper();
				for (int i = text2.IndexOf(strSearch); i >= 0; i = text2.IndexOf(strSearch))
				{
					text = text + strExpression.Substring(0, i) + strReplace;
					strExpression = strExpression.Substring(i + strSearch.Length);
					text2 = text2.Substring(i + strSearch.Length);
				}
				text += strExpression;
			}
			else
			{
				text = strExpression.Replace(strSearch, strReplace);
			}
			return text;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00021000 File Offset: 0x0001F200
		private static void MessageBoxShow(ref ArrayList errors, string message, bool suppressGuiMessages)
		{
			errors.Add(message);
			bool flag = !suppressGuiMessages;
			if (flag)
			{
				CWLogger.Logger.Debug("Common.DAO.Reports.Impl.Legacy.ReportFunctionsLegacy.MessageBoxShow:message={0}", message ?? "");
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0002103C File Offset: 0x0001F23C
		public static List<int> IntListFromString(string commaSeparatedNumbers)
		{
			List<int> list = new List<int>();
			bool flag = commaSeparatedNumbers == null;
			List<int> list2;
			if (flag)
			{
				list2 = list;
			}
			else
			{
				string[] array = commaSeparatedNumbers.Split(new char[] { ',' });
				foreach (string text in array)
				{
					string text2 = text.Trim();
					bool flag2 = !string.IsNullOrEmpty(text2);
					if (flag2)
					{
						int num;
						bool flag3 = int.TryParse(text2, out num);
						if (flag3)
						{
							list.Add(num);
						}
					}
				}
				list2 = list;
			}
			return list2;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x000210C8 File Offset: 0x0001F2C8
		private static void IfThenElse(ref TechnoPro.Common.DAO.Reports.Impl.Legacy.Entity.Report report, string colNameToMatch, string valToMatch, string colNameToSet_ONTRUE, string colValueToSet_ONTRUE, string colNameToSet_ONFALSE, string colValueToSet_ONFALSE)
		{
			DataView currentDataView = report.GetCurrentDataView();
			DataTable table = currentDataView.Table;
			foreach (object obj in table.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string text = dataRow[colNameToMatch].ToString().Trim().ToLower();
				bool flag = text.CompareTo(valToMatch) == 0;
				if (flag)
				{
					dataRow[colNameToSet_ONTRUE] = colValueToSet_ONTRUE;
				}
				else
				{
					dataRow[colValueToSet_ONFALSE] = colValueToSet_ONFALSE;
				}
			}
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00021178 File Offset: 0x0001F378
		public static void MessageBoxShow(string msg)
		{
			try
			{
				CWLogger.Logger.Trace(msg);
			}
			catch
			{
				CWLogger.Logger.Warn(msg);
			}
		}

		// Token: 0x06000118 RID: 280 RVA: 0x000211B8 File Offset: 0x0001F3B8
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
						object obj = ReportFunctionsLegacy.DynamicDataToObjectAndString(row3, dynamicControl, "valint", "valbytes", "valdate", "", out text4, opContext);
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

		// Token: 0x06000119 RID: 281 RVA: 0x00021520 File Offset: 0x0001F720
		public static void RunFunction(string dbName, ReportStep reportStep, ref TechnoPro.Common.DAO.Reports.Impl.Legacy.Entity.Report report, ArrayList customVariables, ref DataSet comboBoxData, ref DataTable staffNamesTable, DataSet lookupTablesForControls, ArrayList variables, DataTable sessions, object[] yearStartEnd, DataTable dynamicScreenNonDataControlsTable, DataTable searchCustomTable, int whoAmIPersonID, int dbLocationCode, ref ArrayList errors, bool getUserInputForVariableValues, bool suppressGuiMessages, string binPath, OperationContext opContext)
		{
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, (opContext != null) ? opContext.TenantId : null);
			IEncryption encryption = databaseLayer.Encryption;
			DataView currentDataView = report.GetCurrentDataView();
			DataTable dataTable = ((currentDataView != null) ? currentDataView.Table : null);
			string text = reportStep.Parameters;
			bool functionParametersAreEncrypted = report.FunctionParametersAreEncrypted;
			if (functionParametersAreEncrypted)
			{
				byte[] array = Convert.FromBase64String(text);
				text = encryption.Decrypt(array);
			}
			switch (reportStep.FunctionCode)
			{
			case eFunctionType.Remove_Items_With_Specific_Value:
			{
				string[] array2 = text.Split(new char[] { ',' });
				ReportFunction.RemoveItems(ref report, array2[0], array2[1]);
				break;
			}
			case eFunctionType.Reorder_Columns:
				ReportFunction.ReorderColumns(ref report, text);
				break;
			case eFunctionType.Map_Cells_to_Columns:
			{
				string[] array3 = text.Split(new char[] { '`' });
				bool flag = array3.Length != 0;
				if (flag)
				{
					string text2 = array3[0];
					string text3 = "";
					bool flag2 = array3.Length > 1;
					int num;
					if (flag2)
					{
						for (int i = 1; i < array3.Length; i++)
						{
							text3 = array3[1].Trim();
							bool flag3 = text3.Length > 0;
							if (flag3)
							{
								break;
							}
						}
						bool flag4 = text3.Length > 0;
						if (flag4)
						{
							try
							{
								num = int.Parse(text3);
							}
							catch
							{
								num = -1;
							}
						}
						else
						{
							num = -1;
						}
					}
					else
					{
						num = -1;
					}
					array3 = text2.Split(new char[] { ',' });
					bool flag5 = array3.Length > 1;
					if (flag5)
					{
						string text4 = array3[0];
						string text5 = array3[1];
						string text6 = "";
						for (int j = 2; j < array3.Length; j++)
						{
							bool flag6 = text6.Length > 0;
							if (flag6)
							{
								text6 += ",";
							}
							text6 += array3[j];
						}
						ReportFunction.MapCellsToColumns(num, ref report, text4, text5, text6, null, opContext);
					}
				}
				break;
			}
			case eFunctionType.Merge_Rows:
			{
				string[] array4 = text.Split(new char[] { '`' });
				string text7 = array4[0];
				bool flag7 = array4.Length > 1;
				string text8;
				if (flag7)
				{
					text8 = array4[1];
				}
				else
				{
					text8 = "";
				}
				ReportFunction.MergeRows(ref report, text7, text8);
				break;
			}
			case eFunctionType.Remove_Columns:
			{
				string[] array5 = text.Split(new char[] { ',' });
				ReportFunction.RemoveColumns(ref report, array5);
				break;
			}
			case eFunctionType.Combine_Columns:
			{
				string[] array3 = text.Split(new char[] { '`' });
				ReportFunction.CombineColumns(ref report, array3);
				break;
			}
			case eFunctionType.Map_Column_Names_to_Specific_Values:
				ReportFunction.MapColumnNamesToSpecificValues(ref report, text);
				break;
			case eFunctionType.Move_Data_to_Other_Columns_for_Specific_Rows:
			{
				string[] array3 = text.Split(new char[] { '`' });
				ReportFunction.MoveDataToOtherColumnsForSpecificRows(ref report, array3[0], array3[1]);
				break;
			}
			case eFunctionType.Concatenate_Column_Cell_Data_Text:
				ReportFunction.ConcatenateColumnCellDataText(ref report, text);
				break;
			case eFunctionType.Search_and_Replace_Case_Sensitive:
			{
				string[] array3 = text.Split(new char[] { '`' });
				bool flag8 = array3.Length == 3;
				if (flag8)
				{
					ReportFunction.SearchAndReplaceCaseSensitive(ref report, array3[0], array3[1], array3[2]);
				}
				break;
			}
			case eFunctionType.Remove_Extra_Spaces_From_Comma_Separated_List:
				ReportFunction.RemoveExtraSpacesFromCommaSeparatedList(ref report, text);
				break;
			case eFunctionType.Mark_Rows_as_Special_That_Have_Differing_Values_for_Unique_Row_Groups:
			{
				string[] array3 = text.Split(new char[] { '`' });
				bool flag9 = array3.Length == 3;
				if (flag9)
				{
					ReportFunction.MarkRowsAsSpecialThatHaveDiffereningValuesForUniqueRowGroups(ref report, array3[0], array3[1], array3[2]);
				}
				break;
			}
			case eFunctionType.Remove_Duplicate_Rows:
			{
				int num2 = text.IndexOf('`');
				bool flag10 = num2 > 0 && num2 < text.Length - 1;
				if (flag10)
				{
					bool flag11 = text.Substring(num2 + 1).Trim().CompareTo("1") == 0;
					ReportFunction.RemoveDuplicateRows(ref report, text.Substring(0, num2), flag11);
				}
				else
				{
					ReportFunction.RemoveDuplicateRows(ref report, text, true);
				}
				break;
			}
			case eFunctionType.Extract_and_Return_Rows_With_Temp_or_Invalid_Student_Numbers:
			{
				string[] array3 = text.Split(new char[] { ',' });
				bool flag12 = array3.Length >= 1;
				if (flag12)
				{
					bool flag13 = array3.Length >= 2;
					int num3;
					if (flag13)
					{
						string text9 = array3[1].Trim();
						bool flag14 = text9.Length > 0;
						if (flag14)
						{
							try
							{
								num3 = Convert.ToInt32(text9);
							}
							catch
							{
								num3 = -1;
							}
						}
						else
						{
							num3 = -1;
						}
					}
					else
					{
						num3 = -1;
					}
					ReportFunction.ExtractAndReturnRowsWithTemporaryStudentNumbers(ref report, array3[0], num3);
				}
				break;
			}
			case eFunctionType.Remove_Rows_With_Temp_or_Invalid_Student_Numbers:
			{
				string[] array3 = text.Split(new char[] { ',' });
				bool flag15 = array3.Length >= 1;
				if (flag15)
				{
					bool flag16 = array3.Length >= 2;
					int num5;
					int num6;
					if (flag16)
					{
						string text10 = array3[1].Trim();
						bool flag17 = text10.Length > 0;
						if (flag17)
						{
							int num4 = text10.IndexOf('-');
							bool flag18 = num4 > 0;
							if (flag18)
							{
								string text11 = text10.Substring(0, num4);
								string text12 = text10.Substring(num4 + 1);
								try
								{
									num5 = int.Parse(text11);
									num6 = int.Parse(text12);
								}
								catch
								{
									num5 = -1;
									num6 = -1;
								}
							}
							else
							{
								try
								{
									num5 = Convert.ToInt32(text10);
									num6 = num5;
								}
								catch
								{
									num5 = -1;
									num6 = -1;
								}
							}
						}
						else
						{
							num5 = -1;
							num6 = -1;
						}
					}
					else
					{
						num5 = -1;
						num6 = -1;
					}
					ReportFunction.RemoveRowsWithTemporaryStudentNumbers(ref report, array3[0], num5, num6);
				}
				break;
			}
			case eFunctionType.Breakdown_Numbers:
			{
				string[] array6 = ReportFunction.SplitStringIntoNEWLINE_delimitered_parts(text, true);
				bool flag19 = array6.Length <= 1;
				if (flag19)
				{
					ReportFunction.BreakdownNumbers(ref report, text, opContext);
				}
				else
				{
					ReportFunction.BreakdownNumbers(ref report, array6[0], array6[1], opContext);
				}
				break;
			}
			case eFunctionType.Keep_Only_Duplicate_Rows:
				ReportFunction.KeepOnlyDuplicateRows(ref report, text);
				break;
			case eFunctionType.Force_Specific_Columns_in_a_Specific_Order:
				ReportFunction.ForceSpecificColumnsAndOrdering(ref report, text);
				break;
			case eFunctionType.Split_Col_Data_into_Multiple_Columns:
				ReportFunction.SplitColDataIntoMultipleColumns(ref report, text);
				break;
			case eFunctionType.Stamp_Current_Table:
				try
				{
					string[] array7 = text.Split(new char[] { '`' });
					string text13 = array7[0];
					string text14 = array7[1].Trim().ToLower();
					string text15 = array7[2];
					DataView currentDataView2 = report.GetCurrentDataView();
					ReportFunction.StampTable(ref currentDataView2, text13, text14, text15);
				}
				catch (Exception ex)
				{
					ReportFunctionsLegacy.MessageBoxShow(ref errors, ex.ToString(), suppressGuiMessages);
				}
				break;
			case eFunctionType.Change_Column_DataTypes:
			{
				DataView dataView = report.GetCurrentDataView();
				ReportFunction.ChangeColumnDataTypes(ref dataView, text);
				break;
			}
			case eFunctionType.Add_New_Columns_Dynamic:
				try
				{
					DataTable dataTable2 = databaseLayer.ExecuteQuery(text);
					bool flag20 = dataTable2.Rows.Count > 0;
					if (flag20)
					{
						string text16 = "";
						for (int k = 0; k < dataTable2.Rows.Count; k++)
						{
							bool flag21 = text16.Length > 0;
							if (flag21)
							{
								text16 += "`";
							}
							text16 += dataTable2.Rows[k][0].ToString();
						}
						DataView dataView = report.GetCurrentDataView();
						ReportFunction.AddNewColumns(ref dataView, text16);
					}
				}
				catch (Exception ex2)
				{
					ReportFunctionsLegacy.MessageBoxShow(ref errors, ex2.ToString(), suppressGuiMessages);
				}
				break;
			case eFunctionType.Create_New_Boolean_Columns_from_Unique_Values_in_a_Column:
				ReportFunction.CreateNewBooleanColumnsFromUniqueValuesInAColumn(ref report, text);
				break;
			case eFunctionType.Multiple_Rows_One_for_each_Value_in_a_Delimiter_Separated_Column_Cell:
			{
				string[] array8 = text.Split(new char[] { '`' });
				ReportFunction.MultiplyRows(ref report, array8[0], array8[1]);
				break;
			}
			case eFunctionType.Merge_Rows_Exclude_Duplicate_Items_in_Comma_Separated_Lists:
				try
				{
					string[] array9 = text.Split(new char[] { '`' });
					string text17 = array9[0];
					bool flag22 = array9.Length > 1;
					string text18;
					if (flag22)
					{
						text18 = array9[1];
					}
					else
					{
						text18 = "";
					}
					ReportFunction.MergeRowsExcludeDuplicatesInCommaSeparatedList(ref report, text17, text18);
				}
				catch (Exception ex3)
				{
					ReportFunctionsLegacy.MessageBoxShow(ref errors, ex3.ToString(), suppressGuiMessages);
				}
				break;
			case eFunctionType.Add_Time_Duration_Column:
				ReportFunction.AddTimeDurationColumn(ref report, text);
				break;
			case eFunctionType.Add_Column_with_Count_of_Delimitered_Items_in_Another_Column:
			{
				string[] array10 = text.Split(new char[] { ',' });
				string text19 = ",";
				bool flag23 = array10.Length > 2;
				if (flag23)
				{
					text19 = array10[2];
				}
				ReportFunction.AddColumnWithCountOfCommaSeparatedItemsInAnotherColumn(ref report, array10[0], array10[1], text19);
				break;
			}
			case eFunctionType.Set_All_Blank_Cells_to_NULL:
				ReportFunction.SetBlankCellsToNull(ref report, text);
				break;
			case eFunctionType.Merge_Accommodations_for_Students_With_2_Rows_of_Accommodations:
				try
				{
					string[] array11 = text.Split(new char[] { '`' });
					string text20 = array11[0];
					bool flag24 = array11.Length > 1;
					string text21;
					if (flag24)
					{
						text21 = array11[1];
					}
					else
					{
						text21 = "";
					}
					ReportFunction.Merge2DifferentSetsOfStudentAccommodationsForTheSameStudent(ref report, text20, text21);
				}
				catch (Exception ex4)
				{
					ReportFunctionsLegacy.MessageBoxShow(ref errors, ex4.ToString(), suppressGuiMessages);
				}
				break;
			case eFunctionType.Encrypt_Data:
			{
				bool flag25 = text.IndexOf("`") > 0;
				string text22;
				string text23;
				string text24;
				if (flag25)
				{
					string[] array12 = text.Split(new char[] { '`' });
					bool flag26 = array12.Length == 2;
					if (flag26)
					{
						text22 = array12[1];
						text23 = array12[0];
						text24 = "";
					}
					else
					{
						bool flag27 = array12.Length == 3;
						if (flag27)
						{
							text22 = array12[2];
							text24 = array12[0];
							text23 = array12[1];
						}
						else
						{
							text24 = "";
							text23 = "";
							text22 = text;
						}
					}
				}
				else
				{
					text24 = "";
					text23 = "";
					text22 = text;
				}
				ReportFunction.EncryptData(ref report, text22, text24, text23, opContext);
				break;
			}
			case eFunctionType.Insert_Rows_From_Current_Table_Into_a_Database_Table:
				ReportFunction.InsertRowsIntoADatabaseTable(ref report, text);
				break;
			case eFunctionType.Backup_ClockWork_Database:
				ReportFunction.BackupDatabase(ref report, ref errors, text, binPath, opContext);
				break;
			case eFunctionType.Export_Data:
				ReportFunction.ExportDatabase(ref report, ref errors, text, binPath);
				break;
			case eFunctionType.Merge_Rows_by_Removing_Duplicate_Rows:
				ReportFunction.MergeRowsByDroppingDuplicateRows(ref report, ref errors, text);
				break;
			case eFunctionType.Explode_Rows_for_Per_Screen_List_Data:
			{
				string[] array13 = text.Split(Environment.NewLine.ToCharArray());
				bool flag28 = false;
				bool flag29 = array13.Length != 0;
				if (flag29)
				{
					bool flag30 = array13.Length > 1;
					if (flag30)
					{
						for (int l = 1; l < array13.Length; l++)
						{
							bool flag31 = array13[l].Trim().CompareTo("1") == 0;
							if (flag31)
							{
								flag28 = true;
								break;
							}
						}
					}
					ReportFunction.ExplodeListData(ref report, currentDataView.Table.Columns.IndexOf(array13[0]), flag28, opContext);
				}
				break;
			}
			case eFunctionType.Drop_Day_From_Dates_Only_Keep_Month_and_Year:
				ReportFunction.GeneralizeDateToMonth(ref report, text.Split(new char[] { ',' }));
				break;
			case eFunctionType.Extract_Unique_Students_With_Row_Having_the_Min_Max_Value_In_a_Specific_Column:
			{
				string[] array14 = ReportFunction.SplitStringIntoNEWLINE_delimitered_parts(text, true);
				bool flag32 = array14[0].Trim().ToLower().CompareTo("min") == 0;
				ReportFunction.ExtractUniqueStudentsWithRowHavingTheMinimumValueInASpecificColumn(ref report, flag32, array14[1]);
				break;
			}
			case eFunctionType.Decrypt_and_Fix_Appointment_Memos:
			{
				string[] array15 = text.Split(new char[] { '`' });
				ReportFunction.DecryptAndFixAppointmentMemos(ref report, array15[0], array15[1], DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, (opContext != null) ? opContext.TenantId : null).Encryption);
				break;
			}
			case eFunctionType.Pull_in_Data_Using_Sql:
				ReportFunction.PullInData(ref report, text, opContext);
				break;
			case eFunctionType.Sort_Attendees_Into_Staff_Facilitator_and_Client_Groups_With_Counts:
				ReportFunction.SortAttendeesIntoStaffFacilatorAndClientGroupsWithCounts(ref report);
				break;
			case eFunctionType.Split_Strings:
			{
				int num7 = text.IndexOf('`');
				string text25 = text.Substring(0, num7);
				string text26 = text.Substring(num7 + 1);
				StringInt[] array16 = StringInt.ParseStringIntArray(text26);
				ReportFunction.SplitStrings(ref report, text25, array16);
				break;
			}
			case eFunctionType.Find_Personids:
				ReportFunction.FindPersonids(ref report, text, opContext);
				break;
			case eFunctionType.Divide_and_Conquer:
				ReportFunction.BreakdownMultiple(ref report, text);
				break;
			case eFunctionType.Remove_Duplicate_Items_From_Comma_Separated_List:
				ReportFunction.RemoveDuplicateItemsFromListInOneCell(ref report, text);
				break;
			case eFunctionType.Add_Boolean_Count_Across_Columns:
				ReportFunction.AddBooleanCountAcrossColumns(ref report, text);
				break;
			case eFunctionType.Load_All_Active_Students_With_Specific_Data:
			{
				string[] array17 = ReportFunction.SplitStringIntoNEWLINE_delimitered_parts(text, true);
				string text27 = "";
				foreach (string text28 in array17)
				{
					bool flag33 = text27.Length > 0;
					if (flag33)
					{
						text27 += ",";
					}
					text27 += text28;
				}
				report.AddVariable("cids", text27);
				ReportFunction.LoadAllActiveStudentsWithSpecificData(ref report, opContext);
				break;
			}
			case eFunctionType.Breakdown_Checkbox_Counts:
				ReportFunction.BreakdownCheckboxCounts(ref report, text);
				break;
			case eFunctionType.Cross_Reference_With_Accommodations:
				ReportFunction.CrossReferenceWithAccommodations(ref report, text, opContext);
				break;
			case eFunctionType.Import_from_formatted_text_file:
			{
				DataView dataView2 = ReportFunction.LoadTextFormattedTable(text);
				report.AddResult(dataView2);
				break;
			}
			case eFunctionType.Delete_file:
				File.Delete(text);
				break;
			case eFunctionType.Only_keep_first_row_for_each_group:
				ReportFunction.OnlyKeepFirstRows(ref report, text);
				break;
			case eFunctionType.Execute_command_line:
			{
				string[] array19 = ReportFunction.SplitStringIntoNEWLINE_delimitered_parts(text, false);
				ReportFunction.ExecuteCommandLine(ref report, array19[0], (array19.Length > 1) ? array19[1] : "");
				break;
			}
			case eFunctionType.Write_Table_to_OleDb_Database:
			{
				string[] array20 = ReportFunction.SplitStringIntoNEWLINE_delimitered_parts(text, true);
				ReportFunction.WriteTableToOleDbDatabase(ref report, array20[0], array20[1]);
				break;
			}
			case eFunctionType.Write_Data_CUSTOM_DATA:
				ReportFunction.WriteData_CUSTOM_DATA(ref report, opContext);
				break;
			case eFunctionType.Write_Data_CUSTOM_COURSES:
				ReportFunction.WriteData_CUSTOM_COURSES(ref report, opContext);
				break;
			case eFunctionType.Consume_Web_Service:
			{
				string[] array20 = ReportFunction.SplitStringIntoNEWLINE_delimitered_parts(text, true);
				bool flag34 = array20.Length > 3;
				string[] array21;
				if (flag34)
				{
					array21 = new string[array20.Length - 3];
					for (int n = 0; n < array21.Length; n++)
					{
						array21[n] = array20[n + 3];
					}
				}
				else
				{
					array21 = new string[0];
				}
				ReportFunction.ConsumeWebService(ref report, array20[0], array20[1], array20[2], null, array21);
				break;
			}
			case eFunctionType.Import_CSV_File:
			{
				string[] array22 = ReportFunction.SplitStringIntoNEWLINE_delimitered_parts(text, true);
				string text29 = array22[0];
				string text30 = ((array22.Length > 1) ? array22[1].Trim() : "");
				bool flag35 = text30.CompareTo("1") == 0;
				ReportFunction.ImportCsvFile(ref report, text29, flag35);
				break;
			}
			case eFunctionType.Split2:
			{
				string[] array23 = ReportFunction.SplitStringIntoNEWLINE_delimitered_parts(text, true);
				string text31 = array23[0];
				string text32 = array23[1];
				bool flag36 = array23.Length > 2;
				string[] array24;
				if (flag36)
				{
					array24 = new string[array23.Length - 2];
					for (int num8 = 2; num8 < array23.Length; num8++)
					{
						array24[num8 - 2] = array23[num8];
					}
				}
				else
				{
					array24 = new string[0];
				}
				ReportFunction.Split2(ref report, text31, text32, array24);
				break;
			}
			case eFunctionType.Date_Add:
			{
				string[] array25 = ReportFunction.SplitStringIntoNEWLINE_delimitered_parts(text, true);
				ReportFunction.DateAdd(ref report, array25[0], (array25[1].Length > 0) ? array25[1][0] : 'm', array25[2]);
				break;
			}
			case eFunctionType.If_then_else:
			{
				string[] array26 = ReportFunction.SplitStringIntoNEWLINE_delimitered_parts(text, true);
				int num9 = array26[0].IndexOf('=');
				int num10 = array26[1].IndexOf('=');
				int num11 = array26[2].IndexOf('=');
				ReportFunctionsLegacy.IfThenElse(ref report, array26[0].Substring(0, num9), array26[0].Substring(num9 + 1).ToLower(), array26[1].Substring(0, num10), array26[1].Substring(num10 + 1), array26[2].Substring(0, num11), array26[2].Substring(num11 + 1));
				break;
			}
			case eFunctionType.Copy_Columns:
			{
				string[] array27 = ReportFunction.SplitStringIntoNEWLINE_delimitered_parts(text, true);
				ReportFunction.CopyColumns(ref report, array27);
				break;
			}
			case eFunctionType.CustomFunctions_Fanshawe:
			{
				string text33 = "";
				string text34 = "h";
				string text35 = "p";
				string text36 = "";
				XmlNode xmlNode = null;
				foreach (object obj in variables)
				{
					Variable variable = (Variable)obj;
					bool flag37 = variable.VariableName.CompareTo("studentnumberencryptdatasync") == 0;
					if (flag37)
					{
						text33 = encryption.Decrypt((byte[])variable.VariableValue);
					}
					else
					{
						bool flag38 = variable.VariableName.CompareTo("studentno") == 0;
						if (flag38)
						{
							text33 = (string)variable.VariableValue;
						}
						else
						{
							bool flag39 = variable.VariableName.CompareTo("addresstypecodelocal") == 0;
							if (flag39)
							{
								text34 = (string)variable.VariableValue;
							}
							else
							{
								bool flag40 = variable.VariableName.CompareTo("addresstypecodeperm") == 0;
								if (flag40)
								{
									text35 = (string)variable.VariableValue;
								}
								else
								{
									bool flag41 = variable.VariableName.CompareTo("programStatusesToIgnore") == 0;
									if (flag41)
									{
										text36 = (string)variable.VariableValue;
									}
									else
									{
										bool flag42 = variable.VariableName.CompareTo("xmlfilename") == 0;
										if (flag42)
										{
											XmlDocument xmlDocument = new XmlDocument();
											xmlDocument.Load((string)variable.VariableValue);
											xmlNode = xmlDocument.FirstChild;
										}
									}
								}
							}
						}
					}
				}
				DateTime currentSemesterStart = ReportFunction.GetCurrentSemesterStart();
				CustomReport.FanshaweGetStudentData(xmlNode, ref report, text33, currentSemesterStart, text34, text35, text36);
				break;
			}
			case eFunctionType.Remove_Rows_By_Comparison_Operator:
				ReportFunction.RemoveRowsByComparison(ref report, text);
				break;
			case eFunctionType.Right:
			{
				string[] array28 = text.Split(new char[] { '`' });
				ReportFunction.RightLeft(ref report, true, array28[0], array28[1], int.Parse(array28[2]));
				break;
			}
			case eFunctionType.Left:
			{
				string[] array29 = text.Split(new char[] { '`' });
				ReportFunction.RightLeft(ref report, false, array29[0], array29[1], int.Parse(array29[2]));
				break;
			}
			case eFunctionType.Search_and_Replace_Case_INsensitive:
			{
				string[] array30 = ReportFunction.SplitStringIntoNEWLINE_delimitered_parts(text, true);
				ReportFunction.SearchAndReplaceCaseInsensitive(ref report, array30);
				break;
			}
			case eFunctionType.Course_Calculate_Start_End_Dates:
				ReportFunction.FigureOutCourseStartEndDates(ref report, text);
				break;
			case eFunctionType.Only_Keep_Rows_Where_a_Column_has_a_matching_value:
			{
				string[] array31 = ReportFunction.SplitStringIntoNEWLINE_delimitered_parts(text, true);
				string[] array32 = new string[array31.Length - 1];
				for (int num12 = 1; num12 < array31.Length; num12++)
				{
					array32[num12 - 1] = array31[num12].ToLower().Trim();
				}
				ReportFunction.OnlyKeepRowsWhereASpecificColumnMatchesOneOfASetOfValues(ref report, array31[0], array32);
				break;
			}
			case eFunctionType.Date_fix:
			{
				string[] array33 = ReportFunction.SplitStringIntoNEWLINE_delimitered_parts(text, true);
				ReportFunction.DateFix(ref report, array33[0], array33[1]);
				break;
			}
			case eFunctionType.Rows_to_columns_DynamicScreenFormat_for_per_appointment_data:
			{
				DataTable dataTable3 = ReportFunction.FixPerAppData(report.GetCurrentDataView(), opContext);
				DataView dataView = dataTable3.DefaultView;
				report.AddResult(dataView);
				break;
			}
			case eFunctionType.Run_Custom_Function:
				ReportFunction.RunCustomFunction(ref report, text, opContext);
				break;
			case eFunctionType.CustomFunctions_Fanshawe_Changed:
			{
				XmlNode xmlNode2 = null;
				foreach (object obj2 in variables)
				{
					Variable variable2 = (Variable)obj2;
					bool flag43 = variable2.VariableName.CompareTo("xmlfilename") == 0;
					if (flag43)
					{
						XmlDocument xmlDocument2 = new XmlDocument();
						xmlDocument2.Load((string)variable2.VariableValue);
						xmlNode2 = xmlDocument2.FirstChild;
					}
				}
				CustomReport.FanshaweGetChangedStudentData(xmlNode2, ref report);
				break;
			}
			case eFunctionType.Remove_Non_ClockWork_Students:
				ReportFunction.RemoveNonClockWorkStudents(text.Trim(), ref report, opContext);
				break;
			case eFunctionType.Cross_reference_per_app_data2:
				report.AddResult(ReportFunction.CrossReferencePerAppointmentData(report.GetCurrentDataView().Table, text, ref comboBoxData, staffNamesTable, opContext).DefaultView);
				break;
			case eFunctionType.Remove_Rows:
			{
				string[] array34 = ReportFunction.SplitStringIntoNEWLINE_delimitered_parts(text, true);
				bool flag44 = array34.Length > 2 && "1yesYestrueTrue".IndexOf(array34[2]) >= 0;
				ReportFunction.RemoveRows(array34[0], array34[1], flag44, ref report);
				break;
			}
			case eFunctionType.Convert_Timetable_to_ClockWork_Timetable:
			{
				bool flag45 = text.Equals("");
				if (flag45)
				{
					ReportFunction.ConvertTimetableToClockWorkTimetable(report);
				}
				else
				{
					string[] array35 = ReportFunction.SplitStringIntoNEWLINE_delimitered_parts(text, true);
					ReportFunction.ConvertTimetableToClockWorkTimetable(array35[0], array35[1], array35[2], array35[3], array35[4], ref report);
				}
				break;
			}
			case eFunctionType.Freeze_Table:
			{
				DataView currentDataView3 = report.GetCurrentDataView();
				bool flag46 = currentDataView3 != null;
				if (flag46)
				{
					string[] array36 = text.Split(new char[] { ',' });
					foreach (string text37 in array36)
					{
						DataTable dataTable4 = currentDataView3.Table.Copy();
						DataView dataView3 = new DataView(dataTable4);
						dataView3.Sort = currentDataView3.Sort;
						report.AddResultNotPrimary(dataView3, text37);
					}
				}
				break;
			}
			case eFunctionType.Merge_Primary_and_Secondary_Columns:
				ReportFunction.MergePrimaryAndSecondaryColumns(report, text);
				break;
			case eFunctionType.Combine_Boolean_Columns:
			{
				string[] array38 = ReportFunction.SplitStringIntoNEWLINE_delimitered_parts(text, true);
				ReportFunction.MergeBooleanColumns(report, array38[0], array38[1], array38[2].ToLower());
				break;
			}
			case eFunctionType.Export_to_xml:
				ReportFunction.ExportToXml(ref report, text);
				break;
			case eFunctionType.Decrypt_Dynamic_Data:
				ReportFunction.DecryptDynamicData(ref report, encryption);
				break;
			case eFunctionType.Export_to_csv:
			{
				string text38 = text;
				ReportFunction.ExportToDelimeteredText(report.GetCurrentDataView(), text38, binPath, false, ",", Environment.NewLine);
				break;
			}
			case eFunctionType.Cross_Reference_With_Accommodations2:
				ReportFunction.CrossReferenceWithAccommodations2(ref report, text, opContext);
				break;
			case eFunctionType.Decrypt_and_fix_dynamic_data:
				ReportFunction.DecryptDynamicData(ref report, encryption);
				ReportFunction.MergeRows(ref report, text);
				break;
			case eFunctionType.Execute_Basic_Oracle_Query:
			{
				string[] array39 = ReportFunction.SplitStringIntoNEWLINE_delimitered_parts(text, true);
				DatabaseLayer databaseLayer2 = new DatabaseLayer();
				databaseLayer2.ProviderName = ProviderNames.OracleClient;
				databaseLayer2.ConnectionString = array39[0];
				string text39 = array39[1];
				bool flag47 = dataTable != null && dataTable.Rows.Count > 0;
				if (flag47)
				{
					foreach (object obj3 in dataTable.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj3;
						string text40 = "@" + dataColumn.ColumnName;
						bool flag48 = text39.IndexOf(text40, StringComparison.OrdinalIgnoreCase) >= 0;
						if (flag48)
						{
							text39 = text39.Replace(text40, dataTable.Rows[0][dataColumn].ToString());
						}
					}
				}
				DataTable dataTable5 = databaseLayer2.ExecuteQuery(text39);
				report.AddResult(dataTable5.DefaultView);
				break;
			}
			}
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00022CF0 File Offset: 0x00020EF0
		public static string GetStaffName(DataTable staffNamesTable, int personID)
		{
			foreach (object obj in staffNamesTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				int num = (int)dataRow[0];
				bool flag = num == personID;
				if (flag)
				{
					return dataRow[2].ToString() + " " + dataRow[3].ToString();
				}
			}
			return "";
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00022D98 File Offset: 0x00020F98
		public static DataTable LoadStaffNames(int gid, OperationContext opContext)
		{
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] array = new DbParameter[] { databaseLayer.GetParameter("@gid", DbType.Int32, gid) };
			DataTable dataTable = databaseLayer.ExecuteQuery("SELECT personid, '' AS lastfirstname, firstname, lastname,student_no FROM people WHERE isactive=1 AND personid IN (SELECT personid FROM peoplegroups WHERE groupid=@gid)", array);
			DataTable dataTable2 = databaseLayer.Encryption.EncryptOrDecryptNameDataTableBatch(false, dataTable, new string[] { "firstname", "lastname", "student_no" });
			DataColumn dataColumn = dataTable2.Columns["lastfirstname"];
			dataColumn.ReadOnly = false;
			dataColumn.MaxLength = int.MaxValue;
			foreach (object obj in dataTable2.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["lastfirstname"] = dataRow["lastname"].ToString() + ", " + dataRow["firstname"].ToString();
			}
			return dataTable2;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00022EC8 File Offset: 0x000210C8
		public static string GetLookupListValue(DataTable t, int lookupListID)
		{
			foreach (object obj in t.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				bool flag = dataRow.RowState != DataRowState.Deleted && dataRow[0] != DBNull.Value;
				if (flag)
				{
					int num = ((dataRow[0] is DBNull) ? 0 : ((int)dataRow[0]));
					bool flag2 = num == lookupListID;
					if (flag2)
					{
						return dataRow[2].ToString();
					}
				}
			}
			return "";
		}
	}
}
