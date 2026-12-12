using System;
using System.Collections;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace MailBee.Html
{
	/// <summary>
	/// Helper class which provides properties and methods for loading or saving HTML document from/into a stream and examining its contents.
	/// </summary>
	/// <remarks>
	/// <para>Use this class if you need to load HTML document from a stream (or save it into a stream) or
	/// access the collections of links or images contained in the document. In other cases,
	/// you can use <see cref="T:MailBee.Html.Element" /> class on its own.</para>
	/// <para>As alternative to using this class, you can create <see cref="T:MailBee.Html.Element" /> object directly
	/// and use the standard stream classes of .NET framework to fill this <see cref="T:MailBee.Html.Element" /> object with data.
	/// To access links, images, or any other elements, you can use <see cref="M:MailBee.Html.Element.GetAllElementsByName(System.String)" /> method.</para>
	/// </remarks>
	/// <example>The example is available in <see cref="M:MailBee.Html.RuleSet.AddTagRemovalRule(System.String,MailBee.Html.TagAttributeCollection)" /> topic.</example>
	// Token: 0x02000008 RID: 8
	public class Processor
	{
		// Token: 0x0600006A RID: 106 RVA: 0x000052BF File Offset: 0x000042BF
		public Processor()
		{
			this.b = 0;
			this.c = true;
			this.a = new Element();
		}

		/// <summary>
		/// Gets or sets whether the object will throw exceptions on errors. 
		/// </summary>
		/// <value>A bool value indicating whether the object will throw exceptions
		/// on errors. The default value is <b>true</b>.</value>
		/// <remarks>When exceptions are disabled and an error occurs, the object methods return <b>false</b>
		/// (or a null reference (<b>Nothing</b> in Visual Basic) if the method normally returns
		/// an object). You can use <see cref="P:MailBee.Html.Processor.LastResult" /> members to get more information about the error.
		/// <note>
		/// Even if this property is set to <b>false</b>, the exceptions which occur
		/// due to errors in MailBee usage will still be thrown.
		/// <para>
		/// Typical example of such errors is passing invalid arguments to methods. Such exceptions
		/// indicate programming errors in the application being developed, and thus cannot be supressed.
		/// </para>
		/// </note>
		/// </remarks>
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600006B RID: 107 RVA: 0x000052E0 File Offset: 0x000042E0
		// (set) Token: 0x0600006C RID: 108 RVA: 0x000052E8 File Offset: 0x000042E8
		public bool ThrowExceptions
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		/// <summary>
		/// Gets the code of the last occurred error.
		/// </summary>
		/// <value>
		/// An integer value containing a numeric code of the last error, or the <see cref="F:MailBee.ErrorCodes.OK" />
		/// value if no errors occurred. The default value is <see cref="F:MailBee.ErrorCodes.OK" />.
		/// </value>
		/// <remarks>The error code is one of constants defined in <see cref="T:MailBee.ErrorCodes" /> class.</remarks>
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600006D RID: 109 RVA: 0x000052F1 File Offset: 0x000042F1
		public int LastResult
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets the list of all links (&lt;A HREF&gt; tags) in <see cref="P:MailBee.Html.Processor.Dom" /> HTML document.
		/// </summary>
		/// <value>A reference to the collection containing all the hyperlinks in the current HTML document.</value>
		/// <remarks>To remove links from HTML, use <see cref="M:MailBee.Html.RuleSet.AddTagRemovalRule(System.String,MailBee.Html.TagAttributeCollection)" /> method.</remarks>
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600006E RID: 110 RVA: 0x000052FC File Offset: 0x000042FC
		public ElementReadOnlyCollection AHRefs
		{
			get
			{
				ElementCollection elementCollection = new ElementCollection();
				elementCollection.Add(this.Dom);
				this.Dom.a(elementCollection);
				for (int i = elementCollection.Count - 1; i >= 0; i--)
				{
					if (elementCollection[i].TagName != null && elementCollection[i].TagName.ToLower() == "a")
					{
						bool flag = false;
						using (IEnumerator enumerator = elementCollection[i].Attributes.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								if (((TagAttribute)enumerator.Current).Name.ToLower() == "href")
								{
									flag = true;
								}
							}
						}
						if (!flag)
						{
							elementCollection.IsInnerTreeProcessLocked = true;
							elementCollection.Remove(elementCollection[i]);
							elementCollection.IsInnerTreeProcessLocked = false;
						}
					}
					else
					{
						elementCollection.IsInnerTreeProcessLocked = true;
						elementCollection.Remove(elementCollection[i]);
						elementCollection.IsInnerTreeProcessLocked = false;
					}
				}
				return new ElementReadOnlyCollection(elementCollection);
			}
		}

		/// <summary>
		/// Gets the list of all &lt;IMG&gt; tags in <see cref="P:MailBee.Html.Processor.Dom" /> HTML document.
		/// </summary>
		/// <value>A reference to the collection containing all the images in the current HTML document.</value>
		/// <remarks>To remove images from HTML, use <see cref="M:MailBee.Html.RuleSet.AddTagRemovalRule(System.String,MailBee.Html.TagAttributeCollection)" /> method.</remarks>
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00005418 File Offset: 0x00004418
		public ElementReadOnlyCollection Images
		{
			get
			{
				ElementCollection elementCollection = new ElementCollection();
				elementCollection.Add(this.Dom);
				this.Dom.a(elementCollection);
				for (int i = elementCollection.Count - 1; i >= 0; i--)
				{
					if (elementCollection[i].TagName == null || elementCollection[i].TagName.ToLower() != "img")
					{
						elementCollection.IsInnerTreeProcessLocked = true;
						elementCollection.Remove(elementCollection[i]);
						elementCollection.IsInnerTreeProcessLocked = false;
					}
				}
				return new ElementReadOnlyCollection(elementCollection);
			}
		}

		/// <summary>
		/// Gets the root <see cref="T:MailBee.Html.Element" /> object which represents the entire HTML document.
		/// </summary>
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000070 RID: 112 RVA: 0x000054A3 File Offset: 0x000044A3
		public Element Dom
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Html.Processor.LoadFromStream(System.IO.Stream,System.Text.Encoding)" />.
		/// </summary>
		/// <param name="inputStream">The stream representing the content of the HTML markup.</param>
		/// <param name="enc">The encoding to use for decoding stream data from bytes to string.
		/// If a null reference (<b>Nothing</b> in Visual Basic), UTF-8 encoding will be used.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is
		/// <b>true</b> if the entire data was successfully read from the stream; otherwise, <b>false</b>. </returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="inputStream" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.MailBeeStreamException">A stream error occurred and <see cref="P:MailBee.Html.Processor.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000071 RID: 113 RVA: 0x000054AC File Offset: 0x000044AC
		public Task<bool> LoadFromStreamAsync(Stream inputStream, Encoding enc)
		{
			Processor.b b;
			b.c = this;
			b.d = inputStream;
			b.e = enc;
			b.b = AsyncTaskMethodBuilder<bool>.Create();
			b.a = -1;
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = b.b;
			asyncTaskMethodBuilder.Start<Processor.b>(ref b);
			return b.b.Task;
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Html.Processor.SaveToStream(System.IO.Stream,System.Text.Encoding)" />.
		/// </summary>
		/// <param name="outputStream">The stream where the HTML markup should be saved to.</param>
		/// <param name="enc">The encoding to use for encoding the HTML data from string into bytes.
		/// If a null reference (<b>Nothing</b> in Visual Basic), UTF-8 encoding will be used.</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is
		/// <b>true</b> if the entire data was successfully encoded and saved into the stream; otherwise, <b>false</b>.
		/// </returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="outputStream" /> is a null reference (<b>Nothing</b> in Visual Basic).
		/// </exception>
		/// <exception cref="T:MailBee.MailBeeStreamException">The given stream does not support writing or stream I/O error occurred, and <see cref="P:MailBee.Html.Processor.ThrowExceptions" /> is true.</exception>
		// Token: 0x06000072 RID: 114 RVA: 0x00005504 File Offset: 0x00004504
		public Task<bool> SaveToStreamAsync(Stream outputStream, Encoding enc)
		{
			Processor.a a;
			a.c = this;
			a.d = outputStream;
			a.e = enc;
			a.b = AsyncTaskMethodBuilder<bool>.Create();
			a.a = -1;
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = a.b;
			asyncTaskMethodBuilder.Start<Processor.a>(ref a);
			return a.b.Task;
		}

		/// <summary>
		/// Loads HTML markup from a stream.
		/// </summary>
		/// <param name="inputStream">The stream representing the content of the HTML markup.</param>
		/// <param name="enc">The encoding to use for decoding stream data from bytes to string.
		/// If a null reference (<b>Nothing</b> in Visual Basic), UTF-8 encoding will be used.</param>
		/// <returns>
		/// <b>true</b> if the entire data was successfully read from the stream; otherwise, <b>false</b>.
		/// </returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="inputStream" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.MailBeeStreamException">A stream error occurred and <see cref="P:MailBee.Html.Processor.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06000073 RID: 115 RVA: 0x0000555C File Offset: 0x0000455C
		public bool LoadFromStream(Stream inputStream, Encoding enc)
		{
			this.b = 0;
			if (inputStream == null)
			{
				this.b = 21;
				throw new MailBeeInvalidArgumentException(this.b);
			}
			if (enc == null)
			{
				enc = Encoding.UTF8;
			}
			if (inputStream.CanRead)
			{
				try
				{
					StreamReader streamReader = new StreamReader(inputStream, enc);
					this.a = new Element(streamReader.ReadToEnd());
				}
				catch (IOException ex)
				{
					this.b = 30;
					if (this.c)
					{
						throw new MailBeeStreamException(30, ex);
					}
					return false;
				}
				return true;
			}
			this.b = 40;
			if (this.c)
			{
				throw new MailBeeStreamException(this.b);
			}
			return false;
		}

		/// <summary>
		/// Saves HTML markup into a stream.
		/// </summary>
		/// <param name="outputStream">The stream where the HTML markup should be saved to.</param>
		/// <param name="enc">The encoding to use for encoding the HTML data from string into bytes.
		/// If a null reference (<b>Nothing</b> in Visual Basic), UTF-8 encoding will be used.</param>
		/// <returns>
		/// <b>true</b> if the entire data was successfully encoded and saved into the stream; otherwise, <b>false</b>.
		/// </returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="outputStream" /> is a null reference (<b>Nothing</b> in Visual Basic).
		/// </exception>
		/// <exception cref="T:MailBee.MailBeeStreamException">The given stream does not support writing or stream I/O error occurred, and <see cref="P:MailBee.Html.Processor.ThrowExceptions" /> is true.</exception>
		// Token: 0x06000074 RID: 116 RVA: 0x00005604 File Offset: 0x00004604
		public bool SaveToStream(Stream outputStream, Encoding enc)
		{
			this.b = 0;
			if (outputStream == null)
			{
				this.b = 21;
				throw new MailBeeInvalidArgumentException(this.b);
			}
			if (enc == null)
			{
				enc = Encoding.UTF8;
			}
			try
			{
				byte[] bytes = enc.GetBytes(this.Dom.OuterHtml);
				outputStream.Write(bytes, 0, bytes.Length);
			}
			catch (IOException ex)
			{
				this.b = 30;
				if (this.c)
				{
					throw new MailBeeStreamException(30, ex);
				}
				return false;
			}
			return true;
		}

		// Token: 0x04000033 RID: 51
		private Element a;

		// Token: 0x04000034 RID: 52
		private int b;

		// Token: 0x04000035 RID: 53
		private bool c;
	}
}
