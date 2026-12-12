using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// A segment representing $metadata in a path.
	/// </summary>
	// Token: 0x0200006E RID: 110
	public sealed class MetadataSegment : ODataPathSegment
	{
		/// <summary>
		/// Build a segment to represent $metadata
		/// </summary>
		// Token: 0x060002A1 RID: 673 RVA: 0x0000A4B7 File Offset: 0x000086B7
		private MetadataSegment()
		{
			base.Identifier = "$metadata";
			base.TargetKind = RequestTargetKind.Metadata;
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Data.Edm.IEdmType" /> of this <see cref="T:Microsoft.Data.OData.Query.SemanticAst.MetadataSegment" />, which is always null.
		/// </summary>
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x0000A4D1 File Offset: 0x000086D1
		public override IEdmType EdmType
		{
			get
			{
				return null;
			}
		}

		/// <summary>
		/// Translate a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.PathSegmentTranslator`1" />.
		/// </summary>
		/// <typeparam name="T">Type that the translator will return after visiting this token.</typeparam>
		/// <param name="translator">An implementation of the translator interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the translator.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input translator is null.</exception>
		// Token: 0x060002A3 RID: 675 RVA: 0x0000A4D4 File Offset: 0x000086D4
		public override T Translate<T>(PathSegmentTranslator<T> translator)
		{
			ExceptionUtils.CheckArgumentNotNull<PathSegmentTranslator<T>>(translator, "translator");
			return translator.Translate(this);
		}

		/// <summary>
		/// Translate a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.PathSegmentHandler" />.
		/// </summary>
		/// <param name="handler">An implementation of the translator interface.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input handler is null.</exception>
		// Token: 0x060002A4 RID: 676 RVA: 0x0000A4E8 File Offset: 0x000086E8
		public override void Handle(PathSegmentHandler handler)
		{
			ExceptionUtils.CheckArgumentNotNull<PathSegmentHandler>(handler, "translator");
			handler.Handle(this);
		}

		/// <summary>
		/// Check if this segment is equal to another.
		/// </summary>
		/// <param name="other">the other segment to check.</param>
		/// <returns>true if the other segment is equal.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input other is null.</exception>
		// Token: 0x060002A5 RID: 677 RVA: 0x0000A4FC File Offset: 0x000086FC
		internal override bool Equals(ODataPathSegment other)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataPathSegment>(other, "other");
			return other is MetadataSegment;
		}

		/// <summary>
		/// Gets the singleton instance of MetadataSegment
		/// </summary>
		// Token: 0x040000B8 RID: 184
		public static readonly MetadataSegment Instance = new MetadataSegment();
	}
}
