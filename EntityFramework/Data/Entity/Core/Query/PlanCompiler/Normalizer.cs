using System;
using System.Data.Entity.Core.Common;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Core.Query.InternalTrees;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Core.Query.PlanCompiler
{
	// Token: 0x02000688 RID: 1672
	internal class Normalizer : SubqueryTrackingVisitor
	{
		// Token: 0x060041F2 RID: 16882 RVA: 0x001371C5 File Offset: 0x001353C5
		private Normalizer(PlanCompiler planCompilerState)
			: base(planCompilerState)
		{
		}

		// Token: 0x060041F3 RID: 16883 RVA: 0x001371D0 File Offset: 0x001353D0
		internal static void Process(PlanCompiler planCompilerState)
		{
			Normalizer normalizer = new Normalizer(planCompilerState);
			normalizer.Process();
		}

		// Token: 0x060041F4 RID: 16884 RVA: 0x001371EA File Offset: 0x001353EA
		private void Process()
		{
			base.m_command.Root = base.VisitNode(base.m_command.Root);
		}

		// Token: 0x060041F5 RID: 16885 RVA: 0x00137208 File Offset: 0x00135408
		public override Node Visit(ExistsOp op, Node n)
		{
			this.VisitChildren(n);
			n.Child0 = this.BuildDummyProjectForExists(n.Child0);
			return n;
		}

		// Token: 0x060041F6 RID: 16886 RVA: 0x00137224 File Offset: 0x00135424
		private Node BuildDummyProjectForExists(Node child)
		{
			Var var;
			return base.m_command.BuildProject(child, base.m_command.CreateNode(base.m_command.CreateInternalConstantOp(base.m_command.IntegerType, 1)), out var);
		}

		// Token: 0x060041F7 RID: 16887 RVA: 0x00137268 File Offset: 0x00135468
		[SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Data.Entity.Core.Query.PlanCompiler.PlanCompiler.Assert(System.Boolean,System.String)")]
		private Node BuildUnnest(Node collectionNode)
		{
			PlanCompiler.Assert(collectionNode.Op.IsScalarOp, "non-scalar usage of Un-nest?");
			PlanCompiler.Assert(TypeSemantics.IsCollectionType(collectionNode.Op.Type), "non-collection usage for Un-nest?");
			Var var;
			Node node = base.m_command.CreateVarDefNode(collectionNode, out var);
			UnnestOp unnestOp = base.m_command.CreateUnnestOp(var);
			return base.m_command.CreateNode(unnestOp, node);
		}

		// Token: 0x060041F8 RID: 16888 RVA: 0x001372D0 File Offset: 0x001354D0
		[SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Data.Entity.Core.Query.PlanCompiler.PlanCompiler.Assert(System.Boolean,System.String)")]
		private Node VisitCollectionFunction(FunctionOp op, Node n)
		{
			PlanCompiler.Assert(TypeSemantics.IsCollectionType(op.Type), "non-TVF function?");
			Node node = this.BuildUnnest(n);
			UnnestOp unnestOp = node.Op as UnnestOp;
			PhysicalProjectOp physicalProjectOp = base.m_command.CreatePhysicalProjectOp(unnestOp.Table.Columns[0]);
			Node node2 = base.m_command.CreateNode(physicalProjectOp, node);
			CollectOp collectOp = base.m_command.CreateCollectOp(n.Op.Type);
			return base.m_command.CreateNode(collectOp, node2);
		}

		// Token: 0x060041F9 RID: 16889 RVA: 0x0013735C File Offset: 0x0013555C
		private Node VisitCollectionAggregateFunction(FunctionOp op, Node n)
		{
			TypeUsage typeUsage = null;
			Node node = n.Child0;
			if (OpType.SoftCast == node.Op.OpType)
			{
				typeUsage = TypeHelpers.GetEdmType<CollectionType>(node.Op.Type).TypeUsage;
				node = node.Child0;
				while (OpType.SoftCast == node.Op.OpType)
				{
					node = node.Child0;
				}
			}
			Node node2 = this.BuildUnnest(node);
			UnnestOp unnestOp = node2.Op as UnnestOp;
			Var var = unnestOp.Table.Columns[0];
			AggregateOp aggregateOp = base.m_command.CreateAggregateOp(op.Function, false);
			VarRefOp varRefOp = base.m_command.CreateVarRefOp(var);
			Node node3 = base.m_command.CreateNode(varRefOp);
			if (typeUsage != null)
			{
				node3 = base.m_command.CreateNode(base.m_command.CreateSoftCastOp(typeUsage), node3);
			}
			Node node4 = base.m_command.CreateNode(aggregateOp, node3);
			VarVec varVec = base.m_command.CreateVarVec();
			Node node5 = base.m_command.CreateNode(base.m_command.CreateVarDefListOp());
			VarVec varVec2 = base.m_command.CreateVarVec();
			Var var2;
			Node node6 = base.m_command.CreateVarDefListNode(node4, out var2);
			varVec2.Set(var2);
			GroupByOp groupByOp = base.m_command.CreateGroupByOp(varVec, varVec2);
			Node node7 = base.m_command.CreateNode(groupByOp, node2, node5, node6);
			return base.AddSubqueryToParentRelOp(var2, node7);
		}

		// Token: 0x060041FA RID: 16890 RVA: 0x001374C0 File Offset: 0x001356C0
		[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "functionOp")]
		[SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Data.Entity.Core.Query.PlanCompiler.PlanCompiler.Assert(System.Boolean,System.String)")]
		public override Node Visit(FunctionOp op, Node n)
		{
			this.VisitScalarOpDefault(op, n);
			Node node;
			if (TypeSemantics.IsCollectionType(op.Type))
			{
				node = this.VisitCollectionFunction(op, n);
			}
			else if (PlanCompilerUtil.IsCollectionAggregateFunction(op, n))
			{
				node = this.VisitCollectionAggregateFunction(op, n);
			}
			else
			{
				node = n;
			}
			PlanCompiler.Assert(node != null, "failure to construct a functionOp?");
			return node;
		}

		// Token: 0x060041FB RID: 16891 RVA: 0x00137518 File Offset: 0x00135718
		protected override Node VisitJoinOp(JoinBaseOp op, Node n)
		{
			if (base.ProcessJoinOp(n))
			{
				n.Child2.Child0 = this.BuildDummyProjectForExists(n.Child2.Child0);
			}
			return n;
		}
	}
}
