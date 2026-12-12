using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a folder containing contacts.
	/// </summary>
	// Token: 0x02000191 RID: 401
	[ServiceObjectDefinition("ContactsFolder")]
	public class ContactsFolder : Folder
	{
		/// <summary>
		/// Initializes an unsaved local instance of <see cref="T:Microsoft.Exchange.WebServices.Data.ContactsFolder" />. To bind to an existing contacts folder, use ContactsFolder.Bind() instead.
		/// </summary>
		/// <param name="service">The ExchangeService object to which the contacts folder will be bound.</param>
		// Token: 0x060011D4 RID: 4564 RVA: 0x00033749 File Offset: 0x00032749
		public ContactsFolder(ExchangeService service)
			: base(service)
		{
		}

		/// <summary>
		/// Binds to an existing contacts folder and loads the specified set of properties.
		/// </summary>
		/// <param name="service">The service to use to bind to the contacts folder.</param>
		/// <param name="id">The Id of the contacts folder to bind to.</param>
		/// <param name="propertySet">The set of properties to load.</param>
		/// <returns>A ContactsFolder instance representing the contacts folder corresponding to the specified Id.</returns>
		// Token: 0x060011D5 RID: 4565 RVA: 0x00033752 File Offset: 0x00032752
		public new static ContactsFolder Bind(ExchangeService service, FolderId id, PropertySet propertySet)
		{
			return service.BindToFolder<ContactsFolder>(id, propertySet);
		}

		/// <summary>
		/// Binds to an existing contacts folder and loads its first class properties.
		/// </summary>
		/// <param name="service">The service to use to bind to the contacts folder.</param>
		/// <param name="id">The Id of the contacts folder to bind to.</param>
		/// <returns>A ContactsFolder instance representing the contacts folder corresponding to the specified Id.</returns>
		// Token: 0x060011D6 RID: 4566 RVA: 0x0003375C File Offset: 0x0003275C
		public new static ContactsFolder Bind(ExchangeService service, FolderId id)
		{
			return ContactsFolder.Bind(service, id, PropertySet.FirstClassProperties);
		}

		/// <summary>
		/// Binds to an existing contacts folder and loads the specified set of properties.
		/// </summary>
		/// <param name="service">The service to use to bind to the contacts folder.</param>
		/// <param name="name">The name of the contacts folder to bind to.</param>
		/// <param name="propertySet">The set of properties to load.</param>
		/// <returns>A ContactsFolder instance representing the contacts folder with the specified name.</returns>
		// Token: 0x060011D7 RID: 4567 RVA: 0x0003376A File Offset: 0x0003276A
		public new static ContactsFolder Bind(ExchangeService service, WellKnownFolderName name, PropertySet propertySet)
		{
			return ContactsFolder.Bind(service, new FolderId(name), propertySet);
		}

		/// <summary>
		/// Binds to an existing contacts folder and loads its first class properties.
		/// </summary>
		/// <param name="service">The service to use to bind to the contacts folder.</param>
		/// <param name="name">The name of the contacts folder to bind to.</param>
		/// <returns>A ContactsFolder instance representing the contacts folder with the specified name.</returns>
		// Token: 0x060011D8 RID: 4568 RVA: 0x00033779 File Offset: 0x00032779
		public new static ContactsFolder Bind(ExchangeService service, WellKnownFolderName name)
		{
			return ContactsFolder.Bind(service, new FolderId(name), PropertySet.FirstClassProperties);
		}

		/// <summary>
		/// Gets the minimum required server version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this service object type is supported.</returns>
		// Token: 0x060011D9 RID: 4569 RVA: 0x0003378C File Offset: 0x0003278C
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}
	}
}
