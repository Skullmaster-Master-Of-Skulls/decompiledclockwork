using System;
using System.Collections.Generic;
using System.Linq;

namespace System.Web.WebPages
{
	/// <summary>Represents a last-in-first-out (LIFO) collection of <see cref="T:System.Web.WebPages.ITemplateFile" /> template files.</summary>
	// Token: 0x0200007E RID: 126
	public static class TemplateStack
	{
		/// <summary>Returns the current template file from the specified HTTP context.</summary>
		/// <returns>The template file, removed from the top of the stack.</returns>
		/// <param name="httpContext"> The HTTP context that contains the stack that stores the template files.</param>
		// Token: 0x060003C5 RID: 965 RVA: 0x0000C7E2 File Offset: 0x0000A9E2
		public static ITemplateFile GetCurrentTemplate(HttpContextBase httpContext)
		{
			if (httpContext == null)
			{
				throw new ArgumentNullException("httpContext");
			}
			return TemplateStack.GetStack(httpContext).FirstOrDefault<ITemplateFile>();
		}

		/// <summary>Removes and returns the template file that is at the top of the stack in the specified HTTP context.</summary>
		/// <returns>The template file, removed from the top of the stack.</returns>
		/// <param name="httpContext">The HTTP context that contains the stack that stores the template files.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="httpContext" /> is null.</exception>
		// Token: 0x060003C6 RID: 966 RVA: 0x0000C7FD File Offset: 0x0000A9FD
		public static ITemplateFile Pop(HttpContextBase httpContext)
		{
			if (httpContext == null)
			{
				throw new ArgumentNullException("httpContext");
			}
			return TemplateStack.GetStack(httpContext).Pop();
		}

		/// <summary>Inserts a template file at the top of the stack in the specified HTTP context.</summary>
		/// <param name="httpContext">The HTTP context that contains the stack that stores the template files.</param>
		/// <param name="templateFile">The template file to push onto the specified stack.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="httpContext" /> or <paramref name="templateFile" /> are null.</exception>
		// Token: 0x060003C7 RID: 967 RVA: 0x0000C818 File Offset: 0x0000AA18
		public static void Push(HttpContextBase httpContext, ITemplateFile templateFile)
		{
			if (templateFile == null)
			{
				throw new ArgumentNullException("templateFile");
			}
			if (httpContext == null)
			{
				throw new ArgumentNullException("httpContext");
			}
			TemplateStack.GetStack(httpContext).Push(templateFile);
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0000C844 File Offset: 0x0000AA44
		private static Stack<ITemplateFile> GetStack(HttpContextBase httpContext)
		{
			Stack<ITemplateFile> stack = httpContext.Items[TemplateStack._contextKey] as Stack<ITemplateFile>;
			if (stack == null)
			{
				stack = new Stack<ITemplateFile>();
				httpContext.Items[TemplateStack._contextKey] = stack;
			}
			return stack;
		}

		// Token: 0x0400011A RID: 282
		private static readonly object _contextKey = new object();
	}
}
