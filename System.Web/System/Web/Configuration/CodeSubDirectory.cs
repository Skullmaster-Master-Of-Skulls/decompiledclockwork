using System;
using System.ComponentModel;
using System.Configuration;
using System.Web.Compilation;
using System.Web.Hosting;
using System.Web.UI;
using System.Web.Util;

namespace System.Web.Configuration
{
	/// <summary>References a directory location that is used during compilation of a dynamic resource. This class cannot be inherited.</summary>
	// Token: 0x020006C1 RID: 1729
	public sealed class CodeSubDirectory : ConfigurationElement
	{
		// Token: 0x06005356 RID: 21334 RVA: 0x001249D8 File Offset: 0x00122BD8
		static CodeSubDirectory()
		{
			CodeSubDirectory._properties.Add(CodeSubDirectory._propDirectoryName);
		}

		// Token: 0x06005357 RID: 21335 RVA: 0x00117A5A File Offset: 0x00115C5A
		internal CodeSubDirectory()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.CodeSubDirectory" /> class.</summary>
		/// <param name="directoryName">A string value specifying the <see cref="T:System.Web.Configuration.CodeSubDirectory" /> reference.</param>
		// Token: 0x06005358 RID: 21336 RVA: 0x00124A18 File Offset: 0x00122C18
		public CodeSubDirectory(string directoryName)
		{
			this.DirectoryName = directoryName;
		}

		// Token: 0x170017B7 RID: 6071
		// (get) Token: 0x06005359 RID: 21337 RVA: 0x00124A27 File Offset: 0x00122C27
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return CodeSubDirectory._properties;
			}
		}

		/// <summary>Gets or sets the name of the directory that contains files compiled at run time.</summary>
		/// <returns>A string value specifying the name of the directory reference used during compilation.</returns>
		// Token: 0x170017B8 RID: 6072
		// (get) Token: 0x0600535A RID: 21338 RVA: 0x00124A2E File Offset: 0x00122C2E
		// (set) Token: 0x0600535B RID: 21339 RVA: 0x00124A40 File Offset: 0x00122C40
		[ConfigurationProperty("directoryName", IsRequired = true, IsKey = true, DefaultValue = "")]
		[TypeConverter(typeof(WhiteSpaceTrimStringConverter))]
		public string DirectoryName
		{
			get
			{
				return (string)base[CodeSubDirectory._propDirectoryName];
			}
			set
			{
				base[CodeSubDirectory._propDirectoryName] = value;
			}
		}

		// Token: 0x170017B9 RID: 6073
		// (get) Token: 0x0600535C RID: 21340 RVA: 0x00124A4E File Offset: 0x00122C4E
		internal string AssemblyName
		{
			get
			{
				return this.DirectoryName;
			}
		}

		// Token: 0x0600535D RID: 21341 RVA: 0x00124A58 File Offset: 0x00122C58
		internal void DoRuntimeValidation()
		{
			string directoryName = this.DirectoryName;
			if (BuildManager.IsPrecompiledApp)
			{
				return;
			}
			if (!Util.IsValidFileName(directoryName))
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_CodeSubDirectory", new object[] { directoryName }), base.ElementInformation.Properties["directoryName"].Source, base.ElementInformation.Properties["directoryName"].LineNumber);
			}
			VirtualPath virtualPath = HttpRuntime.CodeDirectoryVirtualPath.SimpleCombineWithDir(directoryName);
			if (!VirtualPathProvider.DirectoryExistsNoThrow(virtualPath))
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_CodeSubDirectory_Not_Exist", new object[] { virtualPath }), base.ElementInformation.Properties["directoryName"].Source, base.ElementInformation.Properties["directoryName"].LineNumber);
			}
			string text = virtualPath.MapPathInternal();
			FindFileData findFileData;
			FindFileData.FindFile(text, out findFileData);
			if (!StringUtil.EqualsIgnoreCase(directoryName, findFileData.FileNameLong))
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_CodeSubDirectory", new object[] { directoryName }), base.ElementInformation.Properties["directoryName"].Source, base.ElementInformation.Properties["directoryName"].LineNumber);
			}
			if (BuildManager.IsReservedAssemblyName(directoryName))
			{
				throw new ConfigurationErrorsException(SR.GetString("Reserved_AssemblyName", new object[] { directoryName }), base.ElementInformation.Properties["directoryName"].Source, base.ElementInformation.Properties["directoryName"].LineNumber);
			}
		}

		// Token: 0x04002BDF RID: 11231
		private const string dirNameAttribName = "directoryName";

		// Token: 0x04002BE0 RID: 11232
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002BE1 RID: 11233
		private static readonly ConfigurationProperty _propDirectoryName = new ConfigurationProperty("directoryName", typeof(string), null, StdValidatorsAndConverters.WhiteSpaceTrimStringConverter, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);
	}
}
