using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Microsoft.Data.Edm;
using Microsoft.Data.OData;

namespace System.Data.Services.Client.Materialization
{
	/// <summary>
	/// Use this class to materialize objects provided from an <see cref="T:Microsoft.Data.OData.ODataMessageReader" />.
	/// </summary>
	// Token: 0x02000038 RID: 56
	internal abstract class ODataMaterializer : IDisposable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Services.Client.Materialization.ODataMaterializer" /> class.
		/// </summary>
		/// <param name="materializerContext">The materializer context.</param>
		/// <param name="expectedType">The expected type.</param>
		// Token: 0x060001A3 RID: 419 RVA: 0x00009154 File Offset: 0x00007354
		protected ODataMaterializer(IODataMaterializerContext materializerContext, Type expectedType)
		{
			this.ExpectedType = expectedType;
			this.MaterializerContext = materializerContext;
			this.nextLinkTable = new Dictionary<IEnumerable, DataServiceQueryContinuation>(ReferenceEqualityComparer<IEnumerable>.Instance);
			this.lazyPrimitivePropertyConverter = new SimpleLazy<PrimitivePropertyConverter>(() => new PrimitivePropertyConverter(this.Format));
			this.primitiveValueMaterializationPolicy = new PrimitiveValueMaterializationPolicy(this.MaterializerContext, this.lazyPrimitivePropertyConverter);
			this.collectionValueMaterializationPolicy = new CollectionValueMaterializationPolicy(this.MaterializerContext, this.primitiveValueMaterializationPolicy);
			this.complexValueMaterializerPolicy = new ComplexValueMaterializationPolicy(this.MaterializerContext, this.lazyPrimitivePropertyConverter);
			this.collectionValueMaterializationPolicy.ComplexValueMaterializationPolicy = this.complexValueMaterializerPolicy;
			this.complexValueMaterializerPolicy.CollectionValueMaterializationPolicy = this.collectionValueMaterializationPolicy;
		}

		/// <summary>Current value being materialized; possibly null.</summary>
		/// <remarks>
		/// This will typically be an entity if <see cref="P:System.Data.Services.Client.Materialization.ODataMaterializer.CurrentEntry" />
		/// is assigned, but may contain a string for example if a top-level
		/// primitive of type string is found.
		/// </remarks>
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001A4 RID: 420
		internal abstract object CurrentValue { get; }

		/// <summary>Feed being materialized; possibly null.</summary>
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001A5 RID: 421
		internal abstract ODataFeed CurrentFeed { get; }

		/// <summary>Entry being materialized; possibly null.</summary>
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001A6 RID: 422
		internal abstract ODataEntry CurrentEntry { get; }

		/// <summary>Table storing the next links assoicated with the current payload</summary>
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x0000920A File Offset: 0x0000740A
		internal Dictionary<IEnumerable, DataServiceQueryContinuation> NextLinkTable
		{
			get
			{
				return this.nextLinkTable;
			}
		}

		/// <summary>Whether we have finished processing the current data stream.</summary>
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001A8 RID: 424
		internal abstract bool IsEndOfStream { get; }

		/// <summary>
		/// Returns true if the underlying object used for counting is available
		/// </summary>
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00009212 File Offset: 0x00007412
		internal virtual bool IsCountable
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// The count tag's value, if requested
		/// </summary>
		/// <returns>The count value returned from the server</returns>
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001AA RID: 426
		internal abstract long CountValue { get; }

		/// <summary>Function to materialize an entry and produce a value.</summary>
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001AB RID: 427
		internal abstract ProjectionPlan MaterializeEntryPlan { get; }

		/// <summary>
		/// Gets the materializer context
		/// </summary>
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001AC RID: 428 RVA: 0x00009215 File Offset: 0x00007415
		// (set) Token: 0x060001AD RID: 429 RVA: 0x0000921D File Offset: 0x0000741D
		protected internal IODataMaterializerContext MaterializerContext { get; private set; }

		/// <summary>
		/// Returns true if the materializer has been disposed
		/// </summary>
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001AE RID: 430
		protected abstract bool IsDisposed { get; }

		/// <summary>
		/// Gets the expected type.
		/// </summary>
		/// <value>
		/// The expected type.
		/// </value>
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001AF RID: 431 RVA: 0x00009226 File Offset: 0x00007426
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x0000922E File Offset: 0x0000742E
		private protected Type ExpectedType { protected get; private set; }

		/// <summary>
		/// Gets the collection value materialization policy.
		/// </summary>
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x00009237 File Offset: 0x00007437
		protected CollectionValueMaterializationPolicy CollectionValueMaterializationPolicy
		{
			get
			{
				return this.collectionValueMaterializationPolicy;
			}
		}

		/// <summary>
		/// Gets the complex value materialization policy.
		/// </summary>
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x0000923F File Offset: 0x0000743F
		protected ComplexValueMaterializationPolicy ComplexValueMaterializationPolicy
		{
			get
			{
				return this.complexValueMaterializerPolicy;
			}
		}

		/// <summary>
		/// The converter to use when assigning values of primitive properties.
		/// </summary>
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x00009247 File Offset: 0x00007447
		protected PrimitivePropertyConverter PrimitivePropertyConverter
		{
			get
			{
				return this.lazyPrimitivePropertyConverter.Value;
			}
		}

		/// <summary>
		/// The policy used to materialize primitive values.
		/// </summary>
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x00009254 File Offset: 0x00007454
		protected PrimitiveValueMaterializationPolicy PrimitiveValueMaterializier
		{
			get
			{
				return this.primitiveValueMaterializationPolicy;
			}
		}

		/// <summary>
		/// The format of the response being materialized.
		/// </summary>
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001B5 RID: 437
		protected abstract ODataFormat Format { get; }

		/// <summary>
		/// Creates an <see cref="T:System.Data.Services.Client.Materialization.ODataMaterializer" /> for a response.
		/// </summary>
		/// <param name="responseMessage">The response message.</param>
		/// <param name="responseInfo">The response context.</param>
		/// <param name="materializerType">The type to materialize.</param>
		/// <param name="queryComponents">The query components for the request.</param>
		/// <param name="plan">The projection plan.</param>
		/// <param name="payloadKind">expected payload kind.</param>
		/// <returns>A materializer specialized for the given response.</returns>
		// Token: 0x060001B6 RID: 438 RVA: 0x0000925C File Offset: 0x0000745C
		public static ODataMaterializer CreateMaterializerForMessage(IODataResponseMessage responseMessage, ResponseInfo responseInfo, Type materializerType, QueryComponents queryComponents, ProjectionPlan plan, ODataPayloadKind payloadKind)
		{
			ODataMessageReader odataMessageReader = ODataMaterializer.CreateODataMessageReader(responseMessage, responseInfo, ref payloadKind);
			IEdmType edmType = null;
			ODataMaterializer odataMaterializer2;
			try
			{
				ODataMaterializerContext odataMaterializerContext = new ODataMaterializerContext(responseInfo);
				if (materializerType != typeof(object))
				{
					edmType = responseInfo.TypeResolver.ResolveExpectedTypeForReading(materializerType);
				}
				ODataMaterializer odataMaterializer;
				if (payloadKind != ODataPayloadKind.Entry && payloadKind != ODataPayloadKind.Feed)
				{
					switch (payloadKind)
					{
					case ODataPayloadKind.Property:
						if (edmType != null && edmType.TypeKind == EdmTypeKind.Entity)
						{
							throw Error.InvalidOperation(Strings.AtomMaterializer_InvalidEntityType(materializerType.FullName));
						}
						odataMaterializer = new ODataPropertyMaterializer(odataMessageReader, odataMaterializerContext, materializerType, queryComponents.SingleResult);
						goto IL_017F;
					case ODataPayloadKind.EntityReferenceLink:
					case ODataPayloadKind.EntityReferenceLinks:
						odataMaterializer = new ODataLinksMaterializer(odataMessageReader, odataMaterializerContext, materializerType, queryComponents.SingleResult);
						goto IL_017F;
					case ODataPayloadKind.Value:
						odataMaterializer = new ODataValueMaterializer(odataMessageReader, odataMaterializerContext, materializerType, queryComponents.SingleResult);
						goto IL_017F;
					case ODataPayloadKind.Collection:
						odataMaterializer = new ODataCollectionMaterializer(odataMessageReader, odataMaterializerContext, materializerType, queryComponents.SingleResult);
						goto IL_017F;
					case ODataPayloadKind.Error:
					{
						ODataError odataError = odataMessageReader.ReadError();
						throw new ODataErrorException(odataError.Message, odataError);
					}
					}
					throw Error.InvalidOperation(Strings.AtomMaterializer_InvalidResponsePayload(responseInfo.DataNamespace));
				}
				if (edmType != null && edmType.TypeKind != EdmTypeKind.Entity)
				{
					throw Error.InvalidOperation(Strings.AtomMaterializer_InvalidNonEntityType(materializerType.FullName));
				}
				ODataReaderWrapper odataReaderWrapper = ODataReaderWrapper.Create(odataMessageReader, payloadKind, edmType, responseInfo.ResponsePipeline);
				EntityTrackingAdapter entityTrackingAdapter = new EntityTrackingAdapter(responseInfo.EntityTracker, responseInfo.MergeOption, responseInfo.Model, responseInfo.Context);
				LoadPropertyResponseInfo loadPropertyResponseInfo = responseInfo as LoadPropertyResponseInfo;
				if (loadPropertyResponseInfo != null)
				{
					odataMaterializer = new ODataLoadNavigationPropertyMaterializer(odataMessageReader, odataReaderWrapper, odataMaterializerContext, entityTrackingAdapter, queryComponents, materializerType, plan, loadPropertyResponseInfo);
				}
				else
				{
					odataMaterializer = new ODataReaderEntityMaterializer(odataMessageReader, odataReaderWrapper, odataMaterializerContext, entityTrackingAdapter, queryComponents, materializerType, plan);
				}
				IL_017F:
				odataMaterializer2 = odataMaterializer;
			}
			catch (Exception ex)
			{
				if (CommonUtil.IsCatchableExceptionType(ex))
				{
					odataMessageReader.Dispose();
				}
				throw;
			}
			return odataMaterializer2;
		}

		/// <summary>Reads the next value from the input content.</summary>
		/// <returns>true if another value is available after reading; false otherwise.</returns>
		/// <remarks>
		/// After invocation, the currentValue field (and CurrentValue property) will 
		/// reflect the value materialized from the parser; possibly null if the
		/// result is true (for null values); always null if the result is false.
		/// </remarks>
		// Token: 0x060001B7 RID: 439 RVA: 0x00009420 File Offset: 0x00007620
		public bool Read()
		{
			this.VerifyNotDisposed();
			return this.ReadImplementation();
		}

		/// <summary>
		/// Disposes the materializer
		/// </summary>
		// Token: 0x060001B8 RID: 440 RVA: 0x0000942E File Offset: 0x0000762E
		public void Dispose()
		{
			this.OnDispose();
		}

		/// <summary>Clears the materialization log of activity.</summary>
		// Token: 0x060001B9 RID: 441
		internal abstract void ClearLog();

		/// <summary>Applies the materialization log to the context.</summary>
		// Token: 0x060001BA RID: 442
		internal abstract void ApplyLogToContext();

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataMessageReader" /> for a given message and context using
		/// WCF DS client settings.
		/// </summary>
		/// <param name="responseMessage">The response message</param>
		/// <param name="responseInfo">The response context</param>
		/// <param name="payloadKind">Type of the message.</param>
		/// <returns>The message reader.</returns>
		// Token: 0x060001BB RID: 443 RVA: 0x00009470 File Offset: 0x00007670
		protected static ODataMessageReader CreateODataMessageReader(IODataResponseMessage responseMessage, ResponseInfo responseInfo, ref ODataPayloadKind payloadKind)
		{
			ODataMessageReaderSettings odataMessageReaderSettings = responseInfo.ReadHelper.CreateSettings(new Func<ODataEntry, XmlReader, Uri, XmlReader>(ReadingEntityInfo.BufferAndCacheEntryPayload));
			ODataMessageReader odataMessageReader = responseInfo.ReadHelper.CreateReader(responseMessage, odataMessageReaderSettings);
			if (payloadKind == ODataPayloadKind.Unsupported)
			{
				List<ODataPayloadKindDetectionResult> list = odataMessageReader.DetectPayloadKind().ToList<ODataPayloadKindDetectionResult>();
				if (list.Count == 0)
				{
					throw Error.InvalidOperation(Strings.AtomMaterializer_InvalidResponsePayload(responseInfo.DataNamespace));
				}
				ODataPayloadKindDetectionResult odataPayloadKindDetectionResult = list.FirstOrDefault<ODataPayloadKindDetectionResult>((ODataPayloadKindDetectionResult k) => k.PayloadKind == ODataPayloadKind.EntityReferenceLink || k.PayloadKind == ODataPayloadKind.EntityReferenceLinks);
				if (odataPayloadKindDetectionResult == null)
				{
					ODataVersion dataServiceVersion = responseMessage.GetDataServiceVersion(CommonUtil.ConvertToODataVersion(responseInfo.MaxProtocolVersion));
					if (dataServiceVersion < ODataVersion.V3)
					{
						if (list.Any<ODataPayloadKindDetectionResult>((ODataPayloadKindDetectionResult pk) => pk.PayloadKind == ODataPayloadKind.Property))
						{
							if (list.Any<ODataPayloadKindDetectionResult>((ODataPayloadKindDetectionResult pk) => pk.PayloadKind == ODataPayloadKind.Collection))
							{
								odataPayloadKindDetectionResult = list.Single<ODataPayloadKindDetectionResult>((ODataPayloadKindDetectionResult pk) => pk.PayloadKind == ODataPayloadKind.Collection);
								goto IL_0110;
							}
						}
					}
					odataPayloadKindDetectionResult = list.First<ODataPayloadKindDetectionResult>();
				}
				IL_0110:
				if (odataPayloadKindDetectionResult.Format != ODataFormat.Atom && odataPayloadKindDetectionResult.Format != ODataFormat.VerboseJson && odataPayloadKindDetectionResult.Format != ODataFormat.Json && odataPayloadKindDetectionResult.Format != ODataFormat.RawValue)
				{
					throw Error.InvalidOperation(Strings.AtomMaterializer_InvalidContentTypeEncountered(responseMessage.GetHeader("Content-Type")));
				}
				payloadKind = odataPayloadKindDetectionResult.PayloadKind;
			}
			return odataMessageReader;
		}

		/// <summary>
		/// Verifies that the object is not disposed.
		/// </summary>
		// Token: 0x060001BC RID: 444 RVA: 0x000095E0 File Offset: 0x000077E0
		protected void VerifyNotDisposed()
		{
			if (this.IsDisposed)
			{
				throw new ObjectDisposedException(typeof(ODataEntityMaterializer).FullName);
			}
		}

		/// <summary>
		/// Implementation of <see cref="M:System.Data.Services.Client.Materialization.ODataMaterializer.Read" />.
		/// </summary>
		/// <returns>Return value of <see cref="M:System.Data.Services.Client.Materialization.ODataMaterializer.Read" /></returns>
		// Token: 0x060001BD RID: 445
		protected abstract bool ReadImplementation();

		/// <summary>
		/// Called when IDisposable.Dispose is called.
		/// </summary>
		// Token: 0x060001BE RID: 446
		protected abstract void OnDispose();

		/// <summary>Empty navigation links collection</summary>
		// Token: 0x040001FF RID: 511
		internal static readonly ODataNavigationLink[] EmptyLinks = new ODataNavigationLink[0];

		/// <summary>Empty property collection</summary>
		// Token: 0x04000200 RID: 512
		protected static readonly ODataProperty[] EmptyProperties = new ODataProperty[0];

		/// <summary>Collection-&gt;Next Link Table for nested links</summary>
		// Token: 0x04000201 RID: 513
		protected Dictionary<IEnumerable, DataServiceQueryContinuation> nextLinkTable;

		/// <summary>The collection value materialization policy. </summary>
		// Token: 0x04000202 RID: 514
		private readonly CollectionValueMaterializationPolicy collectionValueMaterializationPolicy;

		/// <summary>The complex value materializer policy. </summary>
		// Token: 0x04000203 RID: 515
		private readonly ComplexValueMaterializationPolicy complexValueMaterializerPolicy;

		/// <summary> The materialization policy used to materialize primitive values. </summary>
		// Token: 0x04000204 RID: 516
		private readonly PrimitiveValueMaterializationPolicy primitiveValueMaterializationPolicy;

		/// <summary>The converter to use when assigning values of primitive properties. </summary>
		// Token: 0x04000205 RID: 517
		private SimpleLazy<PrimitivePropertyConverter> lazyPrimitivePropertyConverter;
	}
}
