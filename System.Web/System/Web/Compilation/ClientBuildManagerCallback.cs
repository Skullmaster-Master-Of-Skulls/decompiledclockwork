using System;
using System.CodeDom.Compiler;
using System.Security.Permissions;

namespace System.Web.Compilation
{
	/// <summary>Receives status information about a build from the <see cref="T:System.Web.Compilation.ClientBuildManager" /> object.</summary>
	// Token: 0x0200082D RID: 2093
	[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
	[PermissionSet(SecurityAction.InheritanceDemand, Unrestricted = true)]
	public class ClientBuildManagerCallback : MarshalByRefObject
	{
		/// <summary>Reports compilation errors and warnings that occur during an application build.</summary>
		/// <param name="error">The error or warning encountered during compilation. </param>
		// Token: 0x060063EA RID: 25578 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void ReportCompilerError(CompilerError error)
		{
		}

		/// <summary>Reports parsing errors and warnings that occur during an application build.</summary>
		/// <param name="error">The error or warning encountered during parsing.</param>
		// Token: 0x060063EB RID: 25579 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void ReportParseError(ParserError error)
		{
		}

		/// <summary>Reports the progress of an application build.</summary>
		/// <param name="message">A <see cref="T:System.String" /> containing the current status of the build.</param>
		// Token: 0x060063EC RID: 25580 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void ReportProgress(string message)
		{
		}

		/// <summary>Returns a lifetime service object that can be used to control the lifetime policy for this instance.</summary>
		/// <returns>Always <see langword="null" />.</returns>
		// Token: 0x060063ED RID: 25581 RVA: 0x0000298D File Offset: 0x00000B8D
		public override object InitializeLifetimeService()
		{
			return null;
		}
	}
}
