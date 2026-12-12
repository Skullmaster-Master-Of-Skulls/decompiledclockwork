using System;
using System.Web.Util;

namespace System.Web
{
	/// <summary>Provides utility methods for common virtual path operations.  </summary>
	// Token: 0x0200010A RID: 266
	public static class VirtualPathUtility
	{
		/// <summary>Returns a Boolean value indicating whether the specified virtual path is absolute; that is, it starts with a literal slash mark (/).</summary>
		/// <param name="virtualPath">The virtual path to check. </param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="virtualPath" /> is an absolute path and is not <see langword="null" /> or an empty string (""); otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="virtualPath" /> is <see langword="null" />.</exception>
		// Token: 0x0600108D RID: 4237 RVA: 0x0002DFD4 File Offset: 0x0002C1D4
		public static bool IsAbsolute(string virtualPath)
		{
			VirtualPath virtualPath2 = VirtualPath.Create(virtualPath);
			return !virtualPath2.IsRelative && virtualPath2.VirtualPathStringIfAvailable != null;
		}

		/// <summary>Returns a Boolean value indicating whether the specified virtual path is relative to the application.</summary>
		/// <param name="virtualPath">The virtual path to check. </param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="virtualPath" /> is relative to the application; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="virtualPath" /> is <see langword="null" />.</exception>
		// Token: 0x0600108E RID: 4238 RVA: 0x0002DFFC File Offset: 0x0002C1FC
		public static bool IsAppRelative(string virtualPath)
		{
			VirtualPath virtualPath2 = VirtualPath.Create(virtualPath);
			return virtualPath2.VirtualPathStringIfAvailable == null;
		}

		/// <summary>Converts a virtual path to an application-relative path using the application virtual path that is in the <see cref="P:System.Web.HttpRuntime.AppDomainAppVirtualPath" /> property. </summary>
		/// <param name="virtualPath">The virtual path to convert to an application-relative path. </param>
		/// <returns>The application-relative path representation of <paramref name="virtualPath" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="virtualPath" /> is <see langword="null" />. </exception>
		// Token: 0x0600108F RID: 4239 RVA: 0x0002E01C File Offset: 0x0002C21C
		public static string ToAppRelative(string virtualPath)
		{
			VirtualPath virtualPath2 = VirtualPath.CreateNonRelative(virtualPath);
			return virtualPath2.AppRelativeVirtualPathString;
		}

		/// <summary>Converts a virtual path to an application-relative path using a specified application path.</summary>
		/// <param name="virtualPath">The virtual path to convert to an application-relative path. </param>
		/// <param name="applicationPath">The application path to use to convert <paramref name="virtualPath" /> to a relative path. </param>
		/// <returns>The application-relative path representation of <paramref name="virtualPath" />.</returns>
		// Token: 0x06001090 RID: 4240 RVA: 0x0002E038 File Offset: 0x0002C238
		public static string ToAppRelative(string virtualPath, string applicationPath)
		{
			VirtualPath virtualPath2 = VirtualPath.CreateNonRelative(virtualPath);
			if (virtualPath2.AppRelativeVirtualPathStringIfAvailable != null)
			{
				return virtualPath2.AppRelativeVirtualPathStringIfAvailable;
			}
			VirtualPath virtualPath3 = VirtualPath.CreateAbsoluteTrailingSlash(applicationPath);
			return UrlPath.MakeVirtualPathAppRelative(virtualPath2.VirtualPathString, virtualPath3.VirtualPathString, true);
		}

		/// <summary>Converts a virtual path to an application absolute path.</summary>
		/// <param name="virtualPath">The virtual path to convert to an application-relative path. </param>
		/// <returns>The absolute path representation of the specified virtual path. </returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="virtualPath" /> is not rooted. </exception>
		/// <exception cref="T:System.Web.HttpException">A leading double period (..) is used to exit above the top directory.</exception>
		// Token: 0x06001091 RID: 4241 RVA: 0x0002E074 File Offset: 0x0002C274
		public static string ToAbsolute(string virtualPath)
		{
			VirtualPath virtualPath2 = VirtualPath.CreateNonRelative(virtualPath);
			return virtualPath2.VirtualPathString;
		}

		/// <summary>Converts a virtual path to an application absolute path using the specified application path.</summary>
		/// <param name="virtualPath">The virtual path to convert to an application-relative path.</param>
		/// <param name="applicationPath">The application path to use to convert <paramref name="virtualPath" /> to a relative path.</param>
		/// <returns>The absolute virtual path representation of <paramref name="virtualPath" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="applicationPath" /> is not rooted.</exception>
		/// <exception cref="T:System.Web.HttpException">A leading double period (..) is used in the application path to exit above the top directory.</exception>
		// Token: 0x06001092 RID: 4242 RVA: 0x0002E090 File Offset: 0x0002C290
		public static string ToAbsolute(string virtualPath, string applicationPath)
		{
			VirtualPath virtualPath2 = VirtualPath.CreateNonRelative(virtualPath);
			if (virtualPath2.VirtualPathStringIfAvailable != null)
			{
				return virtualPath2.VirtualPathStringIfAvailable;
			}
			VirtualPath virtualPath3 = VirtualPath.CreateAbsoluteTrailingSlash(applicationPath);
			return UrlPath.MakeVirtualPathAppAbsolute(virtualPath2.AppRelativeVirtualPathString, virtualPath3.VirtualPathString);
		}

		/// <summary>Retrieves the file name of the file that is referenced in the virtual path.</summary>
		/// <param name="virtualPath">The virtual path. </param>
		/// <returns>The file name literal after the last directory character in <paramref name="virtualPath" />; otherwise, the last directory name if the last character of <paramref name="virtualPath" /> is a directory or volume separator character.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="virtualPath" /> contains one or more characters that are not valid, as defined in <see cref="F:System.IO.Path.InvalidPathChars" />. </exception>
		// Token: 0x06001093 RID: 4243 RVA: 0x0002E0CC File Offset: 0x0002C2CC
		public static string GetFileName(string virtualPath)
		{
			VirtualPath virtualPath2 = VirtualPath.CreateNonRelative(virtualPath);
			return virtualPath2.FileName;
		}

		/// <summary>Returns the directory portion of a virtual path.</summary>
		/// <param name="virtualPath">The virtual path.</param>
		/// <returns>The directory referenced in the virtual path. </returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="virtualPath" /> is not rooted. - or -
		///         <paramref name="virtualPath" /> is <see langword="null" /> or an empty string.</exception>
		// Token: 0x06001094 RID: 4244 RVA: 0x0002E0E8 File Offset: 0x0002C2E8
		public static string GetDirectory(string virtualPath)
		{
			VirtualPath virtualPath2 = VirtualPath.CreateNonRelative(virtualPath);
			virtualPath2 = virtualPath2.Parent;
			if (virtualPath2 == null)
			{
				return null;
			}
			return virtualPath2.VirtualPathStringWhicheverAvailable;
		}

		/// <summary>Retrieves the extension of the file that is referenced in the virtual path.</summary>
		/// <param name="virtualPath">The virtual path.</param>
		/// <returns>The file name extension string literal, including the period (.), <see langword="null" />, or an empty string ("").</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="virtualPath" /> contains one or more characters that are not valid, as defined in <see cref="F:System.IO.Path.InvalidPathChars" />. </exception>
		// Token: 0x06001095 RID: 4245 RVA: 0x0002E114 File Offset: 0x0002C314
		public static string GetExtension(string virtualPath)
		{
			VirtualPath virtualPath2 = VirtualPath.Create(virtualPath);
			return virtualPath2.Extension;
		}

		/// <summary>Appends the literal slash mark (/) to the end of the virtual path, if one does not already exist.</summary>
		/// <param name="virtualPath">The virtual path to append the slash mark to.</param>
		/// <returns>The modified virtual path.</returns>
		// Token: 0x06001096 RID: 4246 RVA: 0x0002E12E File Offset: 0x0002C32E
		public static string AppendTrailingSlash(string virtualPath)
		{
			return UrlPath.AppendSlashToPathIfNeeded(virtualPath);
		}

		/// <summary>Removes a trailing slash mark (/) from a virtual path.</summary>
		/// <param name="virtualPath">The virtual path to remove any trailing slash mark from. </param>
		/// <returns>A virtual path without a trailing slash mark, if the virtual path is not already the root directory ("/"); otherwise, <see langword="null" />.</returns>
		// Token: 0x06001097 RID: 4247 RVA: 0x0002E136 File Offset: 0x0002C336
		public static string RemoveTrailingSlash(string virtualPath)
		{
			return UrlPath.RemoveSlashFromPathIfNeeded(virtualPath);
		}

		/// <summary>Combines a base path and a relative path.</summary>
		/// <param name="basePath">The base path.</param>
		/// <param name="relativePath">The relative path.</param>
		/// <returns>The combined <paramref name="basePath" /> and <paramref name="relativePath" />.</returns>
		/// <exception cref="T:System.Web.HttpException">
		///         <paramref name="relativePath" /> is a physical path.-or-
		///         <paramref name="relativePath" /> includes one or more colons.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="relativePath" /> is <see langword="null" /> or an empty string.-or-
		///         <paramref name="basePath" /> is <see langword="null" /> or an empty string.</exception>
		// Token: 0x06001098 RID: 4248 RVA: 0x0002E140 File Offset: 0x0002C340
		public static string Combine(string basePath, string relativePath)
		{
			VirtualPath virtualPath = VirtualPath.Combine(VirtualPath.CreateNonRelative(basePath), VirtualPath.Create(relativePath));
			return virtualPath.VirtualPathStringWhicheverAvailable;
		}

		/// <summary>Returns the relative virtual path from one virtual path containing the root operator (the tilde [~]) to another.</summary>
		/// <param name="fromPath">The starting virtual path to return the relative virtual path from.</param>
		/// <param name="toPath">The ending virtual path to return the relative virtual path to.</param>
		/// <returns>The relative virtual path from <paramref name="fromPath" /> to <paramref name="toPath" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="fromPath" /> is not rooted.- or -
		///         <paramref name="toPath" /> is not rooted.</exception>
		// Token: 0x06001099 RID: 4249 RVA: 0x0002E165 File Offset: 0x0002C365
		public static string MakeRelative(string fromPath, string toPath)
		{
			return UrlPath.MakeRelative(fromPath, toPath);
		}
	}
}
