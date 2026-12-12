using System;

namespace System.Web.Hosting
{
	/// <summary>Provides the core implementation for the <see cref="T:System.Web.Hosting.VirtualFile" /> and <see cref="T:System.Web.Hosting.VirtualDirectory" /> objects. An abstract class, it cannot be instantiated.</summary>
	// Token: 0x020007EB RID: 2027
	public abstract class VirtualFileBase : MarshalByRefObject
	{
		/// <summary>Gives a <see cref="T:System.Web.Hosting.VirtualFileBase" /> instance an infinite lifetime by preventing a lease from being created.</summary>
		/// <returns>Always <see langword="null" />.</returns>
		// Token: 0x060060CF RID: 24783 RVA: 0x0000298D File Offset: 0x00000B8D
		public override object InitializeLifetimeService()
		{
			return null;
		}

		/// <summary>Gets the display name of the virtual resource.</summary>
		/// <returns>The display name of the virtual file.</returns>
		// Token: 0x17001B88 RID: 7048
		// (get) Token: 0x060060D0 RID: 24784 RVA: 0x0014DE7D File Offset: 0x0014C07D
		public virtual string Name
		{
			get
			{
				return this._virtualPath.FileName;
			}
		}

		/// <summary>Gets the virtual file path.</summary>
		/// <returns>The path to the virtual file. </returns>
		// Token: 0x17001B89 RID: 7049
		// (get) Token: 0x060060D1 RID: 24785 RVA: 0x0014DE8A File Offset: 0x0014C08A
		public string VirtualPath
		{
			get
			{
				return this._virtualPath.VirtualPathString;
			}
		}

		// Token: 0x17001B8A RID: 7050
		// (get) Token: 0x060060D2 RID: 24786 RVA: 0x0014DE97 File Offset: 0x0014C097
		internal VirtualPath VirtualPathObject
		{
			get
			{
				return this._virtualPath;
			}
		}

		/// <summary>When overridden in a derived class, gets a value indicating whether the <see cref="T:System.Web.Hosting.VirtualFileBase" /> instance represents a virtual file or a virtual directory.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.Hosting.VirtualFileBase" /> instance is a virtual directory; otherwise, <see langword="false" /> if the <see cref="T:System.Web.Hosting.VirtualFileBase" /> instance is a virtual file.</returns>
		// Token: 0x17001B8B RID: 7051
		// (get) Token: 0x060060D3 RID: 24787
		public abstract bool IsDirectory { get; }

		// Token: 0x04003265 RID: 12901
		internal VirtualPath _virtualPath;
	}
}
