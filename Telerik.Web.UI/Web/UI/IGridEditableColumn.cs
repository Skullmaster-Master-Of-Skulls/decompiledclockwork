using System;
using System.Collections;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Interface that RadGrid uses to determine the editable columns, their current state etc.
	/// </summary>
	/// <example>
	/// 	<code lang="CS" title="Update data with editable columns">
	/// protected void RadGrid1_UpdateCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
	///         {        
	///                 GridEditableItem editedItem = e.Item as GridEditableItem;
	///                 GridEditManager editMan = editedItem.EditManager;
	///
	///                 foreach( GridColumn column in e.Item.OwnerTableView.RenderColumns )
	///                 {
	///                     if ( column is IGridEditableColumn )
	///                     {
	///                         IGridEditableColumn editableCol = (column as IGridEditableColumn);
	///                         if ( editableCol.IsEditable )
	///                         {
	///                             IGridColumnEditor editor = editMan.GetColumnEditor( editableCol );
	///
	///                             string editorType = editor.ToString();
	///                             string editorText = "unknown";
	///                             object editorValue = null;
	///
	///                             if ( editor is GridTextColumnEditor )
	///                             {
	///                                 editorText = (editor as GridTextColumnEditor).Text;
	///                                 editorValue = (editor as GridTextColumnEditor).Text;
	///                             }
	///
	///                             if ( editor is GridBoolColumnEditor )
	///                             {
	///                                 editorText = (editor as GridBoolColumnEditor).Value.ToString();
	///                                 editorValue = (editor as GridBoolColumnEditor).Value;
	///                             }
	///
	///                             if ( editor is GridDropDownColumnEditor )
	///                             {
	///                                 editorText = (editor as GridDropDownColumnEditor).SelectedText + "; " +
	///                                     (editor as GridDropDownColumnEditor).SelectedValue;
	///                                 editorValue = (editor as GridDropDownColumnEditor).SelectedValue;
	///                             }
	///
	///                             try
	///                             {
	///                                 DataRow[] changedRows = this.EmployeesData.Tables["Employees"].Select( "EmployeeID = " + editedItem.OwnerTableView.DataKeyValues[editedItem.ItemIndex]["EmployeeID"] );
	///                                 changedRows[0][column.UniqueName] = editorValue;
	///                                 this.EmployeesData.Tables["Employees"].AcceptChanges();
	///                             }
	///                             catch(Exception ex)
	///                             {
	///                                 RadGrid1.Controls.Add(new LiteralControl ("&lt;strong&gt;Unable to set value of column '" + column.UniqueName + "'&lt;/strong&gt; - " + ex.Message));
	///                                 e.Canceled = true;
	///                                 break;
	///                             }
	///                         }
	///                     }
	///                 }
	///         }
	///     </code>
	/// 	<code lang="VB" title="Update data with editable columns">
	/// Private Sub RadGrid1_UpdateCommand(ByVal source As System.Object, ByVal e As Telerik.Web.UI.GridCommandEventArgs) Handles RadGrid1.UpdateCommand
	///
	///             Dim editedItem As GridEditableItem = CType(e.Item, GridEditableItem)
	///             Dim editMan As GridEditManager = editedItem.EditManager
	///
	///             Dim column As GridColumn
	///
	///             For Each column In e.Item.OwnerTableView.Columns
	///                 If Typeof column Is IGridEditableColumn Then
	///                     Dim editableCol As IGridEditableColumn = CType(column, IGridEditableColumn)
	///                     If (editableCol.IsEditable) Then
	///                         Dim editor As IGridColumnEditor = editMan.GetColumnEditor(editableCol)
	///
	///                         Dim editorType As String = CType(editor, Object).ToString()
	///                         Dim editorText As String = "unknown"
	///                         Dim editorValue As Object = Nothing
	///
	///                         If (Typeof editor Is GridTextColumnEditor) Then
	///                             editorText = CType(editor, GridTextColumnEditor).Text
	///                             editorValue = CType(editor, GridTextColumnEditor).Text
	///                         End If
	///
	///                         If (Typeof editor Is GridBoolColumnEditor) Then
	///                             editorText = CType(editor, GridBoolColumnEditor).Value.ToString()
	///                             editorValue = CType(editor, GridBoolColumnEditor).Value
	///                         End If
	///
	///                         If (Typeof editor Is GridDropDownColumnEditor) Then
	///                             editorText = CType(editor, GridDropDownColumnEditor).SelectedText &amp; "; " &amp; CType(editor, GridDropDownColumnEditor).SelectedValue
	///                             editorValue = CType(editor, GridDropDownColumnEditor).SelectedValue
	///                         End If
	///
	///                         Try
	///                             Dim changedRows As DataRow() = Me.EmployeesData.Tables("Employees").Select("EmployeeID = " &amp; editedItem.OwnerTableView.DataKeyValues(editedItem.ItemIndex)("EmployeeID"))
	///                             changedRows(0)(column.UniqueName) = editorValue
	///                             Me.EmployeesData.Tables("Employees").AcceptChanges()
	///                         Catch ex As Exception
	///                             RadGrid1.Controls.Add(New LiteralControl("&lt;strong&gt;Unable to set value of column '" &amp; column.UniqueName &amp; "'&lt;/strong&gt; - " + ex.Message))
	///                             e.Canceled = True
	///                         End Try
	///
	///                     End If
	///                 End If
	///             Next
	///         End Sub
	///     </code>
	/// </example>
	/// <seealso cref="!:http://www.telerik.com/demos/aspnet/Grid/Examples/DataEditing/EditModes/DefaultCS.aspx" cat="RadGrid ">Using column editors</seealso>
	// Token: 0x020004BD RID: 1213
	public interface IGridEditableColumn
	{
		/// <summary>
		/// Get whether a column is currently read-only
		/// </summary>
		// Token: 0x17000E24 RID: 3620
		// (get) Token: 0x06002BDA RID: 11226
		bool IsEditable { get; }

		/// <summary>
		/// Gets the column editor instance for this column
		/// </summary>
		// Token: 0x17000E25 RID: 3621
		// (get) Token: 0x06002BDB RID: 11227
		// (set) Token: 0x06002BDC RID: 11228
		IGridColumnEditor ColumnEditor { get; set; }

		/// <summary>
		/// Gets the GridColumn instance implementing this interface
		/// </summary>
		// Token: 0x17000E26 RID: 3622
		// (get) Token: 0x06002BDD RID: 11229
		GridEditableColumn Column { get; }

		/// <summary>
		/// Get value based on the current IsEditable state, item edited state and ForceExtractValue setting.
		/// </summary>
		/// <param name="item">item to check to extract values from</param>
		// Token: 0x06002BDE RID: 11230
		bool ShouldExtractValues(GridEditableItem item);

		/// <summary>
		/// Force RadGrid to extract values from EditableColumns that are ReadOnly (or IsEditable is false).
		/// </summary>
		// Token: 0x17000E27 RID: 3623
		// (get) Token: 0x06002BDF RID: 11231
		// (set) Token: 0x06002BE0 RID: 11232
		GridForceExtractValues ForceExtractValue { get; set; }

		/// <summary>
		/// Extracts the values from the editedItem and fills the names/values pairs for each data-field edited by the column in the newValues dictionary.
		/// </summary>
		/// <param name="newValues">dictionary to fill. This param should not be null (Nothing in VB.NET)</param>
		/// <param name="editableItem">the GridEditableItem to extract values from</param>
		// Token: 0x06002BE1 RID: 11233
		void FillValues(IDictionary newValues, GridEditableItem editableItem);
	}
}
