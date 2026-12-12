using System;
using System.ComponentModel;
using System.Text;
using NLog.Config;

namespace NLog.LayoutRenderers.Wrappers
{
	/// <summary>
	/// Filters characters not allowed in the file names by replacing them with safe character.
	/// </summary>
	// Token: 0x020000FD RID: 253
	[LayoutRenderer("filesystem-normalize")]
	[AmbientProperty("FSNormalize")]
	[ThreadAgnostic]
	public sealed class FileSystemNormalizeLayoutRendererWrapper : WrapperLayoutRendererBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.Wrappers.FileSystemNormalizeLayoutRendererWrapper" /> class.
		/// </summary>
		// Token: 0x0600071D RID: 1821 RVA: 0x0000FD95 File Offset: 0x0000DF95
		public FileSystemNormalizeLayoutRendererWrapper()
		{
			this.FSNormalize = true;
		}

		/// <summary>
		/// Gets or sets a value indicating whether to modify the output of this renderer so it can be used as a part of file path
		/// (illegal characters are replaced with '_').
		/// </summary>
		/// <docgen category="Advanced Options" order="10" />
		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600071E RID: 1822 RVA: 0x0000FDA4 File Offset: 0x0000DFA4
		// (set) Token: 0x0600071F RID: 1823 RVA: 0x0000FDAC File Offset: 0x0000DFAC
		[DefaultValue(true)]
		public bool FSNormalize { get; set; }

		/// <summary>
		/// Post-processes the rendered message. 
		/// </summary>
		/// <param name="text">The text to be post-processed.</param>
		/// <returns>Padded and trimmed string.</returns>
		// Token: 0x06000720 RID: 1824 RVA: 0x0000FDB8 File Offset: 0x0000DFB8
		protected override string Transform(string text)
		{
			if (this.FSNormalize)
			{
				StringBuilder stringBuilder = new StringBuilder(text);
				for (int i = 0; i < stringBuilder.Length; i++)
				{
					char c = stringBuilder[i];
					if (!FileSystemNormalizeLayoutRendererWrapper.IsSafeCharacter(c))
					{
						stringBuilder[i] = '_';
					}
				}
				return stringBuilder.ToString();
			}
			return text;
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x0000FE06 File Offset: 0x0000E006
		private static bool IsSafeCharacter(char c)
		{
			return char.IsLetterOrDigit(c) || c == '_' || c == '-' || c == '.' || c == ' ';
		}
	}
}
