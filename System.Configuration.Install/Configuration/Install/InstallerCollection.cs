using System;
using System.Collections;
using System.ComponentModel;

namespace System.Configuration.Install
{
	/// <summary>Contains a collection of installers to be run during an installation.</summary>
	// Token: 0x02000010 RID: 16
	public class InstallerCollection : CollectionBase
	{
		// Token: 0x06000073 RID: 115 RVA: 0x00004716 File Offset: 0x00002916
		internal InstallerCollection(Installer owner)
		{
			this.owner = owner;
		}

		/// <summary>Gets or sets an installer at the specified index.</summary>
		/// <param name="index">The zero-based index of the installer to get or set.</param>
		/// <returns>An <see cref="T:System.Configuration.Install.Installer" /> that represents the installer at the specified index.</returns>
		// Token: 0x17000017 RID: 23
		public Installer this[int index]
		{
			get
			{
				return (Installer)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		/// <summary>Adds the specified installer to this collection of installers.</summary>
		/// <param name="value">An <see cref="T:System.Configuration.Install.Installer" /> that represents the installer to add to the collection.</param>
		/// <returns>The zero-based index of the added installer.</returns>
		// Token: 0x06000076 RID: 118 RVA: 0x00004747 File Offset: 0x00002947
		public int Add(Installer value)
		{
			return base.List.Add(value);
		}

		/// <summary>Adds the specified collection of installers to this collection.</summary>
		/// <param name="value">An <see cref="T:System.Configuration.Install.InstallerCollection" /> that represents the installers to add to this collection.</param>
		// Token: 0x06000077 RID: 119 RVA: 0x00004758 File Offset: 0x00002958
		public void AddRange(InstallerCollection value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			int count = value.Count;
			for (int i = 0; i < count; i++)
			{
				this.Add(value[i]);
			}
		}

		/// <summary>Adds the specified array of installers to this collection.</summary>
		/// <param name="value">An array of type <see cref="T:System.Configuration.Install.Installer" /> that represents the installers to add to this collection.</param>
		// Token: 0x06000078 RID: 120 RVA: 0x00004794 File Offset: 0x00002994
		public void AddRange(Installer[] value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			for (int i = 0; i < value.Length; i++)
			{
				this.Add(value[i]);
			}
		}

		/// <summary>Determines whether the specified installer is included in collection.</summary>
		/// <param name="value">An <see cref="T:System.Configuration.Install.Installer" /> that represents the installer to look for.</param>
		/// <returns>
		///   <see langword="true" /> if the specified installer is in this collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000079 RID: 121 RVA: 0x000047C7 File Offset: 0x000029C7
		public bool Contains(Installer value)
		{
			return base.List.Contains(value);
		}

		/// <summary>Copies the items from the collection to an array, begining at the specified index.</summary>
		/// <param name="array">The array to copy to.</param>
		/// <param name="index">The index of the array at which to paste the collection.</param>
		// Token: 0x0600007A RID: 122 RVA: 0x000047D5 File Offset: 0x000029D5
		public void CopyTo(Installer[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		/// <summary>Determines the index of a specified installer in the collection.</summary>
		/// <param name="value">The <see cref="T:System.Configuration.Install.Installer" /> to locate in the collection.</param>
		/// <returns>The zero-based index of the installer in the collection.</returns>
		// Token: 0x0600007B RID: 123 RVA: 0x000047E4 File Offset: 0x000029E4
		public int IndexOf(Installer value)
		{
			return base.List.IndexOf(value);
		}

		/// <summary>Inserts the specified installer into the collection at the specified index.</summary>
		/// <param name="index">The zero-based index at which to insert the installer.</param>
		/// <param name="value">The <see cref="T:System.Configuration.Install.Installer" /> to insert.</param>
		// Token: 0x0600007C RID: 124 RVA: 0x000047F2 File Offset: 0x000029F2
		public void Insert(int index, Installer value)
		{
			base.List.Insert(index, value);
		}

		/// <summary>Removes the specified <see cref="T:System.Configuration.Install.Installer" /> from the collection.</summary>
		/// <param name="value">An <see cref="T:System.Configuration.Install.Installer" /> that represents the installer to remove.</param>
		// Token: 0x0600007D RID: 125 RVA: 0x00004801 File Offset: 0x00002A01
		public void Remove(Installer value)
		{
			base.List.Remove(value);
		}

		/// <summary>Performs additional custom processes before a new installer is inserted into the collection.</summary>
		/// <param name="index">The zero-based index at which to insert <paramref name="value" />.</param>
		/// <param name="value">The new value of the installer at <paramref name="index" />.</param>
		// Token: 0x0600007E RID: 126 RVA: 0x0000480F File Offset: 0x00002A0F
		protected override void OnInsert(int index, object value)
		{
			if (value == this.owner)
			{
				throw new ArgumentException(Res.GetString("CantAddSelf"));
			}
			bool traceVerbose = CompModSwitches.InstallerDesign.TraceVerbose;
			((Installer)value).parent = this.owner;
		}

		/// <summary>Performs additional custom processes before an installer is removed from the collection.</summary>
		/// <param name="index">The zero-based index at which <paramref name="value" /> can be found.</param>
		/// <param name="value">The installer to be removed from <paramref name="index" />.</param>
		// Token: 0x0600007F RID: 127 RVA: 0x00004846 File Offset: 0x00002A46
		protected override void OnRemove(int index, object value)
		{
			bool traceVerbose = CompModSwitches.InstallerDesign.TraceVerbose;
			((Installer)value).parent = null;
		}

		/// <summary>Performs additional custom processes before an existing installer is set to a new value.</summary>
		/// <param name="index">The zero-based index at which to replace <paramref name="oldValue" />.</param>
		/// <param name="oldValue">The value to replace with <paramref name="newValue" />.</param>
		/// <param name="newValue">The new value of the installer at <paramref name="index" />.</param>
		// Token: 0x06000080 RID: 128 RVA: 0x00004860 File Offset: 0x00002A60
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			if (newValue == this.owner)
			{
				throw new ArgumentException(Res.GetString("CantAddSelf"));
			}
			bool traceVerbose = CompModSwitches.InstallerDesign.TraceVerbose;
			((Installer)oldValue).parent = null;
			((Installer)newValue).parent = this.owner;
		}

		// Token: 0x040000C2 RID: 194
		private Installer owner;
	}
}
