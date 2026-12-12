using System;
using System.Configuration;
using System.Web.Compilation;

namespace System.Web.Configuration
{
	/// <summary>Retrieves a dynamic resource during compilation.</summary>
	// Token: 0x020006D7 RID: 1751
	public sealed class ExpressionBuilder : ConfigurationElement
	{
		// Token: 0x06005447 RID: 21575 RVA: 0x00127634 File Offset: 0x00125834
		static ExpressionBuilder()
		{
			ExpressionBuilder._properties.Add(ExpressionBuilder._propExpressionPrefix);
			ExpressionBuilder._properties.Add(ExpressionBuilder._propType);
		}

		// Token: 0x06005448 RID: 21576 RVA: 0x00117A5A File Offset: 0x00115C5A
		internal ExpressionBuilder()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.ExpressionBuilder" /> class. </summary>
		/// <param name="expressionPrefix">A string that identifies the type of expression to retrieve.</param>
		/// <param name="theType">A string that specifies the expression type.</param>
		// Token: 0x06005449 RID: 21577 RVA: 0x001276AC File Offset: 0x001258AC
		public ExpressionBuilder(string expressionPrefix, string theType)
		{
			this.ExpressionPrefix = expressionPrefix;
			this.Type = theType;
		}

		// Token: 0x17001802 RID: 6146
		// (get) Token: 0x0600544A RID: 21578 RVA: 0x001276C2 File Offset: 0x001258C2
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ExpressionBuilder._properties;
			}
		}

		/// <summary>Gets or sets a string that identifies the type of expression to retrieve.</summary>
		/// <returns>A string that identifies the type of expression to retrieve.</returns>
		// Token: 0x17001803 RID: 6147
		// (get) Token: 0x0600544B RID: 21579 RVA: 0x001276C9 File Offset: 0x001258C9
		// (set) Token: 0x0600544C RID: 21580 RVA: 0x001276DB File Offset: 0x001258DB
		[ConfigurationProperty("expressionPrefix", IsRequired = true, IsKey = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string ExpressionPrefix
		{
			get
			{
				return (string)base[ExpressionBuilder._propExpressionPrefix];
			}
			set
			{
				base[ExpressionBuilder._propExpressionPrefix] = value;
			}
		}

		/// <summary>Gets or sets a string that specifies the expression type.</summary>
		/// <returns>A string that specifies the expression type.</returns>
		// Token: 0x17001804 RID: 6148
		// (get) Token: 0x0600544D RID: 21581 RVA: 0x001276E9 File Offset: 0x001258E9
		// (set) Token: 0x0600544E RID: 21582 RVA: 0x001276FB File Offset: 0x001258FB
		[ConfigurationProperty("type", IsRequired = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string Type
		{
			get
			{
				return (string)base[ExpressionBuilder._propType];
			}
			set
			{
				base[ExpressionBuilder._propType] = value;
			}
		}

		// Token: 0x17001805 RID: 6149
		// (get) Token: 0x0600544F RID: 21583 RVA: 0x00127709 File Offset: 0x00125909
		internal Type TypeInternal
		{
			get
			{
				return CompilationUtil.LoadTypeWithChecks(this.Type, typeof(ExpressionBuilder), null, this, "type");
			}
		}

		// Token: 0x04002C44 RID: 11332
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002C45 RID: 11333
		private static readonly ConfigurationProperty _propExpressionPrefix = new ConfigurationProperty("expressionPrefix", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002C46 RID: 11334
		private static readonly ConfigurationProperty _propType = new ConfigurationProperty("type", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsTypeStringTransformationRequired);
	}
}
