using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see langword="Command" /> event.</summary>
	// Token: 0x02000397 RID: 919
	public class CommandEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.CommandEventArgs" /> class with another <see cref="T:System.Web.UI.WebControls.CommandEventArgs" /> object.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.CommandEventArgs" /> that contains the event data. </param>
		// Token: 0x06002BEC RID: 11244 RVA: 0x0008F354 File Offset: 0x0008D554
		public CommandEventArgs(CommandEventArgs e)
			: this(e.CommandName, e.CommandArgument)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.CommandEventArgs" /> class with the specified command name and argument.</summary>
		/// <param name="commandName">The name of the command. </param>
		/// <param name="argument">A <see cref="T:System.Object" /> that contains the arguments for the command. </param>
		// Token: 0x06002BED RID: 11245 RVA: 0x0008F368 File Offset: 0x0008D568
		public CommandEventArgs(string commandName, object argument)
		{
			this.commandName = commandName;
			this.argument = argument;
		}

		/// <summary>Gets the name of the command.</summary>
		/// <returns>The name of the command to perform.</returns>
		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x06002BEE RID: 11246 RVA: 0x0008F37E File Offset: 0x0008D57E
		public string CommandName
		{
			get
			{
				return this.commandName;
			}
		}

		/// <summary>Gets the argument for the command.</summary>
		/// <returns>A <see cref="T:System.Object" /> that contains the argument for the command.</returns>
		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x06002BEF RID: 11247 RVA: 0x0008F386 File Offset: 0x0008D586
		public object CommandArgument
		{
			get
			{
				return this.argument;
			}
		}

		// Token: 0x04001F25 RID: 7973
		private string commandName;

		// Token: 0x04001F26 RID: 7974
		private object argument;
	}
}
