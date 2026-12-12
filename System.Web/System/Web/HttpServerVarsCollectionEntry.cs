using System;

namespace System.Web
{
	// Token: 0x020000BB RID: 187
	internal class HttpServerVarsCollectionEntry
	{
		// Token: 0x06000D1D RID: 3357 RVA: 0x00024C47 File Offset: 0x00022E47
		internal HttpServerVarsCollectionEntry(string name, string value)
		{
			this.Name = name;
			this.Value = value;
			this.IsDynamic = false;
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x00024C64 File Offset: 0x00022E64
		internal HttpServerVarsCollectionEntry(string name, DynamicServerVariable var)
		{
			this.Name = name;
			this.Var = var;
			this.IsDynamic = true;
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x00024C84 File Offset: 0x00022E84
		internal string GetValue(HttpRequest request)
		{
			string text = null;
			if (this.IsDynamic)
			{
				if (request != null)
				{
					text = request.CalcDynamicServerVariable(this.Var);
				}
			}
			else
			{
				text = this.Value;
			}
			return text;
		}

		// Token: 0x040004DF RID: 1247
		internal readonly string Name;

		// Token: 0x040004E0 RID: 1248
		internal readonly bool IsDynamic;

		// Token: 0x040004E1 RID: 1249
		internal readonly string Value;

		// Token: 0x040004E2 RID: 1250
		internal readonly DynamicServerVariable Var;
	}
}
