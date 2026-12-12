using System;

namespace System.Web.UI
{
	// Token: 0x020003D3 RID: 979
	internal class DataBoundLiteralControlBuilder : ControlBuilder
	{
		// Token: 0x06002FC7 RID: 12231 RVA: 0x000D44BD File Offset: 0x000D34BD
		internal DataBoundLiteralControlBuilder()
		{
		}

		// Token: 0x06002FC8 RID: 12232 RVA: 0x000D44C8 File Offset: 0x000D34C8
		internal void AddLiteralString(string s)
		{
			object lastBuilder = base.GetLastBuilder();
			if (lastBuilder != null && lastBuilder is string)
			{
				base.AddSubBuilder(null);
			}
			base.AddSubBuilder(s);
		}

		// Token: 0x06002FC9 RID: 12233 RVA: 0x000D44F8 File Offset: 0x000D34F8
		internal void AddDataBindingExpression(CodeBlockBuilder codeBlockBuilder)
		{
			object lastBuilder = base.GetLastBuilder();
			if (lastBuilder == null || lastBuilder is CodeBlockBuilder)
			{
				base.AddSubBuilder(null);
			}
			base.AddSubBuilder(codeBlockBuilder);
		}

		// Token: 0x06002FCA RID: 12234 RVA: 0x000D4525 File Offset: 0x000D3525
		internal int GetStaticLiteralsCount()
		{
			return (base.SubBuilders.Count + 1) / 2;
		}

		// Token: 0x06002FCB RID: 12235 RVA: 0x000D4536 File Offset: 0x000D3536
		internal int GetDataBoundLiteralCount()
		{
			return base.SubBuilders.Count / 2;
		}
	}
}
