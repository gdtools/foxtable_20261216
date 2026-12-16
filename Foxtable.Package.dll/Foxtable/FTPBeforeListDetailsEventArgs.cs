using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020000AB RID: 171
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class FTPBeforeListDetailsEventArgs
	{
		// Token: 0x060006E6 RID: 1766 RVA: 0x00026EBC File Offset: 0x000250BC
		public FTPBeforeListDetailsEventArgs(string A_0, List<string> A_1, string A_2)
		{
			this.o0._OO0. = new List<string[]>();
			this.o0._OO0. = new List<string>();
			this.o0._OO0. = A_0;
			this.o_OoOo0o00.O. = A_2;
			try
			{
				foreach (string text in A_1)
				{
					this.Infos.Add(text.Split(new char[]
					{
						'*'
					}));
				}
			}
			finally
			{
				List<string>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x060006E7 RID: 1767 RVA: 0x00026F4C File Offset: 0x0002514C
		public string CurFolder
		{
			get
			{
				return this.o0._OO0.;
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x060006E8 RID: 1768 RVA: 0x00026F54 File Offset: 0x00025154
		public List<string[]> Infos
		{
			get
			{
				return this.o0._OO0.;
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x060006E9 RID: 1769 RVA: 0x00026F5C File Offset: 0x0002515C
		public string FTPName
		{
			get
			{
				return this.o_OoOo0o00.O.;
			}
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x00026F64 File Offset: 0x00025164
		public void Remove(string[] Item)
		{
			this.o0._OO0..Add(Item[0]);
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x060006EB RID: 1771 RVA: 0x00026F74 File Offset: 0x00025174
		internal string[] RemovedItems
		{
			get
			{
				string[] array = this.o0._OO0..ToArray();
				Array.Sort<string>(array);
				return array;
			}
		}

		// Token: 0x040001E6 RID: 486
		private string <<EMPTY_NAME>>;

		// Token: 0x040001E7 RID: 487
		private string <<EMPTY_NAME>>;

		// Token: 0x040001E8 RID: 488
		private List<string[]> <<EMPTY_NAME>>;

		// Token: 0x040001E9 RID: 489
		private List<string> <<EMPTY_NAME>>;
	}
}
