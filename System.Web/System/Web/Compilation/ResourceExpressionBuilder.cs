using System;
using System.CodeDom;
using System.ComponentModel;
using System.Globalization;
using System.Web.Caching;
using System.Web.Configuration;
using System.Web.UI;

namespace System.Web.Compilation
{
	/// <summary>Provides code to the page parser for assigning property values on a control.</summary>
	// Token: 0x02000857 RID: 2135
	[ExpressionPrefix("Resources")]
	[ExpressionEditor("System.Web.UI.Design.ResourceExpressionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class ResourceExpressionBuilder : ExpressionBuilder
	{
		/// <summary>Returns a value indicating whether an expression can be evaluated in a page that uses the no-compile feature.</summary>
		/// <returns>
		///     <see langword="true" /> in all cases.</returns>
		// Token: 0x17001C6F RID: 7279
		// (get) Token: 0x06006523 RID: 25891 RVA: 0x000097B7 File Offset: 0x000079B7
		public override bool SupportsEvaluate
		{
			get
			{
				return true;
			}
		}

		/// <summary>Returns an object that represents the parsed expression.</summary>
		/// <param name="expression">The expression value to be parsed.</param>
		/// <returns>The <see cref="T:System.Web.Compilation.ResourceExpressionFields" /> for the expression.</returns>
		// Token: 0x06006524 RID: 25892 RVA: 0x00163F6C File Offset: 0x0016216C
		public static ResourceExpressionFields ParseExpression(string expression)
		{
			return ResourceExpressionBuilder.ParseExpressionInternal(expression);
		}

		/// <summary>Returns an object that represents the parsed expression.</summary>
		/// <param name="expression">The value of the declarative expression.</param>
		/// <param name="propertyType">The type of the property bound to by the expression.</param>
		/// <param name="context">Contextual information for the evaluation of the expression.</param>
		/// <returns>An <see cref="T:System.Object" /> that represents the parsed expression.</returns>
		/// <exception cref="T:System.Web.HttpException">The resource expression cannot be found or is invalid.</exception>
		// Token: 0x06006525 RID: 25893 RVA: 0x00163F74 File Offset: 0x00162174
		public override object ParseExpression(string expression, Type propertyType, ExpressionBuilderContext context)
		{
			ResourceExpressionFields resourceExpressionFields = null;
			try
			{
				resourceExpressionFields = ResourceExpressionBuilder.ParseExpressionInternal(expression);
			}
			catch
			{
			}
			if (resourceExpressionFields == null)
			{
				throw new HttpException(SR.GetString("Invalid_res_expr", new object[] { expression }));
			}
			if (context.VirtualPathObject != null)
			{
				IResourceProvider resourceProvider = ResourceExpressionBuilder.GetResourceProvider(resourceExpressionFields, VirtualPath.Create(context.VirtualPath));
				object obj = null;
				if (resourceProvider != null)
				{
					try
					{
						obj = resourceProvider.GetObject(resourceExpressionFields.ResourceKey, CultureInfo.InvariantCulture);
					}
					catch
					{
					}
				}
				if (obj == null)
				{
					throw new HttpException(SR.GetString("Res_not_found", new object[] { resourceExpressionFields.ResourceKey }));
				}
			}
			return resourceExpressionFields;
		}

		/// <summary>Returns a code expression to evaluate during page execution.</summary>
		/// <param name="entry">The property name of the object.</param>
		/// <param name="parsedData">The parsed value of the expression.</param>
		/// <param name="context">Properties for the control or page.</param>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that invokes a method.</returns>
		// Token: 0x06006526 RID: 25894 RVA: 0x00164028 File Offset: 0x00162228
		public override CodeExpression GetCodeExpression(BoundPropertyEntry entry, object parsedData, ExpressionBuilderContext context)
		{
			ResourceExpressionFields resourceExpressionFields = (ResourceExpressionFields)parsedData;
			if (resourceExpressionFields.ClassKey.Length == 0)
			{
				return this.GetPageResCodeExpression(resourceExpressionFields.ResourceKey, entry);
			}
			return this.GetAppResCodeExpression(resourceExpressionFields.ClassKey, resourceExpressionFields.ResourceKey, entry);
		}

		/// <summary>Returns a value from a resource file.</summary>
		/// <param name="target">The object containing the expression.</param>
		/// <param name="entry">The object that represents information about the property bound to by the expression.</param>
		/// <param name="parsedData">The object containing parsed data as returned by the <see cref="Overload:System.Web.Compilation.ResourceExpressionBuilder.ParseExpression" /> method.</param>
		/// <param name="context">Contextual information for the evaluation of the expression.</param>
		/// <returns>An <see cref="T:System.Object" /> associated with the parsed expression. The parsed expression contains the class name and resource key.</returns>
		// Token: 0x06006527 RID: 25895 RVA: 0x0016406C File Offset: 0x0016226C
		public override object EvaluateExpression(object target, BoundPropertyEntry entry, object parsedData, ExpressionBuilderContext context)
		{
			ResourceExpressionFields resourceExpressionFields = (ResourceExpressionFields)parsedData;
			IResourceProvider resourceProvider = ResourceExpressionBuilder.GetResourceProvider(resourceExpressionFields, context.VirtualPathObject);
			if (entry.Type == typeof(string))
			{
				return ResourceExpressionBuilder.GetResourceObject(resourceProvider, resourceExpressionFields.ResourceKey, null);
			}
			return ResourceExpressionBuilder.GetResourceObject(resourceProvider, resourceExpressionFields.ResourceKey, null, entry.DeclaringType, entry.PropertyInfo.Name);
		}

		// Token: 0x06006528 RID: 25896 RVA: 0x001640D4 File Offset: 0x001622D4
		private CodeExpression GetAppResCodeExpression(string classKey, string resourceKey, BoundPropertyEntry entry)
		{
			CodeMethodInvokeExpression codeMethodInvokeExpression = new CodeMethodInvokeExpression();
			codeMethodInvokeExpression.Method.TargetObject = new CodeThisReferenceExpression();
			codeMethodInvokeExpression.Method.MethodName = "GetGlobalResourceObject";
			codeMethodInvokeExpression.Parameters.Add(new CodePrimitiveExpression(classKey));
			codeMethodInvokeExpression.Parameters.Add(new CodePrimitiveExpression(resourceKey));
			if (entry.Type != typeof(string) && entry.Type != null)
			{
				codeMethodInvokeExpression.Parameters.Add(new CodeTypeOfExpression(entry.DeclaringType));
				codeMethodInvokeExpression.Parameters.Add(new CodePrimitiveExpression(entry.PropertyInfo.Name));
			}
			return codeMethodInvokeExpression;
		}

		// Token: 0x06006529 RID: 25897 RVA: 0x00164184 File Offset: 0x00162384
		private CodeExpression GetPageResCodeExpression(string resourceKey, BoundPropertyEntry entry)
		{
			CodeMethodInvokeExpression codeMethodInvokeExpression = new CodeMethodInvokeExpression();
			codeMethodInvokeExpression.Method.TargetObject = new CodeThisReferenceExpression();
			codeMethodInvokeExpression.Method.MethodName = "GetLocalResourceObject";
			codeMethodInvokeExpression.Parameters.Add(new CodePrimitiveExpression(resourceKey));
			if (entry.Type != typeof(string) && entry.Type != null)
			{
				codeMethodInvokeExpression.Parameters.Add(new CodeTypeOfExpression(entry.DeclaringType));
				codeMethodInvokeExpression.Parameters.Add(new CodePrimitiveExpression(entry.PropertyInfo.Name));
			}
			return codeMethodInvokeExpression;
		}

		// Token: 0x0600652A RID: 25898 RVA: 0x00164222 File Offset: 0x00162422
		internal static object GetGlobalResourceObject(string classKey, string resourceKey)
		{
			return ResourceExpressionBuilder.GetGlobalResourceObject(classKey, resourceKey, null, null, null);
		}

		// Token: 0x0600652B RID: 25899 RVA: 0x00164230 File Offset: 0x00162430
		internal static object GetGlobalResourceObject(string classKey, string resourceKey, Type objType, string propName, CultureInfo culture)
		{
			IResourceProvider globalResourceProvider = ResourceExpressionBuilder.GetGlobalResourceProvider(classKey);
			return ResourceExpressionBuilder.GetResourceObject(globalResourceProvider, resourceKey, culture, objType, propName);
		}

		// Token: 0x0600652C RID: 25900 RVA: 0x0016424F File Offset: 0x0016244F
		internal static object GetResourceObject(IResourceProvider resourceProvider, string resourceKey, CultureInfo culture)
		{
			return ResourceExpressionBuilder.GetResourceObject(resourceProvider, resourceKey, culture, null, null);
		}

		// Token: 0x0600652D RID: 25901 RVA: 0x0016425C File Offset: 0x0016245C
		internal static object GetResourceObject(IResourceProvider resourceProvider, string resourceKey, CultureInfo culture, Type objType, string propName)
		{
			if (resourceProvider == null)
			{
				return null;
			}
			object @object = resourceProvider.GetObject(resourceKey, culture);
			if (objType == null)
			{
				return @object;
			}
			string text = @object as string;
			if (text == null)
			{
				return @object;
			}
			return ResourceExpressionBuilder.ObjectFromString(text, objType, propName);
		}

		// Token: 0x0600652E RID: 25902 RVA: 0x00164298 File Offset: 0x00162498
		private static object ObjectFromString(string value, Type objType, string propName)
		{
			PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(objType)[propName];
			if (propertyDescriptor == null)
			{
				return null;
			}
			TypeConverter converter = propertyDescriptor.Converter;
			if (converter == null)
			{
				return null;
			}
			return converter.ConvertFromInvariantString(value);
		}

		// Token: 0x0600652F RID: 25903 RVA: 0x001642CC File Offset: 0x001624CC
		private static ResourceExpressionFields ParseExpressionInternal(string expression)
		{
			string text = null;
			string text2 = null;
			if (expression.Length == 0)
			{
				return new ResourceExpressionFields(text, text2);
			}
			string[] array = expression.Split(new char[] { ',' });
			int num = array.Length;
			if (num > 2)
			{
				return null;
			}
			if (num == 1)
			{
				text2 = array[0].Trim();
			}
			else
			{
				text = array[0].Trim();
				text2 = array[1].Trim();
			}
			return new ResourceExpressionFields(text, text2);
		}

		// Token: 0x06006530 RID: 25904 RVA: 0x00164336 File Offset: 0x00162536
		private static IResourceProvider GetResourceProvider(ResourceExpressionFields fields, VirtualPath virtualPath)
		{
			if (fields.ClassKey.Length == 0)
			{
				return ResourceExpressionBuilder.GetLocalResourceProvider(virtualPath);
			}
			return ResourceExpressionBuilder.GetGlobalResourceProvider(fields.ClassKey);
		}

		// Token: 0x06006531 RID: 25905 RVA: 0x00164358 File Offset: 0x00162558
		private static void EnsureResourceProviderFactory()
		{
			if (ResourceExpressionBuilder.s_resourceProviderFactory != null)
			{
				return;
			}
			GlobalizationSection globalization = RuntimeConfig.GetAppConfig().Globalization;
			Type resourceProviderFactoryTypeInternal = globalization.ResourceProviderFactoryTypeInternal;
			if (resourceProviderFactoryTypeInternal == null)
			{
				ResourceExpressionBuilder.s_resourceProviderFactory = new ResXResourceProviderFactory();
				return;
			}
			ResourceExpressionBuilder.s_resourceProviderFactory = (ResourceProviderFactory)HttpRuntime.CreatePublicInstanceByWebObjectActivator(resourceProviderFactoryTypeInternal);
		}

		// Token: 0x06006532 RID: 25906 RVA: 0x001643A8 File Offset: 0x001625A8
		private static IResourceProvider GetGlobalResourceProvider(string classKey)
		{
			string text = "Resources." + classKey;
			CacheStoreProvider internalCache = HttpRuntime.Cache.InternalCache;
			string text2 = "A" + text;
			IResourceProvider resourceProvider = internalCache.Get(text2) as IResourceProvider;
			if (resourceProvider != null)
			{
				return resourceProvider;
			}
			ResourceExpressionBuilder.EnsureResourceProviderFactory();
			resourceProvider = ResourceExpressionBuilder.s_resourceProviderFactory.CreateGlobalResourceProvider(classKey);
			internalCache.Insert(text2, resourceProvider, null);
			return resourceProvider;
		}

		// Token: 0x06006533 RID: 25907 RVA: 0x00164405 File Offset: 0x00162605
		internal static IResourceProvider GetLocalResourceProvider(TemplateControl templateControl)
		{
			return ResourceExpressionBuilder.GetLocalResourceProvider(templateControl.VirtualPath);
		}

		// Token: 0x06006534 RID: 25908 RVA: 0x00164414 File Offset: 0x00162614
		internal static IResourceProvider GetLocalResourceProvider(VirtualPath virtualPath)
		{
			CacheStoreProvider internalCache = HttpRuntime.Cache.InternalCache;
			string text = "A" + virtualPath.VirtualPathString;
			IResourceProvider resourceProvider = internalCache.Get(text) as IResourceProvider;
			if (resourceProvider != null)
			{
				return resourceProvider;
			}
			ResourceExpressionBuilder.EnsureResourceProviderFactory();
			resourceProvider = ResourceExpressionBuilder.s_resourceProviderFactory.CreateLocalResourceProvider(virtualPath.VirtualPathString);
			internalCache.Insert(text, resourceProvider, null);
			return resourceProvider;
		}

		// Token: 0x06006535 RID: 25909 RVA: 0x0016446F File Offset: 0x0016266F
		internal static object GetParsedData(string resourceKey)
		{
			return new ResourceExpressionFields(string.Empty, resourceKey);
		}

		// Token: 0x0400342D RID: 13357
		private static ResourceProviderFactory s_resourceProviderFactory;
	}
}
