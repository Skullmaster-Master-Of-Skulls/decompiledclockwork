using System;
using System.CodeDom.Compiler;

namespace System.Xml.Xsl
{
	/// <summary>Specifies the XSLT features to support during execution of the XSLT style sheet.</summary>
	// Token: 0x020002DF RID: 735
	public sealed class XsltSettings
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Xsl.XsltSettings" /> class with default settings.</summary>
		// Token: 0x06002C07 RID: 11271 RVA: 0x000E8958 File Offset: 0x000E6B58
		public XsltSettings()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Xsl.XsltSettings" /> class with the specified settings.</summary>
		/// <param name="enableDocumentFunction">
		///       <see langword="true" /> to enable support for the XSLT document() function; otherwise, <see langword="false" />.</param>
		/// <param name="enableScript">
		///       <see langword="true" /> to enable support for embedded scripts blocks; otherwise, <see langword="false" />.</param>
		// Token: 0x06002C08 RID: 11272 RVA: 0x000E8967 File Offset: 0x000E6B67
		public XsltSettings(bool enableDocumentFunction, bool enableScript)
		{
			this.enableDocumentFunction = enableDocumentFunction;
			this.enableScript = enableScript;
		}

		/// <summary>Gets an <see cref="T:System.Xml.Xsl.XsltSettings" /> object with default settings. Support for the XSLT document() function and embedded script blocks is disabled.</summary>
		/// <returns>An <see cref="T:System.Xml.Xsl.XsltSettings" /> object with the <see cref="P:System.Xml.Xsl.XsltSettings.EnableDocumentFunction" /> and <see cref="P:System.Xml.Xsl.XsltSettings.EnableScript" /> properties set to <see langword="false" />.</returns>
		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x06002C09 RID: 11273 RVA: 0x000E8984 File Offset: 0x000E6B84
		public static XsltSettings Default
		{
			get
			{
				return new XsltSettings(false, false);
			}
		}

		/// <summary>Gets an <see cref="T:System.Xml.Xsl.XsltSettings" /> object that enables support for the XSLT document() function and embedded script blocks.</summary>
		/// <returns>An <see cref="T:System.Xml.Xsl.XsltSettings" /> object with the <see cref="P:System.Xml.Xsl.XsltSettings.EnableDocumentFunction" /> and <see cref="P:System.Xml.Xsl.XsltSettings.EnableScript" /> properties set to <see langword="true" />.</returns>
		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x06002C0A RID: 11274 RVA: 0x000E898D File Offset: 0x000E6B8D
		public static XsltSettings TrustedXslt
		{
			get
			{
				return new XsltSettings(true, true);
			}
		}

		/// <summary>Gets or sets a value indicating whether to enable support for the XSLT document() function.</summary>
		/// <returns>
		///     <see langword="true" /> to support the XSLT document() function; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x06002C0B RID: 11275 RVA: 0x000E8996 File Offset: 0x000E6B96
		// (set) Token: 0x06002C0C RID: 11276 RVA: 0x000E899E File Offset: 0x000E6B9E
		public bool EnableDocumentFunction
		{
			get
			{
				return this.enableDocumentFunction;
			}
			set
			{
				this.enableDocumentFunction = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether to enable support for embedded script blocks.</summary>
		/// <returns>
		///     <see langword="true" /> to support script blocks in XSLT style sheets; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x06002C0D RID: 11277 RVA: 0x000E89A7 File Offset: 0x000E6BA7
		// (set) Token: 0x06002C0E RID: 11278 RVA: 0x000E89AF File Offset: 0x000E6BAF
		public bool EnableScript
		{
			get
			{
				return this.enableScript;
			}
			set
			{
				this.enableScript = value;
			}
		}

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x06002C0F RID: 11279 RVA: 0x000E89B8 File Offset: 0x000E6BB8
		// (set) Token: 0x06002C10 RID: 11280 RVA: 0x000E89C0 File Offset: 0x000E6BC0
		internal bool CheckOnly
		{
			get
			{
				return this.checkOnly;
			}
			set
			{
				this.checkOnly = value;
			}
		}

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x06002C11 RID: 11281 RVA: 0x000E89C9 File Offset: 0x000E6BC9
		// (set) Token: 0x06002C12 RID: 11282 RVA: 0x000E89D1 File Offset: 0x000E6BD1
		internal bool IncludeDebugInformation
		{
			get
			{
				return this.includeDebugInformation;
			}
			set
			{
				this.includeDebugInformation = value;
			}
		}

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x06002C13 RID: 11283 RVA: 0x000E89DA File Offset: 0x000E6BDA
		// (set) Token: 0x06002C14 RID: 11284 RVA: 0x000E89E2 File Offset: 0x000E6BE2
		internal int WarningLevel
		{
			get
			{
				return this.warningLevel;
			}
			set
			{
				this.warningLevel = value;
			}
		}

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x06002C15 RID: 11285 RVA: 0x000E89EB File Offset: 0x000E6BEB
		// (set) Token: 0x06002C16 RID: 11286 RVA: 0x000E89F3 File Offset: 0x000E6BF3
		internal bool TreatWarningsAsErrors
		{
			get
			{
				return this.treatWarningsAsErrors;
			}
			set
			{
				this.treatWarningsAsErrors = value;
			}
		}

		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x06002C17 RID: 11287 RVA: 0x000E89FC File Offset: 0x000E6BFC
		// (set) Token: 0x06002C18 RID: 11288 RVA: 0x000E8A04 File Offset: 0x000E6C04
		internal TempFileCollection TempFiles
		{
			get
			{
				return this.tempFiles;
			}
			set
			{
				this.tempFiles = value;
			}
		}

		// Token: 0x0400133B RID: 4923
		private bool enableDocumentFunction;

		// Token: 0x0400133C RID: 4924
		private bool enableScript;

		// Token: 0x0400133D RID: 4925
		private bool checkOnly;

		// Token: 0x0400133E RID: 4926
		private bool includeDebugInformation;

		// Token: 0x0400133F RID: 4927
		private int warningLevel = -1;

		// Token: 0x04001340 RID: 4928
		private bool treatWarningsAsErrors;

		// Token: 0x04001341 RID: 4929
		private TempFileCollection tempFiles;
	}
}
