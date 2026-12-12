using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace Hangfire.Common.ExpressionUtil
{
	// Token: 0x02000101 RID: 257
	[ExcludeFromCodeCoverage]
	internal sealed class FingerprintingExpressionVisitor : ExpressionVisitor
	{
		// Token: 0x060006AC RID: 1708 RVA: 0x000169C4 File Offset: 0x00014BC4
		private FingerprintingExpressionVisitor()
		{
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x000169F0 File Offset: 0x00014BF0
		private T GiveUp<T>(T node)
		{
			this._gaveUp = true;
			return node;
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x000169FC File Offset: 0x00014BFC
		public static ExpressionFingerprintChain GetFingerprintChain(Expression expr, out List<object> capturedConstants)
		{
			FingerprintingExpressionVisitor fingerprintingExpressionVisitor = new FingerprintingExpressionVisitor();
			fingerprintingExpressionVisitor.Visit(expr);
			if (fingerprintingExpressionVisitor._gaveUp)
			{
				capturedConstants = null;
				return null;
			}
			capturedConstants = fingerprintingExpressionVisitor._seenConstants;
			return fingerprintingExpressionVisitor._currentChain;
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x00016A3C File Offset: 0x00014C3C
		public override Expression Visit(Expression node)
		{
			if (node == null)
			{
				this._currentChain.Elements.Add(null);
				return null;
			}
			return base.Visit(node);
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x00016A60 File Offset: 0x00014C60
		protected override Expression VisitBinary(BinaryExpression node)
		{
			if (this._gaveUp)
			{
				return node;
			}
			this._currentChain.Elements.Add(new BinaryExpressionFingerprint(node.NodeType, node.Type, node.Method));
			return base.VisitBinary(node);
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x00016AAC File Offset: 0x00014CAC
		protected override Expression VisitBlock(BlockExpression node)
		{
			return this.GiveUp<BlockExpression>(node);
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x00016AB8 File Offset: 0x00014CB8
		protected override CatchBlock VisitCatchBlock(CatchBlock node)
		{
			return this.GiveUp<CatchBlock>(node);
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x00016AC4 File Offset: 0x00014CC4
		protected override Expression VisitConditional(ConditionalExpression node)
		{
			if (this._gaveUp)
			{
				return node;
			}
			this._currentChain.Elements.Add(new ConditionalExpressionFingerprint(node.NodeType, node.Type));
			return base.VisitConditional(node);
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x00016B0C File Offset: 0x00014D0C
		protected override Expression VisitConstant(ConstantExpression node)
		{
			if (this._gaveUp)
			{
				return node;
			}
			this._seenConstants.Add(node.Value);
			this._currentChain.Elements.Add(new ConstantExpressionFingerprint(node.NodeType, node.Type));
			return base.VisitConstant(node);
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x00016B64 File Offset: 0x00014D64
		protected override Expression VisitDebugInfo(DebugInfoExpression node)
		{
			return this.GiveUp<DebugInfoExpression>(node);
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x00016B70 File Offset: 0x00014D70
		protected override Expression VisitDefault(DefaultExpression node)
		{
			if (this._gaveUp)
			{
				return node;
			}
			this._currentChain.Elements.Add(new DefaultExpressionFingerprint(node.NodeType, node.Type));
			return base.VisitDefault(node);
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x00016BB8 File Offset: 0x00014DB8
		protected override Expression VisitDynamic(DynamicExpression node)
		{
			return this.GiveUp<DynamicExpression>(node);
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x00016BC4 File Offset: 0x00014DC4
		protected override ElementInit VisitElementInit(ElementInit node)
		{
			return this.GiveUp<ElementInit>(node);
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x00016BD0 File Offset: 0x00014DD0
		protected override Expression VisitExtension(Expression node)
		{
			return this.GiveUp<Expression>(node);
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x00016BDC File Offset: 0x00014DDC
		protected override Expression VisitGoto(GotoExpression node)
		{
			return this.GiveUp<GotoExpression>(node);
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x00016BE8 File Offset: 0x00014DE8
		protected override Expression VisitIndex(IndexExpression node)
		{
			if (this._gaveUp)
			{
				return node;
			}
			this._currentChain.Elements.Add(new IndexExpressionFingerprint(node.NodeType, node.Type, node.Indexer));
			return base.VisitIndex(node);
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x00016C34 File Offset: 0x00014E34
		protected override Expression VisitInvocation(InvocationExpression node)
		{
			return this.GiveUp<InvocationExpression>(node);
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x00016C40 File Offset: 0x00014E40
		protected override Expression VisitLabel(LabelExpression node)
		{
			return this.GiveUp<LabelExpression>(node);
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x00016C4C File Offset: 0x00014E4C
		protected override LabelTarget VisitLabelTarget(LabelTarget node)
		{
			return this.GiveUp<LabelTarget>(node);
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x00016C58 File Offset: 0x00014E58
		protected override Expression VisitLambda<T>(Expression<T> node)
		{
			if (this._gaveUp)
			{
				return node;
			}
			this._currentChain.Elements.Add(new LambdaExpressionFingerprint(node.NodeType, node.Type));
			return base.VisitLambda<T>(node);
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x00016CA0 File Offset: 0x00014EA0
		protected override Expression VisitListInit(ListInitExpression node)
		{
			return this.GiveUp<ListInitExpression>(node);
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x00016CAC File Offset: 0x00014EAC
		protected override Expression VisitLoop(LoopExpression node)
		{
			return this.GiveUp<LoopExpression>(node);
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x00016CB8 File Offset: 0x00014EB8
		protected override Expression VisitMember(MemberExpression node)
		{
			if (this._gaveUp)
			{
				return node;
			}
			this._currentChain.Elements.Add(new MemberExpressionFingerprint(node.NodeType, node.Type, node.Member));
			return base.VisitMember(node);
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x00016D04 File Offset: 0x00014F04
		protected override MemberAssignment VisitMemberAssignment(MemberAssignment node)
		{
			return this.GiveUp<MemberAssignment>(node);
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x00016D10 File Offset: 0x00014F10
		protected override MemberBinding VisitMemberBinding(MemberBinding node)
		{
			return this.GiveUp<MemberBinding>(node);
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x00016D1C File Offset: 0x00014F1C
		protected override Expression VisitMemberInit(MemberInitExpression node)
		{
			return this.GiveUp<MemberInitExpression>(node);
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x00016D28 File Offset: 0x00014F28
		protected override MemberListBinding VisitMemberListBinding(MemberListBinding node)
		{
			return this.GiveUp<MemberListBinding>(node);
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x00016D34 File Offset: 0x00014F34
		protected override MemberMemberBinding VisitMemberMemberBinding(MemberMemberBinding node)
		{
			return this.GiveUp<MemberMemberBinding>(node);
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x00016D40 File Offset: 0x00014F40
		protected override Expression VisitMethodCall(MethodCallExpression node)
		{
			if (this._gaveUp)
			{
				return node;
			}
			this._currentChain.Elements.Add(new MethodCallExpressionFingerprint(node.NodeType, node.Type, node.Method));
			return base.VisitMethodCall(node);
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00016D8C File Offset: 0x00014F8C
		protected override Expression VisitNew(NewExpression node)
		{
			return this.GiveUp<NewExpression>(node);
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x00016D98 File Offset: 0x00014F98
		protected override Expression VisitNewArray(NewArrayExpression node)
		{
			return this.GiveUp<NewArrayExpression>(node);
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x00016DA4 File Offset: 0x00014FA4
		protected override Expression VisitParameter(ParameterExpression node)
		{
			if (this._gaveUp)
			{
				return node;
			}
			int num = this._seenParameters.IndexOf(node);
			if (num < 0)
			{
				num = this._seenParameters.Count;
				this._seenParameters.Add(node);
			}
			this._currentChain.Elements.Add(new ParameterExpressionFingerprint(node.NodeType, node.Type, num));
			return base.VisitParameter(node);
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x00016E18 File Offset: 0x00015018
		protected override Expression VisitRuntimeVariables(RuntimeVariablesExpression node)
		{
			return this.GiveUp<RuntimeVariablesExpression>(node);
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x00016E24 File Offset: 0x00015024
		protected override Expression VisitSwitch(SwitchExpression node)
		{
			return this.GiveUp<SwitchExpression>(node);
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00016E30 File Offset: 0x00015030
		protected override SwitchCase VisitSwitchCase(SwitchCase node)
		{
			return this.GiveUp<SwitchCase>(node);
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x00016E3C File Offset: 0x0001503C
		protected override Expression VisitTry(TryExpression node)
		{
			return this.GiveUp<TryExpression>(node);
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x00016E48 File Offset: 0x00015048
		protected override Expression VisitTypeBinary(TypeBinaryExpression node)
		{
			if (this._gaveUp)
			{
				return node;
			}
			this._currentChain.Elements.Add(new TypeBinaryExpressionFingerprint(node.NodeType, node.Type, node.TypeOperand));
			return base.VisitTypeBinary(node);
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x00016E94 File Offset: 0x00015094
		protected override Expression VisitUnary(UnaryExpression node)
		{
			if (this._gaveUp)
			{
				return node;
			}
			this._currentChain.Elements.Add(new UnaryExpressionFingerprint(node.NodeType, node.Type, node.Method));
			return base.VisitUnary(node);
		}

		// Token: 0x04000219 RID: 537
		private readonly List<object> _seenConstants = new List<object>();

		// Token: 0x0400021A RID: 538
		private readonly List<ParameterExpression> _seenParameters = new List<ParameterExpression>();

		// Token: 0x0400021B RID: 539
		private readonly ExpressionFingerprintChain _currentChain = new ExpressionFingerprintChain();

		// Token: 0x0400021C RID: 540
		private bool _gaveUp;
	}
}
