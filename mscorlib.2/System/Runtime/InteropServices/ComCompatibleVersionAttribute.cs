using System;

namespace System.Runtime.InteropServices
{
	/// <summary>Indicates to a COM client that all classes in the current version of an assembly are compatible with classes in an earlier version of the assembly.</summary>
	// Token: 0x02000910 RID: 2320
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	public sealed class ComCompatibleVersionAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.InteropServices.ComCompatibleVersionAttribute" /> class with the major version, minor version, build, and revision numbers of the assembly.</summary>
		/// <param name="major">The major version number of the assembly.</param>
		/// <param name="minor">The minor version number of the assembly.</param>
		/// <param name="build">The build number of the assembly.</param>
		/// <param name="revision">The revision number of the assembly.</param>
		// Token: 0x06005F2F RID: 24367 RVA: 0x00147488 File Offset: 0x00145688
		public ComCompatibleVersionAttribute(int major, int minor, int build, int revision)
		{
			this._major = major;
			this._minor = minor;
			this._build = build;
			this._revision = revision;
		}

		/// <summary>Gets the major version number of the assembly.</summary>
		/// <returns>The major version number of the assembly.</returns>
		// Token: 0x170010D7 RID: 4311
		// (get) Token: 0x06005F30 RID: 24368 RVA: 0x001474AD File Offset: 0x001456AD
		public int MajorVersion
		{
			get
			{
				return this._major;
			}
		}

		/// <summary>Gets the minor version number of the assembly.</summary>
		/// <returns>The minor version number of the assembly.</returns>
		// Token: 0x170010D8 RID: 4312
		// (get) Token: 0x06005F31 RID: 24369 RVA: 0x001474B5 File Offset: 0x001456B5
		public int MinorVersion
		{
			get
			{
				return this._minor;
			}
		}

		/// <summary>Gets the build number of the assembly.</summary>
		/// <returns>The build number of the assembly.</returns>
		// Token: 0x170010D9 RID: 4313
		// (get) Token: 0x06005F32 RID: 24370 RVA: 0x001474BD File Offset: 0x001456BD
		public int BuildNumber
		{
			get
			{
				return this._build;
			}
		}

		/// <summary>Gets the revision number of the assembly.</summary>
		/// <returns>The revision number of the assembly.</returns>
		// Token: 0x170010DA RID: 4314
		// (get) Token: 0x06005F33 RID: 24371 RVA: 0x001474C5 File Offset: 0x001456C5
		public int RevisionNumber
		{
			get
			{
				return this._revision;
			}
		}

		// Token: 0x04002A6F RID: 10863
		internal int _major;

		// Token: 0x04002A70 RID: 10864
		internal int _minor;

		// Token: 0x04002A71 RID: 10865
		internal int _build;

		// Token: 0x04002A72 RID: 10866
		internal int _revision;
	}
}
