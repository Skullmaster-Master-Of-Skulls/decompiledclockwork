using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// A segment representing $links or $ref
	/// </summary>
	// Token: 0x02000049 RID: 73
	public sealed class NavigationPropertyLinkSegment : ODataPathSegment
	{
		/// <summary>
		/// Build a segment to represnt $links or $ref on a Nav prop
		/// </summary>
		/// <param name="navigationProperty">The navigaiton property this link or ref acts on</param>
		/// <param name="entitySet">The set of entities linked to by this <see cref="T:Microsoft.Data.OData.Query.SemanticAst.NavigationPropertyLinkSegment" />. This can be null.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input navigationProperty is null.</exception>
		// Token: 0x060001E3 RID: 483 RVA: 0x0000792C File Offset: 0x00005B2C
		public NavigationPropertyLinkSegment(IEdmNavigationProperty navigationProperty, IEdmEntitySet entitySet)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmNavigationProperty>(navigationProperty, "navigationProperty");
			this.navigationProperty = navigationProperty;
			base.TargetEdmEntitySet = entitySet;
			base.Identifier = navigationProperty.Name;
			base.TargetEdmType = navigationProperty.Type.Definition;
			base.SingleResult = !navigationProperty.Type.IsCollection();
			base.TargetKind = RequestTargetKind.Resource;
		}

		/// <summary>
		/// Gets the navigation property this link or ref acts on.
		/// </summary>
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x00007990 File Offset: 0x00005B90
		public IEdmNavigationProperty NavigationProperty
		{
			get
			{
				return this.navigationProperty;
			}
		}

		/// <summary>
		/// Gets the set of entities linked to by this <see cref="T:Microsoft.Data.OData.Query.SemanticAst.NavigationPropertyLinkSegment" />.
		/// </summary>
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x00007998 File Offset: 0x00005B98
		public IEdmEntitySet EntitySet
		{
			get
			{
				return base.TargetEdmEntitySet;
			}
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Data.Edm.IEdmType" /> of this <see cref="T:Microsoft.Data.OData.Query.SemanticAst.NavigationPropertyLinkSegment" />.
		/// </summary>
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x000079A0 File Offset: 0x00005BA0
		public override IEdmType EdmType
		{
			get
			{
				return this.navigationProperty.Type.Definition;
			}
		}

		/// <summary>
		/// Translate a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.PathSegmentTranslator`1" />
		/// </summary>
		/// <typeparam name="T">Type that the translator will return after visiting this token.</typeparam>
		/// <param name="translator">An implementation of the translator interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the translator.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input translator is null.</exception>
		// Token: 0x060001E7 RID: 487 RVA: 0x000079B2 File Offset: 0x00005BB2
		public override T Translate<T>(PathSegmentTranslator<T> translator)
		{
			ExceptionUtils.CheckArgumentNotNull<PathSegmentTranslator<T>>(translator, "translator");
			return translator.Translate(this);
		}

		/// <summary>
		/// Translate a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.PathSegmentHandler" /> to walk a tree of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.ODataPathSegment" />s.
		/// </summary>
		/// <param name="handler">An implementation of the translator interface.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input handler is null.</exception>
		// Token: 0x060001E8 RID: 488 RVA: 0x000079C6 File Offset: 0x00005BC6
		public override void Handle(PathSegmentHandler handler)
		{
			ExceptionUtils.CheckArgumentNotNull<PathSegmentHandler>(handler, "translator");
			handler.Handle(this);
		}

		/// <summary>
		/// Check if this segment is equal to another.
		/// </summary>
		/// <param name="other">The other segment to check.</param>
		/// <returns>True if the other segment is equal.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input other is null.</exception>
		// Token: 0x060001E9 RID: 489 RVA: 0x000079DC File Offset: 0x00005BDC
		internal override bool Equals(ODataPathSegment other)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataPathSegment>(other, "other");
			NavigationPropertyLinkSegment navigationPropertyLinkSegment = other as NavigationPropertyLinkSegment;
			return navigationPropertyLinkSegment != null && navigationPropertyLinkSegment.NavigationProperty == this.navigationProperty;
		}

		/// <summary>
		/// The navigation property this link or ref acts on.
		/// </summary>
		// Token: 0x04000080 RID: 128
		private readonly IEdmNavigationProperty navigationProperty;
	}
}
