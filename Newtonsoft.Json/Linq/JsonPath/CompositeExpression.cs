using System;
using System.Collections.Generic;

namespace Newtonsoft.Json.Linq.JsonPath
{
	// Token: 0x020000CA RID: 202
	internal class CompositeExpression : QueryExpression
	{
		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000BBE RID: 3006 RVA: 0x0002F52E File Offset: 0x0002D72E
		// (set) Token: 0x06000BBF RID: 3007 RVA: 0x0002F536 File Offset: 0x0002D736
		public List<QueryExpression> Expressions { get; set; }

		// Token: 0x06000BC0 RID: 3008 RVA: 0x0002F53F File Offset: 0x0002D73F
		public CompositeExpression()
		{
			this.Expressions = new List<QueryExpression>();
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x0002F554 File Offset: 0x0002D754
		public override bool IsMatch(JToken root, JToken t)
		{
			QueryOperator @operator = base.Operator;
			if (@operator == QueryOperator.And)
			{
				using (List<QueryExpression>.Enumerator enumerator = this.Expressions.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (!enumerator.Current.IsMatch(root, t))
						{
							return false;
						}
					}
				}
				return true;
			}
			if (@operator != QueryOperator.Or)
			{
				throw new ArgumentOutOfRangeException();
			}
			using (List<QueryExpression>.Enumerator enumerator = this.Expressions.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.IsMatch(root, t))
					{
						return true;
					}
				}
			}
			return false;
		}
	}
}
