using System;
using System.Collections.Generic;
using System.ComponentModel;
using C1.C1Zip;
using Foxtable.My;

namespace Foxtable
{
	// Token: 0x02000045 RID: 69
	public class ZipFile : C1ZipFile
	{
		// Token: 0x0600013A RID: 314 RVA: 0x00006252 File Offset: 0x00004452
		public void AddFile(string Filename)
		{
			base.Entries.Add(Filename);
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00006260 File Offset: 0x00004460
		public void AddFile(string Filename, string NewFileName)
		{
			base.Entries.Add(Filename, NewFileName);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00006270 File Offset: 0x00004470
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void AddFile(string FileName, int StartPathLevel)
		{
			int pathLevels = MyProject.Computer.FileSystem.GetParentPath(FileName).Split(new char[]
			{
				'\\'
			}).Length - StartPathLevel;
			base.Entries.Add(FileName, pathLevels);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x000062AF File Offset: 0x000044AF
		public void AddFolder(string Path)
		{
			base.Entries.AddFolder(Path);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x000062BD File Offset: 0x000044BD
		public void AddFolder(string Path, string Pattern)
		{
			base.Entries.AddFolder(Path, Pattern);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x000062CC File Offset: 0x000044CC
		public void AddFolder(string Path, string Pattern, bool includeSubfolders)
		{
			base.Entries.AddFolder(Path, Pattern, includeSubfolders);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x000062DC File Offset: 0x000044DC
		public bool Contains(string FileName)
		{
			return base.Entries.Contains(FileName);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x000062EA File Offset: 0x000044EA
		public void Remove(string FileName)
		{
			base.Entries.Remove(FileName);
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000142 RID: 322 RVA: 0x000062F8 File Offset: 0x000044F8
		public int Count
		{
			get
			{
				return base.Entries.Count;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000143 RID: 323 RVA: 0x00006308 File Offset: 0x00004508
		public List<string> Files
		{
			get
			{
				List<string> list = new List<string>();
				try
				{
					foreach (C1ZipEntry c1ZipEntry in ((IEnumerable<C1ZipEntry>)base.Entries))
					{
						list.Add(c1ZipEntry.FileName);
					}
				}
				finally
				{
					IEnumerator<C1ZipEntry> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				return list;
			}
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00006364 File Offset: 0x00004564
		public void Extract(string FileName)
		{
			base.Entries.Extract(FileName);
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00006372 File Offset: 0x00004572
		public void Extract(string FileName, string NewFileName)
		{
			base.Entries.Extract(FileName, NewFileName);
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00006381 File Offset: 0x00004581
		public void ExtractAll(string Path)
		{
			base.Entries.ExtractFolder(Path);
		}
	}
}
