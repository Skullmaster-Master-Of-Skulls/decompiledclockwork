using System;
using System.Web.Razor.Text;

namespace System.Web.Razor.Parser.SyntaxTree
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents the node for the syntax tree.</summary>
	// Token: 0x02000089 RID: 137
	public abstract class SyntaxTreeNode
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets the parent tree node of the current tree node.</summary>
		/// <returns>The parent tree node of the current tree node.</returns>
		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x0001649B File Offset: 0x0001469B
		// (set) Token: 0x060005B2 RID: 1458 RVA: 0x000164A3 File Offset: 0x000146A3
		public Block Parent { get; internal set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets a value that indicates whether the syntax tree node is a block-level object.</summary>
		/// <returns>true if the syntax tree node is a block-level object; otherwise, false.</returns>
		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060005B3 RID: 1459
		public abstract bool IsBlock { get; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets the length of the syntax tree node.</summary>
		/// <returns>The length of the syntax tree node.</returns>
		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060005B4 RID: 1460
		public abstract int Length { get; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets the specific source location for the syntax tree node.</summary>
		/// <returns>The specific source location for the syntax tree node.</returns>
		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060005B5 RID: 1461
		public abstract SourceLocation Start { get; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Accepts the visitor of the tree node.</summary>
		/// <param name="visitor">The parser visitor.</param>
		// Token: 0x060005B6 RID: 1462
		public abstract void Accept(ParserVisitor visitor);

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Indicates whether the syntax tree node is equivalent to given node.</summary>
		/// <returns>true the syntax tree node is equivalent to given node; false.</returns>
		/// <param name="node">The given node.</param>
		// Token: 0x060005B7 RID: 1463
		public abstract bool EquivalentTo(SyntaxTreeNode node);
	}
}
