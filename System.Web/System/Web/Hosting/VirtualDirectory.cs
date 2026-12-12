using System;
using System.Collections;

namespace System.Web.Hosting
{
	/// <summary>Represents a directory object in a virtual file or resource space.</summary>
	// Token: 0x020007ED RID: 2029
	public abstract class VirtualDirectory : VirtualFileBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Hosting.VirtualDirectory" /> class. </summary>
		/// <param name="virtualPath">The virtual path to the resource represented by this instance.</param>
		// Token: 0x060060D8 RID: 24792 RVA: 0x0014DEB3 File Offset: 0x0014C0B3
		protected VirtualDirectory(string virtualPath)
		{
			this._virtualPath = global::System.Web.VirtualPath.CreateTrailingSlash(virtualPath);
		}

		/// <summary>Gets a value that indicates that this is a virtual resource that should be treated as a directory.</summary>
		/// <returns>Always <see langword="true" />.</returns>
		// Token: 0x17001B8D RID: 7053
		// (get) Token: 0x060060D9 RID: 24793 RVA: 0x000097B7 File Offset: 0x000079B7
		public override bool IsDirectory
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets a list of all the subdirectories contained in this directory.</summary>
		/// <returns>An object implementing the <see cref="T:System.Collections.IEnumerable" /> interface containing <see cref="T:System.Web.Hosting.VirtualDirectory" /> objects.</returns>
		// Token: 0x17001B8E RID: 7054
		// (get) Token: 0x060060DA RID: 24794
		public abstract IEnumerable Directories { get; }

		/// <summary>Gets a list of all files contained in this directory.</summary>
		/// <returns>An object implementing the <see cref="T:System.Collections.IEnumerable" /> interface containing <see cref="T:System.Web.Hosting.VirtualFile" /> objects.</returns>
		// Token: 0x17001B8F RID: 7055
		// (get) Token: 0x060060DB RID: 24795
		public abstract IEnumerable Files { get; }

		/// <summary>Gets a list of the files and subdirectories contained in this virtual directory.</summary>
		/// <returns>An object implementing the <see cref="T:System.Collections.IEnumerable" /> interface containing <see cref="T:System.Web.Hosting.VirtualFile" /> and <see cref="T:System.Web.Hosting.VirtualDirectory" /> objects.</returns>
		// Token: 0x17001B90 RID: 7056
		// (get) Token: 0x060060DC RID: 24796
		public abstract IEnumerable Children { get; }
	}
}
