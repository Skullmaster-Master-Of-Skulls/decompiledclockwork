using System;

namespace Telerik.Web.Apoc.Pdf
{
	/// <summary>
	///     Thrown during creation of PDF font object if the font's license
	///     is violated, e.g. attempting to subset a font that does not permit 
	///     subsetting.
	/// </summary>
	// Token: 0x0200160B RID: 5643
	public class FontLicenseException : Exception
	{
		/// <exclude />
		/// <excludetoc />
		// Token: 0x0600DBBC RID: 56252 RVA: 0x00300AE2 File Offset: 0x002FECE2
		public FontLicenseException(string message)
			: base(message)
		{
		}
	}
}
