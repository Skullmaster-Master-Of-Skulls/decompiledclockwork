using System;

namespace System.Web.UI
{
	// Token: 0x02000271 RID: 625
	internal class DataBoundLiteralControlBuilder : ControlBuilder
	{
		// Token: 0x06001DBF RID: 7615 RVA: 0x00057078 File Offset: 0x00055278
		internal DataBoundLiteralControlBuilder()
		{
		}

		// Token: 0x06001DC0 RID: 7616 RVA: 0x000606E4 File Offset: 0x0005E8E4
		internal void AddLiteralString(string s)
		{
			object lastBuilder = base.GetLastBuilder();
			if (lastBuilder != null && lastBuilder is string)
			{
				base.AddSubBuilder(null);
			}
			base.AddSubBuilder(s);
		}

		// Token: 0x06001DC1 RID: 7617 RVA: 0x00060714 File Offset: 0x0005E914
		internal void AddDataBindingExpression(CodeBlockBuilder codeBlockBuilder)
		{
			object lastBuilder = base.GetLastBuilder();
			if (lastBuilder == null || lastBuilder is CodeBlockBuilder)
			{
				base.AddSubBuilder(null);
			}
			base.AddSubBuilder(codeBlockBuilder);
		}

		// Token: 0x06001DC2 RID: 7618 RVA: 0x00060741 File Offset: 0x0005E941
		internal int GetStaticLiteralsCount()
		{
			return (base.SubBuilders.Count + 1) / 2;
		}

		// Token: 0x06001DC3 RID: 7619 RVA: 0x00060752 File Offset: 0x0005E952
		internal int GetDataBoundLiteralCount()
		{
			return base.SubBuilders.Count / 2;
		}
	}
}
