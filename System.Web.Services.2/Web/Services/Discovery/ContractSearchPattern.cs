using System;

namespace System.Web.Services.Discovery
{
	/// <summary>Obtains the file locations and descriptions of ASP.NET Web services. This class cannot be inherited.</summary>
	// Token: 0x020000A6 RID: 166
	public sealed class ContractSearchPattern : DiscoverySearchPattern
	{
		/// <summary>Gets the file name pattern to use as a search target.</summary>
		/// <returns>The literal string "*.asmx".</returns>
		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x000325E0 File Offset: 0x000307E0
		public override string Pattern
		{
			get
			{
				return "*.asmx";
			}
		}

		/// <summary>Creates the <see cref="T:System.Web.Services.Discovery.ContractReference" /> object for the specified .asmx file.</summary>
		/// <param name="filename">The file-system path of the Web service's .asmx file.</param>
		/// <returns>A <see cref="T:System.Web.Services.Discovery.ContractReference" /> object with the specified file name for its .asmx file.</returns>
		// Token: 0x060005E9 RID: 1513 RVA: 0x000325E7 File Offset: 0x000307E7
		public override DiscoveryReference GetDiscoveryReference(string filename)
		{
			return new ContractReference(filename + "?wsdl", filename);
		}
	}
}
