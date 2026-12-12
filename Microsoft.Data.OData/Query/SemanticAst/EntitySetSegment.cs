using System;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// A segment representing an EntitySet in a path.
	/// </summary>
	// Token: 0x0200006A RID: 106
	public sealed class EntitySetSegment : ODataPathSegment
	{
		/// <summary>
		/// Build a segment representing an entity set
		/// </summary>
		/// <param name="entitySet">The entity set represented by this segment.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input entitySet is null.</exception>
		// Token: 0x06000288 RID: 648 RVA: 0x0000A21C File Offset: 0x0000841C
		public EntitySetSegment(IEdmEntitySet entitySet)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmEntitySet>(entitySet, "entitySet");
			this.entitySet = entitySet;
			this.type = new EdmCollectionType(new EdmEntityTypeReference(this.entitySet.ElementType, false));
			base.TargetEdmEntitySet = entitySet;
			base.TargetEdmType = entitySet.ElementType;
			base.TargetKind = RequestTargetKind.Resource;
			base.SingleResult = false;
		}

		/// <summary>
		/// Gets the entity set represented by this segment.
		/// </summary>
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000289 RID: 649 RVA: 0x0000A27E File Offset: 0x0000847E
		public IEdmEntitySet EntitySet
		{
			get
			{
				return this.entitySet;
			}
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Data.Edm.IEdmType" /> of this <see cref="T:Microsoft.Data.OData.Query.SemanticAst.EntitySetSegment" />. 
		/// This will always be an <see cref="T:Microsoft.Data.Edm.IEdmCollectionType" /> for the <see cref="T:Microsoft.Data.Edm.IEdmEntityType" /> that this set contains.
		/// </summary>
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600028A RID: 650 RVA: 0x0000A286 File Offset: 0x00008486
		public override IEdmType EdmType
		{
			get
			{
				return this.type;
			}
		}

		/// <summary>
		/// Translate an <see cref="T:Microsoft.Data.OData.Query.SemanticAst.EntitySetSegment" /> into another type using an instance of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.PathSegmentTranslator`1" />.
		/// </summary>
		/// <typeparam name="T">Type that the translator will return after visiting this token.</typeparam>
		/// <param name="translator">An implementation of the translator interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the translator.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input translator is null.</exception>
		// Token: 0x0600028B RID: 651 RVA: 0x0000A28E File Offset: 0x0000848E
		public override T Translate<T>(PathSegmentTranslator<T> translator)
		{
			ExceptionUtils.CheckArgumentNotNull<PathSegmentTranslator<T>>(translator, "translator");
			return translator.Translate(this);
		}

		/// <summary>
		/// Handle an <see cref="T:Microsoft.Data.OData.Query.SemanticAst.EntitySetSegment" /> using the an instance of the <see cref="T:Microsoft.Data.OData.Query.SemanticAst.PathSegmentHandler" />.
		/// </summary>
		/// <param name="handler">An implementation of the handler interface.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input handler is null.</exception>
		// Token: 0x0600028C RID: 652 RVA: 0x0000A2A2 File Offset: 0x000084A2
		public override void Handle(PathSegmentHandler handler)
		{
			ExceptionUtils.CheckArgumentNotNull<PathSegmentHandler>(handler, "handler");
			handler.Handle(this);
		}

		/// <summary>
		/// Check if this segment is equal to another segment.
		/// </summary>
		/// <param name="other">the other segment to check.</param>
		/// <returns>true if the other segment is equal.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input other is null.</exception>
		// Token: 0x0600028D RID: 653 RVA: 0x0000A2B8 File Offset: 0x000084B8
		internal override bool Equals(ODataPathSegment other)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataPathSegment>(other, "other");
			EntitySetSegment entitySetSegment = other as EntitySetSegment;
			return entitySetSegment != null && entitySetSegment.EntitySet == this.EntitySet;
		}

		/// <summary>
		/// The entity set represented by this segment.
		/// </summary>
		// Token: 0x040000AA RID: 170
		private readonly IEdmEntitySet entitySet;

		/// <summary>
		/// Type of the entities in the set represented by this segment.
		/// </summary>
		// Token: 0x040000AB RID: 171
		private readonly IEdmType type;
	}
}
