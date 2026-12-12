using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Data.Services.Client.Metadata;
using System.Data.Services.Common;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Xml.Linq;
using Microsoft.Data.OData;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Class which wraps the dataservicecontext and exposes information required for 
	/// generating request to send to the server
	/// </summary>
	// Token: 0x02000086 RID: 134
	internal class RequestInfo
	{
		/// <summary>
		/// Creates a new instance of RequestInfo class which is used to build the request to send to the server
		/// </summary>
		/// <param name="context">wrapping context instance.</param>
		/// <param name="isContinuation">Whether this is a continuation request.</param>
		// Token: 0x060004A1 RID: 1185 RVA: 0x000138F6 File Offset: 0x00011AF6
		internal RequestInfo(DataServiceContext context, bool isContinuation)
			: this(context)
		{
			this.IsContinuation = isContinuation;
		}

		/// <summary>
		/// Creates a new instance of RequestInfo class which is used to build the request to send to the server
		/// </summary>
		/// <param name="context">wrapping context instance.</param>
		// Token: 0x060004A2 RID: 1186 RVA: 0x00013908 File Offset: 0x00011B08
		internal RequestInfo(DataServiceContext context)
		{
			this.Context = context;
			this.WriteHelper = new ODataMessageWritingHelper(this);
			this.typeResolver = new TypeResolver(context.Model, new Func<string, Type>(context.ResolveTypeFromName), new Func<Type, string>(context.ResolveNameFromType), context.Format.ServiceModel);
		}

		/// <summary>The writing helper to use.</summary>
		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x00013962 File Offset: 0x00011B62
		// (set) Token: 0x060004A4 RID: 1188 RVA: 0x0001396A File Offset: 0x00011B6A
		internal ODataMessageWritingHelper WriteHelper { get; private set; }

		/// <summary>context instance.</summary>
		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x00013973 File Offset: 0x00011B73
		// (set) Token: 0x060004A6 RID: 1190 RVA: 0x0001397B File Offset: 0x00011B7B
		internal DataServiceContext Context { get; private set; }

		/// <summary>
		/// Whether this is a continuation request.
		/// </summary>
		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x00013984 File Offset: 0x00011B84
		// (set) Token: 0x060004A8 RID: 1192 RVA: 0x0001398C File Offset: 0x00011B8C
		internal bool IsContinuation { get; private set; }

		/// <summary>Gets the URI used to indicate what type scheme is used by the service.</summary>
		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x00013995 File Offset: 0x00011B95
		internal Uri TypeScheme
		{
			get
			{
				return this.Context.TypeScheme;
			}
		}

		/// <summary>Override the namespace used for the data parts of the ATOM entries</summary>
		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060004AA RID: 1194 RVA: 0x000139A2 File Offset: 0x00011BA2
		internal string DataNamespace
		{
			get
			{
				return this.Context.DataNamespace;
			}
		}

		/// <summary> Gets the configurations. </summary>
		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x000139AF File Offset: 0x00011BAF
		internal DataServiceClientConfigurations Configurations
		{
			get
			{
				return this.Context.Configurations;
			}
		}

		/// <summary>Returns the instance of entity tracker class which tracks all the entities and links for the context.</summary>
		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x000139BC File Offset: 0x00011BBC
		internal EntityTracker EntityTracker
		{
			get
			{
				return this.Context.EntityTracker;
			}
		}

		/// <summary>Indicates if there are subscribers for the WritingEntity event</summary>
		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x000139C9 File Offset: 0x00011BC9
		internal bool HasWritingEventHandlers
		{
			get
			{
				return this.Context.HasWritingEntityHandlers;
			}
		}

		/// <summary>Whether to ignore extra properties in the response payload.</summary>
		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x000139D6 File Offset: 0x00011BD6
		internal bool IgnoreResourceNotFoundException
		{
			get
			{
				return this.Context.IgnoreResourceNotFoundException;
			}
		}

		/// <summary>True if the context's ResolveName property has been set, otherwise false.</summary>
		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x000139E3 File Offset: 0x00011BE3
		internal bool HasResolveName
		{
			get
			{
				return this.Context.ResolveName != null;
			}
		}

		/// <summary>True if the context's ResolveName property can be determined to be a user-supplied value, instead of the one provided by codegen.</summary>
		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060004B0 RID: 1200 RVA: 0x000139F8 File Offset: 0x00011BF8
		internal bool IsUserSuppliedResolver
		{
			get
			{
				MethodInfo method = this.Context.ResolveName.Method;
				GeneratedCodeAttribute generatedCodeAttribute = method.GetCustomAttributes(false).OfType<GeneratedCodeAttribute>().FirstOrDefault<GeneratedCodeAttribute>();
				return generatedCodeAttribute == null || generatedCodeAttribute.Tool != "System.Data.Services.Design";
			}
		}

		/// <summary>Gets the BaseUriResolver</summary>
		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x00013A3D File Offset: 0x00011C3D
		internal UriResolver BaseUriResolver
		{
			get
			{
				return this.Context.BaseUriResolver;
			}
		}

		/// <summary>Gets the response preference for Add and Update operations.</summary>
		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x00013A4A File Offset: 0x00011C4A
		internal DataServiceResponsePreference AddAndUpdateResponsePreference
		{
			get
			{
				return this.Context.AddAndUpdateResponsePreference;
			}
		}

		/// <summary>The maximum protocol version the client should understand.</summary>
		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x00013A57 File Offset: 0x00011C57
		internal Version MaxProtocolVersionAsVersion
		{
			get
			{
				return this.Context.MaxProtocolVersionAsVersion;
			}
		}

		/// <summary>
		/// Returns true if there are subscribers to SendingRequest event.
		/// </summary>
		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x00013A64 File Offset: 0x00011C64
		internal bool HasSendingRequestEventHandlers
		{
			get
			{
				return this.Context.HasSendingRequestEventHandlers;
			}
		}

		/// <summary>
		/// Returns true if there are subscribers to SendingRequest event.
		/// </summary>
		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x00013A71 File Offset: 0x00011C71
		internal bool HasSendingRequest2EventHandlers
		{
			get
			{
				return this.Context.HasSendingRequest2EventHandlers;
			}
		}

		/// <summary>
		/// True if the user could have modified a part of the request. This lets us turn off assertions that normally
		/// prevent us from making certain mistakes we don't mind the user intentionally ignoring.
		/// </summary>
		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x00013A7E File Offset: 0x00011C7E
		internal bool UserModifiedRequestInBuildingRequest
		{
			get
			{
				return this.Context.HasBuildingRequestEventHandlers;
			}
		}

		/// <summary>
		/// Gets the authentication information used by each query created using the context object.
		/// </summary>
		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x00013A8B File Offset: 0x00011C8B
		internal ICredentials Credentials
		{
			get
			{
				return this.Context.Credentials;
			}
		}

		/// <summary>
		/// Get the timeout span in seconds to use for the underlying HTTP request to the data service.
		/// </summary>
		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060004B8 RID: 1208 RVA: 0x00013A98 File Offset: 0x00011C98
		internal int Timeout
		{
			get
			{
				return this.Context.Timeout;
			}
		}

		/// <summary>
		/// Whether to use post-tunneling for PUT/DELETE.
		/// </summary>
		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x00013AA5 File Offset: 0x00011CA5
		internal bool UsePostTunneling
		{
			get
			{
				return this.Context.UsePostTunneling;
			}
		}

		/// <summary>
		/// Gets the client model.
		/// </summary>
		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060004BA RID: 1210 RVA: 0x00013AB2 File Offset: 0x00011CB2
		internal ClientEdmModel Model
		{
			get
			{
				return this.Context.Model;
			}
		}

		/// <summary>
		/// Gets the tracker for the user-specified format to use for requests.
		/// </summary>
		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060004BB RID: 1211 RVA: 0x00013ABF File Offset: 0x00011CBF
		internal DataServiceClientFormat Format
		{
			get
			{
				return this.Context.Format;
			}
		}

		/// <summary>
		/// Gets the type resolver.
		/// </summary>
		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060004BC RID: 1212 RVA: 0x00013ACC File Offset: 0x00011CCC
		internal TypeResolver TypeResolver
		{
			get
			{
				return this.typeResolver;
			}
		}

		/// <summary>
		/// Gets the URL conventions the user set on the context.
		/// </summary>
		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060004BD RID: 1213 RVA: 0x00013AD4 File Offset: 0x00011CD4
		internal DataServiceUrlConventions UrlConventions
		{
			get
			{
				return this.Context.UrlConventions;
			}
		}

		/// <summary>
		/// The HTTP stack to use in Silverlight.
		/// </summary>
		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060004BE RID: 1214 RVA: 0x00013AE1 File Offset: 0x00011CE1
		internal HttpStack HttpStack
		{
			get
			{
				return this.Context.HttpStack;
			}
		}

		/// <summary>
		/// Gets a System.Boolean value that controls whether default credentials are sent with requests.
		/// </summary>
		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060004BF RID: 1215 RVA: 0x00013AEE File Offset: 0x00011CEE
		internal bool UseDefaultCredentials
		{
			get
			{
				return this.Context.UseDefaultCredentials;
			}
		}

		/// <summary>
		/// This method wraps the HttpWebRequest.GetSyncronousResponse method call. The reasons for doing this are to give us a place
		/// to invoke internal test hook callbacks that can validate the response headers, and also so that we can do
		/// debug validation to make sure that the headers have not changed since they were originally configured on the request.
		/// </summary>
		/// <param name="request">ODataRequestMessageWrapper instance</param>
		/// <param name="handleWebException">If set to true, this method will only re-throw the WebException that was caught if
		/// the response in the exception is null. If set to false, this method will always re-throw in case of a WebException.</param>
		/// <returns>
		/// Returns the HttpWebResponse from the wrapped GetSyncronousResponse method.
		/// </returns>
		// Token: 0x060004C0 RID: 1216 RVA: 0x00013AFB File Offset: 0x00011CFB
		internal IODataResponseMessage GetSyncronousResponse(ODataRequestMessageWrapper request, bool handleWebException)
		{
			return this.Context.GetSyncronousResponse(request, handleWebException);
		}

		/// <summary>
		/// This method wraps the HttpWebRequest.EndGetResponse method call. The reason for doing this is to give us a place
		/// to invoke internal test hook callbacks that can validate the response headers.
		/// </summary>
		/// <param name="request">HttpWebRequest instance</param>
		/// <param name="asyncResult">Async result obtained from previous call to BeginGetResponse.</param>
		/// <returns>Returns the HttpWebResponse from the wrapped EndGetResponse method.</returns>
		// Token: 0x060004C1 RID: 1217 RVA: 0x00013B0A File Offset: 0x00011D0A
		internal IODataResponseMessage EndGetResponse(ODataRequestMessageWrapper request, IAsyncResult asyncResult)
		{
			return this.Context.EndGetResponse(request, asyncResult);
		}

		/// <summary>
		/// Get the server type name - either from the entity descriptor or using the type resolver.
		/// </summary>
		/// <param name="descriptor">The entity descriptor.</param>
		/// <returns>The server type name for the entity.</returns>
		// Token: 0x060004C2 RID: 1218 RVA: 0x00013B1C File Offset: 0x00011D1C
		internal string GetServerTypeName(EntityDescriptor descriptor)
		{
			string text;
			if (this.HasResolveName)
			{
				Type type = descriptor.Entity.GetType();
				if (this.IsUserSuppliedResolver)
				{
					text = this.ResolveNameFromType(type) ?? descriptor.GetLatestServerTypeName();
				}
				else
				{
					text = descriptor.GetLatestServerTypeName() ?? this.ResolveNameFromType(type);
				}
			}
			else
			{
				text = descriptor.GetLatestServerTypeName();
			}
			return text;
		}

		/// <summary>
		/// Get the server type name - either from the entity descriptor or using the type resolver.
		/// </summary>
		/// <param name="clientTypeAnnotation">Client type annotation.</param>
		/// <returns>The server type name for the entity.</returns>
		// Token: 0x060004C3 RID: 1219 RVA: 0x00013B78 File Offset: 0x00011D78
		internal string GetServerTypeName(ClientTypeAnnotation clientTypeAnnotation)
		{
			return this.ResolveNameFromType(clientTypeAnnotation.ElementType);
		}

		/// <summary>
		/// Infers the server type name for the entity tracked in the given descriptor based on the server model.
		/// </summary>
		/// <param name="descriptor">The descriptor containing the entity to get the type name for.</param>
		/// <returns>The type name or null if it could not be inferred.</returns>
		// Token: 0x060004C4 RID: 1220 RVA: 0x00013B94 File Offset: 0x00011D94
		internal string InferServerTypeNameFromServerModel(EntityDescriptor descriptor)
		{
			if (descriptor.EntitySetName != null)
			{
				string text;
				if (this.TypeResolver.TryResolveEntitySetBaseTypeName(descriptor.EntitySetName, out text))
				{
					return text;
				}
			}
			else if (descriptor.IsDeepInsert)
			{
				string text2 = this.GetServerTypeName(descriptor.ParentForInsert);
				if (text2 == null)
				{
					text2 = this.InferServerTypeNameFromServerModel(descriptor.ParentForInsert);
				}
				string text3;
				if (this.TypeResolver.TryResolveNavigationTargetTypeName(text2, descriptor.ParentPropertyForInsert, out text3))
				{
					return text3;
				}
			}
			return null;
		}

		/// <summary>
		/// Fires the WritingEvent event
		/// </summary>
		/// <param name="element">Entity being serialized</param>
		/// <param name="data">XML data of the ATOM entry</param>
		/// <param name="baseUri">The xml base of the feed or entry containing the current ATOM entry</param>
		// Token: 0x060004C5 RID: 1221 RVA: 0x00013BFE File Offset: 0x00011DFE
		internal void FireWritingEntityEvent(object element, XElement data, Uri baseUri)
		{
			this.Context.FireWritingAtomEntityEvent(element, data, baseUri);
		}

		/// <summary>
		/// The reverse of ResolveType, use for complex types and LINQ query expression building
		/// </summary>
		/// <param name="type">client type</param>
		/// <returns>type for the server</returns>
		// Token: 0x060004C6 RID: 1222 RVA: 0x00013C0E File Offset: 0x00011E0E
		internal string ResolveNameFromType(Type type)
		{
			return this.Context.ResolveNameFromType(type);
		}

		/// <summary>
		/// Returns the instance of ResponseInfo class, which provides all the information for response handling.
		/// </summary>
		/// <param name="mergeOption">merge option to use for handling the response conflicts.
		/// If this parameter is null the default MergeOption value from the context is used.</param>
		/// <returns>instance of response info class.</returns>
		// Token: 0x060004C7 RID: 1223 RVA: 0x00013C1C File Offset: 0x00011E1C
		internal ResponseInfo GetDeserializationInfo(MergeOption? mergeOption)
		{
			return new ResponseInfo(this, (mergeOption != null) ? mergeOption.Value : this.Context.MergeOption);
		}

		/// <summary>
		/// Returns the instance of LoadPropertyResponseInfo class, which provides information for LoadProperty response handling.
		/// </summary>
		/// <param name="mergeOption">Merge option to use for conflict handling.</param>
		/// <param name="entityDescriptor">Entity whose property is being loaded.</param>
		/// <param name="property">Property which is being loaded.</param>
		/// <returns>Instance of the LoadPropertyResponseInfo class.</returns>
		// Token: 0x060004C8 RID: 1224 RVA: 0x00013C41 File Offset: 0x00011E41
		internal ResponseInfo GetDeserializationInfoForLoadProperty(MergeOption? mergeOption, EntityDescriptor entityDescriptor, ClientPropertyAnnotation property)
		{
			return new LoadPropertyResponseInfo(this, (mergeOption != null) ? mergeOption.Value : this.Context.MergeOption, entityDescriptor, property);
		}

		/// <summary>
		/// Validates that the response version can be accepted as a response for this request
		/// </summary>
		/// <param name="responseVersion">The version of the response (possibly null if none was specified)</param>
		/// <returns>Exception if the version can't be accepted, otherwise null.</returns>
		// Token: 0x060004C9 RID: 1225 RVA: 0x00013C68 File Offset: 0x00011E68
		internal InvalidOperationException ValidateResponseVersion(Version responseVersion)
		{
			if (responseVersion != null && responseVersion > this.Context.MaxProtocolVersionAsVersion)
			{
				string text = Strings.Context_ResponseVersionIsBiggerThanProtocolVersion(responseVersion.ToString(), this.Context.MaxProtocolVersion.ToString());
				return Error.InvalidOperation(text);
			}
			return null;
		}

		/// <summary>
		/// Fires the SendingRequest event.
		/// </summary>
		/// <param name="eventArgs">SendingRequestEventArgs instance containing all information about the request.</param>
		// Token: 0x060004CA RID: 1226 RVA: 0x00013CBA File Offset: 0x00011EBA
		internal void FireSendingRequest(SendingRequestEventArgs eventArgs)
		{
			this.Context.FireSendingRequest(eventArgs);
		}

		/// <summary>
		/// Fires the SendingRequest2 event.
		/// </summary>
		/// <param name="eventArgs">SendingRequest2EventArgs instance containing all information about the request.</param>
		// Token: 0x060004CB RID: 1227 RVA: 0x00013CC8 File Offset: 0x00011EC8
		internal void FireSendingRequest2(SendingRequest2EventArgs eventArgs)
		{
			this.Context.FireSendingRequest2(eventArgs);
		}

		/// <summary>
		/// Returns an instance of the IODataRequestMessage 
		/// </summary>
		/// <param name="requestMessageArgs">Arguments for creating the request message.</param>
		/// <returns>an instance of the IODataRequestMessage </returns>
		// Token: 0x060004CC RID: 1228 RVA: 0x00013CD8 File Offset: 0x00011ED8
		internal DataServiceClientRequestMessage CreateRequestMessage(BuildingRequestEventArgs requestMessageArgs)
		{
			IDictionary<string, string> underlyingDictionary = requestMessageArgs.HeaderCollection.UnderlyingDictionary;
			if (this.UsePostTunneling)
			{
				bool flag = false;
				if (string.CompareOrdinal("GET", requestMessageArgs.Method) != 0 && string.CompareOrdinal("POST", requestMessageArgs.Method) != 0)
				{
					flag = true;
				}
				if (flag)
				{
					underlyingDictionary["X-HTTP-Method"] = requestMessageArgs.Method;
				}
				if (string.CompareOrdinal("DELETE", requestMessageArgs.Method) == 0)
				{
					underlyingDictionary["Content-Length"] = "0";
				}
			}
			DataServiceClientRequestMessageArgs dataServiceClientRequestMessageArgs = new DataServiceClientRequestMessageArgs(requestMessageArgs.Method, requestMessageArgs.RequestUri, this.UseDefaultCredentials, this.UsePostTunneling, underlyingDictionary);
			DataServiceClientRequestMessage dataServiceClientRequestMessage;
			if (this.Configurations.RequestPipeline.OnMessageCreating != null)
			{
				dataServiceClientRequestMessage = this.Configurations.RequestPipeline.OnMessageCreating(dataServiceClientRequestMessageArgs);
				if (dataServiceClientRequestMessage == null)
				{
					throw Error.InvalidOperation(Strings.Context_OnMessageCreatingReturningNull);
				}
			}
			else
			{
				dataServiceClientRequestMessage = new HttpWebRequestMessage(dataServiceClientRequestMessageArgs, this);
			}
			return dataServiceClientRequestMessage;
		}

		/// <summary>
		/// Asks the context to Fire the BuildingRequest event and get RequestMessageArgs.
		/// </summary>
		/// <param name="method">Http method for the request.</param>
		/// <param name="requestUri">Base Uri for the request.</param>
		/// <param name="headers">Request headers.</param>
		/// <param name="httpStack">HttpStack to use.</param>
		/// <param name="descriptor">Descriptor for the request, if there is one.</param>
		/// <returns>A new RequestMessageArgs object for building the request message.</returns>
		// Token: 0x060004CD RID: 1229 RVA: 0x00013DB6 File Offset: 0x00011FB6
		internal BuildingRequestEventArgs CreateRequestArgsAndFireBuildingRequest(string method, Uri requestUri, HeaderCollection headers, HttpStack httpStack, Descriptor descriptor)
		{
			return this.Context.CreateRequestArgsAndFireBuildingRequest(method, requestUri, headers, httpStack, descriptor);
		}

		/// <summary>The type resolver for the current request.</summary>
		// Token: 0x040002EB RID: 747
		private readonly TypeResolver typeResolver;
	}
}
