using System;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Node representing a semantically parsed parameter to a function.
	/// </summary>
	// Token: 0x02000018 RID: 24
	public class NamedFunctionParameterNode : QueryNode
	{
		/// <summary>
		/// Creates a NamedFunctionParameterNode to represent a semantically parsed parameter to a function.
		/// </summary>
		/// <param name="name">the name of this function</param>
		/// <param name="value">the already semantically parsed value of this parameter.</param>
		// Token: 0x0600008A RID: 138 RVA: 0x00003701 File Offset: 0x00001901
		public NamedFunctionParameterNode(string name, QueryNode value)
		{
			this.name = name;
			this.value = value;
		}

		/// <summary>
		/// Gets the name of this parameter
		/// </summary>
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00003717 File Offset: 0x00001917
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>
		/// Gets the semantically parsed value of this parameter.
		/// </summary>
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600008C RID: 140 RVA: 0x0000371F File Offset: 0x0000191F
		public QueryNode Value
		{
			get
			{
				return this.value;
			}
		}

		/// <summary>
		/// Gets the kind of this node
		/// </summary>
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00003727 File Offset: 0x00001927
		public override QueryNodeKind Kind
		{
			get
			{
				return (QueryNodeKind)this.InternalKind;
			}
		}

		/// <summary>
		/// Gets the kind of this node.
		/// </summary>
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600008E RID: 142 RVA: 0x0000372F File Offset: 0x0000192F
		internal override InternalQueryNodeKind InternalKind
		{
			get
			{
				return InternalQueryNodeKind.NamedFunctionParameter;
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNodeVisitor`1" /> that walks a tree of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNode" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input visitor is null</exception>
		// Token: 0x0600008F RID: 143 RVA: 0x00003733 File Offset: 0x00001933
		public override T Accept<T>(QueryNodeVisitor<T> visitor)
		{
			ExceptionUtils.CheckArgumentNotNull<QueryNodeVisitor<T>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		/// <summary>
		/// The name of this parameter
		/// </summary>
		// Token: 0x04000036 RID: 54
		private readonly string name;

		/// <summary>
		/// The semantically parsed value of this parameter
		/// </summary>
		// Token: 0x04000037 RID: 55
		private readonly QueryNode value;
	}
}
