using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x020001AA RID: 426
	[ComVisible(true)]
	public class ListViewRow
	{
		// Token: 0x0600141C RID: 5148 RVA: 0x0008083C File Offset: 0x0007EA3C
		public ListViewRow(ListViewItem A_0)
		{
			this.O__o.O__. = A_0;
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x0600141D RID: 5149 RVA: 0x0008084B File Offset: 0x0007EA4B
		internal ListViewItem BaseItem
		{
			get
			{
				return this.O__o.O__.;
			}
		}

		// Token: 0x17000425 RID: 1061
		public string this[string Key]
		{
			get
			{
				O0o__o_0O_ o0o__o_0O_ = (O0o__o_0O_)this.O__o.O__..ListView;
				string text;
				if (Operators.CompareString(Key, o0o__o_0O_.OO.0O.(), true) == 0)
				{
					text = this.O__o.O__..SubItems[0].Text;
				}
				else
				{
					text = this.O__o.O__..SubItems[Key].Text;
				}
				return text;
			}
			set
			{
				string right;
				if (this.O__o.O__..ListView == null)
				{
					right = ((o0o)this.O__o.O__.).o0o.oOOoOO0.();
				}
				else
				{
					right = ((O0o__o_0O_)this.O__o.O__..ListView).OO.0O.();
				}
				if (Operators.CompareString(Key, right, true) == 0)
				{
					this.O__o.O__..SubItems[0].Text = value;
					return;
				}
				this.O__o.O__..SubItems[Key].Text = value;
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06001420 RID: 5152 RVA: 0x00080930 File Offset: 0x0007EB30
		public ListViewCell Cells
		{
			get
			{
				return new ListViewCell(this.O__o.O__..SubItems[Key]);
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06001421 RID: 5153 RVA: 0x00080948 File Offset: 0x0007EB48
		public ListViewCell Cells
		{
			get
			{
				return new ListViewCell(this.O__o.O__..SubItems[index]);
			}
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06001422 RID: 5154 RVA: 0x00080960 File Offset: 0x0007EB60
		// (set) Token: 0x06001423 RID: 5155 RVA: 0x0008096D File Offset: 0x0007EB6D
		public bool CellUseRowStyle
		{
			get
			{
				return this.O__o.O__..UseItemStyleForSubItems;
			}
			set
			{
				this.O__o.O__..UseItemStyleForSubItems = value;
			}
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06001424 RID: 5156 RVA: 0x0008097B File Offset: 0x0007EB7B
		// (set) Token: 0x06001425 RID: 5157 RVA: 0x00080988 File Offset: 0x0007EB88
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

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06001426 RID: 5158 RVA: 0x00080996 File Offset: 0x0007EB96
		// (set) Token: 0x06001427 RID: 5159 RVA: 0x000809A3 File Offset: 0x0007EBA3
		public string Name
		{
			get
			{
				return this.O__o.O__..Name;
			}
			set
			{
				this.O__o.O__..Name = value;
			}
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06001428 RID: 5160 RVA: 0x000809B1 File Offset: 0x0007EBB1
		// (set) Token: 0x06001429 RID: 5161 RVA: 0x000809BE File Offset: 0x0007EBBE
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

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x0600142A RID: 5162 RVA: 0x000809D1 File Offset: 0x0007EBD1
		// (set) Token: 0x0600142B RID: 5163 RVA: 0x000809DE File Offset: 0x0007EBDE
		public string ToolTipText
		{
			get
			{
				return this.O__o.O__..ToolTipText;
			}
			set
			{
				this.O__o.O__..ToolTipText = value;
			}
		}

		// Token: 0x0600142C RID: 5164 RVA: 0x000809EC File Offset: 0x0007EBEC
		public void Delete()
		{
			if (this.O__o.O__..ListView.VirtualMode)
			{
				int index = this.O__o.O__..Index;
				O0o__o_0O_ o0o__o_0O_ = (O0o__o_0O_)this.O__o.O__..ListView;
				int[] array = new int[o0o__o_0O_.OO.0O..Count - 1 + 1];
				o0o__o_0O_.OO.0O..Keys.CopyTo(array, 0);
				Array.Sort<int>(array);
				int num = array.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					int num2 = array[i];
					if (num2 == index)
					{
						o0o__o_0O_.OO.0O..Remove(num2);
					}
					else if (num2 > index)
					{
						ListViewRow value = o0o__o_0O_.OO.0O.[num2];
						o0o__o_0O_.OO.0O..Remove(num2);
						o0o__o_0O_.OO.0O..Add(num2 - 1, value);
					}
				}
				o0o__o_0O_.VirtualListSize--;
				return;
			}
			this.O__o.O__..Remove();
		}

		// Token: 0x0600142D RID: 5165 RVA: 0x00080AD8 File Offset: 0x0007ECD8
		public void Retrieve()
		{
			if (this.O__o.O__..ListView.VirtualMode)
			{
				int index = this.O__o.O__..Index;
				O0o__o_0O_ o0o__o_0O_ = (O0o__o_0O_)this.O__o.O__..ListView;
				if (o0o__o_0O_.OO.0O..ContainsKey(index))
				{
					o0o__o_0O_.OO.0O..Remove(index);
				}
			}
			this.O__o.O__..ListView.Invalidate(this.O__o.O__..Bounds);
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x0600142E RID: 5166 RVA: 0x00080B4A File Offset: 0x0007ED4A
		// (set) Token: 0x0600142F RID: 5167 RVA: 0x00080B57 File Offset: 0x0007ED57
		public bool Selected
		{
			get
			{
				return this.O__o.O__..Selected;
			}
			set
			{
				this.O__o.O__..Selected = value;
			}
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06001430 RID: 5168 RVA: 0x00080B65 File Offset: 0x0007ED65
		// (set) Token: 0x06001431 RID: 5169 RVA: 0x00080B72 File Offset: 0x0007ED72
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

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06001432 RID: 5170 RVA: 0x00080B80 File Offset: 0x0007ED80
		// (set) Token: 0x06001433 RID: 5171 RVA: 0x00080B8D File Offset: 0x0007ED8D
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

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06001434 RID: 5172 RVA: 0x00080B9B File Offset: 0x0007ED9B
		// (set) Token: 0x06001435 RID: 5173 RVA: 0x00080BA8 File Offset: 0x0007EDA8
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

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06001436 RID: 5174 RVA: 0x00080BB6 File Offset: 0x0007EDB6
		// (set) Token: 0x06001437 RID: 5175 RVA: 0x00080BC4 File Offset: 0x0007EDC4
		public bool Checked
		{
			get
			{
				return this.O__o.O__..Checked;
			}
			set
			{
				this.O__o.O__..Checked = value;
				if (this.O__o.O__..ListView != null && this.O__o.O__..ListView.VirtualMode)
				{
					this.O__o.O__..ListView.Invalidate(this.O__o.O__..SubItems[0].Bounds);
				}
			}
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06001438 RID: 5176 RVA: 0x00080C24 File Offset: 0x0007EE24
		// (set) Token: 0x06001439 RID: 5177 RVA: 0x00080C58 File Offset: 0x0007EE58
		public string Group
		{
			get
			{
				string result;
				if (this.O__o.O__..Group != null)
				{
					result = this.O__o.O__..Group.Name;
				}
				else
				{
					result = "";
				}
				return result;
			}
			set
			{
				if (Operators.CompareString(value, "", true) == 0)
				{
					this.O__o.O__..Group = null;
					return;
				}
				this.O__o.O__..Group = this.O__o.O__..ListView.Groups[value];
			}
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x0600143A RID: 5178 RVA: 0x00080C96 File Offset: 0x0007EE96
		public int Index
		{
			get
			{
				return this.O__o.O__..Index;
			}
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x0600143B RID: 5179 RVA: 0x00080CA3 File Offset: 0x0007EEA3
		// (set) Token: 0x0600143C RID: 5180 RVA: 0x00080CB0 File Offset: 0x0007EEB0
		public string ImageKey
		{
			get
			{
				return this.O__o.O__..ImageKey;
			}
			set
			{
				this.O__o.O__..ImageKey = value;
				if (this.O__o.O__..ListView != null && this.O__o.O__..ListView.VirtualMode)
				{
					ListView listView = this.O__o.O__..ListView;
					int num = listView.SmallImageList.Images.IndexOfKey(value);
					if (num >= 0)
					{
						this.O__o.O__..ImageIndex = num;
						return;
					}
					num = listView.LargeImageList.Images.IndexOfKey(value);
					if (num >= 0)
					{
						this.O__o.O__..ImageIndex = num;
					}
				}
			}
		}

		// Token: 0x0600143D RID: 5181 RVA: 0x00080D39 File Offset: 0x0007EF39
		public void EnsureVisible()
		{
			this.O__o.O__..EnsureVisible();
		}

		// Token: 0x0600143E RID: 5182 RVA: 0x00080D46 File Offset: 0x0007EF46
		public void BeginEdit()
		{
			this.O__o.O__..BeginEdit();
		}

		// Token: 0x040007D5 RID: 2005
		private ListViewItem <<EMPTY_NAME>>;
	}
}
