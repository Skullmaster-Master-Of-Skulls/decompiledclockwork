using System;
using System.CodeDom;
using System.ComponentModel;
using System.Configuration;
using System.Web.UI;

namespace System.Web.Compilation
{
	/// <summary>Retrieves values, as specified in a declarative expression, from the <see langword="&lt;appSettings&gt;" /> section of the Web.config file.</summary>
	// Token: 0x020007F3 RID: 2035
	[ExpressionPrefix("AppSettings")]
	[ExpressionEditor("System.Web.UI.Design.AppSettingsExpressionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class AppSettingsExpressionBuilder : ExpressionBuilder
	{
		/// <summary>Returns a value indicating whether an expression can be evaluated in a page that is not compiled.</summary>
		/// <returns>
		///     <see langword="true" /> in all cases.</returns>
		// Token: 0x17001B92 RID: 7058
		// (get) Token: 0x060060F0 RID: 24816 RVA: 0x000097B7 File Offset: 0x000079B7
		public override bool SupportsEvaluate
		{
			get
			{
				return true;
			}
		}

		/// <summary>Returns a code expression that is used to perform the property assignment in the generated page class.</summary>
		/// <param name="entry">The property to which the expression is bound.</param>
		/// <param name="parsedData">The object that represents parsed data as returned by <see cref="M:System.Web.Compilation.ExpressionBuilder.ParseExpression(System.String,System.Type,System.Web.Compilation.ExpressionBuilderContext)" />.</param>
		/// <param name="context">Properties for the control or page.</param>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that is used in the property assignment.</returns>
		// Token: 0x060060F1 RID: 24817 RVA: 0x0014E328 File Offset: 0x0014C528
		public override CodeExpression GetCodeExpression(BoundPropertyEntry entry, object parsedData, ExpressionBuilderContext context)
		{
			if (entry.DeclaringType == null || entry.PropertyInfo == null)
			{
				return new CodeMethodInvokeExpression(new CodeTypeReferenceExpression(base.GetType()), "GetAppSetting", new CodeExpression[]
				{
					new CodePrimitiveExpression(entry.Expression.Trim())
				});
			}
			return new CodeMethodInvokeExpression(new CodeTypeReferenceExpression(base.GetType()), "GetAppSetting", new CodeExpression[]
			{
				new CodePrimitiveExpression(entry.Expression.Trim()),
				new CodeTypeOfExpression(entry.DeclaringType),
				new CodePrimitiveExpression(entry.PropertyInfo.Name)
			});
		}

		/// <summary>Returns a value from the <see langword="&lt;appSettings&gt;" /> section of the Web.config file.</summary>
		/// <param name="target">The object that contains the property entry.</param>
		/// <param name="entry">The property to which the expression is bound..</param>
		/// <param name="parsedData">The object that represents parsed data as returned by <see cref="M:System.Web.Compilation.ExpressionBuilder.ParseExpression(System.String,System.Type,System.Web.Compilation.ExpressionBuilderContext)" />.</param>
		/// <param name="context">Properties for the control or page.</param>
		/// <returns>The <see cref="T:System.Object" /> associated with a key in the <see langword="&lt;appSettings&gt;" /> section of the Web.config file.</returns>
		// Token: 0x060060F2 RID: 24818 RVA: 0x0014E3CF File Offset: 0x0014C5CF
		public override object EvaluateExpression(object target, BoundPropertyEntry entry, object parsedData, ExpressionBuilderContext context)
		{
			return AppSettingsExpressionBuilder.GetAppSetting(entry.Expression, target.GetType(), entry.PropertyInfo.Name);
		}

		/// <summary>Returns a value from the <see langword="&lt;appSettings&gt;" /> section of the Web.config file.</summary>
		/// <param name="key">The key for the value to be retrieved from the configuration file. </param>
		/// <returns>The <see cref="T:System.Object" /> associated with the key in the <see langword="&lt;appSettings&gt;" /> section of the Web.config file.</returns>
		/// <exception cref="T:System.InvalidOperationException">The key is not found in Web.config.</exception>
		// Token: 0x060060F3 RID: 24819 RVA: 0x0014E3F0 File Offset: 0x0014C5F0
		public static object GetAppSetting(string key)
		{
			string text = ConfigurationManager.AppSettings[key];
			if (text == null)
			{
				throw new InvalidOperationException(SR.GetString("AppSetting_not_found", new object[] { key }));
			}
			return text;
		}

		/// <summary>Returns a value from the <see langword="&lt;appSettings&gt;" /> section of the Web.config file with the value converted to a target type.</summary>
		/// <param name="key">The key for a value to be retrieved from the configuration file.</param>
		/// <param name="targetType">The type of the object that contains the property entry.</param>
		/// <param name="propertyName">The name of the property to which the expression is bound.</param>
		/// <returns>The <see cref="T:System.Object" /> associated with the key in the <see langword="&lt;appSettings&gt;" /> section of the Web.config file.</returns>
		/// <exception cref="T:System.InvalidOperationException">The key is not found in Web.config.- or -The return value could not be converted.</exception>
		// Token: 0x060060F4 RID: 24820 RVA: 0x0014E428 File Offset: 0x0014C628
		public static object GetAppSetting(string key, Type targetType, string propertyName)
		{
			string text = ConfigurationManager.AppSettings[key];
			if (targetType != null)
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(targetType)[propertyName];
				if (propertyDescriptor != null && propertyDescriptor.PropertyType != typeof(string))
				{
					TypeConverter converter = propertyDescriptor.Converter;
					if (converter.CanConvertFrom(typeof(string)))
					{
						return converter.ConvertFrom(text);
					}
					throw new InvalidOperationException(SR.GetString("AppSetting_not_convertible", new object[]
					{
						text,
						propertyDescriptor.PropertyType.Name,
						propertyDescriptor.Name
					}));
				}
			}
			if (text == null)
			{
				throw new InvalidOperationException(SR.GetString("AppSetting_not_found", new object[] { key }));
			}
			return text;
		}
	}
}
