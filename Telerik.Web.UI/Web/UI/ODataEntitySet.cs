using System;

namespace Telerik.Web.UI
{
	// Token: 0x02000AFF RID: 2815
	[Obsolete]
	public class ODataEntitySet
	{
		/// <summary>
		/// A container (collection) class for Entities of the same type.
		/// </summary>
		// Token: 0x06006991 RID: 27025 RVA: 0x0018D0C5 File Offset: 0x0018B2C5
		public ODataEntitySet()
		{
		}

		/// <summary>
		/// A container (collection) class for Entities of the same type.
		/// </summary>
		/// <param name="name">The name of the EntityCollection</param>
		/// <param name="type"><see cref="T:Telerik.Web.UI.ODataEntityType" /> that is contained</param>
		/// <remarks>
		/// A typical exaple is the Name of the collection to be the plural of the EntityType. For
		/// example EntityType Category is often mapped to a container called Categories.
		/// </remarks>
		/// <example>
		/// <code lang="JScript">
		///   &lt;telerik:RadMenu runat="server" ID="RadTreeView2" PersistLoadOnDemandItems="true" &gt;
		///        &lt;WebServiceSettings Path="http://services.odata.org/OData/OData.svc"&gt;
		///             	        &lt;ODataSettings ResponseType="JSONP" InitialContainerName="Categories"&gt;
		///             		        &lt;Entities&gt;
		///             			        &lt;telerik:ODataEntityType Name="Category" DataValueField="ID" DataTextField="Name" NavigationProperty="Products" /&gt;
		///             			        &lt;telerik:ODataEntityType Name="Product" DataValueField="ID" DataTextField="Name" /&gt;
		///             		        &lt;/Entities&gt;
		///             		        &lt;EntityContainer&gt;
		///             			        &lt;telerik:ODataEntitySet  EntityType="Category" Name="Categories" /&gt;
		///             			        &lt;telerik:ODataEntitySet  EntityType="Product" Name="Products"  /&gt;
		///             		        &lt;/EntityContainer&gt;
		///             	        &lt;/ODataSettings&gt;
		///        &lt;/WebServiceSettings&gt;
		///        &lt;DataBindings&gt;
		///             	        &lt;telerik:RadMenuItemBinding ExpandMode="WebService" /&gt;
		///        &lt;/DataBindings&gt;
		///   &lt;/telerik:RadMenu&gt;
		///             </code>
		/// </example>
		// Token: 0x06006992 RID: 27026 RVA: 0x0018D0CD File Offset: 0x0018B2CD
		public ODataEntitySet(string name, string type)
		{
			this.Name = name;
			this.EntityType = type;
		}

		/// <summary>
		/// The name of the Entity Collection.
		/// </summary>
		/// <remarks>
		/// It is necessery that the Name property matches completely the
		/// NavigateProperty (if set) on the <see cref="T:Telerik.Web.UI.ODataEntityType" />
		/// contained by the collection.
		/// </remarks>
		// Token: 0x17002293 RID: 8851
		// (get) Token: 0x06006993 RID: 27027 RVA: 0x0018D0E3 File Offset: 0x0018B2E3
		// (set) Token: 0x06006994 RID: 27028 RVA: 0x0018D0EB File Offset: 0x0018B2EB
		public string Name { get; set; }

		/// <summary>
		/// <see cref="T:Telerik.Web.UI.ODataEntityType" /> that is hold by the collection.
		/// </summary>
		// Token: 0x17002294 RID: 8852
		// (get) Token: 0x06006995 RID: 27029 RVA: 0x0018D0F4 File Offset: 0x0018B2F4
		// (set) Token: 0x06006996 RID: 27030 RVA: 0x0018D0FC File Offset: 0x0018B2FC
		public string EntityType { get; set; }
	}
}
