using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// A segment representing a cast on the previous segment to another type.
	/// </summary>
	// Token: 0x02000088 RID: 136
	public sealed class TypeSegment : ODataPathSegment
	{
		/// <summary>
		/// Build a type segment using the given <paramref name="edmType" />.
		/// </summary>
		/// <param name="edmType">The target type of this segment, which may be collection type.</param>
		/// <param name="entitySet">The set containing the entities that we are casting. This can be null.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input edmType is null.</exception>
		/// <exception cref="T:Microsoft.Data.OData.ODataException">Throws if the input edmType is not relaed to the type of elements in the input entitySet.</exception>
		// Token: 0x06000339 RID: 825 RVA: 0x0000B570 File Offset: 0x00009770
		public TypeSegment(IEdmType edmType, IEdmEntitySet entitySet)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmType>(edmType, "type");
			this.edmType = edmType;
			this.entitySet = entitySet;
			base.TargetEdmType = edmType;
			base.TargetEdmEntitySet = entitySet;
			if (entitySet != null)
			{
				UriParserErrorHelper.ThrowIfTypesUnrelated(edmType, entitySet.ElementType, "TypeSegments");
			}
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Data.Edm.IEdmType" /> of this <see cref="T:Microsoft.Data.OData.Query.SemanticAst.TypeSegment" />.
		/// </summary>
		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600033A RID: 826 RVA: 0x0000B5BE File Offset: 0x000097BE
		public override IEdmType EdmType
		{
			get
			{
				return this.edmType;
			}
		}

		/// <summary>
		/// Gets the set containing the entities that we are casting.
		/// </summary>
		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600033B RID: 827 RVA: 0x0000B5C6 File Offset: 0x000097C6
		public IEdmEntitySet EntitySet
		{
			get
			{
				return this.entitySet;
			}
		}

		/// <summary>
		/// Translate a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.TypeSegment" /> into another type using an instance of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.PathSegmentTranslator`1" />.
		/// </summary>
		/// <typeparam name="T">Type that the translator will return after visiting this token.</typeparam>
		/// <param name="translator">An implementation of the translator interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the translator.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input translator is null.</exception>
		// Token: 0x0600033C RID: 828 RVA: 0x0000B5CE File Offset: 0x000097CE
		public override T Translate<T>(PathSegmentTranslator<T> translator)
		{
			ExceptionUtils.CheckArgumentNotNull<PathSegmentTranslator<T>>(translator, "translator");
			return translator.Translate(this);
		}

		/// <summary>
		/// Handle a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.TypeSegment" /> using an instance of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.PathSegmentHandler" />.
		/// </summary>
		/// <param name="handler">An implementation of the handler interface.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input handler is null.</exception>
		// Token: 0x0600033D RID: 829 RVA: 0x0000B5E2 File Offset: 0x000097E2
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
		/// <exception cref="T:System.ArgumentNullException">Throws if the input other is null.</exception>
		// Token: 0x0600033E RID: 830 RVA: 0x0000B5F8 File Offset: 0x000097F8
		internal override bool Equals(ODataPathSegment other)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataPathSegment>(other, "other");
			TypeSegment typeSegment = other as TypeSegment;
			return typeSegment != null && typeSegment.EdmType == this.EdmType;
		}

		/// <summary>
		/// The target type of this type segment.
		/// </summary>
		// Token: 0x040000F7 RID: 247
		private readonly IEdmType edmType;

		/// <summary>
		/// The set containing the entities that we are casting.
		/// </summary>
		// Token: 0x040000F8 RID: 248
		private readonly IEdmEntitySet entitySet;
	}
}
