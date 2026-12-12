using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Data;
using System.Design;
using System.Drawing;
using System.Web.UI.Design.Util;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace System.Web.UI.Design.WebControls
{
	// Token: 0x020004BF RID: 1215
	internal partial class SqlDataSourceConfigureParametersPanel : WizardPanel
	{
		// Token: 0x06002BEC RID: 11244 RVA: 0x000F34D7 File Offset: 0x000F24D7
		public SqlDataSourceConfigureParametersPanel(SqlDataSourceDesigner sqlDataSourceDesigner)
		{
			this._sqlDataSourceDesigner = sqlDataSourceDesigner;
			this.InitializeComponent();
			this.InitializeUI();
			this._parameterEditorUserControl.SetAllowCollectionChanges(false);
		}

		// Token: 0x06002BED RID: 11245 RVA: 0x000F3500 File Offset: 0x000F2500
		private static Parameter CreateMergedParameter(Parameter parameter, List<Parameter> unusedOldParameters)
		{
			Parameter parameter2 = null;
			foreach (Parameter parameter3 in unusedOldParameters)
			{
				if (SqlDataSourceConfigureParametersPanel.ParametersMatch(parameter, parameter3))
				{
					parameter2 = parameter3;
					break;
				}
			}
			if (parameter2 != null)
			{
				unusedOldParameters.Remove(parameter2);
			}
			else
			{
				parameter2 = parameter;
			}
			return parameter2;
		}

		// Token: 0x06002BEF RID: 11247 RVA: 0x000F37E5 File Offset: 0x000F27E5
		public void InitializeParameters(Parameter[] selectParameters)
		{
			this._parameterEditorUserControl.AddParameters(selectParameters);
		}

		// Token: 0x06002BF0 RID: 11248 RVA: 0x000F37F3 File Offset: 0x000F27F3
		private void InitializeUI()
		{
			base.Caption = SR.GetString("SqlDataSourceConfigureParametersPanel_PanelCaption");
			this._helpLabel.Text = SR.GetString("SqlDataSourceConfigureParametersPanel_HelpLabel");
			this._previewLabel.Text = SR.GetString("SqlDataSource_General_PreviewLabel");
		}

		// Token: 0x06002BF1 RID: 11249 RVA: 0x000F3830 File Offset: 0x000F2830
		private static Parameter[] MergeParameters(Parameter[] oldParameters, Parameter[] newParameters)
		{
			Parameter[] array = new Parameter[newParameters.Length];
			List<Parameter> list = new List<Parameter>();
			foreach (Parameter parameter in oldParameters)
			{
				list.Add(parameter);
			}
			for (int j = 0; j < newParameters.Length; j++)
			{
				array[j] = SqlDataSourceConfigureParametersPanel.CreateMergedParameter(newParameters[j], list);
			}
			return array;
		}

		// Token: 0x06002BF2 RID: 11250 RVA: 0x000F388C File Offset: 0x000F288C
		public override bool OnNext()
		{
			SqlDataSourceQuery sqlDataSourceQuery = new SqlDataSourceQuery(this._selectQuery.Command, this._selectQuery.CommandType, this._parameterEditorUserControl.GetParameters());
			SqlDataSourceSummaryPanel sqlDataSourceSummaryPanel = base.NextPanel as SqlDataSourceSummaryPanel;
			if (sqlDataSourceSummaryPanel == null)
			{
				sqlDataSourceSummaryPanel = ((SqlDataSourceWizardForm)base.ParentWizard).GetSummaryPanel();
				base.NextPanel = sqlDataSourceSummaryPanel;
			}
			sqlDataSourceSummaryPanel.SetQueries(this._dataConnection, sqlDataSourceQuery, this._insertQuery, this._updateQuery, this._deleteQuery);
			return true;
		}

		// Token: 0x06002BF3 RID: 11251 RVA: 0x000F3907 File Offset: 0x000F2907
		private void OnParameterEditorUserControlParametersChanged(object sender, EventArgs e)
		{
			this.UpdateUI();
		}

		// Token: 0x06002BF4 RID: 11252 RVA: 0x000F390F File Offset: 0x000F290F
		public override void OnPrevious()
		{
		}

		// Token: 0x06002BF5 RID: 11253 RVA: 0x000F3911 File Offset: 0x000F2911
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			if (base.Visible)
			{
				this.UpdateUI();
				base.ParentWizard.FinishButton.Enabled = false;
			}
		}

		// Token: 0x06002BF6 RID: 11254 RVA: 0x000F393C File Offset: 0x000F293C
		private static bool ParametersMatch(Parameter parameter1, Parameter parameter2)
		{
			return string.Equals(parameter1.Name, parameter2.Name, StringComparison.OrdinalIgnoreCase) && parameter1.Direction == parameter2.Direction && parameter1.DbType == parameter2.DbType && (((parameter1.Type == TypeCode.Object || parameter1.Type == TypeCode.Empty) && (parameter2.Type == TypeCode.Object || parameter2.Type == TypeCode.Empty)) || parameter1.Type == parameter2.Type);
		}

		// Token: 0x06002BF7 RID: 11255 RVA: 0x000F39B1 File Offset: 0x000F29B1
		public void ResetUI()
		{
			this._parameterEditorUserControl.ClearParameters();
		}

		// Token: 0x06002BF8 RID: 11256 RVA: 0x000F39C0 File Offset: 0x000F29C0
		public void SetQueries(DesignerDataConnection dataConnection, SqlDataSourceQuery selectQuery, SqlDataSourceQuery insertQuery, SqlDataSourceQuery updateQuery, SqlDataSourceQuery deleteQuery)
		{
			this._dataConnection = dataConnection;
			this._selectQuery = selectQuery;
			this._insertQuery = insertQuery;
			this._updateQuery = updateQuery;
			this._deleteQuery = deleteQuery;
			this._previewTextBox.Text = this._selectQuery.Command;
			Parameter[] array = new Parameter[this._selectQuery.Parameters.Count];
			this._selectQuery.Parameters.CopyTo(array, 0);
			Parameter[] array2 = SqlDataSourceConfigureParametersPanel.MergeParameters(this._parameterEditorUserControl.GetParameters(), array);
			this._parameterEditorUserControl.ClearParameters();
			this._parameterEditorUserControl.AddParameters(array2);
		}

		// Token: 0x06002BF9 RID: 11257 RVA: 0x000F3A59 File Offset: 0x000F2A59
		private void UpdateUI()
		{
			base.ParentWizard.NextButton.Enabled = this._parameterEditorUserControl.ParametersConfigured;
		}

		// Token: 0x04001DDF RID: 7647
		private DesignerDataConnection _dataConnection;

		// Token: 0x04001DE0 RID: 7648
		private SqlDataSourceQuery _selectQuery;

		// Token: 0x04001DE1 RID: 7649
		private SqlDataSourceQuery _insertQuery;

		// Token: 0x04001DE2 RID: 7650
		private SqlDataSourceQuery _updateQuery;

		// Token: 0x04001DE3 RID: 7651
		private SqlDataSourceQuery _deleteQuery;
	}
}
