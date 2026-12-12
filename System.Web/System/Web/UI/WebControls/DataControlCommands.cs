using System;

namespace System.Web.UI.WebControls
{
	/// <summary>The <see cref="T:System.Web.UI.WebControls.DataControlCommands" /> class contains public fields that all ASP.NET data-bound controls use, to promote a consistent user interface (UI). This class cannot be inherited.</summary>
	// Token: 0x020003B1 RID: 945
	public sealed class DataControlCommands
	{
		// Token: 0x06002D91 RID: 11665 RVA: 0x000030B5 File Offset: 0x000012B5
		private DataControlCommands()
		{
		}

		/// <summary>Represents the string "Sort".</summary>
		// Token: 0x04001F96 RID: 8086
		public const string SortCommandName = "Sort";

		/// <summary>Represents the string "Select".</summary>
		// Token: 0x04001F97 RID: 8087
		public const string SelectCommandName = "Select";

		/// <summary>Represents the string "Edit".</summary>
		// Token: 0x04001F98 RID: 8088
		public const string EditCommandName = "Edit";

		/// <summary>Represents the string "Delete".</summary>
		// Token: 0x04001F99 RID: 8089
		public const string DeleteCommandName = "Delete";

		/// <summary>Represents the string "Update".</summary>
		// Token: 0x04001F9A RID: 8090
		public const string UpdateCommandName = "Update";

		/// <summary>Represents the string "Cancel".</summary>
		// Token: 0x04001F9B RID: 8091
		public const string CancelCommandName = "Cancel";

		/// <summary>Represents the string "Page".</summary>
		// Token: 0x04001F9C RID: 8092
		public const string PageCommandName = "Page";

		/// <summary>Represents the string "Next".</summary>
		// Token: 0x04001F9D RID: 8093
		public const string NextPageCommandArgument = "Next";

		/// <summary>Represents the string "Prev".</summary>
		// Token: 0x04001F9E RID: 8094
		public const string PreviousPageCommandArgument = "Prev";

		/// <summary>Represents the string "First".</summary>
		// Token: 0x04001F9F RID: 8095
		public const string FirstPageCommandArgument = "First";

		/// <summary>Represents the string "Last".</summary>
		// Token: 0x04001FA0 RID: 8096
		public const string LastPageCommandArgument = "Last";

		/// <summary>Represents the string "Insert".</summary>
		// Token: 0x04001FA1 RID: 8097
		public const string InsertCommandName = "Insert";

		/// <summary>Represents the string "New".</summary>
		// Token: 0x04001FA2 RID: 8098
		public const string NewCommandName = "New";
	}
}
