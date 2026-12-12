using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Configuration;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x02000245 RID: 581
	internal abstract class DependencyParser : BaseParser
	{
		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x06001AED RID: 6893 RVA: 0x00054614 File Offset: 0x00052814
		protected PagesSection PagesConfig
		{
			get
			{
				return this._pagesConfig;
			}
		}

		// Token: 0x06001AEE RID: 6894 RVA: 0x0005461C File Offset: 0x0005281C
		internal void Init(VirtualPath virtualPath)
		{
			base.CurrentVirtualPath = virtualPath;
			this._virtualPath = virtualPath;
			this._pagesConfig = MTConfigUtil.GetPagesConfig(virtualPath);
		}

		// Token: 0x06001AEF RID: 6895 RVA: 0x00054638 File Offset: 0x00052838
		internal ICollection GetVirtualPathDependencies()
		{
			Thread currentThread = Thread.CurrentThread;
			CultureInfo currentCulture = currentThread.CurrentCulture;
			HttpRuntime.SetCurrentThreadCultureWithAssert(CultureInfo.InvariantCulture);
			try
			{
				try
				{
					this.PrepareParse();
					this.ParseFile();
				}
				finally
				{
					HttpRuntime.SetCurrentThreadCultureWithAssert(currentCulture);
				}
			}
			catch
			{
				throw;
			}
			return this._virtualPathDependencies;
		}

		// Token: 0x06001AF0 RID: 6896 RVA: 0x00054698 File Offset: 0x00052898
		protected void AddDependency(VirtualPath virtualPath)
		{
			virtualPath = base.ResolveVirtualPath(virtualPath);
			if (this._virtualPathDependencies == null)
			{
				this._virtualPathDependencies = new CaseInsensitiveStringSet();
			}
			this._virtualPathDependencies.Add(virtualPath.VirtualPathString);
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x06001AF1 RID: 6897
		internal abstract string DefaultDirectiveName { get; }

		// Token: 0x06001AF2 RID: 6898 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void PrepareParse()
		{
		}

		// Token: 0x06001AF3 RID: 6899 RVA: 0x000546C7 File Offset: 0x000528C7
		private void ParseFile()
		{
			this.ParseFile(null, this._virtualPath);
		}

		// Token: 0x06001AF4 RID: 6900 RVA: 0x000546D8 File Offset: 0x000528D8
		private void ParseFile(string physicalPath, VirtualPath virtualPath)
		{
			string text = ((physicalPath != null) ? physicalPath : virtualPath.VirtualPathString);
			if (this._circularReferenceChecker.Contains(text))
			{
				throw new HttpException(SR.GetString("Circular_include"));
			}
			this._circularReferenceChecker.Add(text);
			try
			{
				if (physicalPath != null)
				{
					TextReader textReader2;
					TextReader textReader = (textReader2 = Util.ReaderFromFile(physicalPath, virtualPath));
					try
					{
						this.ParseReader(textReader);
						return;
					}
					finally
					{
						if (textReader2 != null)
						{
							((IDisposable)textReader2).Dispose();
						}
					}
				}
				using (Stream stream = virtualPath.OpenFile())
				{
					TextReader textReader = Util.ReaderFromStream(stream, virtualPath);
					this.ParseReader(textReader);
				}
			}
			finally
			{
				this._circularReferenceChecker.Remove(text);
			}
		}

		// Token: 0x06001AF5 RID: 6901 RVA: 0x00054794 File Offset: 0x00052994
		private void ParseReader(TextReader input)
		{
			this.ParseString(input.ReadToEnd());
		}

		// Token: 0x06001AF6 RID: 6902 RVA: 0x000547A4 File Offset: 0x000529A4
		private void ParseString(string text)
		{
			int num = 0;
			for (;;)
			{
				Match match;
				if ((match = BaseParser.textRegex.Match(text, num)).Success)
				{
					num = match.Index + match.Length;
				}
				if (num == text.Length)
				{
					return;
				}
				if ((match = BaseParser.directiveRegex.Match(text, num)).Success)
				{
					IDictionary dictionary = CollectionsUtil.CreateCaseInsensitiveSortedList();
					string text2 = this.ProcessAttributes(match, dictionary);
					this.ProcessDirective(text2, dictionary);
					num = match.Index + match.Length;
				}
				else if ((match = BaseParser.includeRegex.Match(text, num)).Success)
				{
					this.ProcessServerInclude(match);
					num = match.Index + match.Length;
				}
				else if ((match = BaseParser.commentRegex.Match(text, num)).Success)
				{
					num = match.Index + match.Length;
				}
				else
				{
					int num2 = text.IndexOf("<%@", num, StringComparison.Ordinal);
					if (num2 == -1 || num2 == num)
					{
						break;
					}
					num = num2;
				}
				if (num == text.Length)
				{
					return;
				}
			}
		}

		// Token: 0x06001AF7 RID: 6903 RVA: 0x0005489C File Offset: 0x00052A9C
		private void ProcessServerInclude(Match match)
		{
			string value = match.Groups["pathtype"].Value;
			string value2 = match.Groups["filename"].Value;
			if (value2.Length == 0)
			{
				return;
			}
			string text = null;
			VirtualPath virtualPath;
			if (StringUtil.EqualsIgnoreCase(value, "file"))
			{
				if (UrlPath.IsAbsolutePhysicalPath(value2))
				{
					text = value2;
					virtualPath = base.CurrentVirtualPath;
				}
				else
				{
					virtualPath = base.ResolveVirtualPath(VirtualPath.Create(value2));
				}
			}
			else
			{
				if (!StringUtil.EqualsIgnoreCase(value, "virtual"))
				{
					return;
				}
				virtualPath = base.ResolveVirtualPath(VirtualPath.Create(value2));
			}
			VirtualPath virtualPath2 = this._virtualPath;
			try
			{
				this._virtualPath = virtualPath;
				this.ParseFile(text, virtualPath);
			}
			finally
			{
				this._virtualPath = virtualPath2;
			}
		}

		// Token: 0x06001AF8 RID: 6904 RVA: 0x00054960 File Offset: 0x00052B60
		internal virtual void ProcessDirective(string directiveName, IDictionary directive)
		{
			if (directiveName == null || StringUtil.EqualsIgnoreCase(directiveName, this.DefaultDirectiveName))
			{
				this.ProcessMainDirective(directive);
				return;
			}
			if (StringUtil.EqualsIgnoreCase(directiveName, "register"))
			{
				VirtualPath andRemoveVirtualPathAttribute = Util.GetAndRemoveVirtualPathAttribute(directive, "src");
				if (andRemoveVirtualPathAttribute != null)
				{
					this.AddDependency(andRemoveVirtualPathAttribute);
					return;
				}
			}
			else if (StringUtil.EqualsIgnoreCase(directiveName, "reference"))
			{
				VirtualPath andRemoveVirtualPathAttribute2 = Util.GetAndRemoveVirtualPathAttribute(directive, "virtualpath");
				if (andRemoveVirtualPathAttribute2 != null)
				{
					this.AddDependency(andRemoveVirtualPathAttribute2);
				}
				VirtualPath andRemoveVirtualPathAttribute3 = Util.GetAndRemoveVirtualPathAttribute(directive, "page");
				if (andRemoveVirtualPathAttribute3 != null)
				{
					this.AddDependency(andRemoveVirtualPathAttribute3);
				}
				VirtualPath andRemoveVirtualPathAttribute4 = Util.GetAndRemoveVirtualPathAttribute(directive, "control");
				if (andRemoveVirtualPathAttribute4 != null)
				{
					this.AddDependency(andRemoveVirtualPathAttribute4);
					return;
				}
			}
			else if (StringUtil.EqualsIgnoreCase(directiveName, "assembly"))
			{
				VirtualPath andRemoveVirtualPathAttribute5 = Util.GetAndRemoveVirtualPathAttribute(directive, "src");
				if (andRemoveVirtualPathAttribute5 != null)
				{
					this.AddDependency(andRemoveVirtualPathAttribute5);
				}
			}
		}

		// Token: 0x06001AF9 RID: 6905 RVA: 0x00054A44 File Offset: 0x00052C44
		private void ProcessMainDirective(IDictionary mainDirective)
		{
			foreach (object obj in mainDirective)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				string text = ((string)dictionaryEntry.Key).ToLower(CultureInfo.InvariantCulture);
				string text3;
				string text2 = Util.ParsePropertyDeviceFilter(text, out text3);
				this.ProcessMainDirectiveAttribute(text2, text3, (string)dictionaryEntry.Value);
			}
		}

		// Token: 0x06001AFA RID: 6906 RVA: 0x00054ACC File Offset: 0x00052CCC
		internal virtual void ProcessMainDirectiveAttribute(string deviceName, string name, string value)
		{
			if (name == "src")
			{
				string nonEmptyAttribute = Util.GetNonEmptyAttribute(name, value);
				this.AddDependency(VirtualPath.Create(nonEmptyAttribute));
			}
		}

		// Token: 0x06001AFB RID: 6907 RVA: 0x00054AFC File Offset: 0x00052CFC
		private string ProcessAttributes(Match match, IDictionary attribs)
		{
			string text = null;
			CaptureCollection captures = match.Groups["attrname"].Captures;
			CaptureCollection captures2 = match.Groups["attrval"].Captures;
			CaptureCollection captures3 = match.Groups["equal"].Captures;
			for (int i = 0; i < captures.Count; i++)
			{
				string text2 = captures[i].ToString();
				string text3 = captures2[i].ToString();
				bool flag = captures3[i].ToString().Length > 0;
				if (text2 != null && !flag && text == null)
				{
					text = text2;
				}
				else
				{
					try
					{
						if (attribs != null)
						{
							attribs.Add(text2, text3);
						}
					}
					catch (ArgumentException)
					{
					}
				}
			}
			return text;
		}

		// Token: 0x04001877 RID: 6263
		private VirtualPath _virtualPath;

		// Token: 0x04001878 RID: 6264
		private StringSet _virtualPathDependencies;

		// Token: 0x04001879 RID: 6265
		private StringSet _circularReferenceChecker = new CaseInsensitiveStringSet();

		// Token: 0x0400187A RID: 6266
		private PagesSection _pagesConfig;
	}
}
