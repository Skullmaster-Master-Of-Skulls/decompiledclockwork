using System;

namespace System.Web.Configuration
{
	/// <summary>Maps the configuration file virtual and physical paths.</summary>
	// Token: 0x02000705 RID: 1797
	public interface IConfigMapPathFactory
	{
		/// <summary>Creates the interface for the mapping between configuration-file virtual and physical paths. </summary>
		/// <param name="virtualPath">The configuration-file virtual path.</param>
		/// <param name="physicalPath">The configuration-file physical path.</param>
		/// <returns>The <see cref="T:System.Web.Configuration.IConfigMapPath" /> object associated with the specified configuration-file path mapping.</returns>
		// Token: 0x060056CF RID: 22223
		IConfigMapPath Create(string virtualPath, string physicalPath);
	}
}
