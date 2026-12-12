using System;
using System.CodeDom;
using System.Collections;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x020001E2 RID: 482
	internal sealed class ExpressionTable
	{
		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06001221 RID: 4641 RVA: 0x00067D04 File Offset: 0x00065F04
		private Hashtable Expressions
		{
			get
			{
				if (this._expressions == null)
				{
					this._expressions = new Hashtable(new ExpressionTable.ReferenceComparer());
				}
				return this._expressions;
			}
		}

		// Token: 0x06001222 RID: 4642 RVA: 0x00067D24 File Offset: 0x00065F24
		internal void SetExpression(object value, CodeExpression expression, bool isPreset)
		{
			this.Expressions[value] = new ExpressionTable.ExpressionInfo(expression, isPreset);
		}

		// Token: 0x06001223 RID: 4643 RVA: 0x00067D3C File Offset: 0x00065F3C
		internal CodeExpression GetExpression(object value)
		{
			CodeExpression codeExpression = null;
			ExpressionTable.ExpressionInfo expressionInfo = this.Expressions[value] as ExpressionTable.ExpressionInfo;
			if (expressionInfo != null)
			{
				codeExpression = expressionInfo.Expression;
			}
			return codeExpression;
		}

		// Token: 0x06001224 RID: 4644 RVA: 0x00067D68 File Offset: 0x00065F68
		internal bool ContainsPresetExpression(object value)
		{
			ExpressionTable.ExpressionInfo expressionInfo = this.Expressions[value] as ExpressionTable.ExpressionInfo;
			return expressionInfo != null && expressionInfo.IsPreset;
		}

		// Token: 0x040009F8 RID: 2552
		private Hashtable _expressions;

		// Token: 0x020004A7 RID: 1191
		private class ExpressionInfo
		{
			// Token: 0x06002BAB RID: 11179 RVA: 0x00104B30 File Offset: 0x00102D30
			internal ExpressionInfo(CodeExpression expression, bool isPreset)
			{
				this._expression = expression;
				this._isPreset = isPreset;
			}

			// Token: 0x1700093B RID: 2363
			// (get) Token: 0x06002BAC RID: 11180 RVA: 0x00104B46 File Offset: 0x00102D46
			internal CodeExpression Expression
			{
				get
				{
					return this._expression;
				}
			}

			// Token: 0x1700093C RID: 2364
			// (get) Token: 0x06002BAD RID: 11181 RVA: 0x00104B4E File Offset: 0x00102D4E
			internal bool IsPreset
			{
				get
				{
					return this._isPreset;
				}
			}

			// Token: 0x04001E51 RID: 7761
			private CodeExpression _expression;

			// Token: 0x04001E52 RID: 7762
			private bool _isPreset;
		}

		// Token: 0x020004A8 RID: 1192
		private class ReferenceComparer : IEqualityComparer
		{
			// Token: 0x06002BAE RID: 11182 RVA: 0x000EBFBB File Offset: 0x000EA1BB
			bool IEqualityComparer.Equals(object x, object y)
			{
				return x == y;
			}

			// Token: 0x06002BAF RID: 11183 RVA: 0x000B8FE3 File Offset: 0x000B71E3
			int IEqualityComparer.GetHashCode(object x)
			{
				if (x != null)
				{
					return x.GetHashCode();
				}
				return 0;
			}
		}
	}
}
