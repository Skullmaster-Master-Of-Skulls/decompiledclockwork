using System;
using System.Security.Permissions;
using System.Security.Policy;

namespace System.Web.Hosting
{
	/// <summary>Provides a way to customize ASP.NET behavior at run time that overrides the ASP.NET code access security policy. </summary>
	/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The <see cref="P:System.Web.Configuration.TrustSection.HostSecurityPolicyResolverType" /> attribute has an invalid value or cannot be found.</exception>
	// Token: 0x020007A4 RID: 1956
	[PermissionSet(SecurityAction.InheritanceDemand, Unrestricted = true)]
	public class HostSecurityPolicyResolver
	{
		/// <summary>Gets a value that indicates the security policy that should be applied to an assembly. </summary>
		/// <param name="evidence">A collection of evidence about an assembly and a host, which is used as an input to security policy. </param>
		/// <returns>A value that indicates the type of security permissions should be applied to an assembly.</returns>
		// Token: 0x06005CBB RID: 23739 RVA: 0x00007722 File Offset: 0x00005922
		public virtual HostSecurityPolicyResults ResolvePolicy(Evidence evidence)
		{
			return HostSecurityPolicyResults.DefaultPolicy;
		}
	}
}
