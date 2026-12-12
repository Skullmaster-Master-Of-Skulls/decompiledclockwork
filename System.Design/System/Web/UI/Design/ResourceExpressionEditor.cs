using System;
using System.ComponentModel;
using System.Globalization;
using System.Web.Compilation;

namespace System.Web.UI.Design
{
	/// <summary>Provides properties and methods for evaluating and editing a resource expression at design time.</summary>
	// Token: 0x02000063 RID: 99
	public class ResourceExpressionEditor : ExpressionEditor
	{
		/// <summary>Evaluates a resource expression and provides the design-time value for a control property.</summary>
		/// <param name="expression">A resource expression to evaluate. <paramref name="expression" /> does not include the <see langword="Resources" /> expression prefix.</param>
		/// <param name="parseTimeData">An object supplying additional parse data, in the form of a <see cref="T:System.Web.Compilation.ResourceExpressionFields" /> value.</param>
		/// <param name="propertyType">The type of the control property.</param>
		/// <param name="serviceProvider">A service provider implementation supplied by the designer host, used to obtain additional design-time services.</param>
		/// <returns>The object referenced by the evaluated expression string, if the expression evaluation succeeded; otherwise, <see langword="null" />.</returns>
		// Token: 0x060002F5 RID: 757 RVA: 0x0001020C File Offset: 0x0000E40C
		public override object EvaluateExpression(string expression, object parseTimeData, Type propertyType, IServiceProvider serviceProvider)
		{
			ResourceExpressionFields resourceExpressionFields;
			if (parseTimeData is ResourceExpressionFields)
			{
				resourceExpressionFields = (ResourceExpressionFields)parseTimeData;
			}
			else
			{
				resourceExpressionFields = ResourceExpressionBuilder.ParseExpression(expression);
			}
			if (string.IsNullOrEmpty(resourceExpressionFields.ResourceKey))
			{
				return null;
			}
			object obj = null;
			DesignTimeResourceProviderFactory designTimeResourceProviderFactory = ControlDesigner.GetDesignTimeResourceProviderFactory(serviceProvider);
			IResourceProvider resourceProvider;
			if (string.IsNullOrEmpty(resourceExpressionFields.ClassKey))
			{
				resourceProvider = designTimeResourceProviderFactory.CreateDesignTimeLocalResourceProvider(serviceProvider);
			}
			else
			{
				resourceProvider = designTimeResourceProviderFactory.CreateDesignTimeGlobalResourceProvider(serviceProvider, resourceExpressionFields.ClassKey);
			}
			if (resourceProvider != null)
			{
				obj = resourceProvider.GetObject(resourceExpressionFields.ResourceKey, CultureInfo.InvariantCulture);
			}
			if (obj != null)
			{
				Type type = obj.GetType();
				if (!propertyType.IsAssignableFrom(type))
				{
					TypeConverter converter = TypeDescriptor.GetConverter(propertyType);
					if (converter != null && converter.CanConvertFrom(type))
					{
						return converter.ConvertFrom(obj);
					}
				}
			}
			return obj;
		}

		/// <summary>Returns a resource expression editor sheet that is initialized with the input expression string and service provider implementation.</summary>
		/// <param name="expression">A resource expression, used to initialize the expression editor sheet.</param>
		/// <param name="serviceProvider">A service provider implementation supplied by the designer host, used to initialize the expression editor sheet.</param>
		/// <returns>A <see cref="T:System.Web.UI.Design.ResourceExpressionEditorSheet" /> that defines the resource expression properties.</returns>
		// Token: 0x060002F6 RID: 758 RVA: 0x000102BC File Offset: 0x0000E4BC
		public override ExpressionEditorSheet GetExpressionEditorSheet(string expression, IServiceProvider serviceProvider)
		{
			return new ResourceExpressionEditorSheet(expression, serviceProvider);
		}
	}
}
