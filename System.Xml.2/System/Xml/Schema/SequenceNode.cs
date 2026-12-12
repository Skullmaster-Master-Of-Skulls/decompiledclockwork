using System;
using System.Collections.Generic;

namespace System.Xml.Schema
{
	// Token: 0x020001F2 RID: 498
	internal sealed class SequenceNode : InteriorNode
	{
		// Token: 0x060020B1 RID: 8369 RVA: 0x000B2DB8 File Offset: 0x000B0FB8
		public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos)
		{
			Stack<SequenceNode.SequenceConstructPosContext> stack = new Stack<SequenceNode.SequenceConstructPosContext>();
			SequenceNode.SequenceConstructPosContext sequenceConstructPosContext = new SequenceNode.SequenceConstructPosContext(this, firstpos, lastpos);
			SequenceNode sequenceNode;
			for (;;)
			{
				sequenceNode = sequenceConstructPosContext.this_;
				sequenceConstructPosContext.lastposLeft = new BitSet(lastpos.Count);
				if (!(sequenceNode.LeftChild is SequenceNode))
				{
					break;
				}
				stack.Push(sequenceConstructPosContext);
				sequenceConstructPosContext = new SequenceNode.SequenceConstructPosContext((SequenceNode)sequenceNode.LeftChild, sequenceConstructPosContext.firstpos, sequenceConstructPosContext.lastposLeft);
			}
			sequenceNode.LeftChild.ConstructPos(sequenceConstructPosContext.firstpos, sequenceConstructPosContext.lastposLeft, followpos);
			for (;;)
			{
				sequenceConstructPosContext.firstposRight = new BitSet(firstpos.Count);
				sequenceNode.RightChild.ConstructPos(sequenceConstructPosContext.firstposRight, sequenceConstructPosContext.lastpos, followpos);
				if (sequenceNode.LeftChild.IsNullable && !sequenceNode.RightChild.IsRangeNode)
				{
					sequenceConstructPosContext.firstpos.Or(sequenceConstructPosContext.firstposRight);
				}
				if (sequenceNode.RightChild.IsNullable)
				{
					sequenceConstructPosContext.lastpos.Or(sequenceConstructPosContext.lastposLeft);
				}
				for (int num = sequenceConstructPosContext.lastposLeft.NextSet(-1); num != -1; num = sequenceConstructPosContext.lastposLeft.NextSet(num))
				{
					followpos[num].Or(sequenceConstructPosContext.firstposRight);
				}
				if (sequenceNode.RightChild.IsRangeNode)
				{
					((LeafRangeNode)sequenceNode.RightChild).NextIteration = sequenceConstructPosContext.firstpos.Clone();
				}
				if (stack.Count == 0)
				{
					break;
				}
				sequenceConstructPosContext = stack.Pop();
				sequenceNode = sequenceConstructPosContext.this_;
			}
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x060020B2 RID: 8370 RVA: 0x000B2F20 File Offset: 0x000B1120
		public override bool IsNullable
		{
			get
			{
				SequenceNode sequenceNode = this;
				while (!sequenceNode.RightChild.IsRangeNode || !(((LeafRangeNode)sequenceNode.RightChild).Min == 0m))
				{
					if (!sequenceNode.RightChild.IsNullable && !sequenceNode.RightChild.IsRangeNode)
					{
						return false;
					}
					SyntaxTreeNode leftChild = sequenceNode.LeftChild;
					sequenceNode = leftChild as SequenceNode;
					if (sequenceNode == null)
					{
						return leftChild.IsNullable;
					}
				}
				return true;
			}
		}

		// Token: 0x060020B3 RID: 8371 RVA: 0x000B2F8D File Offset: 0x000B118D
		public override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions)
		{
			base.ExpandTreeNoRecursive(parent, symbols, positions);
		}

		// Token: 0x0200048D RID: 1165
		private struct SequenceConstructPosContext
		{
			// Token: 0x0600311F RID: 12575 RVA: 0x0011E0CE File Offset: 0x0011C2CE
			public SequenceConstructPosContext(SequenceNode node, BitSet firstpos, BitSet lastpos)
			{
				this.this_ = node;
				this.firstpos = firstpos;
				this.lastpos = lastpos;
				this.lastposLeft = null;
				this.firstposRight = null;
			}

			// Token: 0x04001E13 RID: 7699
			public SequenceNode this_;

			// Token: 0x04001E14 RID: 7700
			public BitSet firstpos;

			// Token: 0x04001E15 RID: 7701
			public BitSet lastpos;

			// Token: 0x04001E16 RID: 7702
			public BitSet lastposLeft;

			// Token: 0x04001E17 RID: 7703
			public BitSet firstposRight;
		}
	}
}
