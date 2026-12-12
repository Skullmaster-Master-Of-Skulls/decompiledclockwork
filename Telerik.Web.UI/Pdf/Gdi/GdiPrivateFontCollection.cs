using System;
using System.Collections;
using System.IO;

namespace Telerik.Pdf.Gdi
{
	/// <summary>
	///     Installs a collection of private fonts on the system and uninstalls 
	///     them when disposed.
	/// </summary>
	// Token: 0x02001631 RID: 5681
	public class GdiPrivateFontCollection
	{
		/// <summary>
		///     Adds <i>filename</i> to this private font collection.
		/// </summary>
		/// <param name="filename">
		///     Absolute path to a TrueType font or collection.
		/// </param>
		/// <seealso cref="M:Telerik.Pdf.Gdi.GdiPrivateFontCollection.AddFontFile(System.IO.FileInfo)" />
		/// <exception cref="T:System.ArgumentNullException">If <i>filename</i> is null.</exception>
		/// <exception cref="T:System.ArgumentException">If <i>filename</i> is the empty string.</exception>
		// Token: 0x0600DCE9 RID: 56553 RVA: 0x003046B1 File Offset: 0x003028B1
		public void AddFontFile(string filename)
		{
			if (filename == null)
			{
				throw new ArgumentNullException("filename", "Parameter cannot be null");
			}
			if (string.IsNullOrEmpty(filename))
			{
				throw new ArgumentException("filename", "Parameter cannot be empty string");
			}
			this.AddFontFile(new FileInfo(filename));
		}

		/// <summary>
		///     Adds <i>fontFile</i> to this private font collection.
		/// </summary>
		/// <param name="fontFile">
		///     Absolute path to a TrueType font or collection.
		/// </param>
		/// <exception cref="T:System.IO.FileNotFoundException">
		///     If <i>fontFile</i> does not exist.
		/// </exception>
		/// <exception cref="T:System.ArgumentException">
		///     If <i>fontFile</i> has already been added.
		/// </exception>
		/// <exception cref="T:System.ArgumentException">
		///     If <i>fontFile</i> cannot be added to the system font collection.
		/// </exception>
		// Token: 0x0600DCEA RID: 56554 RVA: 0x003046EC File Offset: 0x003028EC
		public void AddFontFile(FileInfo fontFile)
		{
			if (fontFile == null)
			{
				throw new ArgumentNullException("fontFile", "Parameter cannot be null");
			}
			if (!fontFile.Exists)
			{
				throw new FileNotFoundException("Font file does not exist", fontFile.FullName);
			}
			if (this.fonts.Contains(fontFile.FullName))
			{
				throw new ArgumentException("Font file already exists", "fontFile");
			}
			string fullName = fontFile.FullName;
			this.fonts.Add(fullName, string.Empty);
			if (NativeMethods.AddFontResourceEx(fullName, 16, 0) == 0)
			{
				throw new ArgumentException("Unable to add font file: " + fullName, "fontFile");
			}
		}

		/// <summary>
		///     Specifies that only the process that called the AddFontResourceEx 
		///     function can use this font.
		/// </summary>
		// Token: 0x04003E66 RID: 15974
		private const int FR_PRIVATE = 16;

		/// <summary>
		///     Specifies that no process, including the process that called the 
		///     AddFontResourceEx function, can enumerate this font.
		/// </summary>
		// Token: 0x04003E67 RID: 15975
		private const int FR_NOT_ENUM = 32;

		/// <summary>
		///     Collection of absolute filenames.
		/// </summary>
		// Token: 0x04003E68 RID: 15976
		private IDictionary fonts = new Hashtable();
	}
}
