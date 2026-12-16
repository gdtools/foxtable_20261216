using System;
using System.ComponentModel;
using System.IO;

namespace Foxtable
{
	// Token: 0x020002AF RID: 687
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class FileWatchEventArgs
	{
		// Token: 0x060024E7 RID: 9447 RVA: 0x0010D72D File Offset: 0x0010B92D
		public FileWatchEventArgs(FileSystemEventArgs A_0)
		{
			this.OO._o0o. = A_0;
		}

		/// <summary>
		/// 触发事件的文件名，不含路径
		/// </summary>
		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x060024E8 RID: 9448 RVA: 0x0010D73C File Offset: 0x0010B93C
		public string Name
		{
			get
			{
				return this.OO._o0o..Name;
			}
		}

		/// <summary>
		/// 触发事件的文件名，含路径
		/// </summary>
		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x060024E9 RID: 9449 RVA: 0x0010D749 File Offset: 0x0010B949
		public string FullPath
		{
			get
			{
				return this.OO._o0o..FullPath;
			}
		}

		// Token: 0x04000F36 RID: 3894
		private FileSystemEventArgs <<EMPTY_NAME>>;
	}
}
