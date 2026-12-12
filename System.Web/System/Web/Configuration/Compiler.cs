using System;
using System.CodeDom.Compiler;
using System.Configuration;
using System.Web.Compilation;

namespace System.Web.Configuration
{
	/// <summary>Defines a compiler that is used to support the compilation infrastructure of Web applications. This class cannot be inherited.</summary>
	// Token: 0x020006C3 RID: 1731
	public sealed class Compiler : ConfigurationElement
	{
		// Token: 0x060053A1 RID: 21409 RVA: 0x00125EB0 File Offset: 0x001240B0
		static Compiler()
		{
			Compiler._properties.Add(Compiler._propLanguage);
			Compiler._properties.Add(Compiler._propExtension);
			Compiler._properties.Add(Compiler._propType);
			Compiler._properties.Add(Compiler._propWarningLevel);
			Compiler._properties.Add(Compiler._propCompilerOptions);
		}

		// Token: 0x060053A2 RID: 21410 RVA: 0x00117A5A File Offset: 0x00115C5A
		internal Compiler()
		{
		}

		/// <summary>Creates an instance of a <see cref="T:System.Web.Configuration.Compiler" /> initialized to the provided values.</summary>
		/// <param name="compilerOptions">Lists additional compiler-specific options to pass during compilation.</param>
		/// <param name="extension">Provides a semicolon-separated list of file-name extensions used for dynamic code-behind files. For example, ".cs".</param>
		/// <param name="language">Provides a semicolon-separated list of languages used in dynamic compilation files. For example, "c#;cs;csharp".</param>
		/// <param name="type">Specifies a comma-separated class/assembly combination that indicates the .NET Framework class.</param>
		/// <param name="warningLevel">Specifies compiler warning levels.</param>
		// Token: 0x060053A3 RID: 21411 RVA: 0x00125FB8 File Offset: 0x001241B8
		public Compiler(string compilerOptions, string extension, string language, string type, int warningLevel)
			: this()
		{
			base[Compiler._propCompilerOptions] = compilerOptions;
			base[Compiler._propExtension] = extension;
			base[Compiler._propLanguage] = language;
			base[Compiler._propType] = type;
			base[Compiler._propWarningLevel] = warningLevel;
		}

		// Token: 0x170017D7 RID: 6103
		// (get) Token: 0x060053A4 RID: 21412 RVA: 0x0012600E File Offset: 0x0012420E
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return Compiler._properties;
			}
		}

		/// <summary>Gets a list of programming languages to use in dynamic compilation files.</summary>
		/// <returns>A value specifying the programming languages to use in dynamic compilation files.</returns>
		// Token: 0x170017D8 RID: 6104
		// (get) Token: 0x060053A5 RID: 21413 RVA: 0x00126015 File Offset: 0x00124215
		[ConfigurationProperty("language", DefaultValue = "", IsRequired = true, IsKey = true)]
		public string Language
		{
			get
			{
				return (string)base[Compiler._propLanguage];
			}
		}

		/// <summary>Gets a list of file-name extensions used for dynamic code-behind files. </summary>
		/// <returns>A value specifying the file-name extensions used for dynamic code-behind files, files in the code directory, and other referenced files.</returns>
		// Token: 0x170017D9 RID: 6105
		// (get) Token: 0x060053A6 RID: 21414 RVA: 0x00126027 File Offset: 0x00124227
		[ConfigurationProperty("extension", DefaultValue = "")]
		public string Extension
		{
			get
			{
				return (string)base[Compiler._propExtension];
			}
		}

		/// <summary>Gets the compiler type name of the language provider for dynamic compilation files. </summary>
		/// <returns>A value specifying the type name of the language compiler to use in dynamic compilation files.</returns>
		// Token: 0x170017DA RID: 6106
		// (get) Token: 0x060053A7 RID: 21415 RVA: 0x00126039 File Offset: 0x00124239
		[ConfigurationProperty("type", IsRequired = true, DefaultValue = "")]
		public string Type
		{
			get
			{
				return (string)base[Compiler._propType];
			}
		}

		// Token: 0x170017DB RID: 6107
		// (get) Token: 0x060053A8 RID: 21416 RVA: 0x0012604C File Offset: 0x0012424C
		internal CompilerType CompilerTypeInternal
		{
			get
			{
				if (this._compilerType == null)
				{
					lock (this)
					{
						if (this._compilerType == null)
						{
							Type type = CompilationUtil.LoadTypeWithChecks(this.Type, typeof(CodeDomProvider), null, this, "type");
							CompilerParameters compilerParameters = new CompilerParameters();
							compilerParameters.WarningLevel = this.WarningLevel;
							compilerParameters.TreatWarningsAsErrors = this.WarningLevel > 0;
							string compilerOptions = this.CompilerOptions;
							CompilationUtil.CheckCompilerOptionsAllowed(compilerOptions, true, base.ElementInformation.Properties["compilerOptions"].Source, base.ElementInformation.Properties["compilerOptions"].LineNumber);
							compilerParameters.CompilerOptions = compilerOptions;
							this._compilerType = new CompilerType(type, compilerParameters);
						}
					}
				}
				return this._compilerType;
			}
		}

		/// <summary>Gets the compiler warning level.</summary>
		/// <returns>A value specifying the compiler warning level.</returns>
		// Token: 0x170017DC RID: 6108
		// (get) Token: 0x060053A9 RID: 21417 RVA: 0x00126134 File Offset: 0x00124334
		[ConfigurationProperty("warningLevel", DefaultValue = 0)]
		[IntegerValidator(MinValue = 0, MaxValue = 4)]
		public int WarningLevel
		{
			get
			{
				return (int)base[Compiler._propWarningLevel];
			}
		}

		/// <summary>Gets a list of compiler-specific options to use during compilation.</summary>
		/// <returns>A value specifying the compiler-specific options to use during compilation. This is not a merged set but rather overrides any previously defined values in earlier configuration entries.</returns>
		// Token: 0x170017DD RID: 6109
		// (get) Token: 0x060053AA RID: 21418 RVA: 0x00126146 File Offset: 0x00124346
		[ConfigurationProperty("compilerOptions", DefaultValue = "")]
		public string CompilerOptions
		{
			get
			{
				return (string)base[Compiler._propCompilerOptions];
			}
		}

		// Token: 0x04002C08 RID: 11272
		private const string compilerOptionsAttribName = "compilerOptions";

		// Token: 0x04002C09 RID: 11273
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002C0A RID: 11274
		private static readonly ConfigurationProperty _propLanguage = new ConfigurationProperty("language", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002C0B RID: 11275
		private static readonly ConfigurationProperty _propExtension = new ConfigurationProperty("extension", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002C0C RID: 11276
		private static readonly ConfigurationProperty _propType = new ConfigurationProperty("type", typeof(string), string.Empty, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsTypeStringTransformationRequired);

		// Token: 0x04002C0D RID: 11277
		private static readonly ConfigurationProperty _propWarningLevel = new ConfigurationProperty("warningLevel", typeof(int), 0, null, new IntegerValidator(0, 4), ConfigurationPropertyOptions.None);

		// Token: 0x04002C0E RID: 11278
		private static readonly ConfigurationProperty _propCompilerOptions = new ConfigurationProperty("compilerOptions", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002C0F RID: 11279
		private CompilerType _compilerType;
	}
}
