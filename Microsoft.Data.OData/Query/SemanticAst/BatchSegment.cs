using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// A segment representing $batch
	/// </summary>
	// Token: 0x02000065 RID: 101
	public sealed class BatchSegment : ODataPathSegment
	{
		/// <summary>
		/// Build a segment to represent $batch.
		/// </summary>
		// Token: 0x06000278 RID: 632 RVA: 0x0000A0DA File Offset: 0x000082DA
		private BatchSegment()
		{
			base.Identifier = "$batch";
			base.TargetKind = RequestTargetKind.Batch;
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Data.Edm.IEdmType" /> of this <see cref="T:Microsoft.Data.OData.Query.SemanticAst.BatchSegment" />, which is always null.
		/// </summary>
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000279 RID: 633 RVA: 0x0000A0F4 File Offset: 0x000082F4
		public override IEdmType EdmType
		{
			get
			{
				return null;
			}
		}

		/// <summary>
		/// Translate a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.BatchSegment" /> into something else using an implementation of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.PathSegmentTranslator`1" />.
		/// </summary>
		/// <typeparam name="T">Type that the translator will return after translating this segment.</typeparam>
		/// <param name="translator">An implementation of the translator interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the translator.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input translator is null.</exception>
		// Token: 0x0600027A RID: 634 RVA: 0x0000A0F7 File Offset: 0x000082F7
		public override T Translate<T>(PathSegmentTranslator<T> translator)
		{
			ExceptionUtils.CheckArgumentNotNull<PathSegmentTranslator<T>>(translator, "translator");
			return translator.Translate(this);
		}

		/// <summary>
		/// Handle a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.BatchSegment" /> using an implementation of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.PathSegmentHandler" />.
		/// </summary>
		/// <param name="handler">An implementation of the Handler interface.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input handler is null.</exception>
		// Token: 0x0600027B RID: 635 RVA: 0x0000A10B File Offset: 0x0000830B
		public override void Handle(PathSegmentHandler handler)
		{
			ExceptionUtils.CheckArgumentNotNull<PathSegmentHandler>(handler, "translator");
			handler.Handle(this);
		}

		/// <summary>
		/// Check if this segment is equal to another segment.
		/// </summary>
		/// <param name="other">The other segment to check.</param>
		/// <returns>True if the other segment is equivalent to this one.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input other is null</exception>
		// Token: 0x0600027C RID: 636 RVA: 0x0000A11F File Offset: 0x0000831F
		internal override bool Equals(ODataPathSegment other)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataPathSegment>(other, "other");
			return other is BatchSegment;
		}

		/// <summary>
		/// Gets the singleton instance of the batch segment.
		/// </summary>
		// Token: 0x040000A7 RID: 167
		public static readonly BatchSegment Instance = new BatchSegment();
	}
}
