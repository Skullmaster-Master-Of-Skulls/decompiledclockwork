using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design.Data;
using System.Data.Common;
using System.Design;
using System.Drawing;
using System.Globalization;
using System.Web.UI.Design.Util;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace System.Web.UI.Design.WebControls
{
	// Token: 0x0200010A RID: 266
	internal partial class SqlDataSourceConfigureSelectPanel : WizardPanel
	{
		// Token: 0x06000979 RID: 2425 RVA: 0x00037AD2 File Offset: 0x00035CD2
		public SqlDataSourceConfigureSelectPanel(SqlDataSourceDesigner sqlDataSourceDesigner)
		{
			this._sqlDataSourceDesigner = sqlDataSourceDesigner;
			this.InitializeComponent();
			this.InitializeUI();
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x00037AF4 File Offset: 0x00035CF4
		private static string GetOldValuesFormatString(SqlDataSource sqlDataSource, bool adjustForOptimisticConcurrency)
		{
			string text2;
			try
			{
				string text = string.Format(CultureInfo.InvariantCulture, sqlDataSource.OldValuesParameterFormatString, new object[] { "test" });
				if (string.Equals(text, sqlDataSource.OldValuesParameterFormatString, StringComparison.Ordinal))
				{
					text2 = (adjustForOptimisticConcurrency ? "original_{0}" : "{0}");
				}
				else if (adjustForOptimisticConcurrency && string.Equals("test", text))
				{
					text2 = "original_{0}";
				}
				else
				{
					text2 = sqlDataSource.OldValuesParameterFormatString;
				}
			}
			catch
			{
				text2 = (adjustForOptimisticConcurrency ? "original_{0}" : "{0}");
			}
			return text2;
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x00038644 File Offset: 0x00036844
		private DesignerDataColumn GetColumnFromTable(DesignerDataTableBase designerDataTable, string columnName)
		{
			foreach (object obj in designerDataTable.Columns)
			{
				DesignerDataColumn designerDataColumn = (DesignerDataColumn)obj;
				if (designerDataColumn.Name == columnName)
				{
					return designerDataColumn;
				}
			}
			return null;
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x000386AC File Offset: 0x000368AC
		private void InitializeUI()
		{
			base.Caption = SR.GetString("SqlDataSourceConfigureSelectPanel_PanelCaption");
			this._retrieveDataLabel.Text = SR.GetString("SqlDataSourceConfigureSelectPanel_RetrieveDataLabel");
			this._tableRadioButton.Text = SR.GetString("SqlDataSourceConfigureSelectPanel_TableLabel");
			this._customSqlRadioButton.Text = SR.GetString("SqlDataSourceConfigureSelectPanel_CustomSqlLabel");
			this._previewLabel.Text = SR.GetString("SqlDataSource_General_PreviewLabel");
			this._tableNameLabel.Text = SR.GetString("SqlDataSourceConfigureSelectPanel_TableNameLabel");
			this._addSortButton.Text = SR.GetString("SqlDataSourceConfigureSelectPanel_SortButton");
			this._addFilterButton.Text = SR.GetString("SqlDataSourceConfigureSelectPanel_FilterLabel");
			this._selectDistinctCheckBox.Text = SR.GetString("SqlDataSourceConfigureSelectPanel_SelectDistinctLabel");
			this._advancedOptionsButton.Text = SR.GetString("SqlDataSourceConfigureSelectPanel_AdvancedOptions");
			this._fieldsLabel.Text = SR.GetString("SqlDataSourceConfigureSelectPanel_FieldsLabel");
			this._tableRadioButton.AccessibleDescription = this._retrieveDataLabel.Text;
			this._tableRadioButton.AccessibleName = this._tableRadioButton.Text;
			this._customSqlRadioButton.AccessibleDescription = this._retrieveDataLabel.Text;
			this._customSqlRadioButton.AccessibleName = this._customSqlRadioButton.Text;
			this.UpdateFonts();
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x000387FC File Offset: 0x000369FC
		private bool LoadTableQueryState(Hashtable tableQueryState)
		{
			SqlDataSource sqlDataSource = this._sqlDataSourceDesigner.Component as SqlDataSource;
			int num = (int)tableQueryState["Conn_ConnectionStringHash"];
			string text = (string)tableQueryState["Conn_ProviderName"];
			if (num != this._dataConnection.ConnectionString.GetHashCode() || text != this._dataConnection.ProviderName)
			{
				return false;
			}
			int num2 = (int)tableQueryState["Generate_Mode"];
			string text2 = (string)tableQueryState["Table_Name"];
			SqlDataSourceConfigureSelectPanel.TableItem tableItem = null;
			foreach (object obj in this._tablesComboBox.Items)
			{
				SqlDataSourceConfigureSelectPanel.TableItem tableItem2 = (SqlDataSourceConfigureSelectPanel.TableItem)obj;
				if (tableItem2.DesignerDataTable.Name == text2)
				{
					tableItem = tableItem2;
					break;
				}
			}
			if (tableItem == null)
			{
				return false;
			}
			DesignerDataTableBase designerDataTable = tableItem.DesignerDataTable;
			int num3 = (int)tableQueryState["Fields_Count"];
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < num3; i++)
			{
				string text3 = (string)tableQueryState["Fields_FieldName" + i.ToString(CultureInfo.InvariantCulture)];
				DesignerDataColumn columnFromTable = this.GetColumnFromTable(designerDataTable, text3);
				if (columnFromTable == null)
				{
					return false;
				}
				arrayList.Add(columnFromTable);
			}
			bool flag = (bool)tableQueryState["AsteriskField"];
			bool flag2 = (bool)tableQueryState["Distinct"];
			List<Parameter> list = new List<Parameter>();
			foreach (object obj2 in sqlDataSource.SelectParameters)
			{
				ICloneable cloneable = (ICloneable)obj2;
				list.Add((Parameter)cloneable.Clone());
			}
			DbProviderFactory dbProviderFactory = SqlDataSourceDesigner.GetDbProviderFactory(this._dataConnection.ProviderName);
			bool flag3 = SqlDataSourceDesigner.SupportsNamedParameters(dbProviderFactory);
			int num4 = (int)tableQueryState["Filters_Count"];
			ArrayList arrayList2 = new ArrayList();
			for (int j = 0; j < num4; j++)
			{
				string text4 = (string)tableQueryState["Filters_FieldName" + j.ToString(CultureInfo.InvariantCulture)];
				string text5 = (string)tableQueryState["Filters_OperatorFormat" + j.ToString(CultureInfo.InvariantCulture)];
				bool flag4 = (bool)tableQueryState["Filters_IsBinary" + j.ToString(CultureInfo.InvariantCulture)];
				string text6 = (string)tableQueryState["Filters_Value" + j.ToString(CultureInfo.InvariantCulture)];
				string text7 = (string)tableQueryState["Filters_ParameterName" + j.ToString(CultureInfo.InvariantCulture)];
				DesignerDataColumn columnFromTable2 = this.GetColumnFromTable(designerDataTable, text4);
				if (columnFromTable2 == null)
				{
					return false;
				}
				Parameter parameter = null;
				if (text7 != null)
				{
					if (flag3)
					{
						foreach (Parameter parameter2 in list)
						{
							if (parameter2.Name == text7)
							{
								parameter = parameter2;
								break;
							}
						}
						if (parameter != null)
						{
							list.Remove(parameter);
						}
						else
						{
							parameter = new Parameter(text7);
						}
					}
					else if (list.Count > 0)
					{
						parameter = list[0];
						list.RemoveAt(0);
					}
					else
					{
						parameter = new Parameter(text7);
					}
				}
				arrayList2.Add(new SqlDataSourceFilterClause(this._dataConnection, designerDataTable, columnFromTable2, text5, flag4, text6, parameter));
			}
			int num5 = (int)tableQueryState["Orders_Count"];
			ArrayList arrayList3 = new ArrayList();
			for (int k = 0; k < num5; k++)
			{
				string text8 = (string)tableQueryState["Orders_FieldName" + k.ToString(CultureInfo.InvariantCulture)];
				bool flag5 = (bool)tableQueryState["Orders_IsDescending" + k.ToString(CultureInfo.InvariantCulture)];
				DesignerDataColumn columnFromTable3 = this.GetColumnFromTable(designerDataTable, text8);
				if (columnFromTable3 == null)
				{
					return false;
				}
				arrayList3.Add(new SqlDataSourceOrderClause(this._dataConnection, designerDataTable, columnFromTable3, flag5));
			}
			SqlDataSourceTableQuery sqlDataSourceTableQuery = new SqlDataSourceTableQuery(this._dataConnection, designerDataTable);
			foreach (object obj3 in arrayList)
			{
				DesignerDataColumn designerDataColumn = (DesignerDataColumn)obj3;
				sqlDataSourceTableQuery.Fields.Add(designerDataColumn);
			}
			sqlDataSourceTableQuery.AsteriskField = flag;
			sqlDataSourceTableQuery.Distinct = flag2;
			foreach (object obj4 in arrayList2)
			{
				SqlDataSourceFilterClause sqlDataSourceFilterClause = (SqlDataSourceFilterClause)obj4;
				sqlDataSourceTableQuery.FilterClauses.Add(sqlDataSourceFilterClause);
			}
			foreach (object obj5 in arrayList3)
			{
				SqlDataSourceOrderClause sqlDataSourceOrderClause = (SqlDataSourceOrderClause)obj5;
				sqlDataSourceTableQuery.OrderClauses.Add(sqlDataSourceOrderClause);
			}
			bool flag6 = num2 == 2;
			string oldValuesFormatString = SqlDataSourceConfigureSelectPanel.GetOldValuesFormatString(sqlDataSource, false);
			SqlDataSourceQuery selectQuery = sqlDataSourceTableQuery.GetSelectQuery();
			SqlDataSourceQuery insertQuery = sqlDataSourceTableQuery.GetInsertQuery();
			SqlDataSourceQuery updateQuery = sqlDataSourceTableQuery.GetUpdateQuery(oldValuesFormatString, flag6);
			SqlDataSourceQuery deleteQuery = sqlDataSourceTableQuery.GetDeleteQuery(oldValuesFormatString, flag6);
			if (selectQuery != null && sqlDataSource.SelectCommand != selectQuery.Command)
			{
				return false;
			}
			if (insertQuery != null && sqlDataSource.InsertCommand.Trim().Length > 0 && sqlDataSource.InsertCommand != insertQuery.Command)
			{
				return false;
			}
			if (updateQuery != null && sqlDataSource.UpdateCommand.Trim().Length > 0 && sqlDataSource.UpdateCommand != updateQuery.Command)
			{
				return false;
			}
			if (deleteQuery != null && sqlDataSource.DeleteCommand.Trim().Length > 0 && sqlDataSource.DeleteCommand != deleteQuery.Command)
			{
				return false;
			}
			this._tableQuery = new SqlDataSourceTableQuery(this._dataConnection, designerDataTable);
			this._tablesComboBox.SelectedItem = tableItem;
			ArrayList arrayList4 = new ArrayList();
			foreach (object obj6 in arrayList)
			{
				DesignerDataColumn designerDataColumn2 = (DesignerDataColumn)obj6;
				foreach (object obj7 in this._fieldsCheckedListBox.Items)
				{
					SqlDataSourceConfigureSelectPanel.ColumnItem columnItem = (SqlDataSourceConfigureSelectPanel.ColumnItem)obj7;
					if (columnItem.DesignerDataColumn == designerDataColumn2)
					{
						arrayList4.Add(this._fieldsCheckedListBox.Items.IndexOf(columnItem));
					}
				}
			}
			foreach (object obj8 in arrayList4)
			{
				int num6 = (int)obj8;
				this._fieldsCheckedListBox.SetItemChecked(num6, true);
			}
			if (flag)
			{
				this._fieldsCheckedListBox.SetItemChecked(0, true);
			}
			this._selectDistinctCheckBox.Checked = flag2;
			this._generateMode = num2;
			foreach (object obj9 in arrayList2)
			{
				SqlDataSourceFilterClause sqlDataSourceFilterClause2 = (SqlDataSourceFilterClause)obj9;
				this._tableQuery.FilterClauses.Add(sqlDataSourceFilterClause2);
			}
			foreach (object obj10 in arrayList3)
			{
				SqlDataSourceOrderClause sqlDataSourceOrderClause2 = (SqlDataSourceOrderClause)obj10;
				this._tableQuery.OrderClauses.Add(sqlDataSourceOrderClause2);
			}
			return true;
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x00039060 File Offset: 0x00037260
		private void OnAddFilterButtonClick(object sender, EventArgs e)
		{
			SqlDataSourceConfigureFilterForm sqlDataSourceConfigureFilterForm = new SqlDataSourceConfigureFilterForm(this._sqlDataSourceDesigner, this._tableQuery);
			DialogResult dialogResult = UIServiceHelper.ShowDialog(this._sqlDataSourceDesigner.Component.Site, sqlDataSourceConfigureFilterForm);
			if (dialogResult == DialogResult.OK)
			{
				this._tableQuery.FilterClauses.Clear();
				foreach (SqlDataSourceFilterClause sqlDataSourceFilterClause in sqlDataSourceConfigureFilterForm.FilterClauses)
				{
					this._tableQuery.FilterClauses.Add(sqlDataSourceFilterClause);
				}
				this.UpdatePreview();
			}
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x000390FC File Offset: 0x000372FC
		private void OnAddSortButtonClick(object sender, EventArgs e)
		{
			SqlDataSourceConfigureSortForm sqlDataSourceConfigureSortForm = new SqlDataSourceConfigureSortForm(this._sqlDataSourceDesigner, this._tableQuery);
			DialogResult dialogResult = UIServiceHelper.ShowDialog(this._sqlDataSourceDesigner.Component.Site, sqlDataSourceConfigureSortForm);
			if (dialogResult == DialogResult.OK)
			{
				this._tableQuery.OrderClauses.Clear();
				foreach (SqlDataSourceOrderClause sqlDataSourceOrderClause in sqlDataSourceConfigureSortForm.OrderClauses)
				{
					this._tableQuery.OrderClauses.Add(sqlDataSourceOrderClause);
				}
				this.UpdatePreview();
			}
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x00039198 File Offset: 0x00037398
		private void OnAdvancedOptionsButtonClick(object sender, EventArgs e)
		{
			SqlDataSourceAdvancedOptionsForm sqlDataSourceAdvancedOptionsForm = new SqlDataSourceAdvancedOptionsForm(base.ServiceProvider);
			sqlDataSourceAdvancedOptionsForm.SetAllowAutogenerate(this._tableQuery.IsPrimaryKeySelected() && !this._selectDistinctCheckBox.Checked);
			sqlDataSourceAdvancedOptionsForm.GenerateStatements = this._generateMode > 0;
			sqlDataSourceAdvancedOptionsForm.OptimisticConcurrency = this._generateMode == 2;
			if (this._dataConnection.ProviderName == "System.Data.SqlServerCe.4.0")
			{
				sqlDataSourceAdvancedOptionsForm.OptimisticConcurrencySupported = false;
			}
			DialogResult dialogResult = UIServiceHelper.ShowDialog(base.ServiceProvider, sqlDataSourceAdvancedOptionsForm);
			if (dialogResult == DialogResult.OK)
			{
				this._generateMode = 0;
				if (sqlDataSourceAdvancedOptionsForm.GenerateStatements)
				{
					if (sqlDataSourceAdvancedOptionsForm.OptimisticConcurrency)
					{
						this._generateMode = 2;
						return;
					}
					this._generateMode = 1;
				}
			}
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x00039248 File Offset: 0x00037448
		protected internal override void OnComplete()
		{
			if (!this._tableRadioButton.Checked)
			{
				this._sqlDataSourceDesigner.TableQueryState = null;
				return;
			}
			this._sqlDataSourceDesigner.TableQueryState = this.SaveTableQueryState();
			SqlDataSource sqlDataSource = (SqlDataSource)this._sqlDataSourceDesigner.Component;
			bool flag = this._generateMode == 2;
			sqlDataSource.OldValuesParameterFormatString = SqlDataSourceConfigureSelectPanel.GetOldValuesFormatString(sqlDataSource, flag);
			if (flag)
			{
				sqlDataSource.ConflictDetection = ConflictOptions.CompareAllValues;
				return;
			}
			sqlDataSource.ConflictDetection = ConflictOptions.OverwriteChanges;
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x000392BA File Offset: 0x000374BA
		private void OnCustomSqlRadioButtonCheckedChanged(object sender, EventArgs e)
		{
			this.UpdateEnabledUI();
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x000392C4 File Offset: 0x000374C4
		private void OnFieldsCheckedListBoxItemCheck(object sender, ItemCheckEventArgs e)
		{
			if (this._ignoreFieldCheckChanges)
			{
				return;
			}
			this.UpdateEnabledUI();
			base.ParentWizard.NextButton.Enabled = e.NewValue != CheckState.Unchecked || this._fieldsCheckedListBox.CheckedItems.Count != 1;
			if (e.Index == 0 && e.NewValue == CheckState.Checked)
			{
				this._tableQuery.AsteriskField = true;
				this._ignoreFieldCheckChanges = true;
				for (int i = 1; i < this._fieldsCheckedListBox.Items.Count; i++)
				{
					this._fieldsCheckedListBox.SetItemChecked(i, false);
				}
				this._ignoreFieldCheckChanges = false;
			}
			else
			{
				this._tableQuery.AsteriskField = false;
				this._ignoreFieldCheckChanges = true;
				this._fieldsCheckedListBox.SetItemChecked(0, false);
				if (e.Index > 0)
				{
					if (e.NewValue == CheckState.Checked)
					{
						this._tableQuery.Fields.Add(((SqlDataSourceConfigureSelectPanel.ColumnItem)this._fieldsCheckedListBox.Items[e.Index]).DesignerDataColumn);
					}
					else
					{
						this._tableQuery.Fields.Remove(((SqlDataSourceConfigureSelectPanel.ColumnItem)this._fieldsCheckedListBox.Items[e.Index]).DesignerDataColumn);
					}
				}
				this._ignoreFieldCheckChanges = false;
			}
			if (!this._tableQuery.IsPrimaryKeySelected() || this._selectDistinctCheckBox.Checked)
			{
				this._generateMode = 0;
			}
			this.UpdatePreview();
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x0003942C File Offset: 0x0003762C
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.UpdateFonts();
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x0003943C File Offset: 0x0003763C
		public override bool OnNext()
		{
			if (this._tableRadioButton.Checked)
			{
				SqlDataSourceQuery sqlDataSourceQuery = this._tableQuery.GetSelectQuery();
				if (sqlDataSourceQuery == null)
				{
					sqlDataSourceQuery = new SqlDataSourceQuery(string.Empty, SqlDataSourceCommandType.Text, new Parameter[0]);
				}
				SqlDataSourceQuery sqlDataSourceQuery2;
				SqlDataSourceQuery sqlDataSourceQuery3;
				SqlDataSourceQuery sqlDataSourceQuery4;
				if (this._generateMode > 0)
				{
					SqlDataSource sqlDataSource = (SqlDataSource)this._sqlDataSourceDesigner.Component;
					bool flag = this._generateMode == 2;
					string oldValuesFormatString = SqlDataSourceConfigureSelectPanel.GetOldValuesFormatString(sqlDataSource, flag);
					sqlDataSourceQuery2 = this._tableQuery.GetInsertQuery();
					if (sqlDataSourceQuery2 == null)
					{
						sqlDataSourceQuery2 = new SqlDataSourceQuery(string.Empty, SqlDataSourceCommandType.Text, new Parameter[0]);
					}
					sqlDataSourceQuery3 = this._tableQuery.GetUpdateQuery(oldValuesFormatString, flag);
					if (sqlDataSourceQuery3 == null)
					{
						sqlDataSourceQuery3 = new SqlDataSourceQuery(string.Empty, SqlDataSourceCommandType.Text, new Parameter[0]);
					}
					sqlDataSourceQuery4 = this._tableQuery.GetDeleteQuery(oldValuesFormatString, flag);
					if (sqlDataSourceQuery4 == null)
					{
						sqlDataSourceQuery4 = new SqlDataSourceQuery(string.Empty, SqlDataSourceCommandType.Text, new Parameter[0]);
					}
				}
				else
				{
					sqlDataSourceQuery2 = new SqlDataSourceQuery(string.Empty, SqlDataSourceCommandType.Text, new Parameter[0]);
					sqlDataSourceQuery3 = new SqlDataSourceQuery(string.Empty, SqlDataSourceCommandType.Text, new Parameter[0]);
					sqlDataSourceQuery4 = new SqlDataSourceQuery(string.Empty, SqlDataSourceCommandType.Text, new Parameter[0]);
				}
				SqlDataSourceSummaryPanel sqlDataSourceSummaryPanel = base.NextPanel as SqlDataSourceSummaryPanel;
				if (sqlDataSourceSummaryPanel == null)
				{
					sqlDataSourceSummaryPanel = ((SqlDataSourceWizardForm)base.ParentWizard).GetSummaryPanel();
					base.NextPanel = sqlDataSourceSummaryPanel;
				}
				sqlDataSourceSummaryPanel.SetQueries(this._dataConnection, sqlDataSourceQuery, sqlDataSourceQuery2, sqlDataSourceQuery3, sqlDataSourceQuery4);
				return true;
			}
			SqlDataSourceCustomCommandPanel sqlDataSourceCustomCommandPanel = base.NextPanel as SqlDataSourceCustomCommandPanel;
			if (sqlDataSourceCustomCommandPanel == null)
			{
				sqlDataSourceCustomCommandPanel = ((SqlDataSourceWizardForm)base.ParentWizard).GetCustomCommandPanel();
				base.NextPanel = sqlDataSourceCustomCommandPanel;
			}
			SqlDataSource sqlDataSource2 = (SqlDataSource)this._sqlDataSourceDesigner.Component;
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			ArrayList arrayList3 = new ArrayList();
			ArrayList arrayList4 = new ArrayList();
			this._sqlDataSourceDesigner.CopyList(sqlDataSource2.SelectParameters, arrayList);
			this._sqlDataSourceDesigner.CopyList(sqlDataSource2.InsertParameters, arrayList2);
			this._sqlDataSourceDesigner.CopyList(sqlDataSource2.UpdateParameters, arrayList3);
			this._sqlDataSourceDesigner.CopyList(sqlDataSource2.DeleteParameters, arrayList4);
			sqlDataSourceCustomCommandPanel.SetQueries(this._dataConnection, new SqlDataSourceQuery(sqlDataSource2.SelectCommand, sqlDataSource2.SelectCommandType, arrayList), new SqlDataSourceQuery(sqlDataSource2.InsertCommand, sqlDataSource2.InsertCommandType, arrayList2), new SqlDataSourceQuery(sqlDataSource2.UpdateCommand, sqlDataSource2.UpdateCommandType, arrayList3), new SqlDataSourceQuery(sqlDataSource2.DeleteCommand, sqlDataSource2.DeleteCommandType, arrayList4));
			return true;
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x00003937 File Offset: 0x00001B37
		public override void OnPrevious()
		{
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x0003969A File Offset: 0x0003789A
		private void OnSelectDistinctCheckBoxCheckedChanged(object sender, EventArgs e)
		{
			this._tableQuery.Distinct = this._selectDistinctCheckBox.Checked;
			if (!this._tableQuery.IsPrimaryKeySelected() || this._selectDistinctCheckBox.Checked)
			{
				this._generateMode = 0;
			}
			this.UpdatePreview();
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x000392BA File Offset: 0x000374BA
		private void OnTableRadioButtonCheckedChanged(object sender, EventArgs e)
		{
			this.UpdateEnabledUI();
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x000396DC File Offset: 0x000378DC
		private void OnTablesComboBoxSelectedIndexChanged(object sender, EventArgs e)
		{
			SqlDataSourceConfigureSelectPanel.TableItem tableItem = this._tablesComboBox.SelectedItem as SqlDataSourceConfigureSelectPanel.TableItem;
			if (tableItem != null && this._previousTable == tableItem)
			{
				return;
			}
			Cursor cursor = Cursor.Current;
			this._fieldsCheckedListBox.Items.Clear();
			this._selectDistinctCheckBox.Checked = false;
			this._generateMode = 0;
			try
			{
				Cursor.Current = Cursors.WaitCursor;
				if (tableItem != null)
				{
					ICollection columns = tableItem.DesignerDataTable.Columns;
					this._tableQuery = new SqlDataSourceTableQuery(this._dataConnection, tableItem.DesignerDataTable);
					this._fieldsCheckedListBox.Items.Add(new SqlDataSourceConfigureSelectPanel.ColumnItem());
					foreach (object obj in columns)
					{
						DesignerDataColumn designerDataColumn = (DesignerDataColumn)obj;
						this._fieldsCheckedListBox.Items.Add(new SqlDataSourceConfigureSelectPanel.ColumnItem(designerDataColumn));
					}
					this._tableQuery.AsteriskField = true;
					this._fieldsCheckedListBox.SetItemChecked(0, true);
				}
				else
				{
					this._tableQuery = null;
				}
				this._previousTable = tableItem;
			}
			catch (Exception ex)
			{
				UIServiceHelper.ShowError(base.ServiceProvider, ex, SR.GetString("SqlDataSourceConfigureSelectPanel_CouldNotGetTableSchema"));
			}
			finally
			{
				UIHelper.UpdateFieldsCheckedListBoxColumnWidth(this._fieldsCheckedListBox);
				this.UpdateEnabledUI();
				this.UpdatePreview();
				Cursor.Current = cursor;
			}
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x00039854 File Offset: 0x00037A54
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			if (base.Visible)
			{
				base.ParentWizard.FinishButton.Enabled = false;
				DesignerDataConnection designerDataConnection = ((SqlDataSourceWizardForm)base.ParentWizard).DesignerDataConnection;
				if (!SqlDataSourceDesigner.ConnectionsEqual(this._dataConnection, designerDataConnection))
				{
					this._dataConnection = designerDataConnection;
					this._requiresRefresh = true;
				}
				if (this._requiresRefresh)
				{
					Cursor cursor = Cursor.Current;
					try
					{
						Cursor.Current = Cursors.WaitCursor;
						this._tablesComboBox.SelectedIndex = -1;
						this._tablesComboBox.Items.Clear();
						IDataEnvironment dataEnvironment = ((SqlDataSourceWizardForm)base.ParentWizard).DataEnvironment;
						IDesignerDataSchema designerDataSchema = null;
						if (this._dataConnection != null)
						{
							designerDataSchema = dataEnvironment.GetConnectionSchema(this._dataConnection);
						}
						if (designerDataSchema != null)
						{
							List<SqlDataSourceConfigureSelectPanel.TableItem> list = new List<SqlDataSourceConfigureSelectPanel.TableItem>();
							if (designerDataSchema.SupportsSchemaClass(DesignerDataSchemaClass.Tables))
							{
								ICollection schemaItems = designerDataSchema.GetSchemaItems(DesignerDataSchemaClass.Tables);
								if (schemaItems != null)
								{
									foreach (object obj in schemaItems)
									{
										DesignerDataTable designerDataTable = (DesignerDataTable)obj;
										if (!designerDataTable.Name.ToLowerInvariant().StartsWith("AspNet_".ToLowerInvariant(), StringComparison.Ordinal))
										{
											list.Add(new SqlDataSourceConfigureSelectPanel.TableItem(designerDataTable));
										}
									}
								}
							}
							if (designerDataSchema.SupportsSchemaClass(DesignerDataSchemaClass.Views))
							{
								ICollection schemaItems2 = designerDataSchema.GetSchemaItems(DesignerDataSchemaClass.Views);
								if (schemaItems2 != null)
								{
									foreach (object obj2 in schemaItems2)
									{
										DesignerDataView designerDataView = (DesignerDataView)obj2;
										list.Add(new SqlDataSourceConfigureSelectPanel.TableItem(designerDataView));
									}
								}
							}
							list.Sort((SqlDataSourceConfigureSelectPanel.TableItem a, SqlDataSourceConfigureSelectPanel.TableItem b) => string.Compare(a.DesignerDataTable.Name, b.DesignerDataTable.Name, StringComparison.InvariantCultureIgnoreCase));
							ComboBox.ObjectCollection items = this._tablesComboBox.Items;
							object[] array = list.ToArray();
							items.AddRange(array);
							this._tablesComboBox.InvalidateDropDownWidth();
						}
						if (this._tablesComboBox.Items.Count > 0)
						{
							Hashtable tableQueryState = this._sqlDataSourceDesigner.TableQueryState;
							bool flag = false;
							if (tableQueryState != null)
							{
								flag = this.LoadTableQueryState(tableQueryState);
							}
							if (!flag)
							{
								flag = this.LoadParsedSqlState();
							}
							if (!flag)
							{
								this._tablesComboBox.SelectedIndex = 0;
								SqlDataSource sqlDataSource = (SqlDataSource)this._sqlDataSourceDesigner.Component;
								bool flag2 = sqlDataSource.SelectCommand.Trim().Length > 0 || sqlDataSource.InsertCommand.Trim().Length > 0 || sqlDataSource.UpdateCommand.Trim().Length > 0 || sqlDataSource.DeleteCommand.Trim().Length > 0;
								this._tableRadioButton.Checked = !flag2;
								this._customSqlRadioButton.Checked = flag2;
							}
							else
							{
								this._tableRadioButton.Checked = true;
								this._customSqlRadioButton.Checked = false;
							}
							this._tableRadioButton.Enabled = true;
						}
						else
						{
							this._customSqlRadioButton.Checked = true;
							this._tableRadioButton.Enabled = false;
						}
						this.UpdatePreview();
					}
					finally
					{
						Cursor.Current = cursor;
					}
					this._requiresRefresh = false;
				}
				this.UpdateEnabledUI();
			}
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x00039BD0 File Offset: 0x00037DD0
		private bool LoadParsedSqlState()
		{
			SqlDataSource sqlDataSource = (SqlDataSource)this._sqlDataSourceDesigner.Component;
			string[] array = SqlDataSourceCommandParser.ParseSqlString(this._sqlDataSourceDesigner.SelectCommand);
			if (array == null)
			{
				return false;
			}
			bool flag = false;
			string lastIdentifierPart = SqlDataSourceCommandParser.GetLastIdentifierPart(array[array.Length - 1]);
			if (lastIdentifierPart == null)
			{
				return false;
			}
			List<string> list = new List<string>();
			for (int i = 0; i < array.Length - 1; i++)
			{
				string lastIdentifierPart2 = SqlDataSourceCommandParser.GetLastIdentifierPart(array[i]);
				if (lastIdentifierPart2 == null)
				{
					return false;
				}
				if (lastIdentifierPart2 == "*")
				{
					flag = true;
				}
				else
				{
					if (lastIdentifierPart2.Length == 0)
					{
						return false;
					}
					list.Add(lastIdentifierPart2);
				}
			}
			if (flag && list.Count != 0)
			{
				return false;
			}
			SqlDataSourceConfigureSelectPanel.TableItem tableItem = null;
			foreach (object obj in this._tablesComboBox.Items)
			{
				SqlDataSourceConfigureSelectPanel.TableItem tableItem2 = (SqlDataSourceConfigureSelectPanel.TableItem)obj;
				if (tableItem2.DesignerDataTable.Name == lastIdentifierPart)
				{
					tableItem = tableItem2;
					break;
				}
			}
			if (tableItem == null)
			{
				return false;
			}
			DesignerDataTableBase designerDataTable = tableItem.DesignerDataTable;
			List<DesignerDataColumn> list2 = new List<DesignerDataColumn>();
			foreach (string text in list)
			{
				DesignerDataColumn columnFromTable = this.GetColumnFromTable(designerDataTable, text);
				if (columnFromTable == null)
				{
					return false;
				}
				list2.Add(columnFromTable);
			}
			bool flag2 = sqlDataSource.DeleteCommand.Trim().Length > 0 || sqlDataSource.InsertCommand.Trim().Length > 0 || sqlDataSource.UpdateCommand.Trim().Length > 0;
			if (flag2)
			{
				SqlDataSourceTableQuery sqlDataSourceTableQuery = new SqlDataSourceTableQuery(this._dataConnection, designerDataTable);
				foreach (DesignerDataColumn designerDataColumn in list2)
				{
					sqlDataSourceTableQuery.Fields.Add(designerDataColumn);
				}
				sqlDataSourceTableQuery.AsteriskField = flag;
				SqlDataSourceQuery insertQuery = sqlDataSourceTableQuery.GetInsertQuery();
				string oldValuesFormatString = SqlDataSourceConfigureSelectPanel.GetOldValuesFormatString(sqlDataSource, false);
				SqlDataSourceQuery updateQuery = sqlDataSourceTableQuery.GetUpdateQuery(oldValuesFormatString, false);
				SqlDataSourceQuery deleteQuery = sqlDataSourceTableQuery.GetDeleteQuery(oldValuesFormatString, false);
				if (insertQuery != null && sqlDataSource.InsertCommand.Trim().Length > 0 && sqlDataSource.InsertCommand != insertQuery.Command)
				{
					return false;
				}
				if (updateQuery != null && sqlDataSource.UpdateCommand.Trim().Length > 0 && sqlDataSource.UpdateCommand != updateQuery.Command)
				{
					return false;
				}
				if (deleteQuery != null && sqlDataSource.DeleteCommand.Trim().Length > 0 && sqlDataSource.DeleteCommand != deleteQuery.Command)
				{
					return false;
				}
			}
			this._tableQuery = new SqlDataSourceTableQuery(this._dataConnection, designerDataTable);
			this._tablesComboBox.SelectedItem = tableItem;
			ArrayList arrayList = new ArrayList();
			foreach (DesignerDataColumn designerDataColumn2 in list2)
			{
				foreach (object obj2 in this._fieldsCheckedListBox.Items)
				{
					SqlDataSourceConfigureSelectPanel.ColumnItem columnItem = (SqlDataSourceConfigureSelectPanel.ColumnItem)obj2;
					if (columnItem.DesignerDataColumn == designerDataColumn2)
					{
						arrayList.Add(this._fieldsCheckedListBox.Items.IndexOf(columnItem));
					}
				}
			}
			foreach (object obj3 in arrayList)
			{
				int num = (int)obj3;
				this._fieldsCheckedListBox.SetItemChecked(num, true);
			}
			if (flag)
			{
				this._fieldsCheckedListBox.SetItemChecked(0, true);
			}
			this._generateMode = (flag2 ? 1 : 0);
			return true;
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x00039FF8 File Offset: 0x000381F8
		public void ResetUI()
		{
			this._tableRadioButton.Checked = true;
			this._customSqlRadioButton.Checked = false;
			this._generateMode = 0;
			this._tablesComboBox.Items.Clear();
			this._fieldsCheckedListBox.Items.Clear();
			this._requiresRefresh = true;
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x0003A04C File Offset: 0x0003824C
		private Hashtable SaveTableQueryState()
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("Conn_ConnectionStringHash", this._tableQuery.DesignerDataConnection.ConnectionString.GetHashCode());
			hashtable.Add("Conn_ProviderName", this._tableQuery.DesignerDataConnection.ProviderName);
			hashtable.Add("Generate_Mode", this._generateMode);
			hashtable.Add("Table_Name", this._tableQuery.DesignerDataTable.Name);
			hashtable.Add("Fields_Count", this._tableQuery.Fields.Count);
			for (int i = 0; i < this._tableQuery.Fields.Count; i++)
			{
				hashtable.Add("Fields_FieldName" + i.ToString(CultureInfo.InvariantCulture), this._tableQuery.Fields[i].Name);
			}
			hashtable.Add("AsteriskField", this._tableQuery.AsteriskField);
			hashtable.Add("Distinct", this._tableQuery.Distinct);
			hashtable.Add("Filters_Count", this._tableQuery.FilterClauses.Count);
			for (int j = 0; j < this._tableQuery.FilterClauses.Count; j++)
			{
				SqlDataSourceFilterClause sqlDataSourceFilterClause = this._tableQuery.FilterClauses[j];
				string text = j.ToString(CultureInfo.InvariantCulture);
				hashtable.Add("Filters_FieldName" + text, sqlDataSourceFilterClause.DesignerDataColumn.Name);
				hashtable.Add("Filters_OperatorFormat" + text, sqlDataSourceFilterClause.OperatorFormat);
				hashtable.Add("Filters_IsBinary" + text, sqlDataSourceFilterClause.IsBinary);
				hashtable.Add("Filters_Value" + text, sqlDataSourceFilterClause.Value);
				hashtable.Add("Filters_ParameterName" + text, (sqlDataSourceFilterClause.Parameter != null) ? sqlDataSourceFilterClause.Parameter.Name : null);
			}
			hashtable.Add("Orders_Count", this._tableQuery.OrderClauses.Count);
			for (int k = 0; k < this._tableQuery.OrderClauses.Count; k++)
			{
				hashtable.Add("Orders_FieldName" + k.ToString(CultureInfo.InvariantCulture), this._tableQuery.OrderClauses[k].DesignerDataColumn.Name);
				hashtable.Add("Orders_IsDescending" + k.ToString(CultureInfo.InvariantCulture), this._tableQuery.OrderClauses[k].IsDescending);
			}
			return hashtable;
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x0003A31C File Offset: 0x0003851C
		private void UpdateEnabledUI()
		{
			this._fieldChooserPanel.Enabled = this._tableRadioButton.Checked;
			if (this._customSqlRadioButton.Checked)
			{
				base.ParentWizard.NextButton.Enabled = true;
			}
			if (this._tableRadioButton.Checked)
			{
				base.ParentWizard.NextButton.Enabled = this._tablesComboBox.Items.Count > 0 && this._fieldsCheckedListBox.CheckedItems.Count > 0;
				bool flag = this._fieldsCheckedListBox.Items.Count > 0;
				this._fieldsLabel.Enabled = flag;
				this._fieldsCheckedListBox.Enabled = flag;
				this._selectDistinctCheckBox.Enabled = flag;
				this._addFilterButton.Enabled = flag;
				this._addSortButton.Enabled = flag;
				this._advancedOptionsButton.Enabled = flag;
				this._previewLabel.Enabled = flag;
				this._previewTextBox.Enabled = flag;
			}
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x0003A41C File Offset: 0x0003861C
		private void UpdateFonts()
		{
			Font font = new Font(this.Font, FontStyle.Bold);
			this._retrieveDataLabel.Font = font;
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x0003A444 File Offset: 0x00038644
		private void UpdatePreview()
		{
			if (this._tableQuery != null)
			{
				SqlDataSourceQuery selectQuery = this._tableQuery.GetSelectQuery();
				this._previewTextBox.Text = ((selectQuery == null) ? string.Empty : selectQuery.Command);
				return;
			}
			this._previewTextBox.Text = string.Empty;
		}

		// Token: 0x04000599 RID: 1433
		private const string CompareAllValuesFormatString = "original_{0}";

		// Token: 0x0400059A RID: 1434
		private const string OverwriteChangesFormatString = "{0}";

		// Token: 0x040005AB RID: 1451
		private bool _requiresRefresh = true;

		// Token: 0x040005AC RID: 1452
		private DesignerDataConnection _dataConnection;

		// Token: 0x040005AD RID: 1453
		private SqlDataSourceDesigner _sqlDataSourceDesigner;

		// Token: 0x040005AE RID: 1454
		private SqlDataSourceConfigureSelectPanel.TableItem _previousTable;

		// Token: 0x040005AF RID: 1455
		private bool _ignoreFieldCheckChanges;

		// Token: 0x040005B0 RID: 1456
		private SqlDataSourceTableQuery _tableQuery;

		// Token: 0x040005B1 RID: 1457
		private int _generateMode;

		// Token: 0x0200043C RID: 1084
		private sealed class ColumnItem
		{
			// Token: 0x060028EB RID: 10475 RVA: 0x0000362F File Offset: 0x0000182F
			public ColumnItem()
			{
			}

			// Token: 0x060028EC RID: 10476 RVA: 0x000F92FF File Offset: 0x000F74FF
			public ColumnItem(DesignerDataColumn designerDataColumn)
			{
				this._designerDataColumn = designerDataColumn;
			}

			// Token: 0x170008A3 RID: 2211
			// (get) Token: 0x060028ED RID: 10477 RVA: 0x000F930E File Offset: 0x000F750E
			public DesignerDataColumn DesignerDataColumn
			{
				get
				{
					return this._designerDataColumn;
				}
			}

			// Token: 0x060028EE RID: 10478 RVA: 0x000F9316 File Offset: 0x000F7516
			public override string ToString()
			{
				if (this._designerDataColumn != null)
				{
					return this._designerDataColumn.Name;
				}
				return "*";
			}

			// Token: 0x04001D0E RID: 7438
			private DesignerDataColumn _designerDataColumn;
		}

		// Token: 0x0200043D RID: 1085
		private sealed class TableItem
		{
			// Token: 0x060028EF RID: 10479 RVA: 0x000F9331 File Offset: 0x000F7531
			public TableItem(DesignerDataTableBase designerDataTable)
			{
				this._designerDataTable = designerDataTable;
			}

			// Token: 0x170008A4 RID: 2212
			// (get) Token: 0x060028F0 RID: 10480 RVA: 0x000F9340 File Offset: 0x000F7540
			public DesignerDataTableBase DesignerDataTable
			{
				get
				{
					return this._designerDataTable;
				}
			}

			// Token: 0x060028F1 RID: 10481 RVA: 0x000F9348 File Offset: 0x000F7548
			public override string ToString()
			{
				return this._designerDataTable.Name;
			}

			// Token: 0x04001D0F RID: 7439
			private DesignerDataTableBase _designerDataTable;
		}
	}
}
