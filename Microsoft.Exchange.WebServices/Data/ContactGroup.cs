using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a Contact Group. Properties available on contact groups are defined in the ContactGroupSchema class.
	/// </summary>
	// Token: 0x02000198 RID: 408
	[ServiceObjectDefinition("DistributionList")]
	public class ContactGroup : Item
	{
		/// <summary>
		/// Initializes an unsaved local instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ContactGroup" /> class.
		/// </summary>
		/// <param name="service">EWS service to which this object belongs.</param>
		// Token: 0x06001305 RID: 4869 RVA: 0x000354AA File Offset: 0x000344AA
		public ContactGroup(ExchangeService service)
			: base(service)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ContactGroup" /> class.
		/// </summary>
		/// <param name="parentAttachment">The parent attachment.</param>
		// Token: 0x06001306 RID: 4870 RVA: 0x000354B3 File Offset: 0x000344B3
		internal ContactGroup(ItemAttachment parentAttachment)
			: base(parentAttachment)
		{
		}

		/// <summary>
		/// Gets the name under which this contact group is filed as.
		/// </summary>
		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06001307 RID: 4871 RVA: 0x000354BC File Offset: 0x000344BC
		[RequiredServerVersion(ExchangeVersion.Exchange2010)]
		public string FileAs
		{
			get
			{
				return (string)base.PropertyBag[ContactSchema.FileAs];
			}
		}

		/// <summary>
		/// Gets or sets the display name of the contact group.
		/// </summary>
		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06001308 RID: 4872 RVA: 0x000354D3 File Offset: 0x000344D3
		// (set) Token: 0x06001309 RID: 4873 RVA: 0x000354EA File Offset: 0x000344EA
		public string DisplayName
		{
			get
			{
				return (string)base.PropertyBag[ContactSchema.DisplayName];
			}
			set
			{
				base.PropertyBag[ContactSchema.DisplayName] = value;
			}
		}

		/// <summary>
		/// Gets the members of the contact group.
		/// </summary>
		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x0600130A RID: 4874 RVA: 0x000354FD File Offset: 0x000344FD
		[RequiredServerVersion(ExchangeVersion.Exchange2010)]
		public GroupMemberCollection Members
		{
			get
			{
				return (GroupMemberCollection)base.PropertyBag[ContactGroupSchema.Members];
			}
		}

		/// <summary>
		/// Binds to an existing contact group and loads the specified set of properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the contact group.</param>
		/// <param name="id">The Id of the contact group to bind to.</param>
		/// <param name="propertySet">The set of properties to load.</param>
		/// <returns>A ContactGroup instance representing the contact group corresponding to the specified Id.</returns>
		// Token: 0x0600130B RID: 4875 RVA: 0x00035514 File Offset: 0x00034514
		public new static ContactGroup Bind(ExchangeService service, ItemId id, PropertySet propertySet)
		{
			return service.BindToItem<ContactGroup>(id, propertySet);
		}

		/// <summary>
		/// Binds to an existing contact group and loads its first class properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the contact group.</param>
		/// <param name="id">The Id of the contact group to bind to.</param>
		/// <returns>A ContactGroup instance representing the contact group corresponding to the specified Id.</returns>
		// Token: 0x0600130C RID: 4876 RVA: 0x0003551E File Offset: 0x0003451E
		public new static ContactGroup Bind(ExchangeService service, ItemId id)
		{
			return ContactGroup.Bind(service, id, PropertySet.FirstClassProperties);
		}

		/// <summary>
		/// Internal method to return the schema associated with this type of object.
		/// </summary>
		/// <returns>The schema associated with this type of object.</returns>
		// Token: 0x0600130D RID: 4877 RVA: 0x0003552C File Offset: 0x0003452C
		internal override ServiceObjectSchema GetSchema()
		{
			return ContactGroupSchema.Instance;
		}

		/// <summary>
		/// Gets the minimum required server version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this service object type is supported.</returns>
		// Token: 0x0600130E RID: 4878 RVA: 0x00035533 File Offset: 0x00034533
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}

		/// <summary>
		/// Sets the subject.
		/// </summary>
		/// <param name="subject">The subject.</param>
		// Token: 0x0600130F RID: 4879 RVA: 0x00035536 File Offset: 0x00034536
		internal override void SetSubject(string subject)
		{
			throw new ServiceObjectPropertyException(Strings.PropertyIsReadOnly, ItemSchema.Subject);
		}
	}
}
