imports Common.Core.dll;
imports Common.ICore.dll;
imports Common.Public.dll;
imports Common.DAO.dll;
imports Common.DAO.Impl.dll;
imports ClockWorkLogger.dll;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using ClockWorkLogger;
using TechnoPro.Common.Core.DataSync;
using TechnoPro.Common.Core.DynamicForms;
using TechnoPro.Common.Core.Reports;
using TechnoPro.Common.DAO.DataSync;
using TechnoPro.Common.DAO.Impl.DataSync;
using TechnoPro.Common.DynamicCompiler.CompilerArgs;
using TechnoPro.Common.DynamicCompiler.CompilerArgs.Reports;
using TechnoPro.Common.ICore.DataSync;
using TechnoPro.Common.ICore.DynamicForms;
using TechnoPro.Common.ICore.Reports;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.DataSync;
using TechnoPro.Common.Public.Entities.OperationContexts;
using TechnoPro.Common.Public.Entities.Reports;
using TechnoPro.Common.Public.Entities.Reports.RunReportResults;

namespace ClockWorkDynamicCSharp
{
	public class CSharp
	{
        public static readonly OperationContext Context = new OperationContext();
		public static readonly DatabaseLayer Db = DatabaseLayerFactory.GetDatabaseLayer(
			eDatabaseConnectionStringName.ClockWork,
			Context.TenantId
		);

		public DataTable MainScript() {
			DataTable result = new DataTable();
			
 
			return result;
		}
		public ReportReturnValue CustomEntry(ReportParameters args)
		{
			DataTable table = args.Table;

			// Configuration is read from report Variables instead of step-parameter XML,
			// since a C# step doesn't have a separate "default" parameter of its own.
			// Names match the real DataSyncBatchParameters fields.
			ReportVariable overrideStudentDataVar = FindVariable(args.Variables, "OverrideImportStudentDataReportId");
			ReportVariable overrideCoursesDataVar = FindVariable(args.Variables, "OverrideImportStudentCoursesReportId");
			ReportVariable useSingleThreadVar = FindVariable(args.Variables, "UseSingleThread");
			ReportVariable lastDataSyncControlIdVar = FindVariable(args.Variables, "LastDataSyncControlId");
			ReportVariable allowedMinutesToRunVar = FindVariable(args.Variables, "AllowedMinutesToRun");

			int overrideStudentDataId = overrideStudentDataVar != null ? overrideStudentDataVar.ValueInt : 0;
			int overrideCoursesDataId = overrideCoursesDataVar != null ? overrideCoursesDataVar.ValueInt : 0;

			// Read for parity with the real step's configuration surface, but - same as the
			// real Data_Sync_Update_All_Students - never actually consulted below. The real
			// implementation always runs sequentially regardless of this value; that is
			// replicated here rather than fixed, since this script is meant to match current behavior.
			bool useSingleThread = useSingleThreadVar != null && useSingleThreadVar.ValueBool;

			int lastDataSyncControlId = lastDataSyncControlIdVar != null ? lastDataSyncControlIdVar.ValueInt : 0;
			double allowedMinutesToRun = allowedMinutesToRunVar != null ? (double)allowedMinutesToRunVar.ValueInt : 0.0;

			DataSyncOperationContext opContext = new DataSyncOperationContext { WhoAmI = args.WhoAmI };

			IDataSyncInfoManager dataSyncInfoManager = new DataSyncInfoManager(opContext);
			DataSyncInfo dataSyncInfo = dataSyncInfoManager.LoadDataSyncInfo();
			int reportIdStudentData = overrideStudentDataId >= 1 ? overrideStudentDataId : (dataSyncInfo != null ? dataSyncInfo.ImportStudentDataReportId : 0);
			int reportIdCoursesData = overrideCoursesDataId >= 1 ? overrideCoursesDataId : (dataSyncInfo != null ? dataSyncInfo.ImportStudentCoursesReportId : 0);

			int successfulStudentCount = 0;
			string errorMessage = null;
			int batchDataSyncLogId = 0;

			try
			{
				// Deliberately NOT deduplicated - the real core loop selects student_no from
				// every row as-is, with no Distinct(). A table with repeat rows per student
				// will sync that student more than once, same as the real step.
				List<string> studentNumbers = table.Rows.Cast<DataRow>()
					.Select(dr => dr["student_no"].ToString().Trim().ToUpper())
					.ToList();

				if (lastDataSyncControlId > 0)
				{
					IDynamicDataForReportsManager dynamicDataManager = new DynamicDataForReportsManager(opContext);
					DataTable crossReferenced = dynamicDataManager.CrossReferencePerStudentData(table, new List<int> { lastDataSyncControlId });
					if (crossReferenced != null)
					{
						DataView sorted = new DataView
						{
							Table = crossReferenced,
							Sort = crossReferenced.Columns[crossReferenced.Columns.Count - 1].ColumnName
						};
						studentNumbers = sorted.Cast<DataRowView>()
							.Select(drv => drv.Row["student_no"].ToString().Trim().ToUpper())
							.ToList();
					}
				}

				IDataSyncDAO dataSyncDao = new DataSyncDAO(opContext);
				batchDataSyncLogId = dataSyncDao.GetNewBatchDataSyncLogId(studentNumbers.Count);
				opContext.BatchDataSyncLogId = batchDataSyncLogId;

				IReportManager reportManager = new ReportManager(opContext);
				Report reportStudentData = reportManager.LoadReport(reportIdStudentData);
				Report reportCoursesData = reportManager.LoadReport(reportIdCoursesData);

				DateTime startTime = DateTime.Now;
				bool checkTimeLimit = allowedMinutesToRun > 0.0;
				TimeSpan allowedTimeSpan = TimeSpan.FromMinutes(allowedMinutesToRun);

				foreach (string studentNumber in studentNumbers)
				{
					if (checkTimeLimit && (DateTime.Now - startTime) >= allowedTimeSpan)
						break;

					if (SyncOneStudent(reportManager, reportStudentData, reportCoursesData, reportIdStudentData, reportIdCoursesData, batchDataSyncLogId, studentNumber))
						successfulStudentCount++;
				}
			}
			catch (Exception ex)
			{
				errorMessage = ex.ToString();
				CWLogger.Logger.Error("CustomBatchDataSync:Failed:context={0}:err={1}", batchDataSyncLogId, errorMessage);
			}

			if (batchDataSyncLogId > 0)
			{
				IDataSyncDAO dataSyncDao = new DataSyncDAO(opContext);
				dataSyncDao.UpdateBatchSync(batchDataSyncLogId, successfulStudentCount, errorMessage);
			}

			// Deliberately not setting Table - the real step never assigns Result.Data.Table
			// either, and because the report engine marks this step's Data as primary, that
			// clears the report's current table for whatever step runs after this one.
			return new ReportReturnValue
			{
				VariablesOut = args.Variables
			};
		}

		private static ReportVariable FindVariable(IList<ReportVariable> variables, string name)
		{
			if (variables == null)
				return null;

			foreach (ReportVariable variable in variables)
			{
				if (variable.Name != null && variable.Name.Trim().Equals(name, StringComparison.OrdinalIgnoreCase))
					return variable;
			}

			return null;
		}

		private static bool SyncOneStudent(IReportManager reportManager, Report reportStudentData, Report reportCoursesData, int reportIdStudentData, int reportIdCoursesData, int batchDataSyncLogId, string studentNumber)
		{
			if (string.IsNullOrEmpty(studentNumber))
				return false;

			ReportParameter pStudentNo1 = new ReportParameter { Name = "studentno", Value = studentNumber };
			ReportParameter pStudentNo2 = new ReportParameter { Name = "student_no", Value = studentNumber };
			ReportParameter pLogId = new ReportParameter { Name = "BatchDataSyncLogId", Value = batchDataSyncLogId.ToString() };

			bool? studentDataSucceeded = null;
			if (reportIdStudentData > 0)
			{
				try
				{
					RunReportResult result = reportStudentData != null
						? reportManager.ExecuteReport2(reportStudentData, null, null, pStudentNo1, pStudentNo2, pLogId)
						: reportManager.ExecuteReport2(reportIdStudentData, pStudentNo1, pStudentNo2, pLogId);
					studentDataSucceeded = result != null && result.ReportStatus != null && result.ReportStatus.LastStatusStep == eRunStatusStep.CompletedSuccessfully;
				}
				catch (Exception ex)
				{
					CWLogger.Logger.Error("CustomBatchDataSync:StudentData:snum={0}:error={1}", studentNumber, ex.ToString());
				}
			}

			if (reportIdCoursesData < 1)
				return studentDataSucceeded == true;

			try
			{
				RunReportResult result2 = reportCoursesData != null
					? reportManager.ExecuteReport2(reportCoursesData, null, null, pStudentNo1, pStudentNo2, pLogId)
					: reportManager.ExecuteReport2(reportIdCoursesData, pStudentNo1, pStudentNo2, pLogId);
				bool coursesSucceeded = result2 != null && result2.ReportStatus != null && result2.ReportStatus.LastStatusStep == eRunStatusStep.CompletedSuccessfully;
				return coursesSucceeded && (studentDataSucceeded == null || studentDataSucceeded == true);
			}
			catch (Exception ex2)
			{
				CWLogger.Logger.Error("CustomBatchDataSync:Courses:snum={0}:error={1}", studentNumber, ex2.ToString());
				return false;
			}
		}
	}

		#region Backend for scripts
		public ReportReturnValue CustomEntry(ReportParameters args) {
			SetupVariables(args.Variables);
			if (args.Table != null) {
				InputTable = args.Table;
			}
 
			DataTable result;
			try {
				result = MainScript();
			} catch (Exception ex) {
				ClockWorkLogger.CWLogger.Logger.Error(ex.Message);
				result = new DataTable();
				result.Columns.Add("Error");
				result.Rows.Add(ex.Message);
				result.Rows.Add(ex.ToString());
			}
 
			return new ReportReturnValue(
				result,
				ReportVariables.Select(kvp => new ReportVariable(kvp.Key, kvp.Value)).ToList<ReportVariable>()
			);
		}
 
		// Load values from specific types of controls.
		public int LoadIDVariable(string name) {
			return LoadVariable<string, int>(name, Int32.Parse);
		}
 
		// General-purpose methods to load values from report form controls.
		public T LoadVariable<T>(string name) {
			if (!ReportVariables.ContainsKey(name)) {
				throw new KeyNotFoundException(String.Format(
					"Report parameter '{0}' is missing",
					name
				));
			}
 
			try {
				return (T) ReportVariables[name];
			} catch (InvalidCastException) {
				throw new ArgumentException(String.Format(
					"Report parameter '{0}' expected type {1} but received {2}",
					name, typeof(T).Name, ReportVariables[name].GetType().Name
				));
			}
		}
 
		public TTo LoadVariable<TFrom, TTo>(string name, Func<TFrom, TTo> convert) {
			try {
				return convert(LoadVariable<TFrom>(name));
			} catch (FormatException ex) {
				throw new FormatException(String.Format(
					"Error converting report parameter '{0}' to {1}: {2}",
					name, typeof(TTo).Name, ex.Message
				));
			}
		}
 
		// Convert the args.Variables list into a name-value dictionary.
		private void SetupVariables(IList<ReportVariable> variables) {
			ReportVariables = variables.ToDictionary(
				variable => variable.Name.Trim(),
				variable => variable.Value,
				StringComparer.InvariantCultureIgnoreCase
			);
		}
 
		// Db.Encryption.Encrypt incorrectly throws an ArgumentNullException.
		public static byte[] Encrypt(string decrypted) {
			if (decrypted == null) {
				return (byte[]) null;
			}
			return Db.Encryption.Encrypt(decrypted);
		}
		#endregion
	}
}
 
public static class Extensions {
	public static string ToPlainText(this DataTable table) {
		DataTable plain = new DataTable();
		foreach (DataColumn column in table.Columns) {
			plain.Columns.Add(column.ColumnName, typeof(string));
		}
		foreach (DataRow row in table.Rows) {
			DataRow newRow = plain.NewRow();
			plain.Rows.Add(newRow);
			foreach (DataColumn column in table.Columns) {
				newRow[column.ColumnName] = row[column.ColumnName].ToString();
			}
		}
 
		Dictionary<DataColumn, int> widths = new Dictionary<DataColumn, int>();
		foreach (DataColumn column in plain.Columns) {
			widths.Add(
				column,
				Math.Max(
					plain.Rows.Cast<DataRow>().Select(r => ((string) r[column]).Length).DefaultIfEmpty(0).Max(),
					column.ColumnName.Length
				)
			);
		}
 
		return String.Format(
			"{0}\n{1}",
 
			plain.Columns.Cast<DataColumn>().Select(col =>
				col.ColumnName.PadRight(widths[col])
			).StringJoin(" "),
 
			plain.Rows.Cast<DataRow>().Select(row =>
				plain.Columns.Cast<DataColumn>()
				.Select(col => ((string) row[col]).PadRight(widths[col]))
				.StringJoin(" ")
			).StringJoin("\n")
		);
	}
 
	public static string StringJoin<T>(this IEnumerable<T> enumerable, string separator) {
		return String.Join(separator, enumerable);
	}
}
}