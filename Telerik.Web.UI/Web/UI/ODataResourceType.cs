using System;

namespace Telerik.Web.UI
{
	/// <summary>
	///  A resource type class used in OData binding.  
	/// </summary>
	// Token: 0x02000E62 RID: 3682
	public class ODataResourceType
	{
		/// <summary>
		/// Gets or sets the name.
		/// </summary>
		/// <value>The name.</value>
		// Token: 0x17002C2B RID: 11307
		// (get) Token: 0x06008BBA RID: 35770 RVA: 0x001FC2F5 File Offset: 0x001FA4F5
		// (set) Token: 0x06008BBB RID: 35771 RVA: 0x001FC2FD File Offset: 0x001FA4FD
		public string Name { get; set; }

		/// <summary>
		/// Gets or sets the key field.
		/// </summary>
		/// <value>The key field.</value>
		// Token: 0x17002C2C RID: 11308
		// (get) Token: 0x06008BBC RID: 35772 RVA: 0x001FC306 File Offset: 0x001FA506
		// (set) Token: 0x06008BBD RID: 35773 RVA: 0x001FC30E File Offset: 0x001FA50E
		public string KeyField { get; set; }

		/// <summary>
		/// Gets or sets the text field.
		/// </summary>
		/// <value>The text field.</value>
		// Token: 0x17002C2D RID: 11309
		// (get) Token: 0x06008BBE RID: 35774 RVA: 0x001FC317 File Offset: 0x001FA517
		// (set) Token: 0x06008BBF RID: 35775 RVA: 0x001FC31F File Offset: 0x001FA51F
		public string TextField { get; set; }

		/// <summary>
		/// Gets or sets the container.
		/// </summary>
		/// <value>The container.</value>
		// Token: 0x17002C2E RID: 11310
		// (get) Token: 0x06008BC0 RID: 35776 RVA: 0x001FC328 File Offset: 0x001FA528
		// (set) Token: 0x06008BC1 RID: 35777 RVA: 0x001FC330 File Offset: 0x001FA530
		public string Container { get; set; }
	}
}
