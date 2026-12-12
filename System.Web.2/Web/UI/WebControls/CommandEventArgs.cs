using System;
using System.Security.Permissions;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004F9 RID: 1273
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class CommandEventArgs : EventArgs
	{
		// Token: 0x06003E27 RID: 15911 RVA: 0x001037EC File Offset: 0x001027EC
		public CommandEventArgs(CommandEventArgs e)
			: this(e.CommandName, e.CommandArgument)
		{
		}

		// Token: 0x06003E28 RID: 15912 RVA: 0x00103800 File Offset: 0x00102800
		public CommandEventArgs(string commandName, object argument)
		{
			this.commandName = commandName;
			this.argument = argument;
		}

		// Token: 0x17000EA5 RID: 3749
		// (get) Token: 0x06003E29 RID: 15913 RVA: 0x00103816 File Offset: 0x00102816
		public string CommandName
		{
			get
			{
				return this.commandName;
			}
		}

		// Token: 0x17000EA6 RID: 3750
		// (get) Token: 0x06003E2A RID: 15914 RVA: 0x0010381E File Offset: 0x0010281E
		public object CommandArgument
		{
			get
			{
				return this.argument;
			}
		}

		// Token: 0x04002794 RID: 10132
		private string commandName;

		// Token: 0x04002795 RID: 10133
		private object argument;
	}
}
