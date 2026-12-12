using System;
using System.Xml.Serialization;

namespace System.Web.Services.Discovery
{
	/// <summary>Represents a file system directory path that should not be searched for references to add to a Web services discovery document.</summary>
	// Token: 0x020000BC RID: 188
	public sealed class ExcludePathInfo
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Discovery.ExcludePathInfo" /> class. </summary>
		// Token: 0x0600069D RID: 1693 RVA: 0x000020FD File Offset: 0x000002FD
		public ExcludePathInfo()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Discovery.ExcludePathInfo" /> class and specifies the file system path to exclude from searches. </summary>
		/// <param name="path">The path to exclude from searches.</param>
		// Token: 0x0600069E RID: 1694 RVA: 0x00035CD0 File Offset: 0x00033ED0
		public ExcludePathInfo(string path)
		{
			this.path = path;
		}

		/// <summary>Gets or sets the file system directory path that should not be searched for references to add to a discovery document.</summary>
		/// <returns>The file system directory path that should be excluded from searches.</returns>
		// Token: 0x170001BC RID: 444
		// (get) Token: 0x0600069F RID: 1695 RVA: 0x00035CDF File Offset: 0x00033EDF
		// (set) Token: 0x060006A0 RID: 1696 RVA: 0x00035CE7 File Offset: 0x00033EE7
		[XmlAttribute("path")]
		public string Path
		{
			get
			{
				return this.path;
			}
			set
			{
				this.path = value;
			}
		}

		// Token: 0x0400049D RID: 1181
		private string path;
	}
}
