using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x020001B7 RID: 439
	[ComVisible(true)]
	public class ListViewRow
	{
		// Token: 0x0600156B RID: 5483 RVA: 0x00098C64 File Offset: 0x00096E64
		public ListViewRow(ListViewItem A_0)
		{
			this.O__o.O__. = A_0;
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x0600156C RID: 5484 RVA: 0x00098C73 File Offset: 0x00096E73
		internal ListViewItem BaseItem
		{
			get
			{
				return this.O__o.O__.;
			}
		}

		// Token: 0x17000426 RID: 1062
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

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x0600156F RID: 5487 RVA: 0x00098D58 File Offset: 0x00096F58
		public ListViewCell Cells
		{
			get
			{
				return new ListViewCell(this.O__o.O__..SubItems[Key]);
			}
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06001570 RID: 5488 RVA: 0x00098D70 File Offset: 0x00096F70
		public ListViewCell Cells
		{
			get
			{
				return new ListViewCell(this.O__o.O__..SubItems[index]);
			}
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06001571 RID: 5489 RVA: 0x00098D88 File Offset: 0x00096F88
		// (set) Token: 0x06001572 RID: 5490 RVA: 0x00098D95 File Offset: 0x00096F95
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

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06001573 RID: 5491 RVA: 0x00098DA3 File Offset: 0x00096FA3
		// (set) Token: 0x06001574 RID: 5492 RVA: 0x00098DB0 File Offset: 0x00096FB0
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

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06001575 RID: 5493 RVA: 0x00098DBE File Offset: 0x00096FBE
		// (set) Token: 0x06001576 RID: 5494 RVA: 0x00098DCB File Offset: 0x00096FCB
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

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06001577 RID: 5495 RVA: 0x00098DD9 File Offset: 0x00096FD9
		// (set) Token: 0x06001578 RID: 5496 RVA: 0x00098DE6 File Offset: 0x00096FE6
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

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06001579 RID: 5497 RVA: 0x00098DF9 File Offset: 0x00096FF9
		// (set) Token: 0x0600157A RID: 5498 RVA: 0x00098E06 File Offset: 0x00097006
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

		// Token: 0x0600157B RID: 5499 RVA: 0x00098E14 File Offset: 0x00097014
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

		// Token: 0x0600157C RID: 5500 RVA: 0x00098F00 File Offset: 0x00097100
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

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x0600157D RID: 5501 RVA: 0x00098F72 File Offset: 0x00097172
		// (set) Token: 0x0600157E RID: 5502 RVA: 0x00098F7F File Offset: 0x0009717F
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

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x0600157F RID: 5503 RVA: 0x00098F8D File Offset: 0x0009718D
		// (set) Token: 0x06001580 RID: 5504 RVA: 0x00098F9A File Offset: 0x0009719A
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

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06001581 RID: 5505 RVA: 0x00098FA8 File Offset: 0x000971A8
		// (set) Token: 0x06001582 RID: 5506 RVA: 0x00098FB5 File Offset: 0x000971B5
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

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06001583 RID: 5507 RVA: 0x00098FC3 File Offset: 0x000971C3
		// (set) Token: 0x06001584 RID: 5508 RVA: 0x00098FD0 File Offset: 0x000971D0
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

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06001585 RID: 5509 RVA: 0x00098FDE File Offset: 0x000971DE
		// (set) Token: 0x06001586 RID: 5510 RVA: 0x00098FEC File Offset: 0x000971EC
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

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06001587 RID: 5511 RVA: 0x0009904C File Offset: 0x0009724C
		// (set) Token: 0x06001588 RID: 5512 RVA: 0x00099080 File Offset: 0x00097280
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

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06001589 RID: 5513 RVA: 0x000990BE File Offset: 0x000972BE
		public int Index
		{
			get
			{
				return this.O__o.O__..Index;
			}
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x0600158A RID: 5514 RVA: 0x000990CB File Offset: 0x000972CB
		// (set) Token: 0x0600158B RID: 5515 RVA: 0x000990D8 File Offset: 0x000972D8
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

		// Token: 0x0600158C RID: 5516 RVA: 0x00099161 File Offset: 0x00097361
		public void EnsureVisible()
		{
			this.O__o.O__..EnsureVisible();
		}

		// Token: 0x0600158D RID: 5517 RVA: 0x0009916E File Offset: 0x0009736E
		public void BeginEdit()
		{
			this.O__o.O__..BeginEdit();
		}

		// Token: 0x04000862 RID: 2146
		private ListViewItem <<EMPTY_NAME>>;
	}
}
