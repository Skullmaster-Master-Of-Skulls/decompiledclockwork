using System;
using System.Web.Compilation;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000058 RID: 88
	internal sealed class TypeHelper
	{
		// Token: 0x0600031C RID: 796 RVA: 0x0000C2B2 File Offset: 0x0000B2B2
		private TypeHelper()
		{
		}

		// Token: 0x0600031D RID: 797 RVA: 0x0000C2BA File Offset: 0x0000B2BA
		internal static Type GetType(string typeName)
		{
			return TypeHelper.GetType(typeName, false, false);
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0000C2C4 File Offset: 0x0000B2C4
		internal static Type GetType(string typeName, bool throwOnError)
		{
			return TypeHelper.GetType(typeName, throwOnError, false);
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0000C2D0 File Offset: 0x0000B2D0
		internal static Type GetType(string typeName, bool throwOnError, bool ignoreCase)
		{
			Type type = Type.GetType(typeName, false, ignoreCase);
			if (type == null)
			{
				type = BuildManager.GetType(typeName, throwOnError, ignoreCase);
			}
			return type;
		}
	}
}
