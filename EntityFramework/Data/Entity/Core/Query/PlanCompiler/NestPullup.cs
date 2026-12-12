using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Common;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Core.Query.InternalTrees;
using System.Data.Entity.Resources;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace System.Data.Entity.Core.Query.PlanCompiler
{
	// Token: 0x02000684 RID: 1668
	[SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Data.Entity.Core.Query.PlanCompiler.PlanCompiler.Assert(System.Boolean,System.String)")]
	internal class NestPullup : BasicOpVisitorOfNode
	{
		// Token: 0x06004162 RID: 16738 RVA: 0x0012FE3E File Offset: 0x0012E03E
		private NestPullup(PlanCompiler compilerState)
		{
			this.m_compilerState = compilerState;
			this.m_varRemapper = new VarRemapper(compilerState.Command);
		}

		// Token: 0x06004163 RID: 16739 RVA: 0x0012FE74 File Offset: 0x0012E074
		internal static void Process(PlanCompiler compilerState)
		{
			NestPullup nestPullup = new NestPullup(compilerState);
			nestPullup.Process();
		}

		// Token: 0x06004164 RID: 16740 RVA: 0x0012FE90 File Offset: 0x0012E090
		[SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Data.Entity.Core.Query.PlanCompiler.PlanCompiler.Assert(System.Boolean,System.String)")]
		[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "physicalProject")]
		private void Process()
		{
			PlanCompiler.Assert(this.Command.Root.Op.OpType == OpType.PhysicalProject, "root node is not physicalProject?");
			this.Command.Root = base.VisitNode(this.Command.Root);
			if (this.m_foundSortUnderUnnest)
			{
				SortRemover.Process(this.Command);
			}
		}

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x06004165 RID: 16741 RVA: 0x0012FEEF File Offset: 0x0012E0EF
		private Command Command
		{
			get
			{
				return this.m_compilerState.Command;
			}
		}

		// Token: 0x06004166 RID: 16742 RVA: 0x0012FEFC File Offset: 0x0012E0FC
		[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "singleStreamNest")]
		[SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Data.Entity.Core.Query.PlanCompiler.PlanCompiler.Assert(System.Boolean,System.String)")]
		private static bool IsNestOpNode(Node n)
		{
			PlanCompiler.Assert(n.Op.OpType != OpType.SingleStreamNest, "illegal singleStreamNest?");
			return n.Op.OpType == OpType.SingleStreamNest || n.Op.OpType == OpType.MultiStreamNest;
		}

		// Token: 0x06004167 RID: 16743 RVA: 0x0012FF3C File Offset: 0x0012E13C
		private Node NestingNotSupported(Op op, Node n)
		{
			this.VisitChildren(n);
			this.m_varRemapper.RemapNode(n);
			foreach (Node node in n.Children)
			{
				if (NestPullup.IsNestOpNode(node))
				{
					throw new NotSupportedException(Strings.ADP_NestingNotSupported(op.OpType.ToString(), node.Op.OpType.ToString()));
				}
			}
			return n;
		}

		// Token: 0x06004168 RID: 16744 RVA: 0x0012FFD4 File Offset: 0x0012E1D4
		private Var ResolveVarReference(Var refVar)
		{
			Var var = refVar;
			while (this.m_varRefMap.TryGetValue(var, out var))
			{
				refVar = var;
			}
			return refVar;
		}

		// Token: 0x06004169 RID: 16745 RVA: 0x0012FFFC File Offset: 0x0012E1FC
		private void UpdateReplacementVarMap(IEnumerable<Var> fromVars, IEnumerable<Var> toVars)
		{
			IEnumerator<Var> enumerator = toVars.GetEnumerator();
			foreach (Var var in fromVars)
			{
				if (!enumerator.MoveNext())
				{
					throw EntityUtil.InternalError(EntityUtil.InternalErrorCode.ColumnCountMismatch, 2, null);
				}
				this.m_varRemapper.AddMapping(var, enumerator.Current);
			}
			if (enumerator.MoveNext())
			{
				throw EntityUtil.InternalError(EntityUtil.InternalErrorCode.ColumnCountMismatch, 3, null);
			}
		}

		// Token: 0x0600416A RID: 16746 RVA: 0x00130080 File Offset: 0x0012E280
		private static void RemapSortKeys(List<SortKey> sortKeys, Dictionary<Var, Var> varMap)
		{
			if (sortKeys != null)
			{
				foreach (SortKey sortKey in sortKeys)
				{
					Var var;
					if (varMap.TryGetValue(sortKey.Var, out var))
					{
						sortKey.Var = var;
					}
				}
			}
		}

		// Token: 0x0600416B RID: 16747 RVA: 0x001302B8 File Offset: 0x0012E4B8
		private static IEnumerable<Var> RemapVars(IEnumerable<Var> vars, Dictionary<Var, Var> varMap)
		{
			foreach (Var v in vars)
			{
				Var mappedVar;
				if (varMap.TryGetValue(v, out mappedVar))
				{
					yield return mappedVar;
				}
				else
				{
					yield return v;
				}
			}
			yield break;
		}

		// Token: 0x0600416C RID: 16748 RVA: 0x001302DC File Offset: 0x0012E4DC
		private static VarList RemapVarList(VarList varList, Dictionary<Var, Var> varMap)
		{
			return Command.CreateVarList(NestPullup.RemapVars(varList, varMap));
		}

		// Token: 0x0600416D RID: 16749 RVA: 0x001302F8 File Offset: 0x0012E4F8
		private VarVec RemapVarVec(VarVec varVec, Dictionary<Var, Var> varMap)
		{
			return this.Command.CreateVarVec(NestPullup.RemapVars(varVec, varMap));
		}

		// Token: 0x0600416E RID: 16750 RVA: 0x0013031C File Offset: 0x0012E51C
		public override Node Visit(VarDefOp op, Node n)
		{
			this.VisitChildren(n);
			this.m_varRemapper.RemapNode(n);
			if (n.Child0.Op.OpType == OpType.VarRef)
			{
				this.m_varRefMap.Add(op.Var, ((VarRefOp)n.Child0.Op).Var);
			}
			return n;
		}

		// Token: 0x0600416F RID: 16751 RVA: 0x00130376 File Offset: 0x0012E576
		public override Node Visit(VarRefOp op, Node n)
		{
			this.VisitChildren(n);
			this.m_varRemapper.RemapNode(n);
			return n;
		}

		// Token: 0x06004170 RID: 16752 RVA: 0x0013038C File Offset: 0x0012E58C
		public override Node Visit(CaseOp op, Node n)
		{
			foreach (Node node in n.Children)
			{
				if (node.Op.OpType == OpType.Collect)
				{
					throw new NotSupportedException(Strings.ADP_NestingNotSupported(op.OpType.ToString(), node.Op.OpType.ToString()));
				}
				if (node.Op.OpType == OpType.VarRef)
				{
					Var var = ((VarRefOp)node.Op).Var;
					if (this.m_definingNodeMap.ContainsKey(var))
					{
						throw new NotSupportedException(Strings.ADP_NestingNotSupported(op.OpType.ToString(), node.Op.OpType.ToString()));
					}
				}
			}
			return this.VisitDefault(n);
		}

		// Token: 0x06004171 RID: 16753 RVA: 0x00130484 File Offset: 0x0012E684
		[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "NestPull")]
		[SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Data.Entity.Core.Query.PlanCompiler.PlanCompiler.Assert(System.Boolean,System.String)")]
		[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "ExistsOp")]
		public override Node Visit(ExistsOp op, Node n)
		{
			Var first = ((ProjectOp)n.Child0.Op).Outputs.First;
			this.VisitChildren(n);
			VarVec outputs = ((ProjectOp)n.Child0.Op).Outputs;
			if (outputs.Count > 1)
			{
				PlanCompiler.Assert(outputs.IsSet(first), "The constant var is not present after NestPull up over the input of ExistsOp.");
				outputs.Clear();
				outputs.Set(first);
			}
			return n;
		}

		// Token: 0x06004172 RID: 16754 RVA: 0x001304F1 File Offset: 0x0012E6F1
		protected override Node VisitRelOpDefault(RelOp op, Node n)
		{
			return this.NestingNotSupported(op, n);
		}

		// Token: 0x06004173 RID: 16755 RVA: 0x00130508 File Offset: 0x0012E708
		private Node ApplyOpJoinOp(Op op, Node n)
		{
			this.VisitChildren(n);
			int num = 0;
			foreach (Node node in n.Children)
			{
				NestBaseOp nestBaseOp = node.Op as NestBaseOp;
				if (nestBaseOp != null)
				{
					num++;
					if (OpType.SingleStreamNest == node.Op.OpType)
					{
						throw new InvalidOperationException(Strings.ADP_InternalProviderError(1012));
					}
				}
			}
			if (num == 0)
			{
				return n;
			}
			foreach (Node node2 in n.Children)
			{
				if (op.OpType != OpType.MultiStreamNest && node2.Op.IsRelOp)
				{
					KeyVec keyVec = this.Command.PullupKeys(node2);
					if (keyVec == null || keyVec.NoKeys)
					{
						throw new NotSupportedException(Strings.ADP_KeysRequiredForJoinOverNest(op.OpType.ToString()));
					}
				}
			}
			List<Node> list = new List<Node>();
			List<Node> list2 = new List<Node>();
			List<CollectionInfo> list3 = new List<CollectionInfo>();
			foreach (Node node3 in n.Children)
			{
				if (node3.Op.OpType == OpType.MultiStreamNest)
				{
					list3.AddRange(((MultiStreamNestOp)node3.Op).CollectionInfo);
					if (op.OpType == OpType.FullOuterJoin || ((op.OpType == OpType.LeftOuterJoin || op.OpType == OpType.OuterApply) && n.Child1.Op.OpType == OpType.MultiStreamNest))
					{
						Var var = null;
						list2.Add(this.AugmentNodeWithConstant(node3.Child0, () => this.Command.CreateNullSentinelOp(), out var));
						foreach (CollectionInfo collectionInfo in ((MultiStreamNestOp)node3.Op).CollectionInfo)
						{
							this.m_definingNodeMap[collectionInfo.CollectionVar].Child0 = this.ApplyIsNotNullFilter(this.m_definingNodeMap[collectionInfo.CollectionVar].Child0, var);
						}
						for (int i = 1; i < node3.Children.Count; i++)
						{
							Node node4 = this.ApplyIsNotNullFilter(node3.Children[i], var);
							list.Add(node4);
						}
					}
					else
					{
						list2.Add(node3.Child0);
						for (int j = 1; j < node3.Children.Count; j++)
						{
							list.Add(node3.Children[j]);
						}
					}
				}
				else
				{
					list2.Add(node3);
				}
			}
			Node node5 = this.Command.CreateNode(op, list2);
			list.Insert(0, node5);
			ExtendedNodeInfo extendedNodeInfo = node5.GetExtendedNodeInfo(this.Command);
			VarVec varVec = this.Command.CreateVarVec(extendedNodeInfo.Definitions);
			foreach (CollectionInfo collectionInfo2 in list3)
			{
				varVec.Set(collectionInfo2.CollectionVar);
			}
			NestBaseOp nestBaseOp2 = this.Command.CreateMultiStreamNestOp(new List<SortKey>(), varVec, list3);
			return this.Command.CreateNode(nestBaseOp2, list);
		}

		// Token: 0x06004174 RID: 16756 RVA: 0x001308FC File Offset: 0x0012EAFC
		private Node ApplyIsNotNullFilter(Node node, Var sentinelVar)
		{
			Node node2 = node;
			Node node3 = null;
			while (node2.Op.OpType == OpType.MultiStreamNest)
			{
				node3 = node2;
				node2 = node2.Child0;
			}
			Node node4 = this.CapWithIsNotNullFilter(node2, sentinelVar);
			Node node5;
			if (node3 != null)
			{
				node3.Child0 = node4;
				node5 = node;
			}
			else
			{
				node5 = node4;
			}
			return node5;
		}

		// Token: 0x06004175 RID: 16757 RVA: 0x00130944 File Offset: 0x0012EB44
		private Node CapWithIsNotNullFilter(Node input, Var var)
		{
			Node node = this.Command.CreateNode(this.Command.CreateVarRefOp(var));
			Node node2 = this.Command.CreateNode(this.Command.CreateConditionalOp(OpType.Not), this.Command.CreateNode(this.Command.CreateConditionalOp(OpType.IsNull), node));
			return this.Command.CreateNode(this.Command.CreateFilterOp(), input, node2);
		}

		// Token: 0x06004176 RID: 16758 RVA: 0x001309B5 File Offset: 0x0012EBB5
		protected override Node VisitApplyOp(ApplyBaseOp op, Node n)
		{
			return this.ApplyOpJoinOp(op, n);
		}

		// Token: 0x06004177 RID: 16759 RVA: 0x001309BF File Offset: 0x0012EBBF
		public override Node Visit(DistinctOp op, Node n)
		{
			return this.NestingNotSupported(op, n);
		}

		// Token: 0x06004178 RID: 16760 RVA: 0x001309CC File Offset: 0x0012EBCC
		public override Node Visit(FilterOp op, Node n)
		{
			this.VisitChildren(n);
			NestBaseOp nestBaseOp = n.Child0.Op as NestBaseOp;
			if (nestBaseOp != null)
			{
				Node child = n.Child0;
				Node child2 = child.Child0;
				n.Child0 = child2;
				child.Child0 = n;
				this.Command.RecomputeNodeInfo(n);
				this.Command.RecomputeNodeInfo(child);
				return child;
			}
			return n;
		}

		// Token: 0x06004179 RID: 16761 RVA: 0x00130A2B File Offset: 0x0012EC2B
		public override Node Visit(GroupByOp op, Node n)
		{
			return this.NestingNotSupported(op, n);
		}

		// Token: 0x0600417A RID: 16762 RVA: 0x00130A38 File Offset: 0x0012EC38
		[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "GroupByIntoOp")]
		[SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Data.Entity.Core.Query.PlanCompiler.PlanCompiler.Assert(System.Boolean,System.String)")]
		public override Node Visit(GroupByIntoOp op, Node n)
		{
			PlanCompiler.Assert(n.HasChild3 && n.Child3.Children.Count > 0, "GroupByIntoOp with no group aggregates?");
			Node child = n.Child3;
			VarVec varVec = this.Command.CreateVarVec(op.Outputs);
			VarVec outputs = op.Outputs;
			foreach (Node node in child.Children)
			{
				VarDefOp varDefOp = node.Op as VarDefOp;
				outputs.Clear(varDefOp.Var);
			}
			Node node2 = this.Command.CreateNode(this.Command.CreateGroupByOp(op.Keys, outputs), n.Child0, n.Child1, n.Child2);
			Node node3 = this.Command.CreateNode(this.Command.CreateProjectOp(varVec), node2, child);
			return base.VisitNode(node3);
		}

		// Token: 0x0600417B RID: 16763 RVA: 0x00130B3C File Offset: 0x0012ED3C
		protected override Node VisitJoinOp(JoinBaseOp op, Node n)
		{
			return this.ApplyOpJoinOp(op, n);
		}

		// Token: 0x0600417C RID: 16764 RVA: 0x00130B48 File Offset: 0x0012ED48
		public override Node Visit(ProjectOp op, Node n)
		{
			this.VisitChildren(n);
			this.m_varRemapper.RemapNode(n);
			Node node;
			if (n.Child0.Op.OpType == OpType.Sort)
			{
				Node child = n.Child0;
				foreach (SortKey sortKey in ((SortOp)child.Op).Keys)
				{
					if (!this.Command.GetExtendedNodeInfo(child).ExternalReferences.IsSet(sortKey.Var))
					{
						op.Outputs.Set(sortKey.Var);
					}
				}
				n.Child0 = child.Child0;
				this.Command.RecomputeNodeInfo(n);
				child.Child0 = this.HandleProjectNode(n);
				this.Command.RecomputeNodeInfo(child);
				node = child;
			}
			else
			{
				node = this.HandleProjectNode(n);
			}
			return node;
		}

		// Token: 0x0600417D RID: 16765 RVA: 0x00130C3C File Offset: 0x0012EE3C
		private Node HandleProjectNode(Node n)
		{
			Node node = this.ProjectOpCase1(n);
			if (node.Op.OpType == OpType.Project && NestPullup.IsNestOpNode(node.Child0))
			{
				node = this.ProjectOpCase2(node);
			}
			return this.MergeNestedNestOps(node);
		}

		// Token: 0x0600417E RID: 16766 RVA: 0x00130C80 File Offset: 0x0012EE80
		[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Vars")]
		[SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Data.Entity.Core.Query.PlanCompiler.PlanCompiler.Assert(System.Boolean,System.String)")]
		[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "collectionVar")]
		private Node MergeNestedNestOps(Node nestNode)
		{
			if (!NestPullup.IsNestOpNode(nestNode) || !NestPullup.IsNestOpNode(nestNode.Child0))
			{
				return nestNode;
			}
			NestBaseOp nestBaseOp = (NestBaseOp)nestNode.Op;
			Node child = nestNode.Child0;
			NestBaseOp nestBaseOp2 = (NestBaseOp)child.Op;
			VarVec varVec = this.Command.CreateVarVec();
			foreach (CollectionInfo collectionInfo in nestBaseOp.CollectionInfo)
			{
				varVec.Set(collectionInfo.CollectionVar);
			}
			List<Node> list = new List<Node>();
			List<CollectionInfo> list2 = new List<CollectionInfo>();
			VarVec varVec2 = this.Command.CreateVarVec(nestBaseOp.Outputs);
			list.Add(child.Child0);
			for (int i = 1; i < child.Children.Count; i++)
			{
				CollectionInfo collectionInfo2 = nestBaseOp2.CollectionInfo[i - 1];
				if (varVec.IsSet(collectionInfo2.CollectionVar) || varVec2.IsSet(collectionInfo2.CollectionVar))
				{
					list2.Add(collectionInfo2);
					list.Add(child.Children[i]);
					PlanCompiler.Assert(varVec2.IsSet(collectionInfo2.CollectionVar), "collectionVar not in output Vars?");
				}
			}
			for (int j = 1; j < nestNode.Children.Count; j++)
			{
				CollectionInfo collectionInfo3 = nestBaseOp.CollectionInfo[j - 1];
				list2.Add(collectionInfo3);
				list.Add(nestNode.Children[j]);
				PlanCompiler.Assert(varVec2.IsSet(collectionInfo3.CollectionVar), "collectionVar not in output Vars?");
			}
			List<SortKey> list3 = this.ConsolidateSortKeys(nestBaseOp.PrefixSortKeys, nestBaseOp2.PrefixSortKeys);
			foreach (SortKey sortKey in list3)
			{
				varVec2.Set(sortKey.Var);
			}
			MultiStreamNestOp multiStreamNestOp = this.Command.CreateMultiStreamNestOp(list3, varVec2, list2);
			Node node = this.Command.CreateNode(multiStreamNestOp, list);
			this.Command.RecomputeNodeInfo(node);
			return node;
		}

		// Token: 0x0600417F RID: 16767 RVA: 0x00130EB8 File Offset: 0x0012F0B8
		[SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Data.Entity.Core.Query.PlanCompiler.PlanCompiler.Assert(System.Boolean,System.String)")]
		[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "physicalProject")]
		private Node ProjectOpCase1(Node projectNode)
		{
			ProjectOp projectOp = (ProjectOp)projectNode.Op;
			List<CollectionInfo> list = new List<CollectionInfo>();
			List<Node> list2 = new List<Node>();
			List<Node> list3 = new List<Node>();
			VarVec varVec = this.Command.CreateVarVec();
			VarVec varVec2 = this.Command.CreateVarVec();
			List<Node> list4 = new List<Node>();
			List<Node> list5 = new List<Node>();
			foreach (Node node in projectNode.Child1.Children)
			{
				VarDefOp varDefOp = (VarDefOp)node.Op;
				Node child = node.Child0;
				if (OpType.Collect == child.Op.OpType)
				{
					PlanCompiler.Assert(child.HasChild0, "collect without input?");
					PlanCompiler.Assert(OpType.PhysicalProject == child.Child0.Op.OpType, "collect without physicalProject?");
					Node child2 = child.Child0;
					this.m_definingNodeMap.Add(varDefOp.Var, child2);
					this.ConvertToNestOpInput(child2, varDefOp.Var, list, list3, varVec, varVec2);
				}
				else if (OpType.VarRef == child.Op.OpType)
				{
					Var var = ((VarRefOp)child.Op).Var;
					Node node2;
					if (this.m_definingNodeMap.TryGetValue(var, out node2))
					{
						node2 = this.CopyCollectionVarDefinition(node2);
						this.m_definingNodeMap.Add(varDefOp.Var, node2);
						this.ConvertToNestOpInput(node2, varDefOp.Var, list, list3, varVec, varVec2);
					}
					else
					{
						list5.Add(node);
						list2.Add(node);
					}
				}
				else
				{
					list4.Add(node);
					list2.Add(node);
				}
			}
			if (list3.Count == 0)
			{
				return projectNode;
			}
			VarVec varVec3 = this.Command.CreateVarVec(projectOp.Outputs);
			VarVec varVec4 = this.Command.CreateVarVec(projectOp.Outputs);
			varVec4.Minus(varVec2);
			varVec4.Or(varVec);
			if (!varVec4.IsEmpty)
			{
				if (NestPullup.IsNestOpNode(projectNode.Child0))
				{
					if (list4.Count == 0 && list5.Count == 0)
					{
						projectNode = projectNode.Child0;
						this.EnsureReferencedVarsAreRemoved(list5, varVec3);
					}
					else
					{
						NestBaseOp nestBaseOp = (NestBaseOp)projectNode.Child0.Op;
						List<Node> list6 = new List<Node>();
						list6.Add(projectNode.Child0.Child0);
						list5.AddRange(list4);
						list6.Add(this.Command.CreateNode(this.Command.CreateVarDefListOp(), list5));
						VarVec varVec5 = this.Command.CreateVarVec(nestBaseOp.Outputs);
						foreach (CollectionInfo collectionInfo in nestBaseOp.CollectionInfo)
						{
							varVec5.Clear(collectionInfo.CollectionVar);
						}
						foreach (Node node3 in list5)
						{
							varVec5.Set(((VarDefOp)node3.Op).Var);
						}
						Node node4 = this.Command.CreateNode(this.Command.CreateProjectOp(varVec5), list6);
						VarVec varVec6 = this.Command.CreateVarVec(varVec5);
						varVec6.Or(nestBaseOp.Outputs);
						MultiStreamNestOp multiStreamNestOp = this.Command.CreateMultiStreamNestOp(nestBaseOp.PrefixSortKeys, varVec6, nestBaseOp.CollectionInfo);
						List<Node> list7 = new List<Node>();
						list7.Add(node4);
						for (int i = 1; i < projectNode.Child0.Children.Count; i++)
						{
							list7.Add(projectNode.Child0.Children[i]);
						}
						projectNode = this.Command.CreateNode(multiStreamNestOp, list7);
					}
				}
				else
				{
					ProjectOp projectOp2 = this.Command.CreateProjectOp(varVec4);
					projectNode.Child1 = this.Command.CreateNode(projectNode.Child1.Op, list2);
					projectNode.Op = projectOp2;
					this.EnsureReferencedVarsAreRemapped(list5);
				}
			}
			else
			{
				projectNode = projectNode.Child0;
				this.EnsureReferencedVarsAreRemoved(list5, varVec3);
			}
			varVec.And(projectNode.GetExtendedNodeInfo(this.Command).Definitions);
			varVec3.Or(varVec);
			MultiStreamNestOp multiStreamNestOp2 = this.Command.CreateMultiStreamNestOp(new List<SortKey>(), varVec3, list);
			list3.Insert(0, projectNode);
			Node node5 = this.Command.CreateNode(multiStreamNestOp2, list3);
			this.Command.RecomputeNodeInfo(projectNode);
			this.Command.RecomputeNodeInfo(node5);
			return node5;
		}

		// Token: 0x06004180 RID: 16768 RVA: 0x0013138C File Offset: 0x0012F58C
		private void EnsureReferencedVarsAreRemoved(List<Node> referencedVars, VarVec outputVars)
		{
			foreach (Node node in referencedVars)
			{
				VarDefOp varDefOp = (VarDefOp)node.Op;
				Var var = varDefOp.Var;
				Var var2 = this.ResolveVarReference(var);
				this.m_varRemapper.AddMapping(var, var2);
				outputVars.Clear(var);
				outputVars.Set(var2);
			}
		}

		// Token: 0x06004181 RID: 16769 RVA: 0x0013140C File Offset: 0x0012F60C
		private void EnsureReferencedVarsAreRemapped(List<Node> referencedVars)
		{
			foreach (Node node in referencedVars)
			{
				VarDefOp varDefOp = (VarDefOp)node.Op;
				Var var = varDefOp.Var;
				Var var2 = this.ResolveVarReference(var);
				this.m_varRemapper.AddMapping(var2, var);
			}
		}

		// Token: 0x06004182 RID: 16770 RVA: 0x0013147C File Offset: 0x0012F67C
		private void ConvertToNestOpInput(Node physicalProjectNode, Var collectionVar, List<CollectionInfo> collectionInfoList, List<Node> collectionNodes, VarVec externalReferences, VarVec collectionReferences)
		{
			externalReferences.Or(this.Command.GetNodeInfo(physicalProjectNode).ExternalReferences);
			Node child = physicalProjectNode.Child0;
			PhysicalProjectOp physicalProjectOp = (PhysicalProjectOp)physicalProjectNode.Op;
			VarList varList = Command.CreateVarList(physicalProjectOp.Outputs);
			VarVec varVec = this.Command.CreateVarVec(varList);
			List<SortKey> list = null;
			if (OpType.Sort == child.Op.OpType)
			{
				SortOp sortOp = (SortOp)child.Op;
				list = OpCopier.Copy(this.Command, sortOp.Keys);
				using (List<SortKey>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SortKey sortKey = enumerator.Current;
						if (!varVec.IsSet(sortKey.Var))
						{
							varList.Add(sortKey.Var);
							varVec.Set(sortKey.Var);
						}
					}
					goto IL_00D4;
				}
			}
			list = new List<SortKey>();
			IL_00D4:
			VarVec keyVars = this.Command.GetExtendedNodeInfo(child).Keys.KeyVars;
			VarVec varVec2 = keyVars.Clone();
			varVec2.Minus(varVec);
			VarVec varVec3 = (varVec2.IsEmpty ? keyVars.Clone() : this.Command.CreateVarVec());
			CollectionInfo collectionInfo = Command.CreateCollectionInfo(collectionVar, physicalProjectOp.ColumnMap.Element, varList, varVec3, list, null);
			collectionInfoList.Add(collectionInfo);
			collectionNodes.Add(child);
			collectionReferences.Set(collectionVar);
		}

		// Token: 0x06004183 RID: 16771 RVA: 0x001315E8 File Offset: 0x0012F7E8
		[SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Data.Entity.Core.Query.PlanCompiler.PlanCompiler.Assert(System.Boolean,System.String)")]
		private Node ProjectOpCase2(Node projectNode)
		{
			ProjectOp projectOp = (ProjectOp)projectNode.Op;
			Node node = projectNode.Child0;
			NestBaseOp nestBaseOp = node.Op as NestBaseOp;
			VarVec varVec = this.Command.CreateVarVec();
			foreach (CollectionInfo collectionInfo in nestBaseOp.CollectionInfo)
			{
				varVec.Set(collectionInfo.CollectionVar);
			}
			VarVec varVec2 = this.Command.CreateVarVec(nestBaseOp.Outputs);
			varVec2.Minus(varVec);
			VarVec varVec3 = this.Command.CreateVarVec(projectOp.Outputs);
			varVec3.Minus(varVec);
			VarVec varVec4 = this.Command.CreateVarVec(projectOp.Outputs);
			varVec4.Minus(varVec3);
			VarVec varVec5 = this.Command.CreateVarVec(varVec);
			varVec5.Minus(varVec4);
			List<CollectionInfo> list;
			List<Node> list2;
			if (varVec5.IsEmpty)
			{
				list = nestBaseOp.CollectionInfo;
				list2 = new List<Node>(node.Children);
			}
			else
			{
				list = new List<CollectionInfo>();
				list2 = new List<Node>();
				list2.Add(node.Child0);
				int num = 1;
				foreach (CollectionInfo collectionInfo2 in nestBaseOp.CollectionInfo)
				{
					if (!varVec5.IsSet(collectionInfo2.CollectionVar))
					{
						list.Add(collectionInfo2);
						list2.Add(node.Children[num]);
					}
					num++;
				}
			}
			VarVec varVec6 = this.Command.CreateVarVec();
			for (int i = 1; i < node.Children.Count; i++)
			{
				varVec6.Or(node.Children[i].GetExtendedNodeInfo(this.Command).ExternalReferences);
			}
			varVec6.And(node.Child0.GetExtendedNodeInfo(this.Command).Definitions);
			VarVec varVec7 = this.Command.CreateVarVec(varVec3);
			varVec7.Or(varVec2);
			varVec7.Or(varVec6);
			List<Node> list3 = new List<Node>(projectNode.Child1.Children.Count);
			foreach (Node node2 in projectNode.Child1.Children)
			{
				VarDefOp varDefOp = (VarDefOp)node2.Op;
				if (varVec7.IsSet(varDefOp.Var))
				{
					list3.Add(node2);
				}
			}
			if (list.Count != 0 && varVec7.IsEmpty)
			{
				PlanCompiler.Assert(list3.Count == 0, "outputs is empty with non-zero count of children?");
				NullOp nullOp = this.Command.CreateNullOp(this.Command.StringType);
				Node node3 = this.Command.CreateNode(nullOp);
				Var var;
				Node node4 = this.Command.CreateVarDefNode(node3, out var);
				list3.Add(node4);
				varVec7.Set(var);
			}
			projectNode.Op = this.Command.CreateProjectOp(this.Command.CreateVarVec(varVec7));
			projectNode.Child1 = this.Command.CreateNode(projectNode.Child1.Op, list3);
			if (list.Count == 0)
			{
				projectNode.Child0 = node.Child0;
				node = projectNode;
			}
			else
			{
				VarVec varVec8 = this.Command.CreateVarVec(projectOp.Outputs);
				for (int j = 1; j < list2.Count; j++)
				{
					varVec8.Or(list2[j].GetNodeInfo(this.Command).ExternalReferences);
				}
				foreach (SortKey sortKey in nestBaseOp.PrefixSortKeys)
				{
					varVec8.Set(sortKey.Var);
				}
				node.Op = this.Command.CreateMultiStreamNestOp(nestBaseOp.PrefixSortKeys, varVec8, list);
				node = this.Command.CreateNode(node.Op, list2);
				projectNode.Child0 = node.Child0;
				node.Child0 = projectNode;
				this.Command.RecomputeNodeInfo(projectNode);
			}
			this.Command.RecomputeNodeInfo(node);
			return node;
		}

		// Token: 0x06004184 RID: 16772 RVA: 0x00131A48 File Offset: 0x0012FC48
		protected override Node VisitSetOp(SetOp op, Node n)
		{
			return this.NestingNotSupported(op, n);
		}

		// Token: 0x06004185 RID: 16773 RVA: 0x00131A54 File Offset: 0x0012FC54
		public override Node Visit(SingleRowOp op, Node n)
		{
			this.VisitChildren(n);
			if (NestPullup.IsNestOpNode(n.Child0))
			{
				n = n.Child0;
				Node node = this.Command.CreateNode(op, n.Child0);
				n.Child0 = node;
				this.Command.RecomputeNodeInfo(n);
			}
			return n;
		}

		// Token: 0x06004186 RID: 16774 RVA: 0x00131AA4 File Offset: 0x0012FCA4
		public override Node Visit(SortOp op, Node n)
		{
			this.VisitChildren(n);
			this.m_varRemapper.RemapNode(n);
			NestBaseOp nestBaseOp = n.Child0.Op as NestBaseOp;
			if (nestBaseOp != null)
			{
				n.Child0.Op = this.GetNestOpWithConsolidatedSortKeys(nestBaseOp, op.Keys);
				return n.Child0;
			}
			return n;
		}

		// Token: 0x06004187 RID: 16775 RVA: 0x00131AF8 File Offset: 0x0012FCF8
		public override Node Visit(ConstrainedSortOp op, Node n)
		{
			this.VisitChildren(n);
			NestBaseOp nestBaseOp = n.Child0.Op as NestBaseOp;
			if (nestBaseOp != null)
			{
				Node child = n.Child0;
				n.Child0 = child.Child0;
				child.Child0 = n;
				child.Op = this.GetNestOpWithConsolidatedSortKeys(nestBaseOp, op.Keys);
				n = child;
			}
			return n;
		}

		// Token: 0x06004188 RID: 16776 RVA: 0x00131B54 File Offset: 0x0012FD54
		[SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Data.Entity.Core.Query.PlanCompiler.PlanCompiler.Assert(System.Boolean,System.String)")]
		[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "SingleStreamNestOp")]
		private NestBaseOp GetNestOpWithConsolidatedSortKeys(NestBaseOp inputNestOp, List<SortKey> sortKeys)
		{
			NestBaseOp nestBaseOp;
			if (inputNestOp.PrefixSortKeys.Count == 0)
			{
				foreach (SortKey sortKey in sortKeys)
				{
					inputNestOp.PrefixSortKeys.Add(Command.CreateSortKey(sortKey.Var, sortKey.AscendingSort, sortKey.Collation));
				}
				nestBaseOp = inputNestOp;
			}
			else
			{
				this.Command.CreateVarVec();
				List<SortKey> list = this.ConsolidateSortKeys(sortKeys, inputNestOp.PrefixSortKeys);
				PlanCompiler.Assert(inputNestOp is MultiStreamNestOp, "Unexpected SingleStreamNestOp?");
				nestBaseOp = this.Command.CreateMultiStreamNestOp(list, inputNestOp.Outputs, inputNestOp.CollectionInfo);
			}
			return nestBaseOp;
		}

		// Token: 0x06004189 RID: 16777 RVA: 0x00131C18 File Offset: 0x0012FE18
		private List<SortKey> ConsolidateSortKeys(List<SortKey> sortKeyList1, List<SortKey> sortKeyList2)
		{
			VarVec varVec = this.Command.CreateVarVec();
			List<SortKey> list = new List<SortKey>();
			foreach (SortKey sortKey in sortKeyList1)
			{
				if (!varVec.IsSet(sortKey.Var))
				{
					varVec.Set(sortKey.Var);
					list.Add(Command.CreateSortKey(sortKey.Var, sortKey.AscendingSort, sortKey.Collation));
				}
			}
			foreach (SortKey sortKey2 in sortKeyList2)
			{
				if (!varVec.IsSet(sortKey2.Var))
				{
					varVec.Set(sortKey2.Var);
					list.Add(Command.CreateSortKey(sortKey2.Var, sortKey2.AscendingSort, sortKey2.Collation));
				}
			}
			return list;
		}

		// Token: 0x0600418A RID: 16778 RVA: 0x00131D18 File Offset: 0x0012FF18
		[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "physicalProject")]
		[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "VarDef")]
		[SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Data.Entity.Core.Query.PlanCompiler.PlanCompiler.Assert(System.Boolean,System.String)")]
		public override Node Visit(UnnestOp op, Node n)
		{
			this.VisitChildren(n);
			TypeHelpers.GetEdmType<CollectionType>(op.Var.Type);
			PlanCompiler.Assert(n.Child0.Op.OpType == OpType.VarDef, "Un-nest without VarDef input?");
			PlanCompiler.Assert(((VarDefOp)n.Child0.Op).Var == op.Var, "Un-nest var not found?");
			PlanCompiler.Assert(n.Child0.HasChild0, "VarDef without input?");
			Node node = n.Child0.Child0;
			if (OpType.Function == node.Op.OpType)
			{
				return n;
			}
			if (OpType.Collect == node.Op.OpType)
			{
				PlanCompiler.Assert(node.HasChild0, "collect without input?");
				node = node.Child0;
				PlanCompiler.Assert(node.Op.OpType == OpType.PhysicalProject, "collect without physicalProject?");
				this.m_definingNodeMap.Add(op.Var, node);
			}
			else
			{
				if (OpType.VarRef != node.Op.OpType)
				{
					throw EntityUtil.InternalError(EntityUtil.InternalErrorCode.InvalidInternalTree, 2, node.Op.OpType);
				}
				Var var = ((VarRefOp)node.Op).Var;
				Node node2;
				bool flag = this.m_definingNodeMap.TryGetValue(var, out node2);
				PlanCompiler.Assert(flag, "Could not find a definition for a referenced collection var");
				node = this.CopyCollectionVarDefinition(node2);
				PlanCompiler.Assert(node.Op.OpType == OpType.PhysicalProject, "driving node is not physicalProject?");
			}
			IEnumerable<Var> outputs = ((PhysicalProjectOp)node.Op).Outputs;
			PlanCompiler.Assert(node.HasChild0, "physicalProject without input?");
			node = node.Child0;
			if (node.Op.OpType == OpType.Sort)
			{
				this.m_foundSortUnderUnnest = true;
			}
			this.UpdateReplacementVarMap(op.Table.Columns, outputs);
			return node;
		}

		// Token: 0x0600418B RID: 16779 RVA: 0x00131ED4 File Offset: 0x001300D4
		private Node CopyCollectionVarDefinition(Node refVarDefiningNode)
		{
			VarMap varMap;
			Dictionary<Var, Node> dictionary;
			Node node = OpCopierTrackingCollectionVars.Copy(this.Command, refVarDefiningNode, out varMap, out dictionary);
			if (dictionary.Count != 0)
			{
				VarMap reverseMap = varMap.GetReverseMap();
				foreach (KeyValuePair<Var, Node> keyValuePair in dictionary)
				{
					Var var = reverseMap[keyValuePair.Key];
					Node node2;
					if (this.m_definingNodeMap.TryGetValue(var, out node2))
					{
						PhysicalProjectOp physicalProjectOp = (PhysicalProjectOp)node2.Op;
						VarList varList = VarRemapper.RemapVarList(this.Command, varMap, physicalProjectOp.Outputs);
						SimpleCollectionColumnMap simpleCollectionColumnMap = (SimpleCollectionColumnMap)ColumnMapCopier.Copy(physicalProjectOp.ColumnMap, varMap);
						PhysicalProjectOp physicalProjectOp2 = this.Command.CreatePhysicalProjectOp(varList, simpleCollectionColumnMap);
						Node node3 = this.Command.CreateNode(physicalProjectOp2, keyValuePair.Value);
						this.m_definingNodeMap.Add(keyValuePair.Key, node3);
					}
				}
			}
			return node;
		}

		// Token: 0x0600418C RID: 16780 RVA: 0x00131FDC File Offset: 0x001301DC
		protected override Node VisitNestOp(NestBaseOp op, Node n)
		{
			this.VisitChildren(n);
			foreach (Node node in n.Children)
			{
				if (NestPullup.IsNestOpNode(node))
				{
					throw new InvalidOperationException(Strings.ADP_InternalProviderError(1002));
				}
			}
			return n;
		}

		// Token: 0x0600418D RID: 16781 RVA: 0x0013205C File Offset: 0x0013025C
		[SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Data.Entity.Core.Query.PlanCompiler.PlanCompiler.Assert(System.Boolean,System.String)")]
		[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "physicalProject")]
		public override Node Visit(PhysicalProjectOp op, Node n)
		{
			PlanCompiler.Assert(n.Children.Count == 1, "multiple inputs to physicalProject?");
			this.VisitChildren(n);
			this.m_varRemapper.RemapNode(n);
			if (n != this.Command.Root || !NestPullup.IsNestOpNode(n.Child0))
			{
				return n;
			}
			Node node = n.Child0;
			Dictionary<Var, ColumnMap> dictionary = new Dictionary<Var, ColumnMap>();
			VarList varList = Command.CreateVarList(op.Outputs.Where<Var>((Var v) => v.VarType == VarType.Parameter));
			SimpleColumnMap[] array;
			node = this.ConvertToSingleStreamNest(node, dictionary, varList, out array);
			SingleStreamNestOp singleStreamNestOp = (SingleStreamNestOp)node.Op;
			Node node2 = this.BuildSortForNestElimination(singleStreamNestOp, node);
			SimpleCollectionColumnMap simpleCollectionColumnMap = (SimpleCollectionColumnMap)ColumnMapTranslator.Translate(((PhysicalProjectOp)n.Op).ColumnMap, dictionary);
			simpleCollectionColumnMap = new SimpleCollectionColumnMap(simpleCollectionColumnMap.Type, simpleCollectionColumnMap.Name, simpleCollectionColumnMap.Element, array, null);
			n.Op = this.Command.CreatePhysicalProjectOp(varList, simpleCollectionColumnMap);
			n.Child0 = node2;
			return n;
		}

		// Token: 0x0600418E RID: 16782 RVA: 0x00132168 File Offset: 0x00130368
		private Node BuildSortForNestElimination(SingleStreamNestOp ssnOp, Node nestNode)
		{
			List<SortKey> list = this.BuildSortKeyList(ssnOp);
			Node node;
			if (list.Count > 0)
			{
				SortOp sortOp = this.Command.CreateSortOp(list);
				node = this.Command.CreateNode(sortOp, nestNode.Child0);
			}
			else
			{
				node = nestNode.Child0;
			}
			return node;
		}

		// Token: 0x0600418F RID: 16783 RVA: 0x001321B0 File Offset: 0x001303B0
		[SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Data.Entity.Core.Query.PlanCompiler.PlanCompiler.Assert(System.Boolean,System.String)")]
		private List<SortKey> BuildSortKeyList(SingleStreamNestOp ssnOp)
		{
			VarVec varVec = this.Command.CreateVarVec();
			List<SortKey> list = new List<SortKey>();
			foreach (SortKey sortKey in ssnOp.PrefixSortKeys)
			{
				if (!varVec.IsSet(sortKey.Var))
				{
					varVec.Set(sortKey.Var);
					list.Add(sortKey);
				}
			}
			foreach (Var var in ssnOp.Keys)
			{
				if (!varVec.IsSet(var))
				{
					varVec.Set(var);
					SortKey sortKey2 = Command.CreateSortKey(var);
					list.Add(sortKey2);
				}
			}
			PlanCompiler.Assert(!varVec.IsSet(ssnOp.Discriminator), "prefix sort on discriminator?");
			list.Add(Command.CreateSortKey(ssnOp.Discriminator));
			foreach (SortKey sortKey3 in ssnOp.PostfixSortKeys)
			{
				if (!varVec.IsSet(sortKey3.Var))
				{
					varVec.Set(sortKey3.Var);
					list.Add(sortKey3);
				}
			}
			return list;
		}

		// Token: 0x06004190 RID: 16784 RVA: 0x00132318 File Offset: 0x00130518
		private Node ConvertToSingleStreamNest(Node nestNode, Dictionary<Var, ColumnMap> varRefReplacementMap, VarList flattenedOutputVarList, out SimpleColumnMap[] parentKeyColumnMaps)
		{
			MultiStreamNestOp multiStreamNestOp = (MultiStreamNestOp)nestNode.Op;
			for (int i = 1; i < nestNode.Children.Count; i++)
			{
				Node node = nestNode.Children[i];
				if (node.Op.OpType == OpType.MultiStreamNest)
				{
					CollectionInfo collectionInfo = multiStreamNestOp.CollectionInfo[i - 1];
					VarList varList = Command.CreateVarList();
					SimpleColumnMap[] array;
					nestNode.Children[i] = this.ConvertToSingleStreamNest(node, varRefReplacementMap, varList, out array);
					ColumnMap columnMap = ColumnMapTranslator.Translate(collectionInfo.ColumnMap, varRefReplacementMap);
					VarVec varVec = this.Command.CreateVarVec(((SingleStreamNestOp)nestNode.Children[i].Op).Keys);
					multiStreamNestOp.CollectionInfo[i - 1] = Command.CreateCollectionInfo(collectionInfo.CollectionVar, columnMap, varList, varVec, collectionInfo.SortKeys, null);
				}
			}
			Node child = nestNode.Child0;
			KeyVec keyVec = this.Command.PullupKeys(child);
			if (keyVec.NoKeys)
			{
				throw new NotSupportedException(Strings.ADP_KeysRequiredForNesting);
			}
			ExtendedNodeInfo extendedNodeInfo = this.Command.GetExtendedNodeInfo(child);
			VarVec definitions = extendedNodeInfo.Definitions;
			VarList varList2 = Command.CreateVarList(definitions);
			VarList varList3;
			List<List<SortKey>> list;
			this.NormalizeNestOpInputs(multiStreamNestOp, nestNode, out varList3, out list);
			Var var;
			List<Dictionary<Var, Var>> list2;
			Node node2 = this.BuildUnionAllSubqueryForNestOp(multiStreamNestOp, nestNode, varList2, varList3, out var, out list2);
			Dictionary<Var, Var> dictionary = list2[0];
			flattenedOutputVarList.AddRange(NestPullup.RemapVars(varList2, dictionary));
			VarVec varVec2 = this.Command.CreateVarVec(flattenedOutputVarList);
			VarVec varVec3 = this.Command.CreateVarVec(varVec2);
			foreach (KeyValuePair<Var, Var> keyValuePair in dictionary)
			{
				if (keyValuePair.Key != keyValuePair.Value)
				{
					varRefReplacementMap[keyValuePair.Key] = new VarRefColumnMap(keyValuePair.Value);
				}
			}
			NestPullup.RemapSortKeys(multiStreamNestOp.PrefixSortKeys, dictionary);
			List<SortKey> list3 = new List<SortKey>();
			List<CollectionInfo> list4 = new List<CollectionInfo>();
			VarRefColumnMap varRefColumnMap = new VarRefColumnMap(var);
			varVec3.Set(var);
			if (!varVec2.IsSet(var))
			{
				flattenedOutputVarList.Add(var);
				varVec2.Set(var);
			}
			VarVec varVec4 = this.RemapVarVec(keyVec.KeyVars, dictionary);
			parentKeyColumnMaps = new SimpleColumnMap[varVec4.Count];
			int num = 0;
			foreach (Var var2 in varVec4)
			{
				parentKeyColumnMaps[num] = new VarRefColumnMap(var2);
				num++;
				if (!varVec2.IsSet(var2))
				{
					flattenedOutputVarList.Add(var2);
					varVec2.Set(var2);
				}
			}
			for (int j = 1; j < nestNode.Children.Count; j++)
			{
				CollectionInfo collectionInfo2 = multiStreamNestOp.CollectionInfo[j - 1];
				List<SortKey> list5 = list[j];
				NestPullup.RemapSortKeys(list5, list2[j]);
				list3.AddRange(list5);
				ColumnMap columnMap2 = ColumnMapTranslator.Translate(collectionInfo2.ColumnMap, list2[j]);
				VarList varList4 = NestPullup.RemapVarList(collectionInfo2.FlattenedElementVars, list2[j]);
				VarVec varVec5 = this.RemapVarVec(collectionInfo2.Keys, list2[j]);
				NestPullup.RemapSortKeys(collectionInfo2.SortKeys, list2[j]);
				CollectionInfo collectionInfo3 = Command.CreateCollectionInfo(collectionInfo2.CollectionVar, columnMap2, varList4, varVec5, collectionInfo2.SortKeys, j);
				list4.Add(collectionInfo3);
				foreach (Var var3 in varList4)
				{
					if (!varVec2.IsSet(var3))
					{
						flattenedOutputVarList.Add(var3);
						varVec2.Set(var3);
					}
				}
				varVec3.Set(collectionInfo2.CollectionVar);
				int num2 = 0;
				SimpleColumnMap[] array2 = new SimpleColumnMap[collectionInfo3.Keys.Count];
				foreach (Var var4 in collectionInfo3.Keys)
				{
					array2[num2] = new VarRefColumnMap(var4);
					num2++;
				}
				DiscriminatedCollectionColumnMap discriminatedCollectionColumnMap = new DiscriminatedCollectionColumnMap(TypeUtils.CreateCollectionType(collectionInfo3.ColumnMap.Type), collectionInfo3.ColumnMap.Name, collectionInfo3.ColumnMap, array2, parentKeyColumnMaps, varRefColumnMap, collectionInfo3.DiscriminatorValue);
				varRefReplacementMap[collectionInfo2.CollectionVar] = discriminatedCollectionColumnMap;
			}
			SingleStreamNestOp singleStreamNestOp = this.Command.CreateSingleStreamNestOp(varVec4, multiStreamNestOp.PrefixSortKeys, list3, varVec3, list4, var);
			return this.Command.CreateNode(singleStreamNestOp, node2);
		}

		// Token: 0x06004191 RID: 16785 RVA: 0x001327E8 File Offset: 0x001309E8
		private void NormalizeNestOpInputs(NestBaseOp nestOp, Node nestNode, out VarList discriminatorVarList, out List<List<SortKey>> sortKeys)
		{
			discriminatorVarList = Command.CreateVarList();
			discriminatorVarList.Add(null);
			sortKeys = new List<List<SortKey>>();
			sortKeys.Add(nestOp.PrefixSortKeys);
			for (int i = 1; i < nestNode.Children.Count; i++)
			{
				Node node = nestNode.Children[i];
				SingleStreamNestOp singleStreamNestOp = node.Op as SingleStreamNestOp;
				if (singleStreamNestOp != null)
				{
					List<SortKey> list = this.BuildSortKeyList(singleStreamNestOp);
					sortKeys.Add(list);
					node = node.Child0;
				}
				else
				{
					SortOp sortOp = node.Op as SortOp;
					if (sortOp != null)
					{
						node = node.Child0;
						sortKeys.Add(sortOp.Keys);
					}
					else
					{
						sortKeys.Add(new List<SortKey>());
					}
				}
				VarList flattenedElementVars = nestOp.CollectionInfo[i - 1].FlattenedElementVars;
				foreach (SortKey sortKey in sortKeys[i])
				{
					if (!flattenedElementVars.Contains(sortKey.Var))
					{
						flattenedElementVars.Add(sortKey.Var);
					}
				}
				Var var;
				Node node2 = this.AugmentNodeWithInternalIntegerConstant(node, i, out var);
				nestNode.Children[i] = node2;
				discriminatorVarList.Add(var);
			}
		}

		// Token: 0x06004192 RID: 16786 RVA: 0x00132974 File Offset: 0x00130B74
		private Node AugmentNodeWithInternalIntegerConstant(Node input, int value, out Var internalConstantVar)
		{
			return this.AugmentNodeWithConstant(input, () => this.Command.CreateInternalConstantOp(this.Command.IntegerType, value), out internalConstantVar);
		}

		// Token: 0x06004193 RID: 16787 RVA: 0x001329AC File Offset: 0x00130BAC
		private Node AugmentNodeWithConstant(Node input, Func<ConstantBaseOp> createOp, out Var constantVar)
		{
			ConstantBaseOp constantBaseOp = createOp();
			Node node = this.Command.CreateNode(constantBaseOp);
			Node node2 = this.Command.CreateVarDefListNode(node, out constantVar);
			ExtendedNodeInfo extendedNodeInfo = this.Command.GetExtendedNodeInfo(input);
			VarVec varVec = this.Command.CreateVarVec(extendedNodeInfo.Definitions);
			varVec.Set(constantVar);
			ProjectOp projectOp = this.Command.CreateProjectOp(varVec);
			return this.Command.CreateNode(projectOp, input, node2);
		}

		// Token: 0x06004194 RID: 16788 RVA: 0x00132A28 File Offset: 0x00130C28
		private Node BuildUnionAllSubqueryForNestOp(NestBaseOp nestOp, Node nestNode, VarList drivingNodeVars, VarList discriminatorVarList, out Var discriminatorVar, out List<Dictionary<Var, Var>> varMapList)
		{
			Node child = nestNode.Child0;
			Node node = null;
			VarList varList = null;
			for (int i = 1; i < nestNode.Children.Count; i++)
			{
				VarList varList2;
				Node node2;
				VarList varList3;
				Op op;
				if (i > 1)
				{
					node2 = OpCopier.Copy(this.Command, child, drivingNodeVars, out varList2);
					VarRemapper varRemapper = new VarRemapper(this.Command);
					for (int j = 0; j < drivingNodeVars.Count; j++)
					{
						varRemapper.AddMapping(drivingNodeVars[j], varList2[j]);
					}
					varRemapper.RemapSubtree(nestNode.Children[i]);
					varList3 = varRemapper.RemapVarList(nestOp.CollectionInfo[i - 1].FlattenedElementVars);
					op = this.Command.CreateCrossApplyOp();
				}
				else
				{
					node2 = child;
					varList2 = drivingNodeVars;
					varList3 = nestOp.CollectionInfo[i - 1].FlattenedElementVars;
					op = this.Command.CreateOuterApplyOp();
				}
				Node node3 = this.Command.CreateNode(op, node2, nestNode.Children[i]);
				List<Node> list = new List<Node>();
				VarList varList4 = Command.CreateVarList();
				varList4.Add(discriminatorVarList[i]);
				varList4.AddRange(varList2);
				for (int k = 1; k < nestNode.Children.Count; k++)
				{
					CollectionInfo collectionInfo = nestOp.CollectionInfo[k - 1];
					if (i == k)
					{
						varList4.AddRange(varList3);
					}
					else
					{
						foreach (Var var in collectionInfo.FlattenedElementVars)
						{
							NullOp nullOp = this.Command.CreateNullOp(var.Type);
							Node node4 = this.Command.CreateNode(nullOp);
							Var var2;
							Node node5 = this.Command.CreateVarDefNode(node4, out var2);
							list.Add(node5);
							varList4.Add(var2);
						}
					}
				}
				Node node6 = this.Command.CreateNode(this.Command.CreateVarDefListOp(), list);
				VarVec varVec = this.Command.CreateVarVec(varList4);
				ProjectOp projectOp = this.Command.CreateProjectOp(varVec);
				Node node7 = this.Command.CreateNode(projectOp, node3, node6);
				if (node == null)
				{
					node = node7;
					varList = varList4;
				}
				else
				{
					VarMap varMap = new VarMap();
					VarMap varMap2 = new VarMap();
					for (int l = 0; l < varList.Count; l++)
					{
						Var var3 = this.Command.CreateSetOpVar(varList[l].Type);
						varMap.Add(var3, varList[l]);
						varMap2.Add(var3, varList4[l]);
					}
					UnionAllOp unionAllOp = this.Command.CreateUnionAllOp(varMap, varMap2);
					node = this.Command.CreateNode(unionAllOp, node, node7);
					varList = NestPullup.GetUnionOutputs(unionAllOp, varList);
				}
			}
			varMapList = new List<Dictionary<Var, Var>>();
			IEnumerator<Var> enumerator2 = varList.GetEnumerator();
			if (!enumerator2.MoveNext())
			{
				throw EntityUtil.InternalError(EntityUtil.InternalErrorCode.ColumnCountMismatch, 4, null);
			}
			discriminatorVar = enumerator2.Current;
			for (int m = 0; m < nestNode.Children.Count; m++)
			{
				Dictionary<Var, Var> dictionary = new Dictionary<Var, Var>();
				VarList varList5 = ((m == 0) ? drivingNodeVars : nestOp.CollectionInfo[m - 1].FlattenedElementVars);
				foreach (Var var4 in varList5)
				{
					if (!enumerator2.MoveNext())
					{
						throw EntityUtil.InternalError(EntityUtil.InternalErrorCode.ColumnCountMismatch, 5, null);
					}
					dictionary[var4] = enumerator2.Current;
				}
				varMapList.Add(dictionary);
			}
			if (enumerator2.MoveNext())
			{
				throw EntityUtil.InternalError(EntityUtil.InternalErrorCode.ColumnCountMismatch, 6, null);
			}
			return node;
		}

		// Token: 0x06004195 RID: 16789 RVA: 0x00132E00 File Offset: 0x00131000
		private static VarList GetUnionOutputs(UnionAllOp unionOp, VarList leftVars)
		{
			VarMap varMap = unionOp.VarMap[0];
			Dictionary<Var, Var> reverseMap = varMap.GetReverseMap();
			VarList varList = Command.CreateVarList();
			foreach (Var var in leftVars)
			{
				Var var2 = reverseMap[var];
				varList.Add(var2);
			}
			return varList;
		}

		// Token: 0x04001858 RID: 6232
		private readonly PlanCompiler m_compilerState;

		// Token: 0x04001859 RID: 6233
		private readonly Dictionary<Var, Node> m_definingNodeMap = new Dictionary<Var, Node>();

		// Token: 0x0400185A RID: 6234
		private readonly VarRemapper m_varRemapper;

		// Token: 0x0400185B RID: 6235
		private readonly Dictionary<Var, Var> m_varRefMap = new Dictionary<Var, Var>();

		// Token: 0x0400185C RID: 6236
		private bool m_foundSortUnderUnnest;
	}
}
