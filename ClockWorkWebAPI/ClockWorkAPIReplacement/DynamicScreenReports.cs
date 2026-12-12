using System;
using System.Collections;
using System.Data;
using System.Data.Common;
using System.Text;
using Databases;
using EncryptionClassLibrary;
using UnivOleDb;

namespace ClockWorkWebAPI.ClockWorkAPIReplacement
{
	// Token: 0x02000057 RID: 87
	public class DynamicScreenReports
	{
		// Token: 0x0600049A RID: 1178 RVA: 0x00020318 File Offset: 0x0001E518
		private static string GetStaffName(DataTable staffNamesTable, int personID)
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

		// Token: 0x0600049B RID: 1179 RVA: 0x000203C0 File Offset: 0x0001E5C0
		public static string DynamicDataToString(UnivDataAdapter da, IEncryption tripleDES, DataRow dr, DynamicControl dc)
		{
			return DynamicScreenReports.DynamicDataToString(da, tripleDES, dr, dc, "controlvalue", "controlvalue", "controlvalue");
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x000203EC File Offset: 0x0001E5EC
		public static string DynamicDataToString(UnivDataAdapter da, IEncryption tripleDES, DataRow dr, DynamicControl dc, string controlValIntColName, string controlValBytesColName, string controlValDateColName)
		{
			return DynamicScreenReports.DynamicDataToString(da, tripleDES, dr, dc, controlValIntColName, controlValBytesColName, controlValDateColName, "");
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00020414 File Offset: 0x0001E614
		public static string DynamicDataToString(UnivDataAdapter da, IEncryption tripleDES, DataRow dr, DynamicControl dc, string controlValIntColName, string controlValBytesColName, string controlValDateColName, string extraInfo)
		{
			return DynamicScreenReports.DynamicDataToString(da, tripleDES, dr, dc, controlValIntColName, controlValBytesColName, controlValDateColName, extraInfo, "");
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x0002043C File Offset: 0x0001E63C
		public static string DynamicDataToString(UnivDataAdapter da, IEncryption tripleDES, DataRow dr, DynamicControl dc, string controlValIntColName, string controlValBytesColName, string controlValDateColName, string extraInfo, string language)
		{
			return DynamicScreenReports.DynamicDataToString(dr, dc, controlValIntColName, controlValBytesColName, controlValDateColName, extraInfo, language);
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00020460 File Offset: 0x0001E660
		public static DataTable GetLookupList(int lookupGroupID, bool shouldAddBlankFirstItem, int defaultIndex, ref DataSet comboBoxData, bool useFrench)
		{
			DatabaseLayer clockWork = DatabaseLayerFactory.ClockWork;
			IEncryption encryption = clockWork.Encryption;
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
				string text3;
				if (shouldAddBlankFirstItem)
				{
					text3 = string.Concat(new string[]
					{
						"SELECT NULL AS lookuplistid,NULL AS lookupgroupid,NULL AS lookuptext,-999 AS ordernum,'' AS children UNION SELECT lookuplistid,lookupgroupid,",
						text,
						" AS lookuptext,ordernum,children FROM lookuplists WHERE lookupgroupid=",
						lookupGroupID.ToString(),
						" ORDER BY ordernum,lookuptext"
					});
				}
				else
				{
					text3 = string.Concat(new string[]
					{
						"SELECT lookuplistid,lookupgroupid,",
						text,
						" AS lookuptext,children FROM lookuplists WHERE lookupgroupid=",
						lookupGroupID.ToString(),
						" ORDER BY ordernum,lookuptext"
					});
				}
				text3 = string.Concat(new string[]
				{
					"SELECT lookuplistid,lookupgroupid,",
					text,
					" AS lookuptext,children FROM lookuplists WHERE lookupgroupid=",
					lookupGroupID.ToString(),
					" ORDER BY ordernum,lookuptext"
				});
				DbParameter[] array = new DbParameter[] { clockWork.GetParameter("@lookupgroupid", DbType.Int32, lookupGroupID) };
				dataTable = new DataTable(text2);
				try
				{
					clockWork.ExecuteQuery(text3, array);
				}
				catch (Exception ex)
				{
					dataTable = new DataTable();
				}
				dataTable.TableName = text2;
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
				DataTable dataTable4 = clockWork.ExecuteQuery(text3);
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

		// Token: 0x060004A0 RID: 1184 RVA: 0x00020708 File Offset: 0x0001E908
		public static DataTable LoadStaffNames(UnivDataAdapter da, IEncryption tripleDES, int gid)
		{
			return DynamicScreenReports.LoadStaffNames(gid);
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00020720 File Offset: 0x0001E920
		public static DataTable LoadStaffNames(int gid)
		{
			DatabaseLayer clockWork = DatabaseLayerFactory.ClockWork;
			IEncryption encryption = clockWork.Encryption;
			string text = "SELECT personid, '' AS lastfirstname, firstname, lastname,student_no FROM people WHERE isactive=1 AND personid IN (SELECT personid FROM peoplegroups WHERE groupid=@gid)";
			DataTable dataTable = clockWork.ExecuteQuery(text, new DbParameter[] { clockWork.GetParameter("@gid", DbType.Int32, gid) });
			DataTable dataTable2 = encryption.EncryptOrDecryptNameDataTableBatch(false, dataTable, new string[] { "firstname", "lastname", "student_no" });
			foreach (object obj in dataTable2.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["lastfirstname"] = dataRow["lastname"].ToString() + ", " + dataRow["firstname"].ToString();
			}
			return dataTable2;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00020824 File Offset: 0x0001EA24
		public static string GetLookupListValue(DataTable t, int lookupListID)
		{
			foreach (object obj in t.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				bool flag = dataRow.RowState != DataRowState.Deleted && dataRow[0] != DBNull.Value;
				if (flag)
				{
					int num = (int)dataRow[0];
					bool flag2 = num == lookupListID;
					if (flag2)
					{
						return dataRow[2].ToString();
					}
				}
			}
			return "";
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x000208D4 File Offset: 0x0001EAD4
		public static string DynamicDataToString(DataRow dr, DynamicControl dc, string controlValIntColName, string controlValBytesColName, string controlValDateColName, string extraInfo, string language)
		{
			DatabaseLayer clockWork = DatabaseLayerFactory.ClockWork;
			IEncryption encryption = clockWork.Encryption;
			ArrayList arrayList = new ArrayList();
			bool flag = extraInfo.Length > 0;
			if (flag)
			{
				string[] array = extraInfo.Split(new char[] { '~' });
				foreach (string text in array)
				{
					DynamicDataExtraInfo dynamicDataExtraInfo = new DynamicDataExtraInfo(text);
					arrayList.Add(dynamicDataExtraInfo);
				}
			}
			int controlCode = dc.ControlCode;
			DataSet dataSet = new DataSet();
			DataSet dataSet2 = new DataSet();
			string text2 = "";
			int setting = dc.Setting3;
			int num = controlCode;
			int num2 = num;
			switch (num2)
			{
			case 1:
			{
				bool flag2 = dr[controlValBytesColName] == DBNull.Value;
				byte[] array3;
				if (flag2)
				{
					array3 = null;
				}
				else
				{
					array3 = (byte[])dr[controlValBytesColName];
				}
				bool flag3 = array3 == null;
				if (flag3)
				{
					text2 = "";
				}
				else
				{
					bool flag4 = setting != 1;
					if (flag4)
					{
						text2 = Encoding.ASCII.GetString(array3);
					}
					else
					{
						text2 = encryption.Decrypt(array3);
					}
				}
				return text2;
			}
			case 2:
			case 4:
			{
				bool flag5 = dr[controlValIntColName] == DBNull.Value;
				if (flag5)
				{
					text2 = "";
				}
				else
				{
					bool flag6 = language.Equals("fr") && dr.Table.Columns.Contains("setting4string");
					if (flag6)
					{
						text2 = dr["setting4string"].ToString();
						bool flag7 = string.IsNullOrEmpty(text2);
						if (flag7)
						{
							text2 = dr["controlcaption"].ToString();
						}
					}
					else
					{
						bool flag8 = (int)dr[controlValIntColName] == 1;
						if (flag8)
						{
							text2 = "True";
						}
						else
						{
							text2 = "False";
						}
					}
				}
				return text2;
			}
			case 3:
			{
				int setting2 = dc.Setting1;
				bool flag9 = setting == 0 || setting == 2;
				if (flag9)
				{
					DataTable lookupList = DynamicScreenReports.GetLookupList(setting2, false, -1, ref dataSet, language.Equals("fr"));
					bool flag10 = lookupList == null;
					if (flag10)
					{
						text2 = "";
					}
					else
					{
						bool flag11 = dr[controlValIntColName] != DBNull.Value;
						if (flag11)
						{
							int num3 = (int)dr[controlValIntColName];
							text2 = DynamicScreenReports.GetLookupListValue(lookupList, num3);
						}
						else
						{
							text2 = "";
						}
					}
				}
				else
				{
					bool flag12 = dr[controlValBytesColName] == DBNull.Value;
					byte[] array3;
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
					}
					else
					{
						bool flag14 = (controlCode == 3 && setting == 1) || (controlCode == 1 && setting == 0);
						if (flag14)
						{
							text2 = Encoding.ASCII.GetString(array3);
						}
						else
						{
							bool flag15 = (controlCode == 3 && setting == -1) || (controlCode == 1 && setting == 1);
							if (flag15)
							{
								text2 = encryption.Decrypt(array3);
							}
						}
					}
				}
				return text2;
			}
			case 5:
			case 7:
			case 8:
			case 9:
				break;
			case 6:
			{
				bool flag16 = dr[controlValDateColName] == DBNull.Value;
				if (flag16)
				{
					text2 = "";
				}
				else
				{
					DateTime dateTime = (DateTime)dr[controlValDateColName];
					bool flag17 = arrayList.Count > 0;
					if (flag17)
					{
						string text3 = "";
						foreach (object obj in arrayList)
						{
							DynamicDataExtraInfo dynamicDataExtraInfo2 = (DynamicDataExtraInfo)obj;
							bool flag18 = dynamicDataExtraInfo2.Code == 'f';
							if (flag18)
							{
								text3 = dynamicDataExtraInfo2.CodeParams;
								break;
							}
						}
						bool flag19 = text3.Length > 0;
						if (flag19)
						{
							text2 = dateTime.ToString(text3);
						}
						else
						{
							text2 = dateTime.ToString("yyyy-MM-dd");
						}
					}
					else
					{
						text2 = dateTime.ToString("yyyy-MM-dd");
					}
				}
				return text2;
			}
			case 10:
			{
				bool flag20 = dr[controlValBytesColName] == DBNull.Value;
				byte[] array3;
				if (flag20)
				{
					array3 = null;
				}
				else
				{
					array3 = (byte[])dr[controlValBytesColName];
				}
				bool flag21 = array3 == null;
				if (flag21)
				{
					text2 = "";
				}
				else
				{
					text2 = Encoding.ASCII.GetString(array3);
				}
				return text2;
			}
			default:
				if (num2 == 14)
				{
					bool flag22 = dr[controlValIntColName] == DBNull.Value;
					if (flag22)
					{
						text2 = "";
					}
					else
					{
						int num4 = (int)dr[controlValIntColName];
						int setting3 = dc.Setting3;
						bool flag23 = dc.Setting4 == 1;
						bool flag24 = flag23;
						if (flag24)
						{
							string text4 = "SELECT controlcaption,setting4string FROM dynamiccontrols WHERE controlid=" + num4.ToString();
							DataTable dataTable = clockWork.ExecuteQuery(text4);
							bool flag25 = dataTable.Rows.Count > 0;
							if (flag25)
							{
								bool flag26 = language.Equals("fr");
								if (flag26)
								{
									text2 = dataTable.Rows[0][1].ToString();
									bool flag27 = string.IsNullOrEmpty(text2);
									if (flag27)
									{
										text2 = (string)dataTable.Rows[0][0];
									}
								}
								else
								{
									text2 = (string)dataTable.Rows[0][0];
								}
							}
							else
							{
								text2 = "";
							}
						}
						else
						{
							DataTable lookupList2 = DynamicScreenReports.GetLookupList(dc.Setting1, false, -1, ref dataSet, language.Equals("fr"));
							bool flag28 = lookupList2 == null;
							if (flag28)
							{
								text2 = "";
							}
							else
							{
								text2 = DynamicScreenReports.GetLookupListValue(lookupList2, num4);
							}
						}
					}
					return text2;
				}
				if (num2 == 100)
				{
					bool flag29 = dr[controlValIntColName] != DBNull.Value;
					if (flag29)
					{
						int num5 = ((dc.Setting1 > 0) ? dc.Setting1 : 2);
						string text5 = "stafflookup" + num5.ToString();
						bool flag30 = dataSet2.Tables.Contains(text5);
						DataTable dataTable2;
						if (flag30)
						{
							dataTable2 = dataSet2.Tables[text5];
						}
						else
						{
							dataTable2 = DynamicScreenReports.LoadStaffNames(num5);
							dataTable2.TableName = text5;
							dataSet2.Tables.Add(dataTable2);
						}
						int num6 = (int)dr[controlValIntColName];
						string staffName = DynamicScreenReports.GetStaffName(dataTable2, num6);
						text2 = staffName;
					}
					else
					{
						text2 = "";
					}
					return text2;
				}
				break;
			}
			text2 = "";
			return text2;
		}
	}
}
