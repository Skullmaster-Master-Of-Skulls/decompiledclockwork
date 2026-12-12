using System;
using System.Collections.Generic;

namespace Oracle.SqlAndPlsqlParser.RuleProcessors
{
	// Token: 0x0200031C RID: 796
	internal static class OracleMbEarleyRuleMultiProcessor
	{
		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06001D28 RID: 7464 RVA: 0x0011E7E8 File Offset: 0x0011C9E8
		// (remove) Token: 0x06001D29 RID: 7465 RVA: 0x0011E81C File Offset: 0x0011CA1C
		public static event OracleMbEarleyRuleMultiProcessorPrePostProcessingDelegate Preprocess;

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06001D2A RID: 7466 RVA: 0x0011E850 File Offset: 0x0011CA50
		// (remove) Token: 0x06001D2B RID: 7467 RVA: 0x0011E884 File Offset: 0x0011CA84
		public static event OracleMbEarleyRuleMultiProcessorPrePostProcessingDelegate Postprocess;

		// Token: 0x06001D2D RID: 7469 RVA: 0x0011E8BC File Offset: 0x0011CABC
		public static object ProcessNodeRules(ParseNode pn, int startRuleIndex, int endRuleIndex, OracleMbEarleyParserMultiContext ctx)
		{
			if (OracleMbEarleyRuleMultiProcessor.Preprocess != null)
			{
				OracleMbEarleyRuleMultiProcessor.Preprocess(pn, ctx);
			}
			if (pn == null || pn.m_vRulesUsed == null)
			{
				return null;
			}
			object obj = null;
			Dictionary<int, List<OracleMbEarleyRuleMultiProcessorToken>> ruleProcessors = ctx.RuleProcessorTable.RuleProcessors;
			if (endRuleIndex == -1)
			{
				endRuleIndex = pn.m_vRulesUsed.Count;
			}
			bool flag = pn != ctx.CurrentParseNode;
			ParseNode parseNode = null;
			int num = 0;
			if (flag)
			{
				parseNode = ctx.CurrentParseNode;
				num = ctx.CurrentRuleIndex;
				ctx.CurrentParseNode = pn;
			}
			for (int i = startRuleIndex; i < endRuleIndex; i++)
			{
				ctx.CurrentRuleIndex = i;
				int num2 = pn.m_vRulesUsed[i];
				List<OracleMbEarleyRuleMultiProcessorToken> list;
				if (ruleProcessors.TryGetValue(num2, out list))
				{
					foreach (OracleMbEarleyRuleMultiProcessorToken oracleMbEarleyRuleMultiProcessorToken in list)
					{
						obj = oracleMbEarleyRuleMultiProcessorToken.m_vMultiProcessor(ctx, oracleMbEarleyRuleMultiProcessorToken.m_vRuleMatchPosition);
					}
				}
				i = ctx.CurrentRuleIndex;
			}
			if (flag)
			{
				ctx.CurrentRuleIndex = num;
				ctx.CurrentParseNode = parseNode;
			}
			else
			{
				ctx.CurrentRuleIndex = endRuleIndex;
			}
			if (OracleMbEarleyRuleMultiProcessor.Postprocess != null)
			{
				OracleMbEarleyRuleMultiProcessor.Postprocess(pn, ctx);
			}
			return obj;
		}

		// Token: 0x06001D2E RID: 7470 RVA: 0x0011E9F0 File Offset: 0x0011CBF0
		public static object TraverseAndProcessNodeSubtreeRules(ParseNode pn, OracleMbEarleyParserMultiContext ctx, Dictionary<int, List<OracleMbEarleyRuleMultiProcessorToken>> rpd)
		{
			if (pn == null)
			{
				return null;
			}
			bool flag = false;
			object obj = null;
			if (pn.m_vRulesUsed != null)
			{
				foreach (int num in pn.m_vRulesUsed)
				{
					if (rpd.ContainsKey(num))
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				ParseNode currentParseNode = ctx.CurrentParseNode;
				int currentRuleIndex = ctx.CurrentRuleIndex;
				ctx.CurrentParseNode = pn;
				ctx.CurrentRuleIndex = 0;
				obj = OracleMbEarleyRuleMultiProcessor.ProcessNodeRules(pn, 0, -1, ctx);
				ctx.CurrentRuleIndex = currentRuleIndex;
				ctx.CurrentParseNode = currentParseNode;
			}
			else
			{
				List<ParseNode> list = pn.Children();
				if (list == null)
				{
					return null;
				}
				foreach (ParseNode parseNode in list)
				{
					obj = OracleMbEarleyRuleMultiProcessor.TraverseAndProcessNodeSubtreeRules(parseNode, ctx, rpd);
				}
			}
			return obj;
		}

		// Token: 0x06001D2F RID: 7471 RVA: 0x0011EAE8 File Offset: 0x0011CCE8
		public static object ProcessSubtreeRules(ParseNode pn, int startRuleIndex, int endRuleIndex, OracleMbEarleyParserMultiContext ctx)
		{
			if (pn == null || pn.m_vRulesUsed == null)
			{
				return null;
			}
			object obj = null;
			Dictionary<int, List<OracleMbEarleyRuleMultiProcessorToken>> ruleProcessors = ctx.RuleProcessorTable.RuleProcessors;
			if (endRuleIndex == -1)
			{
				endRuleIndex = pn.m_vRulesUsed.Count;
			}
			bool flag = pn != ctx.CurrentParseNode;
			ParseNode parseNode = null;
			int num = 0;
			if (flag)
			{
				parseNode = ctx.CurrentParseNode;
				num = ctx.CurrentRuleIndex;
				ctx.CurrentParseNode = pn;
			}
			Queue<ParseNode> queue = new Queue<ParseNode>();
			queue.Enqueue(pn);
			int num2 = startRuleIndex;
			int num3 = endRuleIndex;
			while (queue.Count > 0)
			{
				ParseNode parseNode2 = queue.Dequeue();
				ctx.CurrentParseNode = parseNode2;
				if (num3 == -1)
				{
					num3 = parseNode2.m_vRulesUsed.Count;
				}
				bool flag2 = false;
				ctx.CurrentRuleIndex = num2;
				while (ctx.CurrentRuleIndex < num3)
				{
					int num4 = parseNode2.m_vRulesUsed[ctx.CurrentRuleIndex];
					List<OracleMbEarleyRuleMultiProcessorToken> list;
					if (ruleProcessors.TryGetValue(num4, out list))
					{
						flag2 = true;
						foreach (OracleMbEarleyRuleMultiProcessorToken oracleMbEarleyRuleMultiProcessorToken in list)
						{
							obj = oracleMbEarleyRuleMultiProcessorToken.m_vMultiProcessor(ctx, oracleMbEarleyRuleMultiProcessorToken.m_vRuleMatchPosition);
						}
					}
					ctx.CurrentRuleIndex++;
				}
				if (!flag2)
				{
					foreach (ParseNode parseNode3 in parseNode2.Children())
					{
						if (parseNode3.m_vRulesUsed != null)
						{
							queue.Enqueue(parseNode3);
						}
					}
				}
				num2 = 0;
				num3 = -1;
			}
			if (flag)
			{
				ctx.CurrentRuleIndex = num;
				ctx.CurrentParseNode = parseNode;
			}
			else
			{
				ctx.CurrentRuleIndex = endRuleIndex;
			}
			return obj;
		}
	}
}
