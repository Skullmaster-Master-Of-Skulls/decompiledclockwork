using System;
using System.Collections;
using System.ComponentModel.Design.Data;
using System.Data;
using System.Design;
using System.Drawing;
using System.Web.UI.Design.Util;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace System.Web.UI.Design.WebControls
{
	// Token: 0x020004C8 RID: 1224
	internal partial class SqlDataSourceCustomCommandPanel : WizardPanel
	{
		// Token: 0x06002C49 RID: 11337 RVA: 0x000F87F4 File Offset: 0x000F77F4
		public SqlDataSourceCustomCommandPanel(SqlDataSourceDesigner sqlDataSourceDesigner)
		{
			this._sqlDataSourceDesigner = sqlDataSourceDesigner;
			this.InitializeComponent();
			this.InitializeUI();
			this._selectCommandEditor.SetCommandData(this._sqlDataSourceDesigner, QueryBuilderMode.Select);
			this._insertCommandEditor.SetCommandData(this._sqlDataSourceDesigner, QueryBuilderMode.Insert);
			this._updateCommandEditor.SetCommandData(this._sqlDataSourceDesigner, QueryBuilderMode.Update);
			this._deleteCommandEditor.SetCommandData(this._sqlDataSourceDesigner, QueryBuilderMode.Delete);
		}

		// Token: 0x06002C4B RID: 11339 RVA: 0x000F8D7E File Offset: 0x000F7D7E
		private void InitializeUI()
		{
			this._helpLabel.Text = SR.GetString("SqlDataSourceCustomCommandPanel_HelpLabel");
			base.Caption = SR.GetString("SqlDataSourceCustomCommandPanel_PanelCaption");
		}

		// Token: 0x06002C4C RID: 11340 RVA: 0x000F8DA8 File Offset: 0x000F7DA8
		public override bool OnNext()
		{
			SqlDataSourceQuery query = this._selectCommandEditor.GetQuery();
			SqlDataSourceQuery query2 = this._insertCommandEditor.GetQuery();
			SqlDataSourceQuery query3 = this._updateCommandEditor.GetQuery();
			SqlDataSourceQuery query4 = this._deleteCommandEditor.GetQuery();
			if (query == null || query2 == null || query3 == null || query4 == null)
			{
				return false;
			}
			int num = 0;
			foreach (object obj in query.Parameters)
			{
				Parameter parameter = (Parameter)obj;
				if (parameter.Direction == ParameterDirection.Input || parameter.Direction == ParameterDirection.InputOutput)
				{
					num++;
				}
			}
			if (num == 0)
			{
				SqlDataSourceSummaryPanel sqlDataSourceSummaryPanel = base.NextPanel as SqlDataSourceSummaryPanel;
				if (sqlDataSourceSummaryPanel == null)
				{
					sqlDataSourceSummaryPanel = ((SqlDataSourceWizardForm)base.ParentWizard).GetSummaryPanel();
					base.NextPanel = sqlDataSourceSummaryPanel;
				}
				sqlDataSourceSummaryPanel.SetQueries(this._dataConnection, query, query2, query3, query4);
				return true;
			}
			SqlDataSourceConfigureParametersPanel sqlDataSourceConfigureParametersPanel = base.NextPanel as SqlDataSourceConfigureParametersPanel;
			if (sqlDataSourceConfigureParametersPanel == null)
			{
				sqlDataSourceConfigureParametersPanel = ((SqlDataSourceWizardForm)base.ParentWizard).GetConfigureParametersPanel();
				base.NextPanel = sqlDataSourceConfigureParametersPanel;
				SqlDataSource sqlDataSource = (SqlDataSource)this._sqlDataSourceDesigner.Component;
				Parameter[] array = new Parameter[sqlDataSource.SelectParameters.Count];
				for (int i = 0; i < sqlDataSource.SelectParameters.Count; i++)
				{
					Parameter parameter2 = sqlDataSource.SelectParameters[i];
					Parameter parameter3 = (Parameter)((ICloneable)parameter2).Clone();
					this._sqlDataSourceDesigner.RegisterClone(parameter2, parameter3);
					array[i] = parameter3;
				}
				sqlDataSourceConfigureParametersPanel.InitializeParameters(array);
			}
			sqlDataSourceConfigureParametersPanel.SetQueries(this._dataConnection, query, query2, query3, query4);
			return true;
		}

		// Token: 0x06002C4D RID: 11341 RVA: 0x000F8F5C File Offset: 0x000F7F5C
		public override void OnPrevious()
		{
		}

		// Token: 0x06002C4E RID: 11342 RVA: 0x000F8F5E File Offset: 0x000F7F5E
		private void OnSelectCommandChanged(object sender, EventArgs e)
		{
			this.UpdateEnabledState();
		}

		// Token: 0x06002C4F RID: 11343 RVA: 0x000F8F66 File Offset: 0x000F7F66
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			if (base.Visible)
			{
				this.UpdateEnabledState();
			}
		}

		// Token: 0x06002C50 RID: 11344 RVA: 0x000F8F7D File Offset: 0x000F7F7D
		public void ResetUI()
		{
		}

		// Token: 0x06002C51 RID: 11345 RVA: 0x000F8F80 File Offset: 0x000F7F80
		public void SetQueries(DesignerDataConnection dataConnection, SqlDataSourceQuery selectQuery, SqlDataSourceQuery insertQuery, SqlDataSourceQuery updateQuery, SqlDataSourceQuery deleteQuery)
		{
			if (!SqlDataSourceDesigner.ConnectionsEqual(this._dataConnection, dataConnection))
			{
				this._dataConnection = dataConnection;
				Cursor cursor = Cursor.Current;
				ArrayList arrayList = null;
				try
				{
					Cursor.Current = Cursors.WaitCursor;
					IDataEnvironment dataEnvironment = (IDataEnvironment)this._sqlDataSourceDesigner.Component.Site.GetService(typeof(IDataEnvironment));
					if (dataEnvironment != null)
					{
						IDesignerDataSchema connectionSchema = dataEnvironment.GetConnectionSchema(this._dataConnection);
						if (connectionSchema != null && connectionSchema.SupportsSchemaClass(DesignerDataSchemaClass.StoredProcedures))
						{
							ICollection schemaItems = connectionSchema.GetSchemaItems(DesignerDataSchemaClass.StoredProcedures);
							if (schemaItems != null && schemaItems.Count > 0)
							{
								arrayList = new ArrayList();
								foreach (object obj in schemaItems)
								{
									DesignerDataStoredProcedure designerDataStoredProcedure = (DesignerDataStoredProcedure)obj;
									if (!designerDataStoredProcedure.Name.ToLowerInvariant().StartsWith("AspNet_".ToLowerInvariant(), StringComparison.Ordinal))
									{
										arrayList.Add(designerDataStoredProcedure);
									}
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					UIServiceHelper.ShowError(base.ServiceProvider, ex, SR.GetString("SqlDataSourceConnectionPanel_CouldNotGetConnectionSchema"));
				}
				finally
				{
					Cursor.Current = cursor;
				}
				this._selectCommandEditor.SetConnection(this._dataConnection);
				this._selectCommandEditor.SetStoredProcedures(arrayList);
				this._insertCommandEditor.SetConnection(this._dataConnection);
				this._insertCommandEditor.SetStoredProcedures(arrayList);
				this._updateCommandEditor.SetConnection(this._dataConnection);
				this._updateCommandEditor.SetStoredProcedures(arrayList);
				this._deleteCommandEditor.SetConnection(this._dataConnection);
				this._deleteCommandEditor.SetStoredProcedures(arrayList);
				this._selectCommandEditor.SetQuery(selectQuery);
				this._insertCommandEditor.SetQuery(insertQuery);
				this._updateCommandEditor.SetQuery(updateQuery);
				this._deleteCommandEditor.SetQuery(deleteQuery);
			}
		}

		// Token: 0x06002C52 RID: 11346 RVA: 0x000F9180 File Offset: 0x000F8180
		private void UpdateEnabledState()
		{
			bool hasQuery = this._selectCommandEditor.HasQuery;
			base.ParentWizard.NextButton.Enabled = hasQuery;
			base.ParentWizard.FinishButton.Enabled = false;
		}

		// Token: 0x04001E35 RID: 7733
		private SqlDataSourceDesigner _sqlDataSourceDesigner;

		// Token: 0x04001E36 RID: 7734
		private DesignerDataConnection _dataConnection;
	}
}
