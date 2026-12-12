using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Configuration;
using System.Design;
using System.Web.Compilation;
using System.Web.Configuration;

namespace System.Web.UI.Design
{
	/// <summary>Defines a set of properties and methods for evaluating an expression that is associated with a control property at design time and to provide an expression editor sheet to the visual design host for use in the expression editor dialog box. This class is abstract.</summary>
	// Token: 0x0200003D RID: 61
	public abstract class ExpressionEditor
	{
		/// <summary>Gets the expression prefix that identifies expression strings that are supported by the expression editor implementation.</summary>
		/// <returns>A string representing the prefix for expressions supported by the class derived from the <see cref="T:System.Web.UI.Design.ExpressionEditor" />; otherwise, an empty string (""), if the expression editor does not have an associated expression prefix.</returns>
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000225 RID: 549 RVA: 0x0000EC55 File Offset: 0x0000CE55
		public string ExpressionPrefix
		{
			get
			{
				return this._expressionPrefix;
			}
		}

		/// <summary>Evaluates an expression string and provides the design-time value for a control property.</summary>
		/// <param name="expression">An expression string to evaluate. The expression does not include the expression prefix.</param>
		/// <param name="parseTimeData">An object containing additional parsing information for evaluating <paramref name="expression" />. This typically is provided by the expression builder.</param>
		/// <param name="propertyType">The type of the control property to which <paramref name="expression" /> is bound.</param>
		/// <param name="serviceProvider">A service provider implementation supplied by the designer host, used to obtain additional design-time services.</param>
		/// <returns>The object referenced by the evaluated expression string, if the expression evaluation succeeded; otherwise, <see langword="null" />.</returns>
		// Token: 0x06000226 RID: 550
		public abstract object EvaluateExpression(string expression, object parseTimeData, Type propertyType, IServiceProvider serviceProvider);

		// Token: 0x06000227 RID: 551 RVA: 0x0000EC60 File Offset: 0x0000CE60
		private static IDictionary GetExpressionEditorsCache(IWebApplication webApp)
		{
			IDictionaryService dictionaryService = (IDictionaryService)webApp.GetService(typeof(IDictionaryService));
			if (dictionaryService == null)
			{
				return null;
			}
			IDictionary dictionary = (IDictionary)dictionaryService.GetValue("ExpressionEditors");
			if (dictionary == null)
			{
				dictionary = new HybridDictionary(true);
				dictionaryService.SetValue("ExpressionEditors", dictionary);
			}
			return dictionary;
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000ECB0 File Offset: 0x0000CEB0
		private static IDictionary GetExpressionEditorsByTypeCache(IWebApplication webApp)
		{
			IDictionaryService dictionaryService = (IDictionaryService)webApp.GetService(typeof(IDictionaryService));
			if (dictionaryService == null)
			{
				return null;
			}
			IDictionary dictionary = (IDictionary)dictionaryService.GetValue("ExpressionEditorsByType");
			if (dictionary == null)
			{
				dictionary = new HybridDictionary();
				dictionaryService.SetValue("ExpressionEditorsByType", dictionary);
			}
			return dictionary;
		}

		/// <summary>Returns an <see cref="T:System.Web.UI.Design.ExpressionEditor" /> implementation that is associated with the specified expression builder type.</summary>
		/// <param name="expressionBuilderType">The type of the derived expression builder class, used to locate the associated expression editor.</param>
		/// <param name="serviceProvider">A service provider implementation supplied by the designer host, used to obtain additional design-time services.</param>
		/// <returns>An <see cref="T:System.Web.UI.Design.ExpressionEditor" /> implementation associated with <paramref name="expressionBuilderType" />; otherwise, <see langword="null" />, if <paramref name="expressionBuilderType" /> cannot be located or has no associated <see cref="T:System.Web.UI.Design.ExpressionEditor" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="expressionBuilderType" /> is <see langword="null" />.  
		/// -or-
		///  <paramref name="serviceProvider" /> is <see langword="null" />.</exception>
		// Token: 0x06000229 RID: 553 RVA: 0x0000ED00 File Offset: 0x0000CF00
		public static ExpressionEditor GetExpressionEditor(Type expressionBuilderType, IServiceProvider serviceProvider)
		{
			if (serviceProvider == null)
			{
				throw new ArgumentNullException("serviceProvider");
			}
			if (expressionBuilderType == null)
			{
				throw new ArgumentNullException("expressionBuilderType");
			}
			ExpressionEditor expressionEditor = null;
			IWebApplication webApplication = (IWebApplication)serviceProvider.GetService(typeof(IWebApplication));
			if (webApplication != null)
			{
				IDictionary expressionEditorsByTypeCache = ExpressionEditor.GetExpressionEditorsByTypeCache(webApplication);
				if (expressionEditorsByTypeCache != null)
				{
					expressionEditor = (ExpressionEditor)expressionEditorsByTypeCache[expressionBuilderType];
				}
				if (expressionEditor == null)
				{
					Configuration configuration = webApplication.OpenWebConfiguration(true);
					if (configuration != null)
					{
						CompilationSection compilationSection = (CompilationSection)configuration.GetSection("system.web/compilation");
						ExpressionBuilderCollection expressionBuilderCollection = compilationSection.ExpressionBuilders;
						bool flag = false;
						string fullName = expressionBuilderType.FullName;
						foreach (object obj in expressionBuilderCollection)
						{
							global::System.Web.Configuration.ExpressionBuilder expressionBuilder = (global::System.Web.Configuration.ExpressionBuilder)obj;
							if (string.Equals(expressionBuilder.Type, fullName, StringComparison.OrdinalIgnoreCase))
							{
								expressionEditor = ExpressionEditor.GetExpressionEditorInternal(expressionBuilderType, expressionBuilder.ExpressionPrefix, webApplication, serviceProvider);
								flag = true;
							}
						}
						if (!flag)
						{
							object[] customAttributes = expressionBuilderType.GetCustomAttributes(typeof(ExpressionPrefixAttribute), true);
							ExpressionPrefixAttribute expressionPrefixAttribute = null;
							if (customAttributes.Length != 0)
							{
								expressionPrefixAttribute = (ExpressionPrefixAttribute)customAttributes[0];
							}
							if (expressionPrefixAttribute != null)
							{
								global::System.Web.Configuration.ExpressionBuilder expressionBuilder2 = new global::System.Web.Configuration.ExpressionBuilder(expressionPrefixAttribute.ExpressionPrefix, expressionBuilderType.FullName);
								configuration = webApplication.OpenWebConfiguration(false);
								compilationSection = (CompilationSection)configuration.GetSection("system.web/compilation");
								expressionBuilderCollection = compilationSection.ExpressionBuilders;
								expressionBuilderCollection.Add(expressionBuilder2);
								configuration.Save();
								expressionEditor = ExpressionEditor.GetExpressionEditorInternal(expressionBuilderType, expressionBuilder2.ExpressionPrefix, webApplication, serviceProvider);
							}
						}
					}
				}
			}
			return expressionEditor;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0000EE94 File Offset: 0x0000D094
		internal static ExpressionEditor GetExpressionEditorInternal(Type expressionBuilderType, string expressionPrefix, IWebApplication webApp, IServiceProvider serviceProvider)
		{
			if (expressionBuilderType == null)
			{
				throw new ArgumentNullException("expressionBuilderType");
			}
			ExpressionEditor expressionEditor = null;
			object[] customAttributes = expressionBuilderType.GetCustomAttributes(typeof(ExpressionEditorAttribute), true);
			ExpressionEditorAttribute expressionEditorAttribute = null;
			if (customAttributes.Length != 0)
			{
				expressionEditorAttribute = (ExpressionEditorAttribute)customAttributes[0];
			}
			if (expressionEditorAttribute != null)
			{
				string editorTypeName = expressionEditorAttribute.EditorTypeName;
				Type type = Type.GetType(editorTypeName);
				if (type == null)
				{
					ITypeResolutionService typeResolutionService = (ITypeResolutionService)serviceProvider.GetService(typeof(ITypeResolutionService));
					if (typeResolutionService != null)
					{
						type = typeResolutionService.GetType(editorTypeName);
					}
				}
				if (type != null && typeof(ExpressionEditor).IsAssignableFrom(type))
				{
					expressionEditor = (ExpressionEditor)Activator.CreateInstance(type);
					expressionEditor.SetExpressionPrefix(expressionPrefix);
				}
				IDictionary expressionEditorsCache = ExpressionEditor.GetExpressionEditorsCache(webApp);
				if (expressionEditorsCache != null)
				{
					expressionEditorsCache[expressionPrefix] = expressionEditor;
				}
				IDictionary expressionEditorsByTypeCache = ExpressionEditor.GetExpressionEditorsByTypeCache(webApp);
				if (expressionEditorsByTypeCache != null)
				{
					expressionEditorsByTypeCache[expressionBuilderType] = expressionEditor;
				}
			}
			return expressionEditor;
		}

		/// <summary>Returns an <see cref="T:System.Web.UI.Design.ExpressionEditor" /> implementation that is associated with the specified expression prefix.</summary>
		/// <param name="expressionPrefix">The expression prefix used to find the associated expression editor.</param>
		/// <param name="serviceProvider">A service provider implementation supplied by the designer host, used to obtain additional design-time services.</param>
		/// <returns>An <see cref="T:System.Web.UI.Design.ExpressionEditor" /> implementation associated with <paramref name="expressionPrefix" />; otherwise, <see langword="null" />, if <paramref name="expressionPrefix" /> is not defined or is not associated with an <see cref="T:System.Web.UI.Design.ExpressionEditor" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="serviceProvider" /> is <see langword="null" />.</exception>
		// Token: 0x0600022B RID: 555 RVA: 0x0000EF78 File Offset: 0x0000D178
		public static ExpressionEditor GetExpressionEditor(string expressionPrefix, IServiceProvider serviceProvider)
		{
			if (serviceProvider == null)
			{
				throw new ArgumentNullException("serviceProvider");
			}
			if (expressionPrefix.Length == 0)
			{
				return null;
			}
			ExpressionEditor expressionEditor = null;
			IWebApplication webApplication = (IWebApplication)serviceProvider.GetService(typeof(IWebApplication));
			if (webApplication != null)
			{
				IDictionary expressionEditorsCache = ExpressionEditor.GetExpressionEditorsCache(webApplication);
				if (expressionEditorsCache != null)
				{
					expressionEditor = (ExpressionEditor)expressionEditorsCache[expressionPrefix];
				}
				if (expressionEditor == null)
				{
					string text;
					Type expressionBuilderType = ExpressionEditor.GetExpressionBuilderType(expressionPrefix, serviceProvider, out text);
					if (expressionBuilderType != null)
					{
						expressionEditor = ExpressionEditor.GetExpressionEditorInternal(expressionBuilderType, text, webApplication, serviceProvider);
					}
				}
			}
			return expressionEditor;
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000EFF4 File Offset: 0x0000D1F4
		internal static Type GetExpressionBuilderType(string expressionPrefix, IServiceProvider serviceProvider, out string trueExpressionPrefix)
		{
			if (serviceProvider == null)
			{
				throw new ArgumentNullException("serviceProvider");
			}
			trueExpressionPrefix = expressionPrefix;
			if (expressionPrefix.Length == 0)
			{
				return null;
			}
			Type type = null;
			IWebApplication webApplication = (IWebApplication)serviceProvider.GetService(typeof(IWebApplication));
			if (webApplication != null)
			{
				Configuration configuration = webApplication.OpenWebConfiguration(true);
				if (configuration != null)
				{
					CompilationSection compilationSection = (CompilationSection)configuration.GetSection("system.web/compilation");
					ExpressionBuilderCollection expressionBuilders = compilationSection.ExpressionBuilders;
					foreach (object obj in expressionBuilders)
					{
						global::System.Web.Configuration.ExpressionBuilder expressionBuilder = (global::System.Web.Configuration.ExpressionBuilder)obj;
						if (string.Equals(expressionPrefix, expressionBuilder.ExpressionPrefix, StringComparison.OrdinalIgnoreCase))
						{
							trueExpressionPrefix = expressionBuilder.ExpressionPrefix;
							type = Type.GetType(expressionBuilder.Type);
							if (type == null)
							{
								ITypeResolutionService typeResolutionService = (ITypeResolutionService)serviceProvider.GetService(typeof(ITypeResolutionService));
								if (typeResolutionService != null)
								{
									type = typeResolutionService.GetType(expressionBuilder.Type);
								}
							}
						}
					}
				}
			}
			return type;
		}

		/// <summary>Returns an expression editor sheet that is associated with the current expression editor.</summary>
		/// <param name="expression">The expression string set for a control property, used to initialize the expression editor sheet.</param>
		/// <param name="serviceProvider">A service provider implementation supplied by the designer host, used to obtain additional design-time services.</param>
		/// <returns>An <see cref="T:System.Web.UI.Design.ExpressionEditorSheet" /> that defines the custom expression properties.</returns>
		// Token: 0x0600022D RID: 557 RVA: 0x0000F104 File Offset: 0x0000D304
		public virtual ExpressionEditorSheet GetExpressionEditorSheet(string expression, IServiceProvider serviceProvider)
		{
			return new ExpressionEditor.GenericExpressionEditorSheet(expression, serviceProvider);
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000F10D File Offset: 0x0000D30D
		internal void SetExpressionPrefix(string expressionPrefix)
		{
			this._expressionPrefix = expressionPrefix;
		}

		// Token: 0x04000154 RID: 340
		private const string expressionEditorsByTypeKey = "ExpressionEditorsByType";

		// Token: 0x04000155 RID: 341
		private const string expressionEditorsKey = "ExpressionEditors";

		// Token: 0x04000156 RID: 342
		private string _expressionPrefix;

		// Token: 0x020003B2 RID: 946
		private class GenericExpressionEditorSheet : ExpressionEditorSheet
		{
			// Token: 0x06002605 RID: 9733 RVA: 0x000EC58F File Offset: 0x000EA78F
			public GenericExpressionEditorSheet(string expression, IServiceProvider serviceProvider)
				: base(serviceProvider)
			{
				this._expression = expression;
			}

			// Token: 0x17000802 RID: 2050
			// (get) Token: 0x06002606 RID: 9734 RVA: 0x000EC59F File Offset: 0x000EA79F
			// (set) Token: 0x06002607 RID: 9735 RVA: 0x000EC5B5 File Offset: 0x000EA7B5
			[DefaultValue("")]
			[SRDescription("ExpressionEditor_Expression")]
			public string Expression
			{
				get
				{
					if (this._expression == null)
					{
						return string.Empty;
					}
					return this._expression;
				}
				set
				{
					this._expression = value;
				}
			}

			// Token: 0x06002608 RID: 9736 RVA: 0x000EC5BE File Offset: 0x000EA7BE
			public override string GetExpression()
			{
				return this._expression;
			}

			// Token: 0x04001BAD RID: 7085
			private string _expression;
		}
	}
}
