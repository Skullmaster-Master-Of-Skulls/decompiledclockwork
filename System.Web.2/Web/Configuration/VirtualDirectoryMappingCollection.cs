using System;
using System.Collections;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x02000263 RID: 611
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[Serializable]
	public sealed class VirtualDirectoryMappingCollection : NameObjectCollectionBase
	{
		// Token: 0x06002035 RID: 8245 RVA: 0x0008CC73 File Offset: 0x0008BC73
		public VirtualDirectoryMappingCollection()
			: base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x06002036 RID: 8246 RVA: 0x0008CC80 File Offset: 0x0008BC80
		public ICollection AllKeys
		{
			get
			{
				return base.BaseGetAllKeys();
			}
		}

		// Token: 0x170006F3 RID: 1779
		public VirtualDirectoryMapping this[string virtualDirectory]
		{
			get
			{
				virtualDirectory = VirtualDirectoryMappingCollection.ValidateVirtualDirectoryParameter(virtualDirectory);
				return this.Get(virtualDirectory);
			}
		}

		// Token: 0x170006F4 RID: 1780
		public VirtualDirectoryMapping this[int index]
		{
			get
			{
				return this.Get(index);
			}
		}

		// Token: 0x06002039 RID: 8249 RVA: 0x0008CCA2 File Offset: 0x0008BCA2
		public void Add(string virtualDirectory, VirtualDirectoryMapping mapping)
		{
			virtualDirectory = VirtualDirectoryMappingCollection.ValidateVirtualDirectoryParameter(virtualDirectory);
			if (mapping == null)
			{
				throw new ArgumentNullException("mapping");
			}
			if (this.Get(virtualDirectory) != null)
			{
				throw ExceptionUtil.ParameterInvalid("virtualDirectory");
			}
			mapping.SetVirtualDirectory(VirtualPath.CreateAbsoluteAllowNull(virtualDirectory));
			base.BaseAdd(virtualDirectory, mapping);
		}

		// Token: 0x0600203A RID: 8250 RVA: 0x0008CCE2 File Offset: 0x0008BCE2
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x0600203B RID: 8251 RVA: 0x0008CCEC File Offset: 0x0008BCEC
		public void CopyTo(VirtualDirectoryMapping[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			int count = this.Count;
			if (array.Length < count + index)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			int i = 0;
			int num = index;
			while (i < count)
			{
				array[num] = this.Get(i);
				i++;
				num++;
			}
		}

		// Token: 0x0600203C RID: 8252 RVA: 0x0008CD3D File Offset: 0x0008BD3D
		public VirtualDirectoryMapping Get(int index)
		{
			return (VirtualDirectoryMapping)base.BaseGet(index);
		}

		// Token: 0x0600203D RID: 8253 RVA: 0x0008CD4B File Offset: 0x0008BD4B
		public VirtualDirectoryMapping Get(string virtualDirectory)
		{
			virtualDirectory = VirtualDirectoryMappingCollection.ValidateVirtualDirectoryParameter(virtualDirectory);
			return (VirtualDirectoryMapping)base.BaseGet(virtualDirectory);
		}

		// Token: 0x0600203E RID: 8254 RVA: 0x0008CD61 File Offset: 0x0008BD61
		public string GetKey(int index)
		{
			return base.BaseGetKey(index);
		}

		// Token: 0x0600203F RID: 8255 RVA: 0x0008CD6A File Offset: 0x0008BD6A
		public void Remove(string virtualDirectory)
		{
			virtualDirectory = VirtualDirectoryMappingCollection.ValidateVirtualDirectoryParameter(virtualDirectory);
			base.BaseRemove(virtualDirectory);
		}

		// Token: 0x06002040 RID: 8256 RVA: 0x0008CD7B File Offset: 0x0008BD7B
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x06002041 RID: 8257 RVA: 0x0008CD84 File Offset: 0x0008BD84
		internal VirtualDirectoryMappingCollection Clone()
		{
			VirtualDirectoryMappingCollection virtualDirectoryMappingCollection = new VirtualDirectoryMappingCollection();
			for (int i = 0; i < this.Count; i++)
			{
				VirtualDirectoryMapping virtualDirectoryMapping = this[i];
				virtualDirectoryMappingCollection.Add(virtualDirectoryMapping.VirtualDirectory, virtualDirectoryMapping.Clone());
			}
			return virtualDirectoryMappingCollection;
		}

		// Token: 0x06002042 RID: 8258 RVA: 0x0008CDC4 File Offset: 0x0008BDC4
		private static string ValidateVirtualDirectoryParameter(string virtualDirectory)
		{
			VirtualPath virtualPath = VirtualPath.CreateAbsoluteAllowNull(virtualDirectory);
			return VirtualPath.GetVirtualPathString(virtualPath);
		}
	}
}
