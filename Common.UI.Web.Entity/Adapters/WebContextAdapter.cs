using System;
using System.Web;
using System.Web.UI;

namespace TechnoPro.Common.UI.Web.Entity.Adapters
{
	// Token: 0x02000059 RID: 89
	public static class WebContextAdapter
	{
		// Token: 0x06000282 RID: 642 RVA: 0x00005FCC File Offset: 0x000041CC
		public static int GetIntegerFromQueryString(this Page page, string itemName)
		{
			bool flag = page == null;
			int num;
			if (flag)
			{
				num = 0;
			}
			else
			{
				HttpRequest request = HttpContext.Current.Request;
				string text = request[itemName] ?? "";
				int num2;
				bool flag2 = string.IsNullOrEmpty(text) || !int.TryParse(text, out num2);
				if (flag2)
				{
					num2 = 0;
				}
				bool flag3 = num2 > 0;
				if (flag3)
				{
					num = num2;
				}
				else
				{
					object obj = page.RouteData.Values[itemName];
					bool flag4 = obj == null;
					if (flag4)
					{
						num = 0;
					}
					else
					{
						try
						{
							return Convert.ToInt32(obj);
						}
						catch
						{
						}
						num = 0;
					}
				}
			}
			return num;
		}
	}
}
