using System;
using System.Collections;
using System.Collections.Specialized;
using System.Web.Util;

namespace System.Web.Configuration
{
	/// <summary>Contains a collection of <see cref="T:System.Web.Configuration.VirtualDirectoryMapping" /> objects. This class cannot be inherited.</summary>
	// Token: 0x0200076F RID: 1903
	[Serializable]
	public sealed class VirtualDirectoryMappingCollection : NameObjectCollectionBase
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Web.Configuration.VirtualDirectoryMappingCollection" /> class.</summary>
		// Token: 0x06005BA7 RID: 23463 RVA: 0x0001634B File Offset: 0x0001454B
		public VirtualDirectoryMappingCollection()
			: base(StringComparer.OrdinalIgnoreCase)
		{
		}

		/// <summary>Returns a string array that contains all the keys in the <see cref="T:System.Web.Configuration.VirtualDirectoryMappingCollection" /> instance.</summary>
		/// <returns>A string array that contains all the keys in the <see cref="T:System.Web.Configuration.VirtualDirectoryMappingCollection" /> instance.</returns>
		// Token: 0x17001ADE RID: 6878
		// (get) Token: 0x06005BA8 RID: 23464 RVA: 0x00016A4D File Offset: 0x00014C4D
		public ICollection AllKeys
		{
			get
			{
				return base.BaseGetAllKeys();
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Configuration.VirtualDirectoryMapping" /> object based on the specified virtual directory name.</summary>
		/// <param name="virtualDirectory">A string that contains the name of the <see cref="T:System.Web.Configuration.VirtualDirectoryMapping" /> object.</param>
		/// <returns>A <see cref="T:System.Web.Configuration.VirtualDirectoryMapping" /> object.</returns>
		// Token: 0x17001ADF RID: 6879
		public VirtualDirectoryMapping this[string virtualDirectory]
		{
			get
			{
				virtualDirectory = VirtualDirectoryMappingCollection.ValidateVirtualDirectoryParameter(virtualDirectory);
				return this.Get(virtualDirectory);
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Configuration.VirtualDirectoryMapping" /> object at the specified index location.</summary>
		/// <param name="index">An integer value that specifies a particular <see cref="T:System.Web.Configuration.VirtualDirectoryMapping" /> object within the <see cref="T:System.Web.Configuration.VirtualDirectoryMappingCollection" />.</param>
		/// <returns>A <see cref="T:System.Web.Configuration.VirtualDirectoryMapping" /> object.</returns>
		// Token: 0x17001AE0 RID: 6880
		public VirtualDirectoryMapping this[int index]
		{
			get
			{
				return this.Get(index);
			}
		}

		/// <summary>Adds a <see cref="T:System.Web.Configuration.VirtualDirectoryMapping" /> object to the <see cref="T:System.Web.Configuration.VirtualDirectoryMappingCollection" /> instance.</summary>
		/// <param name="virtualDirectory">A <see cref="T:System.String" /> that contains the virtual directory path.</param>
		/// <param name="mapping">A <see cref="T:System.Web.Configuration.VirtualDirectoryMapping" /> object.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="mapping" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="virtualDirectory" /> already exists in the <see cref="T:System.Web.Configuration.VirtualDirectoryMappingCollection" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Web.Configuration.VirtualDirectoryMappingCollection" /> is read-only.</exception>
		// Token: 0x06005BAB RID: 23467 RVA: 0x0013D699 File Offset: 0x0013B899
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

		/// <summary>Clears all <see cref="T:System.Web.Configuration.VirtualDirectoryMapping" /> objects from the <see cref="T:System.Web.Configuration.VirtualDirectoryMappingCollection" /> instance.</summary>
		// Token: 0x06005BAC RID: 23468 RVA: 0x0013D6D9 File Offset: 0x0013B8D9
		public void Clear()
		{
			base.BaseClear();
		}

		/// <summary>Copies the entire <see cref="T:System.Web.Configuration.VirtualDirectoryMappingCollection" /> collection to a compatible one-dimensional <see cref="T:System.Array" />, starting at the specified index of the target array.</summary>
		/// <param name="array">A one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from the <see cref="T:System.Web.Configuration.VirtualDirectoryMappingCollection" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <see cref="P:System.Array.Length" /> property of <paramref name="array" /> is less than the value of <see cref="P:System.Collections.Specialized.NameObjectCollectionBase.Count" /> plus <paramref name="index" />.</exception>
		// Token: 0x06005BAD RID: 23469 RVA: 0x0013D6E4 File Offset: 0x0013B8E4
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

		/// <summary>Gets the specified <see cref="T:System.Web.Configuration.VirtualDirectoryMapping" /> collection element at the specified index.</summary>
		/// <param name="index">An integer value that specifies a particular <see cref="T:System.Web.Configuration.VirtualDirectoryMapping" /> object within the <see cref="T:System.Web.Configuration.VirtualDirectoryMappingCollection" />.</param>
		/// <returns>The <see cref="T:System.Web.Configuration.VirtualDirectoryMapping" /> element at the specified index.</returns>
		// Token: 0x06005BAE RID: 23470 RVA: 0x0013D735 File Offset: 0x0013B935
		public VirtualDirectoryMapping Get(int index)
		{
			return (VirtualDirectoryMapping)base.BaseGet(index);
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.VirtualDirectoryMapping" /> collection element based on the specified virtual-directory name.</summary>
		/// <param name="virtualDirectory">A string that contains the name of the <see cref="T:System.Web.Configuration.VirtualDirectoryMapping" /> object.</param>
		/// <returns>The <see cref="T:System.Web.Configuration.VirtualDirectoryMapping" /> element based on the specified virtual-directory name.</returns>
		// Token: 0x06005BAF RID: 23471 RVA: 0x0013D743 File Offset: 0x0013B943
		public VirtualDirectoryMapping Get(string virtualDirectory)
		{
			virtualDirectory = VirtualDirectoryMappingCollection.ValidateVirtualDirectoryParameter(virtualDirectory);
			return (VirtualDirectoryMapping)base.BaseGet(virtualDirectory);
		}

		/// <summary>Gets the key of the entry at the specified index of the <see cref="T:System.Web.Configuration.VirtualDirectoryMappingCollection" /> instance.</summary>
		/// <param name="index">An integer value that specifies a particular <see cref="T:System.Web.Configuration.VirtualDirectoryMapping" /> object within the <see cref="T:System.Web.Configuration.VirtualDirectoryMappingCollection" />.</param>
		/// <returns>A string that contains the name of the <see cref="T:System.Web.Configuration.VirtualDirectoryMapping" /> object.</returns>
		// Token: 0x06005BB0 RID: 23472 RVA: 0x000166A9 File Offset: 0x000148A9
		public string GetKey(int index)
		{
			return base.BaseGetKey(index);
		}

		/// <summary>Removes a <see cref="T:System.Web.Configuration.VirtualDirectoryMapping" /> object from the <see cref="T:System.Web.Configuration.VirtualDirectoryMappingCollection" /> instance.</summary>
		/// <param name="virtualDirectory">A string that contains the name of the <see cref="T:System.Web.Configuration.VirtualDirectoryMapping" /> object.</param>
		// Token: 0x06005BB1 RID: 23473 RVA: 0x0013D759 File Offset: 0x0013B959
		public void Remove(string virtualDirectory)
		{
			virtualDirectory = VirtualDirectoryMappingCollection.ValidateVirtualDirectoryParameter(virtualDirectory);
			base.BaseRemove(virtualDirectory);
		}

		/// <summary>Removes a <see cref="T:System.Web.Configuration.VirtualDirectoryMapping" /> object at the specified index from the <see cref="T:System.Web.Configuration.VirtualDirectoryMappingCollection" />.</summary>
		/// <param name="index">An integer value that specifies a particular <see cref="T:System.Web.Configuration.VirtualDirectoryMapping" /> object within the <see cref="T:System.Web.Configuration.VirtualDirectoryMappingCollection" />.</param>
		// Token: 0x06005BB2 RID: 23474 RVA: 0x0013D76A File Offset: 0x0013B96A
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x06005BB3 RID: 23475 RVA: 0x0013D774 File Offset: 0x0013B974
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

		// Token: 0x06005BB4 RID: 23476 RVA: 0x0013D7B4 File Offset: 0x0013B9B4
		private static string ValidateVirtualDirectoryParameter(string virtualDirectory)
		{
			VirtualPath virtualPath = VirtualPath.CreateAbsoluteAllowNull(virtualDirectory);
			return VirtualPath.GetVirtualPathString(virtualPath);
		}
	}
}
