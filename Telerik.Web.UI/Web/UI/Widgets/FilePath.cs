using System;

namespace Telerik.Web.UI.Widgets
{
	/// <summary>
	/// Handles modifications concerning the file paths in the content providers
	/// </summary>
	// Token: 0x0200046C RID: 1132
	public class FilePath
	{
		// Token: 0x06002892 RID: 10386 RVA: 0x000835EB File Offset: 0x000817EB
		public FilePath()
			: this('/')
		{
		}

		// Token: 0x06002893 RID: 10387 RVA: 0x000835F5 File Offset: 0x000817F5
		public FilePath(char pathSeparator)
		{
			this.Separator = pathSeparator;
		}

		/// <summary>
		/// Normalizes paths that contain parent references - /..
		/// </summary>
		/// <param name="path">The path that will be normalized</param>
		/// <returns>The normalized path that now points directly to its target</returns>
		// Token: 0x06002894 RID: 10388 RVA: 0x00083604 File Offset: 0x00081804
		public string NormalizeRelativePath(string path)
		{
			string text = this.AddTrailingSeparator(path);
			return this.NormalizePathInternal(text);
		}

		/// <summary>
		/// Adds a trailing path separator if such is missing
		/// </summary>
		/// <param name="path">The path that will be checked</param>
		/// <returns>The result path must end with a path separator</returns>
		// Token: 0x06002895 RID: 10389 RVA: 0x00083620 File Offset: 0x00081820
		public string AddTrailingSeparator(string path)
		{
			string text = this.Separator.ToString();
			if (!string.IsNullOrEmpty(path) && !path.EndsWith(text))
			{
				path += text;
			}
			return path;
		}

		/// <summary>
		/// A character that separates the different parts of the path items.
		/// </summary>
		// Token: 0x17000D30 RID: 3376
		// (get) Token: 0x06002896 RID: 10390 RVA: 0x00083657 File Offset: 0x00081857
		// (set) Token: 0x06002897 RID: 10391 RVA: 0x0008365F File Offset: 0x0008185F
		public virtual char Separator { get; private set; }

		// Token: 0x06002898 RID: 10392 RVA: 0x00083668 File Offset: 0x00081868
		private string NormalizePathInternal(string path)
		{
			string text = ".." + this.Separator;
			string text2 = this.Separator + ".." + this.Separator;
			string text3 = string.Empty;
			string text4 = (path.StartsWith(text) ? text : (path.StartsWith(text2) ? text2 : string.Empty));
			if (!string.IsNullOrEmpty(text4))
			{
				text3 = text4;
				path = path.Remove(0, text4.Length);
				return text3 + this.NormalizePathInternal(path);
			}
			string text5 = this.Separator + "..";
			int num = path.IndexOf(text5);
			if (num == -1)
			{
				return path;
			}
			int num2 = num + 3;
			string text6 = path.Substring(0, num);
			int num3 = text6.LastIndexOf(this.Separator);
			path = path.Remove(num3, num2 - num3);
			return this.NormalizePathInternal(path);
		}
	}
}
