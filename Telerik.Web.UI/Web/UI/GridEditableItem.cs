using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Web.UI.WebControls;

namespace Telerik.Web.UI
{
	/// <summary>
	/// 	<para>Represents the base class for any items that display and edit data in a
	/// <see cref="T:Telerik.Web.UI.GridTableView">GridTableView</see> of RadGrid. Inheritors has the
	/// capabilities to:</para>
	/// 	<list type="bullet">
	/// 		<item>Locate a table cell based on the column unique names</item>
	/// 		<item>Extract values from the cells of column editors</item>
	/// 		<item>Has a dictionary of saved-old-values that are necessary for optimistic concurency
	/// editing oprations</item>
	/// 		<item>Edit/browse mode</item>
	/// 		<item>EditManager instance, which is capable of locating the column
	/// editors</item></list>
	/// </summary>
	// Token: 0x0200113A RID: 4410
	public abstract class GridEditableItem : GridItem
	{
		// Token: 0x0600B3AA RID: 45994 RVA: 0x0027345B File Offset: 0x0027165B
		public GridEditableItem(GridTableView ownerTableView, int itemIndex, int dataSetIndex)
			: base(ownerTableView, itemIndex, dataSetIndex, GridItemType.Item)
		{
		}

		// Token: 0x0600B3AB RID: 45995 RVA: 0x00273467 File Offset: 0x00271667
		public GridEditableItem(GridTableView ownerTableView, int itemIndex, int dataSetIndex, GridItemType itemType)
			: base(ownerTableView, itemIndex, dataSetIndex, itemType)
		{
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x0600B3AC RID: 45996
		public abstract void InitializeEditorInCell(IGridEditableColumn column);

		/// <summary>Allows you to access the column editors</summary>
		/// <example>
		/// 	<code lang="CS" title="C#">
		/// GridEditManager editMan = editedItem.EditManager;
		/// IGridEditableColumn editableCol = (column as IGridEditableColumn);
		/// IGridColumnEditor editor = editMan.GetColumnEditor( editableCol );
		///     </code>
		/// 	<code lang="VB" title="VB">
		/// Dim editMan As GridEditManager = editedItem.EditManager
		/// Dim editableCol As IGridEditableColumn = CType(column, IGridEditableColumn)
		/// Dim editor As IGridColumnEditor = editMan.GetColumnEditor(editableCol)
		///     </code>
		/// </example>
		// Token: 0x17003A09 RID: 14857
		// (get) Token: 0x0600B3AD RID: 45997 RVA: 0x00273474 File Offset: 0x00271674
		public virtual GridEditManager EditManager
		{
			get
			{
				return new GridEditManager(this);
			}
		}

		/// <excludetoc />
		/// <exclude />
		// Token: 0x17003A0A RID: 14858
		public abstract TableCell this[string columnUniqueName] { get; }

		/// <excludetoc />
		/// <exclude />
		// Token: 0x17003A0B RID: 14859
		public abstract TableCell this[GridColumn column] { get; }

		/// <summary>Gets the old value of the edited item</summary>
		/// <example>
		/// 	<code lang="CS" title="C#">
		/// foreach (DictionaryEntry entry in newValues)
		///      {
		///         Label1.Text += "\n&lt;br /&gt;Key: " + entry.Key + "&lt;br /&gt;New value: " + entry.Value + "&lt;br /&gt; Old value: " + editedItem.SavedOldValues[entry.Key] + "&lt;br /&gt;";
		///      }
		///     </code>
		/// 	<code lang="VB" title="VB">
		/// 	</code>
		/// 	<code lang="VB" title="VB">
		/// For Each entry As DictionaryEntry In newValues
		///  Label1.Text += "" &amp; Microsoft.VisualBasic.Chr(10) &amp; "&lt;br /&gt;Key: " + entry.Key + "&lt;br /&gt;New value: " + entry.Value + "&lt;br /&gt; Old value: " + editedItem.SavedOldValues(entry.Key) + "&lt;br /&gt;"
		/// Next
		///     </code>
		/// </example>
		// Token: 0x17003A0C RID: 14860
		// (get) Token: 0x0600B3B0 RID: 46000
		public abstract IDictionary SavedOldValues { get; }

		/// <exclude />
		/// <excludetoc />
		// Token: 0x17003A0D RID: 14861
		// (get) Token: 0x0600B3B1 RID: 46001 RVA: 0x0027347C File Offset: 0x0027167C
		public virtual bool CanExtractValues
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Extracts values for each column, using <see cref="M:Telerik.Web.UI.GridEditableColumn.FillValues(System.Collections.IDictionary,Telerik.Web.UI.GridEditableItem)" />
		/// </summary>
		/// <param name="newValues">This dictionary to fill, this parameter should not be null</param>
		// Token: 0x0600B3B2 RID: 46002 RVA: 0x00273480 File Offset: 0x00271680
		public virtual void ExtractValues(IDictionary newValues)
		{
			foreach (GridColumn gridColumn in base.OwnerTableView.RenderColumns)
			{
				IGridEditableColumn gridEditableColumn = gridColumn as IGridEditableColumn;
				if (gridEditableColumn != null && gridEditableColumn.ShouldExtractValues(this))
				{
					gridEditableColumn.FillValues(newValues, this);
				}
			}
		}

		/// <summary>
		/// Extracts values for each column, using <see cref="M:Telerik.Web.UI.GridEditableColumn.FillValues(System.Collections.IDictionary,Telerik.Web.UI.GridEditableItem)" /> and updates values in provided object;
		/// </summary>
		/// <param name="objectToUpdate">The object that should be updated</param>
		// Token: 0x0600B3B3 RID: 46003 RVA: 0x002734C8 File Offset: 0x002716C8
		[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily")]
		public virtual void UpdateValues(object objectToUpdate)
		{
			Hashtable hashtable = new Hashtable();
			this.ExtractValues(hashtable);
			if (objectToUpdate is DataRow)
			{
				DataRow dataRow = (DataRow)objectToUpdate;
				using (IDictionaryEnumerator enumerator = hashtable.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
						dataRow[dictionaryEntry.Key.ToString()] = dictionaryEntry.Value;
					}
					return;
				}
			}
			if (objectToUpdate is DataRowView)
			{
				DataRowView dataRowView = (DataRowView)objectToUpdate;
				using (IDictionaryEnumerator enumerator2 = hashtable.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						object obj2 = enumerator2.Current;
						DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
						dataRowView[dictionaryEntry2.Key.ToString()] = dictionaryEntry2.Value;
					}
					return;
				}
			}
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(objectToUpdate);
			foreach (object obj3 in hashtable)
			{
				DictionaryEntry dictionaryEntry3 = (DictionaryEntry)obj3;
				PropertyDescriptor propertyDescriptor = properties[dictionaryEntry3.Key.ToString()];
				if (propertyDescriptor != null && objectToUpdate != null)
				{
					propertyDescriptor.SetValue(objectToUpdate, propertyDescriptor.Converter.ConvertFromString((dictionaryEntry3.Value != null) ? dictionaryEntry3.Value.ToString() : ""));
				}
			}
		}

		/// <summary>
		/// Get the DataKeyValues from the owner GridTableView with the corresponding item ItemIndex and keyName.
		/// The keyName should be one of the specified in the  <see cref="P:Telerik.Web.UI.GridTableView.DataKeyNames" /> array
		/// </summary>
		/// <param name="keyName">data key name</param>
		/// <returns>data key value</returns>
		// Token: 0x0600B3B4 RID: 46004 RVA: 0x0027365C File Offset: 0x0027185C
		public virtual object GetDataKeyValue(string keyName)
		{
			return base.OwnerTableView.DataKeyValues[this.ItemIndex][keyName];
		}

		/// <example>
		/// 	<code lang="CS" title="C#">
		/// string keyValues = ((GridEditableItem)e.Item).KeyValues;  
		/// if (keyValues.Contains("CustomerID"))  
		///       Session["CustomerID"] = keyValues.Substring(13, keyValues.Length - 1);  
		///       else 
		///       Session["OrderID"] = keyValues.Substring(10, keyValues.Length - 1);
		///     </code>
		/// 	<code lang="VB" title="VB">
		/// Dim keyValues As String = CType(e.Item, GridEditableItem).KeyValues
		/// If keyValues.Contains("CustomerID") Then
		///  Session("CustomerID") = keyValues.Substring(13, keyValues.Length - 1)
		/// Else
		///  Session("OrderID") = keyValues.Substring(10, keyValues.Length - 1)
		/// End If
		///     </code>
		/// </example>
		// Token: 0x17003A0E RID: 14862
		// (get) Token: 0x0600B3B5 RID: 46005 RVA: 0x0027367C File Offset: 0x0027187C
		public string KeyValues
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < base.OwnerTableView.DataKeyNames.Length; i++)
				{
					string text = base.OwnerTableView.DataKeyNames[i];
					string text2 = base.OwnerTableView.DataKeyValues[this.ItemIndex][text].ToString();
					stringBuilder.Append(text + ":\"" + text2 + "\",");
				}
				string text3 = stringBuilder.ToString();
				if (text3.Length > 0 && text3[text3.Length - 1] == ',')
				{
					text3 = text3.Remove(text3.Length - 1, 1);
				}
				return "{" + text3 + "}";
			}
		}
	}
}
