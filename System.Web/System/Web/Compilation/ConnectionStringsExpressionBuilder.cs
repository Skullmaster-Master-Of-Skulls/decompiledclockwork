using System;
using System.CodeDom;
using System.Configuration;
using System.Web.UI;

namespace System.Web.Compilation
{
	/// <summary>Retrieves, or generates code to retrieve, values from the &lt;<see langword="connectionStrings" />&gt; section of the Web.config file.</summary>
	// Token: 0x02000835 RID: 2101
	[ExpressionPrefix("ConnectionStrings")]
	[ExpressionEditor("System.Web.UI.Design.ConnectionStringsExpressionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class ConnectionStringsExpressionBuilder : ExpressionBuilder
	{
		/// <summary>Returns a value indicating whether an expression can be evaluated in a page that is not compiled.</summary>
		/// <returns>
		///     <see langword="true" /> in all cases.</returns>
		// Token: 0x17001C3D RID: 7229
		// (get) Token: 0x06006438 RID: 25656 RVA: 0x000097B7 File Offset: 0x000079B7
		public override bool SupportsEvaluate
		{
			get
			{
				return true;
			}
		}

		/// <summary>Returns an object that represents the parsed expression.</summary>
		/// <param name="expression">The value of the declarative expression.</param>
		/// <param name="propertyType">The targeted type for the expression.</param>
		/// <param name="context">Properties for the control or page.</param>
		/// <returns>An <see cref="T:System.Object" /> containing the parsed representation of the expression.</returns>
		// Token: 0x06006439 RID: 25657 RVA: 0x0015FA7C File Offset: 0x0015DC7C
		public override object ParseExpression(string expression, Type propertyType, ExpressionBuilderContext context)
		{
			string text = string.Empty;
			bool flag = true;
			if (expression != null)
			{
				if (expression.EndsWith(".connectionstring", StringComparison.OrdinalIgnoreCase))
				{
					text = expression.Substring(0, expression.Length - ".connectionstring".Length);
				}
				else if (expression.EndsWith(".providername", StringComparison.OrdinalIgnoreCase))
				{
					flag = false;
					text = expression.Substring(0, expression.Length - ".providername".Length);
				}
				else
				{
					text = expression;
				}
			}
			return new Pair(text, flag);
		}

		/// <summary>Returns a code expression to evaluate during page parsing.</summary>
		/// <param name="entry">An object that represents information about the property bound to by the expression.</param>
		/// <param name="parsedData">The object that represents parsed data as returned by <see cref="M:System.Web.Compilation.ConnectionStringsExpressionBuilder.ParseExpression(System.String,System.Type,System.Web.Compilation.ExpressionBuilderContext)" />.</param>
		/// <param name="context">Properties for the control or page.</param>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that invokes a method.</returns>
		// Token: 0x0600643A RID: 25658 RVA: 0x0015FAF8 File Offset: 0x0015DCF8
		public override CodeExpression GetCodeExpression(BoundPropertyEntry entry, object parsedData, ExpressionBuilderContext context)
		{
			Pair pair = (Pair)parsedData;
			string text = (string)pair.First;
			bool flag = (bool)pair.Second;
			if (flag)
			{
				return new CodeMethodInvokeExpression(new CodeTypeReferenceExpression(base.GetType()), "GetConnectionString", new CodeExpression[]
				{
					new CodePrimitiveExpression(text)
				});
			}
			return new CodeMethodInvokeExpression(new CodeTypeReferenceExpression(base.GetType()), "GetConnectionStringProviderName", new CodeExpression[]
			{
				new CodePrimitiveExpression(text)
			});
		}

		/// <summary>Returns a value from the &lt;<see langword="connectionStrings" />&gt; section of the Web.config file.</summary>
		/// <param name="target">The object that contains the expression.</param>
		/// <param name="entry">The property to which the expression is bound.</param>
		/// <param name="parsedData">The object that represents parsed data as returned by <see cref="M:System.Web.Compilation.ConnectionStringsExpressionBuilder.ParseExpression(System.String,System.Type,System.Web.Compilation.ExpressionBuilderContext)" />.</param>
		/// <param name="context">Properties for the control or page.</param>
		/// <returns>The <see cref="T:System.Object" /> associated with a key in the &lt;<see langword="connectionStrings" />&gt; section of the Web.config file.</returns>
		/// <exception cref="T:System.InvalidOperationException">The connection string name could not be found in the Web.config file.</exception>
		// Token: 0x0600643B RID: 25659 RVA: 0x0015FB70 File Offset: 0x0015DD70
		public override object EvaluateExpression(object target, BoundPropertyEntry entry, object parsedData, ExpressionBuilderContext context)
		{
			Pair pair = (Pair)parsedData;
			string text = (string)pair.First;
			bool flag = (bool)pair.Second;
			ConnectionStringSettings connectionStringSettings = ConfigurationManager.ConnectionStrings[text];
			if (flag)
			{
				return ConnectionStringsExpressionBuilder.GetConnectionString(text);
			}
			return ConnectionStringsExpressionBuilder.GetConnectionStringProviderName(text);
		}

		/// <summary>Returns the connection string provider from the &lt;<see langword="connectionStrings" />&gt; section of the Web.config file.</summary>
		/// <param name="connectionStringName">The name of the connection string.</param>
		/// <returns>The provider as a <see cref="T:System.String" /> for this connection string name.</returns>
		/// <exception cref="T:System.InvalidOperationException">The connection string name could not be found in the Web.config file.</exception>
		// Token: 0x0600643C RID: 25660 RVA: 0x0015FBB8 File Offset: 0x0015DDB8
		public static string GetConnectionStringProviderName(string connectionStringName)
		{
			ConnectionStringSettings connectionStringSettings = ConfigurationManager.ConnectionStrings[connectionStringName];
			if (connectionStringSettings == null)
			{
				throw new InvalidOperationException(SR.GetString("Connection_string_not_found", new object[] { connectionStringName }));
			}
			return connectionStringSettings.ProviderName;
		}

		/// <summary>Returns a connection string from the &lt;<see langword="connectionStrings" />&gt; section of the Web.config file.</summary>
		/// <param name="connectionStringName">The name of the connection string.</param>
		/// <returns>The connection string as a <see cref="T:System.String" /> for this connection string name.</returns>
		/// <exception cref="T:System.InvalidOperationException">The connection string name could not be found in the Web.config file.</exception>
		// Token: 0x0600643D RID: 25661 RVA: 0x0015FBF4 File Offset: 0x0015DDF4
		public static string GetConnectionString(string connectionStringName)
		{
			ConnectionStringSettings connectionStringSettings = ConfigurationManager.ConnectionStrings[connectionStringName];
			if (connectionStringSettings == null)
			{
				throw new InvalidOperationException(SR.GetString("Connection_string_not_found", new object[] { connectionStringName }));
			}
			return connectionStringSettings.ConnectionString;
		}
	}
}
