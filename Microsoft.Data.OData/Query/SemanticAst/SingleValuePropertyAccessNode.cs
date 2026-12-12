using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Node representing an access to a property value.
	/// </summary>
	// Token: 0x020000C0 RID: 192
	public sealed class SingleValuePropertyAccessNode : SingleValueNode
	{
		/// <summary>
		/// Constructs a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.SingleValuePropertyAccessNode" />.
		/// </summary>
		/// <param name="source">The value containing this property.</param>
		/// <param name="property">The EDM property which is to be accessed.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if input source or property is null.</exception>
		/// <exception cref="T:System.ArgumentException">Throws if input property is not structural, or is a collection.</exception>
		// Token: 0x060004A4 RID: 1188 RVA: 0x0000FDA4 File Offset: 0x0000DFA4
		public SingleValuePropertyAccessNode(SingleValueNode source, IEdmProperty property)
		{
			ExceptionUtils.CheckArgumentNotNull<SingleValueNode>(source, "source");
			ExceptionUtils.CheckArgumentNotNull<IEdmProperty>(property, "property");
			if (property.PropertyKind != EdmPropertyKind.Structural)
			{
				throw new ArgumentException(Strings.Nodes_PropertyAccessShouldBeNonEntityProperty(property.Name));
			}
			if (property.Type.IsCollection())
			{
				throw new ArgumentException(Strings.Nodes_PropertyAccessTypeShouldNotBeCollection(property.Name));
			}
			this.source = source;
			this.property = property;
		}

		/// <summary>
		/// Gets the value containing this property.
		/// </summary>
		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x0000FE12 File Offset: 0x0000E012
		public SingleValueNode Source
		{
			get
			{
				return this.source;
			}
		}

		/// <summary>
		/// Gets the EDM property which is to be accessed.
		/// </summary>
		/// <remarks>Only non-entity, non-collection properties are supported by this node.</remarks>
		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x0000FE1A File Offset: 0x0000E01A
		public IEdmProperty Property
		{
			get
			{
				return this.property;
			}
		}

		/// <summary>
		/// Gets the type of the single value this node represents.
		/// </summary>
		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x0000FE22 File Offset: 0x0000E022
		public override IEdmTypeReference TypeReference
		{
			get
			{
				return this.Property.Type;
			}
		}

		/// <summary>
		/// Gets the kind of this node.
		/// </summary>
		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060004A8 RID: 1192 RVA: 0x0000FE2F File Offset: 0x0000E02F
		internal override InternalQueryNodeKind InternalKind
		{
			get
			{
				return InternalQueryNodeKind.SingleValuePropertyAccess;
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNodeVisitor`1" /> that walks a tree of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNode" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input visitor is null.</exception>
		// Token: 0x060004A9 RID: 1193 RVA: 0x0000FE32 File Offset: 0x0000E032
		public override T Accept<T>(QueryNodeVisitor<T> visitor)
		{
			ExceptionUtils.CheckArgumentNotNull<QueryNodeVisitor<T>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		/// <summary>
		/// The value containing this property.
		/// </summary>
		// Token: 0x04000194 RID: 404
		private readonly SingleValueNode source;

		/// <summary>
		/// The EDM property which is to be accessed.
		/// </summary>
		/// <remarks>Only non-entity, non-collection properties are supported by this node.</remarks>
		// Token: 0x04000195 RID: 405
		private readonly IEdmProperty property;
	}
}
