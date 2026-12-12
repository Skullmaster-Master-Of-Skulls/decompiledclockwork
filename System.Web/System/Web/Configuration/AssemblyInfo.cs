using System;
using System.Configuration;
using System.Reflection;

namespace System.Web.Configuration
{
	/// <summary>References an assembly to be linked to during compilation of a dynamic resource. This class cannot be inherited.</summary>
	// Token: 0x0200069A RID: 1690
	public sealed class AssemblyInfo : ConfigurationElement
	{
		// Token: 0x06005151 RID: 20817 RVA: 0x00117A14 File Offset: 0x00115C14
		internal void SetCompilationReference(CompilationSection compSection)
		{
			this._compilationSection = compSection;
		}

		// Token: 0x06005152 RID: 20818 RVA: 0x00117A1D File Offset: 0x00115C1D
		static AssemblyInfo()
		{
			AssemblyInfo._properties.Add(AssemblyInfo._propAssembly);
		}

		// Token: 0x06005153 RID: 20819 RVA: 0x00117A5A File Offset: 0x00115C5A
		internal AssemblyInfo()
		{
		}

		/// <summary>Creates an instance of an <see cref="T:System.Web.Configuration.AssemblyInfo" /> class.</summary>
		/// <param name="assemblyName">Specifies a comma-separated assembly name combination consisting of version, culture, and public-key tokens.</param>
		// Token: 0x06005154 RID: 20820 RVA: 0x00117A62 File Offset: 0x00115C62
		public AssemblyInfo(string assemblyName)
		{
			this.Assembly = assemblyName;
		}

		// Token: 0x17001754 RID: 5972
		// (get) Token: 0x06005155 RID: 20821 RVA: 0x00117A71 File Offset: 0x00115C71
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return AssemblyInfo._properties;
			}
		}

		/// <summary>Gets or sets an assembly reference to use during compilation of a dynamic resource.</summary>
		/// <returns>A comma-separated string value specifying the version, culture, and public-key tokens of an assembly.</returns>
		// Token: 0x17001755 RID: 5973
		// (get) Token: 0x06005156 RID: 20822 RVA: 0x00117A78 File Offset: 0x00115C78
		// (set) Token: 0x06005157 RID: 20823 RVA: 0x00117A8A File Offset: 0x00115C8A
		[ConfigurationProperty("assembly", IsRequired = true, IsKey = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string Assembly
		{
			get
			{
				return (string)base[AssemblyInfo._propAssembly];
			}
			set
			{
				base[AssemblyInfo._propAssembly] = value;
			}
		}

		// Token: 0x17001756 RID: 5974
		// (get) Token: 0x06005158 RID: 20824 RVA: 0x00117A98 File Offset: 0x00115C98
		// (set) Token: 0x06005159 RID: 20825 RVA: 0x00117ABA File Offset: 0x00115CBA
		internal Assembly[] AssemblyInternal
		{
			get
			{
				if (this._assembly == null)
				{
					this._assembly = this._compilationSection.LoadAssembly(this);
				}
				return this._assembly;
			}
			set
			{
				this._assembly = value;
			}
		}

		// Token: 0x04002AF6 RID: 10998
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002AF7 RID: 10999
		private static readonly ConfigurationProperty _propAssembly = new ConfigurationProperty("assembly", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey | ConfigurationPropertyOptions.IsAssemblyStringTransformationRequired);

		// Token: 0x04002AF8 RID: 11000
		private Assembly[] _assembly;

		// Token: 0x04002AF9 RID: 11001
		private CompilationSection _compilationSection;
	}
}
