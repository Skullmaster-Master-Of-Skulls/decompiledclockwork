using System;

namespace System.Web.Compilation
{
	/// <summary>Specifies the prefix attribute to use for the expression builder. This class cannot be inherited. </summary>
	// Token: 0x0200083C RID: 2108
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public sealed class ExpressionPrefixAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Compilation.ExpressionPrefixAttribute" /> class.</summary>
		/// <param name="expressionPrefix">The prefix of the current <see cref="T:System.Web.Compilation.ExpressionBuilder" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="expressionPrefix" /> is null or an empty string ("").</exception>
		// Token: 0x06006488 RID: 25736 RVA: 0x0016045D File Offset: 0x0015E65D
		public ExpressionPrefixAttribute(string expressionPrefix)
		{
			if (string.IsNullOrEmpty(expressionPrefix))
			{
				throw new ArgumentNullException("expressionPrefix");
			}
			this._expressionPrefix = expressionPrefix;
		}

		/// <summary>Gets the prefix value for the current <see cref="T:System.Web.Compilation.ExpressionBuilder" /> object.</summary>
		/// <returns>The expression prefix for the configured <see cref="T:System.Web.Compilation.ExpressionBuilder" />.</returns>
		// Token: 0x17001C52 RID: 7250
		// (get) Token: 0x06006489 RID: 25737 RVA: 0x0016047F File Offset: 0x0015E67F
		public string ExpressionPrefix
		{
			get
			{
				return this._expressionPrefix;
			}
		}

		// Token: 0x040033E2 RID: 13282
		private string _expressionPrefix;
	}
}
