using System;
using System.ComponentModel;
using System.Design;
using System.Drawing.Design;
using System.Runtime.InteropServices;

namespace System.Windows.Forms.Design
{
	/// <summary>Provides a user interface for choosing a folder from the file system.</summary>
	// Token: 0x020002E4 RID: 740
	public class FolderNameEditor : UITypeEditor
	{
		/// <summary>Edits the specified object using the editor style provided by <see cref="M:System.Windows.Forms.Design.FolderNameEditor.GetEditStyle(System.ComponentModel.ITypeDescriptorContext)" />.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that can be used to gain additional context information.</param>
		/// <param name="provider">A service object provider.</param>
		/// <param name="value">The value to set.</param>
		/// <returns>The new value of the object, or the old value if the object couldn't be updated.</returns>
		// Token: 0x06001D9C RID: 7580 RVA: 0x000B381F File Offset: 0x000B1A1F
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (this.folderBrowser == null)
			{
				this.folderBrowser = new FolderNameEditor.FolderBrowser();
				this.InitializeDialog(this.folderBrowser);
			}
			if (this.folderBrowser.ShowDialog() != DialogResult.OK)
			{
				return value;
			}
			return this.folderBrowser.DirectoryPath;
		}

		/// <summary>Gets the editing style used by the <see cref="M:System.Windows.Forms.Design.FolderNameEditor.EditValue(System.ComponentModel.ITypeDescriptorContext,System.IServiceProvider,System.Object)" /> method.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that can be used to gain additional context information.</param>
		/// <returns>A <see cref="T:System.Drawing.Design.UITypeEditorEditStyle" /> enumeration value indicating the provided editing style.</returns>
		// Token: 0x06001D9D RID: 7581 RVA: 0x00009D4C File Offset: 0x00007F4C
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.Modal;
		}

		/// <summary>Initializes the folder browser dialog.</summary>
		/// <param name="folderBrowser">A <see cref="T:System.Windows.Forms.Design.FolderNameEditor.FolderBrowser" /> to choose a folder.</param>
		// Token: 0x06001D9E RID: 7582 RVA: 0x00003937 File Offset: 0x00001B37
		protected virtual void InitializeDialog(FolderNameEditor.FolderBrowser folderBrowser)
		{
		}

		// Token: 0x04001785 RID: 6021
		private FolderNameEditor.FolderBrowser folderBrowser;

		/// <summary>Represents a dialog box that allows the user to choose a folder. This class cannot be inherited.</summary>
		// Token: 0x02000571 RID: 1393
		protected sealed class FolderBrowser : Component
		{
			/// <summary>The styles the folder browser will use when browsing folders. This should be a combination of flags from the <see cref="T:System.Windows.Forms.Design.FolderNameEditor.FolderBrowserStyles" /> enumeration.</summary>
			/// <returns>A <see cref="T:System.Windows.Forms.Design.FolderNameEditor.FolderBrowserStyles" /> enumeration member that indicates behavior for the <see cref="T:System.Windows.Forms.Design.FolderNameEditor.FolderBrowser" /> to use.</returns>
			// Token: 0x170009AC RID: 2476
			// (get) Token: 0x060031E3 RID: 12771 RVA: 0x0010F7D1 File Offset: 0x0010D9D1
			// (set) Token: 0x060031E4 RID: 12772 RVA: 0x0010F7D9 File Offset: 0x0010D9D9
			public FolderNameEditor.FolderBrowserStyles Style
			{
				get
				{
					return this.publicOptions;
				}
				set
				{
					this.publicOptions = value;
				}
			}

			/// <summary>Gets the directory path to the object the user picked.</summary>
			/// <returns>The directory path to the object the user picked.</returns>
			// Token: 0x170009AD RID: 2477
			// (get) Token: 0x060031E5 RID: 12773 RVA: 0x0010F7E2 File Offset: 0x0010D9E2
			public string DirectoryPath
			{
				get
				{
					return this.directoryPath;
				}
			}

			/// <summary>Gets or sets the start location of the root node.</summary>
			/// <returns>A <see cref="T:System.Windows.Forms.Design.FolderNameEditor.FolderBrowserFolder" /> that indicates the location for the folder browser to initially browse to.</returns>
			// Token: 0x170009AE RID: 2478
			// (get) Token: 0x060031E6 RID: 12774 RVA: 0x0010F7EA File Offset: 0x0010D9EA
			// (set) Token: 0x060031E7 RID: 12775 RVA: 0x0010F7F2 File Offset: 0x0010D9F2
			public FolderNameEditor.FolderBrowserFolder StartLocation
			{
				get
				{
					return this.startLocation;
				}
				set
				{
					this.startLocation = value;
				}
			}

			/// <summary>Gets or sets a description to show above the folders.</summary>
			/// <returns>The description to show above the folders.</returns>
			// Token: 0x170009AF RID: 2479
			// (get) Token: 0x060031E8 RID: 12776 RVA: 0x0010F7FB File Offset: 0x0010D9FB
			// (set) Token: 0x060031E9 RID: 12777 RVA: 0x0010F803 File Offset: 0x0010DA03
			public string Description
			{
				get
				{
					return this.descriptionText;
				}
				set
				{
					this.descriptionText = ((value == null) ? string.Empty : value);
				}
			}

			// Token: 0x060031EA RID: 12778 RVA: 0x0010F818 File Offset: 0x0010DA18
			private static UnsafeNativeMethods.IMalloc GetSHMalloc()
			{
				UnsafeNativeMethods.IMalloc[] array = new UnsafeNativeMethods.IMalloc[1];
				UnsafeNativeMethods.Shell32.SHGetMalloc(array);
				return array[0];
			}

			/// <summary>Shows the folder browser dialog.</summary>
			/// <returns>The <see cref="T:System.Windows.Forms.DialogResult" /> from the form.</returns>
			// Token: 0x060031EB RID: 12779 RVA: 0x0010F836 File Offset: 0x0010DA36
			public DialogResult ShowDialog()
			{
				return this.ShowDialog(null);
			}

			/// <summary>Shows the folder browser dialog with the specified owner.</summary>
			/// <param name="owner">Top-level window that will own the modal dialog (e.g.: System.Windows.Forms.Form).</param>
			/// <returns>The <see cref="T:System.Windows.Forms.DialogResult" /> from the form.</returns>
			// Token: 0x060031EC RID: 12780 RVA: 0x0010F840 File Offset: 0x0010DA40
			public DialogResult ShowDialog(IWin32Window owner)
			{
				IntPtr zero = IntPtr.Zero;
				IntPtr intPtr;
				if (owner != null)
				{
					intPtr = owner.Handle;
				}
				else
				{
					intPtr = UnsafeNativeMethods.GetActiveWindow();
				}
				UnsafeNativeMethods.Shell32.SHGetSpecialFolderLocation(intPtr, (int)this.startLocation, ref zero);
				if (zero == IntPtr.Zero)
				{
					return DialogResult.Cancel;
				}
				int num = (int)(this.publicOptions | (FolderNameEditor.FolderBrowserStyles)this.privateOptions);
				if ((num & 64) != 0)
				{
					Application.OleRequired();
				}
				IntPtr intPtr2 = IntPtr.Zero;
				try
				{
					UnsafeNativeMethods.BROWSEINFO browseinfo = new UnsafeNativeMethods.BROWSEINFO();
					IntPtr intPtr3 = Marshal.AllocHGlobal(FolderNameEditor.FolderBrowser.MAX_PATH);
					browseinfo.pidlRoot = zero;
					browseinfo.hwndOwner = intPtr;
					browseinfo.pszDisplayName = intPtr3;
					browseinfo.lpszTitle = this.descriptionText;
					browseinfo.ulFlags = num;
					browseinfo.lpfn = IntPtr.Zero;
					browseinfo.lParam = IntPtr.Zero;
					browseinfo.iImage = 0;
					intPtr2 = UnsafeNativeMethods.Shell32.SHBrowseForFolder(browseinfo);
					if (intPtr2 == IntPtr.Zero)
					{
						return DialogResult.Cancel;
					}
					UnsafeNativeMethods.Shell32.SHGetPathFromIDList(intPtr2, intPtr3);
					this.directoryPath = Marshal.PtrToStringAuto(intPtr3);
					Marshal.FreeHGlobal(intPtr3);
				}
				finally
				{
					UnsafeNativeMethods.IMalloc shmalloc = FolderNameEditor.FolderBrowser.GetSHMalloc();
					shmalloc.Free(zero);
					if (intPtr2 != IntPtr.Zero)
					{
						shmalloc.Free(intPtr2);
					}
				}
				return DialogResult.OK;
			}

			// Token: 0x04002165 RID: 8549
			private static readonly int MAX_PATH = 260;

			// Token: 0x04002166 RID: 8550
			private FolderNameEditor.FolderBrowserFolder startLocation;

			// Token: 0x04002167 RID: 8551
			private FolderNameEditor.FolderBrowserStyles publicOptions = FolderNameEditor.FolderBrowserStyles.RestrictToFilesystem;

			// Token: 0x04002168 RID: 8552
			private UnsafeNativeMethods.BrowseInfos privateOptions = UnsafeNativeMethods.BrowseInfos.NewDialogStyle;

			// Token: 0x04002169 RID: 8553
			private string descriptionText = string.Empty;

			// Token: 0x0400216A RID: 8554
			private string directoryPath = string.Empty;
		}

		/// <summary>Defines identifiers used to indicate the root folder for a folder browser to initially browse to.</summary>
		// Token: 0x02000572 RID: 1394
		protected enum FolderBrowserFolder
		{
			/// <summary>The user's desktop.</summary>
			// Token: 0x0400216C RID: 8556
			Desktop,
			/// <summary>The user's favorites list.</summary>
			// Token: 0x0400216D RID: 8557
			Favorites = 6,
			/// <summary>The contents of the My Computer icon.</summary>
			// Token: 0x0400216E RID: 8558
			MyComputer = 17,
			/// <summary>The user's My Documents folder.</summary>
			// Token: 0x0400216F RID: 8559
			MyDocuments = 5,
			/// <summary>User's location to store pictures.</summary>
			// Token: 0x04002170 RID: 8560
			MyPictures = 39,
			/// <summary>Network and dial-up connections.</summary>
			// Token: 0x04002171 RID: 8561
			NetAndDialUpConnections = 49,
			/// <summary>The network neighborhood.</summary>
			// Token: 0x04002172 RID: 8562
			NetworkNeighborhood = 18,
			/// <summary>A folder containing installed printers.</summary>
			// Token: 0x04002173 RID: 8563
			Printers = 4,
			/// <summary>A folder containing shortcuts to recently opened files.</summary>
			// Token: 0x04002174 RID: 8564
			Recent = 8,
			/// <summary>A folder containing shortcuts to applications to send documents to.</summary>
			// Token: 0x04002175 RID: 8565
			SendTo,
			/// <summary>The user's start menu.</summary>
			// Token: 0x04002176 RID: 8566
			StartMenu = 11,
			/// <summary>The user's file templates.</summary>
			// Token: 0x04002177 RID: 8567
			Templates = 21
		}

		/// <summary>Defines identifiers used to specify behavior of a <see cref="T:System.Windows.Forms.Design.FolderNameEditor.FolderBrowser" />.</summary>
		// Token: 0x02000573 RID: 1395
		[Flags]
		protected enum FolderBrowserStyles
		{
			/// <summary>The folder browser can only return computers. If the user selects anything other than a computer, the OK button is grayed.</summary>
			// Token: 0x04002179 RID: 8569
			BrowseForComputer = 4096,
			/// <summary>The folder browser can return any object that it can return.</summary>
			// Token: 0x0400217A RID: 8570
			BrowseForEverything = 16384,
			/// <summary>The folder browser can only return printers. If the user selects anything other than a printer, the OK button is grayed.</summary>
			// Token: 0x0400217B RID: 8571
			BrowseForPrinter = 8192,
			/// <summary>The folder browser will not include network folders below the domain level in the dialog box's tree view control, or allow navigation to network locations outside of the domain.</summary>
			// Token: 0x0400217C RID: 8572
			RestrictToDomain = 2,
			/// <summary>The folder browser will only return local file system directories. If the user selects folders that are not part of the local file system, the OK button is grayed.</summary>
			// Token: 0x0400217D RID: 8573
			RestrictToFilesystem = 1,
			/// <summary>The folder browser will only return obejcts of the local file system that are within the root folder or a subfolder of the root folder. If the user selects a subfolder of the root folder that is not part of the local file system, the OK button is grayed.</summary>
			// Token: 0x0400217E RID: 8574
			RestrictToSubfolders = 8,
			/// <summary>The folder browser includes a <see cref="T:System.Windows.Forms.TextBox" /> control in the browse dialog box that allows the user to type the name of an item.</summary>
			// Token: 0x0400217F RID: 8575
			ShowTextBox = 16
		}
	}
}
