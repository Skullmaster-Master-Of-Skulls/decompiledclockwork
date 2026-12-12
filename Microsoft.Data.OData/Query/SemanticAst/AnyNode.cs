using System;
using System.Collections.ObjectModel;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Query node representing an Any query.
	/// </summary>
	// Token: 0x0200009E RID: 158
	public sealed class AnyNode : LambdaNode
	{
		/// <summary>
		/// Create a AnyNode
		/// </summary>
		/// <param name="parameters">The name of the parameter list.</param>
		// Token: 0x060003B6 RID: 950 RVA: 0x0000BD91 File Offset: 0x00009F91
		public AnyNode(Collection<RangeVariable> parameters)
			: this(parameters, null)
		{
		}

		/// <summary>
		/// Create a AnyNode
		/// </summary>
		/// <param name="parameters">The name of the parameter list.</param>
		/// <param name="currentRangeVariable">The name of the new range variable being added by this AnyNode</param>
		// Token: 0x060003B7 RID: 951 RVA: 0x0000BD9B File Offset: 0x00009F9B
		public AnyNode(Collection<RangeVariable> parameters, RangeVariable currentRangeVariable)
			: base(parameters, currentRangeVariable)
		{
		}

		/// <summary>
		/// The resource type of the single value this node represents.
		/// </summary>
		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x0000BDA5 File Offset: 0x00009FA5
		public override IEdmTypeReference TypeReference
		{
			get
			{
				return EdmCoreModel.Instance.GetBoolean(true);
			}
		}

		/// <summary>
		/// Gets the kind of this node.
		/// </summary>
		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x0000BDB2 File Offset: 0x00009FB2
		internal override InternalQueryNodeKind InternalKind
		{
			get
			{
				return InternalQueryNodeKind.Any;
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNodeVisitor`1" /> that walks a tree of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNode" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input visitor is null.</exception>
		// Token: 0x060003BA RID: 954 RVA: 0x0000BDB6 File Offset: 0x00009FB6
		public override T Accept<T>(QueryNodeVisitor<T> visitor)
		{
			ExceptionUtils.CheckArgumentNotNull<QueryNodeVisitor<T>>(visitor, "visitor");
			return visitor.Visit(this);
		}
	}
}
