using System;
using System.Configuration;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web.Configuration
{
	/// <summary>Represents a protocol element in the Web services configuration file.</summary>
	// Token: 0x0200073D RID: 1853
	public sealed class ProtocolElement : ConfigurationElement
	{
		// Token: 0x06005948 RID: 22856 RVA: 0x00137300 File Offset: 0x00135500
		static ProtocolElement()
		{
			ProtocolElement._properties.Add(ProtocolElement._propName);
			ProtocolElement._properties.Add(ProtocolElement._propProcessHandlerType);
			ProtocolElement._properties.Add(ProtocolElement._propAppDomainHandlerType);
			ProtocolElement._properties.Add(ProtocolElement._propValidate);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.ProtocolElement" /> class.</summary>
		/// <param name="name">The protocol name.</param>
		// Token: 0x06005949 RID: 22857 RVA: 0x001373C7 File Offset: 0x001355C7
		public ProtocolElement(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("name");
			}
			base[ProtocolElement._propName] = name;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.ProtocolElement" /> class.</summary>
		// Token: 0x0600594A RID: 22858 RVA: 0x00117A5A File Offset: 0x00115C5A
		public ProtocolElement()
		{
		}

		// Token: 0x170019DE RID: 6622
		// (get) Token: 0x0600594B RID: 22859 RVA: 0x001373EE File Offset: 0x001355EE
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ProtocolElement._properties;
			}
		}

		/// <summary>Gets or sets the name of the protocol element.</summary>
		/// <returns>The name of the protocol element.</returns>
		// Token: 0x170019DF RID: 6623
		// (get) Token: 0x0600594C RID: 22860 RVA: 0x001373F5 File Offset: 0x001355F5
		// (set) Token: 0x0600594D RID: 22861 RVA: 0x00137407 File Offset: 0x00135607
		[ConfigurationProperty("name", IsRequired = true, IsKey = true)]
		[StringValidator(MinLength = 1)]
		public string Name
		{
			get
			{
				return (string)base[ProtocolElement._propName];
			}
			set
			{
				base[ProtocolElement._propName] = value;
			}
		}

		/// <summary>Gets or sets the process-handler type.</summary>
		/// <returns>The process-handler type.</returns>
		// Token: 0x170019E0 RID: 6624
		// (get) Token: 0x0600594E RID: 22862 RVA: 0x00137415 File Offset: 0x00135615
		// (set) Token: 0x0600594F RID: 22863 RVA: 0x00137427 File Offset: 0x00135627
		[ConfigurationProperty("processHandlerType")]
		public string ProcessHandlerType
		{
			get
			{
				return (string)base[ProtocolElement._propProcessHandlerType];
			}
			set
			{
				base[ProtocolElement._propProcessHandlerType] = value;
			}
		}

		/// <summary>Gets or sets the application-domain handler type.</summary>
		/// <returns>The application-domain handler type.</returns>
		// Token: 0x170019E1 RID: 6625
		// (get) Token: 0x06005950 RID: 22864 RVA: 0x00137435 File Offset: 0x00135635
		// (set) Token: 0x06005951 RID: 22865 RVA: 0x00137447 File Offset: 0x00135647
		[ConfigurationProperty("appDomainHandlerType")]
		public string AppDomainHandlerType
		{
			get
			{
				return (string)base[ProtocolElement._propAppDomainHandlerType];
			}
			set
			{
				base[ProtocolElement._propAppDomainHandlerType] = value;
			}
		}

		/// <summary>Represents the <see langword="Validate" /> attribute of the protocol element. </summary>
		/// <returns>The value of the <see langword="Validate" /> attribute of the protocol element.</returns>
		// Token: 0x170019E2 RID: 6626
		// (get) Token: 0x06005952 RID: 22866 RVA: 0x00137455 File Offset: 0x00135655
		// (set) Token: 0x06005953 RID: 22867 RVA: 0x00137467 File Offset: 0x00135667
		[ConfigurationProperty("validate", DefaultValue = false)]
		public bool Validate
		{
			get
			{
				return (bool)base[ProtocolElement._propValidate];
			}
			set
			{
				base[ProtocolElement._propValidate] = value;
			}
		}

		// Token: 0x06005954 RID: 22868 RVA: 0x0013747C File Offset: 0x0013567C
		private void ValidateTypes()
		{
			Type type;
			try
			{
				type = Type.GetType(this.ProcessHandlerType, true);
			}
			catch (Exception ex)
			{
				throw new ConfigurationErrorsException(ex.Message, ex, base.ElementInformation.Properties["ProcessHandlerType"].Source, base.ElementInformation.Properties["ProcessHandlerType"].LineNumber);
			}
			ConfigUtil.CheckAssignableType(typeof(ProcessProtocolHandler), type, this, "ProcessHandlerType");
			Type type2;
			try
			{
				type2 = Type.GetType(this.AppDomainHandlerType, true);
			}
			catch (Exception ex2)
			{
				throw new ConfigurationErrorsException(ex2.Message, ex2, base.ElementInformation.Properties["AppDomainHandlerType"].Source, base.ElementInformation.Properties["AppDomainHandlerType"].LineNumber);
			}
			ConfigUtil.CheckAssignableType(typeof(AppDomainProtocolHandler), type2, this, "AppDomainHandlerType");
		}

		// Token: 0x06005955 RID: 22869 RVA: 0x00137574 File Offset: 0x00135774
		protected override void PostDeserialize()
		{
			if (this.Validate)
			{
				this.ValidateTypes();
			}
		}

		// Token: 0x04002F58 RID: 12120
		private static readonly ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002F59 RID: 12121
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002F5A RID: 12122
		private static readonly ConfigurationProperty _propProcessHandlerType = new ConfigurationProperty("processHandlerType", typeof(string), null);

		// Token: 0x04002F5B RID: 12123
		private static readonly ConfigurationProperty _propAppDomainHandlerType = new ConfigurationProperty("appDomainHandlerType", typeof(string), null);

		// Token: 0x04002F5C RID: 12124
		private static readonly ConfigurationProperty _propValidate = new ConfigurationProperty("validate", typeof(bool), false);
	}
}
