using System;
using System.Web.Util;

namespace System.Web.UI
{
	/// <summary>Defines the tag prefix used in a Web page to identify custom controls. This class cannot be inherited.</summary>
	// Token: 0x02000308 RID: 776
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	public sealed class TagPrefixAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.TagPrefixAttribute" /> class.</summary>
		/// <param name="namespaceName">A string that identifies the custom control namespace. </param>
		/// <param name="tagPrefix">A string that identifies the custom control prefix. </param>
		/// <exception cref="T:System.ArgumentException">The <paramref name="namespaceName" /> or the <paramref name="tagPrefix" /> is <see langword="null" /> or an empty string ("").</exception>
		// Token: 0x060023CC RID: 9164 RVA: 0x00074E03 File Offset: 0x00073003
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

		/// <summary>Gets the namespace prefix for the specified control.</summary>
		/// <returns>The namespace name.</returns>
		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x060023CD RID: 9165 RVA: 0x00074E3F File Offset: 0x0007303F
		public string NamespaceName
		{
			get
			{
				return this.namespaceName;
			}
		}

		/// <summary>Gets the tag prefix for the specified control.</summary>
		/// <returns>The tag prefix.</returns>
		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x060023CE RID: 9166 RVA: 0x00074E47 File Offset: 0x00073047
		public string TagPrefix
		{
			get
			{
				return this.tagPrefix;
			}
		}

		// Token: 0x04001CD2 RID: 7378
		private string namespaceName;

		// Token: 0x04001CD3 RID: 7379
		private string tagPrefix;
	}
}
