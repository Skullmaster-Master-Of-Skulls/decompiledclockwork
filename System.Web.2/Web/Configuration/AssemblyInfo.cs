using System;
using System.Configuration;
using System.Reflection;
using System.Security.Permissions;

namespace System.Web.Configuration
{
	// Token: 0x0200019E RID: 414
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class AssemblyInfo : ConfigurationElement
	{
		// Token: 0x0600115F RID: 4447 RVA: 0x0004D96C File Offset: 0x0004C96C
		internal void SetCompilationReference(CompilationSection compSection)
		{
			this._compilationSection = compSection;
		}

		// Token: 0x06001160 RID: 4448 RVA: 0x0004D975 File Offset: 0x0004C975
		static AssemblyInfo()
		{
			AssemblyInfo._properties.Add(AssemblyInfo._propAssembly);
		}

		// Token: 0x06001161 RID: 4449 RVA: 0x0004D9B1 File Offset: 0x0004C9B1
		internal AssemblyInfo()
		{
		}

		// Token: 0x06001162 RID: 4450 RVA: 0x0004D9B9 File Offset: 0x0004C9B9
		public AssemblyInfo(string assemblyName)
		{
			this.Assembly = assemblyName;
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06001163 RID: 4451 RVA: 0x0004D9C8 File Offset: 0x0004C9C8
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return AssemblyInfo._properties;
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06001164 RID: 4452 RVA: 0x0004D9CF File Offset: 0x0004C9CF
		// (set) Token: 0x06001165 RID: 4453 RVA: 0x0004D9E1 File Offset: 0x0004C9E1
		[StringValidator(MinLength = 1)]
		[ConfigurationProperty("assembly", IsRequired = true, IsKey = true, DefaultValue = "")]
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

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06001166 RID: 4454 RVA: 0x0004D9EF File Offset: 0x0004C9EF
		// (set) Token: 0x06001167 RID: 4455 RVA: 0x0004DA11 File Offset: 0x0004CA11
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

		// Token: 0x040016A4 RID: 5796
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x040016A5 RID: 5797
		private static readonly ConfigurationProperty _propAssembly = new ConfigurationProperty("assembly", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x040016A6 RID: 5798
		private Assembly[] _assembly;

		// Token: 0x040016A7 RID: 5799
		private CompilationSection _compilationSection;
	}
}
