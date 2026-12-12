using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a search folder. 
	/// </summary>
	// Token: 0x02000192 RID: 402
	[ServiceObjectDefinition("SearchFolder")]
	public class SearchFolder : Folder
	{
		/// <summary>
		/// Binds to an existing search folder and loads the specified set of properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the search folder.</param>
		/// <param name="id">The Id of the search folder to bind to.</param>
		/// <param name="propertySet">The set of properties to load.</param>
		/// <returns>A SearchFolder instance representing the search folder corresponding to the specified Id.</returns>
		// Token: 0x060011DA RID: 4570 RVA: 0x0003378F File Offset: 0x0003278F
		public new static SearchFolder Bind(ExchangeService service, FolderId id, PropertySet propertySet)
		{
			return service.BindToFolder<SearchFolder>(id, propertySet);
		}

		/// <summary>
		/// Binds to an existing search folder and loads its first class properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the search folder.</param>
		/// <param name="id">The Id of the search folder to bind to.</param>
		/// <returns>A SearchFolder instance representing the search folder corresponding to the specified Id.</returns>
		// Token: 0x060011DB RID: 4571 RVA: 0x00033799 File Offset: 0x00032799
		public new static SearchFolder Bind(ExchangeService service, FolderId id)
		{
			return SearchFolder.Bind(service, id, PropertySet.FirstClassProperties);
		}

		/// <summary>
		/// Binds to an existing search folder and loads the specified set of properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the search folder.</param>
		/// <param name="name">The name of the search folder to bind to.</param>
		/// <param name="propertySet">The set of properties to load.</param>
		/// <returns>A SearchFolder instance representing the search folder with the specified name.</returns>
		// Token: 0x060011DC RID: 4572 RVA: 0x000337A7 File Offset: 0x000327A7
		public new static SearchFolder Bind(ExchangeService service, WellKnownFolderName name, PropertySet propertySet)
		{
			return SearchFolder.Bind(service, new FolderId(name), propertySet);
		}

		/// <summary>
		/// Binds to an existing search folder and loads its first class properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the search folder.</param>
		/// <param name="name">The name of the search folder to bind to.</param>
		/// <returns>A SearchFolder instance representing the search folder with the specified name.</returns>
		// Token: 0x060011DD RID: 4573 RVA: 0x000337B6 File Offset: 0x000327B6
		public new static SearchFolder Bind(ExchangeService service, WellKnownFolderName name)
		{
			return SearchFolder.Bind(service, new FolderId(name), PropertySet.FirstClassProperties);
		}

		/// <summary>
		/// Initializes an unsaved local instance of <see cref="T:Microsoft.Exchange.WebServices.Data.SearchFolder" />. To bind to an existing search folder, use SearchFolder.Bind() instead.
		/// </summary>
		/// <param name="service">The ExchangeService object to which the search folder will be bound.</param>
		// Token: 0x060011DE RID: 4574 RVA: 0x000337C9 File Offset: 0x000327C9
		public SearchFolder(ExchangeService service)
			: base(service)
		{
		}

		/// <summary>
		/// Internal method to return the schema associated with this type of object.
		/// </summary>
		/// <returns>The schema associated with this type of object.</returns>
		// Token: 0x060011DF RID: 4575 RVA: 0x000337D2 File Offset: 0x000327D2
		internal override ServiceObjectSchema GetSchema()
		{
			return SearchFolderSchema.Instance;
		}

		/// <summary>
		/// Validates this instance.
		/// </summary>
		// Token: 0x060011E0 RID: 4576 RVA: 0x000337D9 File Offset: 0x000327D9
		internal override void Validate()
		{
			base.Validate();
			if (this.SearchParameters != null)
			{
				this.SearchParameters.Validate();
			}
		}

		/// <summary>
		/// Gets the minimum required server version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this service object type is supported.</returns>
		// Token: 0x060011E1 RID: 4577 RVA: 0x000337F4 File Offset: 0x000327F4
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}

		/// <summary>
		/// Gets the search parameters associated with the search folder.
		/// </summary>
		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x060011E2 RID: 4578 RVA: 0x000337F7 File Offset: 0x000327F7
		public SearchFolderParameters SearchParameters
		{
			get
			{
				return (SearchFolderParameters)base.PropertyBag[SearchFolderSchema.SearchParameters];
			}
		}
	}
}
