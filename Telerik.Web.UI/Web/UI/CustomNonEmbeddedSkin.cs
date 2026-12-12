using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents a custom skin reference.
	/// </summary>
	// Token: 0x02000F1B RID: 3867
	public class CustomNonEmbeddedSkin : StateManager
	{
		/// <summary>
		/// Gets or sets a string value representing the resource name.
		/// </summary>
		// Token: 0x17002EB5 RID: 11957
		// (get) Token: 0x060093AF RID: 37807 RVA: 0x0021294B File Offset: 0x00210B4B
		// (set) Token: 0x060093B0 RID: 37808 RVA: 0x00212953 File Offset: 0x00210B53
		public string ResourceName { get; set; }

		/// <summary>
		/// Gets or sets a string value representing the url of the custom skin.
		/// </summary>
		// Token: 0x17002EB6 RID: 11958
		// (get) Token: 0x060093B1 RID: 37809 RVA: 0x0021295C File Offset: 0x00210B5C
		// (set) Token: 0x060093B2 RID: 37810 RVA: 0x00212964 File Offset: 0x00210B64
		public string Url { get; set; }

		/// <summary>
		/// Gets or sets a string value representing the name of the custom skin.
		/// </summary>
		// Token: 0x17002EB7 RID: 11959
		// (get) Token: 0x060093B3 RID: 37811 RVA: 0x0021296D File Offset: 0x00210B6D
		// (set) Token: 0x060093B4 RID: 37812 RVA: 0x00212975 File Offset: 0x00210B75
		public string Name { get; set; }

		/// <summary>
		///  Gets or sets a boolean value indicating whether a reference the skin is registered.
		/// </summary>
		// Token: 0x17002EB8 RID: 11960
		// (get) Token: 0x060093B5 RID: 37813 RVA: 0x0021297E File Offset: 0x00210B7E
		// (set) Token: 0x060093B6 RID: 37814 RVA: 0x00212986 File Offset: 0x00210B86
		public bool Registered { get; set; }
	}
}
