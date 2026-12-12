using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Services.Client.Metadata;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Values;

namespace System.Data.Services.Client
{
	/// <summary>
	/// represents the cached entity
	/// </summary>
	// Token: 0x0200011C RID: 284
	[DebuggerDisplay("State = {state}, Uri = {editLink}, Element = {entity.GetType().ToString()}")]
	public sealed class EntityDescriptor : Descriptor
	{
		/// <summary>
		/// Create a new instance of Entity descriptor.
		/// </summary>
		/// <param name="model">The client model</param>
		// Token: 0x06000946 RID: 2374 RVA: 0x0002598E File Offset: 0x00023B8E
		internal EntityDescriptor(ClientEdmModel model)
			: base(EntityStates.Unchanged)
		{
			this.Model = model;
		}

		/// <summary>Gets the URI that is the identity value of the entity.</summary>
		/// <returns>The <see cref="P:System.Data.Services.Client.EntityDescriptor.Identity" /> property corresponds to the identity element of the entry that represents the entity in the Atom response.</returns>
		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000947 RID: 2375 RVA: 0x0002599E File Offset: 0x00023B9E
		// (set) Token: 0x06000948 RID: 2376 RVA: 0x000259A6 File Offset: 0x00023BA6
		public string Identity
		{
			get
			{
				return this.identity;
			}
			internal set
			{
				Util.CheckArgumentNullAndEmpty(value, "Identity");
				this.identity = value;
				this.ParentForInsert = null;
				this.ParentPropertyForInsert = null;
				this.addToUri = null;
				this.identity = value;
			}
		}

		/// <summary>Gets the URI that is used to return the entity resource.</summary>
		/// <returns>A URI that returns the entity.</returns>
		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000949 RID: 2377 RVA: 0x000259D6 File Offset: 0x00023BD6
		// (set) Token: 0x0600094A RID: 2378 RVA: 0x000259DE File Offset: 0x00023BDE
		public Uri SelfLink
		{
			get
			{
				return this.selfLink;
			}
			internal set
			{
				this.selfLink = value;
			}
		}

		/// <summary>Gets the URI that modifies the entity.</summary>
		/// <returns>The edit link URI for the entity resource.</returns>
		// Token: 0x17000231 RID: 561
		// (get) Token: 0x0600094B RID: 2379 RVA: 0x000259E7 File Offset: 0x00023BE7
		// (set) Token: 0x0600094C RID: 2380 RVA: 0x000259EF File Offset: 0x00023BEF
		public Uri EditLink
		{
			get
			{
				return this.editLink;
			}
			internal set
			{
				this.editLink = value;
			}
		}

		/// <summary>Gets the URI that accesses the binary property data of the entity.</summary>
		/// <returns>A URI that accesses the binary property as a stream.</returns>
		/// <remarks>
		/// If the entity for the box is an MLE this property stores the content source URI of the MLE.
		/// That is, it stores the read URI for the associated MR.
		/// Setting it to non-null marks the entity as MLE.
		/// </remarks>
		// Token: 0x17000232 RID: 562
		// (get) Token: 0x0600094D RID: 2381 RVA: 0x000259F8 File Offset: 0x00023BF8
		// (set) Token: 0x0600094E RID: 2382 RVA: 0x00025A0F File Offset: 0x00023C0F
		public Uri ReadStreamUri
		{
			get
			{
				if (this.defaultStreamDescriptor == null)
				{
					return null;
				}
				return this.defaultStreamDescriptor.SelfLink;
			}
			internal set
			{
				if (value != null)
				{
					this.CreateDefaultStreamDescriptor().SelfLink = value;
				}
			}
		}

		/// <summary>Gets the URI that modifies the binary property data of the entity.</summary>
		/// <returns>The <see cref="P:System.Data.Services.Client.EntityDescriptor.EditStreamUri" /> property contains the edit-media link URI for the Media Resource that is associated with the entity, which is a Media Link Entry.</returns>
		/// <remarks>
		/// If the entity for the box is an MLE this property stores the edit-media link URI.
		/// That is, it stores the URI to send PUTs for the associated MR.
		/// Setting it to non-null marks the entity as MLE.
		/// </remarks>
		// Token: 0x17000233 RID: 563
		// (get) Token: 0x0600094F RID: 2383 RVA: 0x00025A26 File Offset: 0x00023C26
		// (set) Token: 0x06000950 RID: 2384 RVA: 0x00025A3D File Offset: 0x00023C3D
		public Uri EditStreamUri
		{
			get
			{
				if (this.defaultStreamDescriptor == null)
				{
					return null;
				}
				return this.defaultStreamDescriptor.EditLink;
			}
			internal set
			{
				if (value != null)
				{
					this.CreateDefaultStreamDescriptor().EditLink = value;
				}
			}
		}

		/// <summary>Gets the entity that contains the update data.</summary>
		/// <returns>An object that contains update data.</returns>
		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000951 RID: 2385 RVA: 0x00025A54 File Offset: 0x00023C54
		// (set) Token: 0x06000952 RID: 2386 RVA: 0x00025A5C File Offset: 0x00023C5C
		public object Entity
		{
			get
			{
				return this.entity;
			}
			internal set
			{
				this.entity = value;
				if (value != null)
				{
					IEdmType orCreateEdmType = this.Model.GetOrCreateEdmType(value.GetType());
					ClientTypeAnnotation clientTypeAnnotation = this.Model.GetClientTypeAnnotation(orCreateEdmType);
					this.EdmValue = new ClientEdmStructuredValue(value, this.Model, clientTypeAnnotation);
					if (clientTypeAnnotation.IsMediaLinkEntry)
					{
						this.CreateDefaultStreamDescriptor();
					}
				}
			}
		}

		/// <summary>Gets an eTag value that indicates the state of data targeted for update since the last call to <see cref="M:System.Data.Services.Client.DataServiceContext.SaveChanges" />.</summary>
		/// <returns>The state of data.</returns>
		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000953 RID: 2387 RVA: 0x00025AB4 File Offset: 0x00023CB4
		// (set) Token: 0x06000954 RID: 2388 RVA: 0x00025ABC File Offset: 0x00023CBC
		public string ETag { get; set; }

		/// <summary>Gets the eTag for the media resource associated with an entity that is a media link entry.</summary>
		/// <returns>A string value that indicates the state of data.</returns>
		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000955 RID: 2389 RVA: 0x00025AC5 File Offset: 0x00023CC5
		// (set) Token: 0x06000956 RID: 2390 RVA: 0x00025ADC File Offset: 0x00023CDC
		public string StreamETag
		{
			get
			{
				if (this.defaultStreamDescriptor == null)
				{
					return null;
				}
				return this.defaultStreamDescriptor.ETag;
			}
			internal set
			{
				this.CreateDefaultStreamDescriptor().ETag = value;
			}
		}

		/// <summary>Gets the parent entity that is related to the entity.</summary>
		/// <returns>An object that is the parent entity in the relationship link.</returns>
		/// <remarks>This is only set for entities added through AddRelateObject call</remarks>
		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000957 RID: 2391 RVA: 0x00025AEA File Offset: 0x00023CEA
		// (set) Token: 0x06000958 RID: 2392 RVA: 0x00025AF2 File Offset: 0x00023CF2
		public EntityDescriptor ParentForInsert { get; internal set; }

		/// <summary>Gets the name of the property of the entity that is a navigation property and links to the parent entity.</summary>
		/// <returns>The name of the parent property.</returns>
		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000959 RID: 2393 RVA: 0x00025AFB File Offset: 0x00023CFB
		// (set) Token: 0x0600095A RID: 2394 RVA: 0x00025B03 File Offset: 0x00023D03
		public string ParentPropertyForInsert { get; internal set; }

		/// <summary>Gets the name of the type in the data source to which the entity is mapped.</summary>
		/// <returns>A string that is the name of the data type.</returns>
		// Token: 0x17000239 RID: 569
		// (get) Token: 0x0600095B RID: 2395 RVA: 0x00025B0C File Offset: 0x00023D0C
		// (set) Token: 0x0600095C RID: 2396 RVA: 0x00025B14 File Offset: 0x00023D14
		public string ServerTypeName { get; internal set; }

		/// <summary>Returns a collection of links that are the relationships in which the entity participates.</summary>
		/// <returns>A <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" /> of <see cref="T:System.Data.Services.Client.LinkInfo" /> objects that represents links in which the entity participates.</returns>
		// Token: 0x1700023A RID: 570
		// (get) Token: 0x0600095D RID: 2397 RVA: 0x00025B1D File Offset: 0x00023D1D
		public ReadOnlyCollection<LinkInfo> LinkInfos
		{
			get
			{
				if (this.relatedEntityLinks != null)
				{
					return new ReadOnlyCollection<LinkInfo>(this.relatedEntityLinks.Values.ToList<LinkInfo>());
				}
				return new ReadOnlyCollection<LinkInfo>(new List<LinkInfo>(0));
			}
		}

		/// <summary>Returns a collection of named binary data streams that belong to the entity.</summary>
		/// <returns>A <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" /> of <see cref="T:System.Data.Services.Client.StreamDescriptor" /> objects that are the named binary data streams that belong to the entity.</returns>
		// Token: 0x1700023B RID: 571
		// (get) Token: 0x0600095E RID: 2398 RVA: 0x00025B48 File Offset: 0x00023D48
		public ReadOnlyCollection<StreamDescriptor> StreamDescriptors
		{
			get
			{
				if (this.streamDescriptors != null)
				{
					return new ReadOnlyCollection<StreamDescriptor>(this.streamDescriptors.Values.ToList<StreamDescriptor>());
				}
				return new ReadOnlyCollection<StreamDescriptor>(new List<StreamDescriptor>(0));
			}
		}

		/// <summary>Gets a collection of operation descriptors associated with the entity.</summary>
		/// <returns>A collection of operation descriptors associated with the entity.</returns>
		// Token: 0x1700023C RID: 572
		// (get) Token: 0x0600095F RID: 2399 RVA: 0x00025B73 File Offset: 0x00023D73
		public ReadOnlyCollection<OperationDescriptor> OperationDescriptors
		{
			get
			{
				if (this.operationDescriptors != null)
				{
					return new ReadOnlyCollection<OperationDescriptor>(this.operationDescriptors);
				}
				return new ReadOnlyCollection<OperationDescriptor>(new List<OperationDescriptor>());
			}
		}

		/// <summary>
		/// Gets the client model.
		/// </summary>
		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000960 RID: 2400 RVA: 0x00025B93 File Offset: 0x00023D93
		// (set) Token: 0x06000961 RID: 2401 RVA: 0x00025B9B File Offset: 0x00023D9B
		internal ClientEdmModel Model { get; private set; }

		/// <summary>Parent entity</summary>
		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000962 RID: 2402 RVA: 0x00025BA4 File Offset: 0x00023DA4
		internal object ParentEntity
		{
			get
			{
				if (this.ParentForInsert == null)
				{
					return null;
				}
				return this.ParentForInsert.entity;
			}
		}

		/// <summary>this is a entity</summary>
		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000963 RID: 2403 RVA: 0x00025BBB File Offset: 0x00023DBB
		internal override DescriptorKind DescriptorKind
		{
			get
			{
				return DescriptorKind.Entity;
			}
		}

		/// <summary>
		/// Returns true if the resource was inserted via its parent. E.g. POST customer(0)/Orders
		/// </summary>
		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000964 RID: 2404 RVA: 0x00025BBE File Offset: 0x00023DBE
		internal bool IsDeepInsert
		{
			get
			{
				return this.ParentForInsert != null;
			}
		}

		/// <summary>
		/// The stream which contains the new content for the MR associated with this MLE.
		/// This stream is used during SaveChanges to POST/PUT the MR.
		/// Setting it to non-null marks the entity as MLE.
		/// </summary>
		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000965 RID: 2405 RVA: 0x00025BCC File Offset: 0x00023DCC
		// (set) Token: 0x06000966 RID: 2406 RVA: 0x00025BE3 File Offset: 0x00023DE3
		internal DataServiceSaveStream SaveStream
		{
			get
			{
				if (this.defaultStreamDescriptor == null)
				{
					return null;
				}
				return this.defaultStreamDescriptor.SaveStream;
			}
			set
			{
				this.CreateDefaultStreamDescriptor().SaveStream = value;
			}
		}

		/// <summary>
		/// Describes whether the SaveStream is for Insert or Update.
		/// The value NoStream is for both non-MLEs and MLEs with unmodified stream.
		/// </summary>
		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000967 RID: 2407 RVA: 0x00025BF1 File Offset: 0x00023DF1
		// (set) Token: 0x06000968 RID: 2408 RVA: 0x00025C08 File Offset: 0x00023E08
		internal EntityStates StreamState
		{
			get
			{
				if (this.defaultStreamDescriptor == null)
				{
					return EntityStates.Unchanged;
				}
				return this.defaultStreamDescriptor.State;
			}
			set
			{
				this.defaultStreamDescriptor.State = value;
			}
		}

		/// <summary>
		/// Returns true if we know that the entity is MLE. Note that this does not include the information
		/// from the entity type. So if the entity was attributed with HasStream for example
		/// this boolean might not be aware of it.
		/// </summary>
		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000969 RID: 2409 RVA: 0x00025C16 File Offset: 0x00023E16
		internal bool IsMediaLinkEntry
		{
			get
			{
				return this.defaultStreamDescriptor != null;
			}
		}

		/// <summary>
		/// Returns true if the entry has been modified (and thus should participate in SaveChanges).
		/// </summary>
		// Token: 0x17000244 RID: 580
		// (get) Token: 0x0600096A RID: 2410 RVA: 0x00025C24 File Offset: 0x00023E24
		internal override bool IsModified
		{
			get
			{
				return base.IsModified || (this.defaultStreamDescriptor != null && this.defaultStreamDescriptor.SaveStream != null);
			}
		}

		/// <summary>
		/// entity descriptor instance containing metadata from responses, which hasn't been fully processed yet.
		/// </summary>
		// Token: 0x17000245 RID: 581
		// (get) Token: 0x0600096B RID: 2411 RVA: 0x00025C4B File Offset: 0x00023E4B
		// (set) Token: 0x0600096C RID: 2412 RVA: 0x00025C54 File Offset: 0x00023E54
		internal EntityDescriptor TransientEntityDescriptor
		{
			get
			{
				return this.transientEntityDescriptor;
			}
			set
			{
				if (this.transientEntityDescriptor == null)
				{
					this.transientEntityDescriptor = value;
				}
				else
				{
					AtomMaterializerLog.MergeEntityDescriptorInfo(this.transientEntityDescriptor, value, true, MergeOption.OverwriteChanges);
				}
				if (value.streamDescriptors != null && this.streamDescriptors != null)
				{
					foreach (StreamDescriptor streamDescriptor in value.streamDescriptors.Values)
					{
						StreamDescriptor streamDescriptor2;
						if (this.streamDescriptors.TryGetValue(streamDescriptor.Name, out streamDescriptor2))
						{
							streamDescriptor2.TransientNamedStreamInfo = streamDescriptor;
						}
					}
				}
			}
		}

		/// <summary>
		/// Returns the stream descriptor for the default stream associated with this entity.
		/// If this entity is not an MLE, then returns null;
		/// </summary>
		// Token: 0x17000246 RID: 582
		// (get) Token: 0x0600096D RID: 2413 RVA: 0x00025CF0 File Offset: 0x00023EF0
		internal StreamDescriptor DefaultStreamDescriptor
		{
			get
			{
				return this.defaultStreamDescriptor;
			}
		}

		/// <summary>
		/// Gets the edm structured value associated with this entity.
		/// </summary>
		// Token: 0x17000247 RID: 583
		// (get) Token: 0x0600096E RID: 2414 RVA: 0x00025CF8 File Offset: 0x00023EF8
		// (set) Token: 0x0600096F RID: 2415 RVA: 0x00025D00 File Offset: 0x00023F00
		internal IEdmStructuredValue EdmValue { get; private set; }

		/// <summary>
		/// The entity set name provided in either AttachTo or AddObject.
		/// </summary>
		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000970 RID: 2416 RVA: 0x00025D09 File Offset: 0x00023F09
		// (set) Token: 0x06000971 RID: 2417 RVA: 0x00025D11 File Offset: 0x00023F11
		internal string EntitySetName { get; set; }

		/// <summary>
		/// returns the most recent identity of the entity
		/// </summary>
		/// <returns>the identity of the entity, as returned in the latest response.</returns>
		// Token: 0x06000972 RID: 2418 RVA: 0x00025D1A File Offset: 0x00023F1A
		internal string GetLatestIdentity()
		{
			if (this.TransientEntityDescriptor != null && this.TransientEntityDescriptor.Identity != null)
			{
				return this.TransientEntityDescriptor.Identity;
			}
			return this.Identity;
		}

		/// <summary>return the most recent edit link for the entity</summary>
		/// <returns>the uri to edit the entity associated with the entity descriptor.</returns>
		// Token: 0x06000973 RID: 2419 RVA: 0x00025D43 File Offset: 0x00023F43
		internal Uri GetLatestEditLink()
		{
			if (this.TransientEntityDescriptor != null && this.TransientEntityDescriptor.EditLink != null)
			{
				return this.TransientEntityDescriptor.EditLink;
			}
			return this.EditLink;
		}

		/// <summary>return the most recent edit link for the MR associated with the entity</summary>
		/// <returns>the uri to edit the MR associated with the entity descriptor.</returns>
		// Token: 0x06000974 RID: 2420 RVA: 0x00025D72 File Offset: 0x00023F72
		internal Uri GetLatestEditStreamUri()
		{
			if (this.TransientEntityDescriptor != null && this.TransientEntityDescriptor.EditStreamUri != null)
			{
				return this.TransientEntityDescriptor.EditStreamUri;
			}
			return this.EditStreamUri;
		}

		/// <summary>return the most recent etag for the entity</summary>
		/// <returns>etag for the entity associated with the entity descriptor.</returns>
		// Token: 0x06000975 RID: 2421 RVA: 0x00025DA1 File Offset: 0x00023FA1
		internal string GetLatestETag()
		{
			if (this.TransientEntityDescriptor != null && !string.IsNullOrEmpty(this.TransientEntityDescriptor.ETag))
			{
				return this.TransientEntityDescriptor.ETag;
			}
			return this.ETag;
		}

		/// <summary>return the most return etag for the MR associated with the entity</summary>
		/// <returns>etag for the MR associated with the entity descriptor.</returns>
		// Token: 0x06000976 RID: 2422 RVA: 0x00025DCF File Offset: 0x00023FCF
		internal string GetLatestStreamETag()
		{
			if (this.TransientEntityDescriptor != null && !string.IsNullOrEmpty(this.TransientEntityDescriptor.StreamETag))
			{
				return this.TransientEntityDescriptor.StreamETag;
			}
			return this.StreamETag;
		}

		/// <summary>return the most recent type name of the entity as returned in the response payload.</summary>
		/// <returns>the type name of the entity as returned in the response payload.</returns>
		// Token: 0x06000977 RID: 2423 RVA: 0x00025DFD File Offset: 0x00023FFD
		internal string GetLatestServerTypeName()
		{
			if (this.TransientEntityDescriptor != null && !string.IsNullOrEmpty(this.TransientEntityDescriptor.ServerTypeName))
			{
				return this.TransientEntityDescriptor.ServerTypeName;
			}
			return this.ServerTypeName;
		}

		/// <summary>uri to edit the entity</summary>
		/// <param name="baseUriResolver">retrieves the baseUri to use for a given entity set.</param>
		/// <param name="queryLink">whether to return the query link or edit link</param>
		/// <returns>absolute uri which can be used to edit the entity</returns>
		// Token: 0x06000978 RID: 2424 RVA: 0x00025E2C File Offset: 0x0002402C
		internal Uri GetResourceUri(UriResolver baseUriResolver, bool queryLink)
		{
			if (this.ParentForInsert == null)
			{
				return this.GetLink(queryLink);
			}
			if (this.ParentForInsert.Identity == null)
			{
				Uri uri = UriUtil.CreateUri("$" + this.ParentForInsert.ChangeOrder.ToString(CultureInfo.InvariantCulture), UriKind.Relative);
				Uri orCreateAbsoluteUri = baseUriResolver.GetOrCreateAbsoluteUri(uri);
				Uri uri2 = UriUtil.CreateUri(this.ParentPropertyForInsert, UriKind.Relative);
				return UriUtil.CreateUri(orCreateAbsoluteUri, uri2);
			}
			LinkInfo linkInfo;
			if (this.ParentForInsert.TryGetLinkInfo(this.ParentPropertyForInsert, out linkInfo) && linkInfo.NavigationLink != null)
			{
				return linkInfo.NavigationLink;
			}
			return UriUtil.CreateUri(this.ParentForInsert.GetLink(queryLink), this.GetLink(queryLink));
		}

		/// <summary>is the entity the same as the source or target entity</summary>
		/// <param name="related">related end</param>
		/// <returns>true if same as source or target entity</returns>
		// Token: 0x06000979 RID: 2425 RVA: 0x00025EE2 File Offset: 0x000240E2
		internal bool IsRelatedEntity(LinkDescriptor related)
		{
			return this.entity == related.Source || this.entity == related.Target;
		}

		/// <summary>
		/// Return the related end for this resource. One should call this method, only if the resource is inserted via deep resource.
		/// </summary>
		/// <returns>returns the related end via which the resource was inserted.</returns>
		// Token: 0x0600097A RID: 2426 RVA: 0x00025F02 File Offset: 0x00024102
		internal LinkDescriptor GetRelatedEnd()
		{
			return new LinkDescriptor(this.ParentForInsert.entity, this.ParentPropertyForInsert, this.entity, this.Model);
		}

		/// <summary>
		/// clears all the changes - like closes the save stream, clears the transient entity descriptor.
		/// This method is called when the client is done with sending all the pending requests.
		/// </summary>
		// Token: 0x0600097B RID: 2427 RVA: 0x00025F26 File Offset: 0x00024126
		internal override void ClearChanges()
		{
			this.transientEntityDescriptor = null;
			this.CloseSaveStream();
		}

		/// <summary>
		/// Closes the save stream if there's any and sets it to null
		/// </summary>
		// Token: 0x0600097C RID: 2428 RVA: 0x00025F35 File Offset: 0x00024135
		internal void CloseSaveStream()
		{
			if (this.defaultStreamDescriptor != null)
			{
				this.defaultStreamDescriptor.CloseSaveStream();
			}
		}

		/// <summary>
		/// Add the given navigation link to the entity descriptor
		/// </summary>
		/// <param name="propertyName">name of the navigation property via which this entity is related to the other end.</param>
		/// <param name="navigationUri">uri that can be used to navigate from this entity to the other end.</param>
		// Token: 0x0600097D RID: 2429 RVA: 0x00025F4C File Offset: 0x0002414C
		internal void AddNavigationLink(string propertyName, Uri navigationUri)
		{
			LinkInfo linkInfo = this.GetLinkInfo(propertyName);
			linkInfo.NavigationLink = navigationUri;
		}

		/// <summary>
		/// Add the given association link to the entity descriptor
		/// </summary>
		/// <param name="propertyName">name of the navigation property via which this entity is related to the other end.</param>
		/// <param name="associationUri">uri that can be used to navigate associations for this property.</param>
		// Token: 0x0600097E RID: 2430 RVA: 0x00025F68 File Offset: 0x00024168
		internal void AddAssociationLink(string propertyName, Uri associationUri)
		{
			LinkInfo linkInfo = this.GetLinkInfo(propertyName);
			linkInfo.AssociationLink = associationUri;
		}

		/// <summary>
		/// Merges the given linkInfo to the entity descriptor, 
		/// overwrites existing links with new ones (coming from the payload)
		/// </summary>
		/// <param name="linkInfo">linkInfo</param>
		// Token: 0x0600097F RID: 2431 RVA: 0x00025F84 File Offset: 0x00024184
		internal void MergeLinkInfo(LinkInfo linkInfo)
		{
			if (this.relatedEntityLinks == null)
			{
				this.relatedEntityLinks = new Dictionary<string, LinkInfo>(StringComparer.Ordinal);
			}
			LinkInfo linkInfo2 = null;
			if (!this.relatedEntityLinks.TryGetValue(linkInfo.Name, out linkInfo2))
			{
				this.relatedEntityLinks[linkInfo.Name] = linkInfo;
				return;
			}
			if (linkInfo.AssociationLink != null)
			{
				linkInfo2.AssociationLink = linkInfo.AssociationLink;
			}
			if (linkInfo.NavigationLink != null)
			{
				linkInfo2.NavigationLink = linkInfo.NavigationLink;
			}
		}

		/// <summary>
		/// Try and get the navigation link. If the navigation link is not specified, then its used the self link of the entity and
		/// appends the property name.
		/// </summary>
		/// <param name="baseUriResolver">retrieves the appropriate baseUri for a given entitySet.</param>
		/// <param name="property">ClientProperty instance representing the navigation property.</param>
		/// <returns>returns the uri for the given link. If the link is not present, its uses the self link of the current entity and appends the navigation property name.</returns>
		// Token: 0x06000980 RID: 2432 RVA: 0x00026008 File Offset: 0x00024208
		internal Uri GetNavigationLink(UriResolver baseUriResolver, ClientPropertyAnnotation property)
		{
			LinkInfo linkInfo = null;
			Uri uri = null;
			if (this.TryGetLinkInfo(property.PropertyName, out linkInfo))
			{
				uri = linkInfo.NavigationLink;
			}
			if (uri == null)
			{
				Uri uri2 = UriUtil.CreateUri(property.PropertyName + (property.IsEntityCollection ? "()" : string.Empty), UriKind.Relative);
				uri = UriUtil.CreateUri(this.GetResourceUri(baseUriResolver, true), uri2);
			}
			return uri;
		}

		/// <summary>
		/// Returns the LinkInfo for the given navigation property. 
		/// </summary>
		/// <param name="propertyName">name of the navigation property </param>
		/// <param name="linkInfo"> LinkInfo for the navigation propery</param>
		/// <returns>true if LinkInfo is found for the navigation property, false if not found</returns>
		// Token: 0x06000981 RID: 2433 RVA: 0x0002606F File Offset: 0x0002426F
		internal bool TryGetLinkInfo(string propertyName, out LinkInfo linkInfo)
		{
			Util.CheckArgumentNullAndEmpty(propertyName, "propertyName");
			linkInfo = null;
			return (this.TransientEntityDescriptor != null && this.TransientEntityDescriptor.TryGetLinkInfo(propertyName, out linkInfo)) || (this.relatedEntityLinks != null && this.relatedEntityLinks.TryGetValue(propertyName, out linkInfo));
		}

		/// <summary>
		/// Check if there is a stream with this name. If yes, returns the information about that stream, otherwise add a streams with the given name.
		/// </summary>
		/// <param name="name">name of the stream.</param>
		/// <returns>an existing or new namedstreaminfo instance with the given name.</returns>
		// Token: 0x06000982 RID: 2434 RVA: 0x000260B0 File Offset: 0x000242B0
		internal StreamDescriptor AddStreamInfoIfNotPresent(string name)
		{
			if (this.streamDescriptors == null)
			{
				this.streamDescriptors = new Dictionary<string, StreamDescriptor>(StringComparer.Ordinal);
			}
			StreamDescriptor streamDescriptor;
			if (!this.streamDescriptors.TryGetValue(name, out streamDescriptor))
			{
				streamDescriptor = new StreamDescriptor(name, this);
				this.streamDescriptors.Add(name, streamDescriptor);
			}
			return streamDescriptor;
		}

		/// <summary>
		/// Adds an operation descriptor to the list of operation descriptors.
		/// </summary>
		/// <param name="operationDescriptor">the operation descriptor to add.</param>
		// Token: 0x06000983 RID: 2435 RVA: 0x000260FB File Offset: 0x000242FB
		internal void AddOperationDescriptor(OperationDescriptor operationDescriptor)
		{
			if (this.operationDescriptors == null)
			{
				this.operationDescriptors = new List<OperationDescriptor>();
			}
			this.operationDescriptors.Add(operationDescriptor);
		}

		/// <summary>
		/// Clears all operator descriptors
		/// </summary>
		// Token: 0x06000984 RID: 2436 RVA: 0x0002611C File Offset: 0x0002431C
		internal void ClearOperationDescriptors()
		{
			if (this.operationDescriptors != null)
			{
				this.operationDescriptors.Clear();
			}
		}

		/// <summary>
		/// Appends OperationDescriptors to the existing list of OperationDescriptors
		/// </summary>
		/// <param name="descriptors">List containing OperationDescriptors to add for this entityDescriptor</param>
		// Token: 0x06000985 RID: 2437 RVA: 0x00026131 File Offset: 0x00024331
		internal void AppendOperationalDescriptors(IEnumerable<OperationDescriptor> descriptors)
		{
			if (this.operationDescriptors == null)
			{
				this.operationDescriptors = new List<OperationDescriptor>();
			}
			this.operationDescriptors.AddRange(descriptors);
		}

		/// <summary>
		/// Gets the stream info with the given name.
		/// </summary>
		/// <param name="name">name of the stream.</param>
		/// <param name="namedStreamInfo">information about the stream with the given name.</param>
		/// <returns>true if there is a stream with the given name, otherwise returns false.</returns>
		// Token: 0x06000986 RID: 2438 RVA: 0x00026152 File Offset: 0x00024352
		internal bool TryGetNamedStreamInfo(string name, out StreamDescriptor namedStreamInfo)
		{
			namedStreamInfo = null;
			return this.streamDescriptors != null && this.streamDescriptors.TryGetValue(name, out namedStreamInfo);
		}

		/// <summary>
		/// Merges the given named stream info object.
		/// If the stream descriptor is already present, then this method merges the info from the given stream descriptor
		/// into the existing one, otherwise justs add this given stream descriptor to the list of stream descriptors for
		/// this entity.
		/// </summary>
		/// <param name="materializedStreamDescriptor">namedStreamInfo instance containing information about the stream.</param>
		// Token: 0x06000987 RID: 2439 RVA: 0x00026170 File Offset: 0x00024370
		internal void MergeStreamDescriptor(StreamDescriptor materializedStreamDescriptor)
		{
			if (this.streamDescriptors == null)
			{
				this.streamDescriptors = new Dictionary<string, StreamDescriptor>(StringComparer.Ordinal);
			}
			StreamDescriptor streamDescriptor = null;
			if (!this.streamDescriptors.TryGetValue(materializedStreamDescriptor.Name, out streamDescriptor))
			{
				this.streamDescriptors[materializedStreamDescriptor.Name] = materializedStreamDescriptor;
				materializedStreamDescriptor.EntityDescriptor = this;
				return;
			}
			StreamDescriptor.MergeStreamDescriptor(streamDescriptor, materializedStreamDescriptor);
		}

		/// <summary>
		/// Sets up the descriptor's parent descriptor and parent property. Only valid if the descriptor is in the Added state.
		/// </summary>
		/// <param name="parentDescriptor">The parent descriptor.</param>
		/// <param name="propertyForInsert">The property for insert.</param>
		// Token: 0x06000988 RID: 2440 RVA: 0x000261CD File Offset: 0x000243CD
		internal void SetParentForInsert(EntityDescriptor parentDescriptor, string propertyForInsert)
		{
			this.ParentForInsert = parentDescriptor;
			this.ParentPropertyForInsert = propertyForInsert;
		}

		/// <summary>
		/// Sets the entity set URI to use for inserting the entity tracked by this descriptor. Only valid if the descriptor is in the added state.
		/// </summary>
		/// <param name="entitySetInsertUri">The entity set insert URI.</param>
		// Token: 0x06000989 RID: 2441 RVA: 0x000261DD File Offset: 0x000243DD
		internal void SetEntitySetUriForInsert(Uri entitySetInsertUri)
		{
			this.addToUri = entitySetInsertUri;
		}

		/// <summary>
		/// Returns LinkInfo for the given property, if it does not exists than a new one is created.
		/// </summary>
		/// <param name="propertyName">name of the navigation property</param>
		/// <returns>LinkInfo for propertyName</returns>
		// Token: 0x0600098A RID: 2442 RVA: 0x000261E8 File Offset: 0x000243E8
		private LinkInfo GetLinkInfo(string propertyName)
		{
			if (this.relatedEntityLinks == null)
			{
				this.relatedEntityLinks = new Dictionary<string, LinkInfo>(StringComparer.Ordinal);
			}
			LinkInfo linkInfo = null;
			if (!this.relatedEntityLinks.TryGetValue(propertyName, out linkInfo))
			{
				linkInfo = new LinkInfo(propertyName);
				this.relatedEntityLinks[propertyName] = linkInfo;
			}
			return linkInfo;
		}

		/// <summary>
		/// In V1, we used to not support self links. Hence we used to use edit links as self links.
		/// IN V2, we are adding support for self links. But if there are not specified, we need to 
		/// fall back on the edit link.
		/// </summary>
		/// <param name="queryLink">whether to get query link or the edit link.</param>
		/// <returns>the query or the edit link, as specified in the <paramref name="queryLink" /> parameter.</returns>
		// Token: 0x0600098B RID: 2443 RVA: 0x00026234 File Offset: 0x00024434
		private Uri GetLink(bool queryLink)
		{
			if (queryLink && this.SelfLink != null)
			{
				return this.SelfLink;
			}
			Uri latestEditLink;
			if ((latestEditLink = this.GetLatestEditLink()) != null)
			{
				return latestEditLink;
			}
			if (base.State != EntityStates.Added)
			{
				throw new ArgumentNullException(Strings.EntityDescriptor_MissingSelfEditLink(this.identity));
			}
			if (this.addToUri != null)
			{
				return this.addToUri;
			}
			return UriUtil.CreateUri(this.ParentPropertyForInsert, UriKind.Relative);
		}

		/// <summary>
		/// Creates a default stream descriptor, if there is none yet, and returns it.
		/// If there is one already present, then returns the current instance.
		/// </summary>
		/// <returns>stream descriptor representing the default stream.</returns>
		// Token: 0x0600098C RID: 2444 RVA: 0x000262A6 File Offset: 0x000244A6
		private StreamDescriptor CreateDefaultStreamDescriptor()
		{
			if (this.defaultStreamDescriptor == null)
			{
				this.defaultStreamDescriptor = new StreamDescriptor(this);
			}
			return this.defaultStreamDescriptor;
		}

		/// <summary>uri to identitfy the entity</summary>
		/// <remarks>&lt;atom:id&gt;identity&lt;/id&gt;</remarks>
		// Token: 0x0400056B RID: 1387
		private string identity;

		/// <summary>entity</summary>
		// Token: 0x0400056C RID: 1388
		private object entity;

		/// <summary>tracks information about the default stream, if any.</summary>
		// Token: 0x0400056D RID: 1389
		private StreamDescriptor defaultStreamDescriptor;

		/// <summary>uri of the resource set to add the entity to during save</summary>
		// Token: 0x0400056E RID: 1390
		private Uri addToUri;

		/// <summary>uri to query the entity</summary>
		/// <remarks>&lt;atom:link rel="self" href="queryLink" /&gt;</remarks>
		// Token: 0x0400056F RID: 1391
		private Uri selfLink;

		/// <summary>uri to edit the entity. In case of deep add, this can also refer to the navigation property name.</summary>
		/// <remarks>&lt;atom:link rel="edit" href="editLink" /&gt;</remarks>
		// Token: 0x04000570 RID: 1392
		private Uri editLink;

		/// <summary>
		/// Contains the LinkInfo (navigation and relationship links) for navigation properties
		/// </summary>
		// Token: 0x04000571 RID: 1393
		private Dictionary<string, LinkInfo> relatedEntityLinks;

		/// <summary>
		/// entity descriptor instance which contains metadata from responses which haven't been fully processed/materialized yet.
		/// This is used only in non-batch SaveChanges scenario.
		/// </summary>
		// Token: 0x04000572 RID: 1394
		private EntityDescriptor transientEntityDescriptor;

		/// <summary>List of named streams for this entity</summary>
		// Token: 0x04000573 RID: 1395
		private Dictionary<string, StreamDescriptor> streamDescriptors;

		/// <summary>List of service operation descriptors for this entity.</summary>
		// Token: 0x04000574 RID: 1396
		private List<OperationDescriptor> operationDescriptors;
	}
}
