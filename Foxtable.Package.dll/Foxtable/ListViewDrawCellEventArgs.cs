using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200019D RID: 413
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ListViewDrawCellEventArgs : ControlEventArgs
	{
		// Token: 0x0600139C RID: 5020 RVA: 0x0007F0C3 File Offset: 0x0007D2C3
		public ListViewDrawCellEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, ListViewRow A_2, ListViewColumn A_3, DrawListViewSubItemEventArgs A_4) : base(A_0, A_1)
		{
			this.OOO0o0o0__O.o. = A_2;
			this.O_OoO.O___. = A_3;
			this.OOO0o0o0__O.o. = A_4;
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x0600139D RID: 5021 RVA: 0x0007F0E4 File Offset: 0x0007D2E4
		public ListViewRow Row
		{
			get
			{
				return this.OOO0o0o0__O.o.;
			}
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x0600139E RID: 5022 RVA: 0x0007F0EC File Offset: 0x0007D2EC
		public ListViewColumn Col
		{
			get
			{
				return this.O_OoO.O___.;
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x0600139F RID: 5023 RVA: 0x0007F0F4 File Offset: 0x0007D2F4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int RowIndex
		{
			get
			{
				return this.OOO0o0o0__O.o..Index;
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x060013A0 RID: 5024 RVA: 0x0007F101 File Offset: 0x0007D301
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int ColIndex
		{
			get
			{
				return this.O_OoO.O___..Index;
			}
		}

		// Token: 0x060013A1 RID: 5025 RVA: 0x0007F10E File Offset: 0x0007D30E
		public void DrawText()
		{
			this.OOO0o0o0__O.o..DrawText();
		}

		// Token: 0x060013A2 RID: 5026 RVA: 0x0007F11B File Offset: 0x0007D31B
		public void DrawBackground()
		{
			this.OOO0o0o0__O.o..DrawBackground();
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x060013A3 RID: 5027 RVA: 0x0007F128 File Offset: 0x0007D328
		// (set) Token: 0x060013A4 RID: 5028 RVA: 0x0007F135 File Offset: 0x0007D335
		public bool DrawDefault
		{
			get
			{
				return this.OOO0o0o0__O.o..DrawDefault;
			}
			set
			{
				this.OOO0o0o0__O.o..DrawDefault = value;
			}
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x060013A5 RID: 5029 RVA: 0x0007F143 File Offset: 0x0007D343
		public Graphics Graphics
		{
			get
			{
				return this.OOO0o0o0__O.o..Graphics;
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x060013A6 RID: 5030 RVA: 0x0007F150 File Offset: 0x0007D350
		public int x
		{
			get
			{
				return this.OOO0o0o0__O.o..Bounds.X;
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x060013A7 RID: 5031 RVA: 0x0007F170 File Offset: 0x0007D370
		public int y
		{
			get
			{
				return this.OOO0o0o0__O.o..Bounds.Y;
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x060013A8 RID: 5032 RVA: 0x0007F190 File Offset: 0x0007D390
		public int Width
		{
			get
			{
				return this.OOO0o0o0__O.o..Bounds.Width;
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x060013A9 RID: 5033 RVA: 0x0007F1B0 File Offset: 0x0007D3B0
		public int Height
		{
			get
			{
				return this.OOO0o0o0__O.o..Bounds.Height;
			}
		}

		// Token: 0x040007BB RID: 1979
		private ListViewRow <<EMPTY_NAME>>;

		// Token: 0x040007BC RID: 1980
		private ListViewColumn <<EMPTY_NAME>>;

		// Token: 0x040007BD RID: 1981
		private DrawListViewSubItemEventArgs <<EMPTY_NAME>>;
	}
}
