using System;
using System.Security.Permissions;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x0200046E RID: 1134
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class TagPrefixAttribute : Attribute
	{
		// Token: 0x060035A3 RID: 13731 RVA: 0x000E7D92 File Offset: 0x000E6D92
		public TagPrefixAttribute(string namespaceName, string tagPrefix)
		{
			if (string.IsNullOrEmpty(namespaceName))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("namespaceName");
			}
			if (string.IsNullOrEmpty(tagPrefix))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("tagPrefix");
			}
			this.namespaceName = namespaceName;
			this.tagPrefix = tagPrefix;
		}

		// Token: 0x17000C00 RID: 3072
		// (get) Token: 0x060035A4 RID: 13732 RVA: 0x000E7DCE File Offset: 0x000E6DCE
		public string NamespaceName
		{
			get
			{
				return this.namespaceName;
			}
		}

		// Token: 0x17000C01 RID: 3073
		// (get) Token: 0x060035A5 RID: 13733 RVA: 0x000E7DD6 File Offset: 0x000E6DD6
		public string TagPrefix
		{
			get
			{
				return this.tagPrefix;
			}
		}

		// Token: 0x04002540 RID: 9536
		private string namespaceName;

		// Token: 0x04002541 RID: 9537
		private string tagPrefix;
	}
}
