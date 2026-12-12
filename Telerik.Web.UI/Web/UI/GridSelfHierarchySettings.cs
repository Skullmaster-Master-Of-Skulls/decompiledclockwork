using System;
using System.ComponentModel;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Holds the column names presenting the self-referencing relations in the source
	/// table.
	/// </summary>
	/// <example>
	/// &lt;MasterTableView HierarchyDefaultExpanded="true" HierarchyLoadMode="Client"
	/// EnableNoRecordsTemplate="false"<br />
	/// DataKeyNames= "ID,ParentID" Width="100%"&gt;<br />
	/// 	<font color="red">&lt;SelfHierarchySettings ParentKeyName="ParentID" KeyName="ID"
	/// /&gt;</font><br />
	/// &lt;/MasterTableView&gt;
	/// </example>
	/// <remarks>Meaningful in cases of self-referenced grid.</remarks>
	// Token: 0x0200116C RID: 4460
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class GridSelfHierarchySettings : ObjectWithState
	{
		// Token: 0x0600B5D6 RID: 46550 RVA: 0x00280763 File Offset: 0x0027E963
		public GridSelfHierarchySettings(StateBag OwnerStateBag, GridTableView owner)
			: base("shs_", OwnerStateBag)
		{
			this.owner = owner;
		}

		/// <remarks>This method is for Telerik RadGrid internal usage.</remarks>
		/// <summary>
		/// Checks if a self-hierarchy settings property value was changed and differs from its
		/// default.
		/// </summary>
		// Token: 0x0600B5D7 RID: 46551 RVA: 0x00280778 File Offset: 0x0027E978
		public bool IsSet()
		{
			return !new GridDefaultValueChecker(this).IsDefault;
		}

		/// <summary>
		/// Gets or sets a value representing the parent ID field when building the
		/// self-referencing hierarchy.
		/// </summary>
		/// <remarks>
		/// The value property must be included in the <strong>DataKeyNames</strong> array
		/// for the <strong>MasterTableView</strong>.
		/// </remarks>
		/// <value>
		/// 	<strong>string</strong>, representing the parent ID of the current table
		/// level.
		/// </value>
		/// <example>
		/// 	<list type="termdef">
		/// 		<item>
		/// 			<description>
		/// 				<pre>
		/// &lt;radG:RadGrid ID="RadGrid1" EnableAJAX="True" ShowHeader="true" runat="server" Skin="None"<br />                        Width= "97%" GridLines="None" OnColumnCreated="RadGrid1_ColumnCreated"<br />                        OnItemCreated="RadGrid1_ItemCreated"<br />                        OnNeedDataSource= "RadGrid1_NeedDataSource"&gt;<br />                        &lt;MasterTableView HierarchyDefaultExpanded="true" HierarchyLoadMode="Client" EnableNoRecordsTemplate="false"<br />
		/// 					<strong><u>DataKeyNames= "ID,ParentID"</u></strong> Width="100%"&gt;<br />                            &lt;SelfHierarchySettings <strong><u>ParentKeyName="ParentID"</u></strong> KeyName="ID" /&gt;<br />                        &lt;/MasterTableView&gt;<br />                        &lt;ClientSettings AllowExpandCollapse="true" /&gt;
		/// &lt;/radG:RadGrid&gt;
		/// </pre>
		/// 			</description>
		/// 		</item>
		/// 	</list>
		/// </example>
		// Token: 0x17003AD2 RID: 15058
		// (get) Token: 0x0600B5D8 RID: 46552 RVA: 0x00280788 File Offset: 0x0027E988
		// (set) Token: 0x0600B5D9 RID: 46553 RVA: 0x002807B5 File Offset: 0x0027E9B5
		[DefaultValue("")]
		[Description("")]
		[NotifyParentProperty(true)]
		[Category("SelfHierarchy")]
		public virtual string ParentKeyName
		{
			get
			{
				object obj = base.ViewState["ParentKeyName"];
				if (obj != null)
				{
					return (string)obj;
				}
				return "";
			}
			set
			{
				base.ViewState["ParentKeyName"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value, representing the ID of the current table level in
		/// self-referencing hierarchy structure.
		/// </summary>
		/// <value><strong>string</strong>, representing the current table level.</value>
		/// <remarks>
		/// The value property must be included in the <strong>DataKeyNames</strong> array
		/// for the <strong>MasterTableView</strong>.
		/// </remarks>
		/// <example>
		/// 	<list type="termdef">
		/// 		<item>
		/// 			<term>
		/// 				<pre>
		/// &lt;radG:RadGrid ID="RadGrid1" EnableAJAX="True" ShowHeader="true" runat="server" Skin="None"<br />                        Width= "97%" GridLines="None" OnColumnCreated="RadGrid1_ColumnCreated"<br />                        OnItemCreated="RadGrid1_ItemCreated"<br />                        OnNeedDataSource= "RadGrid1_NeedDataSource"&gt;<br />                        &lt;MasterTableView HierarchyDefaultExpanded="true" HierarchyLoadMode="Client" EnableNoRecordsTemplate="false"<br />
		/// 					<strong><u>DataKeyNames= "ID,ParentID"</u></strong> Width="100%"&gt;<br />                            &lt;SelfHierarchySettings ParentKeyName="ParentID" <strong><u>KeyName="ID"</u></strong> /&gt;<br />                        &lt;/MasterTableView&gt;<br />                        &lt;ClientSettings AllowExpandCollapse="true" /&gt;
		/// </pre>
		/// 			</term>
		/// 		</item>
		/// 		<item>
		/// 			<term>
		/// 				<pre>
		/// &lt;/radG:RadGrid&gt;
		/// </pre>
		/// 			</term>
		/// 		</item>
		/// 	</list>
		/// </example>
		// Token: 0x17003AD3 RID: 15059
		// (get) Token: 0x0600B5DA RID: 46554 RVA: 0x002807C8 File Offset: 0x0027E9C8
		// (set) Token: 0x0600B5DB RID: 46555 RVA: 0x002807F5 File Offset: 0x0027E9F5
		[Description("")]
		[Category("SelfHierarchy")]
		[DefaultValue("")]
		[NotifyParentProperty(true)]
		public virtual string KeyName
		{
			get
			{
				object obj = base.ViewState["KeyName"];
				if (obj != null)
				{
					return (string)obj;
				}
				return "";
			}
			set
			{
				base.ViewState["KeyName"] = value;
			}
		}

		/// <remarks>
		/// This property can be set <strong>only once</strong> when the grid is initialized
		/// and can not be modified.
		/// </remarks>
		/// <summary>
		/// Gets or sets a value indicating the level-depth limit of the nested
		/// tables.
		/// </summary>
		/// <value>
		/// 	<strong>integer</strong>, representing the depth limit in levels of nesting. By
		/// default the limit is <strong>10 levels</strong>.
		/// </value>
		// Token: 0x17003AD4 RID: 15060
		// (get) Token: 0x0600B5DC RID: 46556 RVA: 0x00280808 File Offset: 0x0027EA08
		// (set) Token: 0x0600B5DD RID: 46557 RVA: 0x00280832 File Offset: 0x0027EA32
		[NotifyParentProperty(true)]
		[Category("SelfHierarchy")]
		[Description("")]
		[DefaultValue(10)]
		public virtual int MaximumDepth
		{
			get
			{
				object obj = base.ViewState["MaximumDepth"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 10;
			}
			set
			{
				base.ViewState["MaximumDepth"] = value;
			}
		}

		// Token: 0x04002FF0 RID: 12272
		private readonly GridTableView owner;
	}
}
