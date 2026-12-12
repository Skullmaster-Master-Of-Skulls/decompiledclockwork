using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// A segment representing a structural property
	/// </summary>
	// Token: 0x02000076 RID: 118
	public sealed class PropertySegment : ODataPathSegment
	{
		/// <summary>
		/// Build a segment based on a structural property
		/// </summary>
		/// <param name="property">The structural property that this segment represents.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input property is null.</exception>
		// Token: 0x060002C2 RID: 706 RVA: 0x0000A824 File Offset: 0x00008A24
		public PropertySegment(IEdmStructuralProperty property)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmStructuralProperty>(property, "property");
			this.property = property;
			base.Identifier = property.Name;
			base.TargetEdmType = property.Type.Definition;
			base.SingleResult = !property.Type.IsCollection();
		}

		/// <summary>
		/// Gets the structural property that this segment represents.
		/// </summary>
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060002C3 RID: 707 RVA: 0x0000A87A File Offset: 0x00008A7A
		public IEdmStructuralProperty Property
		{
			get
			{
				return this.property;
			}
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Data.Edm.IEdmType" /> of this <see cref="T:Microsoft.Data.OData.Query.SemanticAst.PropertySegment" />.
		/// </summary>
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x0000A882 File Offset: 0x00008A82
		public override IEdmType EdmType
		{
			get
			{
				return this.Property.Type.Definition;
			}
		}

		/// <summary>
		/// Translate a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.PropertySegment" /> using an instance of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.PathSegmentTranslator`1" />/&gt;.
		/// </summary>
		/// <typeparam name="T">Type that the translator will return after visiting this token.</typeparam>
		/// <param name="translator">An implementation of the translator interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the translator.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input translator is null.</exception>
		// Token: 0x060002C5 RID: 709 RVA: 0x0000A894 File Offset: 0x00008A94
		public override T Translate<T>(PathSegmentTranslator<T> translator)
		{
			ExceptionUtils.CheckArgumentNotNull<PathSegmentTranslator<T>>(translator, "translator");
			return translator.Translate(this);
		}

		/// <summary>
		/// Handle a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.PropertySegment" /> using an instance of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.PathSegmentHandler" />.
		/// </summary>
		/// <param name="handler">An implementation of the handler interface.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input handler is null.</exception>
		// Token: 0x060002C6 RID: 710 RVA: 0x0000A8A8 File Offset: 0x00008AA8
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
		// Token: 0x060002C7 RID: 711 RVA: 0x0000A8BC File Offset: 0x00008ABC
		internal override bool Equals(ODataPathSegment other)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataPathSegment>(other, "other");
			PropertySegment propertySegment = other as PropertySegment;
			return propertySegment != null && propertySegment.Property == this.Property;
		}

		/// <summary>
		/// The structural property referred to by this segment
		/// </summary>
		// Token: 0x040000C0 RID: 192
		private readonly IEdmStructuralProperty property;
	}
}
