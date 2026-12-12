using System;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// A segment representing $count in a path
	/// </summary>
	// Token: 0x02000068 RID: 104
	public sealed class CountSegment : ODataPathSegment
	{
		/// <summary>
		/// Build a segment representing $count
		/// </summary>
		// Token: 0x06000281 RID: 641 RVA: 0x0000A16B File Offset: 0x0000836B
		private CountSegment()
		{
			base.Identifier = "$count";
			base.SingleResult = true;
			base.TargetKind = RequestTargetKind.PrimitiveValue;
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Data.Edm.IEdmType" /> of this <see cref="T:Microsoft.Data.OData.Query.SemanticAst.CountSegment" />, which is always Edm.Int32.
		/// </summary>
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000282 RID: 642 RVA: 0x0000A18C File Offset: 0x0000838C
		public override IEdmType EdmType
		{
			get
			{
				return EdmCoreModel.Instance.GetInt32(false).Definition;
			}
		}

		/// <summary>
		/// Translate a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.CountSegment" /> using an instance of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.PathSegmentTranslator`1" />.
		/// </summary>
		/// <typeparam name="T">Type that the translator will return after visiting this token.</typeparam>
		/// <param name="translator">An implementation of the translator interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the translator.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input translator is null.</exception>
		// Token: 0x06000283 RID: 643 RVA: 0x0000A19E File Offset: 0x0000839E
		public override T Translate<T>(PathSegmentTranslator<T> translator)
		{
			ExceptionUtils.CheckArgumentNotNull<PathSegmentTranslator<T>>(translator, "translator");
			return translator.Translate(this);
		}

		/// <summary>
		/// Handle a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.CountSegment" /> using an instance of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.PathSegmentHandler" />.
		/// </summary>
		/// <param name="handler">An implementation of the handler interface.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input handler is null.</exception>
		// Token: 0x06000284 RID: 644 RVA: 0x0000A1B2 File Offset: 0x000083B2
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
		/// <exception cref="T:System.ArgumentNullException">throws if the input other is null.</exception>
		// Token: 0x06000285 RID: 645 RVA: 0x0000A1C6 File Offset: 0x000083C6
		internal override bool Equals(ODataPathSegment other)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataPathSegment>(other, "other");
			return other is CountSegment;
		}

		/// <summary>
		/// Return the singleton instance of Count
		/// </summary>
		// Token: 0x040000A9 RID: 169
		public static readonly CountSegment Instance = new CountSegment();
	}
}
