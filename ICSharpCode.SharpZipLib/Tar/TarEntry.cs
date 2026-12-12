using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.Tar
{
	/// <summary>
	/// This class represents an entry in a Tar archive. It consists
	/// of the entry's header, as well as the entry's File. Entries
	/// can be instantiated in one of three ways, depending on how
	/// they are to be used.
	/// <p>
	/// TarEntries that are created from the header bytes read from
	/// an archive are instantiated with the TarEntry( byte[] )
	/// constructor. These entries will be used when extracting from
	/// or listing the contents of an archive. These entries have their
	/// header filled in using the header bytes. They also set the File
	/// to null, since they reference an archive entry not a file.</p>
	/// <p>
	/// TarEntries that are created from files that are to be written
	/// into an archive are instantiated with the CreateEntryFromFile(string)
	/// pseudo constructor. These entries have their header filled in using
	/// the File's information. They also keep a reference to the File
	/// for convenience when writing entries.</p>
	/// <p>
	/// Finally, TarEntries can be constructed from nothing but a name.
	/// This allows the programmer to construct the entry by hand, for
	/// instance when only an InputStream is available for writing to
	/// the archive, and the header information is constructed from
	/// other information. In this case the header fields are set to
	/// defaults and the File is set to null.</p>
	/// <see cref="P:ICSharpCode.SharpZipLib.Tar.TarEntry.TarHeader" />
	/// </summary>
	// Token: 0x0200003B RID: 59
	public class TarEntry : ICloneable
	{
		/// <summary>
		/// Initialise a default instance of <see cref="T:ICSharpCode.SharpZipLib.Tar.TarEntry" />.
		/// </summary>
		// Token: 0x06000232 RID: 562 RVA: 0x0000E3F4 File Offset: 0x0000D3F4
		private TarEntry()
		{
			this.header = new TarHeader();
		}

		/// <summary>
		/// Construct an entry from an archive's header bytes. File is set
		/// to null.
		/// </summary>
		/// <param name="headerBuffer">
		/// The header bytes from a tar archive entry.
		/// </param>
		// Token: 0x06000233 RID: 563 RVA: 0x0000E407 File Offset: 0x0000D407
		public TarEntry(byte[] headerBuffer)
		{
			this.header = new TarHeader();
			this.header.ParseBuffer(headerBuffer);
		}

		/// <summary>
		/// Construct a TarEntry using the <paramref name="header">header</paramref> provided
		/// </summary>
		/// <param name="header">Header details for entry</param>
		// Token: 0x06000234 RID: 564 RVA: 0x0000E426 File Offset: 0x0000D426
		public TarEntry(TarHeader header)
		{
			if (header == null)
			{
				throw new ArgumentNullException("header");
			}
			this.header = (TarHeader)header.Clone();
		}

		/// <summary>
		/// Clone this tar entry.
		/// </summary>
		/// <returns>Returns a clone of this entry.</returns>
		// Token: 0x06000235 RID: 565 RVA: 0x0000E450 File Offset: 0x0000D450
		public object Clone()
		{
			return new TarEntry
			{
				file = this.file,
				header = (TarHeader)this.header.Clone(),
				Name = this.Name
			};
		}

		/// <summary>
		/// Construct an entry with only a <paramref name="name">name</paramref>.
		/// This allows the programmer to construct the entry's header "by hand". 
		/// </summary>
		/// <param name="name">The name to use for the entry</param>
		/// <returns>Returns the newly created <see cref="T:ICSharpCode.SharpZipLib.Tar.TarEntry" /></returns>
		// Token: 0x06000236 RID: 566 RVA: 0x0000E494 File Offset: 0x0000D494
		public static TarEntry CreateTarEntry(string name)
		{
			TarEntry tarEntry = new TarEntry();
			TarEntry.NameTarHeader(tarEntry.header, name);
			return tarEntry;
		}

		/// <summary>
		/// Construct an entry for a file. File is set to file, and the
		/// header is constructed from information from the file.
		/// </summary>
		/// <param name="fileName">The file name that the entry represents.</param>
		/// <returns>Returns the newly created <see cref="T:ICSharpCode.SharpZipLib.Tar.TarEntry" /></returns>
		// Token: 0x06000237 RID: 567 RVA: 0x0000E4B4 File Offset: 0x0000D4B4
		public static TarEntry CreateEntryFromFile(string fileName)
		{
			TarEntry tarEntry = new TarEntry();
			tarEntry.GetFileTarHeader(tarEntry.header, fileName);
			return tarEntry;
		}

		/// <summary>
		/// Determine if the two entries are equal. Equality is determined
		/// by the header names being equal.
		/// </summary>
		/// <param name="obj">The <see cref="T:System.Object" /> to compare with the current Object.</param>
		/// <returns>
		/// True if the entries are equal; false if not.
		/// </returns>
		// Token: 0x06000238 RID: 568 RVA: 0x0000E4D8 File Offset: 0x0000D4D8
		public override bool Equals(object obj)
		{
			TarEntry tarEntry = obj as TarEntry;
			return tarEntry != null && this.Name.Equals(tarEntry.Name);
		}

		/// <summary>
		/// Derive a Hash value for the current <see cref="T:System.Object" />
		/// </summary>
		/// <returns>A Hash code for the current <see cref="T:System.Object" /></returns>
		// Token: 0x06000239 RID: 569 RVA: 0x0000E502 File Offset: 0x0000D502
		public override int GetHashCode()
		{
			return this.Name.GetHashCode();
		}

		/// <summary>
		/// Determine if the given entry is a descendant of this entry.
		/// Descendancy is determined by the name of the descendant
		/// starting with this entry's name.
		/// </summary>
		/// <param name="toTest">
		/// Entry to be checked as a descendent of this.
		/// </param>
		/// <returns>
		/// True if entry is a descendant of this.
		/// </returns>
		// Token: 0x0600023A RID: 570 RVA: 0x0000E50F File Offset: 0x0000D50F
		public bool IsDescendent(TarEntry toTest)
		{
			if (toTest == null)
			{
				throw new ArgumentNullException("toTest");
			}
			return toTest.Name.StartsWith(this.Name);
		}

		/// <summary>
		/// Get this entry's header.
		/// </summary>
		/// <returns>
		/// This entry's TarHeader.
		/// </returns>
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600023B RID: 571 RVA: 0x0000E530 File Offset: 0x0000D530
		public TarHeader TarHeader
		{
			get
			{
				return this.header;
			}
		}

		/// <summary>
		/// Get/Set this entry's name.
		/// </summary>
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600023C RID: 572 RVA: 0x0000E538 File Offset: 0x0000D538
		// (set) Token: 0x0600023D RID: 573 RVA: 0x0000E545 File Offset: 0x0000D545
		public string Name
		{
			get
			{
				return this.header.Name;
			}
			set
			{
				this.header.Name = value;
			}
		}

		/// <summary>
		/// Get/set this entry's user id.
		/// </summary>
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600023E RID: 574 RVA: 0x0000E553 File Offset: 0x0000D553
		// (set) Token: 0x0600023F RID: 575 RVA: 0x0000E560 File Offset: 0x0000D560
		public int UserId
		{
			get
			{
				return this.header.UserId;
			}
			set
			{
				this.header.UserId = value;
			}
		}

		/// <summary>
		/// Get/set this entry's group id.
		/// </summary>
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000240 RID: 576 RVA: 0x0000E56E File Offset: 0x0000D56E
		// (set) Token: 0x06000241 RID: 577 RVA: 0x0000E57B File Offset: 0x0000D57B
		public int GroupId
		{
			get
			{
				return this.header.GroupId;
			}
			set
			{
				this.header.GroupId = value;
			}
		}

		/// <summary>
		/// Get/set this entry's user name.
		/// </summary>
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000242 RID: 578 RVA: 0x0000E589 File Offset: 0x0000D589
		// (set) Token: 0x06000243 RID: 579 RVA: 0x0000E596 File Offset: 0x0000D596
		public string UserName
		{
			get
			{
				return this.header.UserName;
			}
			set
			{
				this.header.UserName = value;
			}
		}

		/// <summary>
		/// Get/set this entry's group name.
		/// </summary>
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000244 RID: 580 RVA: 0x0000E5A4 File Offset: 0x0000D5A4
		// (set) Token: 0x06000245 RID: 581 RVA: 0x0000E5B1 File Offset: 0x0000D5B1
		public string GroupName
		{
			get
			{
				return this.header.GroupName;
			}
			set
			{
				this.header.GroupName = value;
			}
		}

		/// <summary>
		/// Convenience method to set this entry's group and user ids.
		/// </summary>
		/// <param name="userId">
		/// This entry's new user id.
		/// </param>
		/// <param name="groupId">
		/// This entry's new group id.
		/// </param>
		// Token: 0x06000246 RID: 582 RVA: 0x0000E5BF File Offset: 0x0000D5BF
		public void SetIds(int userId, int groupId)
		{
			this.UserId = userId;
			this.GroupId = groupId;
		}

		/// <summary>
		/// Convenience method to set this entry's group and user names.
		/// </summary>
		/// <param name="userName">
		/// This entry's new user name.
		/// </param>
		/// <param name="groupName">
		/// This entry's new group name.
		/// </param>
		// Token: 0x06000247 RID: 583 RVA: 0x0000E5CF File Offset: 0x0000D5CF
		public void SetNames(string userName, string groupName)
		{
			this.UserName = userName;
			this.GroupName = groupName;
		}

		/// <summary>
		/// Get/Set the modification time for this entry
		/// </summary>
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000248 RID: 584 RVA: 0x0000E5DF File Offset: 0x0000D5DF
		// (set) Token: 0x06000249 RID: 585 RVA: 0x0000E5EC File Offset: 0x0000D5EC
		public DateTime ModTime
		{
			get
			{
				return this.header.ModTime;
			}
			set
			{
				this.header.ModTime = value;
			}
		}

		/// <summary>
		/// Get this entry's file.
		/// </summary>
		/// <returns>
		/// This entry's file.
		/// </returns>
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600024A RID: 586 RVA: 0x0000E5FA File Offset: 0x0000D5FA
		public string File
		{
			get
			{
				return this.file;
			}
		}

		/// <summary>
		/// Get/set this entry's recorded file size.
		/// </summary>
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600024B RID: 587 RVA: 0x0000E602 File Offset: 0x0000D602
		// (set) Token: 0x0600024C RID: 588 RVA: 0x0000E60F File Offset: 0x0000D60F
		public long Size
		{
			get
			{
				return this.header.Size;
			}
			set
			{
				this.header.Size = value;
			}
		}

		/// <summary>
		/// Return true if this entry represents a directory, false otherwise
		/// </summary>
		/// <returns>
		/// True if this entry is a directory.
		/// </returns>
		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600024D RID: 589 RVA: 0x0000E620 File Offset: 0x0000D620
		public bool IsDirectory
		{
			get
			{
				if (this.file != null)
				{
					return Directory.Exists(this.file);
				}
				return this.header != null && (this.header.TypeFlag == 53 || this.Name.EndsWith("/"));
			}
		}

		/// <summary>
		/// Fill in a TarHeader with information from a File.
		/// </summary>
		/// <param name="header">
		/// The TarHeader to fill in.
		/// </param>
		/// <param name="file">
		/// The file from which to get the header information.
		/// </param>
		// Token: 0x0600024E RID: 590 RVA: 0x0000E670 File Offset: 0x0000D670
		public void GetFileTarHeader(TarHeader header, string file)
		{
			if (header == null)
			{
				throw new ArgumentNullException("header");
			}
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			this.file = file;
			string text = file;
			if (text.IndexOf(Environment.CurrentDirectory) == 0)
			{
				text = text.Substring(Environment.CurrentDirectory.Length);
			}
			text = text.Replace(Path.DirectorySeparatorChar, '/');
			while (text.StartsWith("/"))
			{
				text = text.Substring(1);
			}
			header.LinkName = string.Empty;
			header.Name = text;
			if (Directory.Exists(file))
			{
				header.Mode = 1003;
				header.TypeFlag = 53;
				if (header.Name.Length == 0 || header.Name[header.Name.Length - 1] != '/')
				{
					header.Name += "/";
				}
				header.Size = 0L;
			}
			else
			{
				header.Mode = 33216;
				header.TypeFlag = 48;
				header.Size = new FileInfo(file.Replace('/', Path.DirectorySeparatorChar)).Length;
			}
			header.ModTime = global::System.IO.File.GetLastWriteTime(file.Replace('/', Path.DirectorySeparatorChar)).ToUniversalTime();
			header.DevMajor = 0;
			header.DevMinor = 0;
		}

		/// <summary>
		/// Get entries for all files present in this entries directory.
		/// If this entry doesnt represent a directory zero entries are returned.
		/// </summary>
		/// <returns>
		/// An array of TarEntry's for this entry's children.
		/// </returns>
		// Token: 0x0600024F RID: 591 RVA: 0x0000E7BC File Offset: 0x0000D7BC
		public TarEntry[] GetDirectoryEntries()
		{
			if (this.file == null || !Directory.Exists(this.file))
			{
				return new TarEntry[0];
			}
			string[] fileSystemEntries = Directory.GetFileSystemEntries(this.file);
			TarEntry[] array = new TarEntry[fileSystemEntries.Length];
			for (int i = 0; i < fileSystemEntries.Length; i++)
			{
				array[i] = TarEntry.CreateEntryFromFile(fileSystemEntries[i]);
			}
			return array;
		}

		/// <summary>
		/// Write an entry's header information to a header buffer.
		/// </summary>
		/// <param name="outBuffer">
		/// The tar entry header buffer to fill in.
		/// </param>
		// Token: 0x06000250 RID: 592 RVA: 0x0000E814 File Offset: 0x0000D814
		public void WriteEntryHeader(byte[] outBuffer)
		{
			this.header.WriteHeader(outBuffer);
		}

		/// <summary>
		/// Convenience method that will modify an entry's name directly
		/// in place in an entry header buffer byte array.
		/// </summary>
		/// <param name="buffer">
		/// The buffer containing the entry header to modify.
		/// </param>
		/// <param name="newName">
		/// The new name to place into the header buffer.
		/// </param>
		// Token: 0x06000251 RID: 593 RVA: 0x0000E822 File Offset: 0x0000D822
		public static void AdjustEntryName(byte[] buffer, string newName)
		{
			TarHeader.GetNameBytes(newName, buffer, 0, 100);
		}

		/// <summary>
		/// Fill in a TarHeader given only the entry's name.
		/// </summary>
		/// <param name="header">
		/// The TarHeader to fill in.
		/// </param>
		/// <param name="name">
		/// The tar entry name.
		/// </param>
		// Token: 0x06000252 RID: 594 RVA: 0x0000E830 File Offset: 0x0000D830
		public static void NameTarHeader(TarHeader header, string name)
		{
			if (header == null)
			{
				throw new ArgumentNullException("header");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			bool flag = name.EndsWith("/");
			header.Name = name;
			header.Mode = (flag ? 1003 : 33216);
			header.UserId = 0;
			header.GroupId = 0;
			header.Size = 0L;
			header.ModTime = DateTime.UtcNow;
			header.TypeFlag = (flag ? 53 : 48);
			header.LinkName = string.Empty;
			header.UserName = string.Empty;
			header.GroupName = string.Empty;
			header.DevMajor = 0;
			header.DevMinor = 0;
		}

		/// <summary>
		/// The name of the file this entry represents or null if the entry is not based on a file.
		/// </summary>
		// Token: 0x04000184 RID: 388
		private string file;

		/// <summary>
		/// The entry's header information.
		/// </summary>
		// Token: 0x04000185 RID: 389
		private TarHeader header;
	}
}
