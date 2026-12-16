using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x020004FA RID: 1274
	[ComVisible(true)]
	public class ListView : Control
	{
		// Token: 0x0600518F RID: 20879 RVA: 0x0021B3F2 File Offset: 0x002195F2
		internal ListView(O0o__o_0O_ A_0) : base(A_0, ControlTypeEnum.ListView)
		{
			this.O__o.O__. = A_0;
		}

		// Token: 0x170012A8 RID: 4776
		// (get) Token: 0x06005190 RID: 20880 RVA: 0x0021B404 File Offset: 0x00219604
		public ListViewGroupCollections Groups
		{
			get
			{
				return new ListViewGroupCollections(this.O__o.O__..Groups);
			}
		}

		// Token: 0x170012A9 RID: 4777
		// (get) Token: 0x06005191 RID: 20881 RVA: 0x0021B416 File Offset: 0x00219616
		public ListViewColumnCollections Columns
		{
			get
			{
				return new ListViewColumnCollections(this.O__o.O__., this.O__o.O__..Columns);
			}
		}

		// Token: 0x170012AA RID: 4778
		// (get) Token: 0x06005192 RID: 20882 RVA: 0x0021B42E File Offset: 0x0021962E
		public ListViewRowCollections Rows
		{
			get
			{
				return new ListViewRowCollections(this.O__o.O__.);
			}
		}

		// Token: 0x170012AB RID: 4779
		// (get) Token: 0x06005193 RID: 20883 RVA: 0x0021B43C File Offset: 0x0021963C
		public List<ListViewRow> SelectedRows
		{
			get
			{
				List<ListViewRow> list = new List<ListViewRow>();
				if (this.O__o.O__..VirtualMode)
				{
					try
					{
						foreach (object value in this.O__o.O__..SelectedIndices)
						{
							int key = Conversions.ToInteger(value);
							list.Add(this.O__o.O__..OO.0O.[key]);
						}
						return list;
					}
					finally
					{
						IEnumerator enumerator;
						if (enumerator is IDisposable)
						{
							(enumerator as IDisposable).Dispose();
						}
					}
				}
				try
				{
					foreach (object obj in this.O__o.O__..SelectedItems)
					{
						ListViewItem a_ = (ListViewItem)obj;
						list.Add(new ListViewRow(a_));
					}
				}
				finally
				{
					IEnumerator enumerator2;
					if (enumerator2 is IDisposable)
					{
						(enumerator2 as IDisposable).Dispose();
					}
				}
				return list;
			}
		}

		// Token: 0x170012AC RID: 4780
		// (get) Token: 0x06005194 RID: 20884 RVA: 0x0021B51C File Offset: 0x0021971C
		public List<ListViewRow> CheckedRows
		{
			get
			{
				List<ListViewRow> list = new List<ListViewRow>();
				if (this.O__o.O__..VirtualMode)
				{
					try
					{
						foreach (ListViewRow listViewRow in this.O__o.O__..OO.0O..Values)
						{
							if (listViewRow.Checked)
							{
								list.Add(listViewRow);
							}
						}
						return list;
					}
					finally
					{
						Dictionary<int, ListViewRow>.ValueCollection.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
				}
				try
				{
					foreach (object obj in this.O__o.O__..CheckedItems)
					{
						ListViewItem a_ = (ListViewItem)obj;
						list.Add(new ListViewRow(a_));
					}
				}
				finally
				{
					IEnumerator enumerator2;
					if (enumerator2 is IDisposable)
					{
						(enumerator2 as IDisposable).Dispose();
					}
				}
				return list;
			}
		}

		// Token: 0x170012AD RID: 4781
		// (get) Token: 0x06005195 RID: 20885 RVA: 0x0021B5F0 File Offset: 0x002197F0
		public Dictionary<int, ListViewRow>.ValueCollection VirtualRows
		{
			get
			{
				return this.O__o.O__..OO.0O..Values;
			}
		}

		// Token: 0x170012AE RID: 4782
		// (get) Token: 0x06005196 RID: 20886 RVA: 0x0021B602 File Offset: 0x00219802
		public ListViewImageManger Images
		{
			get
			{
				return new ListViewImageManger(this.O__o.O__.);
			}
		}

		// Token: 0x06005197 RID: 20887 RVA: 0x0021B610 File Offset: 0x00219810
		public void Reset()
		{
			this.O__o.O__..BeginUpdate();
			this.O__o.O__..Columns.Clear();
			this.O__o.O__..Groups.Clear();
			this.O__o.O__..Items.Clear();
			this.Images.Clear();
			this.O__o.O__..EndUpdate();
		}

		// Token: 0x170012AF RID: 4783
		// (get) Token: 0x06005198 RID: 20888 RVA: 0x0021B66E File Offset: 0x0021986E
		// (set) Token: 0x06005199 RID: 20889 RVA: 0x0021B67B File Offset: 0x0021987B
		public View View
		{
			get
			{
				return this.O__o.O__..View;
			}
			set
			{
				this.O__o.O__..View = value;
			}
		}

		// Token: 0x170012B0 RID: 4784
		// (get) Token: 0x0600519A RID: 20890 RVA: 0x0021B689 File Offset: 0x00219889
		// (set) Token: 0x0600519B RID: 20891 RVA: 0x0021B696 File Offset: 0x00219896
		public bool GridLines
		{
			get
			{
				return this.O__o.O__..GridLines;
			}
			set
			{
				this.O__o.O__..GridLines = value;
			}
		}

		// Token: 0x170012B1 RID: 4785
		// (get) Token: 0x0600519C RID: 20892 RVA: 0x0021B6A4 File Offset: 0x002198A4
		// (set) Token: 0x0600519D RID: 20893 RVA: 0x0021B6B4 File Offset: 0x002198B4
		public bool ShowGroups
		{
			get
			{
				return this.O__o.O__..ShowGroups;
			}
			set
			{
				this.O__o.O__..SuspendLayout();
				this.O__o.O__..ShowGroups = value;
				if (base.Parent != null)
				{
					this.O__o.O__..Width = this.O__o.O__..Width - 1;
					this.O__o.O__..Width = this.O__o.O__..Width + 1;
				}
				this.O__o.O__..ResumeLayout();
			}
		}

		// Token: 0x0600519E RID: 20894 RVA: 0x0021B71B File Offset: 0x0021991B
		public void StopRedraw()
		{
			this.O__o.O__..BeginUpdate();
		}

		// Token: 0x0600519F RID: 20895 RVA: 0x0021B728 File Offset: 0x00219928
		public void ResumeRedraw()
		{
			this.O__o.O__..EndUpdate();
		}

		// Token: 0x060051A0 RID: 20896 RVA: 0x0021B735 File Offset: 0x00219935
		public void AutoResizeColumns(ColumnHeaderAutoResizeStyle mode = ColumnHeaderAutoResizeStyle.ColumnContent)
		{
			this.O__o.O__..AutoResizeColumns(mode);
		}

		// Token: 0x170012B2 RID: 4786
		// (get) Token: 0x060051A1 RID: 20897 RVA: 0x0021B743 File Offset: 0x00219943
		// (set) Token: 0x060051A2 RID: 20898 RVA: 0x0021B750 File Offset: 0x00219950
		public Size TitleSize
		{
			get
			{
				return this.O__o.O__..TileSize;
			}
			set
			{
				this.O__o.O__..TileSize = value;
			}
		}

		// Token: 0x170012B3 RID: 4787
		// (get) Token: 0x060051A3 RID: 20899 RVA: 0x0021B75E File Offset: 0x0021995E
		// (set) Token: 0x060051A4 RID: 20900 RVA: 0x0021B76B File Offset: 0x0021996B
		public bool MultiSelect
		{
			get
			{
				return this.O__o.O__..MultiSelect;
			}
			set
			{
				this.O__o.O__..MultiSelect = value;
			}
		}

		// Token: 0x170012B4 RID: 4788
		// (get) Token: 0x060051A5 RID: 20901 RVA: 0x0021B779 File Offset: 0x00219979
		// (set) Token: 0x060051A6 RID: 20902 RVA: 0x0021B788 File Offset: 0x00219988
		public bool CheckBoxes
		{
			get
			{
				return this.O__o.O__..CheckBoxes;
			}
			set
			{
				int num;
				int num4;
				object obj;
				try
				{
					IL_00:
					ProjectData.ClearProjectError();
					num = 1;
					IL_07:
					int num2 = 2;
					if (!this.O__o.O__..VirtualMode)
					{
						goto IL_1F8;
					}
					IL_19:
					num2 = 3;
					if (this.O__o.O__..Parent == null)
					{
						goto IL_35;
					}
					IL_28:
					num2 = 4;
					this.O__o.O__..BeginUpdate();
					IL_35:
					num2 = 5;
					if (this.O__o.O__..Columns.Count <= 0)
					{
						goto IL_63;
					}
					IL_4A:
					num2 = 6;
					int width = this.O__o.O__..Columns[0].Width;
					IL_63:
					num2 = 7;
					this.O__o.O__..BeginUpdate();
					IL_70:
					num2 = 8;
					if (!value)
					{
						goto IL_FF;
					}
					IL_78:
					num2 = 9;
					if (this.O__o.O__..CheckBoxes)
					{
						goto IL_138;
					}
					IL_8B:
					num2 = 10;
					Dictionary<int, ListViewRow>.ValueCollection.Enumerator enumerator = this.O__o.O__..OO.0O..Values.GetEnumerator();
					while (enumerator.MoveNext())
					{
						ListViewRow listViewRow = enumerator.Current;
						IL_B0:
						num2 = 11;
						if (!listViewRow.Checked)
						{
							IL_BC:
							num2 = 12;
							listViewRow.Checked = true;
							IL_C7:
							num2 = 13;
							listViewRow.Checked = false;
						}
						IL_D2:
						num2 = 14;
					}
					IL_DE:
					num2 = 15;
					((IDisposable)enumerator).Dispose();
					IL_EE:
					num2 = 16;
					this.O__o.O__..CheckBoxes = true;
					goto IL_138;
					IL_FF:
					num2 = 18;
					if (value)
					{
						goto IL_138;
					}
					IL_105:
					num2 = 19;
					if (!this.O__o.O__..CheckBoxes)
					{
						goto IL_138;
					}
					IL_115:
					num2 = 20;
					this.VirtualMode = false;
					IL_11F:
					num2 = 21;
					this.O__o.O__..CheckBoxes = false;
					IL_12E:
					num2 = 22;
					this.VirtualMode = true;
					IL_138:
					num2 = 23;
					O0o__o_0O_ o0o__o_0O_ = this.O__o.O__.;
					IL_143:
					num2 = 24;
					if (this.View != View.SmallIcon)
					{
						goto IL_177;
					}
					IL_14F:
					num2 = 25;
					if (o0o__o_0O_.Columns.Count <= 0)
					{
						goto IL_177;
					}
					IL_161:
					num2 = 26;
					o0o__o_0O_.Columns[0].Width = width;
					IL_177:
					num2 = 27;
					o0o__o_0O_.SetBounds(o0o__o_0O_.Left, o0o__o_0O_.Top, o0o__o_0O_.Width - 1, o0o__o_0O_.Height);
					IL_19F:
					num2 = 28;
					o0o__o_0O_.SetBounds(o0o__o_0O_.Left, o0o__o_0O_.Top, o0o__o_0O_.Width + 1, o0o__o_0O_.Height);
					IL_1C7:
					o0o__o_0O_ = null;
					IL_1CA:
					num2 = 30;
					this.O__o.O__..EndUpdate();
					IL_1D8:
					num2 = 31;
					if (this.O__o.O__..Parent == null)
					{
						goto IL_207;
					}
					IL_1E8:
					num2 = 32;
					this.O__o.O__..EndUpdate();
					goto IL_207;
					IL_1F8:
					num2 = 34;
					this.O__o.O__..CheckBoxes = value;
					IL_207:
					goto IL_2E5;
					IL_20C:
					int num3 = num4 + 1;
					num4 = 0;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
					IL_2A6:
					goto IL_2DA;
					IL_2A8:
					num4 = num2;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
					IL_2B8:;
				}
				catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
				{
					Exception ex = (Exception)obj2;
					goto IL_2A8;
				}
				IL_2DA:
				throw ProjectData.CreateProjectError(-2146828237);
				IL_2E5:
				if (num4 != 0)
				{
					ProjectData.ClearProjectError();
				}
			}
		}

		// Token: 0x170012B5 RID: 4789
		// (get) Token: 0x060051A7 RID: 20903 RVA: 0x0021BAA0 File Offset: 0x00219CA0
		// (set) Token: 0x060051A8 RID: 20904 RVA: 0x0021BAB0 File Offset: 0x00219CB0
		public bool VirtualMode
		{
			get
			{
				return this.O__o.O__..VirtualMode;
			}
			set
			{
				this.O__o.O__..VirtualMode = value;
				if (value)
				{
					if (this.O__o.O__..OO.0O. == null)
					{
						this.O__o.O__..OO.0O. = new Dictionary<int, ListViewRow>();
						return;
					}
				}
				else if (this.O__o.O__..OO.0O. != null)
				{
					this.O__o.O__..OO.0O..Clear();
				}
			}
		}

		// Token: 0x170012B6 RID: 4790
		// (get) Token: 0x060051A9 RID: 20905 RVA: 0x0021BB07 File Offset: 0x00219D07
		// (set) Token: 0x060051AA RID: 20906 RVA: 0x0021BB14 File Offset: 0x00219D14
		public int VirtualListSize
		{
			get
			{
				return this.O__o.O__..VirtualListSize;
			}
			set
			{
				this.O__o.O__..VirtualListSize = value;
			}
		}

		// Token: 0x170012B7 RID: 4791
		// (get) Token: 0x060051AB RID: 20907 RVA: 0x0021BB24 File Offset: 0x00219D24
		// (set) Token: 0x060051AC RID: 20908 RVA: 0x0021BBFB File Offset: 0x00219DFB
		public ListViewRow Current
		{
			get
			{
				ListViewRow result;
				if (this.O__o.O__..FocusedItem != null && this.O__o.O__..FocusedItem.Selected)
				{
					result = new ListViewRow(this.O__o.O__..FocusedItem);
				}
				else
				{
					if (this.VirtualMode)
					{
						if (this.O__o.O__..SelectedIndices.Count > 0)
						{
							return new ListViewRow(this.O__o.O__..SelectedItems[this.O__o.O__..SelectedIndices[this.O__o.O__..SelectedIndices.Count - 1]]);
						}
					}
					else if (this.O__o.O__..SelectedItems.Count > 0)
					{
						return new ListViewRow(this.O__o.O__..SelectedItems[this.O__o.O__..SelectedItems.Count - 1]);
					}
					result = null;
				}
				return result;
			}
			set
			{
				this.O__o.O__..FocusedItem = value.BaseItem;
				this.O__o.O__..FocusedItem.EnsureVisible();
				this.O__o.O__..FocusedItem.Selected = true;
			}
		}

		// Token: 0x170012B8 RID: 4792
		// (get) Token: 0x060051AD RID: 20909 RVA: 0x0021BC30 File Offset: 0x00219E30
		// (set) Token: 0x060051AE RID: 20910 RVA: 0x0021BC57 File Offset: 0x00219E57
		public int Position
		{
			get
			{
				int index;
				if (this.Current != null)
				{
					index = this.Current.BaseItem.Index;
				}
				return index;
			}
			set
			{
				if (value >= 0 && value <= this.O__o.O__..Items.Count - 1)
				{
					this.Current = new ListViewRow(this.O__o.O__..Items[value]);
				}
			}
		}

		// Token: 0x060051AF RID: 20911 RVA: 0x0021BC8E File Offset: 0x00219E8E
		public void RetrieveAll()
		{
			if (this.VirtualMode)
			{
				this.O__o.O__..OO.0O..Clear();
				this.O__o.O__..Invalidate();
			}
		}

		// Token: 0x170012B9 RID: 4793
		// (get) Token: 0x060051B0 RID: 20912 RVA: 0x0021BCB3 File Offset: 0x00219EB3
		// (set) Token: 0x060051B1 RID: 20913 RVA: 0x0021BCC0 File Offset: 0x00219EC0
		public bool AllowDrag
		{
			get
			{
				return this.O__o.O__..OO.0O.();
			}
			set
			{
				this.O__o.O__..OO.0O.(value);
			}
		}

		// Token: 0x170012BA RID: 4794
		// (get) Token: 0x060051B2 RID: 20914 RVA: 0x0021BCCE File Offset: 0x00219ECE
		// (set) Token: 0x060051B3 RID: 20915 RVA: 0x0021BCDB File Offset: 0x00219EDB
		public bool AllowDrop
		{
			get
			{
				return this.O__o.O__..get_AllowDrop();
			}
			set
			{
				this.O__o.O__..set_AllowDrop(value);
			}
		}

		// Token: 0x170012BB RID: 4795
		// (get) Token: 0x060051B4 RID: 20916 RVA: 0x0021BCE9 File Offset: 0x00219EE9
		// (set) Token: 0x060051B5 RID: 20917 RVA: 0x0021BCF6 File Offset: 0x00219EF6
		public bool AllowEdit
		{
			get
			{
				return this.O__o.O__..LabelEdit;
			}
			set
			{
				this.O__o.O__..LabelEdit = value;
			}
		}

		// Token: 0x170012BC RID: 4796
		// (get) Token: 0x060051B6 RID: 20918 RVA: 0x0021BD04 File Offset: 0x00219F04
		// (set) Token: 0x060051B7 RID: 20919 RVA: 0x0021BD11 File Offset: 0x00219F11
		public bool OwnerDraw
		{
			get
			{
				return this.O__o.O__..OwnerDraw;
			}
			set
			{
				this.O__o.O__..OwnerDraw = value;
			}
		}

		// Token: 0x040021C8 RID: 8648
		private O0o__o_0O_ <<EMPTY_NAME>>;
	}
}
