using System;
using System.Collections;
using System.Data;
using System.Xml;
using TechnoPro.Common.DAO.Reports.Impl.Legacy.Entity;

namespace TechnoPro.Common.DAO.Reports.Impl.Legacy
{
	// Token: 0x0200000C RID: 12
	public class CustomReport
	{
		// Token: 0x06000061 RID: 97 RVA: 0x000083E8 File Offset: 0x000065E8
		public static void FanshaweGetStudentData(XmlNode x, ref Report report, string student_no, DateTime excludeCoursesBeforeDate, string addressTypeCode_local, string addressTypeCode_permanent, string programStatusesToIgnore)
		{
			bool flag = x != null;
			if (flag)
			{
				CustomReport.FanshaweParseXml(x, ref report, student_no, excludeCoursesBeforeDate, addressTypeCode_local, addressTypeCode_permanent, programStatusesToIgnore);
			}
			else
			{
				DataView currentDataView = report.GetCurrentDataView();
				DataTable table = currentDataView.Table;
				bool flag2 = table.Rows.Count > 0;
				if (flag2)
				{
					Guid guid = new Guid(table.Rows[0][0].ToString());
					string text = "Guid(" + guid.ToString() + ")";
					string[] array = new string[] { student_no, text };
					DataView dataView = currentDataView;
					string text2 = "https://lfacs2.fanshawec.ca/ClockWork/ClockWork.asmx";
					string text3 = "ClockWorkData";
					string text4 = "GetStudentData";
					string text5 = "";
					object[] array2 = array;
					object obj = ReportFunction.ConsumeWebService0(dataView, text2, text3, text4, text5, array2);
					bool flag3 = obj != null && obj is XmlNode;
					if (flag3)
					{
						x = (XmlNode)obj;
						CustomReport.FanshaweParseXml(x, ref report, student_no, excludeCoursesBeforeDate, addressTypeCode_local, addressTypeCode_permanent, programStatusesToIgnore);
					}
				}
			}
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000084E0 File Offset: 0x000066E0
		public static void FanshaweGetChangedStudentData(XmlNode x, ref Report report)
		{
			bool flag = x != null;
			if (flag)
			{
				CustomReport.FanshaweParseXmlChanged(x, ref report);
			}
			else
			{
				DataView currentDataView = report.GetCurrentDataView();
				DataTable table = currentDataView.Table;
				bool flag2 = table.Rows.Count > 0;
				if (flag2)
				{
					Guid guid = new Guid(table.Rows[0][0].ToString());
					string text = "Guid(" + guid.ToString() + ")";
					object[] array = new object[]
					{
						DateTime.Now.AddDays(-1.0),
						text
					};
					object obj = ReportFunction.ConsumeWebService0(currentDataView, "https://lfacs2.fanshawec.ca/ClockWork/ClockWork.asmx", "ClockWorkData", "GetChangedStudents", "", array);
					bool flag3 = obj != null && obj is XmlNode;
					if (flag3)
					{
						x = (XmlNode)obj;
						CustomReport.FanshaweParseXmlChanged(x, ref report);
					}
				}
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000085DC File Offset: 0x000067DC
		public static void FanshaweParseXmlChanged(XmlNode x, ref Report report)
		{
			DataTable dataTable = new DataTable("t");
			dataTable.Columns.Add("StudentNumber");
			dataTable.Columns.Add("firstname");
			dataTable.Columns.Add("lastname");
			dataTable.Columns.Add("middlename");
			XmlNodeList xmlNodeList = x.SelectNodes("//Person");
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string innerTextSafe = CustomReport.GetInnerTextSafe(xmlNode, "StudentNumber");
				string innerTextSafe2 = CustomReport.GetInnerTextSafe(xmlNode, "FirstName");
				string innerTextSafe3 = CustomReport.GetInnerTextSafe(xmlNode, "Surname");
				string innerTextSafe4 = CustomReport.GetInnerTextSafe(xmlNode, "MiddleName");
				dataTable.Rows.Add(new object[] { innerTextSafe, innerTextSafe2, innerTextSafe3, innerTextSafe4 });
			}
			dataTable.TableName = "studentdata";
			report.AddResult(dataTable.DefaultView);
			report.NameCurrentTable("students");
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00008710 File Offset: 0x00006910
		public static void FanshaweParseXml(XmlNode x, ref Report report, string student_no, DateTime excludeCoursesBeforeDate, string addressTypeCode_local, string addressTypeCode_permanent, string programStatusesToIgnore)
		{
			DataTable dataTable = new DataTable("t");
			dataTable.Columns.Add("StudentNumber");
			dataTable.Columns.Add("FirstName");
			dataTable.Columns.Add("MiddleName");
			dataTable.Columns.Add("Surname");
			dataTable.Columns.Add("Gender");
			dataTable.Columns.Add("Birthdate");
			dataTable.Columns.Add("SchoolEmail");
			dataTable.Columns.Add("AltEmail");
			dataTable.Columns.Add("LocalStreetAddress");
			dataTable.Columns.Add("LocalCity");
			dataTable.Columns.Add("LocalProvince");
			dataTable.Columns.Add("LocalPostalCode");
			dataTable.Columns.Add("LocalCountry");
			dataTable.Columns.Add("LocalPhone");
			dataTable.Columns.Add("PermStreetAddress");
			dataTable.Columns.Add("PermCity");
			dataTable.Columns.Add("PermProvince");
			dataTable.Columns.Add("PermPostalCode");
			dataTable.Columns.Add("PermCountry");
			dataTable.Columns.Add("PermPhone");
			dataTable.Columns.Add("TermCode");
			dataTable.Columns.Add("ProgramCode");
			dataTable.Columns.Add("ProgramTitle");
			dataTable.Columns.Add("ProgramStartDate");
			dataTable.Columns.Add("ProgramStatus");
			dataTable.Columns.Add("ProgramFullPartTime");
			dataTable.Columns.Add("ProgramStanding");
			dataTable.Columns.Add("Department");
			dataTable.Columns.Add("Division");
			dataTable.Columns.Add("Location");
			dataTable.Columns.Add("Gpa");
			dataTable.Columns.Add("TermGpa");
			XmlNode xmlNode = x.SelectSingleNode("//Person");
			bool flag = xmlNode != null;
			if (flag)
			{
				DataRow dataRow = dataTable.NewRow();
				string innerTextSafe = CustomReport.GetInnerTextSafe(xmlNode, "StudentNumber");
				dataRow["StudentNumber"] = innerTextSafe;
				dataRow["gpa"] = CustomReport.GetInnerTextSafe(xmlNode, "CumulativeGPA");
				CustomReport.SetInnerTextSafe(xmlNode, dataRow, new string[] { "FirstName", "MiddleName", "Surname", "Gender", "Birthdate" });
				XmlNode xmlNode2 = xmlNode.SelectSingleNode("//Addresses");
				bool flag2 = xmlNode2 != null;
				if (flag2)
				{
					XmlNodeList xmlNodeList = xmlNode2.SelectNodes("//Address");
					bool flag3 = xmlNodeList != null;
					if (flag3)
					{
						foreach (object obj in xmlNodeList)
						{
							XmlNode xmlNode3 = (XmlNode)obj;
							string text = CustomReport.GetInnerTextSafe(xmlNode3, "AddressType").ToLower().Trim();
							bool flag4 = text.CompareTo(addressTypeCode_local) == 0;
							if (flag4)
							{
								dataRow["LocalStreetAddress"] = CustomReport.GetInnerTextSafe(xmlNode3, "StreetAddress");
								dataRow["LocalCity"] = CustomReport.GetInnerTextSafe(xmlNode3, "City");
								dataRow["LocalProvince"] = CustomReport.GetInnerTextSafe(xmlNode3, "Province");
								dataRow["LocalCountry"] = CustomReport.GetInnerTextSafe(xmlNode3, "Country");
								dataRow["LocalPostalCode"] = CustomReport.GetInnerTextSafe(xmlNode3, "PostalCode");
								dataRow["LocalPhone"] = CustomReport.GetInnerTextSafe(xmlNode3, "Phone");
							}
							else
							{
								bool flag5 = text.CompareTo(addressTypeCode_permanent) == 0;
								if (flag5)
								{
									dataRow["PermStreetAddress"] = CustomReport.GetInnerTextSafe(xmlNode3, "StreetAddress");
									dataRow["PermCity"] = CustomReport.GetInnerTextSafe(xmlNode3, "City");
									dataRow["PermProvince"] = CustomReport.GetInnerTextSafe(xmlNode3, "Province");
									dataRow["PermCountry"] = CustomReport.GetInnerTextSafe(xmlNode3, "Country");
									dataRow["PermPostalCode"] = CustomReport.GetInnerTextSafe(xmlNode3, "PostalCode");
									dataRow["PermPhone"] = CustomReport.GetInnerTextSafe(xmlNode3, "Phone");
								}
							}
						}
					}
				}
				XmlNode xmlNode4 = xmlNode.SelectSingleNode("//EmailAddresses");
				bool flag6 = xmlNode4 != null;
				if (flag6)
				{
					XmlNodeList xmlNodeList2 = xmlNode4.SelectNodes("//EmailAddress");
					bool flag7 = xmlNodeList2 != null;
					if (flag7)
					{
						foreach (object obj2 in xmlNodeList2)
						{
							XmlNode xmlNode5 = (XmlNode)obj2;
							string innerText = xmlNode5.InnerText;
							int num = innerText.IndexOf('@');
							bool flag8 = innerText.LastIndexOf("fanshawe") > num;
							if (flag8)
							{
								dataRow["SchoolEmail"] = innerText;
							}
							else
							{
								dataRow["AltEmail"] = xmlNode5.InnerText;
							}
						}
					}
				}
				dataTable.Columns["StudentNumber"].ColumnName = "student_no";
				dataTable.Columns["Surname"].ColumnName = "LastName";
				dataTable.Rows.Add(dataRow);
				DataTable dataTable2 = new DataTable("t");
				dataTable2.Columns.Add("StudentNumber");
				dataTable2.Columns.Add("TermCode");
				dataTable2.Columns.Add("ProgramCode");
				dataTable2.Columns.Add("ProgramTitle");
				dataTable2.Columns.Add("ProgramStartDate");
				dataTable2.Columns.Add("ProgramStatus");
				dataTable2.Columns.Add("ProgramFullPartTime");
				dataTable2.Columns.Add("ProgramStanding");
				dataTable2.Columns.Add("Department");
				dataTable2.Columns.Add("Division");
				dataTable2.Columns.Add("Location");
				DataTable dataTable3 = new DataTable("t");
				dataTable3.Columns.Add("StudentNumber");
				dataTable3.Columns.Add("Term");
				dataTable3.Columns.Add("Subject");
				dataTable3.Columns.Add("Course");
				dataTable3.Columns.Add("Section");
				dataTable3.Columns.Add("StartDate");
				dataTable3.Columns.Add("EndDate");
				dataTable3.Columns.Add("Name");
				dataTable3.Columns.Add("Title");
				dataTable3.Columns.Add("CourseStatus");
				dataTable3.Columns.Add("instructorid");
				dataTable3.Columns.Add("instructorname");
				dataTable3.Columns.Add("instructoremail");
				dataTable3.Columns.Add("instructorphone");
				dataTable3.Columns.Add("grade");
				dataTable3.Columns.Add("sunstartminutes");
				dataTable3.Columns.Add("sunendminutes");
				dataTable3.Columns.Add("monstartminutes");
				dataTable3.Columns.Add("monendminutes");
				dataTable3.Columns.Add("tuestartminutes");
				dataTable3.Columns.Add("tueendminutes");
				dataTable3.Columns.Add("wedstartminutes");
				dataTable3.Columns.Add("wedendminutes");
				dataTable3.Columns.Add("thustartminutes");
				dataTable3.Columns.Add("thuendminutes");
				dataTable3.Columns.Add("fristartminutes");
				dataTable3.Columns.Add("friendminutes");
				dataTable3.Columns.Add("satstartminutes");
				dataTable3.Columns.Add("satendminutes");
				XmlNode xmlNode6 = x.SelectSingleNode("Academic");
				string text2 = "";
				bool flag9 = xmlNode6 != null;
				if (flag9)
				{
					XmlNodeList xmlNodeList3 = xmlNode6.SelectNodes("Term");
					bool flag10 = xmlNodeList3 != null;
					if (flag10)
					{
						foreach (object obj3 in xmlNodeList3)
						{
							XmlNode xmlNode7 = (XmlNode)obj3;
							DataRow dataRow2 = dataTable2.NewRow();
							dataRow2["StudentNumber"] = innerTextSafe;
							string innerText2 = xmlNode7["TermCode"].InnerText;
							dataRow2["TermCode"] = innerText2;
							XmlNode xmlNode8 = xmlNode7.SelectSingleNode("Program");
							bool flag11 = xmlNode8 != null;
							if (flag11)
							{
								string text3 = CustomReport.GetInnerTextSafe(xmlNode8, "ProgramStatus").ToLower().Trim();
								bool flag12 = programStatusesToIgnore.IndexOf(text3) < 0;
								if (flag12)
								{
									CustomReport.SetInnerTextSafe(xmlNode8, dataRow2, new string[] { "ProgramCode", "ProgramTitle", "ProgramStartDate", "ProgramStatus", "ProgramFullPartTime", "ProgramStanding", "Department", "Division", "Location" });
									string text4 = CustomReport.GetInnerTextSafe(xmlNode8, "TermGPA").Trim();
									bool flag13 = text4.Length > 0;
									if (flag13)
									{
										bool flag14 = text2.Length > 0;
										if (flag14)
										{
											text2 += ",";
										}
										text2 = string.Concat(new string[] { text2, innerText2, " (", text4, ")" });
									}
									dataTable2.Rows.Add(dataRow2);
								}
							}
							XmlNode xmlNode9 = xmlNode7.SelectSingleNode("Courses");
							bool flag15 = xmlNode9 != null;
							if (flag15)
							{
								XmlNodeList xmlNodeList4 = xmlNode9.SelectNodes("Course");
								bool flag16 = xmlNodeList4 != null;
								if (flag16)
								{
									foreach (object obj4 in xmlNodeList4)
									{
										XmlNode xmlNode10 = (XmlNode)obj4;
										DataRow dataRow3 = dataTable3.NewRow();
										dataRow3["StudentNumber"] = innerTextSafe;
										dataRow3["Term"] = innerText2;
										CustomReport.SetInnerTextSafe(xmlNode10, dataRow3, new string[] { "Name", "Title", "CourseStatus", "Section", "StartDate", "EndDate", "Grade" });
										XmlNode xmlNode11 = xmlNode10["Faculty"];
										bool flag17 = xmlNode11 != null && xmlNode11.ChildNodes.Count > 0;
										if (flag17)
										{
											string innerText3 = xmlNode11["FirstName"].InnerText;
											string innerText4 = xmlNode11["LastName"].InnerText;
											string text5 = innerText4 + ((innerText4.Trim().Length > 0) ? ", " : "") + innerText3;
											dataRow3["instructorid"] = CustomReport.GetInnerTextSafe(xmlNode11, "ID");
											dataRow3["instructorname"] = text5;
											dataRow3["instructoremail"] = CustomReport.GetInnerTextSafe(xmlNode11, "Email");
										}
										XmlNode nextSibling = xmlNode10.NextSibling;
										bool flag18 = nextSibling != null;
										if (flag18)
										{
											XmlNodeList xmlNodeList5 = nextSibling.SelectNodes("Days");
											foreach (object obj5 in xmlNodeList5)
											{
												XmlNode xmlNode12 = (XmlNode)obj5;
												string text6 = xmlNode12.InnerText.ToLower().Trim();
												string text7 = "";
												foreach (char c in text6)
												{
													bool flag19 = text7.Length >= 3;
													if (flag19)
													{
														break;
													}
													bool flag20 = char.IsLetter(c) || text7.Length > 0;
													if (flag20)
													{
														text7 += c.ToString();
													}
												}
												bool flag21 = text7.Length > 0;
												if (flag21)
												{
													string text9 = nextSibling.ChildNodes[1].InnerText.ToLower();
													string text10 = nextSibling.ChildNodes[2].InnerText.ToLower();
													int num2 = CustomReport.ParseTimeOfDay(text9);
													int num3 = CustomReport.ParseTimeOfDay(text10);
													bool flag22 = num2 != 0 && num3 > num2;
													if (flag22)
													{
														string text11 = text7 + "startminutes";
														string text12 = text7 + "endminutes";
														dataRow3[text11] = num2.ToString();
														dataRow3[text12] = num3.ToString();
													}
												}
											}
										}
										dataTable3.Rows.Add(dataRow3);
									}
								}
							}
						}
					}
				}
				DataRow dataRow4 = CustomReport.FindNewestTerm(dataTable2);
				bool flag23 = dataRow4 != null;
				if (flag23)
				{
					dataRow["TermCode"] = dataRow4["TermCode"];
					dataRow["ProgramCode"] = dataRow4["ProgramCode"];
					dataRow["ProgramTitle"] = dataRow4["ProgramTitle"];
					dataRow["ProgramStartDate"] = dataRow4["ProgramStartDate"];
					dataRow["ProgramStatus"] = dataRow4["ProgramStatus"];
					dataRow["ProgramFullPartTime"] = dataRow4["ProgramFullPartTime"];
					dataRow["ProgramStanding"] = dataRow4["ProgramStanding"];
					dataRow["Department"] = dataRow4["Department"];
					dataRow["Division"] = dataRow4["Division"];
					dataRow["Location"] = dataRow4["Location"];
					dataRow["TermGpa"] = text2;
				}
				ArrayList arrayList = new ArrayList();
				foreach (object obj6 in dataTable3.Rows)
				{
					DataRow dataRow5 = (DataRow)obj6;
					string text13 = dataRow5["CourseStatus"].ToString().Trim().ToLower();
					bool flag24 = text13.CompareTo("a") != 0 && text13.CompareTo("n") != 0;
					if (flag24)
					{
						arrayList.Add(dataRow5);
					}
					else
					{
						string text14 = dataRow5["StartDate"].ToString();
						DateTime dateTime = ReportFunction.ParseDateTime(text14);
						bool flag25 = dateTime < excludeCoursesBeforeDate;
						if (flag25)
						{
							arrayList.Add(dataRow5);
						}
						else
						{
							string text15 = dataRow5["Name"].ToString();
							int num4 = text15.IndexOf('-');
							bool flag26 = num4 > 0;
							if (flag26)
							{
								dataRow5["Subject"] = text15.Substring(0, num4);
								dataRow5["Course"] = text15.Substring(num4 + 1);
							}
							else
							{
								dataRow5["Subject"] = text15.Substring(0, 4);
								dataRow5["Course"] = text15.Substring(4);
							}
						}
					}
				}
				foreach (object obj7 in arrayList)
				{
					DataRow dataRow6 = (DataRow)obj7;
					dataTable3.Rows.Remove(dataRow6);
				}
				dataTable3.Columns["StudentNumber"].ColumnName = "student_no";
				dataTable.TableName = "studentdata";
				dataTable3.TableName = "courses";
				report.AddResult(dataTable3.DefaultView);
				report.NameCurrentTable("courses");
				report.AddResult(dataTable.DefaultView);
				report.NameCurrentTable("data");
			}
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000098C4 File Offset: 0x00007AC4
		private static int ParseTimeOfDay(string timeOfDay)
		{
			int num = timeOfDay.IndexOf(':');
			bool flag = num > 0 && num < timeOfDay.Length - 1;
			int num4;
			if (flag)
			{
				string text = timeOfDay.Substring(0, num);
				string text2 = timeOfDay.Substring(num + 1);
				int num2 = int.Parse(text);
				int num3 = int.Parse(text2);
				num4 = num2 * 60 + num3;
			}
			else
			{
				num4 = 0;
			}
			return num4;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00009928 File Offset: 0x00007B28
		private static string GetInnerTextSafe(XmlNode node, string name)
		{
			return (node[name] == null) ? "" : node[name].InnerText;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00009958 File Offset: 0x00007B58
		private static void SetInnerTextSafe(XmlNode node, DataRow dr, params string[] names)
		{
			foreach (string text in names)
			{
				dr[text] = CustomReport.GetInnerTextSafe(node, text);
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x0000998C File Offset: 0x00007B8C
		private static DataRow FindNewestTerm(DataTable tAcademic)
		{
			DateTime dateTime = DateTime.MinValue;
			DataRow dataRow = null;
			foreach (object obj in tAcademic.Rows)
			{
				DataRow dataRow2 = (DataRow)obj;
				bool flag = dataRow2["ProgramStartDate"] == DBNull.Value;
				DateTime dateTime2;
				if (flag)
				{
					dateTime2 = DateTime.MinValue;
				}
				else
				{
					bool flag2 = DateTime.TryParse(dataRow2["ProgramStartDate"].ToString().Trim(), out dateTime2);
					bool flag3 = !flag2;
					if (flag3)
					{
						dateTime2 = DateTime.MinValue;
					}
				}
				bool flag4 = dateTime2 < dateTime;
				if (flag4)
				{
					dateTime = dateTime2;
					dataRow = dataRow2;
				}
			}
			return dataRow;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00009A60 File Offset: 0x00007C60
		private static int ExtractNumber(string s)
		{
			string text = "";
			foreach (char c in s)
			{
				bool flag = char.IsDigit(c);
				if (flag)
				{
					text += c.ToString();
				}
			}
			bool flag2 = text.Length > 0;
			if (flag2)
			{
				try
				{
					return int.Parse(text);
				}
				catch
				{
					return 0;
				}
			}
			return 0;
		}
	}
}
