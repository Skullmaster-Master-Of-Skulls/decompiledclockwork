using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Net.Http.Formatting.Internal;
using System.Net.Http.Formatting.Parsers;
using System.Net.Http.Properties;
using System.Text;
using System.Threading;
using System.Web.Http;

namespace System.Net.Http.Formatting
{
	/// <summary>Represent the collection of form data.</summary>
	// Token: 0x0200002F RID: 47
	public class FormDataCollection : IEnumerable<KeyValuePair<string, string>>, IEnumerable
	{
		/// <summary>Initializes a new instance of <see cref="T:System.Net.Http.Formatting.FormDataCollection" /> class.</summary>
		/// <param name="pairs">The pairs.</param>
		// Token: 0x0600015C RID: 348 RVA: 0x0000672B File Offset: 0x0000492B
		public FormDataCollection(IEnumerable<KeyValuePair<string, string>> pairs)
		{
			if (pairs == null)
			{
				throw Error.ArgumentNull("pairs");
			}
			this._pairs = pairs;
		}

		/// <summary>Initializes a new instance of <see cref="T:System.Net.Http.Formatting.FormDataCollection" /> class.</summary>
		/// <param name="uri">The URI</param>
		// Token: 0x0600015D RID: 349 RVA: 0x00006748 File Offset: 0x00004948
		public FormDataCollection(Uri uri)
		{
			if (uri == null)
			{
				throw Error.ArgumentNull("uri");
			}
			string text = uri.Query;
			if (text != null && text.Length > 0 && text[0] == '?')
			{
				text = text.Substring(1);
			}
			this._pairs = FormDataCollection.ParseQueryString(text);
		}

		/// <summary>Initializes a new instance of <see cref="T:System.Net.Http.Formatting.FormDataCollection" /> class.</summary>
		/// <param name="query">The query.</param>
		// Token: 0x0600015E RID: 350 RVA: 0x000067A1 File Offset: 0x000049A1
		public FormDataCollection(string query)
		{
			this._pairs = FormDataCollection.ParseQueryString(query);
		}

		/// <summary>Gets values associated with a given key. If there are multiple values, they're concatenated.</summary>
		/// <returns>Values associated with a given key. If there are multiple values, they're concatenated.</returns>
		// Token: 0x17000039 RID: 57
		public string this[string name]
		{
			get
			{
				return this.Get(name);
			}
		}

		// Token: 0x06000160 RID: 352 RVA: 0x000067C0 File Offset: 0x000049C0
		private static IEnumerable<KeyValuePair<string, string>> ParseQueryString(string query)
		{
			List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
			if (string.IsNullOrWhiteSpace(query))
			{
				return list;
			}
			byte[] bytes = Encoding.UTF8.GetBytes(query);
			FormUrlEncodedParser formUrlEncodedParser = new FormUrlEncodedParser(list, long.MaxValue);
			int num = 0;
			ParserState parserState = formUrlEncodedParser.ParseBuffer(bytes, bytes.Length, ref num, true);
			if (parserState != ParserState.Done)
			{
				throw Error.InvalidOperation(Resources.FormUrlEncodedParseError, new object[] { num });
			}
			return list;
		}

		/// <summary>Reads the collection of form data as a collection of name value.</summary>
		/// <returns>The collection of form data as a collection of name value.</returns>
		// Token: 0x06000161 RID: 353 RVA: 0x00006830 File Offset: 0x00004A30
		public NameValueCollection ReadAsNameValueCollection()
		{
			if (this._nameValueCollection == null)
			{
				HttpValueCollection httpValueCollection = HttpValueCollection.Create(this);
				Interlocked.Exchange<NameValueCollection>(ref this._nameValueCollection, httpValueCollection);
			}
			return this._nameValueCollection;
		}

		/// <summary>Gets the collection of form data.</summary>
		/// <returns>The collection of form data.</returns>
		/// <param name="key">The key.</param>
		// Token: 0x06000162 RID: 354 RVA: 0x0000685F File Offset: 0x00004A5F
		public string Get(string key)
		{
			return this.ReadAsNameValueCollection().Get(key);
		}

		/// <summary>Gets the values of the collection of form data.</summary>
		/// <returns>The values of the collection of form data.</returns>
		/// <param name="key">The key.</param>
		// Token: 0x06000163 RID: 355 RVA: 0x0000686D File Offset: 0x00004A6D
		public string[] GetValues(string key)
		{
			return this.ReadAsNameValueCollection().GetValues(key);
		}

		/// <summary>Gets an enumerable that iterates through the collection.</summary>
		/// <returns>The enumerable that iterates through the collection.</returns>
		// Token: 0x06000164 RID: 356 RVA: 0x0000687B File Offset: 0x00004A7B
		public IEnumerator<KeyValuePair<string, string>> GetEnumerator()
		{
			return this._pairs.GetEnumerator();
		}

		/// <summary>Gets an enumerable that iterates through the collection.</summary>
		/// <returns>The enumerable that iterates through the collection.</returns>
		// Token: 0x06000165 RID: 357 RVA: 0x00006888 File Offset: 0x00004A88
		IEnumerator IEnumerable.GetEnumerator()
		{
			IEnumerable pairs = this._pairs;
			return pairs.GetEnumerator();
		}

		// Token: 0x04000067 RID: 103
		private readonly IEnumerable<KeyValuePair<string, string>> _pairs;

		// Token: 0x04000068 RID: 104
		private NameValueCollection _nameValueCollection;
	}
}
