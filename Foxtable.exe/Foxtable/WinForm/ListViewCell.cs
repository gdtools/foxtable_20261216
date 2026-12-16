using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Foxtable.WinForm
{
	// Token: 0x0200050E RID: 1294
	[ComVisible(true)]
	public class ListViewCell
	{
		// Token: 0x060054A2 RID: 21666 RVA: 0x00258BD7 File Offset: 0x00256DD7
		public ListViewCell(ListViewItem.ListViewSubItem A_0)
		{
			this.O__o.O__. = A_0;
		}

		// Token: 0x170012C2 RID: 4802
		// (get) Token: 0x060054A3 RID: 21667 RVA: 0x00258BE6 File Offset: 0x00256DE6
		public string Name
		{
			get
			{
				return this.O__o.O__..Name;
			}
		}

		// Token: 0x170012C3 RID: 4803
		// (get) Token: 0x060054A4 RID: 21668 RVA: 0x00258BF3 File Offset: 0x00256DF3
		// (set) Token: 0x060054A5 RID: 21669 RVA: 0x00258C00 File Offset: 0x00256E00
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

		// Token: 0x170012C4 RID: 4804
		// (get) Token: 0x060054A6 RID: 21670 RVA: 0x00258C0E File Offset: 0x00256E0E
		// (set) Token: 0x060054A7 RID: 21671 RVA: 0x00258C1B File Offset: 0x00256E1B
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

		// Token: 0x170012C5 RID: 4805
		// (get) Token: 0x060054A8 RID: 21672 RVA: 0x00258C29 File Offset: 0x00256E29
		// (set) Token: 0x060054A9 RID: 21673 RVA: 0x00258C36 File Offset: 0x00256E36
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

		// Token: 0x170012C6 RID: 4806
		// (get) Token: 0x060054AA RID: 21674 RVA: 0x00258C44 File Offset: 0x00256E44
		// (set) Token: 0x060054AB RID: 21675 RVA: 0x00258C51 File Offset: 0x00256E51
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

		// Token: 0x170012C7 RID: 4807
		// (get) Token: 0x060054AC RID: 21676 RVA: 0x00258C5F File Offset: 0x00256E5F
		// (set) Token: 0x060054AD RID: 21677 RVA: 0x00258C6C File Offset: 0x00256E6C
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

		// Token: 0x060054AE RID: 21678 RVA: 0x00258C7F File Offset: 0x00256E7F
		public void ResetStyle()
		{
			this.O__o.O__..ResetStyle();
		}

		// Token: 0x170012C8 RID: 4808
		// (get) Token: 0x060054AF RID: 21679 RVA: 0x00258C8C File Offset: 0x00256E8C
		public Rectangle Bounds
		{
			get
			{
				return this.O__o.O__..Bounds;
			}
		}

		// Token: 0x040022BB RID: 8891
		private ListViewItem.ListViewSubItem <<EMPTY_NAME>>;
	}
}
