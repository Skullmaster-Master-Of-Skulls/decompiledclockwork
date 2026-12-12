using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Holds properties specific for grouping mechanism such as performed action and
	/// reference to GridTableView where the action was performed.
	/// </summary>
	// Token: 0x0200110C RID: 4364
	public class GridGroupsChangingEventArgs : EventArgs
	{
		// Token: 0x0600B2A9 RID: 45737 RVA: 0x0026DC43 File Offset: 0x0026BE43
		public GridGroupsChangingEventArgs(GridTableView tableView, GridGroupByExpression expression, GridGroupsChangingAction action)
		{
			this._tableView = tableView;
			this._expression = expression;
			this._action = action;
		}

		// Token: 0x0600B2AA RID: 45738 RVA: 0x0026DC60 File Offset: 0x0026BE60
		public GridGroupsChangingEventArgs(GridTableView tableView, GridGroupByExpression expression, GridGroupByField sortedField)
		{
			this._tableView = tableView;
			this._expression = expression;
			this._action = GridGroupsChangingAction.ChangeSortOrder;
			this._sortedField = sortedField;
		}

		// Token: 0x0600B2AB RID: 45739 RVA: 0x0026DC84 File Offset: 0x0026BE84
		public GridGroupsChangingEventArgs(GridTableView tableView, GridGroupByExpression expression1, GridGroupByExpression expression2, GridGroupsChangingAction action)
		{
			this._tableView = tableView;
			this._expression = expression1;
			this._swapExpression = expression2;
			this._action = action;
		}

		/// <summary>
		///     Gets a reference to <see cref="T:Telerik.Web.UI.GridGroupsChangingAction" /> enumeration, which
		///     holds information about what action did fire the
		///     <see cref="E:Telerik.Web.UI.RadGrid.GroupsChanging" /> event.
		/// </summary>
		/// <example>
		/// 	<para>protected void RadGrid1_GroupsChanging(object source,
		///     Telerik.Web.UI.GridGroupsChangingEventArgs e)<br />
		///     {<br />
		///     if (e.Action == GridGroupsChangingAction.Group)</para>
		/// 	<para>{ ... }</para>
		/// </example>
		// Token: 0x170039DC RID: 14812
		// (get) Token: 0x0600B2AC RID: 45740 RVA: 0x0026DCA9 File Offset: 0x0026BEA9
		public GridGroupsChangingAction Action
		{
			get
			{
				return this._action;
			}
		}

		/// <summary>
		/// Gets a reference to the <strong>GridTableView</strong> object where the grouping
		/// is performed.
		/// </summary>
		/// <value>a reference to <strong>GridTableView</strong> object.</value>
		// Token: 0x170039DD RID: 14813
		// (get) Token: 0x0600B2AD RID: 45741 RVA: 0x0026DCB1 File Offset: 0x0026BEB1
		public GridTableView TableView
		{
			get
			{
				return this._tableView;
			}
		}

		/// <summary>
		///     Gets or sets the <see cref="T:Telerik.Web.UI.GridGroupByExpression" /> that will be used for
		///     grouping Telerik RadGrid.
		/// </summary>
		/// <example>
		/// 	<code lang="CS" title="CS">
		/// protected void RadGrid1_GroupsChanging(object source, Telerik.Web.UI.GridGroupsChangingEventArgs e) 
		/// {  
		///   if (e.Action == GridGroupsChangingAction.Group) 
		///   { 
		///    GridGroupByField countryGroupField = new GridGroupByField(); 
		///    countryGroupField.FieldName = "Country"; 
		///    GridGroupByField cityGroupField = new GridGroupByField(); 
		///    cityGroupField.FieldName = "City"; 
		///
		///    e.Expression.SelectFields.Clear(); 
		///    e.Expression.SelectFields.Add(countryGroupField); 
		///    e.Expression.SelectFields.Add(cityGroupField); 
		///
		///    e.Expression.GroupByFields.Clear(); 
		///    e.Expression.GroupByFields.Add(countryGroupField); 
		///    e.Expression.GroupByFields.Add(cityGroupField); 
		///    ...
		///   }
		/// }
		///     </code>
		/// 	<code lang="VB" title="VB">
		/// Protected Sub RadGrid1_GroupsChanging(ByVal source As Object, ByVal e As Telerik.Web.UI.GridGroupsChangingEventArgs)
		///  'Expression is added (by drag/grop on group panel)
		///   If (e.Action = GridGroupsChangingAction.Group) Then
		///    Dim countryGroupField As GridGroupByField = New GridGroupByField
		///    countryGroupField.FieldName = "Country"
		///    Dim cityGroupField As GridGroupByField = New GridGroupByField
		///    cityGroupField.FieldName = "City"
		///    e.Expression.SelectFields.Clear
		///    e.Expression.SelectFields.Add(countryGroupField)
		///    e.Expression.SelectFields.Add(cityGroupField)
		///    e.Expression.GroupByFields.Clear
		///    e.Expression.GroupByFields.Add(countryGroupField)
		///    e.Expression.GroupByFields.Add(cityGroupField)
		///   End If
		/// End Sub
		///     </code>
		/// </example>
		// Token: 0x170039DE RID: 14814
		// (get) Token: 0x0600B2AE RID: 45742 RVA: 0x0026DCB9 File Offset: 0x0026BEB9
		// (set) Token: 0x0600B2AF RID: 45743 RVA: 0x0026DCC1 File Offset: 0x0026BEC1
		public GridGroupByExpression Expression
		{
			get
			{
				return this._expression;
			}
			set
			{
				this._expression = value;
			}
		}

		/// <summary>
		/// Gets the swap expression which represents the <see cref="T:Telerik.Web.UI.GridGroupByExpression" /> with which the 
		/// <see cref="P:Telerik.Web.UI.GridGroupsChangingEventArgs.Expression" /> will be swapped. The only case the value is not null is when 
		/// <see cref="P:Telerik.Web.UI.GridGroupsChangingEventArgs.Action" /> property is set to <see cref="F:Telerik.Web.UI.GridGroupsChangingAction.Swap" />.
		/// </summary>
		/// <value>The swap expression which represents the <see cref="T:Telerik.Web.UI.GridGroupByExpression" /> with which the 
		/// <see cref="P:Telerik.Web.UI.GridGroupsChangingEventArgs.Expression" /> will be swapped. The only case the value is not null is when 
		/// <see cref="P:Telerik.Web.UI.GridGroupsChangingEventArgs.Action" /> property is set to <see cref="F:Telerik.Web.UI.GridGroupsChangingAction.Swap" />.</value>
		// Token: 0x170039DF RID: 14815
		// (get) Token: 0x0600B2B0 RID: 45744 RVA: 0x0026DCCA File Offset: 0x0026BECA
		public GridGroupByExpression SwapExpression
		{
			get
			{
				return this._swapExpression;
			}
		}

		/// <summary>Gets a reference to the currently used <see cref="T:Telerik.Web.UI.GridGroupByField" />.</summary>
		// Token: 0x170039E0 RID: 14816
		// (get) Token: 0x0600B2B1 RID: 45745 RVA: 0x0026DCD2 File Offset: 0x0026BED2
		public GridGroupByField SortedField
		{
			get
			{
				return this._sortedField;
			}
		}

		/// <summary>
		///     Gets or sets a value indicating whether <see cref="E:Telerik.Web.UI.RadGrid.GroupsChanging" />
		///     event will be canceled.
		/// </summary>
		/// <value>
		/// 	<strong>true</strong>, if the event is canceled, otherwise
		/// <strong>false</strong>.
		/// </value>
		// Token: 0x170039E1 RID: 14817
		// (get) Token: 0x0600B2B2 RID: 45746 RVA: 0x0026DCDA File Offset: 0x0026BEDA
		// (set) Token: 0x0600B2B3 RID: 45747 RVA: 0x0026DCE2 File Offset: 0x0026BEE2
		public bool Canceled
		{
			get
			{
				return this._canceled;
			}
			set
			{
				this._canceled = value;
			}
		}

		// Token: 0x04002F12 RID: 12050
		private GridTableView _tableView;

		// Token: 0x04002F13 RID: 12051
		private GridGroupByExpression _expression;

		// Token: 0x04002F14 RID: 12052
		private GridGroupsChangingAction _action;

		// Token: 0x04002F15 RID: 12053
		private bool _canceled;

		// Token: 0x04002F16 RID: 12054
		private GridGroupByExpression _swapExpression;

		// Token: 0x04002F17 RID: 12055
		private GridGroupByField _sortedField;
	}
}
