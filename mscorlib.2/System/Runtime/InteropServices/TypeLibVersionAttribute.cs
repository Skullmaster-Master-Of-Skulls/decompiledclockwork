using System;

namespace System.Runtime.InteropServices
{
	/// <summary>Specifies the version number of an exported type library.</summary>
	// Token: 0x0200090F RID: 2319
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	public sealed class TypeLibVersionAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.InteropServices.TypeLibVersionAttribute" /> class with the major and minor version numbers of the type library.</summary>
		/// <param name="major">The major version number of the type library.</param>
		/// <param name="minor">The minor version number of the type library.</param>
		// Token: 0x06005F2C RID: 24364 RVA: 0x00147462 File Offset: 0x00145662
		public TypeLibVersionAttribute(int major, int minor)
		{
			this._major = major;
			this._minor = minor;
		}

		/// <summary>Gets the major version number of the type library.</summary>
		/// <returns>The major version number of the type library.</returns>
		// Token: 0x170010D5 RID: 4309
		// (get) Token: 0x06005F2D RID: 24365 RVA: 0x00147478 File Offset: 0x00145678
		public int MajorVersion
		{
			get
			{
				return this._major;
			}
		}

		/// <summary>Gets the minor version number of the type library.</summary>
		/// <returns>The minor version number of the type library.</returns>
		// Token: 0x170010D6 RID: 4310
		// (get) Token: 0x06005F2E RID: 24366 RVA: 0x00147480 File Offset: 0x00145680
		public int MinorVersion
		{
			get
			{
				return this._minor;
			}
		}

		// Token: 0x04002A6D RID: 10861
		internal int _major;

		// Token: 0x04002A6E RID: 10862
		internal int _minor;
	}
}
