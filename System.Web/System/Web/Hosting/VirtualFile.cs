using System;
using System.IO;

namespace System.Web.Hosting
{
	/// <summary>Represents a file object in a virtual file or resource space.</summary>
	// Token: 0x020007EC RID: 2028
	public abstract class VirtualFile : VirtualFileBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Hosting.VirtualFile" /> class. </summary>
		/// <param name="virtualPath">The virtual path to the resource represented by this instance. </param>
		// Token: 0x060060D5 RID: 24789 RVA: 0x0014DE9F File Offset: 0x0014C09F
		protected VirtualFile(string virtualPath)
		{
			this._virtualPath = global::System.Web.VirtualPath.Create(virtualPath);
		}

		/// <summary>Gets a value that indicates that this is a virtual resource that should be treated as a file.</summary>
		/// <returns>Always <see langword="false" />. </returns>
		// Token: 0x17001B8C RID: 7052
		// (get) Token: 0x060060D6 RID: 24790 RVA: 0x00007722 File Offset: 0x00005922
		public override bool IsDirectory
		{
			get
			{
				return false;
			}
		}

		/// <summary>When overridden in a derived class, returns a read-only stream to the virtual resource.</summary>
		/// <returns>A read-only stream to the virtual file.</returns>
		// Token: 0x060060D7 RID: 24791
		public abstract Stream Open();
	}
}
