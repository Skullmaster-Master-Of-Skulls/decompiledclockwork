using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Services.Client.Metadata;
using System.Data.Services.Common;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Reflection;
using System.Xml.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Values;
using Microsoft.Data.OData;

namespace System.Data.Services.Client
{
	/// <summary>
	/// The <see cref="T:System.Data.Services.Client.DataServiceContext" /> represents the runtime context of the data service.
	/// </summary>
	// Token: 0x0200012D RID: 301
	public class DataServiceContext
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Services.Client.DataServiceContext" /> class.</summary>
		/// <remarks>It is expected that the BaseUri or ResolveEntitySet properties will be set before using the newly created context.</remarks>
		// Token: 0x06000A19 RID: 2585 RVA: 0x00028D50 File Offset: 0x00026F50
		public DataServiceContext()
			: this(null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Services.Client.DataServiceContext" /> class with the specified <paramref name="serviceRoot" />.</summary>
		/// <param name="serviceRoot">An absolute URI that identifies the root of a data service.</param>
		/// <exception cref="T:System.ArgumentNullException">When the <paramref name="serviceRoot" /> is null.</exception>
		/// <exception cref="T:System.ArgumentException">If the <paramref name="serviceRoot" /> is not an absolute URI -or-If the <paramref name="serviceRoot" /> is a well formed URI without a query or query fragment.</exception>
		/// <remarks>
		/// The library expects the Uri to point to the root of a data service,
		/// but does not issue a request to validate it does indeed identify the root of a service.
		/// If the Uri does not identify the root of the service, the behavior of the client library is undefined.    
		/// A Uri provided with a trailing slash is equivalent to one without such a trailing character.
		/// With Silverlight, the <paramref name="serviceRoot" /> can be a relative Uri
		/// that will be combined with System.Windows.Browser.HtmlPage.Document.DocumentUri.
		/// </remarks>
		// Token: 0x06000A1A RID: 2586 RVA: 0x00028D59 File Offset: 0x00026F59
		public DataServiceContext(Uri serviceRoot)
			: this(serviceRoot, DataServiceProtocolVersion.V2)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Services.Client.DataServiceContext" /> class with the specified <paramref name="serviceRoot" /> and targeting the specific <paramref name="maxProtocolVersion" />.</summary>
		/// <param name="serviceRoot">An absolute URI that identifies the root of a data service.</param>
		/// <param name="maxProtocolVersion">A <see cref="T:System.Data.Services.Common.DataServiceProtocolVersion" /> value that is the maximum protocol version that the client understands.</param>
		/// <remarks>
		/// The library expects the Uri to point to the root of a data service,
		/// but does not issue a request to validate it does indeed identify the root of a service.
		/// If the Uri does not identify the root of the service, the behavior of the client library is undefined. 
		/// A Uri provided with a trailing slash is equivalent to one without such a trailing character.
		/// With Silverlight, the <paramref name="serviceRoot" /> can be a relative Uri
		/// that will be combined with System.Windows.Browser.HtmlPage.Document.DocumentUri.
		/// </remarks>
		// Token: 0x06000A1B RID: 2587 RVA: 0x00028D63 File Offset: 0x00026F63
		public DataServiceContext(Uri serviceRoot, DataServiceProtocolVersion maxProtocolVersion)
			: this(serviceRoot, maxProtocolVersion, DataServiceContext.ClientEdmModelCache.GetModel(maxProtocolVersion))
		{
		}

		/// <summary>
		/// Instantiates a new context with the specified <paramref name="serviceRoot" /> Uri.
		/// The library expects the Uri to point to the root of a data service,
		/// but does not issue a request to validate it does indeed identify the root of a service.
		/// If the Uri does not identify the root of the service, the behavior of the client library is undefined.    
		/// </summary>
		/// <param name="serviceRoot">
		/// An absolute, well formed http or https URI without a query or fragment which identifies the root of a data service.
		/// A Uri provided with a trailing slash is equivalent to one without such a trailing character
		/// </param>
		/// <param name="maxProtocolVersion">max protocol version that the client understands.</param>
		/// <param name="model">The client edm model to use. Provided for testability.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">If the <paramref name="maxProtocolVersion" /> is not a valid value.</exception>
		/// <remarks>
		/// With Silverlight, the <paramref name="serviceRoot" /> can be a relative Uri
		/// that will be combined with System.Windows.Browser.HtmlPage.Document.DocumentUri.
		/// </remarks>
		// Token: 0x06000A1C RID: 2588 RVA: 0x00028D74 File Offset: 0x00026F74
		internal DataServiceContext(Uri serviceRoot, DataServiceProtocolVersion maxProtocolVersion, ClientEdmModel model)
		{
			this.model = model;
			this.baseUriResolver = UriResolver.CreateFromBaseUri(serviceRoot, "serviceRoot");
			this.maxProtocolVersion = Util.CheckEnumerationValue(maxProtocolVersion, "maxProtocolVersion");
			this.mergeOption = MergeOption.AppendOnly;
			this.dataNamespace = "http://schemas.microsoft.com/ado/2007/08/dataservices";
			this.entityTracker = new EntityTracker(model);
			this.typeScheme = new Uri("http://schemas.microsoft.com/ado/2007/08/dataservices/scheme");
			this.MaxProtocolVersionAsVersion = Util.GetVersionFromMaxProtocolVersion(maxProtocolVersion);
			this.formatTracker = new DataServiceClientFormat(this);
			this.urlConventions = DataServiceUrlConventions.Default;
			this.Configurations = new DataServiceClientConfigurations(this);
			this.httpStack = HttpStack.Auto;
			this.UsePostTunneling = false;
		}

		/// <summary>Occurs when a new <see cref="T:System.Net.HttpWebRequest" /> has been created.</summary>
		/// <remarks>
		/// This event is fired before a request is sent to the server, giving
		/// the handler the opportunity to inspect, adjust and/or replace the
		/// WebRequest object used to perform the request.
		/// When calling BeginSaveChanges and not using SaveChangesOptions.Batch and SaveChangesOptions.BatchWithIndependentOperations,
		/// this event may be raised from a different thread.
		/// </remarks>
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000A1D RID: 2589 RVA: 0x00028E1C File Offset: 0x0002701C
		// (remove) Token: 0x06000A1E RID: 2590 RVA: 0x00028E71 File Offset: 0x00027071
		[Obsolete("SendingRequest2 has been deprecated in favor of SendingRequest2.")]
		public event EventHandler<SendingRequestEventArgs> SendingRequest
		{
			add
			{
				if (this.HasBuildingRequestEventHandlers)
				{
					throw new DataServiceClientException(Strings.Context_BuildingRequestAndSendingRequestCannotBeUsedTogether);
				}
				if (this.Configurations.RequestPipeline.HasOnMessageCreating)
				{
					throw new DataServiceClientException(Strings.Context_SendingRequest_InvalidWhenUsingOnMessageCreating);
				}
				this.Configurations.RequestPipeline.ContextUsingSendingRequest = true;
				this.InnerSendingRequest += value;
			}
			remove
			{
				this.InnerSendingRequest -= value;
			}
		}

		/// <summary>
		/// This event is fired before a request is sent to the server, giving
		/// the handler the opportunity to inspect, adjust and/or replace the
		/// WebRequest object used to perform the request.
		/// </summary>
		/// <remarks>
		/// When calling BeginSaveChanges and not using SaveChangesOptions.Batch and SaveChangesOptions.BatchWithIndependentOperations,
		/// this event may be raised from a different thread.
		/// </remarks>
		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000A1F RID: 2591 RVA: 0x00028E7C File Offset: 0x0002707C
		// (remove) Token: 0x06000A20 RID: 2592 RVA: 0x00028EB4 File Offset: 0x000270B4
		public event EventHandler<SendingRequest2EventArgs> SendingRequest2;

		/// <summary>
		/// This event is fired before a request message object is built, giving 
		/// the handler the opportunity to inspect, adjust and/or replace some
		/// request information before the message is built. This event should be 
		/// used to modify the outgoing Url of the request or alter request headers. 
		/// After the request is built, other modifications on the WebRequest object can be made
		/// in SendingRequest2.
		/// </summary>
		/// <remarks>
		/// When calling BeginSaveChanges and not using SaveChangesOptions.Batch and SaveChangesOptions.BatchWithIndependentOperations,
		/// this event may be raised from a different thread.
		/// </remarks>
		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000A21 RID: 2593 RVA: 0x00028EE9 File Offset: 0x000270E9
		// (remove) Token: 0x06000A22 RID: 2594 RVA: 0x00028F05 File Offset: 0x00027105
		public event EventHandler<BuildingRequestEventArgs> BuildingRequest
		{
			add
			{
				if (this.InnerSendingRequest != null)
				{
					throw new DataServiceClientException(Strings.Context_BuildingRequestAndSendingRequestCannotBeUsedTogether);
				}
				this.InnerBuildingRequest += value;
			}
			remove
			{
				this.InnerBuildingRequest -= value;
			}
		}

		/// <summary>Occurs after entity data has been completely read into the entity object.</summary>
		/// <remarks>
		/// This event fires once an entry has been read into a .NET object
		/// but before the serializer returns to the caller, giving handlers
		/// an opporunity to read further information from the incoming ATOM
		/// entry and updating the object.
		/// This event should only be raised from the thread that was used to
		/// invoke Execute, EndExecute, SaveChanges, EndSaveChanges.
		/// </remarks>
		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000A23 RID: 2595 RVA: 0x00028F0E File Offset: 0x0002710E
		// (remove) Token: 0x06000A24 RID: 2596 RVA: 0x00028F27 File Offset: 0x00027127
		public event EventHandler<ReadingWritingEntityEventArgs> ReadingEntity
		{
			add
			{
				this.CheckUsingAtom();
				this.Configurations.ResponsePipeline.ReadingAtomEntity += value;
			}
			remove
			{
				this.Configurations.ResponsePipeline.ReadingAtomEntity -= value;
			}
		}

		/// <summary>
		/// This event fires when a response is received by the client.
		/// It fires for both top level responses and each operation or query within a batch response.
		/// </summary>
		/// <remarks>
		/// On top level requests, the event is fired before any processing is done.
		/// For inner batch operations, the event is also fired before any processing is done, with
		/// the exception that the content-ID of a changeset operation will be read before the event is fired.
		/// </remarks>
		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000A25 RID: 2597 RVA: 0x00028F3C File Offset: 0x0002713C
		// (remove) Token: 0x06000A26 RID: 2598 RVA: 0x00028F74 File Offset: 0x00027174
		public event EventHandler<ReceivingResponseEventArgs> ReceivingResponse;

		/// <summary>Occurs after an entity has been fully serialized into XML in a request message.</summary>
		/// <remarks>
		/// This event fires once an ATOM entry is ready to be written to
		/// the network for a request, giving handlers an opportunity to
		/// customize the entry with information from the corresponding
		/// .NET object or the environment.
		/// When calling BeginSaveChanges and not using SaveChangesOptions.Batch and SaveChangesOptions.BatchWithIndependentOperations,
		/// this event may be raised from a different thread.
		/// </remarks>
		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000A27 RID: 2599 RVA: 0x00028FA9 File Offset: 0x000271A9
		// (remove) Token: 0x06000A28 RID: 2600 RVA: 0x00028FB8 File Offset: 0x000271B8
		public event EventHandler<ReadingWritingEntityEventArgs> WritingEntity
		{
			add
			{
				this.CheckUsingAtom();
				this.WritingAtomEntity += value;
			}
			remove
			{
				this.WritingAtomEntity -= value;
			}
		}

		/// <summary>
		/// This event fires when SaveChanges or EndSaveChanges is called
		/// </summary>
		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000A29 RID: 2601 RVA: 0x00028FC4 File Offset: 0x000271C4
		// (remove) Token: 0x06000A2A RID: 2602 RVA: 0x00028FFC File Offset: 0x000271FC
		internal event EventHandler<SaveChangesEventArgs> ChangesSaved;

		/// <summary>
		/// Internal event instance used by the public SendingRequest event.
		/// </summary>
		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000A2B RID: 2603 RVA: 0x00029034 File Offset: 0x00027234
		// (remove) Token: 0x06000A2C RID: 2604 RVA: 0x0002906C File Offset: 0x0002726C
		private event EventHandler<SendingRequestEventArgs> InnerSendingRequest;

		/// <summary>
		/// Internal event instance used by the public BuildingRequest event.
		/// </summary>
		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000A2D RID: 2605 RVA: 0x000290A4 File Offset: 0x000272A4
		// (remove) Token: 0x06000A2E RID: 2606 RVA: 0x000290DC File Offset: 0x000272DC
		private event EventHandler<BuildingRequestEventArgs> InnerBuildingRequest;

		/// <summary>
		/// Internal event instance used by the public WritingEntity event.
		/// </summary>
		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000A2F RID: 2607 RVA: 0x00029114 File Offset: 0x00027314
		// (remove) Token: 0x06000A30 RID: 2608 RVA: 0x0002914C File Offset: 0x0002734C
		private event EventHandler<ReadingWritingEntityEventArgs> WritingAtomEntity;

		/// <summary>Gets or sets the delegate method that is used to resolve the entity set URI when the value cannot be determined from an edit-link or self-link URI.</summary>
		/// <returns>A delegate that takes a <see cref="T:System.String" /> and returns a <see cref="T:System.Uri" /> value.</returns>
		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000A31 RID: 2609 RVA: 0x00029181 File Offset: 0x00027381
		// (set) Token: 0x06000A32 RID: 2610 RVA: 0x0002918E File Offset: 0x0002738E
		public Func<string, Uri> ResolveEntitySet
		{
			get
			{
				return this.baseUriResolver.ResolveEntitySet;
			}
			set
			{
				this.baseUriResolver = this.baseUriResolver.CloneWithOverrideValue(value);
			}
		}

		/// <summary>Gets the absolute URI identifying the root of the target data service. </summary>
		/// <returns>An absolute URI that identifies the root of a T data service.</returns>
		/// <remarks>
		/// A Uri provided with a trailing slash is equivalent to one without such a trailing character.
		/// Example: http://server/host/myservice.svc
		/// </remarks>
		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000A33 RID: 2611 RVA: 0x000291A2 File Offset: 0x000273A2
		// (set) Token: 0x06000A34 RID: 2612 RVA: 0x000291AF File Offset: 0x000273AF
		public Uri BaseUri
		{
			get
			{
				return this.baseUriResolver.RawBaseUriValue;
			}
			set
			{
				if (this.baseUriResolver == null)
				{
					this.baseUriResolver = UriResolver.CreateFromBaseUri(value, "serviceRoot");
					return;
				}
				this.baseUriResolver = this.baseUriResolver.CloneWithOverrideValue(value, null);
			}
		}

		/// <summary>Gets or sets whether the client requests that the data service return entity data in the response message to a change request.</summary>
		/// <returns>A <see cref="T:System.Data.Services.Client.DataServiceResponsePreference" /> object that determines whether to request a response form the data service. </returns>
		/// <remarks>Whether POST/PUT/MERGE requests will process response from the server. Corresponds to Prefer header in HTTP POST/PUT/MERGE request.</remarks>
		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000A35 RID: 2613 RVA: 0x000291DE File Offset: 0x000273DE
		// (set) Token: 0x06000A36 RID: 2614 RVA: 0x000291E6 File Offset: 0x000273E6
		public DataServiceResponsePreference AddAndUpdateResponsePreference
		{
			get
			{
				return this.addAndUpdateResponsePreference;
			}
			set
			{
				if (value != DataServiceResponsePreference.None)
				{
					this.EnsureMinimumProtocolVersionV3();
				}
				this.addAndUpdateResponsePreference = value;
			}
		}

		/// <summary>Gets the maximum version of the Open Data Protocol (OData) that the client is allowed to use.</summary>
		/// <returns>The maximum version of OData that the client is allowed to use.</returns>
		/// <remarks>If the request or response would require higher version the client will fail.</remarks>
		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x000291F8 File Offset: 0x000273F8
		// (set) Token: 0x06000A38 RID: 2616 RVA: 0x00029200 File Offset: 0x00027400
		public DataServiceProtocolVersion MaxProtocolVersion
		{
			get
			{
				return this.maxProtocolVersion;
			}
			internal set
			{
				this.maxProtocolVersion = value;
				this.MaxProtocolVersionAsVersion = Util.GetVersionFromMaxProtocolVersion(this.maxProtocolVersion);
			}
		}

		/// <summary>Gets or sets the authentication information that is used by each query created by using the <see cref="T:System.Data.Services.Client.DataServiceContext" /> object.</summary>
		/// <returns>The base authentication interface for retrieving credentials for Web client authentication.</returns>
		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x0002921A File Offset: 0x0002741A
		// (set) Token: 0x06000A3A RID: 2618 RVA: 0x00029222 File Offset: 0x00027422
		public ICredentials Credentials
		{
			get
			{
				return this.credentials;
			}
			set
			{
				this.credentials = value;
			}
		}

		/// <summary>Gets or sets the synchronization option for receiving entities from a data service.</summary>
		/// <returns>One of the members of the <see cref="T:System.Data.Services.Client.MergeOption" /> enumeration.</returns>
		/// <remarks>
		/// Used to specify a synchronization strategy when sending/receiving entities to/from a data service.
		/// This value is read by the deserialization component of the client prior to materializing objects.
		/// As such, it is recommended to set this property to the appropriate materialization strategy
		/// before executing any queries/updates to the data service.
		/// The default value is <see cref="P:System.Data.Services.Client.DataServiceContext.MergeOption" />.AppendOnly.
		/// </remarks>
		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000A3B RID: 2619 RVA: 0x0002922B File Offset: 0x0002742B
		// (set) Token: 0x06000A3C RID: 2620 RVA: 0x00029233 File Offset: 0x00027433
		public MergeOption MergeOption
		{
			get
			{
				return this.mergeOption;
			}
			set
			{
				this.mergeOption = Util.CheckEnumerationValue(value, "MergeOption");
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Data.Services.Client.DataServiceContext" /> is currently applying changes to tracked objects.</summary>
		/// <returns>Returns true when changes are currently being applied; otherwise returns false.</returns>
		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000A3D RID: 2621 RVA: 0x00029246 File Offset: 0x00027446
		// (set) Token: 0x06000A3E RID: 2622 RVA: 0x0002924E File Offset: 0x0002744E
		public bool ApplyingChanges
		{
			get
			{
				return this.applyingChanges;
			}
			internal set
			{
				this.applyingChanges = value;
			}
		}

		/// <summary>Gets or sets whether the properties read from the type must be mapped to properties on the client-side type.</summary>
		/// <returns>A Boolean value that indicates whether the properties read from the type must be mapped to properties on the client-side type.</returns>
		/// <remarks>
		/// This also affects responses during SaveChanges.
		/// </remarks>
		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000A3F RID: 2623 RVA: 0x00029257 File Offset: 0x00027457
		// (set) Token: 0x06000A40 RID: 2624 RVA: 0x0002925F File Offset: 0x0002745F
		public bool IgnoreMissingProperties
		{
			get
			{
				return this.ignoreMissingProperties;
			}
			set
			{
				this.ignoreMissingProperties = value;
			}
		}

		/// <summary>
		/// Gets or sets whether query projection will handle null propagation automatically. 
		/// If sets to true, null propagation checks can be omitted from queries.
		/// </summary>
		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000A41 RID: 2625 RVA: 0x00029268 File Offset: 0x00027468
		// (set) Token: 0x06000A42 RID: 2626 RVA: 0x00029270 File Offset: 0x00027470
		public bool AutoNullPropagation { get; set; }

		/// <summary>Gets or sets whether to respect IgnoreMissingProperties boolean, or directly ignore/support undeclared properties.</summary>
		/// <remarks>
		/// This also affects responses during SaveChanges.
		/// </remarks>
		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000A43 RID: 2627 RVA: 0x00029279 File Offset: 0x00027479
		// (set) Token: 0x06000A44 RID: 2628 RVA: 0x00029281 File Offset: 0x00027481
		public UndeclaredPropertyBehavior UndeclaredPropertyBehavior
		{
			get
			{
				return this.undeclaredPropertyBehavior;
			}
			set
			{
				this.undeclaredPropertyBehavior = value;
			}
		}

		/// <summary>Gets or sets the XML namespace for data items, not metadata items, of an Atom payload.</summary>
		/// <returns>A string representing the XML namespace for data items of a payload in the ATOM format.</returns>
		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000A45 RID: 2629 RVA: 0x0002928A File Offset: 0x0002748A
		// (set) Token: 0x06000A46 RID: 2630 RVA: 0x00029292 File Offset: 0x00027492
		[Obsolete("You cannot change the default data namespace for an OData service that supports version 3 of the OData protocol, or a later version.", false)]
		public string DataNamespace
		{
			get
			{
				return this.dataNamespace;
			}
			set
			{
				Util.CheckArgumentNull<string>(value, "value");
				if (!string.Equals(value, "http://schemas.microsoft.com/ado/2007/08/dataservices", StringComparison.Ordinal))
				{
					this.EnsureMaximumProtocolVersionForProperty("DataNamespace", Util.DataServiceVersion2);
				}
				this.dataNamespace = value;
			}
		}

		/// <summary>Gets or sets a function that is used to resolve the backing field for a property in an entity.</summary>
		/// <returns>A delegate that takes a <see cref="T:System.Reflection.PropertyInfo" /> and returns a <see cref="T:System.Reflection.FieldInfo" /> value.</returns>
		/// <remarks>
		/// This is used internally to check properties for null values without triggering lazy construction.
		/// The supplied delegate should return the FieldInfo for the backing field for the PropertyInfo parameter. The method may return null.
		/// The returned FieldInfo.FieldType should match the PropertyInfo.PropertyType or it will be disregarded.
		/// This is only used for collection navigation properties, collection complex properties and single value complex properties.
		/// For entities with a large amount of collection navigation/complex collection properties and/or complex properties, 
		/// using lazy construction in the proxy and setting ResolveBackingField can dramatically improve performance during GET operations.
		/// </remarks>
		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000A47 RID: 2631 RVA: 0x000292C5 File Offset: 0x000274C5
		// (set) Token: 0x06000A48 RID: 2632 RVA: 0x000292D2 File Offset: 0x000274D2
		public Func<PropertyInfo, FieldInfo> ResolveBackingField
		{
			get
			{
				return this.model.ResolveBackingField;
			}
			set
			{
				this.model.ResolveBackingField = value;
			}
		}

		/// <summary>Gets or sets a function to override the default type resolution strategy used by the client library when you send entities to a data service.</summary>
		/// <returns>Returns a string that contains the name of the <see cref="T:System.Data.Services.Client.DataServiceContext" />.</returns>
		/// <remarks>
		/// Enables one to override the default type resolution strategy used by the client library.
		/// Set this property to a delegate which identifies a function that resolves
		/// a type within the client application to a namespace-qualified type name.
		/// This enables the client to perform custom mapping between the type name
		/// provided in a response from the server and a type on the client.
		/// This method enables one to override the entity name that is serialized
		/// to the target representation (ATOM,JSON, etc) for the specified type.
		/// </remarks>
		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000A49 RID: 2633 RVA: 0x000292E0 File Offset: 0x000274E0
		// (set) Token: 0x06000A4A RID: 2634 RVA: 0x000292E8 File Offset: 0x000274E8
		public Func<Type, string> ResolveName
		{
			get
			{
				return this.resolveName;
			}
			set
			{
				this.resolveName = value;
			}
		}

		/// <summary>Gets or sets a function that is used to override the default type resolution option that is used by the client library when receiving entities from a data service.</summary>
		/// <returns>A function delegate that identifies an override function that is used to override the default type resolution option that is used by the client library.</returns>
		/// <remarks>
		/// Enables one to override the default type resolution strategy used by the client library.
		/// Set this property to a delegate which identifies a function that resolves a 
		/// namespace-qualified type name to type within the client application.
		/// This enables the client to perform custom mapping between the type name
		/// provided in a response from the server and a type on the client.
		/// Overriding type resolution enables inserting a custom type name to type mapping strategy.
		/// It does not enable one to affect how a response is materialized into the identified type.
		/// </remarks>
		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000A4B RID: 2635 RVA: 0x000292F1 File Offset: 0x000274F1
		// (set) Token: 0x06000A4C RID: 2636 RVA: 0x000292F9 File Offset: 0x000274F9
		public Func<string, Type> ResolveType
		{
			get
			{
				return this.resolveType;
			}
			set
			{
				this.resolveType = value;
			}
		}

		/// <summary>Gets or sets the time-out option (in seconds) that is used for the underlying HTTP request to the data service.</summary>
		/// <returns>An integer that indicates the time interval (in seconds) before time-out of a service request.</returns>
		/// <remarks>
		/// A value of 0 will use the default timeout of the underlying HTTP request.
		/// This value must be set before executing any query or update operations against
		/// the target data service for it to have effect on the on the request.
		/// The value may be changed between requests to a data service and the new value
		/// will be picked up by the next data service request.
		/// </remarks>
		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000A4D RID: 2637 RVA: 0x00029302 File Offset: 0x00027502
		// (set) Token: 0x06000A4E RID: 2638 RVA: 0x0002930A File Offset: 0x0002750A
		public int Timeout
		{
			get
			{
				return this.timeout;
			}
			set
			{
				if (value < 0)
				{
					throw Error.ArgumentOutOfRange("Timeout");
				}
				this.timeout = value;
			}
		}

		/// <summary>Gets or sets the URI used to indicate what type scheme is used by the service.</summary>
		/// <returns>A <see cref="T:System.Uri" /> object that contains the type scheme.</returns>
		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000A4F RID: 2639 RVA: 0x00029322 File Offset: 0x00027522
		// (set) Token: 0x06000A50 RID: 2640 RVA: 0x0002932A File Offset: 0x0002752A
		[Obsolete("You cannot change the default type scheme for an OData service that supports version 3 of the OData protocol, or a later version.", false)]
		public Uri TypeScheme
		{
			get
			{
				return this.typeScheme;
			}
			set
			{
				Util.CheckArgumentNull<Uri>(value, "value");
				if (!string.Equals(value.AbsoluteUri, "http://schemas.microsoft.com/ado/2007/08/dataservices/scheme", StringComparison.Ordinal))
				{
					this.EnsureMaximumProtocolVersionForProperty("TypeScheme", Util.DataServiceVersion2);
				}
				this.typeScheme = value;
			}
		}

		/// <summary>Gets or sets a Boolean value that indicates whether to use post tunneling.</summary>
		/// <returns>A Boolean value that indicates whether to use post tunneling.</returns>
		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000A51 RID: 2641 RVA: 0x00029362 File Offset: 0x00027562
		// (set) Token: 0x06000A52 RID: 2642 RVA: 0x0002936A File Offset: 0x0002756A
		public bool UsePostTunneling
		{
			get
			{
				return this.postTunneling;
			}
			set
			{
				this.postTunneling = value;
			}
		}

		/// <summary>Gets the collection of all associations or links currently being tracked by the <see cref="T:System.Data.Services.Client.DataServiceContext" /> object.</summary>
		/// <returns>A collection of <see cref="T:System.Data.Services.Client.LinkDescriptor" /> objects that represent all associations or links current being tracked by the current being tracked by the <see cref="T:System.Data.Services.Client.DataServiceContext" /> object.</returns>
		/// <remarks>If no links are being tracked, a collection with 0 elements is returned.</remarks>
		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000A53 RID: 2643 RVA: 0x0002937B File Offset: 0x0002757B
		public ReadOnlyCollection<LinkDescriptor> Links
		{
			get
			{
				return new ReadOnlyCollection<LinkDescriptor>(this.entityTracker.Links.OrderBy<LinkDescriptor, uint>((LinkDescriptor l) => l.ChangeOrder).ToList<LinkDescriptor>());
			}
		}

		/// <summary>Gets a list of all the resources currently being tracked by the <see cref="T:System.Data.Services.Client.DataServiceContext" />.</summary>
		/// <returns>A list of <see cref="T:System.Data.Services.Client.EntityDescriptor" /> objects that represent all the resources currently being tracked by the <see cref="T:System.Data.Services.Client.DataServiceContext" />. </returns>
		/// <remarks>If no resources are being tracked, a collection with 0 elements is returned.</remarks>
		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000A54 RID: 2644 RVA: 0x000293BC File Offset: 0x000275BC
		public ReadOnlyCollection<EntityDescriptor> Entities
		{
			get
			{
				return new ReadOnlyCollection<EntityDescriptor>(this.entityTracker.Entities.OrderBy<EntityDescriptor, uint>((EntityDescriptor d) => d.ChangeOrder).ToList<EntityDescriptor>());
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Data.Services.Client.SaveChangesOptions" /> values that are used by the <see cref="M:System.Data.Services.Client.DataServiceContext.SaveChanges" /> method.</summary>
		/// <returns>The current options for the save changes operation.</returns>
		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000A55 RID: 2645 RVA: 0x000293F5 File Offset: 0x000275F5
		// (set) Token: 0x06000A56 RID: 2646 RVA: 0x000293FD File Offset: 0x000275FD
		public SaveChangesOptions SaveChangesDefaultOptions
		{
			get
			{
				return this.saveChangesDefaultOptions;
			}
			set
			{
				this.ValidateSaveChangesOptions(value);
				this.saveChangesDefaultOptions = value;
			}
		}

		/// <summary>Gets or sets whether an exception is raised when a 404 error (resource not found) is returned by the data service. </summary>
		/// <returns>When set to true, the client library returns an empty set instead of raising a <see cref="T:System.Data.Services.Client.DataServiceQueryException" /> when the data service returns an HTTP 404: Resource Not Found error.</returns>
		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000A57 RID: 2647 RVA: 0x0002940D File Offset: 0x0002760D
		// (set) Token: 0x06000A58 RID: 2648 RVA: 0x00029415 File Offset: 0x00027615
		public bool IgnoreResourceNotFoundException
		{
			get
			{
				return this.ignoreResourceNotFoundException;
			}
			set
			{
				this.ignoreResourceNotFoundException = value;
			}
		}

		/// <summary>
		/// Gets the configurations.
		/// </summary>
		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000A59 RID: 2649 RVA: 0x0002941E File Offset: 0x0002761E
		// (set) Token: 0x06000A5A RID: 2650 RVA: 0x00029426 File Offset: 0x00027626
		public DataServiceClientConfigurations Configurations { get; private set; }

		/// <summary>
		/// Gets an object which allows the user to customize the format the client will use for making requests.
		/// </summary>
		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000A5B RID: 2651 RVA: 0x0002942F File Offset: 0x0002762F
		public DataServiceClientFormat Format
		{
			get
			{
				return this.formatTracker;
			}
		}

		/// <summary>
		/// Gets or sets the URL conventions the client should use.
		/// </summary>
		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000A5C RID: 2652 RVA: 0x00029437 File Offset: 0x00027637
		// (set) Token: 0x06000A5D RID: 2653 RVA: 0x0002943F File Offset: 0x0002763F
		public DataServiceUrlConventions UrlConventions
		{
			get
			{
				return this.urlConventions;
			}
			set
			{
				Util.CheckArgumentNull<DataServiceUrlConventions>(value, "value");
				this.urlConventions = value;
			}
		}

		/// <summary>
		/// If set to true data is read directly from the network stream. If set to false (default/old behaviour) the network stream is copied before reading.
		/// </summary>
		/// <remarks>
		/// This setting only has effect for synchronous requests. Setting this to true will increase performance. 
		/// </remarks>
		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000A5E RID: 2654 RVA: 0x00029454 File Offset: 0x00027654
		// (set) Token: 0x06000A5F RID: 2655 RVA: 0x0002945C File Offset: 0x0002765C
		public bool AllowDirectNetworkStreamReading { get; set; }

		/// <summary>
		/// Gets or sets a System.Boolean value that controls whether default credentials are sent with requests.
		/// </summary>
		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000A60 RID: 2656 RVA: 0x00029465 File Offset: 0x00027665
		// (set) Token: 0x06000A61 RID: 2657 RVA: 0x0002946D File Offset: 0x0002766D
		internal bool UseDefaultCredentials { get; set; }

		/// <summary>Gets a value that indicates the type of HTTP implementation to use when accessing the data service in Silverlight.</summary>
		/// <returns>A <see cref="T:System.Data.Services.Client.HttpStack" /> value that indicates the HTTP implementation to use when accessing the data service.</returns>
		/// <remarks>Default value is HttpStack.Auto</remarks>
		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000A62 RID: 2658 RVA: 0x00029476 File Offset: 0x00027676
		// (set) Token: 0x06000A63 RID: 2659 RVA: 0x0002947E File Offset: 0x0002767E
		internal HttpStack HttpStack
		{
			get
			{
				return this.httpStack;
			}
			set
			{
				this.httpStack = Util.CheckEnumerationValue(value, "HttpStack");
			}
		}

		/// <summary>Indicates if there are subscribers for the WritingEntity event</summary>
		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x00029491 File Offset: 0x00027691
		internal bool HasWritingEntityHandlers
		{
			[DebuggerStepThrough]
			get
			{
				return this.WritingAtomEntity != null;
			}
		}

		/// <summary>
		/// True if any event handlers are registered for events that are only supported with Atom.
		/// </summary>
		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000A65 RID: 2661 RVA: 0x0002949F File Offset: 0x0002769F
		internal bool HasAtomEventHandlers
		{
			[DebuggerStepThrough]
			get
			{
				return this.Configurations.ResponsePipeline.HasAtomReadingEntityHandlers || this.HasWritingEntityHandlers;
			}
		}

		/// <summary>Indicates if there are subscribers for the SendingRequest event.
		/// We do not fire SendingRequest event if there are subscribers to SendingRequest2 event.</summary>
		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000A66 RID: 2662 RVA: 0x000294BB File Offset: 0x000276BB
		internal bool HasSendingRequestEventHandlers
		{
			[DebuggerStepThrough]
			get
			{
				return this.SendingRequest2 == null && this.InnerSendingRequest != null;
			}
		}

		/// <summary>Indicates if there are subscribers for the SendingRequest2 event.</summary>
		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000A67 RID: 2663 RVA: 0x000294D3 File Offset: 0x000276D3
		internal bool HasSendingRequest2EventHandlers
		{
			[DebuggerStepThrough]
			get
			{
				return this.SendingRequest2 != null;
			}
		}

		/// <summary>
		/// INdicates if there are any subscribers for the BuildingRequestEvent.
		/// </summary>
		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000A68 RID: 2664 RVA: 0x000294E1 File Offset: 0x000276E1
		internal bool HasBuildingRequestEventHandlers
		{
			[DebuggerStepThrough]
			get
			{
				return this.InnerBuildingRequest != null;
			}
		}

		/// <summary>Returns the instance of entity tracker which tracks all the entities and links tracked by the context.</summary>
		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000A69 RID: 2665 RVA: 0x000294EF File Offset: 0x000276EF
		// (set) Token: 0x06000A6A RID: 2666 RVA: 0x000294F7 File Offset: 0x000276F7
		internal EntityTracker EntityTracker
		{
			get
			{
				return this.entityTracker;
			}
			set
			{
				this.entityTracker = value;
			}
		}

		/// <summary>The tracker for user-specified format information.</summary>
		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000A6B RID: 2667 RVA: 0x00029500 File Offset: 0x00027700
		// (set) Token: 0x06000A6C RID: 2668 RVA: 0x00029508 File Offset: 0x00027708
		internal DataServiceClientFormat FormatTracker
		{
			get
			{
				return this.formatTracker;
			}
			set
			{
				this.formatTracker = value;
			}
		}

		/// <summary>Returns the instance of entity tracker which tracks all the entities and links tracked by the context.</summary>
		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000A6D RID: 2669 RVA: 0x00029511 File Offset: 0x00027711
		internal UriResolver BaseUriResolver
		{
			get
			{
				return this.baseUriResolver;
			}
		}

		/// <summary>
		/// Gets the client model.
		/// </summary>
		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000A6E RID: 2670 RVA: 0x00029519 File Offset: 0x00027719
		internal ClientEdmModel Model
		{
			get
			{
				return this.model;
			}
		}

		/// <summary>Gets the <see cref="T:System.Data.Services.Client.EntityDescriptor" /> for the supplied entity object.</summary>
		/// <returns>The <see cref="T:System.Data.Services.Client.EntityDescriptor" /> instance for the <paramref name="entity" />, or null if an <see cref="T:System.Data.Services.Client.EntityDescriptor" /> does not exist for the object.</returns>
		/// <param name="entity">The object for which to return the entity descriptor.</param>
		// Token: 0x06000A6F RID: 2671 RVA: 0x00029521 File Offset: 0x00027721
		public EntityDescriptor GetEntityDescriptor(object entity)
		{
			Util.CheckArgumentNull<object>(entity, "entity");
			return this.entityTracker.TryGetEntityDescriptor(entity);
		}

		/// <summary>Gets the <see cref="T:System.Data.Services.Client.LinkDescriptor" /> for a specific link that defines the relationship between two entities.</summary>
		/// <returns>The <see cref="T:System.Data.Services.Client.LinkDescriptor" /> instance for the specified relationship, or null if a <see cref="T:System.Data.Services.Client.LinkDescriptor" /> does not exist for the relationship.</returns>
		/// <param name="source">Source object in the link</param>
		/// <param name="sourceProperty">The name of the navigation property on the <paramref name="source" /> object that returns the related object.</param>
		/// <param name="target">The related entity.</param>
		// Token: 0x06000A70 RID: 2672 RVA: 0x0002953B File Offset: 0x0002773B
		public LinkDescriptor GetLinkDescriptor(object source, string sourceProperty, object target)
		{
			Util.CheckArgumentNull<object>(source, "source");
			Util.CheckArgumentNullAndEmpty(sourceProperty, "sourceProperty");
			Util.CheckArgumentNull<object>(target, "target");
			return this.entityTracker.TryGetLinkDescriptor(source, sourceProperty, target);
		}

		/// <summary>Attempts to cancel the operation that is associated with the supplied <see cref="T:System.IAsyncResult" /> object.</summary>
		/// <param name="asyncResult">The <see cref="T:System.IAsyncResult" /> object from the operation being canceled.</param>
		/// <remarks>DataServiceContext is not safe to use until asyncResult.IsCompleted is true.</remarks>
		// Token: 0x06000A71 RID: 2673 RVA: 0x00029570 File Offset: 0x00027770
		public void CancelRequest(IAsyncResult asyncResult)
		{
			Util.CheckArgumentNull<IAsyncResult>(asyncResult, "asyncResult");
			BaseAsyncResult baseAsyncResult = asyncResult as BaseAsyncResult;
			if (baseAsyncResult == null || this != baseAsyncResult.Source)
			{
				object obj = null;
				if (baseAsyncResult != null)
				{
					DataServiceQuery dataServiceQuery = baseAsyncResult.Source as DataServiceQuery;
					if (dataServiceQuery != null)
					{
						DataServiceQueryProvider dataServiceQueryProvider = dataServiceQuery.Provider as DataServiceQueryProvider;
						if (dataServiceQueryProvider != null)
						{
							obj = dataServiceQueryProvider.Context;
						}
					}
				}
				if (this != obj)
				{
					throw Error.Argument(Strings.Context_DidNotOriginateAsync, "asyncResult");
				}
			}
			if (!baseAsyncResult.IsCompletedInternally)
			{
				baseAsyncResult.SetAborted();
				ODataRequestMessageWrapper abortable = baseAsyncResult.Abortable;
				if (abortable != null)
				{
					abortable.Abort();
				}
			}
		}

		/// <summary>Creates a data service query for data of a specified generic type.</summary>
		/// <returns>A new <see cref="T:System.Data.Services.Client.DataServiceQuery`1" /> instance that represents a data service query.</returns>
		/// <param name="entitySetName">A string that resolves to a URI.</param>
		/// <typeparam name="T">The type returned by the query</typeparam>
		/// <remarks>create a query based on (BaseUri + relativeUri)</remarks>
		// Token: 0x06000A72 RID: 2674 RVA: 0x00029600 File Offset: 0x00027800
		public DataServiceQuery<T> CreateQuery<T>(string entitySetName)
		{
			Util.CheckArgumentNullAndEmpty(entitySetName, "entitySetName");
			DataServiceContext.ValidateEntitySetName(ref entitySetName);
			ResourceSetExpression resourceSetExpression = new ResourceSetExpression(typeof(IOrderedQueryable<T>), null, Expression.Constant(entitySetName), typeof(T), null, CountOption.None, null, null, null, null);
			return new DataServiceQuery<T>.DataServiceOrderedQuery(resourceSetExpression, new DataServiceQueryProvider(this));
		}

		/// <summary>Gets a URI of the location of .edmx metadata.</summary>
		/// <returns>A URI that identifies the location of the metadata description, in .edmx format, for the data service identified by the base URI that is passed to the constructor.</returns>
		// Token: 0x06000A73 RID: 2675 RVA: 0x00029654 File Offset: 0x00027854
		public Uri GetMetadataUri()
		{
			return UriUtil.CreateUri(UriUtil.UriToString(this.BaseUriResolver.GetBaseUriWithSlash()) + "$metadata", UriKind.Absolute);
		}

		/// <summary>Asynchronously loads the value of the specified property from the data service.</summary>
		/// <returns>An IAsyncResult that represents the status of the asynchronous operation.</returns>
		/// <param name="entity">The entity that contains the property to load.</param>
		/// <param name="propertyName">The name of the property on the specified entity to load.</param>
		/// <param name="callback">The delegate called when a response to the request is received.</param>
		/// <param name="state">The user-defined state object that is used to pass context data to the callback method.</param>
		/// <remarks>actually doesn't modify the property until EndLoadProperty is called.</remarks>
		// Token: 0x06000A74 RID: 2676 RVA: 0x00029683 File Offset: 0x00027883
		public IAsyncResult BeginLoadProperty(object entity, string propertyName, AsyncCallback callback, object state)
		{
			return this.BeginLoadProperty(entity, propertyName, null, callback, state);
		}

		/// <summary>Asynchronously loads a page of related entities from the data service by using the supplied next link URI.</summary>
		/// <returns>An <see cref="T:System.IAsyncResult" /> object that is used to track the status of the asynchronous operation. </returns>
		/// <param name="entity">The entity that contains the property to load.</param>
		/// <param name="propertyName">The name of the property of the specified entity to load.</param>
		/// <param name="nextLinkUri">The URI used to load the next results page.</param>
		/// <param name="callback">Delegate to invoke when results are available for client consumption.</param>
		/// <param name="state">User-defined state object passed to the callback.</param>
		// Token: 0x06000A75 RID: 2677 RVA: 0x00029694 File Offset: 0x00027894
		public IAsyncResult BeginLoadProperty(object entity, string propertyName, Uri nextLinkUri, AsyncCallback callback, object state)
		{
			LoadPropertyResult loadPropertyResult = this.CreateLoadPropertyRequest(entity, propertyName, callback, state, nextLinkUri, null);
			loadPropertyResult.BeginExecuteQuery();
			return loadPropertyResult;
		}

		/// <summary>Asynchronously loads the next page of related entities from the data service by using the supplied query continuation object.</summary>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that represents the status of the operation.</returns>
		/// <param name="entity">The entity that contains the property to load.</param>
		/// <param name="propertyName">The name of the property of the specified entity to load.</param>
		/// <param name="continuation">A <see cref="T:System.Data.Services.Client.DataServiceQueryContinuation`1" /> object that represents the next page of related entity data to return from the data service.</param>
		/// <param name="callback">Delegate to invoke when results are available for client consumption.</param>
		/// <param name="state">User-defined state object passed to the callback.</param>
		// Token: 0x06000A76 RID: 2678 RVA: 0x000296B8 File Offset: 0x000278B8
		public IAsyncResult BeginLoadProperty(object entity, string propertyName, DataServiceQueryContinuation continuation, AsyncCallback callback, object state)
		{
			Util.CheckArgumentNull<DataServiceQueryContinuation>(continuation, "continuation");
			LoadPropertyResult loadPropertyResult = this.CreateLoadPropertyRequest(entity, propertyName, callback, state, null, continuation);
			loadPropertyResult.BeginExecuteQuery();
			return loadPropertyResult;
		}

		/// <summary>Called to complete the <see cref="M:System.Data.Services.Client.DataServiceContext.BeginLoadProperty(System.Object,System.String,System.AsyncCallback,System.Object)" /> operation.</summary>
		/// <returns>The response to the load operation.</returns>
		/// <param name="asyncResult">An <see cref="T:System.IAsyncResult" /> that represents the status of the asynchronous operation.</param>
		// Token: 0x06000A77 RID: 2679 RVA: 0x000296E8 File Offset: 0x000278E8
		public QueryOperationResponse EndLoadProperty(IAsyncResult asyncResult)
		{
			LoadPropertyResult loadPropertyResult = BaseAsyncResult.EndExecute<LoadPropertyResult>(this, "LoadProperty", asyncResult);
			return loadPropertyResult.LoadProperty();
		}

		/// <summary>Loads deferred content for a specified property from the data service.Not supported by the WCF Data Services 5.0 client for Silverlight.</summary>
		/// <returns>The response to the load operation.</returns>
		/// <param name="entity">The entity that contains the property to load.</param>
		/// <param name="propertyName">The name of the property of the specified entity to load.</param>
		/// <remarks>
		/// If <paramref name="entity" /> is in in detached or added state, this method will throw an InvalidOperationException
		/// since there is nothing it can load from the server.
		///
		/// If <paramref name="entity" /> is in unchanged or modified state, this method will load its collection or
		/// reference elements as unchanged with unchanged bindings.
		///
		/// If <paramref name="entity" /> is in deleted state, this method will load the entities linked to by its collection or
		/// reference property in the unchanged state with bindings in the deleted state.
		/// </remarks>
		// Token: 0x06000A78 RID: 2680 RVA: 0x00029708 File Offset: 0x00027908
		public QueryOperationResponse LoadProperty(object entity, string propertyName)
		{
			return this.LoadProperty(entity, propertyName, null);
		}

		/// <summary>Loads a page of related entities by using the supplied next link URI.Not supported by the WCF Data Services 5.0 client for Silverlight.</summary>
		/// <returns>An instance of <see cref="T:System.Data.Services.Client.QueryOperationResponse`1" /> that contains the results of the request.</returns>
		/// <param name="entity">The entity that contains the property to load.</param>
		/// <param name="propertyName">The name of the property of the specified entity to load.</param>
		/// <param name="nextLinkUri">The URI that is used to load the next results page.</param>
		/// <exception cref="T:System.InvalidOperationException">When <paramref name="entity" /> is in a <see cref="F:System.Data.Services.Client.EntityStates.Detached" /> or <see cref="F:System.Data.Services.Client.EntityStates.Added" /> state.</exception>
		/// <remarks>
		/// If <paramref name="entity" /> is in in detached or added state, this method will throw an InvalidOperationException
		/// since there is nothing it can load from the server.
		///
		/// If <paramref name="entity" /> is in unchanged or modified state, this method will load its collection or
		/// reference elements as unchanged with unchanged bindings.
		///
		/// If <paramref name="entity" /> is in deleted state, this method will load the entities linked to by its collection or
		/// reference property in the unchanged state with bindings in the deleted state.
		/// </remarks>
		// Token: 0x06000A79 RID: 2681 RVA: 0x00029714 File Offset: 0x00027914
		public QueryOperationResponse LoadProperty(object entity, string propertyName, Uri nextLinkUri)
		{
			LoadPropertyResult loadPropertyResult = this.CreateLoadPropertyRequest(entity, propertyName, null, null, nextLinkUri, null);
			loadPropertyResult.AllowDirectNetworkStreamReading = this.AllowDirectNetworkStreamReading;
			loadPropertyResult.ExecuteQuery();
			return loadPropertyResult.LoadProperty();
		}

		/// <summary>Loads the next page of related entities from the data service by using the supplied query continuation object.Not supported by the WCF Data Services 5.0 client for Silverlight.</summary>
		/// <returns>The response that contains the next page of related entity data.</returns>
		/// <param name="entity">The entity that contains the property to load.</param>
		/// <param name="propertyName">The name of the property of the specified entity to load.</param>
		/// <param name="continuation">A <see cref="T:System.Data.Services.Client.DataServiceQueryContinuation`1" /> object that represents the next page of related entities to load from the data service.</param>
		/// <exception cref="T:System.InvalidOperationException">When <paramref name="entity" /> is in the <see cref="F:System.Data.Services.Client.EntityStates.Detached" /> or <see cref="F:System.Data.Services.Client.EntityStates.Added" /> state.</exception>
		/// <remarks>
		/// If <paramref name="entity" /> is in in detached or added state, this method will throw an InvalidOperationException
		/// since there is nothing it can load from the server.
		///
		/// If <paramref name="entity" /> is in unchanged or modified state, this method will load its collection or
		/// reference elements as unchanged with unchanged bindings.
		///
		/// If <paramref name="entity" /> is in deleted state, this method will load the entities linked to by its collection or
		/// reference property in the unchanged state with bindings in the deleted state.
		/// </remarks>
		// Token: 0x06000A7A RID: 2682 RVA: 0x00029748 File Offset: 0x00027948
		public QueryOperationResponse LoadProperty(object entity, string propertyName, DataServiceQueryContinuation continuation)
		{
			LoadPropertyResult loadPropertyResult = this.CreateLoadPropertyRequest(entity, propertyName, null, null, null, continuation);
			loadPropertyResult.AllowDirectNetworkStreamReading = this.AllowDirectNetworkStreamReading;
			loadPropertyResult.ExecuteQuery();
			return loadPropertyResult.LoadProperty();
		}

		/// <summary>Loads the next page of related entities from the data service by using the supplied generic query continuation object.Not supported by the WCF Data Services 5.0 client for Silverlight.</summary>
		/// <returns>The response that contains the next page of related entity data.</returns>
		/// <param name="entity">The entity that contains the property to load.</param>
		/// <param name="propertyName">The name of the property of the specified entity to load.</param>
		/// <param name="continuation">A <see cref="T:System.Data.Services.Client.DataServiceQueryContinuation`1" /> object that represents the next page of related entities to load from the data service.</param>
		/// <typeparam name="T">Element type of collection to load.</typeparam>
		/// <exception cref="T:System.InvalidOperationException">When <paramref name="entity" /> is in the <see cref="F:System.Data.Services.Client.EntityStates.Detached" /> or <see cref="F:System.Data.Services.Client.EntityStates.Added" /> state.</exception>
		/// <remarks>
		/// If <paramref name="entity" /> is in in detached or added state, this method will throw an InvalidOperationException
		/// since there is nothing it can load from the server.
		///
		/// If <paramref name="entity" /> is in unchanged or modified state, this method will load its collection or
		/// reference elements as unchanged with unchanged bindings.
		///
		/// If <paramref name="entity" /> is in deleted state, this method will load the entities linked to by its collection or
		/// reference property in the unchanged state with bindings in the deleted state.
		/// </remarks>
		// Token: 0x06000A7B RID: 2683 RVA: 0x0002977C File Offset: 0x0002797C
		public QueryOperationResponse<T> LoadProperty<T>(object entity, string propertyName, DataServiceQueryContinuation<T> continuation)
		{
			LoadPropertyResult loadPropertyResult = this.CreateLoadPropertyRequest(entity, propertyName, null, null, null, continuation);
			loadPropertyResult.AllowDirectNetworkStreamReading = this.AllowDirectNetworkStreamReading;
			loadPropertyResult.ExecuteQuery();
			return (QueryOperationResponse<T>)loadPropertyResult.LoadProperty();
		}

		/// <summary>Gets the URI that is used to return a binary data stream.</summary>
		/// <returns>The read URI of the binary data stream.</returns>
		/// <param name="entity">The entity that has a related binary stream to retrieve. </param>
		/// <exception cref="T:System.ArgumentNullException">If the entity specified is null.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="entity" /> is not tracked by this <see cref="T:System.Data.Services.Client.DataServiceContext" />.</exception>
		/// <remarks>If the specified entity is a Media Link Entry, this method will return an URI which can be used to access the content of the Media Resource. This URI should only be used to GET/Read the content of the MR. It may not respond to POST/PUT/DELETE requests.</remarks>
		// Token: 0x06000A7C RID: 2684 RVA: 0x000297B4 File Offset: 0x000279B4
		public Uri GetReadStreamUri(object entity)
		{
			Util.CheckArgumentNull<object>(entity, "entity");
			EntityDescriptor entityDescriptor = this.entityTracker.GetEntityDescriptor(entity);
			return entityDescriptor.ReadStreamUri;
		}

		/// <summary>Gets the URI that is used to return a named binary data stream.</summary>
		/// <returns>The read URI of the binary data stream.</returns>
		/// <param name="entity">The entity that has the named binary data stream to retrieve.</param>
		/// <param name="name">The name of the stream to request.</param>
		/// <remarks>If the specified entity has a stream with the given name, this method will return an URI which can be used to access the content of the stream. This URI should only be used to GET/Read the content of the stream. It may not respond to POST/PUT/DELETE requests.</remarks>
		/// <exception cref="T:System.ArgumentNullException">If the entity specified is null.</exception>
		/// <exception cref="T:System.ArgumentException">If the name parameter is empty or the entity specified is not being tracked.</exception>
		// Token: 0x06000A7D RID: 2685 RVA: 0x000297E0 File Offset: 0x000279E0
		public Uri GetReadStreamUri(object entity, string name)
		{
			Util.CheckArgumentNull<object>(entity, "entity");
			Util.CheckArgumentNullAndEmpty(name, "name");
			this.EnsureMinimumProtocolVersionV3();
			EntityDescriptor entityDescriptor = this.entityTracker.GetEntityDescriptor(entity);
			StreamDescriptor streamDescriptor;
			if (entityDescriptor.TryGetNamedStreamInfo(name, out streamDescriptor))
			{
				return streamDescriptor.SelfLink ?? streamDescriptor.EditLink;
			}
			return null;
		}

		/// <summary>Asynchronously gets the binary data stream that belongs to the specified entity, by using the specified message headers.</summary>
		/// <returns>An <see cref="T:System.IAsyncResult" /> object that is used to track the status of the asynchronous operation. </returns>
		/// <param name="entity">The entity that has a the binary data stream to retrieve. </param>
		/// <param name="args">Instance of the <see cref="T:System.Data.Services.Client.DataServiceRequestArgs" /> class that contains settings for the HTTP request message.</param>
		/// <param name="callback">Delegate to invoke when results are available for client consumption.</param>
		/// <param name="state">User-defined state object passed to the callback.</param>
		/// <exception cref="T:System.ArgumentNullException">Any of the parameters supplied to the method is null.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="entity" /> is not tracked by this <see cref="T:System.Data.Services.Client.DataServiceContext" />.-or-The <paramref name="entity" /> is in the <see cref="F:System.Data.Services.Client.EntityStates.Added" /> state.-or-The <paramref name="entity" /> is not a Media Link Entry and does not have a related binary data stream.</exception>
		// Token: 0x06000A7E RID: 2686 RVA: 0x00029834 File Offset: 0x00027A34
		public IAsyncResult BeginGetReadStream(object entity, DataServiceRequestArgs args, AsyncCallback callback, object state)
		{
			GetReadStreamResult getReadStreamResult = this.CreateGetReadStreamResult(entity, args, callback, state, null);
			getReadStreamResult.Begin();
			return getReadStreamResult;
		}

		/// <summary>Asynchronously gets a named binary data stream that belongs to the specified entity, by using the specified message headers.</summary>
		/// <returns>An <see cref="T:System.IAsyncResult" /> object that is used to track the status of the asynchronous operation. </returns>
		/// <param name="entity">The entity that has the binary data stream to retrieve.</param>
		/// <param name="name">The name of the binary stream to request.</param>
		/// <param name="args">Instance of the <see cref="T:System.Data.Services.Client.DataServiceRequestArgs" /> class that contains settings for the HTTP request message.</param>
		/// <param name="callback">Delegate to invoke when results are available for client consumption.</param>
		/// <param name="state">User-defined state object passed to the callback.</param>
		// Token: 0x06000A7F RID: 2687 RVA: 0x00029858 File Offset: 0x00027A58
		public IAsyncResult BeginGetReadStream(object entity, string name, DataServiceRequestArgs args, AsyncCallback callback, object state)
		{
			Util.CheckArgumentNullAndEmpty(name, "name");
			this.EnsureMinimumProtocolVersionV3();
			GetReadStreamResult getReadStreamResult = this.CreateGetReadStreamResult(entity, args, callback, state, name);
			getReadStreamResult.Begin();
			return getReadStreamResult;
		}

		/// <summary>Called to complete the asynchronous operation of retrieving a binary data stream.</summary>
		/// <returns>An instance of <see cref="T:System.Data.Services.Client.DataServiceStreamResponse" /> which contains the response stream along with its metadata.</returns>
		/// <param name="asyncResult">The result from the <see cref="M:System.Data.Services.Client.DataServiceContext.BeginGetReadStream(System.Object,System.Data.Services.Client.DataServiceRequestArgs,System.AsyncCallback,System.Object)" /> operation that contains the binary data stream.</param>
		/// <remarks>The method will block if the request have not finished yet.</remarks>
		// Token: 0x06000A80 RID: 2688 RVA: 0x0002988C File Offset: 0x00027A8C
		public DataServiceStreamResponse EndGetReadStream(IAsyncResult asyncResult)
		{
			GetReadStreamResult getReadStreamResult = BaseAsyncResult.EndExecute<GetReadStreamResult>(this, "GetReadStream", asyncResult);
			return getReadStreamResult.End();
		}

		/// <summary>Gets the binary data stream that belongs to the specified entity.</summary>
		/// <returns>An instance of <see cref="T:System.Data.Services.Client.DataServiceStreamResponse" /> that represents the response.</returns>
		/// <param name="entity">The entity that has the binary stream to retrieve. </param>
		/// <exception cref="T:System.ArgumentNullException">The<paramref name=" entity" /> is null.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="entity" /> is not tracked by this <see cref="T:System.Data.Services.Client.DataServiceContext" />.-or-The <paramref name="entity" /> is in the <see cref="F:System.Data.Services.Client.EntityStates.Added" /> state.-or-The <paramref name="entity" /> is not a Media Link Entry and does not have a related binary stream.</exception>
		// Token: 0x06000A81 RID: 2689 RVA: 0x000298AC File Offset: 0x00027AAC
		public DataServiceStreamResponse GetReadStream(object entity)
		{
			DataServiceRequestArgs dataServiceRequestArgs = new DataServiceRequestArgs();
			return this.GetReadStream(entity, dataServiceRequestArgs);
		}

		/// <summary>Gets the binary data stream that belongs to the specified entity, by using the specified Content-Type message header.</summary>
		/// <returns>An instance of <see cref="T:System.Data.Services.Client.DataServiceStreamResponse" /> that represents the response.</returns>
		/// <param name="entity">The entity that has the binary data stream to retrieve. </param>
		/// <param name="acceptContentType">The Content-Type of the binary data stream requested from the data service, specified in the Accept header.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="entity" /> is null.-or- <paramref name="acceptContentType" /> is null.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="entity" /> is not tracked by this <see cref="T:System.Data.Services.Client.DataServiceContext" />.-or-The <paramref name="entity" /> is in the <see cref="F:System.Data.Services.Client.EntityStates.Added" /> state.-or-The <paramref name="entity" /> is not a Media Link Entry and does not have a related stream.</exception>
		// Token: 0x06000A82 RID: 2690 RVA: 0x000298C8 File Offset: 0x00027AC8
		public DataServiceStreamResponse GetReadStream(object entity, string acceptContentType)
		{
			Util.CheckArgumentNullAndEmpty(acceptContentType, "acceptContentType");
			return this.GetReadStream(entity, new DataServiceRequestArgs
			{
				AcceptContentType = acceptContentType
			});
		}

		/// <summary>Gets binary data stream for the specified entity by using the specified message headers.</summary>
		/// <returns>An instance of <see cref="T:System.Data.Services.Client.DataServiceStreamResponse" /> that represents the response.</returns>
		/// <param name="entity">The entity that has the binary stream to retrieve. </param>
		/// <param name="args">Instance of <see cref="T:System.Data.Services.Client.DataServiceRequestArgs" /> class that contains settings for the HTTP request message.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="entity" /> is null.-or- <paramref name="args" /> is null.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="entity" /> is not tracked by this <see cref="T:System.Data.Services.Client.DataServiceContext" />.-or-The <paramref name="entity" /> is in the <see cref="F:System.Data.Services.Client.EntityStates.Added" /> state.-or-The <paramref name="entity" /> is not a Media Link Entry and does not have a related binary stream.</exception>
		// Token: 0x06000A83 RID: 2691 RVA: 0x000298F8 File Offset: 0x00027AF8
		public DataServiceStreamResponse GetReadStream(object entity, DataServiceRequestArgs args)
		{
			GetReadStreamResult getReadStreamResult = this.CreateGetReadStreamResult(entity, args, null, null, null);
			return getReadStreamResult.Execute();
		}

		/// <summary>Gets a named binary data stream that belongs to the specified entity, by using the specified Content-Type message header.</summary>
		/// <returns>An instance of <see cref="T:System.Data.Services.Client.DataServiceStreamResponse" /> that represents the response.</returns>
		/// <param name="entity">The entity that has the binary data stream to retrieve.</param>
		/// <param name="name">The name of the binary stream to request.</param>
		/// <param name="args">Instance of <see cref="T:System.Data.Services.Client.DataServiceRequestArgs" /> class that contains settings for the HTTP request message.</param>
		/// <exception cref="T:System.ArgumentNullException">Either entity or args parameters are null.</exception>
		/// <exception cref="T:System.ArgumentException">The specified entity is either not tracked, is in the added state.</exception>
		// Token: 0x06000A84 RID: 2692 RVA: 0x00029918 File Offset: 0x00027B18
		public DataServiceStreamResponse GetReadStream(object entity, string name, DataServiceRequestArgs args)
		{
			Util.CheckArgumentNullAndEmpty(name, "name");
			this.EnsureMinimumProtocolVersionV3();
			GetReadStreamResult getReadStreamResult = this.CreateGetReadStreamResult(entity, args, null, null, name);
			return getReadStreamResult.Execute();
		}

		/// <summary>Sets a binary data stream that belongs to the specified entity, with the specified Content-Type and Slug headers in the request message.</summary>
		/// <param name="entity">The entity to which the data stream belongs.</param>
		/// <param name="stream">The <see cref="T:System.IO.Stream" /> from which to read the binary data. </param>
		/// <param name="closeStream">A <see cref="T:System.Boolean" /> value that determines whether the data stream is closed when the <see cref="M:System.Data.Services.Client.DataServiceContext.SaveChanges" /> method is completed. </param>
		/// <param name="contentType">The Content-Type header value for the request message.</param>
		/// <param name="slug">The Slug header value for the request message.</param>
		/// <exception cref="T:System.ArgumentNullException">Any of the parameters supplied to the method are null.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="entity" /> is not being tracked by this <see cref="T:System.Data.Services.Client.DataServiceContext" /> instance. -or-The entity has the <see cref="T:System.Data.Services.Client.MediaEntryAttribute" /> applied. </exception>
		/// <remarks>Calling this method marks the entity as media link resource (MLE). It also marks the entity as modified
		/// so that it will participate in the next call to SaveChanges.</remarks>
		// Token: 0x06000A85 RID: 2693 RVA: 0x00029948 File Offset: 0x00027B48
		public void SetSaveStream(object entity, Stream stream, bool closeStream, string contentType, string slug)
		{
			Util.CheckArgumentNull<string>(contentType, "contentType");
			Util.CheckArgumentNull<string>(slug, "slug");
			this.SetSaveStream(entity, stream, closeStream, new DataServiceRequestArgs
			{
				ContentType = contentType,
				Slug = slug
			});
		}

		/// <summary>Sets a binary data stream for the specified entity, with the specified headers in the request message.</summary>
		/// <param name="entity">The entity to which the binary stream belongs.</param>
		/// <param name="stream">The <see cref="T:System.IO.Stream" /> from which to read the binary data. </param>
		/// <param name="closeStream">A <see cref="T:System.Boolean" /> value that determines whether the data stream is closed when the <see cref="M:System.Data.Services.Client.DataServiceContext.SaveChanges" /> method is completed. </param>
		/// <param name="args">An instance of the <see cref="T:System.Data.Services.Client.DataServiceRequestArgs" /> class that contains settings for the HTTP request message.</param>
		/// <exception cref="T:System.ArgumentNullException">Any of the parameters supplied to the method are null.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="entity" /> is not being tracked by this <see cref="T:System.Data.Services.Client.DataServiceContext" /> instance. -or-The <paramref name="entity" /> has the <see cref="T:System.Data.Services.Client.MediaEntryAttribute" /> applied. </exception>
		/// <remarks>Calling this method marks the entity as media link resource (MLE). It also marks the entity as modified
		/// so that it will participate in the next call to SaveChanges.</remarks>
		// Token: 0x06000A86 RID: 2694 RVA: 0x00029990 File Offset: 0x00027B90
		public void SetSaveStream(object entity, Stream stream, bool closeStream, DataServiceRequestArgs args)
		{
			Util.CheckArgumentNull<object>(entity, "entity");
			Util.CheckArgumentNull<Stream>(stream, "stream");
			Util.CheckArgumentNull<DataServiceRequestArgs>(args, "args");
			EntityDescriptor entityDescriptor = this.entityTracker.GetEntityDescriptor(entity);
			ClientTypeAnnotation clientTypeAnnotation = this.model.GetClientTypeAnnotation(this.model.GetOrCreateEdmType(entity.GetType()));
			if (clientTypeAnnotation.MediaDataMember != null)
			{
				throw new ArgumentException(Strings.Context_SetSaveStreamOnMediaEntryProperty(clientTypeAnnotation.ElementTypeName), "entity");
			}
			entityDescriptor.SaveStream = new DataServiceSaveStream(stream, closeStream, args);
			EntityStates state = entityDescriptor.State;
			switch (state)
			{
			case EntityStates.Unchanged:
				break;
			case EntityStates.Detached | EntityStates.Unchanged:
				goto IL_00AF;
			case EntityStates.Added:
				entityDescriptor.StreamState = EntityStates.Added;
				return;
			default:
				if (state != EntityStates.Modified)
				{
					goto IL_00AF;
				}
				break;
			}
			entityDescriptor.StreamState = EntityStates.Modified;
			return;
			IL_00AF:
			throw new DataServiceClientException(Strings.Context_SetSaveStreamOnInvalidEntityState(Enum.GetName(typeof(EntityStates), entityDescriptor.State)));
		}

		/// <summary>Sets a binary data stream for the specified entity.</summary>
		/// <param name="entity">The entity to which the binary stream belongs.</param>
		/// <param name="name">The name of the binary stream to save.</param>
		/// <param name="stream">The <see cref="T:System.IO.Stream" /> from which to read the binary data.</param>
		/// <param name="closeStream">A <see cref="T:System.Boolean" /> value that determines whether the data stream is closed when the <see cref="M:System.Data.Services.Client.DataServiceContext.SaveChanges" /> method is completed.</param>
		/// <param name="contentType">The Content-Type header value for the request message.</param>
		/// <exception cref="T:System.ArgumentException">The entity is not being tracked or name is an empty string.</exception>
		/// <exception cref="T:System.ArgumentNullException">Any of the arguments is null.</exception>
		// Token: 0x06000A87 RID: 2695 RVA: 0x00029A70 File Offset: 0x00027C70
		public void SetSaveStream(object entity, string name, Stream stream, bool closeStream, string contentType)
		{
			Util.CheckArgumentNullAndEmpty(contentType, "contentType");
			this.SetSaveStream(entity, name, stream, closeStream, new DataServiceRequestArgs
			{
				ContentType = contentType
			});
		}

		/// <summary>Sets a named binary data stream that belongs to the specified entity, with the specified headers in the request message.</summary>
		/// <param name="entity">The entity to which the binary stream belongs.</param>
		/// <param name="name">The name of the binary stream to save.</param>
		/// <param name="stream">The <see cref="T:System.IO.Stream" /> from which to read the binary data.</param>
		/// <param name="closeStream">A <see cref="T:System.Boolean" /> value that determines whether the data stream is closed when the <see cref="M:System.Data.Services.Client.DataServiceContext.SaveChanges" /> method is completed.</param>
		/// <param name="args">An instance of the <see cref="T:System.Data.Services.Client.DataServiceRequestArgs" /> class that contains settings for the HTTP request message.</param>
		/// <remarks>Calling this method marks the entity as media link resource (MLE). It also marks the entity as modified
		/// so that it will participate in the next call to SaveChanges.</remarks>
		/// <exception cref="T:System.ArgumentException">The entity is not being tracked. The entity has the MediaEntry attribute
		/// marking it to use the older way of handling MRs.</exception>
		/// <exception cref="T:System.ArgumentNullException">Any of the arguments is null.</exception>
		// Token: 0x06000A88 RID: 2696 RVA: 0x00029AA4 File Offset: 0x00027CA4
		public void SetSaveStream(object entity, string name, Stream stream, bool closeStream, DataServiceRequestArgs args)
		{
			Util.CheckArgumentNull<object>(entity, "entity");
			Util.CheckArgumentNullAndEmpty(name, "name");
			Util.CheckArgumentNull<Stream>(stream, "stream");
			Util.CheckArgumentNull<DataServiceRequestArgs>(args, "args");
			this.EnsureMinimumProtocolVersionV3();
			if (string.IsNullOrEmpty(args.ContentType))
			{
				throw Error.Argument(Strings.Context_ContentTypeRequiredForNamedStream, "args");
			}
			EntityDescriptor entityDescriptor = this.entityTracker.GetEntityDescriptor(entity);
			if (entityDescriptor.State == EntityStates.Deleted)
			{
				throw new DataServiceClientException(Strings.Context_SetSaveStreamOnInvalidEntityState(Enum.GetName(typeof(EntityStates), entityDescriptor.State)));
			}
			StreamDescriptor streamDescriptor = entityDescriptor.AddStreamInfoIfNotPresent(name);
			streamDescriptor.SaveStream = new DataServiceSaveStream(stream, closeStream, args);
			streamDescriptor.State = EntityStates.Modified;
			this.entityTracker.IncrementChange(streamDescriptor);
		}

		/// <summary>Asynchronously submits a group of queries as a batch to the data service.</summary>
		/// <returns>An <see cref="T:System.IAsyncResult" /> object that is used to track the status of the asynchronous operation. </returns>
		/// <param name="callback">The delegate that is called when a response to the batch request is received.</param>
		/// <param name="state">User-defined state object that is used to pass context data to the callback method.</param>
		/// <param name="queries">The array of query requests to include in the batch request.</param>
		// Token: 0x06000A89 RID: 2697 RVA: 0x00029B6C File Offset: 0x00027D6C
		public IAsyncResult BeginExecuteBatch(AsyncCallback callback, object state, params DataServiceRequest[] queries)
		{
			Util.CheckArgumentNotEmpty<DataServiceRequest>(queries, "queries");
			BatchSaveResult batchSaveResult = new BatchSaveResult(this, "ExecuteBatch", queries, SaveChangesOptions.Batch, callback, state);
			batchSaveResult.BatchBeginRequest();
			return batchSaveResult;
		}

		/// <summary>Called to complete the <see cref="M:System.Data.Services.Client.DataServiceContext.BeginExecuteBatch(System.AsyncCallback,System.Object,System.Data.Services.Client.DataServiceRequest[])" />.</summary>
		/// <returns>The DataServiceResult object that indicates the result of the batch operation.</returns>
		/// <param name="asyncResult">An <see cref="T:System.IAsyncResult" /> that represents the status of the asynchronous operation.</param>
		// Token: 0x06000A8A RID: 2698 RVA: 0x00029B9C File Offset: 0x00027D9C
		public DataServiceResponse EndExecuteBatch(IAsyncResult asyncResult)
		{
			BatchSaveResult batchSaveResult = BaseAsyncResult.EndExecute<BatchSaveResult>(this, "ExecuteBatch", asyncResult);
			return batchSaveResult.EndRequest();
		}

		/// <summary>Synchronously submits a group of queries as a batch to the data service.Not supported by the WCF Data Services 5.0 client for Silverlight.</summary>
		/// <returns>The response to the batch operation.</returns>
		/// <param name="queries">Array of <see cref="T:System.Data.Services.Client.DataServiceRequest[]" /> objects that make up the queries.</param>
		// Token: 0x06000A8B RID: 2699 RVA: 0x00029BBC File Offset: 0x00027DBC
		public DataServiceResponse ExecuteBatch(params DataServiceRequest[] queries)
		{
			Util.CheckArgumentNotEmpty<DataServiceRequest>(queries, "queries");
			BatchSaveResult batchSaveResult = new BatchSaveResult(this, "ExecuteBatch", queries, SaveChangesOptions.Batch, null, null);
			batchSaveResult.BatchRequest();
			return batchSaveResult.EndRequest();
		}

		/// <summary>Asynchronously sends the request so that this call does not block processing while waiting for the results from the service.</summary>
		/// <returns>An object that is used to track the status of the asynchronous operation. </returns>
		/// <param name="requestUri">The URI to which the query request will be sent. The URI may be any valid data service URI; it can contain $ query parameters.</param>
		/// <param name="callback">Delegate to invoke when results are available for client consumption.</param>
		/// <param name="state">User-defined state object passed to the callback.</param>
		/// <typeparam name="TElement">The type returned by the query.</typeparam>
		// Token: 0x06000A8C RID: 2700 RVA: 0x00029BF0 File Offset: 0x00027DF0
		public IAsyncResult BeginExecute<TElement>(Uri requestUri, AsyncCallback callback, object state)
		{
			return this.InnerBeginExecute<TElement>(requestUri, callback, state, "GET", "Execute", null, new OperationParameter[0]);
		}

		/// <summary>Asynchronously sends a request to the data service to execute a specific URI.</summary>
		/// <returns>The result of the operation.</returns>
		/// <param name="requestUri">The URI to which the query request will be sent.</param>
		/// <param name="callback">Delegate to invoke when results are available for client consumption.</param>
		/// <param name="state">User-defined state object passed to the callback.</param>
		/// <param name="httpMethod">The HTTP data transfer method used by the client.</param>
		/// <param name="operationParameters">The operation parameters used.</param>
		/// <remarks>
		/// This overload expects the <paramref name="requestUri" /> to end with a ServiceOperation
		/// or ServiceAction that returns void.
		/// </remarks>
		// Token: 0x06000A8D RID: 2701 RVA: 0x00029C1F File Offset: 0x00027E1F
		public IAsyncResult BeginExecute(Uri requestUri, AsyncCallback callback, object state, string httpMethod, params OperationParameter[] operationParameters)
		{
			return this.InnerBeginExecute<object>(requestUri, callback, state, httpMethod, "ExecuteVoid", new bool?(false), operationParameters);
		}

		/// <summary>Asynchronously sends a request to the data service to execute a specific URI.</summary>
		/// <returns>The result of the operation.</returns>
		/// <param name="requestUri">The URI to which the query request will be sent.</param>
		/// <param name="callback">Delegate to invoke when results are available for client consumption.</param>
		/// <param name="state">User-defined state object passed to the callback.</param>
		/// <param name="httpMethod">The HTTP data transfer method used by the client.</param>
		/// <param name="singleResult">Attribute used on service operations to specify that they return a single instance of their return element.</param>
		/// <param name="operationParameters">The operation parameters used.</param>
		/// <typeparam name="TElement">The type returned by the query.</typeparam>
		// Token: 0x06000A8E RID: 2702 RVA: 0x00029C39 File Offset: 0x00027E39
		public IAsyncResult BeginExecute<TElement>(Uri requestUri, AsyncCallback callback, object state, string httpMethod, bool singleResult, params OperationParameter[] operationParameters)
		{
			return this.InnerBeginExecute<TElement>(requestUri, callback, state, httpMethod, "Execute", new bool?(singleResult), operationParameters);
		}

		/// <summary>Asynchronously sends a request to the data service to retrieve the next page of data in a paged query result.</summary>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that represents the status of the operation.</returns>
		/// <param name="continuation">A <see cref="T:System.Data.Services.Client.DataServiceQueryContinuation`1" /> object that represents the next page of data to return from the data service.</param>
		/// <param name="callback">Delegate to invoke when results are available for client consumption.</param>
		/// <param name="state">User-defined state object passed to the callback.</param>
		/// <typeparam name="T">The type returned by the query.</typeparam>
		// Token: 0x06000A8F RID: 2703 RVA: 0x00029C54 File Offset: 0x00027E54
		public IAsyncResult BeginExecute<T>(DataServiceQueryContinuation<T> continuation, AsyncCallback callback, object state)
		{
			Util.CheckArgumentNull<DataServiceQueryContinuation<T>>(continuation, "continuation");
			QueryComponents queryComponents = continuation.CreateQueryComponents();
			Uri uri = queryComponents.Uri;
			return new DataServiceRequest<T>(uri, queryComponents, continuation.Plan).BeginExecute(this, this, callback, state, "Execute");
		}

		/// <summary>Called to complete the <see cref="M:System.Data.Services.Client.DataServiceContext.BeginExecute``1(System.Uri,System.AsyncCallback,System.Object)" />.</summary>
		/// <returns>The results returned by the query operation.</returns>
		/// <param name="asyncResult">
		///   <see cref="T:System.IAsyncResult" /> object.</param>
		/// <typeparam name="TElement">The type returned by the query.</typeparam>
		/// <exception cref="T:System.ArgumentNullException">When<paramref name=" asyncResult" /> is null.</exception>
		/// <exception cref="T:System.ArgumentException">When<paramref name=" asyncResult" /> did not originate from this <see cref="T:System.Data.Services.Client.DataServiceContext" /> instance. -or- When the <see cref="M:System.Data.Services.Client.DataServiceContext.EndExecute``1(System.IAsyncResult)" /> method was previously called.</exception>
		/// <exception cref="T:System.InvalidOperationException">When an error is raised either during execution of the request or when it converts the contents of the response message into objects.</exception>
		/// <exception cref="T:System.Data.Services.Client.DataServiceQueryException">When the data service returns an HTTP 404: Resource Not Found error.</exception>
		// Token: 0x06000A90 RID: 2704 RVA: 0x00029C96 File Offset: 0x00027E96
		public IEnumerable<TElement> EndExecute<TElement>(IAsyncResult asyncResult)
		{
			Util.CheckArgumentNull<IAsyncResult>(asyncResult, "asyncResult");
			return DataServiceRequest.EndExecute<TElement>(this, this, "Execute", asyncResult);
		}

		/// <summary>Called to complete the <see cref="M:System.Data.Services.Client.DataServiceContext.BeginExecute``1(System.Uri,System.AsyncCallback,System.Object)" />.</summary>
		/// <returns>The result of the operation.</returns>
		/// <param name="asyncResult">An <see cref="T:System.IAsyncResult" /> that represents the status of the asynchronous operation.</param>
		/// <remarks>This method should be used in combination with the BeginExecute overload which
		/// expects the request uri to end with a service operation or service action that returns void.</remarks>
		// Token: 0x06000A91 RID: 2705 RVA: 0x00029CB4 File Offset: 0x00027EB4
		public OperationResponse EndExecute(IAsyncResult asyncResult)
		{
			Util.CheckArgumentNull<IAsyncResult>(asyncResult, "asyncResult");
			QueryOperationResponse<object> queryOperationResponse = (QueryOperationResponse<object>)DataServiceRequest.EndExecute<object>(this, this, "ExecuteVoid", asyncResult);
			if (queryOperationResponse.Any<object>())
			{
				throw new DataServiceClientException(Strings.Context_EndExecuteExpectedVoidResponse);
			}
			return queryOperationResponse;
		}

		/// <summary>Sends a request to the data service to execute a specific URI.Not supported by the WCF Data Services 5.0 client for Silverlight.</summary>
		/// <returns>The results of the query operation.</returns>
		/// <param name="requestUri">The URI to which the query request will be sent. The URI may be any valid data service URI. Can contain $ query parameters.</param>
		/// <typeparam name="TElement">The type that the query returns.</typeparam>
		/// <exception cref="T:System.Net.WebException">When a response is not received from a request to the <paramref name="requestUri" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">When <paramref name="requestUri" /> is null.</exception>
		/// <exception cref="T:System.ArgumentException">When <paramref name="requestUri" /> is not a valid URI for the data service.</exception>
		/// <exception cref="T:System.InvalidOperationException">When an error is raised either during execution of the request or when it converts the contents of the response message into objects.</exception>
		/// <exception cref="T:System.Data.Services.Client.DataServiceQueryException">When the data service returns an HTTP 404: Resource Not Found error.</exception>
		// Token: 0x06000A92 RID: 2706 RVA: 0x00029CF4 File Offset: 0x00027EF4
		public IEnumerable<TElement> Execute<TElement>(Uri requestUri)
		{
			return this.InnerSynchExecute<TElement>(requestUri, "GET", null, new OperationParameter[0]);
		}

		/// <summary>Sends a request to the data service to retrieve the next page of data in a paged query result.Not supported by the WCF Data Services 5.0 client for Silverlight.</summary>
		/// <returns>The response that contains the next page of data in the query result.</returns>
		/// <param name="continuation">A <see cref="T:System.Data.Services.Client.DataServiceQueryContinuation`1" /> object that represents the next page of data to return from the data service.</param>
		/// <typeparam name="T">The type returned by the query.</typeparam>
		// Token: 0x06000A93 RID: 2707 RVA: 0x00029D1C File Offset: 0x00027F1C
		public QueryOperationResponse<T> Execute<T>(DataServiceQueryContinuation<T> continuation)
		{
			Util.CheckArgumentNull<DataServiceQueryContinuation<T>>(continuation, "continuation");
			QueryComponents queryComponents = continuation.CreateQueryComponents();
			Uri uri = queryComponents.Uri;
			DataServiceRequest dataServiceRequest = new DataServiceRequest<T>(uri, queryComponents, continuation.Plan);
			return dataServiceRequest.Execute<T>(this, queryComponents);
		}

		/// <summary>Sends a request to the data service to execute a specific URI by using a specific HTTP method.Not supported by the WCF Data Services 5.0 client for Silverlight.</summary>
		/// <returns>The response of the operation.</returns>
		/// <param name="requestUri">The URI to which the query request will be sent. The URI may be any valid data service URI. Can contain $ query parameters.</param>
		/// <param name="httpMethod">The HTTP data transfer method used by the client.</param>
		/// <param name="operationParameters">The operation parameters used.</param>
		/// <remarks>
		/// This overload expects the <paramref name="requestUri" /> to end with a ServiceOperation
		/// or ServiceAction that returns void.
		/// </remarks>
		/// <exception cref="T:System.ArgumentNullException">null requestUri</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="httpMethod" /> is not GET nor POST.</exception>
		/// <exception cref="T:System.InvalidOperationException">problem materializing results of query into objects</exception>
		/// <exception cref="T:System.Net.WebException">failure to get response for requestUri</exception>
		// Token: 0x06000A94 RID: 2708 RVA: 0x00029D5C File Offset: 0x00027F5C
		public OperationResponse Execute(Uri requestUri, string httpMethod, params OperationParameter[] operationParameters)
		{
			QueryOperationResponse<object> queryOperationResponse = (QueryOperationResponse<object>)this.Execute<object>(requestUri, httpMethod, false, operationParameters);
			if (queryOperationResponse.Any<object>())
			{
				throw new DataServiceClientException(Strings.Context_ExecuteExpectedVoidResponse);
			}
			return queryOperationResponse;
		}

		/// <summary>Sends a request to the data service to execute a specific URI by using a specific HTTP method.Not supported by the WCF Data Services 5.0 client for Silverlight.</summary>
		/// <returns>Returns <see cref="T:System.Collections.Generic.IEnumerable`1" />.</returns>
		/// <param name="requestUri">The URI to which the query request will be sent. The URI may be any valid data service URI. Can contain $ query parameters.</param>
		/// <param name="httpMethod">The HTTP data transfer method used by the client.</param>
		/// <param name="singleResult">Attribute used on service operations to specify that they return a single instance of their return element.</param>
		/// <param name="operationParameters">The operation parameters used.</param>
		/// <typeparam name="TElement">The type returned by the query.</typeparam>
		/// <exception cref="T:System.ArgumentNullException">null requestUri</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="httpMethod" /> is not GET nor POST.</exception>
		/// <exception cref="T:System.InvalidOperationException">problem materializing results of query into objects</exception>
		/// <exception cref="T:System.Net.WebException">failure to get response for requestUri</exception>
		// Token: 0x06000A95 RID: 2709 RVA: 0x00029D8D File Offset: 0x00027F8D
		public IEnumerable<TElement> Execute<TElement>(Uri requestUri, string httpMethod, bool singleResult, params OperationParameter[] operationParameters)
		{
			return this.InnerSynchExecute<TElement>(requestUri, httpMethod, new bool?(singleResult), operationParameters);
		}

		/// <summary>Asynchronously submits the pending changes to the data service collected by the <see cref="T:System.Data.Services.Client.DataServiceContext" /> since the last time changes were saved.</summary>
		/// <returns>An IAsyncResult that represents the status of the asynchronous operation.</returns>
		/// <param name="callback">The delegate to call when the operation is completed.</param>
		/// <param name="state">The user-defined state object that is used to pass context data to the callback method.</param>
		// Token: 0x06000A96 RID: 2710 RVA: 0x00029D9F File Offset: 0x00027F9F
		public IAsyncResult BeginSaveChanges(AsyncCallback callback, object state)
		{
			return this.BeginSaveChanges(this.SaveChangesDefaultOptions, callback, state);
		}

		/// <summary>Asynchronously submits the pending changes to the data service collected by the <see cref="T:System.Data.Services.Client.DataServiceContext" /> since the last time changes were saved.</summary>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that represents the status of the asynchronous operation.</returns>
		/// <param name="options">The options for how the client can save the pending set of changes.</param>
		/// <param name="callback">The delegate to call when the operation is completed.</param>
		/// <param name="state">The user-defined state object that is used to pass context data to the callback method.</param>
		/// <remarks>
		/// BeginSaveChanges will asynchronously attach identity Uri returned by server to sucessfully added entites.
		/// EndSaveChanges will apply updated values to entities, raise ReadingEntity events and change entity states.
		/// </remarks>
		// Token: 0x06000A97 RID: 2711 RVA: 0x00029DB0 File Offset: 0x00027FB0
		public IAsyncResult BeginSaveChanges(SaveChangesOptions options, AsyncCallback callback, object state)
		{
			this.ValidateSaveChangesOptions(options);
			BaseSaveResult baseSaveResult = BaseSaveResult.CreateSaveResult(this, "SaveChanges", null, options, callback, state);
			if (baseSaveResult.IsBatchRequest)
			{
				((BatchSaveResult)baseSaveResult).BatchBeginRequest();
			}
			else
			{
				((SaveResult)baseSaveResult).BeginCreateNextChange();
			}
			return baseSaveResult;
		}

		/// <summary>Called to complete the <see cref="M:System.Data.Services.Client.DataServiceContext.BeginSaveChanges(System.AsyncCallback,System.Object)" /> operation.</summary>
		/// <returns>A <see cref="T:System.Data.Services.Client.DataServiceResponse" /> object that indicates the result of the batch operation.</returns>
		/// <param name="asyncResult">An <see cref="T:System.IAsyncResult" /> that represents the status of the asynchronous operation.</param>
		// Token: 0x06000A98 RID: 2712 RVA: 0x00029DF8 File Offset: 0x00027FF8
		public DataServiceResponse EndSaveChanges(IAsyncResult asyncResult)
		{
			BaseSaveResult baseSaveResult = BaseAsyncResult.EndExecute<BaseSaveResult>(this, "SaveChanges", asyncResult);
			DataServiceResponse dataServiceResponse = baseSaveResult.EndRequest();
			if (this.ChangesSaved != null)
			{
				this.ChangesSaved(this, new SaveChangesEventArgs(dataServiceResponse));
			}
			return dataServiceResponse;
		}

		/// <summary>Saves the changes that the <see cref="T:System.Data.Services.Client.DataServiceContext" /> is tracking to storage.Not supported by the WCF Data Services 5.0 client for Silverlight.</summary>
		/// <returns>A <see cref="T:System.Data.Services.Client.DataServiceResponse" /> that contains status, headers, and errors that result from the call to <see cref="M:System.Data.Services.Client.DataServiceContext.SaveChanges.Remarks" />.</returns>
		// Token: 0x06000A99 RID: 2713 RVA: 0x00029E34 File Offset: 0x00028034
		public DataServiceResponse SaveChanges()
		{
			return this.SaveChanges(this.SaveChangesDefaultOptions);
		}

		/// <summary>Saves the changes that the <see cref="T:System.Data.Services.Client.DataServiceContext" /> is tracking to storage.Not supported by the WCF Data Services 5.0 client for Silverlight.</summary>
		/// <returns>A <see cref="T:System.Data.Services.Client.DataServiceResponse" /> that contains status, headers, and errors that result from the call to <see cref="M:System.Data.Services.Client.DataServiceContext.SaveChanges" />.</returns>
		/// <param name="options">A member of the <see cref="T:System.Data.Services.Client.MergeOption" /> enumeration that specifies the materialization option.</param>
		// Token: 0x06000A9A RID: 2714 RVA: 0x00029E44 File Offset: 0x00028044
		public DataServiceResponse SaveChanges(SaveChangesOptions options)
		{
			this.ValidateSaveChangesOptions(options);
			BaseSaveResult baseSaveResult = BaseSaveResult.CreateSaveResult(this, "SaveChanges", null, options, null, null);
			if (baseSaveResult.IsBatchRequest)
			{
				((BatchSaveResult)baseSaveResult).BatchRequest();
			}
			else
			{
				((SaveResult)baseSaveResult).CreateNextChange();
			}
			DataServiceResponse dataServiceResponse = baseSaveResult.EndRequest();
			if (this.ChangesSaved != null)
			{
				this.ChangesSaved(this, new SaveChangesEventArgs(dataServiceResponse));
			}
			return dataServiceResponse;
		}

		/// <summary>Adds the specified link to the set of objects the <see cref="T:System.Data.Services.Client.DataServiceContext" /> is tracking.</summary>
		/// <param name="source">The source object for the new link.</param>
		/// <param name="sourceProperty">The name of the navigation property on the source object that returns the related object.</param>
		/// <param name="target">The object related to the source object by the new link. </param>
		/// <exception cref="T:System.ArgumentNullException">When <paramref name="source" />, <paramref name="sourceProperty" />, or <paramref name="target" /> are null.</exception>
		/// <exception cref="T:System.InvalidOperationException">If a link already exists.-or-If either the <paramref name="source" /> or <paramref name="target" /> objects are in a <see cref="F:System.Data.Services.Client.EntityStates.Detached" /> or <see cref="F:System.Data.Services.Client.EntityStates.Deleted" /> state.-or-If <paramref name="sourceProperty" /> is not a collection.</exception>
		/// <remarks>
		/// Notifies the context that a new link exists between the <paramref name="source" /> and <paramref name="target" /> objects
		/// and that the link is represented via the source.<paramref name="sourceProperty" /> which is a collection.
		/// The context adds this link to the set of newly created links to be sent to
		/// the data service on the next call to SaveChanges().
		/// Links are one way relationships.  If a back pointer exists (ie. two way association),
		/// this method should be called a second time to notify the context object of the second link.
		/// </remarks>
		// Token: 0x06000A9B RID: 2715 RVA: 0x00029EAC File Offset: 0x000280AC
		public void AddLink(object source, string sourceProperty, object target)
		{
			this.EnsureRelatable(source, sourceProperty, target, EntityStates.Added);
			LinkDescriptor linkDescriptor = new LinkDescriptor(source, sourceProperty, target, this.model);
			this.entityTracker.AddLink(linkDescriptor);
			linkDescriptor.State = EntityStates.Added;
			this.entityTracker.IncrementChange(linkDescriptor);
		}

		/// <summary>Notifies the <see cref="T:System.Data.Services.Client.DataServiceContext" /> to start tracking the specified link that defines a relationship between entity objects.</summary>
		/// <param name="source">The source object in the new link.</param>
		/// <param name="sourceProperty">The name of the property on the source object that represents the link between the source and target object.</param>
		/// <param name="target">The target object in the link that is bound to the source object specified in this call. The target object must be of the type identified by the source property or a subtype.</param>
		/// <exception cref="T:System.ArgumentNullException">When <paramref name="source" />, <paramref name="sourceProperty" />, or <paramref name="target" /> is null.</exception>
		/// <exception cref="T:System.InvalidOperationException">When the link between the two entities already exists.-or-When <paramref name="source" /> or <paramref name="target" /> is in an <see cref="F:System.Data.Services.Client.EntityStates.Added" /> or <see cref="F:System.Data.Services.Client.EntityStates.Deleted" /> state.</exception>
		// Token: 0x06000A9C RID: 2716 RVA: 0x00029EF2 File Offset: 0x000280F2
		public void AttachLink(object source, string sourceProperty, object target)
		{
			this.AttachLink(source, sourceProperty, target, MergeOption.NoTracking);
		}

		/// <summary>Removes the specified link from the list of links being tracked by the <see cref="T:System.Data.Services.Client.DataServiceContext" />.</summary>
		/// <returns>Returns true if the specified entity was detached; otherwise false.</returns>
		/// <param name="source">The source object participating in the link to be marked for deletion.</param>
		/// <param name="sourceProperty">The name of the property on the source object that represents the source in the link between the source and the target.</param>
		/// <param name="target">The target object involved in the link that is bound to the source object. The target object must be of the type identified by the source property or a subtype.</param>
		/// <exception cref="T:System.ArgumentNullException">When <paramref name="source" /> or <paramref name="sourceProperty" /> are null.</exception>
		/// <exception cref="T:System.ArgumentException">When <paramref name="sourceProperty" /> is an empty string.</exception>
		/// <remarks>Any link being tracked by the context, regardless of its current state, can be detached.  </remarks>
		// Token: 0x06000A9D RID: 2717 RVA: 0x00029F00 File Offset: 0x00028100
		public bool DetachLink(object source, string sourceProperty, object target)
		{
			Util.CheckArgumentNull<object>(source, "source");
			Util.CheckArgumentNullAndEmpty(sourceProperty, "sourceProperty");
			LinkDescriptor linkDescriptor = this.entityTracker.TryGetLinkDescriptor(source, sourceProperty, target);
			if (linkDescriptor == null)
			{
				return false;
			}
			this.entityTracker.DetachExistingLink(linkDescriptor, false);
			return true;
		}

		/// <summary>Changes the state of the link to deleted in the list of links being tracked by the <see cref="T:System.Data.Services.Client.DataServiceContext" />.</summary>
		/// <param name="source">The source object in the link to be marked for deletion.</param>
		/// <param name="sourceProperty">The name of the navigation property on the source object that is used to access the target object.</param>
		/// <param name="target">The target object involved in the link that is bound to the source object. The target object must be of the type identified by the source property or a subtype.</param>
		/// <exception cref="T:System.ArgumentNullException">When <paramref name="source" />, <paramref name="sourceProperty" />, or <paramref name="target" /> is null.</exception>
		/// <exception cref="T:System.InvalidOperationException">When <paramref name="source" /> or <paramref name="target" /> is in a <see cref="F:System.Data.Services.Client.EntityStates.Detached" /> or <see cref="F:System.Data.Services.Client.EntityStates.Added" /> state.-or-When <paramref name="sourceProperty" /> is not a collection.</exception>
		/// <remarks>
		/// Notifies the context that a link exists between the <paramref name="source" /> and <paramref name="target" /> object
		/// and that the link is represented via the source.<paramref name="sourceProperty" /> which is a collection.
		/// The context adds this link to the set of deleted links to be sent to
		/// the data service on the next call to SaveChanges().
		/// If the specified link exists in the "Added" state, then the link is detached (see DetachLink method) instead.
		/// </remarks>
		// Token: 0x06000A9E RID: 2718 RVA: 0x00029F48 File Offset: 0x00028148
		public void DeleteLink(object source, string sourceProperty, object target)
		{
			bool flag = this.EnsureRelatable(source, sourceProperty, target, EntityStates.Deleted);
			LinkDescriptor linkDescriptor = this.entityTracker.TryGetLinkDescriptor(source, sourceProperty, target);
			if (linkDescriptor != null && EntityStates.Added == linkDescriptor.State)
			{
				this.entityTracker.DetachExistingLink(linkDescriptor, false);
				return;
			}
			if (flag)
			{
				throw Error.InvalidOperation(Strings.Context_NoRelationWithInsertEnd);
			}
			if (linkDescriptor == null)
			{
				LinkDescriptor linkDescriptor2 = new LinkDescriptor(source, sourceProperty, target, this.model);
				this.entityTracker.AddLink(linkDescriptor2);
				linkDescriptor = linkDescriptor2;
			}
			if (EntityStates.Deleted != linkDescriptor.State)
			{
				linkDescriptor.State = EntityStates.Deleted;
				this.entityTracker.IncrementChange(linkDescriptor);
			}
		}

		/// <summary>Notifies the <see cref="T:System.Data.Services.Client.DataServiceContext" /> that a new link exists between the objects specified and that the link is represented by the property specified by the <paramref name="sourceProperty" /> parameter.</summary>
		/// <param name="source">The source object for the new link.</param>
		/// <param name="sourceProperty">The property on the source object that identifies the target object of the new link.</param>
		/// <param name="target">The child object involved in the new link that is to be initialized by calling this method. The target object must be a subtype of the type identified by the <paramref name="sourceProperty" /> parameter. If <paramref name="target" /> is set to null, the call represents a delete link operation.</param>
		/// <exception cref="T:System.ArgumentNullException">When <paramref name="source" />, <paramref name="sourceProperty" /> or <paramref name="target" /> are null.</exception>
		/// <exception cref="T:System.InvalidOperationException">When the specified link already exists.-or-When the objects supplied as <paramref name="source" /> or <paramref name="target" /> are in the <see cref="F:System.Data.Services.Client.EntityStates.Detached" /> or <see cref="F:System.Data.Services.Client.EntityStates.Deleted" /> state.-or-When <paramref name="sourceProperty" /> is not a navigation property that defines a reference to a single related object.</exception>
		/// <remarks>
		/// Notifies the context that a modified link exists between the <paramref name="source" /> and <paramref name="target" /> objects
		/// and that the link is represented via the source.<paramref name="sourceProperty" /> which is a reference.
		/// The context adds this link to the set of modified created links to be sent to
		/// the data service on the next call to SaveChanges().
		/// Links are one way relationships.  If a back pointer exists (ie. two way association),
		/// this method should be called a second time to notify the context object of the second link.
		/// </remarks>
		// Token: 0x06000A9F RID: 2719 RVA: 0x00029FD4 File Offset: 0x000281D4
		public void SetLink(object source, string sourceProperty, object target)
		{
			this.EnsureRelatable(source, sourceProperty, target, EntityStates.Modified);
			LinkDescriptor linkDescriptor = this.entityTracker.DetachReferenceLink(source, sourceProperty, target, MergeOption.NoTracking);
			if (linkDescriptor == null)
			{
				linkDescriptor = new LinkDescriptor(source, sourceProperty, target, this.model);
				this.entityTracker.AddLink(linkDescriptor);
			}
			if (EntityStates.Modified != linkDescriptor.State)
			{
				linkDescriptor.State = EntityStates.Modified;
				this.entityTracker.IncrementChange(linkDescriptor);
			}
		}

		/// <summary>Adds the specified object to the set of objects that the <see cref="T:System.Data.Services.Client.DataServiceContext" /> is tracking.</summary>
		/// <param name="entitySetName">The name of the entity set to which the resource will be added.</param>
		/// <param name="entity">The object to be tracked by the <see cref="T:System.Data.Services.Client.DataServiceContext" />.</param>
		/// <exception cref="T:System.ArgumentNullException">When <paramref name="entitySetName" /> or <paramref name="entity" /> is null.</exception>
		/// <exception cref="T:System.ArgumentException">When <paramref name="entitySetName" /> is empty.-or-When <paramref name="entity" /> does not have a key property defined.</exception>
		/// <exception cref="T:System.InvalidOperationException">When the entity is already being tracked by the context.</exception>
		/// <remarks>
		/// It does not follow the object graph and add related objects.
		/// Any leading or trailing forward slashes will automatically be trimmed from entitySetName.
		/// </remarks>
		// Token: 0x06000AA0 RID: 2720 RVA: 0x0002A03C File Offset: 0x0002823C
		public void AddObject(string entitySetName, object entity)
		{
			DataServiceContext.ValidateEntitySetName(ref entitySetName);
			DataServiceContext.ValidateEntityType(entity, this.Model);
			EntityDescriptor entityDescriptor = new EntityDescriptor(this.model)
			{
				Entity = entity,
				State = EntityStates.Added,
				EntitySetName = entitySetName
			};
			entityDescriptor.SetEntitySetUriForInsert(this.BaseUriResolver.GetEntitySetUri(entitySetName));
			this.EntityTracker.AddEntityDescriptor(entityDescriptor);
			this.EntityTracker.IncrementChange(entityDescriptor);
		}

		/// <summary>Adds a related object to the context and creates the link that defines the relationship between the two objects in a single request.</summary>
		/// <param name="source">The parent object that is being tracked by the context.</param>
		/// <param name="sourceProperty">The name of the navigation property that returns the related object based on an association between the two entities.</param>
		/// <param name="target">The related object that is being added.</param>
		// Token: 0x06000AA1 RID: 2721 RVA: 0x0002A0AC File Offset: 0x000282AC
		public void AddRelatedObject(object source, string sourceProperty, object target)
		{
			Util.CheckArgumentNull<object>(source, "source");
			Util.CheckArgumentNullAndEmpty(sourceProperty, "sourceProperty");
			Util.CheckArgumentNull<object>(target, "target");
			DataServiceContext.ValidateEntityType(source, this.Model);
			EntityDescriptor entityDescriptor = this.entityTracker.GetEntityDescriptor(source);
			if (entityDescriptor.State == EntityStates.Deleted)
			{
				throw Error.InvalidOperation(Strings.Context_AddRelatedObjectSourceDeleted);
			}
			ClientTypeAnnotation clientTypeAnnotation = this.model.GetClientTypeAnnotation(this.model.GetOrCreateEdmType(source.GetType()));
			ClientPropertyAnnotation property = clientTypeAnnotation.GetProperty(sourceProperty, false);
			if (property.IsKnownType || !property.IsEntityCollection)
			{
				throw Error.InvalidOperation(Strings.Context_AddRelatedObjectCollectionOnly);
			}
			ClientTypeAnnotation clientTypeAnnotation2 = this.model.GetClientTypeAnnotation(this.model.GetOrCreateEdmType(target.GetType()));
			DataServiceContext.ValidateEntityType(target, this.Model);
			ClientTypeAnnotation clientTypeAnnotation3 = this.model.GetClientTypeAnnotation(this.model.GetOrCreateEdmType(property.EntityCollectionItemType));
			if (!clientTypeAnnotation3.ElementType.IsAssignableFrom(clientTypeAnnotation2.ElementType))
			{
				throw Error.Argument(Strings.Context_RelationNotRefOrCollection, "target");
			}
			EntityDescriptor entityDescriptor2 = new EntityDescriptor(this.model)
			{
				Entity = target,
				State = EntityStates.Added
			};
			entityDescriptor2.SetParentForInsert(entityDescriptor, sourceProperty);
			this.EntityTracker.AddEntityDescriptor(entityDescriptor2);
			LinkDescriptor relatedEnd = entityDescriptor2.GetRelatedEnd();
			relatedEnd.State = EntityStates.Added;
			this.entityTracker.AddLink(relatedEnd);
			this.entityTracker.IncrementChange(entityDescriptor2);
		}

		/// <summary>Notifies the <see cref="T:System.Data.Services.Client.DataServiceContext" /> to start tracking the specified resource and supplies the location of the resource within the specified resource set.</summary>
		/// <param name="entitySetName">The name of the set that contains the resource.</param>
		/// <param name="entity">The resource to be tracked by the <see cref="T:System.Data.Services.Client.DataServiceContext" />. The resource is attached in the Unchanged state.</param>
		/// <exception cref="T:System.ArgumentNullException">When <paramref name="entity" /> or <paramref name="entitySetName" /> is null.</exception>
		/// <exception cref="T:System.ArgumentException">When <paramref name="entitySetName" /> is an empty string.-or-When the <paramref name="entity" /> does not have a key property defined.</exception>
		/// <exception cref="T:System.InvalidOperationException">When the <paramref name="entity" /> is already being tracked by the context.</exception>
		/// <remarks>It does not follow the object graph and attach related objects.</remarks>
		// Token: 0x06000AA2 RID: 2722 RVA: 0x0002A217 File Offset: 0x00028417
		public void AttachTo(string entitySetName, object entity)
		{
			this.AttachTo(entitySetName, entity, null);
		}

		/// <summary>Notifies the <see cref="T:System.Data.Services.Client.DataServiceContext" /> to start tracking the specified resource and supplies the location of the resource in the specified resource set.</summary>
		/// <param name="entitySetName">The string value that contains the name of the entity set to which to the entity is attached.</param>
		/// <param name="entity">The entity to add.</param>
		/// <param name="etag">An etag value that represents the state of the entity the last time it was retrieved from the data service. This value is treated as an opaque string; no validation is performed on it by the client library.</param>
		/// <exception cref="T:System.ArgumentNullException">When <paramref name="entitySetName" /> is null.-or-When <paramref name="entity" /> is null.</exception>
		/// <exception cref="T:System.ArgumentException">When <paramref name="entitySetName" /> is an empty string.-or-When the supplied object does not have a key property.</exception>
		/// <exception cref="T:System.InvalidOperationException">When the supplied object is already being tracked by the context</exception>
		/// <remarks>It does not follow the object graph and attach related objects.</remarks>
		// Token: 0x06000AA3 RID: 2723 RVA: 0x0002A224 File Offset: 0x00028424
		public void AttachTo(string entitySetName, object entity, string etag)
		{
			DataServiceContext.ValidateEntitySetName(ref entitySetName);
			Util.CheckArgumentNull<object>(entity, "entity");
			EntityDescriptor entityDescriptor = new EntityDescriptor(this.model)
			{
				Entity = entity,
				ETag = etag,
				State = EntityStates.Unchanged,
				EntitySetName = entitySetName
			};
			ODataEntityMetadataBuilder entityMetadataBuilderInternal = this.GetEntityMetadataBuilderInternal(entityDescriptor);
			entityDescriptor.EditLink = entityMetadataBuilderInternal.GetEditLink();
			entityDescriptor.Identity = entityMetadataBuilderInternal.GetId();
			this.entityTracker.InternalAttachEntityDescriptor(entityDescriptor, true);
		}

		/// <summary>Changes the state of the specified object to be deleted in the <see cref="T:System.Data.Services.Client.DataServiceContext" />.</summary>
		/// <param name="entity">The tracked entity to be changed to the deleted state.</param>
		/// <exception cref="T:System.ArgumentNullException">When <paramref name="entity" /> is null.</exception>
		/// <exception cref="T:System.InvalidOperationException">When the object is not being tracked by the <see cref="T:System.Data.Services.Client.DataServiceContext" />.</exception>
		/// <remarks>
		/// Existings objects in the Added state become detached.
		/// </remarks>
		// Token: 0x06000AA4 RID: 2724 RVA: 0x0002A29C File Offset: 0x0002849C
		public void DeleteObject(object entity)
		{
			this.DeleteObjectInternal(entity, false);
		}

		/// <summary>Removes the entity from the list of entities that the <see cref="T:System.Data.Services.Client.DataServiceContext" /> is tracking.</summary>
		/// <returns>Returns true if the specified entity was detached; otherwise false.</returns>
		/// <param name="entity">The tracked entity to be detached from the <see cref="T:System.Data.Services.Client.DataServiceContext" />.</param>
		/// <exception cref="T:System.ArgumentNullException">When <paramref name="entity" /> is null.</exception>
		// Token: 0x06000AA5 RID: 2725 RVA: 0x0002A2A8 File Offset: 0x000284A8
		public bool Detach(object entity)
		{
			Util.CheckArgumentNull<object>(entity, "entity");
			EntityDescriptor entityDescriptor = this.entityTracker.TryGetEntityDescriptor(entity);
			return entityDescriptor != null && this.entityTracker.DetachResource(entityDescriptor);
		}

		/// <summary>Changes the state of the specified object in the <see cref="T:System.Data.Services.Client.DataServiceContext" /> to <see cref="F:System.Data.Services.Client.EntityStates.Modified" />.</summary>
		/// <param name="entity">The tracked entity to be assigned to the <see cref="F:System.Data.Services.Client.EntityStates.Modified" /> state.</param>
		/// <exception cref="T:System.ArgumentNullException">When <paramref name="entity" /> is null.</exception>
		/// <exception cref="T:System.ArgumentException">When <paramref name="entity" /> is in the <see cref="F:System.Data.Services.Client.EntityStates.Detached" /> state.</exception>
		// Token: 0x06000AA6 RID: 2726 RVA: 0x0002A2DF File Offset: 0x000284DF
		public void UpdateObject(object entity)
		{
			this.UpdateObjectInternal(entity, false);
		}

		/// <summary>
		/// Changes the state of the given entity. 
		/// Note that the 'Added' state is not supported by this method, and that AddObject or AddRelatedObject should be used instead.
		/// If the state 'Modified' is given, calling this method is exactly equivalent to calling UpdateObject.
		/// If the state 'Deleted' is given, calling this method is exactly equivalent to calling DeleteObject.
		/// If the state 'Detached' is given, calling this method is exactly equivalent to calling Detach.
		/// If the state 'Unchanged' is given, the state will be changed, but no other modifications will be made to the entity or entity descriptor associated with it.
		/// </summary>
		/// <param name="entity">The entity whose state to change.</param>
		/// <param name="state">The new state of the entity.</param>
		// Token: 0x06000AA7 RID: 2727 RVA: 0x0002A2EC File Offset: 0x000284EC
		public void ChangeState(object entity, EntityStates state)
		{
			switch (state)
			{
			case EntityStates.Detached:
				this.Detach(entity);
				return;
			case EntityStates.Unchanged:
				this.SetStateToUnchanged(entity);
				return;
			case EntityStates.Detached | EntityStates.Unchanged:
				break;
			case EntityStates.Added:
				throw Error.NotSupported(Strings.Context_CannotChangeStateToAdded);
			default:
				if (state == EntityStates.Deleted)
				{
					this.DeleteObjectInternal(entity, true);
					return;
				}
				if (state == EntityStates.Modified)
				{
					this.UpdateObjectInternal(entity, true);
					return;
				}
				break;
			}
			throw Error.InternalError(InternalError.UnvalidatedEntityState);
		}

		/// <summary>Test retrieval of an entity being tracked by the <see cref="T:System.Data.Services.Client.DataServiceContext" /> by reference to the URI of the entity.</summary>
		/// <returns>If an entity is found at <paramref name="identity" />, the entity is returned in the out parameter <paramref name="entity" /> and true is returned. If no entity is found, false is returned.</returns>
		/// <param name="identity">The URI of the tracked entity to be retrieved.</param>
		/// <param name="entity">The entity to be retrieved.</param>
		/// <typeparam name="TEntity">The type of the entity.</typeparam>
		/// <exception cref="T:System.ArgumentNullException">When <paramref name="identity" /> is null.</exception>
		/// <remarks>entities in added state are not likely to have a identity</remarks>
		// Token: 0x06000AA8 RID: 2728 RVA: 0x0002A354 File Offset: 0x00028554
		public bool TryGetEntity<TEntity>(Uri identity, out TEntity entity) where TEntity : class
		{
			entity = default(TEntity);
			Util.CheckArgumentNull<Uri>(identity, "relativeUri");
			EntityStates entityStates;
			entity = (TEntity)((object)this.EntityTracker.TryGetEntity(UriUtil.UriToString(identity), out entityStates));
			return null != entity;
		}

		/// <summary>Retrieves the canonical URI associated with the specified entity, if available.</summary>
		/// <returns>Returns true if the canonical URI is returned in the out parameter. If the specified entity is not tracked by the <see cref="T:System.Data.Services.Client.DataServiceContext" /> or is in the added state, no URI is available and false is returned.</returns>
		/// <param name="entity">The entity identified by the <paramref name="identity" />.</param>
		/// <param name="identity">The URI of the entity.</param>
		/// <exception cref="T:System.ArgumentNullException">When <paramref name="entity" /> is null.</exception>
		/// <remarks>Entities in added state are not likely to have an identity. Though the identity might use a dereferencable scheme, you MUST NOT assume it can be dereferenced.</remarks>
		// Token: 0x06000AA9 RID: 2729 RVA: 0x0002A3A4 File Offset: 0x000285A4
		public bool TryGetUri(object entity, out Uri identity)
		{
			identity = null;
			Util.CheckArgumentNull<object>(entity, "entity");
			EntityDescriptor entityDescriptor = this.entityTracker.TryGetEntityDescriptor(entity);
			if (entityDescriptor != null && entityDescriptor.Identity != null && object.ReferenceEquals(entityDescriptor, this.entityTracker.TryGetEntityDescriptor(entityDescriptor.Identity)))
			{
				string identity2 = entityDescriptor.Identity;
				identity = UriUtil.CreateUri(identity2, UriKind.Absolute);
			}
			return null != identity;
		}

		/// <summary>
		/// Execute the <paramref name="requestUri" /> using <paramref name="httpMethod" />.
		/// </summary>
		/// <typeparam name="TElement">Element type of the result. </typeparam>
		/// <param name="requestUri">Request URI to execute.</param>
		/// <param name="httpMethod">HttpMethod to use. Only GET or POST are supported.</param>
		/// <param name="singleResult">If set to true, indicates that a single result is expected as a response.
		/// False indicates that a collection of TElement is assumed. Should be null for void, entry, and feed cases. 
		/// This function will check if TElement is an entity type and set singleResult to null in this case.</param>
		/// <param name="operationParameters">The operation parameters associated with the service operation.</param>
		/// <returns>A QueryOperationResponse that is enumerable over the results and holds other response information.</returns>
		/// <exception cref="T:System.ArgumentNullException">null requestUri</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="httpMethod" /> is not GET nor POST.</exception>
		/// <exception cref="T:System.InvalidOperationException">problem materializing results of query into objects</exception>
		/// <exception cref="T:System.Net.WebException">failure to get response for requestUri</exception>
		// Token: 0x06000AAA RID: 2730 RVA: 0x0002A40C File Offset: 0x0002860C
		internal QueryOperationResponse<TElement> InnerSynchExecute<TElement>(Uri requestUri, string httpMethod, bool? singleResult, params OperationParameter[] operationParameters)
		{
			List<UriOperationParameter> list = null;
			List<BodyOperationParameter> list2 = null;
			this.ValidateExecuteParameters<TElement>(ref requestUri, httpMethod, ref singleResult, out list2, out list, operationParameters);
			QueryComponents queryComponents = new QueryComponents(requestUri, Util.DataServiceVersionEmpty, typeof(TElement), null, null, httpMethod, singleResult, list2, list);
			requestUri = queryComponents.Uri;
			DataServiceRequest dataServiceRequest = new DataServiceRequest<TElement>(requestUri, queryComponents, null);
			return dataServiceRequest.Execute<TElement>(this, queryComponents);
		}

		/// <summary>Begins the execution of the request uri based on the http method.</summary>
		/// <typeparam name="TElement">element type of the result</typeparam>
		/// <param name="requestUri">request to execute</param>
		/// <param name="callback">User callback when results from execution are available.</param>
		/// <param name="state">user state in IAsyncResult</param>
		/// <param name="httpMethod">HttpMethod to use. Only GET and POST are supported.</param>
		/// <param name="method">async method name at the source.</param>
		/// <param name="singleResult">If set to true, indicates that a single result is expected as a response.</param>
		/// <param name="operationParameters">The operation parameters associated with the service operation.</param>
		/// <returns>async result object</returns>
		// Token: 0x06000AAB RID: 2731 RVA: 0x0002A464 File Offset: 0x00028664
		internal IAsyncResult InnerBeginExecute<TElement>(Uri requestUri, AsyncCallback callback, object state, string httpMethod, string method, bool? singleResult, params OperationParameter[] operationParameters)
		{
			List<UriOperationParameter> list = null;
			List<BodyOperationParameter> list2 = null;
			this.ValidateExecuteParameters<TElement>(ref requestUri, httpMethod, ref singleResult, out list2, out list, operationParameters);
			QueryComponents queryComponents = new QueryComponents(requestUri, Util.DataServiceVersionEmpty, typeof(TElement), null, null, httpMethod, singleResult, list2, list);
			requestUri = queryComponents.Uri;
			return new DataServiceRequest<TElement>(requestUri, queryComponents, null).BeginExecute(this, this, callback, state, method);
		}

		/// <summary>
		/// Track a binding.
		/// </summary>
		/// <param name="source">Source resource.</param>
		/// <param name="sourceProperty">Property on the source resource that relates to the target resource.</param>
		/// <param name="target">Target resource.</param>
		/// <param name="linkMerge">merge operation</param>
		// Token: 0x06000AAC RID: 2732 RVA: 0x0002A4C0 File Offset: 0x000286C0
		internal void AttachLink(object source, string sourceProperty, object target, MergeOption linkMerge)
		{
			this.EnsureRelatable(source, sourceProperty, target, EntityStates.Unchanged);
			this.entityTracker.AttachLink(source, sourceProperty, target, linkMerge);
		}

		/// <summary>
		///  Creates the OData request message to write the headers and payload into.
		/// </summary>
		/// <param name="requestMessageArgs">The arguments for creating the message.</param>
		/// <param name="headersToReset">List of header names that needs to be reset after calling SendingRequest event.</param>
		/// <param name="descriptor">Descriptor to expose in SendingRequest2</param>
		/// <returns>An instance of IODataRequestMessage with the given headers and version.</returns>
		// Token: 0x06000AAD RID: 2733 RVA: 0x0002A4E0 File Offset: 0x000286E0
		internal ODataRequestMessageWrapper CreateODataRequestMessage(BuildingRequestEventArgs requestMessageArgs, IEnumerable<string> headersToReset, Descriptor descriptor)
		{
			ODataRequestMessageWrapper odataRequestMessageWrapper = new RequestInfo(this).WriteHelper.CreateRequestMessage(requestMessageArgs);
			if (headersToReset != null)
			{
				odataRequestMessageWrapper.AddHeadersToReset(headersToReset);
			}
			odataRequestMessageWrapper.FireSendingRequest2(descriptor);
			return odataRequestMessageWrapper;
		}

		/// <summary>
		/// user hook to resolve name into a type
		/// </summary>
		/// <param name="wireName">name to resolve</param>
		/// <returns>Null if no type resolver is registered, otherwise returns whatever is returned by the type resolver.</returns>
		// Token: 0x06000AAE RID: 2734 RVA: 0x0002A514 File Offset: 0x00028714
		internal Type ResolveTypeFromName(string wireName)
		{
			Func<string, Type> func = this.ResolveType;
			if (func != null)
			{
				return func(wireName);
			}
			return null;
		}

		/// <summary>
		/// The reverse of ResolveType, use for complex types and LINQ query expression building
		/// </summary>
		/// <param name="type">client type</param>
		/// <returns>type for the server</returns>
		// Token: 0x06000AAF RID: 2735 RVA: 0x0002A534 File Offset: 0x00028734
		internal string ResolveNameFromType(Type type)
		{
			Func<Type, string> func = this.ResolveName;
			if (func == null)
			{
				return null;
			}
			return func(type);
		}

		/// <summary>
		/// Fires the WritingEntity event
		/// </summary>
		/// <param name="entity">Entity being serialized</param>
		/// <param name="data">XML data of the ATOM entry</param>
		/// <param name="baseUri">The xml base of the feed or entry containing the current ATOM entry</param>
		// Token: 0x06000AB0 RID: 2736 RVA: 0x0002A554 File Offset: 0x00028754
		internal void FireWritingAtomEntityEvent(object entity, XElement data, Uri baseUri)
		{
			ReadingWritingEntityEventArgs e = new ReadingWritingEntityEventArgs(entity, data, baseUri);
			this.WritingAtomEntity(this, e);
		}

		/// <summary>
		/// Fires the SendingRequest event.
		/// </summary>
		/// <param name="eventArgs">SendingRequestEventArgs instance containing all information about the request.</param>
		// Token: 0x06000AB1 RID: 2737 RVA: 0x0002A577 File Offset: 0x00028777
		internal void FireSendingRequest(SendingRequestEventArgs eventArgs)
		{
			this.InnerSendingRequest(this, eventArgs);
		}

		/// <summary>
		/// Fires the SendingRequest2 event.
		/// </summary>
		/// <param name="eventArgs">SendingRequest2EventArgs instance containing all information about the request.</param>
		// Token: 0x06000AB2 RID: 2738 RVA: 0x0002A586 File Offset: 0x00028786
		internal void FireSendingRequest2(SendingRequest2EventArgs eventArgs)
		{
			this.SendingRequest2(this, eventArgs);
		}

		/// <summary>
		/// Fires the ReceivingResponse event.
		/// </summary>
		/// <param name="receivingResponseEventArgs">Args instance containing information about the response.</param>
		// Token: 0x06000AB3 RID: 2739 RVA: 0x0002A595 File Offset: 0x00028795
		internal void FireReceivingResponseEvent(ReceivingResponseEventArgs receivingResponseEventArgs)
		{
			if (this.ReceivingResponse != null)
			{
				this.ReceivingResponse(this, receivingResponseEventArgs);
			}
		}

		/// <summary>
		/// This method wraps the HttpWebRequest.GetSyncronousResponse method call. The reasons for doing this are to give us a place
		/// to invoke internal test hook callbacks that can validate the response headers, and also so that we can do
		/// debug validation to make sure that the headers have not changed since they were originally configured on the request.
		/// </summary>
		/// <param name="request">HttpWebRequest instance</param>
		/// <param name="handleWebException">If set to true, this method will only re-throw the WebException that was caught if
		/// the response in the exception is null. If set to false, this method will always re-throw in case of a WebException.</param>
		/// <returns>
		/// Returns the HttpWebResponse from the wrapped GetSyncronousResponse method.
		/// </returns>
		// Token: 0x06000AB4 RID: 2740 RVA: 0x0002A5AC File Offset: 0x000287AC
		internal IODataResponseMessage GetSyncronousResponse(ODataRequestMessageWrapper request, bool handleWebException)
		{
			return this.GetResponseHelper(request, null, handleWebException);
		}

		/// <summary>
		/// This method wraps the HttpWebRequest.EndGetResponse method call. The reason for doing this is to give us a place
		/// to invoke internal test hook callbacks that can validate the response headers.
		/// </summary>
		/// <param name="request">HttpWebRequest instance</param>
		/// <param name="asyncResult">Async result obtained from previous call to BeginGetResponse.</param>
		/// <returns>Returns the HttpWebResponse from the wrapped EndGetResponse method.</returns>
		// Token: 0x06000AB5 RID: 2741 RVA: 0x0002A5B7 File Offset: 0x000287B7
		internal IODataResponseMessage EndGetResponse(ODataRequestMessageWrapper request, IAsyncResult asyncResult)
		{
			return this.GetResponseHelper(request, asyncResult, true);
		}

		/// <summary>
		/// Invokes the sendRequest test hook callback with a reference to the HttpWebRequest
		/// </summary>
		/// <param name="request">HttpWebRequest to provide in the callback.</param>
		// Token: 0x06000AB6 RID: 2742 RVA: 0x0002A5C2 File Offset: 0x000287C2
		internal void InternalSendRequest(HttpWebRequest request)
		{
			if (this.sendRequest != null)
			{
				this.sendRequest(request);
			}
		}

		/// <summary>
		/// Invokes the getRequestWrappingStream test hook callback, so that the test code can wrap the stream and see what gets written to it.
		/// </summary>
		/// <param name="requestStream">Underlying HTTP stream to be wrapped</param>
		/// <returns>
		/// If the test hook is being used, returns the stream provided by the callback, otherwise returns the original stream.
		/// </returns>
		// Token: 0x06000AB7 RID: 2743 RVA: 0x0002A5D8 File Offset: 0x000287D8
		internal Stream InternalGetRequestWrappingStream(Stream requestStream)
		{
			if (this.getRequestWrappingStream == null)
			{
				return requestStream;
			}
			return this.getRequestWrappingStream(requestStream);
		}

		/// <summary>
		/// Invokes the sendResponse test hook callback with a reference to the HttpWebResponse
		/// </summary>
		/// <param name="response">HttpWebResponse to provide in the callback.</param>
		// Token: 0x06000AB8 RID: 2744 RVA: 0x0002A5F0 File Offset: 0x000287F0
		internal void InternalSendResponse(HttpWebResponse response)
		{
			if (this.sendResponse != null)
			{
				this.sendResponse(response);
			}
		}

		/// <summary>
		/// Invokes the getResponseWrappingStream test hook callback, so that the test code can wrap the stream and see what gets read from it.
		/// </summary>
		/// <param name="responseStream">Underlying HTTP stream to be wrapped</param>
		/// <returns>
		/// If the test hook is being used, returns the stream provided by the callback, otherwise returns the original stream.
		/// </returns>
		// Token: 0x06000AB9 RID: 2745 RVA: 0x0002A606 File Offset: 0x00028806
		internal Stream InternalGetResponseWrappingStream(Stream responseStream)
		{
			if (this.getResponseWrappingStream == null)
			{
				return responseStream;
			}
			return this.getResponseWrappingStream(responseStream);
		}

		/// <summary>
		/// Gets an entity metadata builder to evaluate metadata which is not present in payloads, or for which the payload is not available.
		/// </summary>
		/// <param name="entitySetName">Name of the entity set to which the entity belongs.</param>
		/// <param name="entityInstance">The entity to build metadata for.</param>
		/// <returns>
		/// A metadata builder for the entity tracked by the given entity instance.
		/// </returns>
		/// <remarks>
		/// This is used for example to determine the edit link for an entity if the payload didn't have one, or to determine the URL for a navigation when building a query through LINQ.
		/// </remarks>
		// Token: 0x06000ABA RID: 2746 RVA: 0x0002A61E File Offset: 0x0002881E
		internal virtual ODataEntityMetadataBuilder GetEntityMetadataBuilder(string entitySetName, IEdmStructuredValue entityInstance)
		{
			return new ConventionalODataEntityMetadataBuilder(this.baseUriResolver, entitySetName, entityInstance, this.UrlConventions);
		}

		/// <summary>
		/// Fires the BuildingRequest event to get a new RequestMessageArgs object.
		/// </summary>
		/// <param name="method">Http method for the request.</param>
		/// <param name="requestUri">Base Uri for the request.</param>
		/// <param name="headers">Http stack to use for the request.</param>
		/// <param name="stack">Http stack to use for the request.</param>
		/// <param name="descriptor">Descriptor for the request, if there is one.</param>
		/// <returns>A new RequestMessageArgs object for building the request message.</returns>
		// Token: 0x06000ABB RID: 2747 RVA: 0x0002A634 File Offset: 0x00028834
		internal BuildingRequestEventArgs CreateRequestArgsAndFireBuildingRequest(string method, Uri requestUri, HeaderCollection headers, HttpStack stack, Descriptor descriptor)
		{
			BuildingRequestEventArgs e = new BuildingRequestEventArgs(method, requestUri, headers, descriptor, stack);
			this.UrlConventions.AddRequiredHeaders(e.HeaderCollection);
			e.HeaderCollection.SetDefaultHeaders();
			return this.FireBuildingRequest(e);
		}

		/// <summary>
		/// Determines the type that
		/// </summary>
		/// <param name="typeName">Name of the type to resolve.</param>
		/// <param name="fullNamespace">Namespace of the type.</param>
		/// <param name="languageDependentNamespace">Namespace of the type, can be different in VB than the fullNamespace.</param>
		/// <returns>Type that the name resolved to or null if none found.</returns>
		/// <remarks>Function was added for Portable Lib support to handle the differences in accessing the assembly of the context.</remarks>
		// Token: 0x06000ABC RID: 2748 RVA: 0x0002A674 File Offset: 0x00028874
		protected Type DefaultResolveType(string typeName, string fullNamespace, string languageDependentNamespace)
		{
			if (typeName != null && typeName.StartsWith(fullNamespace, StringComparison.Ordinal))
			{
				int num = ((fullNamespace != null) ? fullNamespace.Length : 0);
				return base.GetType().GetAssembly().GetType(languageDependentNamespace + typeName.Substring(num), false);
			}
			return null;
		}

		/// <summary>validate <paramref name="entitySetName" /> and trim leading and trailing forward slashes
		/// </summary>
		/// <param name="entitySetName">resource name to validate</param>
		/// <exception cref="T:System.ArgumentNullException">if entitySetName was null</exception>
		/// <exception cref="T:System.ArgumentException">if entitySetName was empty or contained only forward slash</exception>
		// Token: 0x06000ABD RID: 2749 RVA: 0x0002A6BC File Offset: 0x000288BC
		private static void ValidateEntitySetName(ref string entitySetName)
		{
			Util.CheckArgumentNullAndEmpty(entitySetName, "entitySetName");
			entitySetName = entitySetName.Trim(UriUtil.ForwardSlash);
			Util.CheckArgumentNullAndEmpty(entitySetName, "entitySetName");
			Uri uri = UriUtil.CreateUri(entitySetName, UriKind.RelativeOrAbsolute);
			if (uri.IsAbsoluteUri || !string.IsNullOrEmpty(UriUtil.CreateUri(new Uri("http://ConstBaseUri/ConstService.svc/"), uri).GetComponents(UriComponents.Query | UriComponents.Fragment, UriFormat.SafeUnescaped)))
			{
				throw Error.Argument(Strings.Context_EntitySetName, "entitySetName");
			}
		}

		/// <summary>validate <paramref name="entity" /> is entity type</summary>
		/// <param name="entity">entity to validate</param>
		/// <param name="model">The client model.</param>
		/// <exception cref="T:System.ArgumentNullException">if entity was null</exception>
		/// <exception cref="T:System.ArgumentException">if entity does not have a key property</exception>
		// Token: 0x06000ABE RID: 2750 RVA: 0x0002A72F File Offset: 0x0002892F
		private static void ValidateEntityType(object entity, ClientEdmModel model)
		{
			Util.CheckArgumentNull<object>(entity, "entity");
			if (!ClientTypeUtil.TypeIsEntity(entity.GetType(), model))
			{
				throw Error.Argument(Strings.Content_EntityIsNotEntityType, "entity");
			}
		}

		/// <summary>
		/// Validates a given list of operation parameter and returns two seperated list of body operation parameter
		/// and uri operation parameter respectively.
		/// </summary>
		/// <param name="httpMethod">the http method used in the request. Only POST and GET http methods are supported with operation parameters.</param>
		/// <param name="parameters">The list of operation parameters to be validated.</param>
		/// <param name="bodyOperationParameters">The list of body operation parameters to be returned.</param>
		/// <param name="uriOperationParameters">The list of uri operation parameters to be returned.</param>
		// Token: 0x06000ABF RID: 2751 RVA: 0x0002A75C File Offset: 0x0002895C
		private static void ValidateOperationParameters(string httpMethod, OperationParameter[] parameters, out List<BodyOperationParameter> bodyOperationParameters, out List<UriOperationParameter> uriOperationParameters)
		{
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			List<UriOperationParameter> list = new List<UriOperationParameter>();
			List<BodyOperationParameter> list2 = new List<BodyOperationParameter>();
			foreach (OperationParameter operationParameter in parameters)
			{
				if (operationParameter == null)
				{
					throw new ArgumentException(Strings.Context_NullElementInOperationParameterArray);
				}
				if (string.IsNullOrEmpty(operationParameter.Name))
				{
					throw new ArgumentException(Strings.Context_MissingOperationParameterName);
				}
				string text = operationParameter.Name.Trim();
				BodyOperationParameter bodyOperationParameter = operationParameter as BodyOperationParameter;
				if (bodyOperationParameter != null)
				{
					if (string.CompareOrdinal("GET", httpMethod) == 0)
					{
						throw new ArgumentException(Strings.Context_BodyOperationParametersNotAllowedWithGet);
					}
					if (!hashSet2.Add(text))
					{
						throw new ArgumentException(Strings.Context_DuplicateBodyOperationParameterName);
					}
					list2.Add(bodyOperationParameter);
				}
				else
				{
					UriOperationParameter uriOperationParameter = operationParameter as UriOperationParameter;
					if (uriOperationParameter != null)
					{
						if (!hashSet.Add(text))
						{
							throw new ArgumentException(Strings.Context_DuplicateUriOperationParameterName);
						}
						list.Add(uriOperationParameter);
					}
				}
			}
			uriOperationParameters = (list.Any<UriOperationParameter>() ? list : null);
			bodyOperationParameters = (list2.Any<BodyOperationParameter>() ? list2 : null);
		}

		/// <summary>
		/// Verify that the format is set to Atom, and fail otherwise.
		/// </summary>
		// Token: 0x06000AC0 RID: 2752 RVA: 0x0002A86E File Offset: 0x00028A6E
		private void CheckUsingAtom()
		{
			if (!this.Format.UsingAtom)
			{
				throw new InvalidOperationException(Strings.DataServiceClientFormat_AtomEventsOnlySupportedWithAtomFormat);
			}
		}

		/// <summary>
		/// Fires the BuildingRequest event so the user can add custom query parameters.
		/// </summary>
		/// <param name="buildingRequestEventArgs">Information about the request so they user can selectively add query parameters.</param>
		/// <returns>A new RequestMessageArgs object that contains any changes the user made to the query string.</returns>
		// Token: 0x06000AC1 RID: 2753 RVA: 0x0002A888 File Offset: 0x00028A88
		private BuildingRequestEventArgs FireBuildingRequest(BuildingRequestEventArgs buildingRequestEventArgs)
		{
			if (this.HasBuildingRequestEventHandlers)
			{
				this.InnerBuildingRequest(this, buildingRequestEventArgs);
				return buildingRequestEventArgs.Clone();
			}
			return buildingRequestEventArgs;
		}

		/// <summary>
		/// Validate the SaveChanges Option
		/// </summary>
		/// <param name="options">options as specified by the user.</param>
		// Token: 0x06000AC2 RID: 2754 RVA: 0x0002A8A8 File Offset: 0x00028AA8
		private void ValidateSaveChangesOptions(SaveChangesOptions options)
		{
			if ((options | (SaveChangesOptions.Batch | SaveChangesOptions.ContinueOnError | SaveChangesOptions.ReplaceOnUpdate | SaveChangesOptions.PatchOnUpdate | SaveChangesOptions.BatchWithIndependentOperations)) != (SaveChangesOptions.Batch | SaveChangesOptions.ContinueOnError | SaveChangesOptions.ReplaceOnUpdate | SaveChangesOptions.PatchOnUpdate | SaveChangesOptions.BatchWithIndependentOperations))
			{
				throw Error.ArgumentOutOfRange("options");
			}
			if (Util.IsFlagSet(options, SaveChangesOptions.Batch | SaveChangesOptions.BatchWithIndependentOperations))
			{
				throw Error.ArgumentOutOfRange("options");
			}
			if (Util.IsFlagSet(options, SaveChangesOptions.Batch | SaveChangesOptions.ContinueOnError))
			{
				throw Error.ArgumentOutOfRange("options");
			}
			if (Util.IsFlagSet(options, SaveChangesOptions.ContinueOnError | SaveChangesOptions.BatchWithIndependentOperations))
			{
				throw Error.ArgumentOutOfRange("options");
			}
			if (Util.IsFlagSet(options, SaveChangesOptions.ReplaceOnUpdate | SaveChangesOptions.PatchOnUpdate))
			{
				throw Error.ArgumentOutOfRange("options");
			}
			if (Util.IsFlagSet(options, SaveChangesOptions.PatchOnUpdate))
			{
				this.EnsureMinimumProtocolVersionV3();
			}
		}

		/// <summary>
		/// Validate and process the input parameters to all the execute methods. Also seperates and returns
		/// the input operation parameters list into two seperate list - one of body operation parameters and the other 
		/// for uri operation parameters.
		/// </summary>
		/// <typeparam name="TElement">element type. See Execute method for more details.</typeparam>
		/// <param name="requestUri">request to execute</param>
		/// <param name="httpMethod">HttpMethod to use. Only GET and POST are supported.</param>
		/// <param name="singleResult">If set to true, indicates that a single result is expected as a response.</param>
		/// <param name="bodyOperationParameters">The list of body operation parameters to be returned.</param>
		/// <param name="uriOperationParameters">The list of uri operation parameters to be returned.</param>
		/// <param name="operationParameters">The operation parameters associated with the service operation.</param>
		// Token: 0x06000AC3 RID: 2755 RVA: 0x0002A92C File Offset: 0x00028B2C
		private void ValidateExecuteParameters<TElement>(ref Uri requestUri, string httpMethod, ref bool? singleResult, out List<BodyOperationParameter> bodyOperationParameters, out List<UriOperationParameter> uriOperationParameters, params OperationParameter[] operationParameters)
		{
			if (string.CompareOrdinal("GET", httpMethod) != 0 && string.CompareOrdinal("POST", httpMethod) != 0)
			{
				throw new ArgumentException(Strings.Context_ExecuteExpectsGetOrPost, "httpMethod");
			}
			if (ClientTypeUtil.TypeOrElementTypeIsEntity(typeof(TElement)))
			{
				singleResult = null;
			}
			if (operationParameters != null)
			{
				DataServiceContext.ValidateOperationParameters(httpMethod, operationParameters, out bodyOperationParameters, out uriOperationParameters);
			}
			else
			{
				uriOperationParameters = null;
				bodyOperationParameters = null;
			}
			requestUri = this.BaseUriResolver.GetOrCreateAbsoluteUri(requestUri);
		}

		/// <summary>
		/// create the load property request
		/// </summary>
		/// <param name="entity">entity</param>
		/// <param name="propertyName">name of collection or reference property to load</param>
		/// <param name="callback">The AsyncCallback delegate.</param>
		/// <param name="state">user state</param>
		/// <param name="requestUri">The request uri, or null if one is to be constructed</param>
		/// <param name="continuation">Continuation, if one is available.</param>
		/// <returns>a aync result that you can get a response from</returns>
		// Token: 0x06000AC4 RID: 2756 RVA: 0x0002A9A4 File Offset: 0x00028BA4
		private LoadPropertyResult CreateLoadPropertyRequest(object entity, string propertyName, AsyncCallback callback, object state, Uri requestUri, DataServiceQueryContinuation continuation)
		{
			Util.CheckArgumentNull<object>(entity, "entity");
			EntityDescriptor entityDescriptor = this.entityTracker.GetEntityDescriptor(entity);
			Util.CheckArgumentNullAndEmpty(propertyName, "propertyName");
			ClientTypeAnnotation clientTypeAnnotation = this.model.GetClientTypeAnnotation(this.model.GetOrCreateEdmType(entity.GetType()));
			if (EntityStates.Added == entityDescriptor.State)
			{
				throw Error.InvalidOperation(Strings.Context_NoLoadWithInsertEnd);
			}
			ClientPropertyAnnotation property = clientTypeAnnotation.GetProperty(propertyName, false);
			bool flag = requestUri != null || continuation != null;
			ProjectionPlan projectionPlan;
			if (continuation == null)
			{
				projectionPlan = null;
			}
			else
			{
				projectionPlan = continuation.Plan;
				requestUri = continuation.NextLinkUri;
			}
			bool flag2 = clientTypeAnnotation.MediaDataMember != null && propertyName == clientTypeAnnotation.MediaDataMember.PropertyName;
			Version version;
			if (requestUri == null)
			{
				if (flag2)
				{
					Uri uri = UriUtil.CreateUri("$value", UriKind.Relative);
					requestUri = UriUtil.CreateUri(entityDescriptor.GetResourceUri(this.BaseUriResolver, true), uri);
				}
				else
				{
					requestUri = entityDescriptor.GetNavigationLink(this.baseUriResolver, property);
				}
				version = Util.DataServiceVersion1;
			}
			else
			{
				version = Util.DataServiceVersion2;
			}
			HeaderCollection headerCollection = new HeaderCollection();
			headerCollection.SetRequestVersion(version, this.MaxProtocolVersionAsVersion);
			if (flag2)
			{
				this.Format.SetRequestAcceptHeaderForStream(headerCollection);
			}
			else
			{
				this.formatTracker.SetRequestAcceptHeader(headerCollection);
			}
			ODataRequestMessageWrapper odataRequestMessageWrapper = this.CreateODataRequestMessage(this.CreateRequestArgsAndFireBuildingRequest("GET", requestUri, headerCollection, this.HttpStack, null), null, null);
			DataServiceRequest instance = DataServiceRequest.GetInstance(property.PropertyType, requestUri);
			instance.PayloadKind = ODataPayloadKind.Property;
			return new LoadPropertyResult(entity, propertyName, this, odataRequestMessageWrapper, callback, state, instance, projectionPlan, flag);
		}

		/// <summary>
		/// verify the source and target are relatable
		/// </summary>
		/// <param name="source">source Resource</param>
		/// <param name="sourceProperty">source Property</param>
		/// <param name="target">target Resource</param>
		/// <param name="state">destination state of relationship to evaluate for</param>
		/// <returns>true if DeletedState and one of the ends is in the added state</returns>
		/// <exception cref="T:System.ArgumentNullException">if source or target are null</exception>
		/// <exception cref="T:System.ArgumentException">if source or target are not contained</exception>
		/// <exception cref="T:System.ArgumentNullException">if source property is null</exception>
		/// <exception cref="T:System.ArgumentException">if source property empty</exception>
		/// <exception cref="T:System.InvalidOperationException">Can only relate ends with keys.</exception>
		/// <exception cref="T:System.ArgumentException">If target doesn't match property type.</exception>
		/// <exception cref="T:System.InvalidOperationException">If adding relationship where one of the ends is in the deleted state.</exception>
		/// <exception cref="T:System.InvalidOperationException">If attaching relationship where one of the ends is in the added or deleted state.</exception>
		// Token: 0x06000AC5 RID: 2757 RVA: 0x0002AB30 File Offset: 0x00028D30
		private bool EnsureRelatable(object source, string sourceProperty, object target, EntityStates state)
		{
			Util.CheckArgumentNull<object>(source, "source");
			EntityDescriptor entityDescriptor = this.entityTracker.GetEntityDescriptor(source);
			EntityDescriptor entityDescriptor2 = null;
			if (target != null || (EntityStates.Modified != state && EntityStates.Unchanged != state))
			{
				Util.CheckArgumentNull<object>(target, "target");
				entityDescriptor2 = this.entityTracker.GetEntityDescriptor(target);
			}
			Util.CheckArgumentNullAndEmpty(sourceProperty, "sourceProperty");
			ClientTypeAnnotation clientTypeAnnotation = this.model.GetClientTypeAnnotation(this.model.GetOrCreateEdmType(source.GetType()));
			ClientPropertyAnnotation property = clientTypeAnnotation.GetProperty(sourceProperty, false);
			if (property.IsKnownType)
			{
				throw Error.InvalidOperation(Strings.Context_RelationNotRefOrCollection);
			}
			if (EntityStates.Unchanged == state && target == null && property.IsEntityCollection)
			{
				Util.CheckArgumentNull<object>(target, "target");
				entityDescriptor2 = this.entityTracker.GetEntityDescriptor(target);
			}
			if ((EntityStates.Added == state || EntityStates.Deleted == state) && !property.IsEntityCollection)
			{
				throw Error.InvalidOperation(Strings.Context_AddLinkCollectionOnly);
			}
			if (EntityStates.Modified == state && property.IsEntityCollection)
			{
				throw Error.InvalidOperation(Strings.Context_SetLinkReferenceOnly);
			}
			clientTypeAnnotation = this.model.GetClientTypeAnnotation(this.model.GetOrCreateEdmType(property.EntityCollectionItemType ?? property.PropertyType));
			if (target != null && !clientTypeAnnotation.ElementType.IsInstanceOfType(target))
			{
				throw Error.Argument(Strings.Context_RelationNotRefOrCollection, "target");
			}
			if ((EntityStates.Added == state || EntityStates.Unchanged == state) && (entityDescriptor.State == EntityStates.Deleted || (entityDescriptor2 != null && entityDescriptor2.State == EntityStates.Deleted)))
			{
				throw Error.InvalidOperation(Strings.Context_NoRelationWithDeleteEnd);
			}
			if ((EntityStates.Deleted != state && EntityStates.Unchanged != state) || (entityDescriptor.State != EntityStates.Added && (entityDescriptor2 == null || entityDescriptor2.State != EntityStates.Added)))
			{
				return false;
			}
			if (EntityStates.Deleted == state)
			{
				return true;
			}
			throw Error.InvalidOperation(Strings.Context_NoRelationWithInsertEnd);
		}

		/// <summary>
		/// This method creates an async result object around a request to get the read stream for a Media Resource
		/// associated with the Media Link Entry represented by the entity object.
		/// </summary>
		/// <param name="entity">The entity which is the Media Link Entry for the requested Media Resource. Thist must specify
		/// a tracked entity in a non-added state.</param>
		/// <param name="args">Instance of <see cref="T:System.Data.Services.Client.DataServiceRequestArgs" /> class with additional metadata for the request.
		/// Must not be null.</param>
		/// <param name="callback">User defined callback to be called when results are available. Can be null.</param>
		/// <param name="state">User state in IAsyncResult. Can be null.</param>
		/// <param name="name">name of the stream.</param>
		/// <returns>The async result object for the request, the request hasn't been started yet.</returns>
		/// <exception cref="T:System.ArgumentNullException">Either entity or args parameters are null.</exception>
		/// <exception cref="T:System.ArgumentException">The specified entity is either not tracked, 
		/// is in the added state or it's not an MLE.</exception>
		// Token: 0x06000AC6 RID: 2758 RVA: 0x0002ACC8 File Offset: 0x00028EC8
		private GetReadStreamResult CreateGetReadStreamResult(object entity, DataServiceRequestArgs args, AsyncCallback callback, object state, string name)
		{
			Util.CheckArgumentNull<object>(entity, "entity");
			Util.CheckArgumentNull<DataServiceRequestArgs>(args, "args");
			EntityDescriptor entityDescriptor = this.entityTracker.GetEntityDescriptor(entity);
			Version version;
			Uri uri;
			StreamDescriptor defaultStreamDescriptor;
			if (name == null)
			{
				version = null;
				uri = entityDescriptor.ReadStreamUri;
				if (uri == null)
				{
					throw new ArgumentException(Strings.Context_EntityNotMediaLinkEntry, "entity");
				}
				defaultStreamDescriptor = entityDescriptor.DefaultStreamDescriptor;
			}
			else
			{
				version = Util.DataServiceVersion3;
				if (!entityDescriptor.TryGetNamedStreamInfo(name, out defaultStreamDescriptor))
				{
					throw new ArgumentException(Strings.Context_EntityDoesNotContainNamedStream(name), "name");
				}
				uri = defaultStreamDescriptor.SelfLink ?? defaultStreamDescriptor.EditLink;
				if (uri == null)
				{
					throw new ArgumentException(Strings.Context_MissingSelfAndEditLinkForNamedStream(name), "name");
				}
			}
			HeaderCollection headerCollection = args.HeaderCollection.Copy();
			headerCollection.SetRequestVersion(version, this.MaxProtocolVersionAsVersion);
			IEnumerable<string> enumerable = headerCollection.HeaderNames.ToList<string>();
			this.Format.SetRequestAcceptHeaderForStream(headerCollection);
			BuildingRequestEventArgs e = this.CreateRequestArgsAndFireBuildingRequest("GET", uri, headerCollection, HttpStack.Auto, defaultStreamDescriptor);
			ODataRequestMessageWrapper odataRequestMessageWrapper = this.CreateODataRequestMessage(e, enumerable, defaultStreamDescriptor);
			return new GetReadStreamResult(this, "GetReadStream", odataRequestMessageWrapper, callback, state, defaultStreamDescriptor);
		}

		/// <summary>
		/// Ensures that the required data service protocol version is lesser than the maxprotocolversion  on this instance.
		/// </summary>
		/// <exception cref="T:System.InvalidOperationException">throws an invalidoperationexception if the max protocolversion is lesser than the required protocol version</exception>
		// Token: 0x06000AC7 RID: 2759 RVA: 0x0002ADDF File Offset: 0x00028FDF
		private void EnsureMinimumProtocolVersionV3()
		{
			if (this.MaxProtocolVersionAsVersion < Util.DataServiceVersion3)
			{
				throw Error.InvalidOperation(Strings.Context_RequestVersionIsBiggerThanProtocolVersion(Util.DataServiceVersion3, this.MaxProtocolVersionAsVersion));
			}
		}

		/// <summary>
		/// Ensures that the maxprotocolversion  on this instance is lesser than <paramref name="maxAllowedVersion" />
		/// </summary>
		/// <param name="propertyName">The property being modified.</param>
		/// <param name="maxAllowedVersion">The max allowed dataserviceversion for modifying this property.</param>
		/// <exception cref="T:System.InvalidOperationException">throws a NotSupportedException if the max protocolversion is greater than <paramref name="maxAllowedVersion" /></exception>
		// Token: 0x06000AC8 RID: 2760 RVA: 0x0002AE09 File Offset: 0x00029009
		private void EnsureMaximumProtocolVersionForProperty(string propertyName, Version maxAllowedVersion)
		{
			if (this.MaxProtocolVersionAsVersion > maxAllowedVersion)
			{
				throw Error.NotSupported(Strings.Context_PropertyNotSupportedForMaxDataServiceVersionGreaterThanX(propertyName, maxAllowedVersion));
			}
		}

		/// <summary>
		/// Helper method for calling the overridable GetEntityMetadataBuilder API and performing common logic/verification.
		/// </summary>
		/// <param name="descriptor">The entity descriptor tracking the entity.</param>
		/// <returns>A metadata builder for the entity tracked by the given descriptor.</returns>
		// Token: 0x06000AC9 RID: 2761 RVA: 0x0002AE28 File Offset: 0x00029028
		private ODataEntityMetadataBuilder GetEntityMetadataBuilderInternal(EntityDescriptor descriptor)
		{
			ODataEntityMetadataBuilder entityMetadataBuilder = this.GetEntityMetadataBuilder(descriptor.EntitySetName, descriptor.EdmValue);
			if (entityMetadataBuilder == null)
			{
				throw new InvalidOperationException(Strings.Context_EntityMetadataBuilderIsRequired);
			}
			return entityMetadataBuilder;
		}

		/// <summary>
		/// This method wraps the HttpWebRequest.GetSyncronousResponse method call. It fires the ReceivingResponse event.
		/// It also gives us a place to invoke internal test hook callbacks that can validate the response headers, and also so that we can do
		/// debug validation to make sure that the headers have not changed since they were originally configured on the request.
		/// </summary>
		/// <param name="request">HttpWebRequest instance</param>
		/// <param name="asyncResult">IAsyncResult for EndGetResponse if this is an async call.</param>
		/// <param name="handleWebException">If set to true, this method will only re-throw the WebException that was caught if
		/// the response in the exception is null. If set to false, this method will always re-throw in case of a WebException.</param>
		/// <returns>Returns the HttpWebResponse from the wrapped GetSyncronousResponse method.</returns>
		// Token: 0x06000ACA RID: 2762 RVA: 0x0002AE58 File Offset: 0x00029058
		private IODataResponseMessage GetResponseHelper(ODataRequestMessageWrapper request, IAsyncResult asyncResult, bool handleWebException)
		{
			IODataResponseMessage iodataResponseMessage = null;
			try
			{
				if (asyncResult == null)
				{
					iodataResponseMessage = request.GetResponse();
				}
				else
				{
					iodataResponseMessage = request.EndGetResponse(asyncResult);
				}
				this.FireReceivingResponseEvent(new ReceivingResponseEventArgs(iodataResponseMessage, request.Descriptor));
			}
			catch (DataServiceTransportException ex)
			{
				iodataResponseMessage = ex.Response;
				this.FireReceivingResponseEvent(new ReceivingResponseEventArgs(iodataResponseMessage, request.Descriptor));
				if (!handleWebException || iodataResponseMessage == null)
				{
					throw;
				}
			}
			return iodataResponseMessage;
		}

		/// <summary>
		/// Mark an existing object for update in the context.
		/// </summary>
		/// <param name="entity">entity to be mark for update</param>
		/// <param name="failIfNotUnchanged">If true, then an exception should be thrown if the entity is in neither the unchanged nor modified states.</param>
		/// <exception cref="T:System.ArgumentNullException">if entity is null</exception>
		/// <exception cref="T:System.ArgumentException">if entity is detached</exception>
		/// <exception cref="T:System.InvalidOperationException">if entity is not unchanged or modified and <paramref name="failIfNotUnchanged" /> is true.</exception>
		// Token: 0x06000ACB RID: 2763 RVA: 0x0002AEC4 File Offset: 0x000290C4
		private void UpdateObjectInternal(object entity, bool failIfNotUnchanged)
		{
			Util.CheckArgumentNull<object>(entity, "entity");
			EntityDescriptor entityDescriptor = this.entityTracker.TryGetEntityDescriptor(entity);
			if (entityDescriptor == null)
			{
				throw Error.Argument(Strings.Context_EntityNotContained, "entity");
			}
			if (entityDescriptor.State == EntityStates.Modified)
			{
				return;
			}
			if (entityDescriptor.State == EntityStates.Unchanged)
			{
				entityDescriptor.State = EntityStates.Modified;
				this.entityTracker.IncrementChange(entityDescriptor);
				return;
			}
			if (failIfNotUnchanged)
			{
				throw Error.InvalidOperation(Strings.Context_CannotChangeStateToModifiedIfNotUnchanged);
			}
		}

		/// <summary>
		/// Mark an existing object being tracked by the context for deletion.
		/// </summary>
		/// <param name="entity">entity to be mark deleted</param>
		/// <param name="failIfInAddedState">If true, then an exception will be thrown if the entity is in the added state.</param>
		/// <exception cref="T:System.ArgumentNullException">if entity is null</exception>
		/// <exception cref="T:System.InvalidOperationException">if entity is not being tracked by the context, or if the entity is in the added state and <paramref name="failIfInAddedState" /> is true.</exception>
		/// <remarks>
		/// Existings objects in the Added state become detached if <paramref name="failIfInAddedState" /> is false.
		/// </remarks>
		// Token: 0x06000ACC RID: 2764 RVA: 0x0002AF34 File Offset: 0x00029134
		private void DeleteObjectInternal(object entity, bool failIfInAddedState)
		{
			Util.CheckArgumentNull<object>(entity, "entity");
			EntityDescriptor entityDescriptor = this.entityTracker.GetEntityDescriptor(entity);
			EntityStates state = entityDescriptor.State;
			if (EntityStates.Added != state)
			{
				if (EntityStates.Deleted != state)
				{
					entityDescriptor.State = EntityStates.Deleted;
					this.entityTracker.IncrementChange(entityDescriptor);
				}
				return;
			}
			if (failIfInAddedState)
			{
				throw Error.InvalidOperation(Strings.Context_CannotChangeStateIfAdded(EntityStates.Deleted));
			}
			this.entityTracker.DetachResource(entityDescriptor);
		}

		/// <summary>
		/// Sets the entity's state to unchanged.
		/// </summary>
		/// <param name="entity">The entity to set back to unchanged.</param>
		// Token: 0x06000ACD RID: 2765 RVA: 0x0002AFA0 File Offset: 0x000291A0
		private void SetStateToUnchanged(object entity)
		{
			Util.CheckArgumentNull<object>(entity, "entity");
			EntityDescriptor entityDescriptor = this.entityTracker.GetEntityDescriptor(entity);
			if (entityDescriptor.State == EntityStates.Added)
			{
				throw Error.InvalidOperation(Strings.Context_CannotChangeStateIfAdded(EntityStates.Unchanged));
			}
			entityDescriptor.State = EntityStates.Unchanged;
		}

		/// <summary>
		/// string constant for the 'serviceRoot' parameter to UriResolver
		/// </summary>
		// Token: 0x040005C1 RID: 1473
		private const string ServiceRootParameterName = "serviceRoot";

		/// <summary>Same version as <see cref="F:System.Data.Services.Client.DataServiceContext.maxProtocolVersion" /> but stored as instance of <see cref="T:System.Version" /> for easy comparisons.</summary>
		// Token: 0x040005C2 RID: 1474
		internal Version MaxProtocolVersionAsVersion;

		/// <summary>The client model for the current context instance.</summary>
		// Token: 0x040005C3 RID: 1475
		private readonly ClientEdmModel model;

		/// <summary>The tracker for user-specified format information.</summary>
		// Token: 0x040005C4 RID: 1476
		private DataServiceClientFormat formatTracker;

		/// <summary>The maximum protocol version the client should support (send and receive).</summary>
		// Token: 0x040005C5 RID: 1477
		private DataServiceProtocolVersion maxProtocolVersion;

		/// <summary>
		/// Class which tracks all the entities and links for the given context
		/// </summary>
		// Token: 0x040005C6 RID: 1478
		private EntityTracker entityTracker;

		/// <summary>
		/// The response preference for add and update operations
		/// </summary>
		// Token: 0x040005C7 RID: 1479
		private DataServiceResponsePreference addAndUpdateResponsePreference;

		/// <summary>The resolver for baseUris</summary>
		// Token: 0x040005C8 RID: 1480
		private UriResolver baseUriResolver;

		/// <summary>Authentication interface for retrieving credentials for Web client authentication.</summary>
		// Token: 0x040005C9 RID: 1481
		private ICredentials credentials;

		/// <summary>Override the namespace used for the data parts of the ATOM entries</summary>
		// Token: 0x040005CA RID: 1482
		private string dataNamespace;

		/// <summary>resolve type from a typename</summary>
		// Token: 0x040005CB RID: 1483
		private Func<Type, string> resolveName;

		/// <summary>resolve typename from a type</summary>
		// Token: 0x040005CC RID: 1484
		private Func<string, Type> resolveType;

		/// <summary>time-out value in seconds, 0 for default</summary>
		// Token: 0x040005CD RID: 1485
		private int timeout;

		/// <summary>whether to use post-tunneling for PUT/DELETE</summary>
		// Token: 0x040005CE RID: 1486
		private bool postTunneling;

		/// <summary>Options when deserializing properties to the target type.</summary>
		// Token: 0x040005CF RID: 1487
		private bool ignoreMissingProperties;

		/// <summary>Options on top of ignoreMissingProperties.</summary>
		// Token: 0x040005D0 RID: 1488
		private UndeclaredPropertyBehavior undeclaredPropertyBehavior;

		/// <summary>Used to specify a value synchronization strategy.</summary>
		// Token: 0x040005D1 RID: 1489
		private MergeOption mergeOption;

		/// <summary>Default options to be used while doing savechanges.</summary>
		// Token: 0x040005D2 RID: 1490
		private SaveChangesOptions saveChangesDefaultOptions;

		/// <summary>Override the namespace used for the scheme in the category for ATOM entries.</summary>
		// Token: 0x040005D3 RID: 1491
		private Uri typeScheme;

		/// <summary>Client will ignore 404 resource not found exception and return an empty set when this is set to true</summary>
		// Token: 0x040005D4 RID: 1492
		private bool ignoreResourceNotFoundException;

		/// <summary>The URL conventions to use.</summary>
		// Token: 0x040005D5 RID: 1493
		private DataServiceUrlConventions urlConventions;

		/// <summary>The HTTP stack to use for requests.</summary>
		// Token: 0x040005D6 RID: 1494
		private HttpStack httpStack;

		/// <summary>
		/// Test hook which gets called after the HttpWebRequest has been created and all headers have been set.
		/// </summary>
		// Token: 0x040005D7 RID: 1495
		private Action<object> sendRequest;

		/// <summary>
		/// Test hook which gets called after we call HttpWebRequest.GetRequestStream, so that the test code can wrap the stream and see what gets written to it.
		/// </summary>
		// Token: 0x040005D8 RID: 1496
		private Func<Stream, Stream> getRequestWrappingStream;

		/// <summary>
		/// Test hook which gets called after the HttpWebResponse is received.
		/// </summary>
		// Token: 0x040005D9 RID: 1497
		private Action<object> sendResponse;

		/// <summary>
		/// Test hook which gets called after we call HttpWebRequest.GetResponseStream, so that the test code can wrap the stream and see what gets read from it.
		/// </summary>
		// Token: 0x040005DA RID: 1498
		private Func<Stream, Stream> getResponseWrappingStream;

		/// <summary>
		/// A flag indicating if the data service context is applying changes 
		/// </summary>
		// Token: 0x040005DB RID: 1499
		private bool applyingChanges;

		/// <summary>
		/// Cache for client edm models by version.
		/// </summary>
		// Token: 0x0200012E RID: 302
		private static class ClientEdmModelCache
		{
			/// <summary>
			/// Static constructor used to initialize modelCache.
			/// </summary>
			// Token: 0x06000AD0 RID: 2768 RVA: 0x0002AFE8 File Offset: 0x000291E8
			static ClientEdmModelCache()
			{
				IEnumerable<DataServiceProtocolVersion> enumerable = Enum.GetValues(typeof(DataServiceProtocolVersion)).Cast<DataServiceProtocolVersion>();
				foreach (DataServiceProtocolVersion dataServiceProtocolVersion in enumerable)
				{
					ClientEdmModel clientEdmModel = new ClientEdmModel(dataServiceProtocolVersion);
					clientEdmModel.SetEdmVersion(dataServiceProtocolVersion.ToVersion());
					DataServiceContext.ClientEdmModelCache.modelCache.Add(dataServiceProtocolVersion, clientEdmModel);
				}
			}

			/// <summary>
			/// Get the cached model for the specified max protocol version.
			/// </summary>
			/// <param name="maxProtocolVersion">The <see cref="T:System.Data.Services.Common.DataServiceProtocolVersion" /> to get the cached model for.</param>
			/// <returns>The cached model for the <paramref name="maxProtocolVersion" />.</returns>
			// Token: 0x06000AD1 RID: 2769 RVA: 0x0002B06C File Offset: 0x0002926C
			internal static ClientEdmModel GetModel(DataServiceProtocolVersion maxProtocolVersion)
			{
				Util.CheckEnumerationValue(maxProtocolVersion, "maxProtocolVersion");
				return DataServiceContext.ClientEdmModelCache.modelCache[maxProtocolVersion];
			}

			/// <summary>A cache that maps a data service protocol version to its corresponding <see cref="T:System.Data.Services.Client.ClientEdmModel" />.</summary>
			/// <remarks>Note that it is initialized in a static ctor and must not be changed later to avoid threading issues.</remarks>
			// Token: 0x040005E8 RID: 1512
			private static readonly Dictionary<DataServiceProtocolVersion, ClientEdmModel> modelCache = new Dictionary<DataServiceProtocolVersion, ClientEdmModel>(EqualityComparer<DataServiceProtocolVersion>.Default);
		}
	}
}
