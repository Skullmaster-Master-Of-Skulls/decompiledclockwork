using System;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using Hangfire.Annotations;

namespace Hangfire.Dashboard
{
	// Token: 0x020000BE RID: 190
	internal class EmbeddedResourceDispatcher : IDashboardDispatcher
	{
		// Token: 0x060004E9 RID: 1257 RVA: 0x0000C750 File Offset: 0x0000A950
		public EmbeddedResourceDispatcher([NotNull] string contentType, [NotNull] Assembly assembly, string resourceName)
		{
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			if (assembly == null)
			{
				throw new ArgumentNullException("assembly");
			}
			this._assembly = assembly;
			this._resourceName = resourceName;
			this._contentType = contentType;
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x0000C7A4 File Offset: 0x0000A9A4
		public Task Dispatch(DashboardContext context)
		{
			context.Response.ContentType = this._contentType;
			context.Response.SetExpire(new DateTimeOffset?(DateTimeOffset.Now.AddYears(1)));
			this.WriteResponse(context.Response);
			return Task.FromResult<bool>(true);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0000C7F8 File Offset: 0x0000A9F8
		protected virtual void WriteResponse(DashboardResponse response)
		{
			this.WriteResource(response, this._assembly, this._resourceName);
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0000C810 File Offset: 0x0000AA10
		protected void WriteResource(DashboardResponse response, Assembly assembly, string resourceName)
		{
			using (Stream manifestResourceStream = assembly.GetManifestResourceStream(resourceName))
			{
				if (manifestResourceStream == null)
				{
					throw new ArgumentException(string.Format("Resource with name {0} not found in assembly {1}.", resourceName, assembly));
				}
				manifestResourceStream.CopyTo(response.Body);
			}
		}

		// Token: 0x040001A4 RID: 420
		private readonly Assembly _assembly;

		// Token: 0x040001A5 RID: 421
		private readonly string _resourceName;

		// Token: 0x040001A6 RID: 422
		private readonly string _contentType;
	}
}
