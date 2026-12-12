using System;

namespace Microsoft.Owin.Host.SystemWeb.DataProtection
{
	/// <summary>
	/// Used to provide the data protection services that are derived from the MachineKey API. It is the best choice of
	/// data protection when you application is hosted by ASP.NET and all servers in the farm are running with the same Machine Key values.
	/// </summary>
	// Token: 0x02000010 RID: 16
	internal class MachineKeyDataProtectionProvider
	{
		/// <summary>
		/// Returns a new instance of IDataProtection for the provider.
		/// </summary>
		/// <param name="purposes">Additional entropy used to ensure protected data may only be unprotected for the correct purposes.</param>
		/// <returns>An instance of a data protection service</returns>
		// Token: 0x06000093 RID: 147 RVA: 0x00004855 File Offset: 0x00002A55
		public virtual MachineKeyDataProtector Create(params string[] purposes)
		{
			return new MachineKeyDataProtector(purposes);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00004894 File Offset: 0x00002A94
		public virtual Func<string[], Tuple<Func<byte[], byte[]>, Func<byte[], byte[]>>> ToOwinFunction()
		{
			return delegate(string[] purposes)
			{
				MachineKeyDataProtector machineKeyDataProtector = this.Create(purposes);
				return new Tuple<Func<byte[], byte[]>, Func<byte[], byte[]>>(new Func<byte[], byte[]>(machineKeyDataProtector.Protect), new Func<byte[], byte[]>(machineKeyDataProtector.Unprotect));
			};
		}
	}
}
