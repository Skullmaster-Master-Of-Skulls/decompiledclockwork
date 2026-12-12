using System;
using System.ComponentModel;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Class holding settings in order to setup a <see cref="P:Telerik.Web.UI.GridTableView.NestedViewTemplate" /> settings.
	/// </summary>
	// Token: 0x02001906 RID: 6406
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class GridNestedViewSettings : ObjectWithState
	{
		// Token: 0x0600F865 RID: 63589 RVA: 0x003823C9 File Offset: 0x003805C9
		public GridNestedViewSettings(StateBag OwnerStateBag, GridTableView OwnerTableView)
			: base("nvsettings_", OwnerStateBag)
		{
			this.owner = OwnerTableView;
		}

		/// <summary>
		/// Gets or sets the DataSourceID of the nested view template.
		/// </summary>
		/// <value>The the DataSourceID of the nested view template.</value>
		// Token: 0x17004B0D RID: 19213
		// (get) Token: 0x0600F866 RID: 63590 RVA: 0x003823E0 File Offset: 0x003805E0
		// (set) Token: 0x0600F867 RID: 63591 RVA: 0x0038240D File Offset: 0x0038060D
		[NotifyParentProperty(true)]
		[Browsable(true)]
		[DefaultValue("")]
		public string DataSourceID
		{
			get
			{
				object obj = base.ViewState["DataSourceID"];
				if (obj == null)
				{
					obj = "";
				}
				return (string)obj;
			}
			set
			{
				base.ViewState["DataSourceID"] = value;
			}
		}

		/// <summary>
		/// Each entry in this collection consists of a relation key names. These key names have to be also populated in each GridTableView
		/// DataKeyNames array. When these properties are specified correctly, <see cref="T:Telerik.Web.UI.RadGrid" /> will be able to determine the child records of
		/// each GridTableView when the control builds the hierarchy, without handling the DetailTableDataBind event. 
		/// You need to define the ParentTableRelations/DataKeyNames for the MasterTableView/GridTableViews according to the database relations 
		/// conventions.And here are the exact conventions:
		/// the primary key column name for each table in the grid source (used for master/detail table population) should be added to the 
		/// DataKeyNames collection of the respective master/detail table
		/// - The MasterKeyField in the GridRelationFields should match the primary key of the parent table in the corresponding relatio
		/// - The DetailKeyField in the GridRelationFields should match the foreign key of the child table in the corresponding relation
		/// </summary>
		/// <value>The parent table relation.</value>
		// Token: 0x17004B0E RID: 19214
		// (get) Token: 0x0600F868 RID: 63592 RVA: 0x00382420 File Offset: 0x00380620
		[NotifyParentProperty(true)]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public GridTableViewRelation ParentTableRelation
		{
			get
			{
				if (this._parentTableRelation == null)
				{
					this._parentTableRelation = new GridTableViewRelation();
				}
				return this._parentTableRelation;
			}
		}

		// Token: 0x040046C2 RID: 18114
		private readonly GridTableView owner;

		// Token: 0x040046C3 RID: 18115
		private GridTableViewRelation _parentTableRelation;
	}
}
