using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using TechnoPro.Common.Public.Entities.Reports;
using TechnoPro.Common.Public.Entities.Reports.RunReportResults;

namespace TechnoPro.Common.Core.Adapters
{
	// Token: 0x02000177 RID: 375
	public static class ReportAdapters
	{
		// Token: 0x06001049 RID: 4169 RVA: 0x00078174 File Offset: 0x00076374
		public static DataTable GetPrimaryDataTable(this RunReportResult RunReportResult)
		{
			return RunReportResult.GetPrimaryDataView();
		}

		// Token: 0x0600104A RID: 4170 RVA: 0x00078190 File Offset: 0x00076390
		public static DataTable GetPrimaryDataView(this RunReportResult RunReportResult)
		{
			RunFunctionData primaryData = RunReportResult.PrimaryData;
			return (primaryData != null) ? primaryData.Table : null;
		}

		// Token: 0x0600104B RID: 4171 RVA: 0x000781B8 File Offset: 0x000763B8
		public static string GetDefaultFunctionParameter(this ReportFunction Function)
		{
			ReportParameter reportParameter = Function.FunctionParameters.FirstOrDefault<ReportParameter>((ReportParameter f) => f.Name.Equals("default", StringComparison.OrdinalIgnoreCase));
			string text;
			if (reportParameter != null)
			{
				object value = reportParameter.Value;
				text = ((value != null) ? value.ToString() : null) ?? "";
			}
			else
			{
				text = "";
			}
			return text;
		}

		// Token: 0x0600104C RID: 4172 RVA: 0x0007821C File Offset: 0x0007641C
		public static DataTable ExtractPrimaryTable(this RunReportResult currentReportResult)
		{
			DataTable dataTable;
			if (currentReportResult == null)
			{
				dataTable = null;
			}
			else
			{
				RunFunctionData primaryData = currentReportResult.PrimaryData;
				dataTable = ((primaryData != null) ? primaryData.Table : null);
			}
			return dataTable;
		}

		// Token: 0x0600104D RID: 4173 RVA: 0x00078248 File Offset: 0x00076448
		public static int ExtractParameterValueInt(this RunReportResult currentReportResult, int defaultReturnValue, params string[] possibleParameterNames)
		{
			object obj = currentReportResult.ExtractParameterValue(possibleParameterNames);
			bool flag = obj == null;
			int num;
			if (flag)
			{
				num = defaultReturnValue;
			}
			else
			{
				bool flag2 = obj is int;
				if (flag2)
				{
					num = (int)obj;
				}
				else
				{
					string text = obj.ToString().Trim();
					int num2;
					bool flag3 = int.TryParse(text, out num2);
					if (flag3)
					{
						num = num2;
					}
					else
					{
						num = defaultReturnValue;
					}
				}
			}
			return num;
		}

		// Token: 0x0600104E RID: 4174 RVA: 0x000782AC File Offset: 0x000764AC
		public static object ExtractParameterValue(this RunReportResult currentReportResult, params string[] possibleParameterNames)
		{
			bool flag = currentReportResult == null;
			object obj;
			if (flag)
			{
				obj = null;
			}
			else
			{
				IList<ReportParameter> currentReportParameters = currentReportResult.CurrentReportParameters;
				ReportParameter reportParameter = ((currentReportParameters != null) ? currentReportParameters.FirstOrDefault<ReportParameter>((ReportParameter g) => possibleParameterNames.Any<string>((string m) => m.Equals(g.Name, StringComparison.OrdinalIgnoreCase))) : null);
				bool flag2 = reportParameter != null;
				if (flag2)
				{
					obj = reportParameter.Value;
				}
				else
				{
					DataTable dataTable = currentReportResult.ExtractPrimaryTable();
					bool flag3 = dataTable == null || dataTable.Rows.Count < 1;
					if (flag3)
					{
						obj = null;
					}
					else
					{
						string text = (from DataColumn dc in dataTable.Columns
							select dc.ColumnName).FirstOrDefault<string>((string g) => possibleParameterNames.Any<string>((string m) => m.Equals(g, StringComparison.OrdinalIgnoreCase)));
						bool flag4 = string.IsNullOrEmpty(text);
						if (flag4)
						{
							obj = null;
						}
						else
						{
							obj = ((dataTable.Rows[0][text] is DBNull) ? null : dataTable.Rows[0][text]);
						}
					}
				}
			}
			return obj;
		}
	}
}
