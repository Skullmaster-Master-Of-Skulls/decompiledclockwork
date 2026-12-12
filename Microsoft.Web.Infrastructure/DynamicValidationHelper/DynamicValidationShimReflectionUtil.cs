using System;
using System.Collections.Specialized;
using System.Reflection;
using System.Security;
using System.Web;

namespace Microsoft.Web.Infrastructure.DynamicValidationHelper
{
	// Token: 0x02000014 RID: 20
	[SecurityCritical]
	internal sealed class DynamicValidationShimReflectionUtil
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00003300 File Offset: 0x00001500
		// (set) Token: 0x06000058 RID: 88 RVA: 0x00003308 File Offset: 0x00001508
		public Action<HttpContext> EnableDynamicValidation { get; private set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00003311 File Offset: 0x00001511
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00003319 File Offset: 0x00001519
		public GetUnvalidatedCollectionsCallback GetUnvalidatedCollections { get; private set; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00003322 File Offset: 0x00001522
		// (set) Token: 0x0600005C RID: 92 RVA: 0x0000332A File Offset: 0x0000152A
		public Func<HttpContext, bool> IsValidationEnabled { get; private set; }

		// Token: 0x0600005D RID: 93 RVA: 0x00003333 File Offset: 0x00001533
		private DynamicValidationShimReflectionUtil()
		{
		}

		// Token: 0x0600005E RID: 94 RVA: 0x0000333C File Offset: 0x0000153C
		private static DynamicValidationShimReflectionUtil GetInstance()
		{
			DynamicValidationShimReflectionUtil dynamicValidationShimReflectionUtil2;
			try
			{
				DynamicValidationShimReflectionUtil dynamicValidationShimReflectionUtil = new DynamicValidationShimReflectionUtil();
				Assembly systemWeb = CommonAssemblies.SystemWeb;
				bool flag = false;
				Type type = systemWeb.GetType("Microsoft.Web.Infrastructure.DynamicValidationHelper.DynamicValidationShim", flag);
				if (type == null)
				{
					dynamicValidationShimReflectionUtil2 = null;
				}
				else
				{
					Type type2 = type;
					string text = "EnableDynamicValidation";
					bool flag2 = true;
					Type[] array = new Type[] { typeof(HttpContext) };
					Type typeFromHandle = typeof(void);
					MethodInfo methodInfo = CommonReflectionUtil.FindMethod(type2, text, flag2, array, typeFromHandle);
					dynamicValidationShimReflectionUtil.EnableDynamicValidation = CommonReflectionUtil.MakeDelegate<Action<HttpContext>>(methodInfo);
					CommonReflectionUtil.Assert(dynamicValidationShimReflectionUtil.EnableDynamicValidation != null);
					Type type3 = type;
					string text2 = "IsValidationEnabled";
					bool flag3 = true;
					Type[] array2 = new Type[] { typeof(HttpContext) };
					Type typeFromHandle2 = typeof(bool);
					MethodInfo methodInfo2 = CommonReflectionUtil.FindMethod(type3, text2, flag3, array2, typeFromHandle2);
					dynamicValidationShimReflectionUtil.IsValidationEnabled = CommonReflectionUtil.MakeDelegate<Func<HttpContext, bool>>(methodInfo2);
					CommonReflectionUtil.Assert(dynamicValidationShimReflectionUtil.IsValidationEnabled != null);
					Type type4 = type;
					string text3 = "GetUnvalidatedCollections";
					bool flag4 = true;
					Type[] array3 = new Type[]
					{
						typeof(HttpContext),
						typeof(Func<NameValueCollection>).MakeByRefType(),
						typeof(Func<NameValueCollection>).MakeByRefType()
					};
					Type typeFromHandle3 = typeof(void);
					MethodInfo methodInfo3 = CommonReflectionUtil.FindMethod(type4, text3, flag4, array3, typeFromHandle3);
					dynamicValidationShimReflectionUtil.GetUnvalidatedCollections = CommonReflectionUtil.MakeDelegate<GetUnvalidatedCollectionsCallback>(methodInfo3);
					CommonReflectionUtil.Assert(dynamicValidationShimReflectionUtil.GetUnvalidatedCollections != null);
					dynamicValidationShimReflectionUtil2 = dynamicValidationShimReflectionUtil;
				}
			}
			catch
			{
				dynamicValidationShimReflectionUtil2 = null;
			}
			return dynamicValidationShimReflectionUtil2;
		}

		// Token: 0x0400002E RID: 46
		public static readonly DynamicValidationShimReflectionUtil Instance = DynamicValidationShimReflectionUtil.GetInstance();
	}
}
