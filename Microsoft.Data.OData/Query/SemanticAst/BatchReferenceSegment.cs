using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// A segment representing an alias to another url in a batch.
	/// </summary>
	// Token: 0x02000064 RID: 100
	public sealed class BatchReferenceSegment : ODataPathSegment
	{
		/// <summary>
		/// Build a BatchReferenceSegment
		/// </summary>
		/// <param name="contentId">The contentId of this segment is referring to</param>
		/// <param name="edmType">The <see cref="T:Microsoft.Data.Edm.IEdmType" /> of the resource that this placeholder <see cref="T:Microsoft.Data.OData.Query.SemanticAst.BatchReferenceSegment" /> represents.</param>
		/// <param name="entitySet">The resulting entity set</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input edmType of contentID is null.</exception>
		/// <exception cref="T:Microsoft.Data.OData.ODataException">Throws if the contentID is not in the right format.</exception>
		// Token: 0x06000271 RID: 625 RVA: 0x00009FBC File Offset: 0x000081BC
		public BatchReferenceSegment(string contentId, IEdmType edmType, IEdmEntitySet entitySet)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmType>(edmType, "resultingType");
			ExceptionUtils.CheckArgumentNotNull<string>(contentId, "contentId");
			if (!ODataPathParser.ContentIdRegex.IsMatch(contentId))
			{
				throw new ODataException(Strings.BatchReferenceSegment_InvalidContentID(contentId));
			}
			this.edmType = edmType;
			this.entitySet = entitySet;
			this.contentId = contentId;
			base.Identifier = this.ContentId;
			base.TargetEdmType = edmType;
			base.TargetEdmEntitySet = this.EntitySet;
			base.SingleResult = true;
			base.TargetKind = RequestTargetKind.Resource;
			if (entitySet != null)
			{
				UriParserErrorHelper.ThrowIfTypesUnrelated(edmType, entitySet.ElementType, "BatchReferenceSegments");
			}
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Data.Edm.IEdmType" /> of the resource that this placeholder <see cref="T:Microsoft.Data.OData.Query.SemanticAst.BatchReferenceSegment" /> represents.
		/// </summary>
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000272 RID: 626 RVA: 0x0000A054 File Offset: 0x00008254
		public override IEdmType EdmType
		{
			get
			{
				return this.edmType;
			}
		}

		/// <summary>
		/// Gets the resulting entity set for this batch reference segment.
		/// </summary>
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000273 RID: 627 RVA: 0x0000A05C File Offset: 0x0000825C
		public IEdmEntitySet EntitySet
		{
			get
			{
				return this.entitySet;
			}
		}

		/// <summary>
		/// Gets the contentId this alias is referrring to
		/// </summary>
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000274 RID: 628 RVA: 0x0000A064 File Offset: 0x00008264
		public string ContentId
		{
			get
			{
				return this.contentId;
			}
		}

		/// <summary>
		/// Translate this <see cref="T:Microsoft.Data.OData.Query.SemanticAst.BatchReferenceSegment" /> into something else.
		/// </summary>
		/// <typeparam name="T">Type that the translator will return after translating this segment.</typeparam>
		/// <param name="translator">An implementation of the translator interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the translator.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input translator is null.</exception>
		// Token: 0x06000275 RID: 629 RVA: 0x0000A06C File Offset: 0x0000826C
		public override T Translate<T>(PathSegmentTranslator<T> translator)
		{
			ExceptionUtils.CheckArgumentNotNull<PathSegmentTranslator<T>>(translator, "translator");
			return translator.Translate(this);
		}

		/// <summary>
		/// Handle a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.BatchReferenceSegment" /> using an implementation of the <see cref="T:Microsoft.Data.OData.Query.SemanticAst.PathSegmentHandler" /> interface.
		/// </summary>
		/// <param name="handler">An implementation of the Handler interface.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input Handler is null.</exception>
		// Token: 0x06000276 RID: 630 RVA: 0x0000A080 File Offset: 0x00008280
		public override void Handle(PathSegmentHandler handler)
		{
			ExceptionUtils.CheckArgumentNotNull<PathSegmentHandler>(handler, "translator");
			handler.Handle(this);
		}

		/// <summary>
		/// Check if this segment is equal to another segment.
		/// </summary>
		/// <param name="other">the other segment to check.</param>
		/// <returns>true if the other segment is equal.</returns>
		// Token: 0x06000277 RID: 631 RVA: 0x0000A094 File Offset: 0x00008294
		internal override bool Equals(ODataPathSegment other)
		{
			BatchReferenceSegment batchReferenceSegment = other as BatchReferenceSegment;
			return batchReferenceSegment != null && batchReferenceSegment.EdmType == this.edmType && batchReferenceSegment.EntitySet == this.entitySet && batchReferenceSegment.ContentId == this.contentId;
		}

		/// <summary>
		/// The <see cref="T:Microsoft.Data.Edm.IEdmType" /> of the resource that this placeholder <see cref="T:Microsoft.Data.OData.Query.SemanticAst.BatchReferenceSegment" /> represents.
		/// </summary>
		// Token: 0x040000A4 RID: 164
		private readonly IEdmType edmType;

		/// <summary>
		/// The entity set from the alias.
		/// </summary>
		// Token: 0x040000A5 RID: 165
		private readonly IEdmEntitySet entitySet;

		/// <summary>
		/// The contentId that this alias referrs to.
		/// </summary>
		// Token: 0x040000A6 RID: 166
		private readonly string contentId;
	}
}
