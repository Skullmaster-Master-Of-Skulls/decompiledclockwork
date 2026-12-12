using System;
using System.CodeDom;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x02000868 RID: 2152
	internal class UserControlCodeDomTreeGenerator : TemplateControlCodeDomTreeGenerator
	{
		// Token: 0x17001C7B RID: 7291
		// (get) Token: 0x0600658A RID: 25994 RVA: 0x001656E7 File Offset: 0x001638E7
		private UserControlParser Parser
		{
			get
			{
				return this._ucParser;
			}
		}

		// Token: 0x0600658B RID: 25995 RVA: 0x001656EF File Offset: 0x001638EF
		internal UserControlCodeDomTreeGenerator(UserControlParser ucParser)
			: base(ucParser)
		{
			this._ucParser = ucParser;
		}

		// Token: 0x0600658C RID: 25996 RVA: 0x00165700 File Offset: 0x00163900
		protected override void GenerateClassAttributes()
		{
			base.GenerateClassAttributes();
			if (this._sourceDataClass != null && this.Parser.OutputCacheParameters != null)
			{
				OutputCacheParameters outputCacheParameters = this.Parser.OutputCacheParameters;
				if (outputCacheParameters.Duration > 0)
				{
					CodeAttributeDeclaration codeAttributeDeclaration = new CodeAttributeDeclaration("System.Web.UI.PartialCachingAttribute");
					CodeAttributeArgument codeAttributeArgument = new CodeAttributeArgument(new CodePrimitiveExpression(outputCacheParameters.Duration));
					codeAttributeDeclaration.Arguments.Add(codeAttributeArgument);
					codeAttributeArgument = new CodeAttributeArgument(new CodePrimitiveExpression(outputCacheParameters.VaryByParam));
					codeAttributeDeclaration.Arguments.Add(codeAttributeArgument);
					codeAttributeArgument = new CodeAttributeArgument(new CodePrimitiveExpression(outputCacheParameters.VaryByControl));
					codeAttributeDeclaration.Arguments.Add(codeAttributeArgument);
					codeAttributeArgument = new CodeAttributeArgument(new CodePrimitiveExpression(outputCacheParameters.VaryByCustom));
					codeAttributeDeclaration.Arguments.Add(codeAttributeArgument);
					codeAttributeArgument = new CodeAttributeArgument(new CodePrimitiveExpression(outputCacheParameters.SqlDependency));
					codeAttributeDeclaration.Arguments.Add(codeAttributeArgument);
					codeAttributeArgument = new CodeAttributeArgument(new CodePrimitiveExpression(this.Parser.FSharedPartialCaching));
					codeAttributeDeclaration.Arguments.Add(codeAttributeArgument);
					if (MultiTargetingUtil.IsTargetFramework40OrAbove)
					{
						codeAttributeArgument = new CodeAttributeArgument("ProviderName", new CodePrimitiveExpression(this.Parser.Provider));
						codeAttributeDeclaration.Arguments.Add(codeAttributeArgument);
					}
					this._sourceDataClass.CustomAttributes.Add(codeAttributeDeclaration);
				}
			}
		}

		// Token: 0x0400343A RID: 13370
		protected UserControlParser _ucParser;
	}
}
