using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020001F0 RID: 496
	internal class NamespaceListNode : SyntaxTreeNode
	{
		// Token: 0x060020A3 RID: 8355 RVA: 0x000B2BB1 File Offset: 0x000B0DB1
		public NamespaceListNode(NamespaceList namespaceList, object particle)
		{
			this.namespaceList = namespaceList;
			this.particle = particle;
		}

		// Token: 0x060020A4 RID: 8356 RVA: 0x000B2BC7 File Offset: 0x000B0DC7
		public override SyntaxTreeNode Clone(Positions positions)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x060020A5 RID: 8357 RVA: 0x000B2BCE File Offset: 0x000B0DCE
		public virtual ICollection GetResolvedSymbols(SymbolsDictionary symbols)
		{
			return symbols.GetNamespaceListSymbols(this.namespaceList);
		}

		// Token: 0x060020A6 RID: 8358 RVA: 0x000B2BDC File Offset: 0x000B0DDC
		public override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions)
		{
			SyntaxTreeNode syntaxTreeNode = null;
			foreach (object obj in this.GetResolvedSymbols(symbols))
			{
				int num = (int)obj;
				if (symbols.GetParticle(num) != this.particle)
				{
					symbols.IsUpaEnforced = false;
				}
				LeafNode leafNode = new LeafNode(positions.Add(num, this.particle));
				if (syntaxTreeNode == null)
				{
					syntaxTreeNode = leafNode;
				}
				else
				{
					syntaxTreeNode = new ChoiceNode
					{
						LeftChild = syntaxTreeNode,
						RightChild = leafNode
					};
				}
			}
			if (parent.LeftChild == this)
			{
				parent.LeftChild = syntaxTreeNode;
				return;
			}
			parent.RightChild = syntaxTreeNode;
		}

		// Token: 0x060020A7 RID: 8359 RVA: 0x000B2C98 File Offset: 0x000B0E98
		public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x060020A8 RID: 8360 RVA: 0x000B2C9F File Offset: 0x000B0E9F
		public override bool IsNullable
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x04000DBB RID: 3515
		protected NamespaceList namespaceList;

		// Token: 0x04000DBC RID: 3516
		protected object particle;
	}
}
