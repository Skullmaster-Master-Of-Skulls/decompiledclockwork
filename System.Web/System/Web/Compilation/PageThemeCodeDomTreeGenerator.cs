using System;
using System.CodeDom;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.Web.UI;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x02000853 RID: 2131
	internal class PageThemeCodeDomTreeGenerator : BaseTemplateCodeDomTreeGenerator
	{
		// Token: 0x06006500 RID: 25856 RVA: 0x00162B1C File Offset: 0x00160D1C
		internal PageThemeCodeDomTreeGenerator(PageThemeParser parser)
			: base(parser)
		{
			this._themeParser = parser;
		}

		// Token: 0x06006501 RID: 25857 RVA: 0x00162B78 File Offset: 0x00160D78
		private void AddMemberOverride(string name, Type type, CodeExpression expr)
		{
			CodeMemberProperty codeMemberProperty = new CodeMemberProperty();
			codeMemberProperty.Name = name;
			codeMemberProperty.Attributes = (MemberAttributes)12292;
			codeMemberProperty.Type = new CodeTypeReference(type.FullName);
			CodeMethodReturnStatement codeMethodReturnStatement = new CodeMethodReturnStatement(expr);
			codeMemberProperty.GetStatements.Add(codeMethodReturnStatement);
			this._sourceDataClass.Members.Add(codeMemberProperty);
		}

		// Token: 0x06006502 RID: 25858 RVA: 0x00162BD4 File Offset: 0x00160DD4
		private void BuildControlSkins(CodeStatementCollection statements)
		{
			foreach (object obj in this._controlSkinBuilderEntryList)
			{
				PageThemeCodeDomTreeGenerator.ControlSkinBuilderEntry controlSkinBuilderEntry = (PageThemeCodeDomTreeGenerator.ControlSkinBuilderEntry)obj;
				string skinID = controlSkinBuilderEntry.SkinID;
				ControlBuilder builder = controlSkinBuilderEntry.Builder;
				statements.Add(this.BuildControlSkinAssignmentStatement(builder, skinID));
			}
		}

		// Token: 0x06006503 RID: 25859 RVA: 0x00162C48 File Offset: 0x00160E48
		private CodeStatement BuildControlSkinAssignmentStatement(ControlBuilder builder, string skinID)
		{
			Type controlType = builder.ControlType;
			string text = base.GetMethodNameForBuilder(BaseTemplateCodeDomTreeGenerator.buildMethodPrefix, builder) + "_skinKey";
			CodeMemberField codeMemberField = new CodeMemberField(typeof(object), text);
			codeMemberField.Attributes = (MemberAttributes)20483;
			codeMemberField.InitExpression = new CodeMethodInvokeExpression
			{
				Method = new CodeMethodReferenceExpression(new CodeTypeReferenceExpression(typeof(PageTheme)), "CreateSkinKey"),
				Parameters = 
				{
					new CodeTypeOfExpression(controlType),
					new CodePrimitiveExpression(skinID)
				}
			};
			this._sourceDataClass.Members.Add(codeMemberField);
			CodeFieldReferenceExpression codeFieldReferenceExpression = new CodeFieldReferenceExpression(new CodeThisReferenceExpression(), "__controlSkins");
			CodeIndexerExpression codeIndexerExpression = new CodeIndexerExpression(codeFieldReferenceExpression, new CodeExpression[]
			{
				new CodeVariableReferenceExpression(text)
			});
			CodeDelegateCreateExpression codeDelegateCreateExpression = new CodeDelegateCreateExpression(this._controlSkinDelegateType, new CodeThisReferenceExpression(), base.GetMethodNameForBuilder(BaseTemplateCodeDomTreeGenerator.buildMethodPrefix, builder));
			return new CodeAssignStatement(codeIndexerExpression, new CodeObjectCreateExpression(this._controlSkinType, new CodeExpression[0])
			{
				Parameters = 
				{
					new CodeTypeOfExpression(controlType),
					codeDelegateCreateExpression
				}
			});
		}

		// Token: 0x06006504 RID: 25860 RVA: 0x00162D78 File Offset: 0x00160F78
		private void BuildControlSkinMember()
		{
			int count = this._controlSkinBuilderEntryList.Count;
			CodeMemberField codeMemberField = new CodeMemberField(typeof(HybridDictionary).FullName, "__controlSkins");
			codeMemberField.InitExpression = new CodeObjectCreateExpression(typeof(HybridDictionary), new CodeExpression[0])
			{
				Parameters = 
				{
					new CodePrimitiveExpression(count)
				}
			};
			this._sourceDataClass.Members.Add(codeMemberField);
		}

		// Token: 0x06006505 RID: 25861 RVA: 0x00162DF4 File Offset: 0x00160FF4
		private void BuildControlSkinProperty()
		{
			CodeFieldReferenceExpression codeFieldReferenceExpression = new CodeFieldReferenceExpression(new CodeThisReferenceExpression(), "__controlSkins");
			this.AddMemberOverride("ControlSkins", typeof(IDictionary), codeFieldReferenceExpression);
		}

		// Token: 0x06006506 RID: 25862 RVA: 0x00162E28 File Offset: 0x00161028
		private void BuildLinkedStyleSheetMember()
		{
			CodeMemberField codeMemberField = new CodeMemberField(typeof(string[]), "__linkedStyleSheets");
			if (this._themeParser.CssFileList != null && this._themeParser.CssFileList.Count > 0)
			{
				CodeExpression[] array = new CodeExpression[this._themeParser.CssFileList.Count];
				int num = 0;
				foreach (object obj in this._themeParser.CssFileList)
				{
					string text = (string)obj;
					array[num++] = new CodePrimitiveExpression(text);
				}
				CodeArrayCreateExpression codeArrayCreateExpression = new CodeArrayCreateExpression(typeof(string), array);
				codeMemberField.InitExpression = codeArrayCreateExpression;
			}
			else
			{
				codeMemberField.InitExpression = new CodePrimitiveExpression(null);
			}
			this._sourceDataClass.Members.Add(codeMemberField);
		}

		// Token: 0x06006507 RID: 25863 RVA: 0x00162F20 File Offset: 0x00161120
		private void BuildLinkedStyleSheetProperty()
		{
			CodeFieldReferenceExpression codeFieldReferenceExpression = new CodeFieldReferenceExpression(new CodeThisReferenceExpression(), "__linkedStyleSheets");
			this.AddMemberOverride("LinkedStyleSheets", typeof(string[]), codeFieldReferenceExpression);
		}

		// Token: 0x06006508 RID: 25864 RVA: 0x00162F53 File Offset: 0x00161153
		protected override void BuildInitStatements(CodeStatementCollection trueStatements, CodeStatementCollection topLevelStatements)
		{
			base.BuildInitStatements(trueStatements, topLevelStatements);
			this.BuildControlSkins(topLevelStatements);
		}

		// Token: 0x06006509 RID: 25865 RVA: 0x00162F64 File Offset: 0x00161164
		protected override void BuildMiscClassMembers()
		{
			base.BuildMiscClassMembers();
			this.AddMemberOverride(BaseTemplateCodeDomTreeGenerator.templateSourceDirectoryName, typeof(string), new CodePrimitiveExpression(this._themeParser.VirtualDirPath.VirtualPathString));
			this.BuildSourceDataTreeFromBuilder(this._themeParser.RootBuilder, false, false, null);
			this.BuildControlSkinMember();
			this.BuildControlSkinProperty();
			this.BuildLinkedStyleSheetMember();
			this.BuildLinkedStyleSheetProperty();
		}

		// Token: 0x0600650A RID: 25866 RVA: 0x00162FD0 File Offset: 0x001611D0
		protected override void BuildSourceDataTreeFromBuilder(ControlBuilder builder, bool fInTemplate, bool topLevelControlInTemplate, PropertyEntry pse)
		{
			if (builder is CodeBlockBuilder)
			{
				return;
			}
			bool flag = builder is TemplateBuilder;
			bool flag2 = builder == this._themeParser.RootBuilder;
			bool flag3 = !fInTemplate && !flag && topLevelControlInTemplate;
			this._controlCount++;
			builder.ID = "__control" + this._controlCount.ToString(NumberFormatInfo.InvariantInfo);
			builder.IsGeneratedID = true;
			if (flag3 && !(builder is DataBoundLiteralControlBuilder))
			{
				Type controlType = builder.ControlType;
				string skinID = builder.SkinID;
				object obj = PageTheme.CreateSkinKey(builder.ControlType, skinID);
				if (this._controlSkinTypeNameCollection.Contains(obj))
				{
					if (string.IsNullOrEmpty(skinID))
					{
						throw new HttpParseException(SR.GetString("Page_theme_default_theme_already_defined", new object[] { builder.ControlType.FullName }), null, builder.VirtualPath, null, builder.Line);
					}
					throw new HttpParseException(SR.GetString("Page_theme_skinID_already_defined", new object[] { skinID }), null, builder.VirtualPath, null, builder.Line);
				}
				else
				{
					this._controlSkinTypeNameCollection.Add(obj, true);
					this._controlSkinBuilderEntryList.Add(new PageThemeCodeDomTreeGenerator.ControlSkinBuilderEntry(builder, skinID));
				}
			}
			if (builder.SubBuilders != null)
			{
				foreach (object obj2 in builder.SubBuilders)
				{
					if (obj2 is ControlBuilder)
					{
						bool flag4 = flag && typeof(Control).IsAssignableFrom(((ControlBuilder)obj2).ControlType);
						this.BuildSourceDataTreeFromBuilder((ControlBuilder)obj2, fInTemplate, flag4, null);
					}
				}
			}
			foreach (object obj3 in builder.TemplatePropertyEntries)
			{
				TemplatePropertyEntry templatePropertyEntry = (TemplatePropertyEntry)obj3;
				this.BuildSourceDataTreeFromBuilder(templatePropertyEntry.Builder, true, false, templatePropertyEntry);
			}
			foreach (object obj4 in builder.ComplexPropertyEntries)
			{
				ComplexPropertyEntry complexPropertyEntry = (ComplexPropertyEntry)obj4;
				if (!(complexPropertyEntry.Builder is StringPropertyBuilder))
				{
					this.BuildSourceDataTreeFromBuilder(complexPropertyEntry.Builder, fInTemplate, false, complexPropertyEntry);
				}
			}
			if (!flag2)
			{
				base.BuildBuildMethod(builder, flag, fInTemplate, topLevelControlInTemplate, pse, flag3);
			}
			if (!flag3 && builder.HasAspCode)
			{
				base.BuildRenderMethod(builder, flag);
			}
			base.BuildExtractMethod(builder);
			base.BuildPropertyBindingMethod(builder, flag3);
		}

		// Token: 0x0600650B RID: 25867 RVA: 0x00163290 File Offset: 0x00161490
		internal override CodeExpression BuildStringPropertyExpression(PropertyEntry pse)
		{
			if (pse.PropertyInfo != null)
			{
				UrlPropertyAttribute urlPropertyAttribute = Attribute.GetCustomAttribute(pse.PropertyInfo, typeof(UrlPropertyAttribute)) as UrlPropertyAttribute;
				if (urlPropertyAttribute != null)
				{
					if (pse is SimplePropertyEntry)
					{
						SimplePropertyEntry simplePropertyEntry = (SimplePropertyEntry)pse;
						string text = (string)simplePropertyEntry.Value;
						if (UrlPath.IsRelativeUrl(text) && !UrlPath.IsAppRelativePath(text))
						{
							simplePropertyEntry.Value = UrlPath.MakeVirtualPathAppRelative(UrlPath.Combine(this._themeParser.VirtualDirPath.VirtualPathString, text));
						}
					}
					else
					{
						ComplexPropertyEntry complexPropertyEntry = (ComplexPropertyEntry)pse;
						StringPropertyBuilder stringPropertyBuilder = (StringPropertyBuilder)complexPropertyEntry.Builder;
						string text2 = (string)stringPropertyBuilder.BuildObject();
						if (UrlPath.IsRelativeUrl(text2) && !UrlPath.IsAppRelativePath(text2))
						{
							complexPropertyEntry.Builder = new StringPropertyBuilder(UrlPath.MakeVirtualPathAppRelative(UrlPath.Combine(this._themeParser.VirtualDirPath.VirtualPathString, text2)));
						}
					}
				}
			}
			return base.BuildStringPropertyExpression(pse);
		}

		// Token: 0x0600650C RID: 25868 RVA: 0x00163384 File Offset: 0x00161584
		protected override CodeAssignStatement BuildTemplatePropertyStatement(CodeExpression ctrlRefExpr)
		{
			return new CodeAssignStatement
			{
				Left = new CodePropertyReferenceExpression(ctrlRefExpr, BaseTemplateCodeDomTreeGenerator.templateSourceDirectoryName),
				Right = new CodePropertyReferenceExpression(new CodeThisReferenceExpression(), BaseTemplateCodeDomTreeGenerator.templateSourceDirectoryName)
			};
		}

		// Token: 0x0600650D RID: 25869 RVA: 0x001633C0 File Offset: 0x001615C0
		protected override string GetGeneratedClassName()
		{
			string fileName = this._themeParser.VirtualDirPath.FileName;
			return Util.MakeValidTypeNameFromString(fileName);
		}

		// Token: 0x0600650E RID: 25870 RVA: 0x00007722 File Offset: 0x00005922
		protected override bool UseResourceLiteralString(string s)
		{
			return false;
		}

		// Token: 0x17001C6C RID: 7276
		// (get) Token: 0x0600650F RID: 25871 RVA: 0x00007722 File Offset: 0x00005922
		protected override bool NeedProfileProperty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04003418 RID: 13336
		private Hashtable _controlSkinTypeNameCollection = new Hashtable();

		// Token: 0x04003419 RID: 13337
		private ArrayList _controlSkinBuilderEntryList = new ArrayList();

		// Token: 0x0400341A RID: 13338
		private int _controlCount;

		// Token: 0x0400341B RID: 13339
		private CodeTypeReference _controlSkinDelegateType = new CodeTypeReference(typeof(ControlSkinDelegate));

		// Token: 0x0400341C RID: 13340
		private CodeTypeReference _controlSkinType = new CodeTypeReference(typeof(ControlSkin));

		// Token: 0x0400341D RID: 13341
		private PageThemeParser _themeParser;

		// Token: 0x0400341E RID: 13342
		private const string _controlSkinsVarName = "__controlSkins";

		// Token: 0x0400341F RID: 13343
		private const string _controlSkinsPropertyName = "ControlSkins";

		// Token: 0x04003420 RID: 13344
		private const string _linkedStyleSheetsVarName = "__linkedStyleSheets";

		// Token: 0x04003421 RID: 13345
		private const string _linkedStyleSheetsPropertyName = "LinkedStyleSheets";

		// Token: 0x02000A70 RID: 2672
		private class ControlSkinBuilderEntry
		{
			// Token: 0x06006F22 RID: 28450 RVA: 0x0018B3F0 File Offset: 0x001895F0
			public ControlSkinBuilderEntry(ControlBuilder builder, string skinID)
			{
				this._builder = builder;
				this._id = skinID;
			}

			// Token: 0x17001E45 RID: 7749
			// (get) Token: 0x06006F23 RID: 28451 RVA: 0x0018B406 File Offset: 0x00189606
			public ControlBuilder Builder
			{
				get
				{
					return this._builder;
				}
			}

			// Token: 0x17001E46 RID: 7750
			// (get) Token: 0x06006F24 RID: 28452 RVA: 0x0018B40E File Offset: 0x0018960E
			public string SkinID
			{
				get
				{
					if (this._id != null)
					{
						return this._id;
					}
					return string.Empty;
				}
			}

			// Token: 0x04003BA3 RID: 15267
			private ControlBuilder _builder;

			// Token: 0x04003BA4 RID: 15268
			private string _id;
		}
	}
}
