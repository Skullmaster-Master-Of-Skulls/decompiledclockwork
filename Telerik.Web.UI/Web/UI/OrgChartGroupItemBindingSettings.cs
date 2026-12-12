using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents an GroupItemBindingSettings section in the <see cref="T:Telerik.Web.UI.RadOrgChart">RadOrgChart</see> control.
	/// </summary>
	/// <remarks>
	/// <see cref="T:Telerik.Web.UI.RadOrgChart">RadOrgChart</see> supports binding to hierarchical data including groups as logical entities.
	/// </remarks>
	// Token: 0x02000BFE RID: 3070
	public class OrgChartGroupItemBindingSettings : IOrgChartBindingSettings
	{
		/// <summary>
		/// Gets or sets the name of the data field which indicates the <see cref="T:Telerik.Web.UI.OrgChartGroupItem">GroupItem's</see> parent <see cref="T:Telerik.Web.UI.OrgChartNode">Node</see>.
		/// </summary>
		// Token: 0x17002612 RID: 9746
		// (get) Token: 0x060074D6 RID: 29910 RVA: 0x001B337F File Offset: 0x001B157F
		// (set) Token: 0x060074D7 RID: 29911 RVA: 0x001B3387 File Offset: 0x001B1587
		public string DataFieldNodeID { get; set; }

		/// <summary>
		/// Gets or sets the name of the data field containing the GroupItem's ImageUrl.
		/// </summary>
		// Token: 0x17002613 RID: 9747
		// (get) Token: 0x060074D8 RID: 29912 RVA: 0x001B3390 File Offset: 0x001B1590
		// (set) Token: 0x060074D9 RID: 29913 RVA: 0x001B3398 File Offset: 0x001B1598
		public string DataImageUrlField { get; set; }

		/// <summary>
		/// Gets or sets the name of the data field containing the GroupItem's ImageAltText.
		/// </summary>
		// Token: 0x17002614 RID: 9748
		// (get) Token: 0x060074DA RID: 29914 RVA: 0x001B33A1 File Offset: 0x001B15A1
		// (set) Token: 0x060074DB RID: 29915 RVA: 0x001B33A9 File Offset: 0x001B15A9
		public string DataImageAltTextField { get; set; }

		/// <summary>
		/// Gets or sets the name of the data field containing the GroupItem's Text.
		/// </summary>
		// Token: 0x17002615 RID: 9749
		// (get) Token: 0x060074DC RID: 29916 RVA: 0x001B33B2 File Offset: 0x001B15B2
		// (set) Token: 0x060074DD RID: 29917 RVA: 0x001B33BA File Offset: 0x001B15BA
		public string DataTextField { get; set; }

		/// <summary>
		/// Gets or sets an instance of GroupItem's data source.
		/// </summary>
		// Token: 0x17002616 RID: 9750
		// (get) Token: 0x060074DE RID: 29918 RVA: 0x001B33C3 File Offset: 0x001B15C3
		// (set) Token: 0x060074DF RID: 29919 RVA: 0x001B33CB File Offset: 0x001B15CB
		public object DataSource { get; set; }

		/// <summary>
		/// Gets or sets the ID of the GroupItem's data source.
		/// </summary>
		// Token: 0x17002617 RID: 9751
		// (get) Token: 0x060074E0 RID: 29920 RVA: 0x001B33D4 File Offset: 0x001B15D4
		// (set) Token: 0x060074E1 RID: 29921 RVA: 0x001B33DC File Offset: 0x001B15DC
		public string DataSourceID { get; set; }

		/// <summary>
		/// Gets or sets the name of the data field used to uniquely identify each row.
		/// </summary>
		// Token: 0x17002618 RID: 9752
		// (get) Token: 0x060074E2 RID: 29922 RVA: 0x001B33E5 File Offset: 0x001B15E5
		// (set) Token: 0x060074E3 RID: 29923 RVA: 0x001B33ED File Offset: 0x001B15ED
		public string DataFieldID { get; set; }
	}
}
