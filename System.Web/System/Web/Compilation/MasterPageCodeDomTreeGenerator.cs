using System;
using System.CodeDom;
using System.Collections;
using System.Globalization;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x0200084A RID: 2122
	internal class MasterPageCodeDomTreeGenerator : TemplateControlCodeDomTreeGenerator
	{
		// Token: 0x17001C5B RID: 7259
		// (get) Token: 0x060064B2 RID: 25778 RVA: 0x0016089A File Offset: 0x0015EA9A
		private MasterPageParser Parser
		{
			get
			{
				return this._masterPageParser;
			}
		}

		// Token: 0x060064B3 RID: 25779 RVA: 0x001608A2 File Offset: 0x0015EAA2
		internal MasterPageCodeDomTreeGenerator(MasterPageParser parser)
			: base(parser)
		{
			this._masterPageParser = parser;
		}

		// Token: 0x060064B4 RID: 25780 RVA: 0x001608B4 File Offset: 0x0015EAB4
		protected override void BuildDefaultConstructor()
		{
			base.BuildDefaultConstructor();
			foreach (object obj in ((IEnumerable)this.Parser.PlaceHolderList))
			{
				string text = (string)obj;
				this.BuildAddContentPlaceHolderNames(base.InitMethod, text);
			}
		}

		// Token: 0x060064B5 RID: 25781 RVA: 0x00160920 File Offset: 0x0015EB20
		private void BuildAddContentPlaceHolderNames(CodeMemberMethod method, string placeHolderID)
		{
			CodePropertyReferenceExpression codePropertyReferenceExpression = new CodePropertyReferenceExpression(new CodeThisReferenceExpression(), "ContentPlaceHolders");
			CodeExpressionStatement codeExpressionStatement = new CodeExpressionStatement();
			codeExpressionStatement.Expression = new CodeMethodInvokeExpression(codePropertyReferenceExpression, "Add", new CodeExpression[]
			{
				new CodePrimitiveExpression(placeHolderID.ToLower(CultureInfo.InvariantCulture))
			});
			method.Statements.Add(codeExpressionStatement);
		}

		// Token: 0x060064B6 RID: 25782 RVA: 0x0016097A File Offset: 0x0015EB7A
		protected override void BuildMiscClassMembers()
		{
			base.BuildMiscClassMembers();
			if (this.Parser.MasterPageType != null)
			{
				base.BuildStronglyTypedProperty("Master", this.Parser.MasterPageType);
			}
		}

		// Token: 0x040033F3 RID: 13299
		private const string _masterPropertyName = "Master";

		// Token: 0x040033F4 RID: 13300
		protected MasterPageParser _masterPageParser;
	}
}
