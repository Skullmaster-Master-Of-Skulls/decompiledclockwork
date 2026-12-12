using System;
using System.CodeDom;
using System.ComponentModel.Design;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.Design;

namespace System.Web.Compilation
{
	/// <summary>Evaluates expressions during page parsing.</summary>
	// Token: 0x02000839 RID: 2105
	public abstract class ExpressionBuilder
	{
		// Token: 0x06006475 RID: 25717 RVA: 0x001601E8 File Offset: 0x0015E3E8
		internal virtual void BuildExpression(BoundPropertyEntry bpe, ControlBuilder controlBuilder, CodeExpression controlReference, CodeStatementCollection methodStatements, CodeStatementCollection statements, CodeLinePragma linePragma, ref bool hasTempObject)
		{
			CodeExpression codeExpression = this.GetCodeExpression(bpe, bpe.ParsedExpressionData, new ExpressionBuilderContext(controlBuilder.VirtualPath));
			CodeDomUtility.CreatePropertySetStatements(methodStatements, statements, controlReference, bpe.Name, bpe.Type, codeExpression, linePragma);
		}

		// Token: 0x06006476 RID: 25718 RVA: 0x00160227 File Offset: 0x0015E427
		internal static ExpressionBuilder GetExpressionBuilder(string expressionPrefix, VirtualPath virtualPath)
		{
			return ExpressionBuilder.GetExpressionBuilder(expressionPrefix, virtualPath, null);
		}

		// Token: 0x06006477 RID: 25719 RVA: 0x00160234 File Offset: 0x0015E434
		internal static ExpressionBuilder GetExpressionBuilder(string expressionPrefix, VirtualPath virtualPath, IDesignerHost host)
		{
			if (expressionPrefix.Length == 0)
			{
				if (ExpressionBuilder.dataBindingExpressionBuilder == null)
				{
					ExpressionBuilder.dataBindingExpressionBuilder = new DataBindingExpressionBuilder();
				}
				return ExpressionBuilder.dataBindingExpressionBuilder;
			}
			CompilationSection compilationSection = null;
			if (host != null)
			{
				IWebApplication webApplication = (IWebApplication)host.GetService(typeof(IWebApplication));
				if (webApplication != null)
				{
					compilationSection = webApplication.OpenWebConfiguration(true).GetSection("system.web/compilation") as CompilationSection;
				}
			}
			if (compilationSection == null)
			{
				compilationSection = MTConfigUtil.GetCompilationConfig(virtualPath);
			}
			ExpressionBuilder expressionBuilder = compilationSection.ExpressionBuilders[expressionPrefix];
			if (expressionBuilder == null)
			{
				throw new HttpParseException(SR.GetString("InvalidExpressionPrefix", new object[] { expressionPrefix }));
			}
			Type type = null;
			if (host != null)
			{
				ITypeResolutionService typeResolutionService = (ITypeResolutionService)host.GetService(typeof(ITypeResolutionService));
				if (typeResolutionService != null)
				{
					type = typeResolutionService.GetType(expressionBuilder.Type);
				}
			}
			if (type == null)
			{
				type = expressionBuilder.TypeInternal;
			}
			if (!typeof(ExpressionBuilder).IsAssignableFrom(type))
			{
				throw new HttpParseException(SR.GetString("ExpressionBuilder_InvalidType", new object[] { type.FullName }));
			}
			return (ExpressionBuilder)HttpRuntime.FastCreatePublicInstance(type);
		}

		/// <summary>When overridden in a derived class, returns a value indicating whether the current <see cref="T:System.Web.Compilation.ExpressionBuilder" /> object supports no-compile pages. </summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.Compilation.ExpressionBuilder" /> supports expression evaluation; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001C4D RID: 7245
		// (get) Token: 0x06006478 RID: 25720 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool SupportsEvaluate
		{
			get
			{
				return false;
			}
		}

		/// <summary>When overridden in a derived class, returns an object that represents the parsed expression.</summary>
		/// <param name="expression">The value of the declarative expression.</param>
		/// <param name="propertyType">The type of the property bound to by the expression.</param>
		/// <param name="context">Contextual information for the evaluation of the expression.</param>
		/// <returns>An <see cref="T:System.Object" /> containing the parsed representation of the expression; otherwise, <see langword="null" /> if <see cref="M:System.Web.Compilation.ExpressionBuilder.ParseExpression(System.String,System.Type,System.Web.Compilation.ExpressionBuilderContext)" /> is not implemented.</returns>
		// Token: 0x06006479 RID: 25721 RVA: 0x0000298D File Offset: 0x00000B8D
		public virtual object ParseExpression(string expression, Type propertyType, ExpressionBuilderContext context)
		{
			return null;
		}

		/// <summary>When overridden in a derived class, returns code that is used during page execution to obtain the evaluated expression.</summary>
		/// <param name="entry">The object that represents information about the property bound to by the expression.</param>
		/// <param name="parsedData">The object containing parsed data as returned by <see cref="M:System.Web.Compilation.ExpressionBuilder.ParseExpression(System.String,System.Type,System.Web.Compilation.ExpressionBuilderContext)" />. </param>
		/// <param name="context">Contextual information for the evaluation of the expression.</param>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that is used for property assignment.</returns>
		// Token: 0x0600647A RID: 25722
		public abstract CodeExpression GetCodeExpression(BoundPropertyEntry entry, object parsedData, ExpressionBuilderContext context);

		/// <summary>When overridden in a derived class, returns an object that represents an evaluated expression.</summary>
		/// <param name="target">The object containing the expression.</param>
		/// <param name="entry">The object that represents information about the property bound to by the expression.</param>
		/// <param name="parsedData">The object containing parsed data as returned by <see cref="M:System.Web.Compilation.ExpressionBuilder.ParseExpression(System.String,System.Type,System.Web.Compilation.ExpressionBuilderContext)" />.</param>
		/// <param name="context">Contextual information for the evaluation of the expression.</param>
		/// <returns>An object that represents the evaluated expression; otherwise, <see langword="null" /> if the inheritor does not implement <see cref="M:System.Web.Compilation.ExpressionBuilder.EvaluateExpression(System.Object,System.Web.UI.BoundPropertyEntry,System.Object,System.Web.Compilation.ExpressionBuilderContext)" />.</returns>
		// Token: 0x0600647B RID: 25723 RVA: 0x0000298D File Offset: 0x00000B8D
		public virtual object EvaluateExpression(object target, BoundPropertyEntry entry, object parsedData, ExpressionBuilderContext context)
		{
			return null;
		}

		// Token: 0x040033DE RID: 13278
		private static ExpressionBuilder dataBindingExpressionBuilder;
	}
}
