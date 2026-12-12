using System;
using System.IO;
using ICSharpCode.SharpZipLib.Core;

namespace ICSharpCode.SharpZipLib.Zip
{
	/// <summary>
	/// Basic implementation of <see cref="T:ICSharpCode.SharpZipLib.Zip.IEntryFactory"></see>
	/// </summary>
	// Token: 0x0200007C RID: 124
	public class ZipEntryFactory : IEntryFactory
	{
		/// <summary>
		/// Initialise a new instance of the <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntryFactory" /> class.
		/// </summary>
		/// <remarks>A default <see cref="T:ICSharpCode.SharpZipLib.Core.INameTransform" />, and the LastWriteTime for files is used.</remarks>
		// Token: 0x060004D5 RID: 1237 RVA: 0x00018651 File Offset: 0x00017651
		public ZipEntryFactory()
		{
			this.nameTransform_ = new ZipNameTransform();
		}

		/// <summary>
		/// Initialise a new instance of <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntryFactory" /> using the specified <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntryFactory.TimeSetting" />
		/// </summary>
		/// <param name="timeSetting">The <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntryFactory.TimeSetting">time setting</see> to use when creating <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntry">Zip entries</see>.</param>
		// Token: 0x060004D6 RID: 1238 RVA: 0x00018676 File Offset: 0x00017676
		public ZipEntryFactory(ZipEntryFactory.TimeSetting timeSetting)
		{
			this.timeSetting_ = timeSetting;
			this.nameTransform_ = new ZipNameTransform();
		}

		/// <summary>
		/// Initialise a new instance of <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntryFactory" /> using the specified <see cref="T:System.DateTime" />
		/// </summary>
		/// <param name="time">The time to set all <see cref="P:ICSharpCode.SharpZipLib.Zip.ZipEntry.DateTime" /> values to.</param>
		// Token: 0x060004D7 RID: 1239 RVA: 0x000186A2 File Offset: 0x000176A2
		public ZipEntryFactory(DateTime time)
		{
			this.timeSetting_ = ZipEntryFactory.TimeSetting.Fixed;
			this.FixedDateTime = time;
			this.nameTransform_ = new ZipNameTransform();
		}

		/// <summary>
		/// Get / set the <see cref="T:ICSharpCode.SharpZipLib.Core.INameTransform" /> to be used when creating new <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntry" /> values.
		/// </summary>
		/// <remarks>
		/// Setting this property to null will cause a default <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipNameTransform">name transform</see> to be used.
		/// </remarks>
		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x000186D5 File Offset: 0x000176D5
		// (set) Token: 0x060004D9 RID: 1241 RVA: 0x000186DD File Offset: 0x000176DD
		public INameTransform NameTransform
		{
			get
			{
				return this.nameTransform_;
			}
			set
			{
				if (value == null)
				{
					this.nameTransform_ = new ZipNameTransform();
					return;
				}
				this.nameTransform_ = value;
			}
		}

		/// <summary>
		/// Get / set the <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntryFactory.TimeSetting" /> in use.
		/// </summary>
		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x000186F5 File Offset: 0x000176F5
		// (set) Token: 0x060004DB RID: 1243 RVA: 0x000186FD File Offset: 0x000176FD
		public ZipEntryFactory.TimeSetting Setting
		{
			get
			{
				return this.timeSetting_;
			}
			set
			{
				this.timeSetting_ = value;
			}
		}

		/// <summary>
		/// Get / set the <see cref="T:System.DateTime" /> value to use when <see cref="P:ICSharpCode.SharpZipLib.Zip.ZipEntryFactory.Setting" /> is set to <see cref="F:ICSharpCode.SharpZipLib.Zip.ZipEntryFactory.TimeSetting.Fixed" />
		/// </summary>
		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060004DC RID: 1244 RVA: 0x00018706 File Offset: 0x00017706
		// (set) Token: 0x060004DD RID: 1245 RVA: 0x0001870E File Offset: 0x0001770E
		public DateTime FixedDateTime
		{
			get
			{
				return this.fixedDateTime_;
			}
			set
			{
				if (value.Year < 1970)
				{
					throw new ArgumentException("Value is too old to be valid", "value");
				}
				this.fixedDateTime_ = value;
			}
		}

		/// <summary>
		/// A bitmask defining the attributes to be retrieved from the actual file.
		/// </summary>
		/// <remarks>The default is to get all possible attributes from the actual file.</remarks>
		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060004DE RID: 1246 RVA: 0x00018735 File Offset: 0x00017735
		// (set) Token: 0x060004DF RID: 1247 RVA: 0x0001873D File Offset: 0x0001773D
		public int GetAttributes
		{
			get
			{
				return this.getAttributes_;
			}
			set
			{
				this.getAttributes_ = value;
			}
		}

		/// <summary>
		/// A bitmask defining which attributes are to be set on.
		/// </summary>
		/// <remarks>By default no attributes are set on.</remarks>
		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x00018746 File Offset: 0x00017746
		// (set) Token: 0x060004E1 RID: 1249 RVA: 0x0001874E File Offset: 0x0001774E
		public int SetAttributes
		{
			get
			{
				return this.setAttributes_;
			}
			set
			{
				this.setAttributes_ = value;
			}
		}

		/// <summary>
		/// Get set a value indicating wether unidoce text should be set on.
		/// </summary>
		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x00018757 File Offset: 0x00017757
		// (set) Token: 0x060004E3 RID: 1251 RVA: 0x0001875F File Offset: 0x0001775F
		public bool IsUnicodeText
		{
			get
			{
				return this.isUnicodeText_;
			}
			set
			{
				this.isUnicodeText_ = value;
			}
		}

		/// <summary>
		/// Make a new <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntry" /> for a file.
		/// </summary>
		/// <param name="fileName">The name of the file to create a new entry for.</param>
		/// <returns>Returns a new <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntry" /> based on the <paramref name="fileName" />.</returns>
		// Token: 0x060004E4 RID: 1252 RVA: 0x00018768 File Offset: 0x00017768
		public ZipEntry MakeFileEntry(string fileName)
		{
			return this.MakeFileEntry(fileName, null, true);
		}

		/// <summary>
		/// Make a new <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntry" /> for a file.
		/// </summary>
		/// <param name="fileName">The name of the file to create a new entry for.</param>
		/// <param name="useFileSystem">If true entry detail is retrieved from the file system if the file exists.</param>
		/// <returns>Returns a new <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntry" /> based on the <paramref name="fileName" />.</returns>
		// Token: 0x060004E5 RID: 1253 RVA: 0x00018773 File Offset: 0x00017773
		public ZipEntry MakeFileEntry(string fileName, bool useFileSystem)
		{
			return this.MakeFileEntry(fileName, null, useFileSystem);
		}

		/// <summary>
		/// Make a new <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntry" /> from a name.
		/// </summary>
		/// <param name="fileName">The name of the file to create a new entry for.</param>
		/// <param name="entryName">An alternative name to be used for the new entry. Null if not applicable.</param>
		/// <param name="useFileSystem">If true entry detail is retrieved from the file system if the file exists.</param>
		/// <returns>Returns a new <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntry" /> based on the <paramref name="fileName" />.</returns>
		// Token: 0x060004E6 RID: 1254 RVA: 0x00018780 File Offset: 0x00017780
		public ZipEntry MakeFileEntry(string fileName, string entryName, bool useFileSystem)
		{
			ZipEntry zipEntry = new ZipEntry(this.nameTransform_.TransformFile((entryName != null && entryName.Length > 0) ? entryName : fileName));
			zipEntry.IsUnicodeText = this.isUnicodeText_;
			int num = 0;
			bool flag = this.setAttributes_ != 0;
			FileInfo fileInfo = null;
			if (useFileSystem)
			{
				fileInfo = new FileInfo(fileName);
			}
			if (fileInfo != null && fileInfo.Exists)
			{
				switch (this.timeSetting_)
				{
				case ZipEntryFactory.TimeSetting.LastWriteTime:
					zipEntry.DateTime = fileInfo.LastWriteTime;
					break;
				case ZipEntryFactory.TimeSetting.LastWriteTimeUtc:
					zipEntry.DateTime = fileInfo.LastWriteTimeUtc;
					break;
				case ZipEntryFactory.TimeSetting.CreateTime:
					zipEntry.DateTime = fileInfo.CreationTime;
					break;
				case ZipEntryFactory.TimeSetting.CreateTimeUtc:
					zipEntry.DateTime = fileInfo.CreationTimeUtc;
					break;
				case ZipEntryFactory.TimeSetting.LastAccessTime:
					zipEntry.DateTime = fileInfo.LastAccessTime;
					break;
				case ZipEntryFactory.TimeSetting.LastAccessTimeUtc:
					zipEntry.DateTime = fileInfo.LastAccessTimeUtc;
					break;
				case ZipEntryFactory.TimeSetting.Fixed:
					zipEntry.DateTime = this.fixedDateTime_;
					break;
				default:
					throw new ZipException("Unhandled time setting in MakeFileEntry");
				}
				zipEntry.Size = fileInfo.Length;
				flag = true;
				num = (int)(fileInfo.Attributes & (FileAttributes)this.getAttributes_);
			}
			else if (this.timeSetting_ == ZipEntryFactory.TimeSetting.Fixed)
			{
				zipEntry.DateTime = this.fixedDateTime_;
			}
			if (flag)
			{
				num |= this.setAttributes_;
				zipEntry.ExternalFileAttributes = num;
			}
			return zipEntry;
		}

		/// <summary>
		/// Make a new <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntry"></see> for a directory.
		/// </summary>
		/// <param name="directoryName">The raw untransformed name for the new directory</param>
		/// <returns>Returns a new <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntry"></see> representing a directory.</returns>
		// Token: 0x060004E7 RID: 1255 RVA: 0x000188C7 File Offset: 0x000178C7
		public ZipEntry MakeDirectoryEntry(string directoryName)
		{
			return this.MakeDirectoryEntry(directoryName, true);
		}

		/// <summary>
		/// Make a new <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntry"></see> for a directory.
		/// </summary>
		/// <param name="directoryName">The raw untransformed name for the new directory</param>
		/// <param name="useFileSystem">If true entry detail is retrieved from the file system if the file exists.</param>
		/// <returns>Returns a new <see cref="T:ICSharpCode.SharpZipLib.Zip.ZipEntry"></see> representing a directory.</returns>
		// Token: 0x060004E8 RID: 1256 RVA: 0x000188D4 File Offset: 0x000178D4
		public ZipEntry MakeDirectoryEntry(string directoryName, bool useFileSystem)
		{
			ZipEntry zipEntry = new ZipEntry(this.nameTransform_.TransformDirectory(directoryName));
			zipEntry.IsUnicodeText = this.isUnicodeText_;
			zipEntry.Size = 0L;
			int num = 0;
			DirectoryInfo directoryInfo = null;
			if (useFileSystem)
			{
				directoryInfo = new DirectoryInfo(directoryName);
			}
			if (directoryInfo != null && directoryInfo.Exists)
			{
				switch (this.timeSetting_)
				{
				case ZipEntryFactory.TimeSetting.LastWriteTime:
					zipEntry.DateTime = directoryInfo.LastWriteTime;
					break;
				case ZipEntryFactory.TimeSetting.LastWriteTimeUtc:
					zipEntry.DateTime = directoryInfo.LastWriteTimeUtc;
					break;
				case ZipEntryFactory.TimeSetting.CreateTime:
					zipEntry.DateTime = directoryInfo.CreationTime;
					break;
				case ZipEntryFactory.TimeSetting.CreateTimeUtc:
					zipEntry.DateTime = directoryInfo.CreationTimeUtc;
					break;
				case ZipEntryFactory.TimeSetting.LastAccessTime:
					zipEntry.DateTime = directoryInfo.LastAccessTime;
					break;
				case ZipEntryFactory.TimeSetting.LastAccessTimeUtc:
					zipEntry.DateTime = directoryInfo.LastAccessTimeUtc;
					break;
				case ZipEntryFactory.TimeSetting.Fixed:
					zipEntry.DateTime = this.fixedDateTime_;
					break;
				default:
					throw new ZipException("Unhandled time setting in MakeDirectoryEntry");
				}
				num = (int)(directoryInfo.Attributes & (FileAttributes)this.getAttributes_);
			}
			else if (this.timeSetting_ == ZipEntryFactory.TimeSetting.Fixed)
			{
				zipEntry.DateTime = this.fixedDateTime_;
			}
			num |= this.setAttributes_ | 16;
			zipEntry.ExternalFileAttributes = num;
			return zipEntry;
		}

		// Token: 0x040002FD RID: 765
		private INameTransform nameTransform_;

		// Token: 0x040002FE RID: 766
		private DateTime fixedDateTime_ = DateTime.Now;

		// Token: 0x040002FF RID: 767
		private ZipEntryFactory.TimeSetting timeSetting_;

		// Token: 0x04000300 RID: 768
		private bool isUnicodeText_;

		// Token: 0x04000301 RID: 769
		private int getAttributes_ = -1;

		// Token: 0x04000302 RID: 770
		private int setAttributes_;

		/// <summary>
		/// Defines the possible values to be used for the <see cref="P:ICSharpCode.SharpZipLib.Zip.ZipEntry.DateTime" />.
		/// </summary>
		// Token: 0x0200007D RID: 125
		public enum TimeSetting
		{
			/// <summary>
			/// Use the recorded LastWriteTime value for the file.
			/// </summary>
			// Token: 0x04000304 RID: 772
			LastWriteTime,
			/// <summary>
			/// Use the recorded LastWriteTimeUtc value for the file
			/// </summary>
			// Token: 0x04000305 RID: 773
			LastWriteTimeUtc,
			/// <summary>
			/// Use the recorded CreateTime value for the file.
			/// </summary>
			// Token: 0x04000306 RID: 774
			CreateTime,
			/// <summary>
			/// Use the recorded CreateTimeUtc value for the file.
			/// </summary>
			// Token: 0x04000307 RID: 775
			CreateTimeUtc,
			/// <summary>
			/// Use the recorded LastAccessTime value for the file.
			/// </summary>
			// Token: 0x04000308 RID: 776
			LastAccessTime,
			/// <summary>
			/// Use the recorded LastAccessTimeUtc value for the file.
			/// </summary>
			// Token: 0x04000309 RID: 777
			LastAccessTimeUtc,
			/// <summary>
			/// Use a fixed value.
			/// </summary>
			/// <remarks>The actual <see cref="T:System.DateTime" /> value used can be
			/// specified via the <see cref="M:ICSharpCode.SharpZipLib.Zip.ZipEntryFactory.#ctor(System.DateTime)" /> constructor or 
			/// using the <see cref="M:ICSharpCode.SharpZipLib.Zip.ZipEntryFactory.#ctor(ICSharpCode.SharpZipLib.Zip.ZipEntryFactory.TimeSetting)" /> with the setting set
			/// to <see cref="F:ICSharpCode.SharpZipLib.Zip.ZipEntryFactory.TimeSetting.Fixed" /> which will use the <see cref="T:System.DateTime" /> when this class was constructed.
			/// The <see cref="P:ICSharpCode.SharpZipLib.Zip.ZipEntryFactory.FixedDateTime" /> property can also be used to set this value.</remarks>
			// Token: 0x0400030A RID: 778
			Fixed
		}
	}
}
