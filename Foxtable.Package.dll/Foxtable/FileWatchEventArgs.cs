using System;
using System.ComponentModel;
using System.IO;

namespace Foxtable
{
	// Token: 0x0200029F RID: 671
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class FileWatchEventArgs
	{
		// Token: 0x060022C3 RID: 8899 RVA: 0x000EDB9D File Offset: 0x000EBD9D
		public FileWatchEventArgs(FileSystemEventArgs A_0)
		{
			this.OO._o0o. = A_0;
		}

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x060022C4 RID: 8900 RVA: 0x000EDBAC File Offset: 0x000EBDAC
		public string Name
		{
			get
			{
				return this.OO._o0o..Name;
			}
		}

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x060022C5 RID: 8901 RVA: 0x000EDBB9 File Offset: 0x000EBDB9
		public string FullPath
		{
			get
			{
				return this.OO._o0o..FullPath;
			}
		}

		// Token: 0x04000E51 RID: 3665
		private FileSystemEventArgs <<EMPTY_NAME>>;
	}
}
