using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x020000B7 RID: 183
	[ComVisible(true)]
	[o_00__("2707")]
	public class FileInfo
	{
		// Token: 0x06000787 RID: 1927 RVA: 0x0002F8D4 File Offset: 0x0002DAD4
		public FileInfo(string A_0)
		{
			this.oooOOOO.o. = new FileInfo(A_0);
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000788 RID: 1928 RVA: 0x0002F8E8 File Offset: 0x0002DAE8
		// (set) Token: 0x06000789 RID: 1929 RVA: 0x0002F8F5 File Offset: 0x0002DAF5
		public DateTime CreationTime
		{
			get
			{
				return this.oooOOOO.o..CreationTime;
			}
			set
			{
				this.oooOOOO.o..CreationTime = value;
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x0600078A RID: 1930 RVA: 0x0002F903 File Offset: 0x0002DB03
		// (set) Token: 0x0600078B RID: 1931 RVA: 0x0002F910 File Offset: 0x0002DB10
		public DateTime LastAccessTime
		{
			get
			{
				return this.oooOOOO.o..LastAccessTime;
			}
			set
			{
				this.oooOOOO.o..LastAccessTime = value;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x0600078C RID: 1932 RVA: 0x0002F91E File Offset: 0x0002DB1E
		// (set) Token: 0x0600078D RID: 1933 RVA: 0x0002F92B File Offset: 0x0002DB2B
		public DateTime LastWriteTime
		{
			get
			{
				return this.oooOOOO.o..LastWriteTime;
			}
			set
			{
				this.oooOOOO.o..LastWriteTime = value;
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x0002F939 File Offset: 0x0002DB39
		public long Length
		{
			get
			{
				return this.oooOOOO.o..Length;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x0600078F RID: 1935 RVA: 0x0002F946 File Offset: 0x0002DB46
		public string Name
		{
			get
			{
				return this.oooOOOO.o..Name;
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000790 RID: 1936 RVA: 0x0002F953 File Offset: 0x0002DB53
		public string Extension
		{
			get
			{
				return this.oooOOOO.o..Extension;
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x0002F960 File Offset: 0x0002DB60
		// (set) Token: 0x06000792 RID: 1938 RVA: 0x0002F96D File Offset: 0x0002DB6D
		public bool ReadOnly
		{
			get
			{
				return this.oooOOOO.o..IsReadOnly;
			}
			set
			{
				this.oooOOOO.o..IsReadOnly = value;
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000793 RID: 1939 RVA: 0x0002F97B File Offset: 0x0002DB7B
		// (set) Token: 0x06000794 RID: 1940 RVA: 0x0002F98D File Offset: 0x0002DB8D
		public bool Hidden
		{
			get
			{
				return (this.oooOOOO.o..Attributes & FileAttributes.Hidden) > (FileAttributes)0;
			}
			set
			{
				if (value)
				{
					this.oooOOOO.o..Attributes = (this.oooOOOO.o..Attributes | FileAttributes.Hidden);
					return;
				}
				this.oooOOOO.o..Attributes = (this.oooOOOO.o..Attributes & ~FileAttributes.Hidden);
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000795 RID: 1941 RVA: 0x0002F9C4 File Offset: 0x0002DBC4
		public string Path
		{
			get
			{
				return this.oooOOOO.o..DirectoryName;
			}
		}

		// Token: 0x04000243 RID: 579
		private FileInfo <<EMPTY_NAME>>;
	}
}
