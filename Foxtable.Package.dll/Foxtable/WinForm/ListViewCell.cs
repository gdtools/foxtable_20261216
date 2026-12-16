using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Foxtable.WinForm
{
	// Token: 0x020004FB RID: 1275
	[ComVisible(true)]
	public class ListViewCell
	{
		// Token: 0x060051B8 RID: 20920 RVA: 0x0021BD1F File Offset: 0x00219F1F
		public ListViewCell(ListViewItem.ListViewSubItem A_0)
		{
			this.O__o.O__. = A_0;
		}

		// Token: 0x170012BD RID: 4797
		// (get) Token: 0x060051B9 RID: 20921 RVA: 0x0021BD2E File Offset: 0x00219F2E
		public string Name
		{
			get
			{
				return this.O__o.O__..Name;
			}
		}

		// Token: 0x170012BE RID: 4798
		// (get) Token: 0x060051BA RID: 20922 RVA: 0x0021BD3B File Offset: 0x00219F3B
		// (set) Token: 0x060051BB RID: 20923 RVA: 0x0021BD48 File Offset: 0x00219F48
		public string Text
		{
			get
			{
				return this.O__o.O__..Text;
			}
			set
			{
				this.O__o.O__..Text = value;
			}
		}

		// Token: 0x170012BF RID: 4799
		// (get) Token: 0x060051BC RID: 20924 RVA: 0x0021BD56 File Offset: 0x00219F56
		// (set) Token: 0x060051BD RID: 20925 RVA: 0x0021BD63 File Offset: 0x00219F63
		public Color BackColor
		{
			get
			{
				return this.O__o.O__..BackColor;
			}
			set
			{
				this.O__o.O__..BackColor = value;
			}
		}

		// Token: 0x170012C0 RID: 4800
		// (get) Token: 0x060051BE RID: 20926 RVA: 0x0021BD71 File Offset: 0x00219F71
		// (set) Token: 0x060051BF RID: 20927 RVA: 0x0021BD7E File Offset: 0x00219F7E
		public Color ForeColor
		{
			get
			{
				return this.O__o.O__..ForeColor;
			}
			set
			{
				this.O__o.O__..ForeColor = value;
			}
		}

		// Token: 0x170012C1 RID: 4801
		// (get) Token: 0x060051C0 RID: 20928 RVA: 0x0021BD8C File Offset: 0x00219F8C
		// (set) Token: 0x060051C1 RID: 20929 RVA: 0x0021BD99 File Offset: 0x00219F99
		public Font Font
		{
			get
			{
				return this.O__o.O__..Font;
			}
			set
			{
				this.O__o.O__..Font = value;
			}
		}

		// Token: 0x170012C2 RID: 4802
		// (get) Token: 0x060051C2 RID: 20930 RVA: 0x0021BDA7 File Offset: 0x00219FA7
		// (set) Token: 0x060051C3 RID: 20931 RVA: 0x0021BDB4 File Offset: 0x00219FB4
		public object Tag
		{
			get
			{
				return this.O__o.O__..Tag;
			}
			set
			{
				this.O__o.O__..Tag = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x060051C4 RID: 20932 RVA: 0x0021BDC7 File Offset: 0x00219FC7
		public void ResetStyle()
		{
			this.O__o.O__..ResetStyle();
		}

		// Token: 0x170012C3 RID: 4803
		// (get) Token: 0x060051C5 RID: 20933 RVA: 0x0021BDD4 File Offset: 0x00219FD4
		public Rectangle Bounds
		{
			get
			{
				return this.O__o.O__..Bounds;
			}
		}

		// Token: 0x040021C9 RID: 8649
		private ListViewItem.ListViewSubItem <<EMPTY_NAME>>;
	}
}
