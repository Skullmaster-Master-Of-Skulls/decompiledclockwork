using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Web.Services.Protocols;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	// Token: 0x02000048 RID: 72
	internal class MimeTextImporter : MimeImporter
	{
		// Token: 0x060001D6 RID: 470 RVA: 0x00002BE8 File Offset: 0x00000DE8
		internal override MimeParameterCollection ImportParameters()
		{
			return null;
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00007334 File Offset: 0x00005534
		internal override MimeReturn ImportReturn()
		{
			MimeTextBinding mimeTextBinding = (MimeTextBinding)base.ImportContext.OperationBinding.Output.Extensions.Find(typeof(MimeTextBinding));
			if (mimeTextBinding == null)
			{
				return null;
			}
			if (mimeTextBinding.Matches.Count == 0)
			{
				base.ImportContext.UnsupportedOperationBindingWarning(Res.GetString("MissingMatchElement0"));
				return null;
			}
			this.methodName = CodeIdentifier.MakeValid(base.ImportContext.OperationBinding.Name);
			return new MimeTextReturn
			{
				TypeName = base.ImportContext.ClassNames.AddUnique(this.methodName + "Matches", mimeTextBinding),
				TextBinding = mimeTextBinding,
				ReaderType = typeof(TextReturnReader)
			};
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x000073F4 File Offset: 0x000055F4
		internal override void GenerateCode(MimeReturn[] importedReturns, MimeParameterCollection[] importedParameters)
		{
			for (int i = 0; i < importedReturns.Length; i++)
			{
				if (importedReturns[i] is MimeTextReturn)
				{
					this.GenerateCode((MimeTextReturn)importedReturns[i], base.ImportContext.ServiceImporter.CodeGenerationOptions);
				}
			}
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00007437 File Offset: 0x00005637
		private void GenerateCode(MimeTextReturn importedReturn, CodeGenerationOptions options)
		{
			this.GenerateCode(importedReturn.TypeName, importedReturn.TextBinding.Matches, options);
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00007454 File Offset: 0x00005654
		private void GenerateCode(string typeName, MimeTextMatchCollection matches, CodeGenerationOptions options)
		{
			CodeIdentifiers codeIdentifiers = new CodeIdentifiers();
			CodeTypeDeclaration codeTypeDeclaration = WebCodeGenerator.AddClass(base.ImportContext.CodeNamespace, typeName, string.Empty, new string[0], null, CodeFlags.IsPublic, base.ImportContext.ServiceImporter.CodeGenerator.Supports(GeneratorSupport.PartialTypes));
			string[] array = new string[matches.Count];
			for (int i = 0; i < matches.Count; i++)
			{
				MimeTextMatch mimeTextMatch = matches[i];
				string text = codeIdentifiers.AddUnique(CodeIdentifier.MakeValid((mimeTextMatch.Name.Length == 0) ? (this.methodName + "Match") : mimeTextMatch.Name), mimeTextMatch);
				CodeAttributeDeclarationCollection codeAttributeDeclarationCollection = new CodeAttributeDeclarationCollection();
				if (mimeTextMatch.Pattern.Length == 0)
				{
					throw new ArgumentException(Res.GetString("WebTextMatchMissingPattern"));
				}
				CodeExpression codeExpression = new CodePrimitiveExpression(mimeTextMatch.Pattern);
				int num = 0;
				if (mimeTextMatch.Group != 1)
				{
					num++;
				}
				if (mimeTextMatch.Capture != 0)
				{
					num++;
				}
				if (mimeTextMatch.IgnoreCase)
				{
					num++;
				}
				if (mimeTextMatch.Repeats != 1 && mimeTextMatch.Repeats != 2147483647)
				{
					num++;
				}
				CodeExpression[] array2 = new CodeExpression[num];
				string[] array3 = new string[array2.Length];
				num = 0;
				if (mimeTextMatch.Group != 1)
				{
					array2[num] = new CodePrimitiveExpression(mimeTextMatch.Group);
					array3[num] = "Group";
					num++;
				}
				if (mimeTextMatch.Capture != 0)
				{
					array2[num] = new CodePrimitiveExpression(mimeTextMatch.Capture);
					array3[num] = "Capture";
					num++;
				}
				if (mimeTextMatch.IgnoreCase)
				{
					array2[num] = new CodePrimitiveExpression(mimeTextMatch.IgnoreCase);
					array3[num] = "IgnoreCase";
					num++;
				}
				if (mimeTextMatch.Repeats != 1 && mimeTextMatch.Repeats != 2147483647)
				{
					array2[num] = new CodePrimitiveExpression(mimeTextMatch.Repeats);
					array3[num] = "MaxRepeats";
					num++;
				}
				WebCodeGenerator.AddCustomAttribute(codeAttributeDeclarationCollection, typeof(MatchAttribute), new CodeExpression[] { codeExpression }, array3, array2);
				string text2;
				if (mimeTextMatch.Matches.Count > 0)
				{
					text2 = base.ImportContext.ClassNames.AddUnique(CodeIdentifier.MakeValid((mimeTextMatch.Type.Length == 0) ? text : mimeTextMatch.Type), mimeTextMatch);
					array[i] = text2;
				}
				else
				{
					text2 = typeof(string).FullName;
				}
				if (mimeTextMatch.Repeats != 1)
				{
					text2 += "[]";
				}
				CodeTypeMember codeTypeMember = WebCodeGenerator.AddMember(codeTypeDeclaration, text2, text, null, codeAttributeDeclarationCollection, CodeFlags.IsPublic, options);
				if (mimeTextMatch.Matches.Count == 0 && mimeTextMatch.Type.Length > 0)
				{
					base.ImportContext.Warnings |= ServiceDescriptionImportWarnings.OptionalExtensionsIgnored;
					ProtocolImporter.AddWarningComment(codeTypeMember.Comments, Res.GetString("WebTextMatchIgnoredTypeWarning"));
				}
			}
			for (int j = 0; j < array.Length; j++)
			{
				string text3 = array[j];
				if (text3 != null)
				{
					this.GenerateCode(text3, matches[j].Matches, options);
				}
			}
		}

		// Token: 0x04000273 RID: 627
		private string methodName;
	}
}
