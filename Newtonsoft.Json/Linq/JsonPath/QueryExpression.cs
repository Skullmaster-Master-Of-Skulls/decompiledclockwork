using System;

namespace Newtonsoft.Json.Linq.JsonPath
{
	// Token: 0x020000C9 RID: 201
	internal abstract class QueryExpression
	{
		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000BBA RID: 3002 RVA: 0x0002F515 File Offset: 0x0002D715
		// (set) Token: 0x06000BBB RID: 3003 RVA: 0x0002F51D File Offset: 0x0002D71D
		public QueryOperator Operator { get; set; }

		// Token: 0x06000BBC RID: 3004
		public abstract bool IsMatch(JToken root, JToken t);
	}
}
