using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a generic folder.
	/// </summary>
	// Token: 0x0200018F RID: 399
	[ServiceObjectDefinition("Folder")]
	public class Folder : ServiceObject
	{
		/// <summary>
		/// Initializes an unsaved local instance of <see cref="T:Microsoft.Exchange.WebServices.Data.Folder" />. To bind to an existing folder, use Folder.Bind() instead.
		/// </summary>
		/// <param name="service">EWS service to which this object belongs.</param>
		// Token: 0x06001195 RID: 4501 RVA: 0x0003318A File Offset: 0x0003218A
		public Folder(ExchangeService service)
			: base(service)
		{
		}

		/// <summary>
		/// Binds to an existing folder, whatever its actual type is, and loads the specified set of properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the folder.</param>
		/// <param name="id">The Id of the folder to bind to.</param>
		/// <param name="propertySet">The set of properties to load.</param>
		/// <returns>A Folder instance representing the folder corresponding to the specified Id.</returns>
		// Token: 0x06001196 RID: 4502 RVA: 0x00033193 File Offset: 0x00032193
		public static Folder Bind(ExchangeService service, FolderId id, PropertySet propertySet)
		{
			return service.BindToFolder<Folder>(id, propertySet);
		}

		/// <summary>
		/// Binds to an existing folder, whatever its actual type is, and loads its first class properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the folder.</param>
		/// <param name="id">The Id of the folder to bind to.</param>
		/// <returns>A Folder instance representing the folder corresponding to the specified Id.</returns>
		// Token: 0x06001197 RID: 4503 RVA: 0x0003319D File Offset: 0x0003219D
		public static Folder Bind(ExchangeService service, FolderId id)
		{
			return Folder.Bind(service, id, PropertySet.FirstClassProperties);
		}

		/// <summary>
		/// Binds to an existing folder, whatever its actual type is, and loads the specified set of properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the folder.</param>
		/// <param name="name">The name of the folder to bind to.</param>
		/// <param name="propertySet">The set of properties to load.</param>
		/// <returns>A Folder instance representing the folder with the specified name.</returns>
		// Token: 0x06001198 RID: 4504 RVA: 0x000331AB File Offset: 0x000321AB
		public static Folder Bind(ExchangeService service, WellKnownFolderName name, PropertySet propertySet)
		{
			return Folder.Bind(service, new FolderId(name), propertySet);
		}

		/// <summary>
		/// Binds to an existing folder, whatever its actual type is, and loads its first class properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the folder.</param>
		/// <param name="name">The name of the folder to bind to.</param>
		/// <returns>A Folder instance representing the folder with the specified name.</returns>
		// Token: 0x06001199 RID: 4505 RVA: 0x000331BA File Offset: 0x000321BA
		public static Folder Bind(ExchangeService service, WellKnownFolderName name)
		{
			return Folder.Bind(service, new FolderId(name), PropertySet.FirstClassProperties);
		}

		/// <summary>
		/// Validates this instance.
		/// </summary>
		// Token: 0x0600119A RID: 4506 RVA: 0x000331CD File Offset: 0x000321CD
		internal override void Validate()
		{
			base.Validate();
			if (base.PropertyBag.Contains(FolderSchema.Permissions))
			{
				this.Permissions.Validate();
			}
		}

		/// <summary>
		/// Internal method to return the schema associated with this type of object.
		/// </summary>
		/// <returns>The schema associated with this type of object.</returns>
		// Token: 0x0600119B RID: 4507 RVA: 0x000331F2 File Offset: 0x000321F2
		internal override ServiceObjectSchema GetSchema()
		{
			return FolderSchema.Instance;
		}

		/// <summary>
		/// Gets the minimum required server version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this service object type is supported.</returns>
		// Token: 0x0600119C RID: 4508 RVA: 0x000331F9 File Offset: 0x000321F9
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}

		/// <summary>
		/// Gets the name of the change XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x0600119D RID: 4509 RVA: 0x000331FC File Offset: 0x000321FC
		internal override string GetChangeXmlElementName()
		{
			return "FolderChange";
		}

		/// <summary>
		/// Gets the name of the set field XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x0600119E RID: 4510 RVA: 0x00033203 File Offset: 0x00032203
		internal override string GetSetFieldXmlElementName()
		{
			return "SetFolderField";
		}

		/// <summary>
		/// Gets the name of the delete field XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x0600119F RID: 4511 RVA: 0x0003320A File Offset: 0x0003220A
		internal override string GetDeleteFieldXmlElementName()
		{
			return "DeleteFolderField";
		}

		/// <summary>
		/// Loads the specified set of properties on the object.
		/// </summary>
		/// <param name="propertySet">The properties to load.</param>
		// Token: 0x060011A0 RID: 4512 RVA: 0x00033211 File Offset: 0x00032211
		internal override void InternalLoad(PropertySet propertySet)
		{
			base.ThrowIfThisIsNew();
			base.Service.LoadPropertiesForFolder(this, propertySet);
		}

		/// <summary>
		/// Deletes the object.
		/// </summary>
		/// <param name="deleteMode">The deletion mode.</param>
		/// <param name="sendCancellationsMode">Indicates whether meeting cancellation messages should be sent.</param>
		/// <param name="affectedTaskOccurrences">Indicate which occurrence of a recurring task should be deleted.</param>
		// Token: 0x060011A1 RID: 4513 RVA: 0x00033226 File Offset: 0x00032226
		internal override void InternalDelete(DeleteMode deleteMode, SendCancellationsMode? sendCancellationsMode, AffectedTaskOccurrence? affectedTaskOccurrences)
		{
			base.ThrowIfThisIsNew();
			base.Service.DeleteFolder(this.Id, deleteMode);
		}

		/// <summary>
		/// Deletes the folder. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="deleteMode">Deletion mode.</param>
		// Token: 0x060011A2 RID: 4514 RVA: 0x00033240 File Offset: 0x00032240
		public void Delete(DeleteMode deleteMode)
		{
			this.InternalDelete(deleteMode, null, null);
		}

		/// <summary>
		/// Empties the folder. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="deleteMode">The deletion mode.</param>
		/// <param name="deleteSubFolders">Indicates whether sub-folders should also be deleted.</param>
		// Token: 0x060011A3 RID: 4515 RVA: 0x00033266 File Offset: 0x00032266
		public void Empty(DeleteMode deleteMode, bool deleteSubFolders)
		{
			base.ThrowIfThisIsNew();
			base.Service.EmptyFolder(this.Id, deleteMode, deleteSubFolders);
		}

		/// <summary>
		/// Marks all items in folder as read. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="suppressReadReceipts">If true, suppress sending read receipts for items.</param>
		// Token: 0x060011A4 RID: 4516 RVA: 0x00033281 File Offset: 0x00032281
		public void MarkAllItemsAsRead(bool suppressReadReceipts)
		{
			base.ThrowIfThisIsNew();
			base.Service.MarkAllItemsAsRead(this.Id, true, suppressReadReceipts);
		}

		/// <summary>
		/// Marks all items in folder as read. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="suppressReadReceipts">If true, suppress sending read receipts for items.</param>
		// Token: 0x060011A5 RID: 4517 RVA: 0x0003329C File Offset: 0x0003229C
		public void MarkAllItemsAsUnread(bool suppressReadReceipts)
		{
			base.ThrowIfThisIsNew();
			base.Service.MarkAllItemsAsRead(this.Id, false, suppressReadReceipts);
		}

		/// <summary>
		/// Saves this folder in a specific folder. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="parentFolderId">The Id of the folder in which to save this folder.</param>
		// Token: 0x060011A6 RID: 4518 RVA: 0x000332B7 File Offset: 0x000322B7
		public void Save(FolderId parentFolderId)
		{
			base.ThrowIfThisIsNotNew();
			EwsUtilities.ValidateParam(parentFolderId, "parentFolderId");
			if (base.IsDirty)
			{
				base.Service.CreateFolder(this, parentFolderId);
			}
		}

		/// <summary>
		/// Saves this folder in a specific folder. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="parentFolderName">The name of the folder in which to save this folder.</param>
		// Token: 0x060011A7 RID: 4519 RVA: 0x000332DF File Offset: 0x000322DF
		public void Save(WellKnownFolderName parentFolderName)
		{
			this.Save(new FolderId(parentFolderName));
		}

		/// <summary>
		/// Applies the local changes that have been made to this folder. Calling this method results in a call to EWS.
		/// </summary>
		// Token: 0x060011A8 RID: 4520 RVA: 0x000332ED File Offset: 0x000322ED
		public void Update()
		{
			if (base.IsDirty && base.PropertyBag.GetIsUpdateCallNecessary())
			{
				base.Service.UpdateFolder(this);
			}
		}

		/// <summary>
		/// Copies this folder into a specific folder. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="destinationFolderId">The Id of the folder in which to copy this folder.</param>
		/// <returns>A Folder representing the copy of this folder.</returns>
		// Token: 0x060011A9 RID: 4521 RVA: 0x00033310 File Offset: 0x00032310
		public Folder Copy(FolderId destinationFolderId)
		{
			base.ThrowIfThisIsNew();
			EwsUtilities.ValidateParam(destinationFolderId, "destinationFolderId");
			return base.Service.CopyFolder(this.Id, destinationFolderId);
		}

		/// <summary>
		/// Copies this folder into the specified folder. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="destinationFolderName">The name of the folder in which to copy this folder.</param>
		/// <returns>A Folder representing the copy of this folder.</returns>
		// Token: 0x060011AA RID: 4522 RVA: 0x00033335 File Offset: 0x00032335
		public Folder Copy(WellKnownFolderName destinationFolderName)
		{
			return this.Copy(new FolderId(destinationFolderName));
		}

		/// <summary>
		/// Moves this folder to a specific folder. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="destinationFolderId">The Id of the folder in which to move this folder.</param>
		/// <returns>A new folder representing this folder in its new location. After Move completes, this folder does not exist anymore.</returns>
		// Token: 0x060011AB RID: 4523 RVA: 0x00033343 File Offset: 0x00032343
		public Folder Move(FolderId destinationFolderId)
		{
			base.ThrowIfThisIsNew();
			EwsUtilities.ValidateParam(destinationFolderId, "destinationFolderId");
			return base.Service.MoveFolder(this.Id, destinationFolderId);
		}

		/// <summary>
		/// Moves this folder to the specified folder. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="destinationFolderName">The name of the folder in which to move this folder.</param>
		/// <returns>A new folder representing this folder in its new location. After Move completes, this folder does not exist anymore.</returns>
		// Token: 0x060011AC RID: 4524 RVA: 0x00033368 File Offset: 0x00032368
		public Folder Move(WellKnownFolderName destinationFolderName)
		{
			return this.Move(new FolderId(destinationFolderName));
		}

		/// <summary>
		/// Find items.
		/// </summary>
		/// <typeparam name="TItem">The type of the item.</typeparam>
		/// <param name="queryString">query string to be used for indexed search</param>
		/// <param name="view">The view controlling the number of items returned.</param>
		/// <param name="groupBy">The group by.</param>
		/// <returns>FindItems response collection.</returns>
		// Token: 0x060011AD RID: 4525 RVA: 0x00033378 File Offset: 0x00032378
		internal ServiceResponseCollection<FindItemResponse<TItem>> InternalFindItems<TItem>(string queryString, ViewBase view, Grouping groupBy) where TItem : Item
		{
			base.ThrowIfThisIsNew();
			return base.Service.FindItems<TItem>(new FolderId[] { this.Id }, null, queryString, view, groupBy, ServiceErrorHandling.ThrowOnError);
		}

		/// <summary>
		/// Find items.
		/// </summary>
		/// <typeparam name="TItem">The type of the item.</typeparam>
		/// <param name="searchFilter">The search filter. Available search filter classes
		/// include SearchFilter.IsEqualTo, SearchFilter.ContainsSubstring and 
		/// SearchFilter.SearchFilterCollection</param>
		/// <param name="view">The view controlling the number of items returned.</param>
		/// <param name="groupBy">The group by.</param>
		/// <returns>FindItems response collection.</returns>
		// Token: 0x060011AE RID: 4526 RVA: 0x000333AC File Offset: 0x000323AC
		internal ServiceResponseCollection<FindItemResponse<TItem>> InternalFindItems<TItem>(SearchFilter searchFilter, ViewBase view, Grouping groupBy) where TItem : Item
		{
			base.ThrowIfThisIsNew();
			return base.Service.FindItems<TItem>(new FolderId[] { this.Id }, searchFilter, null, view, groupBy, ServiceErrorHandling.ThrowOnError);
		}

		/// <summary>
		/// Obtains a list of items by searching the contents of this folder. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="searchFilter">The search filter. Available search filter classes
		/// include SearchFilter.IsEqualTo, SearchFilter.ContainsSubstring and 
		/// SearchFilter.SearchFilterCollection</param>
		/// <param name="view">The view controlling the number of items returned.</param>
		/// <returns>An object representing the results of the search operation.</returns>
		// Token: 0x060011AF RID: 4527 RVA: 0x000333E0 File Offset: 0x000323E0
		public FindItemsResults<Item> FindItems(SearchFilter searchFilter, ItemView view)
		{
			EwsUtilities.ValidateParamAllowNull(searchFilter, "searchFilter");
			ServiceResponseCollection<FindItemResponse<Item>> serviceResponseCollection = this.InternalFindItems<Item>(searchFilter, view, null);
			return serviceResponseCollection[0].Results;
		}

		/// <summary>
		/// Obtains a list of items by searching the contents of this folder. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="queryString">query string to be used for indexed search</param>
		/// <param name="view">The view controlling the number of items returned.</param>
		/// <returns>An object representing the results of the search operation.</returns>
		// Token: 0x060011B0 RID: 4528 RVA: 0x00033410 File Offset: 0x00032410
		public FindItemsResults<Item> FindItems(string queryString, ItemView view)
		{
			EwsUtilities.ValidateParamAllowNull(queryString, "queryString");
			ServiceResponseCollection<FindItemResponse<Item>> serviceResponseCollection = this.InternalFindItems<Item>(queryString, view, null);
			return serviceResponseCollection[0].Results;
		}

		/// <summary>
		/// Obtains a list of items by searching the contents of this folder. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="view">The view controlling the number of items returned.</param>
		/// <returns>An object representing the results of the search operation.</returns>
		// Token: 0x060011B1 RID: 4529 RVA: 0x00033440 File Offset: 0x00032440
		public FindItemsResults<Item> FindItems(ItemView view)
		{
			ServiceResponseCollection<FindItemResponse<Item>> serviceResponseCollection = this.InternalFindItems<Item>(null, view, null);
			return serviceResponseCollection[0].Results;
		}

		/// <summary>
		/// Obtains a grouped list of items by searching the contents of this folder. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="searchFilter">The search filter. Available search filter classes
		/// include SearchFilter.IsEqualTo, SearchFilter.ContainsSubstring and 
		/// SearchFilter.SearchFilterCollection</param>
		/// <param name="view">The view controlling the number of items returned.</param>
		/// <param name="groupBy">The grouping criteria.</param>
		/// <returns>A collection of grouped items representing the contents of this folder.</returns>
		// Token: 0x060011B2 RID: 4530 RVA: 0x00033464 File Offset: 0x00032464
		public GroupedFindItemsResults<Item> FindItems(SearchFilter searchFilter, ItemView view, Grouping groupBy)
		{
			EwsUtilities.ValidateParam(groupBy, "groupBy");
			EwsUtilities.ValidateParamAllowNull(searchFilter, "searchFilter");
			ServiceResponseCollection<FindItemResponse<Item>> serviceResponseCollection = this.InternalFindItems<Item>(searchFilter, view, groupBy);
			return serviceResponseCollection[0].GroupedFindResults;
		}

		/// <summary>
		/// Obtains a grouped list of items by searching the contents of this folder. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="queryString">query string to be used for indexed search</param>
		/// <param name="view">The view controlling the number of items returned.</param>
		/// <param name="groupBy">The grouping criteria.</param>
		/// <returns>A collection of grouped items representing the contents of this folder.</returns>
		// Token: 0x060011B3 RID: 4531 RVA: 0x000334A0 File Offset: 0x000324A0
		public GroupedFindItemsResults<Item> FindItems(string queryString, ItemView view, Grouping groupBy)
		{
			EwsUtilities.ValidateParam(groupBy, "groupBy");
			ServiceResponseCollection<FindItemResponse<Item>> serviceResponseCollection = this.InternalFindItems<Item>(queryString, view, groupBy);
			return serviceResponseCollection[0].GroupedFindResults;
		}

		/// <summary>
		/// Obtains a list of folders by searching the sub-folders of this folder. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="view">The view controlling the number of folders returned.</param>
		/// <returns>An object representing the results of the search operation.</returns>
		// Token: 0x060011B4 RID: 4532 RVA: 0x000334CE File Offset: 0x000324CE
		public FindFoldersResults FindFolders(FolderView view)
		{
			base.ThrowIfThisIsNew();
			return base.Service.FindFolders(this.Id, view);
		}

		/// <summary>
		/// Obtains a list of folders by searching the sub-folders of this folder. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="searchFilter">The search filter. Available search filter classes
		/// include SearchFilter.IsEqualTo, SearchFilter.ContainsSubstring and 
		/// SearchFilter.SearchFilterCollection</param>
		/// <param name="view">The view controlling the number of folders returned.</param>
		/// <returns>An object representing the results of the search operation.</returns>
		// Token: 0x060011B5 RID: 4533 RVA: 0x000334E8 File Offset: 0x000324E8
		public FindFoldersResults FindFolders(SearchFilter searchFilter, FolderView view)
		{
			base.ThrowIfThisIsNew();
			return base.Service.FindFolders(this.Id, searchFilter, view);
		}

		/// <summary>
		/// Obtains a grouped list of items by searching the contents of this folder. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="view">The view controlling the number of items returned.</param>
		/// <param name="groupBy">The grouping criteria.</param>
		/// <returns>A collection of grouped items representing the contents of this folder.</returns>
		// Token: 0x060011B6 RID: 4534 RVA: 0x00033503 File Offset: 0x00032503
		public GroupedFindItemsResults<Item> FindItems(ItemView view, Grouping groupBy)
		{
			EwsUtilities.ValidateParam(groupBy, "groupBy");
			return this.FindItems(null, view, groupBy);
		}

		/// <summary>
		/// Get the property definition for the Id property.
		/// </summary>
		/// <returns>A PropertyDefinition instance.</returns>
		// Token: 0x060011B7 RID: 4535 RVA: 0x00033519 File Offset: 0x00032519
		internal override PropertyDefinition GetIdPropertyDefinition()
		{
			return FolderSchema.Id;
		}

		/// <summary>
		/// Sets the extended property.
		/// </summary>
		/// <param name="extendedPropertyDefinition">The extended property definition.</param>
		/// <param name="value">The value.</param>
		// Token: 0x060011B8 RID: 4536 RVA: 0x00033520 File Offset: 0x00032520
		public void SetExtendedProperty(ExtendedPropertyDefinition extendedPropertyDefinition, object value)
		{
			this.ExtendedProperties.SetExtendedProperty(extendedPropertyDefinition, value);
		}

		/// <summary>
		/// Removes an extended property.
		/// </summary>
		/// <param name="extendedPropertyDefinition">The extended property definition.</param>
		/// <returns>True if property was removed.</returns>
		// Token: 0x060011B9 RID: 4537 RVA: 0x0003352F File Offset: 0x0003252F
		public bool RemoveExtendedProperty(ExtendedPropertyDefinition extendedPropertyDefinition)
		{
			return this.ExtendedProperties.RemoveExtendedProperty(extendedPropertyDefinition);
		}

		/// <summary>
		/// Gets a list of extended properties defined on this object.
		/// </summary>
		/// <returns>Extended properties collection.</returns>
		// Token: 0x060011BA RID: 4538 RVA: 0x0003353D File Offset: 0x0003253D
		internal override ExtendedPropertyCollection GetExtendedProperties()
		{
			return this.ExtendedProperties;
		}

		/// <summary>
		/// Gets the Id of the folder.
		/// </summary>
		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x060011BB RID: 4539 RVA: 0x00033545 File Offset: 0x00032545
		public FolderId Id
		{
			get
			{
				return (FolderId)base.PropertyBag[this.GetIdPropertyDefinition()];
			}
		}

		/// <summary>
		/// Gets the Id of this folder's parent folder.
		/// </summary>
		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x060011BC RID: 4540 RVA: 0x0003355D File Offset: 0x0003255D
		public FolderId ParentFolderId
		{
			get
			{
				return (FolderId)base.PropertyBag[FolderSchema.ParentFolderId];
			}
		}

		/// <summary>
		/// Gets the number of child folders this folder has.
		/// </summary>
		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x060011BD RID: 4541 RVA: 0x00033574 File Offset: 0x00032574
		public int ChildFolderCount
		{
			get
			{
				return (int)base.PropertyBag[FolderSchema.ChildFolderCount];
			}
		}

		/// <summary>
		/// Gets or sets the display name of the folder.
		/// </summary>
		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x060011BE RID: 4542 RVA: 0x0003358B File Offset: 0x0003258B
		// (set) Token: 0x060011BF RID: 4543 RVA: 0x000335A2 File Offset: 0x000325A2
		public string DisplayName
		{
			get
			{
				return (string)base.PropertyBag[FolderSchema.DisplayName];
			}
			set
			{
				base.PropertyBag[FolderSchema.DisplayName] = value;
			}
		}

		/// <summary>
		/// Gets or sets the custom class name of this folder.
		/// </summary>
		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x060011C0 RID: 4544 RVA: 0x000335B5 File Offset: 0x000325B5
		// (set) Token: 0x060011C1 RID: 4545 RVA: 0x000335CC File Offset: 0x000325CC
		public string FolderClass
		{
			get
			{
				return (string)base.PropertyBag[FolderSchema.FolderClass];
			}
			set
			{
				base.PropertyBag[FolderSchema.FolderClass] = value;
			}
		}

		/// <summary>
		/// Gets the total number of items contained in the folder.
		/// </summary>
		// Token: 0x170003AA RID: 938
		// (get) Token: 0x060011C2 RID: 4546 RVA: 0x000335DF File Offset: 0x000325DF
		public int TotalCount
		{
			get
			{
				return (int)base.PropertyBag[FolderSchema.TotalCount];
			}
		}

		/// <summary>
		/// Gets a list of extended properties associated with the folder.
		/// </summary>
		// Token: 0x170003AB RID: 939
		// (get) Token: 0x060011C3 RID: 4547 RVA: 0x000335F6 File Offset: 0x000325F6
		public ExtendedPropertyCollection ExtendedProperties
		{
			get
			{
				return (ExtendedPropertyCollection)base.PropertyBag[ServiceObjectSchema.ExtendedProperties];
			}
		}

		/// <summary>
		/// Gets the Email Lifecycle Management (ELC) information associated with the folder.
		/// </summary>
		// Token: 0x170003AC RID: 940
		// (get) Token: 0x060011C4 RID: 4548 RVA: 0x0003360D File Offset: 0x0003260D
		public ManagedFolderInformation ManagedFolderInformation
		{
			get
			{
				return (ManagedFolderInformation)base.PropertyBag[FolderSchema.ManagedFolderInformation];
			}
		}

		/// <summary>
		/// Gets a value indicating the effective rights the current authenticated user has on the folder.
		/// </summary>
		// Token: 0x170003AD RID: 941
		// (get) Token: 0x060011C5 RID: 4549 RVA: 0x00033624 File Offset: 0x00032624
		public EffectiveRights EffectiveRights
		{
			get
			{
				return (EffectiveRights)base.PropertyBag[FolderSchema.EffectiveRights];
			}
		}

		/// <summary>
		/// Gets a list of permissions for the folder.
		/// </summary>
		// Token: 0x170003AE RID: 942
		// (get) Token: 0x060011C6 RID: 4550 RVA: 0x0003363B File Offset: 0x0003263B
		public FolderPermissionCollection Permissions
		{
			get
			{
				return (FolderPermissionCollection)base.PropertyBag[FolderSchema.Permissions];
			}
		}

		/// <summary>
		/// Gets the number of unread items in the folder.
		/// </summary>
		// Token: 0x170003AF RID: 943
		// (get) Token: 0x060011C7 RID: 4551 RVA: 0x00033652 File Offset: 0x00032652
		public int UnreadCount
		{
			get
			{
				return (int)base.PropertyBag[FolderSchema.UnreadCount];
			}
		}

		/// <summary>
		/// Gets or sets the policy tag.
		/// </summary>
		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x060011C8 RID: 4552 RVA: 0x00033669 File Offset: 0x00032669
		// (set) Token: 0x060011C9 RID: 4553 RVA: 0x00033680 File Offset: 0x00032680
		public PolicyTag PolicyTag
		{
			get
			{
				return (PolicyTag)base.PropertyBag[FolderSchema.PolicyTag];
			}
			set
			{
				base.PropertyBag[FolderSchema.PolicyTag] = value;
			}
		}

		/// <summary>
		/// Gets or sets the archive tag.
		/// </summary>
		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x060011CA RID: 4554 RVA: 0x00033693 File Offset: 0x00032693
		// (set) Token: 0x060011CB RID: 4555 RVA: 0x000336AA File Offset: 0x000326AA
		public ArchiveTag ArchiveTag
		{
			get
			{
				return (ArchiveTag)base.PropertyBag[FolderSchema.ArchiveTag];
			}
			set
			{
				base.PropertyBag[FolderSchema.ArchiveTag] = value;
			}
		}

		/// <summary>
		/// Gets the name of the well known folder.
		/// </summary>
		/// <value>The name of the well known folder.</value>
		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x060011CC RID: 4556 RVA: 0x000336BD File Offset: 0x000326BD
		public WellKnownFolderName? WellKnownFolderName
		{
			get
			{
				return (WellKnownFolderName?)base.PropertyBag[FolderSchema.WellKnownFolderName];
			}
		}
	}
}
