using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design.Data;
using System.Data;
using System.Data.Common;
using System.Design;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Web.UI.Design.Util;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace System.Web.UI.Design.WebControls
{
	// Token: 0x020004C6 RID: 1222
	internal partial class SqlDataSourceCustomCommandEditor : UserControl
	{
		// Token: 0x06002C32 RID: 11314 RVA: 0x000F7A92 File Offset: 0x000F6A92
		public SqlDataSourceCustomCommandEditor()
		{
			this.InitializeComponent();
			this.InitializeUI();
		}

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x06002C33 RID: 11315 RVA: 0x000F7AA8 File Offset: 0x000F6AA8
		public bool HasQuery
		{
			get
			{
				if (this._sqlRadioButton.Checked)
				{
					return this._commandTextBox.Text.Trim().Length > 0;
				}
				SqlDataSourceCustomCommandEditor.StoredProcedureItem storedProcedureItem = this._storedProcedureComboBox.SelectedItem as SqlDataSourceCustomCommandEditor.StoredProcedureItem;
				return storedProcedureItem != null;
			}
		}

		// Token: 0x14000043 RID: 67
		// (add) Token: 0x06002C34 RID: 11316 RVA: 0x000F7AF3 File Offset: 0x000F6AF3
		// (remove) Token: 0x06002C35 RID: 11317 RVA: 0x000F7B06 File Offset: 0x000F6B06
		public event EventHandler CommandChanged
		{
			add
			{
				base.Events.AddHandler(SqlDataSourceCustomCommandEditor.EventCommandChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(SqlDataSourceCustomCommandEditor.EventCommandChanged, value);
			}
		}

		// Token: 0x06002C37 RID: 11319 RVA: 0x000F7F48 File Offset: 0x000F6F48
		public SqlDataSourceQuery GetQuery()
		{
			Cursor cursor = Cursor.Current;
			SqlDataSourceQuery sqlDataSourceQuery;
			try
			{
				Cursor.Current = Cursors.WaitCursor;
				if (this._sqlRadioButton.Checked)
				{
					if (this._commandTextBox.Text.Trim().Length > 0)
					{
						SqlDataSourceCommandType sqlDataSourceCommandType;
						if (string.Equals(this._commandTextBox.Text, this._originalCommand, StringComparison.OrdinalIgnoreCase))
						{
							sqlDataSourceCommandType = this._commandType;
						}
						else
						{
							sqlDataSourceCommandType = SqlDataSourceCommandType.Text;
						}
						DbProviderFactory dbProviderFactory = SqlDataSourceDesigner.GetDbProviderFactory(this._dataConnection.ProviderName);
						ICollection collection;
						if (this._editorMode == QueryBuilderMode.Select || SqlDataSourceDesigner.SupportsNamedParameters(dbProviderFactory))
						{
							Parameter[] array = this._sqlDataSourceDesigner.InferParameterNames(this._dataConnection, this._commandTextBox.Text, sqlDataSourceCommandType);
							if (array == null)
							{
								return null;
							}
							ArrayList arrayList = new ArrayList(array);
							collection = this.MergeParameters(this._parameters, arrayList, SqlDataSourceDesigner.SupportsNamedParameters(dbProviderFactory));
						}
						else
						{
							collection = this._parameters;
						}
						sqlDataSourceQuery = new SqlDataSourceQuery(this._commandTextBox.Text, sqlDataSourceCommandType, collection);
					}
					else
					{
						sqlDataSourceQuery = new SqlDataSourceQuery(string.Empty, SqlDataSourceCommandType.Text, new Parameter[0]);
					}
				}
				else
				{
					SqlDataSourceCustomCommandEditor.StoredProcedureItem storedProcedureItem = this._storedProcedureComboBox.SelectedItem as SqlDataSourceCustomCommandEditor.StoredProcedureItem;
					if (storedProcedureItem == null)
					{
						sqlDataSourceQuery = new SqlDataSourceQuery(string.Empty, SqlDataSourceCommandType.Text, new Parameter[0]);
					}
					else
					{
						ArrayList arrayList2 = new ArrayList();
						ICollection collection2 = null;
						try
						{
							collection2 = storedProcedureItem.DesignerDataStoredProcedure.Parameters;
						}
						catch (Exception ex)
						{
							UIServiceHelper.ShowError(this._sqlDataSourceDesigner.Component.Site, ex, SR.GetString("SqlDataSourceCustomCommandEditor_CouldNotGetStoredProcedureSchema"));
							return null;
						}
						DbProviderFactory dbProviderFactory = SqlDataSourceDesigner.GetDbProviderFactory(this._dataConnection.ProviderName);
						if (collection2 != null && collection2.Count > 0)
						{
							foreach (object obj in collection2)
							{
								DesignerDataParameter designerDataParameter = (DesignerDataParameter)obj;
								string text = SqlDataSourceDesigner.StripParameterPrefix(designerDataParameter.Name);
								Parameter parameter = SqlDataSourceDesigner.CreateParameter(dbProviderFactory, text, designerDataParameter.DataType);
								parameter.Direction = designerDataParameter.Direction;
								arrayList2.Add(parameter);
							}
						}
						ICollection collection3 = this.MergeParameters(this._parameters, arrayList2, SqlDataSourceDesigner.SupportsNamedParameters(dbProviderFactory));
						sqlDataSourceQuery = new SqlDataSourceQuery(storedProcedureItem.DesignerDataStoredProcedure.Name, SqlDataSourceCommandType.StoredProcedure, collection3);
					}
				}
			}
			finally
			{
				Cursor.Current = cursor;
			}
			return sqlDataSourceQuery;
		}

		// Token: 0x06002C38 RID: 11320 RVA: 0x000F81E0 File Offset: 0x000F71E0
		private void InitializeUI()
		{
			this._queryBuilderButton.Text = SR.GetString("SqlDataSourceCustomCommandEditor_QueryBuilderButton");
			this._sqlRadioButton.Text = SR.GetString("SqlDataSourceCustomCommandEditor_SqlLabel");
			this._storedProcedureRadioButton.Text = SR.GetString("SqlDataSourceCustomCommandEditor_StoredProcedureLabel");
		}

		// Token: 0x06002C39 RID: 11321 RVA: 0x000F822C File Offset: 0x000F722C
		private ICollection MergeParameters(ICollection originalParameters, ArrayList newParameters, bool useNamedParameters)
		{
			List<Parameter> list = new List<Parameter>();
			foreach (object obj in originalParameters)
			{
				Parameter parameter = (Parameter)obj;
				list.Add(parameter);
			}
			List<Parameter> list2 = new List<Parameter>();
			for (int i = 0; i < newParameters.Count; i++)
			{
				Parameter parameter2 = (Parameter)newParameters[i];
				Parameter parameter3 = null;
				foreach (Parameter parameter4 in list)
				{
					bool flag = (useNamedParameters ? (string.Equals(parameter4.Name, parameter2.Name, StringComparison.OrdinalIgnoreCase) && parameter4.Direction == parameter2.Direction) : (parameter4.Direction == parameter2.Direction));
					bool flag2 = parameter4.Direction == ParameterDirection.ReturnValue && parameter2.Direction == ParameterDirection.ReturnValue;
					if (flag || flag2)
					{
						parameter3 = parameter4;
						break;
					}
				}
				if (parameter3 != null)
				{
					list2.Add(parameter3);
					list.Remove(parameter3);
				}
				else if (parameter2.Direction == ParameterDirection.Input || parameter2.Direction == ParameterDirection.InputOutput)
				{
					list2.Add(parameter2);
				}
			}
			return list2;
		}

		// Token: 0x06002C3A RID: 11322 RVA: 0x000F8390 File Offset: 0x000F7390
		private void OnCommandChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[SqlDataSourceCustomCommandEditor.EventCommandChanged] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06002C3B RID: 11323 RVA: 0x000F83BE File Offset: 0x000F73BE
		private void OnCommandTextBoxTextChanged(object sender, EventArgs e)
		{
			this.OnCommandChanged(EventArgs.Empty);
		}

		// Token: 0x06002C3C RID: 11324 RVA: 0x000F83CC File Offset: 0x000F73CC
		private void OnQueryBuilderButtonClick(object sender, EventArgs e)
		{
			IServiceProvider site = this._sqlDataSourceDesigner.Component.Site;
			if (this._dataConnection.ConnectionString != null && this._dataConnection.ConnectionString.Trim().Length == 0)
			{
				UIServiceHelper.ShowError(site, SR.GetString("SqlDataSourceCustomCommandEditor_NoConnectionString"));
				return;
			}
			DesignerDataConnection designerDataConnection = this._dataConnection;
			if (string.IsNullOrEmpty(this._dataConnection.ProviderName))
			{
				designerDataConnection = new DesignerDataConnection(this._dataConnection.Name, "System.Data.SqlClient", this._dataConnection.ConnectionString, this._dataConnection.IsConfigured);
			}
			string text = this._dataEnvironment.BuildQuery(this, designerDataConnection, this._editorMode, this._commandTextBox.Text);
			if (text != null && text.Length > 0)
			{
				this._commandTextBox.Text = text;
				this._commandTextBox.Focus();
				this._commandTextBox.Select(0, 0);
			}
		}

		// Token: 0x06002C3D RID: 11325 RVA: 0x000F84B4 File Offset: 0x000F74B4
		private void OnSqlRadioButtonCheckedChanged(object sender, EventArgs e)
		{
			this.UpdateEnabledState();
		}

		// Token: 0x06002C3E RID: 11326 RVA: 0x000F84BC File Offset: 0x000F74BC
		private void OnStoredProcedureComboBoxSelectedIndexChanged(object sender, EventArgs e)
		{
			this.OnCommandChanged(EventArgs.Empty);
		}

		// Token: 0x06002C3F RID: 11327 RVA: 0x000F84CC File Offset: 0x000F74CC
		public void SetCommandData(SqlDataSourceDesigner sqlDataSourceDesigner, QueryBuilderMode editorMode)
		{
			this._sqlDataSourceDesigner = sqlDataSourceDesigner;
			this._editorMode = editorMode;
			this._queryBuilderButton.Enabled = false;
			IServiceProvider site = this._sqlDataSourceDesigner.Component.Site;
			if (site != null)
			{
				this._dataEnvironment = (IDataEnvironment)site.GetService(typeof(IDataEnvironment));
			}
		}

		// Token: 0x06002C40 RID: 11328 RVA: 0x000F8522 File Offset: 0x000F7522
		public void SetConnection(DesignerDataConnection dataConnection)
		{
			this._dataConnection = dataConnection;
		}

		// Token: 0x06002C41 RID: 11329 RVA: 0x000F852C File Offset: 0x000F752C
		public void SetQuery(SqlDataSourceQuery query)
		{
			this._storedProcedureComboBox.SelectedIndex = -1;
			if (this._storedProcedures != null)
			{
				foreach (object obj in this._storedProcedureComboBox.Items)
				{
					SqlDataSourceCustomCommandEditor.StoredProcedureItem storedProcedureItem = (SqlDataSourceCustomCommandEditor.StoredProcedureItem)obj;
					if (storedProcedureItem.DesignerDataStoredProcedure.Name == query.Command)
					{
						this._storedProcedureComboBox.SelectedItem = storedProcedureItem;
						break;
					}
				}
			}
			if (this._storedProcedureComboBox.SelectedIndex != -1)
			{
				this._sqlRadioButton.Checked = false;
				this._storedProcedureRadioButton.Checked = true;
			}
			else
			{
				this._sqlRadioButton.Checked = true;
				this._storedProcedureRadioButton.Checked = false;
				if (this._storedProcedureComboBox.Items.Count > 0)
				{
					this._storedProcedureComboBox.SelectedIndex = 0;
				}
			}
			if (!this._queryInitialized)
			{
				this._commandTextBox.Text = query.Command;
				this._originalCommand = query.Command;
				this._commandType = query.CommandType;
				this._parameters = query.Parameters;
				this._queryInitialized = true;
			}
			this.UpdateEnabledState();
		}

		// Token: 0x06002C42 RID: 11330 RVA: 0x000F8688 File Offset: 0x000F7688
		public void SetStoredProcedures(ICollection storedProcedures)
		{
			this._storedProcedures = storedProcedures;
			bool flag = this._storedProcedures != null && this._storedProcedures.Count > 0;
			this._storedProcedureRadioButton.Enabled = flag;
			this._storedProcedureComboBox.Items.Clear();
			if (flag)
			{
				List<SqlDataSourceCustomCommandEditor.StoredProcedureItem> list = new List<SqlDataSourceCustomCommandEditor.StoredProcedureItem>();
				foreach (object obj in this._storedProcedures)
				{
					DesignerDataStoredProcedure designerDataStoredProcedure = (DesignerDataStoredProcedure)obj;
					list.Add(new SqlDataSourceCustomCommandEditor.StoredProcedureItem(designerDataStoredProcedure));
				}
				list.Sort((SqlDataSourceCustomCommandEditor.StoredProcedureItem a, SqlDataSourceCustomCommandEditor.StoredProcedureItem b) => string.Compare(a.DesignerDataStoredProcedure.Name, b.DesignerDataStoredProcedure.Name, StringComparison.InvariantCultureIgnoreCase));
				this._storedProcedureComboBox.Items.AddRange(list.ToArray());
				this._storedProcedureComboBox.InvalidateDropDownWidth();
			}
		}

		// Token: 0x06002C43 RID: 11331 RVA: 0x000F8778 File Offset: 0x000F7778
		private void UpdateEnabledState()
		{
			bool @checked = this._sqlRadioButton.Checked;
			this._commandTextBox.Enabled = @checked;
			this._queryBuilderButton.Enabled = @checked;
			this._storedProcedureComboBox.Enabled = !@checked;
			this.OnCommandChanged(EventArgs.Empty);
		}

		// Token: 0x04001E18 RID: 7704
		private static readonly object EventCommandChanged = new object();

		// Token: 0x04001E20 RID: 7712
		private QueryBuilderMode _editorMode;

		// Token: 0x04001E21 RID: 7713
		private SqlDataSourceDesigner _sqlDataSourceDesigner;

		// Token: 0x04001E22 RID: 7714
		private DesignerDataConnection _dataConnection;

		// Token: 0x04001E23 RID: 7715
		private ICollection _storedProcedures;

		// Token: 0x04001E24 RID: 7716
		private IDataEnvironment _dataEnvironment;

		// Token: 0x04001E25 RID: 7717
		private ICollection _parameters;

		// Token: 0x04001E26 RID: 7718
		private string _originalCommand;

		// Token: 0x04001E27 RID: 7719
		private SqlDataSourceCommandType _commandType;

		// Token: 0x04001E28 RID: 7720
		private bool _queryInitialized;

		// Token: 0x04001E29 RID: 7721
		[CompilerGenerated]
		private static Comparison<SqlDataSourceCustomCommandEditor.StoredProcedureItem> <>9__CachedAnonymousMethodDelegate1;

		// Token: 0x020004C7 RID: 1223
		private sealed class StoredProcedureItem
		{
			// Token: 0x06002C46 RID: 11334 RVA: 0x000F87CF File Offset: 0x000F77CF
			public StoredProcedureItem(DesignerDataStoredProcedure designerDataStoredProcedure)
			{
				this._designerDataStoredProcedure = designerDataStoredProcedure;
			}

			// Token: 0x1700084D RID: 2125
			// (get) Token: 0x06002C47 RID: 11335 RVA: 0x000F87DE File Offset: 0x000F77DE
			public DesignerDataStoredProcedure DesignerDataStoredProcedure
			{
				get
				{
					return this._designerDataStoredProcedure;
				}
			}

			// Token: 0x06002C48 RID: 11336 RVA: 0x000F87E6 File Offset: 0x000F77E6
			public override string ToString()
			{
				return this._designerDataStoredProcedure.Name;
			}

			// Token: 0x04001E2A RID: 7722
			private DesignerDataStoredProcedure _designerDataStoredProcedure;
		}
	}
}
