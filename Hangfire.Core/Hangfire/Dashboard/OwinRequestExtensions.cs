using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Owin;

namespace Hangfire.Dashboard
{
	// Token: 0x020000AD RID: 173
	internal static class OwinRequestExtensions
	{
		/// <summary>
		/// Hack to prevent "Unable to cast object of type 'Microsoft.Owin.FormCollection' 
		/// to type 'Microsoft.Owin.IFormCollection'" exception, when internalized version
		/// does not match the current project's one.
		/// </summary>
		// Token: 0x060004AB RID: 1195 RVA: 0x0000B77C File Offset: 0x0000997C
		public static async Task<IFormCollection> ReadFormSafeAsync(this IOwinContext context)
		{
			object previousForm = null;
			if (context.Environment.ContainsKey("Microsoft.Owin.Form#collection"))
			{
				previousForm = context.Environment["Microsoft.Owin.Form#collection"];
				context.Environment.Remove("Microsoft.Owin.Form#collection");
			}
			IFormCollection formCollection;
			try
			{
				if (context.Request.Body.CanSeek)
				{
					context.Request.Body.Seek(0L, SeekOrigin.Begin);
				}
				formCollection = await context.Request.ReadFormAsync();
			}
			finally
			{
				if (previousForm != null)
				{
					context.Environment["Microsoft.Owin.Form#collection"] = previousForm;
				}
			}
			return formCollection;
		}

		// Token: 0x04000179 RID: 377
		private const string FormCollectionKey = "Microsoft.Owin.Form#collection";
	}
}
