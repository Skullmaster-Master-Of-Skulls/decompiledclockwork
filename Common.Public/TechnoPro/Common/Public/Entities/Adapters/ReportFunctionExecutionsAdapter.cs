using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using TechnoPro.Common.Public.Adapters;
using TechnoPro.Common.Public.Entities.Reports.ReportFunctionExecutions;
using TechnoPro.Common.Public.Entities.Settings;

namespace TechnoPro.Common.Public.Entities.Adapters
{
	// Token: 0x020005CA RID: 1482
	public static class ReportFunctionExecutionsAdapter
	{
		// Token: 0x06002FA2 RID: 12194 RVA: 0x00037490 File Offset: 0x00035690
		private static XDocument XDocumentParse(string xml)
		{
			string text = (xml ?? "").Trim();
			bool flag = text.Length < 1;
			XDocument xdocument;
			if (flag)
			{
				xdocument = null;
			}
			else
			{
				try
				{
					return XDocument.Parse(text);
				}
				catch (Exception ex)
				{
				}
				xdocument = null;
			}
			return xdocument;
		}

		// Token: 0x06002FA3 RID: 12195 RVA: 0x000374E4 File Offset: 0x000356E4
		public static eCustomDataLoadType GetLoadType(this CustomDataParametersWithLoadParameters parameters)
		{
			bool flag = parameters == null;
			eCustomDataLoadType eCustomDataLoadType;
			if (flag)
			{
				eCustomDataLoadType = eCustomDataLoadType.Unknown;
			}
			else
			{
				bool flag2 = parameters.LoadType > eCustomDataLoadType.Unknown;
				if (flag2)
				{
					eCustomDataLoadType = parameters.LoadType;
				}
				else
				{
					bool flag3 = string.IsNullOrEmpty(parameters.SourceFileName);
					if (flag3)
					{
						eCustomDataLoadType = eCustomDataLoadType.Unknown;
					}
					else
					{
						string text = Path.GetExtension(parameters.SourceFileName).ToLower();
						string text2 = text;
						string text3 = text2;
						if (!(text3 == ".csv"))
						{
							if (!(text3 == ".xls") && !(text3 == ".xlsx"))
							{
								if (!(text3 == ".tab"))
								{
									if (!(text3 == ".txt"))
									{
										eCustomDataLoadType = eCustomDataLoadType.Unknown;
									}
									else
									{
										bool flag4 = !File.Exists(parameters.SourceFileName);
										if (flag4)
										{
											eCustomDataLoadType = eCustomDataLoadType.Unknown;
										}
										else
										{
											string text4 = ReportFunctionExecutionsAdapter.ReadFirstLine(parameters.SourceFileName);
											bool flag5 = text4.IndexOf(',') >= 0;
											if (flag5)
											{
												eCustomDataLoadType = eCustomDataLoadType.Csv;
											}
											else
											{
												bool flag6 = text4.IndexOf('\t') >= 0;
												if (flag6)
												{
													eCustomDataLoadType = eCustomDataLoadType.TabDelimited;
												}
												else
												{
													eCustomDataLoadType = eCustomDataLoadType.Unknown;
												}
											}
										}
									}
								}
								else
								{
									eCustomDataLoadType = eCustomDataLoadType.TabDelimited;
								}
							}
							else
							{
								eCustomDataLoadType = eCustomDataLoadType.Excel;
							}
						}
						else
						{
							eCustomDataLoadType = eCustomDataLoadType.Csv;
						}
					}
				}
			}
			return eCustomDataLoadType;
		}

		// Token: 0x06002FA4 RID: 12196 RVA: 0x00037600 File Offset: 0x00035800
		private static string ReadFirstLine(string fn)
		{
			StreamReader streamReader = null;
			try
			{
				StreamReader streamReader2;
				streamReader = (streamReader2 = new StreamReader(fn));
				try
				{
					return streamReader.ReadLine() ?? "";
				}
				finally
				{
					if (streamReader2 != null)
					{
						((IDisposable)streamReader2).Dispose();
					}
				}
			}
			catch
			{
			}
			finally
			{
				try
				{
					bool flag = streamReader != null;
					if (flag)
					{
						streamReader.Close();
					}
				}
				catch
				{
				}
			}
			return "";
		}

		// Token: 0x06002FA5 RID: 12197 RVA: 0x00037698 File Offset: 0x00035898
		public static IList<int> GetIntListFromString(string s, bool returnNullForEmptyOrNullString)
		{
			bool flag = string.IsNullOrEmpty(s);
			IList<int> list;
			if (flag)
			{
				list = (returnNullForEmptyOrNullString ? null : new List<int>());
			}
			else
			{
				list = (from h in s.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select<string, int>(delegate(string g)
					{
						int num;
						int.TryParse(g, out num);
						return num;
					})
					where h > 0
					select h).ToList<int>();
			}
			return list;
		}

		// Token: 0x06002FA6 RID: 12198 RVA: 0x00037724 File Offset: 0x00035924
		public static bool GetBoolFromString(this string s)
		{
			bool flag = string.IsNullOrEmpty(s);
			bool flag2;
			return !flag && (s == "1" || (bool.TryParse(s, out flag2) && flag2));
		}

		// Token: 0x06002FA7 RID: 12199 RVA: 0x00037760 File Offset: 0x00035960
		public static T GetEnumFromStringWithEnumIntValue<T>(this string s, T defaultValue = default(T))
		{
			bool flag = string.IsNullOrEmpty(s);
			T t;
			if (flag)
			{
				t = defaultValue;
			}
			else
			{
				int intFromString = s.GetIntFromString(0);
				bool flag2 = !Enum.IsDefined(typeof(T), intFromString);
				if (flag2)
				{
					t = defaultValue;
				}
				else
				{
					t = (T)((object)intFromString);
				}
			}
			return t;
		}

		// Token: 0x06002FA8 RID: 12200 RVA: 0x000377B4 File Offset: 0x000359B4
		public static T? GetNullableEnumFromStringWithEnumIntValue<T>(this string s) where T : struct
		{
			bool flag = string.IsNullOrEmpty(s);
			T? t;
			if (flag)
			{
				t = null;
			}
			else
			{
				int intFromString = s.GetIntFromString(0);
				bool flag2 = !Enum.IsDefined(typeof(T), intFromString);
				if (flag2)
				{
					t = null;
				}
				else
				{
					t = new T?((T)((object)intFromString));
				}
			}
			return t;
		}

		// Token: 0x06002FA9 RID: 12201 RVA: 0x00037820 File Offset: 0x00035A20
		public static int GetIntFromString(this string s, int defaultValue = 0)
		{
			bool flag = string.IsNullOrEmpty(s);
			int num;
			if (flag)
			{
				num = defaultValue;
			}
			else
			{
				int num2;
				bool flag2 = !int.TryParse(s, out num2);
				if (flag2)
				{
					num2 = defaultValue;
				}
				num = num2;
			}
			return num;
		}

		// Token: 0x06002FAA RID: 12202 RVA: 0x00037854 File Offset: 0x00035A54
		public static DateTime? GetDateTimeFromString(this string s)
		{
			bool flag = string.IsNullOrEmpty(s);
			DateTime? dateTime;
			if (flag)
			{
				dateTime = null;
			}
			else
			{
				DateTime dateTime2;
				dateTime = ((!DateTime.TryParse(s, out dateTime2)) ? null : new DateTime?(dateTime2));
			}
			return dateTime;
		}

		// Token: 0x06002FAB RID: 12203 RVA: 0x00037898 File Offset: 0x00035A98
		public static CustomDataParametersWithLoadParameters CustomDataParametersWithLoadParametersFromXml(this string xml)
		{
			bool flag = string.IsNullOrEmpty(xml);
			CustomDataParametersWithLoadParameters customDataParametersWithLoadParameters;
			if (flag)
			{
				customDataParametersWithLoadParameters = new CustomDataParametersWithLoadParameters();
			}
			else
			{
				XDocument xdocument = ReportFunctionExecutionsAdapter.XDocumentParse(xml);
				bool flag2 = xdocument == null;
				if (flag2)
				{
					customDataParametersWithLoadParameters = new CustomDataParametersWithLoadParameters();
				}
				else
				{
					try
					{
						List<XAttribute> list = xdocument.Descendants("customdataparameterswithload").Attributes().ToList<XAttribute>();
						XAttribute xattribute = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "fn");
						XAttribute xattribute2 = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "snumcol");
						XAttribute xattribute3 = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "tablename");
						XAttribute xattribute4 = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "loadtype");
						XAttribute xattribute5 = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "customdelimiter");
						XAttribute xattribute6 = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "noheaders");
						int num;
						bool flag3 = xattribute4 == null || string.IsNullOrEmpty(xattribute4.Value) || !int.TryParse(xattribute4.Value, out num);
						if (flag3)
						{
							num = 0;
						}
						return new CustomDataParametersWithLoadParameters
						{
							SourceFileName = ((xattribute == null) ? "" : (xattribute.Value ?? "")),
							LoadType = (eCustomDataLoadType)(Enum.IsDefined(typeof(eCustomDataLoadType), num) ? num : 0),
							CustomDelimiter = ((xattribute5 == null) ? "" : (xattribute5.Value ?? "")),
							ExternalStudentNumberColumnName = ((xattribute2 == null) ? "" : (xattribute2.Value ?? "")),
							CustomTableNameWithoutCustomPrefix = ((xattribute3 == null) ? "" : (xattribute3.Value ?? "")),
							FirstRowDoesntHaveHeaders = (xattribute6 != null && (xattribute6.Value ?? "").Trim() == "1")
						};
					}
					catch
					{
					}
					customDataParametersWithLoadParameters = new CustomDataParametersWithLoadParameters();
				}
			}
			return customDataParametersWithLoadParameters;
		}

		// Token: 0x06002FAC RID: 12204 RVA: 0x00037B28 File Offset: 0x00035D28
		public static string CustomDataParametersWithLoadParametersToXml(this CustomDataParametersWithLoadParameters parameters)
		{
			bool flag = parameters == null;
			string text;
			if (flag)
			{
				text = "";
			}
			else
			{
				text = new XElement("customdataparameterswithload", new object[]
				{
					new XAttribute("fn", parameters.SourceFileName ?? ""),
					new XAttribute("loadtype", ((int)parameters.LoadType).ToString()),
					new XAttribute("customdelimiter", parameters.CustomDelimiter ?? ""),
					new XAttribute("snumcol", parameters.ExternalStudentNumberColumnName ?? ""),
					new XAttribute("tablename", parameters.CustomTableNameWithoutCustomPrefix ?? ""),
					new XAttribute("noheaders", parameters.FirstRowDoesntHaveHeaders ? "1" : "0")
				}).ToString();
			}
			return text;
		}

		// Token: 0x06002FAD RID: 12205 RVA: 0x00037C34 File Offset: 0x00035E34
		public static CustomDataParameters CustomDataParametersFromXml(this string xml)
		{
			XDocument xdocument = ReportFunctionExecutionsAdapter.XDocumentParse(xml);
			bool flag = xdocument == null;
			CustomDataParameters customDataParameters;
			if (flag)
			{
				customDataParameters = new CustomDataParameters();
			}
			else
			{
				try
				{
					List<XAttribute> list = xdocument.Descendants("customdataparameters").Attributes().ToList<XAttribute>();
					XAttribute xattribute = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "snumcol");
					XAttribute xattribute2 = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "tablename");
					return new CustomDataParameters
					{
						ExternalStudentNumberColumnName = ((xattribute == null) ? "" : (xattribute.Value ?? "")),
						CustomTableNameWithoutCustomPrefix = ((xattribute2 == null) ? "" : (xattribute2.Value ?? ""))
					};
				}
				catch
				{
				}
				customDataParameters = new CustomDataParameters();
			}
			return customDataParameters;
		}

		// Token: 0x06002FAE RID: 12206 RVA: 0x00037D34 File Offset: 0x00035F34
		public static string CustomDataParametersToXml(this CustomDataParameters parameters)
		{
			bool flag = parameters == null;
			string text;
			if (flag)
			{
				text = "";
			}
			else
			{
				text = new XElement("customdataparameters", new object[]
				{
					new XAttribute("snumcol", parameters.ExternalStudentNumberColumnName ?? ""),
					new XAttribute("tablename", parameters.CustomTableNameWithoutCustomPrefix ?? "")
				}).ToString();
			}
			return text;
		}

		// Token: 0x06002FAF RID: 12207 RVA: 0x00037DB4 File Offset: 0x00035FB4
		public static OracleQueryParameters OracleQueryParametersFromXml(this string xml)
		{
			XDocument xdocument = ReportFunctionExecutionsAdapter.XDocumentParse(xml);
			bool flag = xdocument == null;
			OracleQueryParameters oracleQueryParameters;
			if (flag)
			{
				oracleQueryParameters = new OracleQueryParameters();
			}
			else
			{
				try
				{
					IEnumerable<XElement> enumerable = xdocument.Descendants("oracleparameters");
					return (from op in enumerable
						let attrConnectionstring = op.Attribute("cs")
						let opQuery = op.Element("query")
						let opQuerySql = (opQuery == null) ? null : opQuery.Attribute("sql")
						let opQueryType = (opQuery == null) ? null : opQuery.Attribute("querytype")
						let opQueryParameters = (opQuery == null) ? null : opQuery.Elements("parameters")
						select new
						{
							<>h__TransparentIdentifier4 = <>h__TransparentIdentifier4,
							opQueryParameters2 = ((opQueryParameters == null) ? null : opQueryParameters.Elements<XElement>("parameter"))
						}).Select(delegate(<>h__TransparentIdentifier5)
					{
						OracleQueryParameters oracleQueryParameters2 = new OracleQueryParameters();
						oracleQueryParameters2.ConnectionString = ((<>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.<>h__TransparentIdentifier2.<>h__TransparentIdentifier1.<>h__TransparentIdentifier0.attrConnectionstring == null) ? "" : (<>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.<>h__TransparentIdentifier2.<>h__TransparentIdentifier1.<>h__TransparentIdentifier0.attrConnectionstring.Value ?? ""));
						OracleQueryRequest oracleQueryRequest2;
						if (<>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.<>h__TransparentIdentifier2.<>h__TransparentIdentifier1.opQuery != null)
						{
							OracleQueryRequest oracleQueryRequest = new OracleQueryRequest();
							oracleQueryRequest.Sql = ((<>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.<>h__TransparentIdentifier2.opQuerySql == null) ? "" : (<>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.<>h__TransparentIdentifier2.opQuerySql.Value ?? ""));
							oracleQueryRequest.QueryType = ((<>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.opQueryType == null) ? eOracleQueryType.Query : (<>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.opQueryType.Value ?? "").GetEnumFromStringWithEnumIntValue(eOracleQueryType.Query));
							oracleQueryRequest2 = oracleQueryRequest;
							List<OracleParameter> list;
							if (<>h__TransparentIdentifier5.<>h__TransparentIdentifier4.opQueryParameters != null)
							{
								list = (from p in opQueryParameters2
									let pName = p.Attribute("name")
									let pOracleType = p.Attribute("oracletype")
									let pIsOut = p.Attribute("isout")
									select new OracleParameter
									{
										Name = ((pName == null) ? "" : (pName.Value ?? "")),
										OracleDbType = ((pOracleType == null) ? "" : (pOracleType.Value ?? "")),
										IsOutParameter = (pIsOut != null && pIsOut.Value != null && pIsOut.Value == "1")
									}).ToList<OracleParameter>();
							}
							else
							{
								list = new List<OracleParameter>();
							}
							oracleQueryRequest.Parameters = list;
						}
						else
						{
							oracleQueryRequest2 = new OracleQueryRequest();
						}
						oracleQueryParameters2.Query = oracleQueryRequest2;
						return oracleQueryParameters2;
					}).FirstOrDefault<OracleQueryParameters>() ?? new OracleQueryParameters();
				}
				catch
				{
				}
				oracleQueryParameters = new OracleQueryParameters();
			}
			return oracleQueryParameters;
		}

		// Token: 0x06002FB0 RID: 12208 RVA: 0x00037F28 File Offset: 0x00036128
		public static string OracleQueryParametersToXml(this OracleQueryParameters parameters)
		{
			bool flag = parameters == null;
			string text;
			if (flag)
			{
				text = "";
			}
			else
			{
				XName xname = "oracleparameters";
				object[] array = new object[2];
				array[0] = new XAttribute("cs", parameters.ConnectionString ?? "");
				int num = 1;
				XName xname2 = "query";
				object[] array2 = new object[3];
				array2[0] = new XAttribute("sql", (parameters.Query == null) ? "" : (parameters.Query.Sql ?? ""));
				array2[1] = new XAttribute("querytype", (parameters.Query == null) ? "" : ((int)parameters.Query.QueryType).ToString());
				int num2 = 2;
				XName xname3 = "parameters";
				object obj;
				if (parameters.Query != null && parameters.Query.Parameters != null)
				{
					obj = from OracleParameter p in parameters.Query.Parameters
						select new XElement("parameter", new object[]
						{
							new XAttribute("name", p.Name ?? ""),
							new XAttribute("oracletype", p.OracleDbType ?? ""),
							new XAttribute("isout", p.IsOutParameter ? "1" : "0")
						});
				}
				else
				{
					obj = null;
				}
				array2[num2] = new XElement(xname3, obj);
				array[num] = new XElement(xname2, array2);
				text = new XElement(xname, array).ToString();
			}
			return text;
		}

		// Token: 0x06002FB1 RID: 12209 RVA: 0x00038068 File Offset: 0x00036268
		public static SqlQueryExtendedParameters SqlQueryExtendedParametersFromXml(this string xml)
		{
			XDocument xdocument = ReportFunctionExecutionsAdapter.XDocumentParse(xml);
			bool flag = xdocument == null;
			SqlQueryExtendedParameters sqlQueryExtendedParameters;
			if (flag)
			{
				sqlQueryExtendedParameters = null;
			}
			else
			{
				try
				{
					List<XAttribute> list = xdocument.Descendants("sqlqueryextendedparameters").Attributes().ToList<XAttribute>();
					XAttribute xattribute = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "overridetimeout");
					XAttribute xattribute2 = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "sql");
					string text = ((xattribute == null) ? "" : (xattribute.Value ?? ""));
					int num;
					int.TryParse(text, out num);
					return new SqlQueryExtendedParameters
					{
						OverrideTimeout = num,
						Sql = ((xattribute2 == null) ? "" : (xattribute2.Value ?? ""))
					};
				}
				catch
				{
				}
				sqlQueryExtendedParameters = null;
			}
			return sqlQueryExtendedParameters;
		}

		// Token: 0x06002FB2 RID: 12210 RVA: 0x0003816C File Offset: 0x0003636C
		public static string SqlQueryExtendedParametersToXml(this SqlQueryExtendedParameters parameters)
		{
			bool flag = parameters == null;
			string text;
			if (flag)
			{
				text = "";
			}
			else
			{
				text = new XElement("sqlqueryextendedparameters", new object[]
				{
					new XAttribute("overridetimeout", parameters.OverrideTimeout.ToString()),
					new XAttribute("sql", parameters.Sql ?? "")
				}).ToString();
			}
			return text;
		}

		// Token: 0x06002FB3 RID: 12211 RVA: 0x000381EC File Offset: 0x000363EC
		public static string ConvertReportFunctionLoadAppointmentsParametersToXml(this ReportFunctionLoadAppointmentsParameters parameters)
		{
			bool flag = parameters == null;
			if (flag)
			{
				parameters = new ReportFunctionLoadAppointmentsParameters();
			}
			XName xname = "loadappointmentsparameters";
			XName xname2 = "loadappointments";
			object[] array = new object[7];
			array[0] = new XAttribute("startdate", (parameters.StartDate != null) ? parameters.StartDate.Value.ToString("yyyy-MM-dd") : "");
			array[1] = new XAttribute("enddate", (parameters.EndDate != null) ? parameters.EndDate.Value.ToString("yyyy-MM-dd") : "");
			array[2] = new XAttribute("includecancelled", parameters.IncludeCancelled.ToString());
			int num = 3;
			XName xname3 = "pids";
			object obj;
			if (parameters.PersonIds != null)
			{
				obj = string.Join(",", parameters.PersonIds.Select<int, string>((int g) => g.ToString()).ToArray<string>());
			}
			else
			{
				obj = "";
			}
			array[num] = new XAttribute(xname3, obj);
			int num2 = 4;
			XName xname4 = "apptypeids";
			object obj2;
			if (parameters.AppTypeIds != null)
			{
				obj2 = string.Join(",", parameters.AppTypeIds.Select<int, string>((int g) => g.ToString()).ToArray<string>());
			}
			else
			{
				obj2 = "";
			}
			array[num2] = new XAttribute(xname4, obj2);
			array[5] = new XAttribute("loadappointmentsmethod", ((int)parameters.LoadAppointmentsdMethod).ToString());
			int num3 = 6;
			XName xname5 = "gids";
			object obj3;
			if (parameters.GroupIds != null)
			{
				obj3 = string.Join(",", parameters.GroupIds.Select<int, string>((int g) => g.ToString()).ToArray<string>());
			}
			else
			{
				obj3 = "";
			}
			array[num3] = new XAttribute(xname5, obj3);
			XElement xelement = new XElement(xname, new XElement(xname2, array));
			return xelement.ToString();
		}

		// Token: 0x06002FB4 RID: 12212 RVA: 0x00038414 File Offset: 0x00036614
		public static ReportFunctionLoadAppointmentsParameters GetReportFunctionLoadAppointmentsParametersFromXml(this string xml)
		{
			XDocument xdocument = ReportFunctionExecutionsAdapter.XDocumentParse(xml);
			bool flag = xdocument == null;
			ReportFunctionLoadAppointmentsParameters reportFunctionLoadAppointmentsParameters;
			if (flag)
			{
				reportFunctionLoadAppointmentsParameters = new ReportFunctionLoadAppointmentsParameters();
			}
			else
			{
				try
				{
					List<XAttribute> list = xdocument.Descendants("loadappointments").Attributes().ToList<XAttribute>();
					XAttribute xattribute = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "startdate");
					XAttribute xattribute2 = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "enddate");
					XAttribute xattribute3 = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "includecancelled");
					XAttribute xattribute4 = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "pids");
					XAttribute xattribute5 = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "gids");
					XAttribute xattribute6 = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "apptypeids");
					XAttribute xattribute7 = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "loadappointmentsmethod");
					string text = ((xattribute7 == null) ? "" : (xattribute7.Value ?? ""));
					int num;
					int.TryParse(text, out num);
					reportFunctionLoadAppointmentsParameters = new ReportFunctionLoadAppointmentsParameters
					{
						LoadAppointmentsdMethod = (eLoadAppointmentsType)(Enum.IsDefined(typeof(eLoadAppointmentsType), num) ? num : 0),
						StartDate = ((xattribute == null) ? "" : xattribute.Value).GetDateTimeFromString(),
						EndDate = ((xattribute2 == null) ? "" : xattribute2.Value).GetDateTimeFromString(),
						IncludeCancelled = ((xattribute3 == null) ? "" : xattribute3.Value).GetBoolFromString(),
						PersonIds = ReportFunctionExecutionsAdapter.GetIntListFromString((xattribute4 == null) ? "" : xattribute4.Value, true),
						GroupIds = ReportFunctionExecutionsAdapter.GetIntListFromString((xattribute5 == null) ? "" : xattribute5.Value, true),
						AppTypeIds = ReportFunctionExecutionsAdapter.GetIntListFromString((xattribute6 == null) ? "" : xattribute6.Value, true)
					};
				}
				catch (Exception ex)
				{
					reportFunctionLoadAppointmentsParameters = new ReportFunctionLoadAppointmentsParameters();
				}
			}
			return reportFunctionLoadAppointmentsParameters;
		}

		// Token: 0x06002FB5 RID: 12213 RVA: 0x000386A8 File Offset: 0x000368A8
		public static string ConvertImportExcelParametersToXml(this ImportExcelParameters excelParameters)
		{
			bool flag = excelParameters == null;
			if (flag)
			{
				excelParameters = new ImportExcelParameters();
			}
			XElement xelement = new XElement("importexcelparameters", new XElement("importexcel", new object[]
			{
				new XAttribute("filename", excelParameters.ExcelFilenameWithPath ?? ""),
				new XAttribute("worksheet", excelParameters.WorksheetName ?? ""),
				new XAttribute("worksheetindex", excelParameters.WorksheetIndex.ToString())
			}));
			return xelement.ToString();
		}

		// Token: 0x06002FB6 RID: 12214 RVA: 0x00038758 File Offset: 0x00036958
		public static ImportExcelParameters ConvertXmlToImportExcelParameters(this string xml)
		{
			XDocument xdocument = ReportFunctionExecutionsAdapter.XDocumentParse(xml);
			bool flag = xdocument == null;
			ImportExcelParameters importExcelParameters;
			if (flag)
			{
				importExcelParameters = new ImportExcelParameters();
			}
			else
			{
				try
				{
					List<XAttribute> list = xdocument.Descendants("importexcel").Attributes().ToList<XAttribute>();
					XAttribute xattribute = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "filename");
					XAttribute xattribute2 = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "worksheet");
					XAttribute xattribute3 = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "worksheetindex");
					string text = ((xattribute3 == null) ? "" : (xattribute3.Value ?? ""));
					int num;
					bool flag2 = string.IsNullOrEmpty(text) || !int.TryParse(text, out num);
					if (flag2)
					{
						num = 0;
					}
					return new ImportExcelParameters
					{
						ExcelFilenameWithPath = ((xattribute == null) ? "" : (xattribute.Value ?? "")),
						WorksheetName = ((xattribute == null) ? "" : (xattribute2.Value ?? "")),
						WorksheetIndex = num
					};
				}
				catch (Exception ex)
				{
				}
				importExcelParameters = new ImportExcelParameters();
			}
			return importExcelParameters;
		}

		// Token: 0x06002FB7 RID: 12215 RVA: 0x000388D0 File Offset: 0x00036AD0
		public static DataSyncFixTimetableParameters ConvertXmlToDataSyncFixTimetableParameters(this string xml)
		{
			XDocument xdocument = ReportFunctionExecutionsAdapter.XDocumentParse(xml);
			bool flag = xdocument == null;
			DataSyncFixTimetableParameters dataSyncFixTimetableParameters;
			if (flag)
			{
				dataSyncFixTimetableParameters = new DataSyncFixTimetableParameters();
			}
			else
			{
				try
				{
					List<XAttribute> list = xdocument.Descendants("fixtimetable").Attributes().ToList<XAttribute>();
					XAttribute xattribute = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "dowtype");
					XAttribute xattribute2 = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "dowinseparatecolumns");
					XAttribute xattribute3 = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "timetype");
					XAttribute xattribute4 = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "dowcolname");
					XAttribute xattribute5 = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "starttimecolname");
					XAttribute xattribute6 = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "endtimecolname");
					dataSyncFixTimetableParameters = new DataSyncFixTimetableParameters
					{
						DayOfWeekType = ((xattribute == null) ? "" : (xattribute.Value ?? "")).ParseEnumFromIntString<eDataSyncFixTimetableDayOfWeekType>(),
						IsDayOfWeekInSeparateColumns = ("1yestrue".IndexOf(((xattribute2 == null) ? "" : (xattribute2.Value ?? "")).Trim().ToLower()) >= 0),
						TimeType = ((xattribute3 == null) ? "" : (xattribute3.Value ?? "")).ParseEnumFromIntString<eDataSyncFixTimetableTimeType>(),
						DayOfWeekColName = ((xattribute4 == null) ? "" : (xattribute4.Value ?? "")),
						StartTimeColName = ((xattribute5 == null) ? "" : (xattribute5.Value ?? "")),
						EndTimeColName = ((xattribute6 == null) ? "" : (xattribute6.Value ?? ""))
					};
				}
				catch (Exception ex)
				{
					dataSyncFixTimetableParameters = new DataSyncFixTimetableParameters();
				}
			}
			return dataSyncFixTimetableParameters;
		}

		// Token: 0x06002FB8 RID: 12216 RVA: 0x00038B20 File Offset: 0x00036D20
		public static string ConvertDataSyncFixTimetableParametersToXml(this DataSyncFixTimetableParameters parameters)
		{
			bool flag = parameters == null;
			if (flag)
			{
				parameters = new DataSyncFixTimetableParameters();
			}
			XElement xelement = new XElement("fixtimetableparameters", new XElement("fixtimetable", new object[]
			{
				new XAttribute("dowtype", ((int)parameters.DayOfWeekType).ToString()),
				new XAttribute("timetype", ((int)parameters.TimeType).ToString()),
				new XAttribute("dowinseparatecolumns", parameters.IsDayOfWeekInSeparateColumns ? "1" : "0"),
				new XAttribute("dowcolname", parameters.DayOfWeekColName ?? ""),
				new XAttribute("starttimecolname", parameters.StartTimeColName ?? ""),
				new XAttribute("endtimecolname", parameters.EndTimeColName ?? "")
			}));
			return xelement.ToString();
		}

		// Token: 0x06002FB9 RID: 12217 RVA: 0x00038C38 File Offset: 0x00036E38
		public static DataSyncMoveDataIntoClockWorkParameters ConvertXmlToDataSyncMoveDataIntoClockWorkParameters(this string xml)
		{
			XDocument xdocument = ReportFunctionExecutionsAdapter.XDocumentParse(xml);
			bool flag = xdocument == null;
			DataSyncMoveDataIntoClockWorkParameters dataSyncMoveDataIntoClockWorkParameters;
			if (flag)
			{
				dataSyncMoveDataIntoClockWorkParameters = new DataSyncMoveDataIntoClockWorkParameters();
			}
			else
			{
				try
				{
					List<XAttribute> list = xdocument.Descendants("movedata").Attributes().ToList<XAttribute>();
					XAttribute xattribute = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "sourcefiletype");
					XAttribute xattribute2 = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "args");
					IEnumerable<XElement> enumerable = xdocument.Descendants("movedataitem");
					List<DataSyncMoveDataIntoClockWorkItem> list2 = (from moveDataItem in enumerable
						let mfn = moveDataItem.Attribute("sourcefilename")
						let mt = moveDataItem.Attribute("customtable")
						let msnum = moveDataItem.Attribute("externalsnumcolname")
						let msourcetype = moveDataItem.Attribute("sourcefiletype")
						let margs = moveDataItem.Attribute("args")
						select new
						{
							<>h__TransparentIdentifier4 = <>h__TransparentIdentifier4,
							mhasoverride = (msourcetype != null && !string.IsNullOrEmpty(msourcetype.Value))
						}).Select(delegate(<>h__TransparentIdentifier5)
					{
						DataSyncMoveDataIntoClockWorkItem dataSyncMoveDataIntoClockWorkItem = new DataSyncMoveDataIntoClockWorkItem();
						dataSyncMoveDataIntoClockWorkItem.FullPathAndFilename = ((<>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.<>h__TransparentIdentifier2.<>h__TransparentIdentifier1.<>h__TransparentIdentifier0.mfn == null) ? "" : (<>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.<>h__TransparentIdentifier2.<>h__TransparentIdentifier1.<>h__TransparentIdentifier0.mfn.Value ?? ""));
						dataSyncMoveDataIntoClockWorkItem.CustomTableNameWithoutCustomPrefix = ((<>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.<>h__TransparentIdentifier2.<>h__TransparentIdentifier1.mt == null) ? "" : (<>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.<>h__TransparentIdentifier2.<>h__TransparentIdentifier1.mt.Value ?? ""));
						dataSyncMoveDataIntoClockWorkItem.StudentNumberExternalColumnName = ((<>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.<>h__TransparentIdentifier2.msnum == null) ? "" : (<>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.<>h__TransparentIdentifier2.msnum.Value ?? ""));
						DataSyncMoveDataIntoClockWorkItem dataSyncMoveDataIntoClockWorkItem2 = dataSyncMoveDataIntoClockWorkItem;
						DataSyncMoveDataIntoClockWorkSourceFileInfo dataSyncMoveDataIntoClockWorkSourceFileInfo2;
						if (!<>h__TransparentIdentifier5.mhasoverride)
						{
							dataSyncMoveDataIntoClockWorkSourceFileInfo2 = null;
						}
						else
						{
							DataSyncMoveDataIntoClockWorkSourceFileInfo dataSyncMoveDataIntoClockWorkSourceFileInfo3 = new DataSyncMoveDataIntoClockWorkSourceFileInfo();
							dataSyncMoveDataIntoClockWorkSourceFileInfo3.SourceFileType = ReportFunctionExecutionsAdapter.ConvertStringToMoveDataIntoClockWorkSourceFileType(<>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.msourcetype.Value);
							dataSyncMoveDataIntoClockWorkSourceFileInfo3.Args = (from g in ((<>h__TransparentIdentifier5.<>h__TransparentIdentifier4.margs == null) ? "" : (<>h__TransparentIdentifier5.<>h__TransparentIdentifier4.margs.Value ?? "")).Split(new char[] { ',' })
								select g.Trim() into h
								where h.Length > 0
								select h).ToArray<string>();
							dataSyncMoveDataIntoClockWorkSourceFileInfo2 = dataSyncMoveDataIntoClockWorkSourceFileInfo3;
						}
						dataSyncMoveDataIntoClockWorkItem2.OverrideSourceFileInfo = dataSyncMoveDataIntoClockWorkSourceFileInfo2;
						return dataSyncMoveDataIntoClockWorkItem;
					}).ToList<DataSyncMoveDataIntoClockWorkItem>();
					DataSyncMoveDataIntoClockWorkParameters dataSyncMoveDataIntoClockWorkParameters2 = new DataSyncMoveDataIntoClockWorkParameters();
					dataSyncMoveDataIntoClockWorkParameters2.Items = list2;
					DataSyncMoveDataIntoClockWorkParameters dataSyncMoveDataIntoClockWorkParameters3 = dataSyncMoveDataIntoClockWorkParameters2;
					DataSyncMoveDataIntoClockWorkSourceFileInfo dataSyncMoveDataIntoClockWorkSourceFileInfo = new DataSyncMoveDataIntoClockWorkSourceFileInfo();
					dataSyncMoveDataIntoClockWorkSourceFileInfo.SourceFileType = ReportFunctionExecutionsAdapter.ConvertStringToMoveDataIntoClockWorkSourceFileType((xattribute == null) ? "" : (xattribute.Value ?? ""));
					dataSyncMoveDataIntoClockWorkSourceFileInfo.Args = (from g in ((xattribute2 == null) ? "" : (xattribute2.Value ?? "")).Split(new char[] { ',' })
						select g.Trim() into h
						where h.Length > 0
						select h).ToArray<string>();
					dataSyncMoveDataIntoClockWorkParameters3.SourceFileInfo = dataSyncMoveDataIntoClockWorkSourceFileInfo;
					dataSyncMoveDataIntoClockWorkParameters = dataSyncMoveDataIntoClockWorkParameters2;
				}
				catch (Exception ex)
				{
					dataSyncMoveDataIntoClockWorkParameters = new DataSyncMoveDataIntoClockWorkParameters();
				}
			}
			return dataSyncMoveDataIntoClockWorkParameters;
		}

		// Token: 0x06002FBA RID: 12218 RVA: 0x00038EDC File Offset: 0x000370DC
		private static eDataSyncMoveDataIntoClockWorkSourceFileType ConvertStringToMoveDataIntoClockWorkSourceFileType(string s)
		{
			int num;
			bool flag = string.IsNullOrEmpty(s) || !int.TryParse(s, out num) || num < 1 || !Enum.IsDefined(typeof(eDataSyncMoveDataIntoClockWorkSourceFileType), num);
			eDataSyncMoveDataIntoClockWorkSourceFileType eDataSyncMoveDataIntoClockWorkSourceFileType;
			if (flag)
			{
				eDataSyncMoveDataIntoClockWorkSourceFileType = eDataSyncMoveDataIntoClockWorkSourceFileType.Unknown;
			}
			else
			{
				eDataSyncMoveDataIntoClockWorkSourceFileType = (eDataSyncMoveDataIntoClockWorkSourceFileType)num;
			}
			return eDataSyncMoveDataIntoClockWorkSourceFileType;
		}

		// Token: 0x06002FBB RID: 12219 RVA: 0x00038F28 File Offset: 0x00037128
		public static string ConvertDataSyncMoveDataIntoClockWorkParametersToXml(this DataSyncMoveDataIntoClockWorkParameters parameters)
		{
			bool flag = parameters == null;
			if (flag)
			{
				parameters = new DataSyncMoveDataIntoClockWorkParameters();
			}
			bool flag2 = parameters.Items == null;
			if (flag2)
			{
				parameters.Items = new List<DataSyncMoveDataIntoClockWorkItem>();
			}
			XName xname = "movedataparameters";
			XName xname2 = "movedata";
			object[] array = new object[3];
			array[0] = new XAttribute("sourcefiletype", (parameters.SourceFileInfo == null) ? "" : ((int)parameters.SourceFileInfo.SourceFileType).ToString());
			array[1] = new XAttribute("externalsnumcolname", (parameters.SourceFileInfo == null || parameters.SourceFileInfo.Args == null) ? "" : string.Join(",", parameters.SourceFileInfo.Args));
			array[2] = parameters.Items.Select<DataSyncMoveDataIntoClockWorkItem, XElement>((DataSyncMoveDataIntoClockWorkItem item) => new XElement("movedataitem", new object[]
			{
				new XAttribute("sourcefilename", item.FullPathAndFilename ?? ""),
				new XAttribute("customtable", item.CustomTableNameWithoutCustomPrefix ?? ""),
				new XAttribute("externalsnumcolname", item.StudentNumberExternalColumnName ?? ""),
				new XAttribute("sourcefiletype", (item.OverrideSourceFileInfo == null) ? "" : ((int)item.OverrideSourceFileInfo.SourceFileType).ToString()),
				new XAttribute("args", (item.OverrideSourceFileInfo == null || item.OverrideSourceFileInfo.Args == null) ? "" : string.Join(",", item.OverrideSourceFileInfo.Args))
			})).ToArray<XElement>();
			XElement xelement = new XElement(xname, new XElement(xname2, array));
			return xelement.ToString();
		}

		// Token: 0x06002FBC RID: 12220 RVA: 0x00039038 File Offset: 0x00037238
		private static string GetStringFromElementValue(XElement element)
		{
			return (element == null || element.Value == null) ? string.Empty : element.Value;
		}

		// Token: 0x06002FBD RID: 12221 RVA: 0x00039064 File Offset: 0x00037264
		public static DataSyncBatchParameters ConvertXmlToDataSyncBatchParameters(this string xml)
		{
			bool flag = string.IsNullOrEmpty(xml);
			DataSyncBatchParameters dataSyncBatchParameters;
			if (flag)
			{
				dataSyncBatchParameters = new DataSyncBatchParameters();
			}
			else
			{
				bool flag2 = !xml.Trim().StartsWith("<") && xml.IndexOf(",") >= 0;
				if (flag2)
				{
					int num = xml.IndexOf(",");
					int num2;
					int.TryParse(xml.Substring(0, num), out num2);
					int num3;
					int.TryParse(xml.Substring(num + 1), out num3);
					dataSyncBatchParameters = new DataSyncBatchParameters
					{
						OverrideImportStudentDataReportId = num2,
						OverrideImportStudentCoursesReportId = num3
					};
				}
				else
				{
					try
					{
						XDocument xdocument = ReportFunctionExecutionsAdapter.XDocumentParse(xml);
						bool flag3 = xdocument == null;
						if (flag3)
						{
							dataSyncBatchParameters = new DataSyncBatchParameters();
						}
						else
						{
							IEnumerable<XElement> enumerable = xdocument.Descendants("datasyncbatch");
							List<DataSyncBatchParameters> list = (from l in enumerable
								let lOverrideDataRid = l.Element("overridedatarid")
								let lOverrideCoursesRid = l.Element("overridecoursesrid")
								let lUseSingleThread = l.Element("usesinglethread")
								let lLastDataSyncCid = l.Element("lastdatasynccid")
								let lAllowedMinutesToRun = l.Element("allowedminutestorun")
								select new DataSyncBatchParameters
								{
									OverrideImportStudentDataReportId = ((lOverrideDataRid != null) ? lOverrideDataRid.Value.GetIntFromString(0) : 0),
									OverrideImportStudentCoursesReportId = ((lOverrideCoursesRid != null) ? lOverrideCoursesRid.Value.GetIntFromString(0) : 0),
									UseSingleThread = (lUseSingleThread != null && lUseSingleThread.Value.GetBoolFromString()),
									LastDataSyncControlId = ((lLastDataSyncCid != null) ? lLastDataSyncCid.Value.GetIntFromString(0) : 0),
									AllowedTimeToRun = TimeSpan.FromMinutes((double)Math.Max(0, (lAllowedMinutesToRun != null) ? lAllowedMinutesToRun.Value.GetIntFromString(0) : 0))
								}).ToList<DataSyncBatchParameters>();
							dataSyncBatchParameters = ((list.Count > 0) ? list[0] : new DataSyncBatchParameters());
						}
					}
					catch (Exception ex)
					{
						dataSyncBatchParameters = new DataSyncBatchParameters();
					}
				}
			}
			return dataSyncBatchParameters;
		}

		// Token: 0x06002FBE RID: 12222 RVA: 0x00039254 File Offset: 0x00037454
		public static string ConvertDataSyncBatchParametersToXml(this DataSyncBatchParameters parameters)
		{
			bool flag = parameters == null;
			if (flag)
			{
				parameters = new DataSyncBatchParameters();
			}
			XName xname = "datasyncbatchparameters";
			XName xname2 = "datasyncbatch";
			object[] array = new object[5];
			array[0] = new XElement("overridedatarid", parameters.OverrideImportStudentDataReportId.ToString());
			array[1] = new XElement("overridecoursesrid", parameters.OverrideImportStudentCoursesReportId.ToString());
			array[2] = new XElement("usesinglethread", parameters.UseSingleThread ? "1" : "0");
			array[3] = new XElement("lastdatasynccid", parameters.LastDataSyncControlId.ToString());
			int num = 4;
			XName xname3 = "allowedminutestorun";
			TimeSpan allowedTimeToRun = parameters.AllowedTimeToRun;
			array[num] = new XElement(xname3, Convert.ToInt32(parameters.AllowedTimeToRun.TotalMinutes).ToString());
			XElement xelement = new XElement(xname, new XElement(xname2, array));
			return xelement.ToString();
		}

		// Token: 0x06002FBF RID: 12223 RVA: 0x00039360 File Offset: 0x00037560
		public static DataSyncExecuteRestWebServiceParameters ConvertXmlToDataSyncExecuteRestWebServiceParameters(this string xml)
		{
			XDocument xdocument = ReportFunctionExecutionsAdapter.XDocumentParse(xml);
			bool flag = xdocument == null;
			DataSyncExecuteRestWebServiceParameters dataSyncExecuteRestWebServiceParameters;
			if (flag)
			{
				dataSyncExecuteRestWebServiceParameters = new DataSyncExecuteRestWebServiceParameters();
			}
			else
			{
				try
				{
					IEnumerable<XElement> enumerable = xdocument.Descendants("executerestwebservice");
					bool flag2 = !enumerable.Any<XElement>();
					if (flag2)
					{
						dataSyncExecuteRestWebServiceParameters = new DataSyncExecuteRestWebServiceParameters();
					}
					else
					{
						List<DataSyncExecuteRestWebServiceParameters> list = (from l in enumerable
							let lreturnxml = l.Element("returnxml")
							let lrootnodename = l.Element("rootnodename")
							let lusername = l.Element("username")
							let lpassword = l.Element("password")
							let lpasswordsetting = l.Element("passwordsetting")
							let ldomain = l.Element("domain")
							let lurl = l.Element("url")
							let lparameternames = l.Element("parameternames")
							let lhashtype = l.Element("hashtype")
							let lhashsecret = l.Element("hashsecret")
							let lhashsecretsetting = l.Element("hashsecretencryptedsettingcode")
							select new
							{
								<>h__TransparentIdentifier10 = <>h__TransparentIdentifier10,
								lhashpnames = l.Element("hashparameternamesinorder")
							}).Select(delegate(<>h__TransparentIdentifier11)
						{
							DataSyncExecuteRestWebServiceParameters dataSyncExecuteRestWebServiceParameters2 = new DataSyncExecuteRestWebServiceParameters();
							dataSyncExecuteRestWebServiceParameters2.ReturnXml = <>h__TransparentIdentifier11.<>h__TransparentIdentifier10.<>h__TransparentIdentifier9.<>h__TransparentIdentifier8.<>h__TransparentIdentifier7.<>h__TransparentIdentifier6.<>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.<>h__TransparentIdentifier2.<>h__TransparentIdentifier1.<>h__TransparentIdentifier0.lreturnxml != null && (<>h__TransparentIdentifier11.<>h__TransparentIdentifier10.<>h__TransparentIdentifier9.<>h__TransparentIdentifier8.<>h__TransparentIdentifier7.<>h__TransparentIdentifier6.<>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.<>h__TransparentIdentifier2.<>h__TransparentIdentifier1.<>h__TransparentIdentifier0.lreturnxml.Value ?? "").GetBoolFromString();
							dataSyncExecuteRestWebServiceParameters2.RootNodeName = ReportFunctionExecutionsAdapter.GetStringFromElementValue(<>h__TransparentIdentifier11.<>h__TransparentIdentifier10.<>h__TransparentIdentifier9.<>h__TransparentIdentifier8.<>h__TransparentIdentifier7.<>h__TransparentIdentifier6.<>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.<>h__TransparentIdentifier2.<>h__TransparentIdentifier1.lrootnodename);
							dataSyncExecuteRestWebServiceParameters2.Username = ReportFunctionExecutionsAdapter.GetStringFromElementValue(<>h__TransparentIdentifier11.<>h__TransparentIdentifier10.<>h__TransparentIdentifier9.<>h__TransparentIdentifier8.<>h__TransparentIdentifier7.<>h__TransparentIdentifier6.<>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.<>h__TransparentIdentifier2.lusername);
							dataSyncExecuteRestWebServiceParameters2.Password = ReportFunctionExecutionsAdapter.GetStringFromElementValue(<>h__TransparentIdentifier11.<>h__TransparentIdentifier10.<>h__TransparentIdentifier9.<>h__TransparentIdentifier8.<>h__TransparentIdentifier7.<>h__TransparentIdentifier6.<>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.lpassword);
							dataSyncExecuteRestWebServiceParameters2.Domain = ReportFunctionExecutionsAdapter.GetStringFromElementValue(<>h__TransparentIdentifier11.<>h__TransparentIdentifier10.<>h__TransparentIdentifier9.<>h__TransparentIdentifier8.<>h__TransparentIdentifier7.<>h__TransparentIdentifier6.<>h__TransparentIdentifier5.ldomain);
							dataSyncExecuteRestWebServiceParameters2.PasswordEncryptedSettingCode = ReportFunctionExecutionsAdapter.GetStringFromElementValue(<>h__TransparentIdentifier11.<>h__TransparentIdentifier10.<>h__TransparentIdentifier9.<>h__TransparentIdentifier8.<>h__TransparentIdentifier7.<>h__TransparentIdentifier6.<>h__TransparentIdentifier5.<>h__TransparentIdentifier4.lpasswordsetting).GetNullableEnumFromStringWithEnumIntValue<Setting>();
							dataSyncExecuteRestWebServiceParameters2.Url = ReportFunctionExecutionsAdapter.GetStringFromElementValue(<>h__TransparentIdentifier11.<>h__TransparentIdentifier10.<>h__TransparentIdentifier9.<>h__TransparentIdentifier8.<>h__TransparentIdentifier7.<>h__TransparentIdentifier6.lurl);
							dataSyncExecuteRestWebServiceParameters2.HashType = ReportFunctionExecutionsAdapter.GetStringFromElementValue(<>h__TransparentIdentifier11.<>h__TransparentIdentifier10.<>h__TransparentIdentifier9.<>h__TransparentIdentifier8.lhashtype);
							dataSyncExecuteRestWebServiceParameters2.HashSecret = ReportFunctionExecutionsAdapter.GetStringFromElementValue(<>h__TransparentIdentifier11.<>h__TransparentIdentifier10.<>h__TransparentIdentifier9.lhashsecret);
							dataSyncExecuteRestWebServiceParameters2.HashSecretEncryptedSettingCode = ReportFunctionExecutionsAdapter.GetStringFromElementValue(<>h__TransparentIdentifier11.<>h__TransparentIdentifier10.lhashsecretsetting).GetNullableEnumFromStringWithEnumIntValue<Setting>();
							string[] array;
							if (<>h__TransparentIdentifier11.lhashpnames != null)
							{
								array = (from m in <>h__TransparentIdentifier11.lhashpnames.Elements()
									select ReportFunctionExecutionsAdapter.GetStringFromElementValue(m)).ToArray<string>();
							}
							else
							{
								array = null;
							}
							dataSyncExecuteRestWebServiceParameters2.HashParameterNamesInOrder = array;
							return dataSyncExecuteRestWebServiceParameters2;
						}).ToList<DataSyncExecuteRestWebServiceParameters>();
						dataSyncExecuteRestWebServiceParameters = ((list.Count > 0) ? list[0] : new DataSyncExecuteRestWebServiceParameters());
					}
				}
				catch (Exception ex)
				{
					dataSyncExecuteRestWebServiceParameters = new DataSyncExecuteRestWebServiceParameters();
				}
			}
			return dataSyncExecuteRestWebServiceParameters;
		}

		// Token: 0x06002FC0 RID: 12224 RVA: 0x000395D8 File Offset: 0x000377D8
		public static string ConvertDataSyncExecuteRestWebServiceParametersToXml(this DataSyncExecuteRestWebServiceParameters parameters)
		{
			bool flag = parameters == null;
			if (flag)
			{
				parameters = new DataSyncExecuteRestWebServiceParameters();
			}
			XName xname = "executerestwebserviceparameters";
			XName xname2 = "executerestwebservice";
			object[] array = new object[11];
			array[0] = new XElement("returnxml", parameters.ReturnXml ? "1" : "0");
			array[1] = new XElement("rootnodename", (parameters.RootNodeName ?? "").Trim());
			array[2] = new XElement("username", (parameters.Username ?? "").Trim());
			array[3] = new XElement("password", (parameters.Password ?? "").Trim());
			array[4] = new XElement("domain", (parameters.Domain ?? "").Trim());
			array[5] = new XElement("passwordsetting", (parameters.PasswordEncryptedSettingCode != null) ? ((int)parameters.PasswordEncryptedSettingCode.Value).ToString() : "");
			array[6] = new XElement("url", (parameters.Url ?? "").Trim());
			array[7] = new XElement("hashtype", (parameters.HashType ?? "").Trim());
			array[8] = new XElement("hashsecret", (parameters.HashSecret ?? "").Trim());
			array[9] = new XElement("hashsecretencryptedsettingcode", (parameters.HashSecretEncryptedSettingCode != null) ? ((int)parameters.HashSecretEncryptedSettingCode.Value).ToString() : "");
			array[10] = new XElement("hashparameternamesinorder", (parameters.HashParameterNamesInOrder ?? new string[0]).Select<string, XElement>((string g) => new XElement("hashpname", (g ?? "").Trim())));
			XElement xelement = new XElement(xname, new XElement(xname2, array));
			return xelement.ToString();
		}

		// Token: 0x06002FC1 RID: 12225 RVA: 0x00039820 File Offset: 0x00037A20
		public static DataSyncLoadDataFromClockWorkParameters ConvertXmlToDataSyncLoadDataFromClockWorkParameters(this string xml)
		{
			XDocument xdocument = ReportFunctionExecutionsAdapter.XDocumentParse(xml);
			bool flag = xdocument == null;
			DataSyncLoadDataFromClockWorkParameters dataSyncLoadDataFromClockWorkParameters;
			if (flag)
			{
				dataSyncLoadDataFromClockWorkParameters = new DataSyncLoadDataFromClockWorkParameters();
			}
			else
			{
				try
				{
					IEnumerable<XElement> enumerable = xdocument.Descendants("loadcustomdata");
					bool flag2 = !enumerable.Any<XElement>();
					if (flag2)
					{
						dataSyncLoadDataFromClockWorkParameters = new DataSyncLoadDataFromClockWorkParameters();
					}
					else
					{
						List<DataSyncLoadDataFromClockWorkParameters> list = (from l in enumerable
							let ltype = l.Element("type")
							let ltn = l.Element("customtablenamenoprefix")
							let lext = l.Element("externallookupcolname")
							let lsql = l.Element("overridesql")
							let lcols = l.Element("columnstoreturn")
							select new
							{
								<>h__TransparentIdentifier4 = <>h__TransparentIdentifier4,
								lpp = l.Element("lookupfieldparameters")
							}).Select(delegate(<>h__TransparentIdentifier5)
						{
							DataSyncLoadDataFromClockWorkParameters dataSyncLoadDataFromClockWorkParameters2 = new DataSyncLoadDataFromClockWorkParameters();
							dataSyncLoadDataFromClockWorkParameters2.LoadDataType = ((<>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.<>h__TransparentIdentifier2.<>h__TransparentIdentifier1.<>h__TransparentIdentifier0.ltype == null || <>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.<>h__TransparentIdentifier2.<>h__TransparentIdentifier1.<>h__TransparentIdentifier0.ltype.Value == null) ? eDataSyncLoadDataFromClockWorkParametersType.SingleTable : <>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.<>h__TransparentIdentifier2.<>h__TransparentIdentifier1.<>h__TransparentIdentifier0.ltype.Value.GetEnumFromStringWithEnumIntValue(eDataSyncLoadDataFromClockWorkParametersType.SingleTable));
							dataSyncLoadDataFromClockWorkParameters2.CustomTableNameWithoutCustomPrefix = ((<>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.<>h__TransparentIdentifier2.<>h__TransparentIdentifier1.ltn == null || <>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.<>h__TransparentIdentifier2.<>h__TransparentIdentifier1.ltn.Value == null) ? "" : <>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.<>h__TransparentIdentifier2.<>h__TransparentIdentifier1.ltn.Value.Trim());
							dataSyncLoadDataFromClockWorkParameters2.LookupExternalColumnName = ((<>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.<>h__TransparentIdentifier2.lext == null || <>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.<>h__TransparentIdentifier2.lext.Value == null) ? "" : <>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.<>h__TransparentIdentifier2.lext.Value.Trim());
							dataSyncLoadDataFromClockWorkParameters2.OverrideSql = ((<>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.lsql == null || <>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.lsql.Value == null) ? "" : <>h__TransparentIdentifier5.<>h__TransparentIdentifier4.<>h__TransparentIdentifier3.lsql.Value.Trim());
							dataSyncLoadDataFromClockWorkParameters2.LookupFieldParameterNames = (from p in lpp.Elements()
								let ppname = p.Attribute("pname")
								select (ppname == null || ppname.Value == null) ? "" : ppname.Value.Trim() into n
								where n.Length > 0
								select n).ToArray<string>();
							dataSyncLoadDataFromClockWorkParameters2.ExternalColumnNamesToReturn = (from r in lcols.Elements()
								let rcol = r.Attribute("extcolname")
								select (rcol == null || rcol.Value == null) ? "" : rcol.Value.Trim() into m
								where m.Length > 0
								select m).ToArray<string>();
							return dataSyncLoadDataFromClockWorkParameters2;
						}).ToList<DataSyncLoadDataFromClockWorkParameters>();
						dataSyncLoadDataFromClockWorkParameters = ((list.Count > 0) ? list[0] : new DataSyncLoadDataFromClockWorkParameters());
					}
				}
				catch (Exception ex)
				{
					dataSyncLoadDataFromClockWorkParameters = new DataSyncLoadDataFromClockWorkParameters();
				}
			}
			return dataSyncLoadDataFromClockWorkParameters;
		}

		// Token: 0x06002FC2 RID: 12226 RVA: 0x000399C0 File Offset: 0x00037BC0
		public static string ConvertDataSyncLoadDataFromClockWorkParametersToXml(this DataSyncLoadDataFromClockWorkParameters parameters)
		{
			bool flag = parameters == null;
			if (flag)
			{
				parameters = new DataSyncLoadDataFromClockWorkParameters();
			}
			XName xname = "loadcustomdataparameters";
			XName xname2 = "loadcustomdata";
			object[] array = new object[6];
			array[0] = new XElement("type", ((int)parameters.LoadDataType).ToString());
			array[1] = new XElement("customtablenamenoprefix", parameters.CustomTableNameWithoutCustomPrefix ?? "");
			array[2] = new XElement("externallookupcolname", parameters.LookupExternalColumnName ?? "");
			array[3] = new XElement("overridesql", parameters.OverrideSql ?? "");
			array[4] = new XElement("lookupfieldparameters", (parameters.LookupFieldParameterNames ?? new string[0]).Select<string, XElement>((string g) => new XElement("lookupfieldparameter", new XAttribute("pname", g.Trim()))));
			array[5] = new XElement("columnstoreturn", (parameters.ExternalColumnNamesToReturn ?? new string[0]).Select<string, XElement>((string g) => new XElement("col", new XAttribute("extcolname", (g ?? "").Trim()))));
			XElement xelement = new XElement(xname, new XElement(xname2, array));
			return xelement.ToString();
		}

		// Token: 0x06002FC3 RID: 12227 RVA: 0x00039B1C File Offset: 0x00037D1C
		public static DataSyncFixAddressesForNotetakingParameters ConvertXmlToDataSyncFixAddressesForNotetakingParameters(this string xml)
		{
			XDocument xdocument = ReportFunctionExecutionsAdapter.XDocumentParse(xml);
			bool flag = xdocument == null;
			DataSyncFixAddressesForNotetakingParameters dataSyncFixAddressesForNotetakingParameters;
			if (flag)
			{
				dataSyncFixAddressesForNotetakingParameters = new DataSyncFixAddressesForNotetakingParameters();
			}
			else
			{
				try
				{
					XElement xelement = xdocument.Descendants("localaddresslabel").FirstOrDefault<XElement>();
					XElement xelement2 = xdocument.Descendants("permaddresslabel").FirstOrDefault<XElement>();
					dataSyncFixAddressesForNotetakingParameters = new DataSyncFixAddressesForNotetakingParameters
					{
						LocalAddressLabel = ((xelement == null) ? "" : (xelement.Value ?? "")).Replace("\r\n", "\n").Replace("\n", "\r\n"),
						PermAddressLabel = ((xelement2 == null) ? "" : (xelement2.Value ?? "")).Replace("\r\n", "\n").Replace("\n", "\r\n")
					};
				}
				catch (Exception ex)
				{
					dataSyncFixAddressesForNotetakingParameters = new DataSyncFixAddressesForNotetakingParameters();
				}
			}
			return dataSyncFixAddressesForNotetakingParameters;
		}

		// Token: 0x06002FC4 RID: 12228 RVA: 0x00039C18 File Offset: 0x00037E18
		public static string ConvertDataSyncFixAddressesForNotetakingParametersToXml(this DataSyncFixAddressesForNotetakingParameters parameters)
		{
			bool flag = parameters == null;
			if (flag)
			{
				parameters = new DataSyncFixAddressesForNotetakingParameters();
			}
			XElement xelement = new XElement("fixaddressesparameters", new object[]
			{
				new XElement("localaddresslabel", parameters.LocalAddressLabel ?? ""),
				new XElement("permaddresslabel", parameters.PermAddressLabel ?? "")
			});
			return xelement.ToString();
		}

		// Token: 0x06002FC5 RID: 12229 RVA: 0x00039C98 File Offset: 0x00037E98
		public static LoadDynamicDataOptions ConvertXmlToLoadDynamicDataOptions(this string xml)
		{
			XDocument xdocument = ReportFunctionExecutionsAdapter.XDocumentParse(xml);
			bool flag = xdocument == null;
			LoadDynamicDataOptions loadDynamicDataOptions;
			if (flag)
			{
				loadDynamicDataOptions = new LoadDynamicDataOptions();
			}
			else
			{
				try
				{
					List<XAttribute> list = xdocument.Descendants("dynamicdataoptions").Attributes().ToList<XAttribute>();
					XAttribute xattribute = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "sql");
					XAttribute xattribute2 = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "cids");
					XAttribute xattribute3 = list.FirstOrDefault<XAttribute>((XAttribute g) => g.Name == "screennum");
					string text = ((xattribute3 == null) ? "" : (xattribute3.Value ?? ""));
					int num;
					bool flag2 = string.IsNullOrEmpty(text) || !int.TryParse(text, out num);
					if (flag2)
					{
						num = 0;
					}
					string text2 = ((xattribute2 == null) ? "" : (xattribute2.Value ?? ""));
					List<int> list2 = (from h in text2.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select<string, int>(delegate(string g)
						{
							string text3 = g.Trim();
							int num2;
							return int.TryParse(text3, out num2) ? num2 : 0;
						})
						where h > 0
						select h).ToList<int>();
					loadDynamicDataOptions = new LoadDynamicDataOptions
					{
						SqlQuery = ((xattribute == null) ? "" : (xattribute.Value ?? "")),
						ControlIds = list2,
						ScreenNum = num
					};
				}
				catch (Exception ex)
				{
					loadDynamicDataOptions = new LoadDynamicDataOptions();
				}
			}
			return loadDynamicDataOptions;
		}

		// Token: 0x06002FC6 RID: 12230 RVA: 0x00039E74 File Offset: 0x00038074
		public static string ConvertLoadDynamicDataOptionsToXml(this LoadDynamicDataOptions loadDataOptions)
		{
			bool flag = loadDataOptions == null;
			if (flag)
			{
				loadDataOptions = new LoadDynamicDataOptions();
			}
			XName xname = "dynamicdataoptionsparameters";
			XName xname2 = "dynamicdataoptions";
			object[] array = new object[3];
			array[0] = new XAttribute("sql", loadDataOptions.SqlQuery ?? "");
			int num = 1;
			XName xname3 = "cids";
			object obj;
			if (loadDataOptions.ControlIds != null)
			{
				obj = string.Join(",", loadDataOptions.ControlIds.Select<int, string>((int g) => g.ToString()).ToArray<string>());
			}
			else
			{
				obj = "";
			}
			array[num] = new XAttribute(xname3, obj);
			array[2] = new XAttribute("screennum", loadDataOptions.ScreenNum.ToString());
			XElement xelement = new XElement(xname, new XElement(xname2, array));
			return xelement.ToString();
		}
	}
}
