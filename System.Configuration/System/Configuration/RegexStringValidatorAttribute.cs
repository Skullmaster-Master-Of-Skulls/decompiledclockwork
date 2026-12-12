using System;

namespace System.Configuration
{
	/// <summary>Declaratively instructs the .NET Framework to perform string validation on a configuration property using a regular expression. This class cannot be inherited.</summary>
	// Token: 0x02000083 RID: 131
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class RegexStringValidatorAttribute : ConfigurationValidatorAttribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.RegexStringValidatorAttribute" /> object.</summary>
		/// <param name="regex">The string to use for regular expression validation.</param>
		// Token: 0x060004EC RID: 1260 RVA: 0x00019E8E File Offset: 0x0001808E
		public RegexStringValidatorAttribute(string regex)
		{
			this._regex = regex;
		}

		/// <summary>Gets an instance of the <see cref="T:System.Configuration.RegexStringValidator" /> class.</summary>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationValidatorBase" /> validator instance.</returns>
		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x00019E9D File Offset: 0x0001809D
		public override ConfigurationValidatorBase ValidatorInstance
		{
			get
			{
				return new RegexStringValidator(this._regex);
			}
		}

		/// <summary>Gets the string used to perform regular-expression validation.</summary>
		/// <returns>The string containing the regular expression used to filter the string assigned to the decorated configuration-element property.</returns>
		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x00019EAA File Offset: 0x000180AA
		public string Regex
		{
			get
			{
				return this._regex;
			}
		}

		// Token: 0x040002DB RID: 731
		private string _regex;
	}
}
