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
	// Token: 0x0200010F RID: 271
	internal partial class SqlDataSourceCustomCommandPanel : WizardPanel
	{
		// Token: 0x060009BE RID: 2494 RVA: 0x0003C8EC File Offset: 0x0003AAEC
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

		// Token: 0x060009C0 RID: 2496 RVA: 0x0003CE76 File Offset: 0x0003B076
		private void InitializeUI()
		{
			this._helpLabel.Text = SR.GetString("SqlDataSourceCustomCommandPanel_HelpLabel");
			base.Caption = SR.GetString("SqlDataSourceCustomCommandPanel_PanelCaption");
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x0003CEA0 File Offset: 0x0003B0A0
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

		// Token: 0x060009C2 RID: 2498 RVA: 0x00003937 File Offset: 0x00001B37
		public override void OnPrevious()
		{
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x0003D054 File Offset: 0x0003B254
		private void OnSelectCommandChanged(object sender, EventArgs e)
		{
			this.UpdateEnabledState();
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x0003D05C File Offset: 0x0003B25C
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			if (base.Visible)
			{
				this.UpdateEnabledState();
			}
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x00003937 File Offset: 0x00001B37
		public void ResetUI()
		{
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x0003D074 File Offset: 0x0003B274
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

		// Token: 0x060009C7 RID: 2503 RVA: 0x0003D274 File Offset: 0x0003B474
		private void UpdateEnabledState()
		{
			bool hasQuery = this._selectCommandEditor.HasQuery;
			base.ParentWizard.NextButton.Enabled = hasQuery;
			base.ParentWizard.FinishButton.Enabled = false;
		}

		// Token: 0x040005E5 RID: 1509
		private SqlDataSourceDesigner _sqlDataSourceDesigner;

		// Token: 0x040005E6 RID: 1510
		private DesignerDataConnection _dataConnection;
	}
}
