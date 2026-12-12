using System;
using System.CodeDom.Compiler;
using System.Security.Permissions;

namespace System.Web.Compilation
{
	// Token: 0x02000161 RID: 353
	[PermissionSet(SecurityAction.InheritanceDemand, Unrestricted = true)]
	[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
	public class ClientBuildManagerCallback : MarshalByRefObject
	{
		// Token: 0x06000FFE RID: 4094 RVA: 0x00046C85 File Offset: 0x00045C85
		public virtual void ReportCompilerError(CompilerError error)
		{
		}

		// Token: 0x06000FFF RID: 4095 RVA: 0x00046C87 File Offset: 0x00045C87
		public virtual void ReportParseError(ParserError error)
		{
		}

		// Token: 0x06001000 RID: 4096 RVA: 0x00046C89 File Offset: 0x00045C89
		public virtual void ReportProgress(string message)
		{
		}

		// Token: 0x06001001 RID: 4097 RVA: 0x00046C8B File Offset: 0x00045C8B
		public override object InitializeLifetimeService()
		{
			return null;
		}
	}
}
