using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x0200050D RID: 1293
	[ComVisible(true)]
	public class ListView : Control
	{
		// Token: 0x06005479 RID: 21625 RVA: 0x002582AA File Offset: 0x002564AA
		internal ListView(O0o__o_0O_ A_0) : base(A_0, ControlTypeEnum.ListView)
		{
			this.O__o.O__. = A_0;
		}

		// Token: 0x170012AD RID: 4781
		// (get) Token: 0x0600547A RID: 21626 RVA: 0x002582BC File Offset: 0x002564BC
		public ListViewGroupCollections Groups
		{
			get
			{
				return new ListViewGroupCollections(this.O__o.O__..Groups);
			}
		}

		// Token: 0x170012AE RID: 4782
		// (get) Token: 0x0600547B RID: 21627 RVA: 0x002582CE File Offset: 0x002564CE
		public ListViewColumnCollections Columns
		{
			get
			{
				return new ListViewColumnCollections(this.O__o.O__., this.O__o.O__..Columns);
			}
		}

		// Token: 0x170012AF RID: 4783
		// (get) Token: 0x0600547C RID: 21628 RVA: 0x002582E6 File Offset: 0x002564E6
		public ListViewRowCollections Rows
		{
			get
			{
				return new ListViewRowCollections(this.O__o.O__.);
			}
		}

		// Token: 0x170012B0 RID: 4784
		// (get) Token: 0x0600547D RID: 21629 RVA: 0x002582F4 File Offset: 0x002564F4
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

		// Token: 0x170012B1 RID: 4785
		// (get) Token: 0x0600547E RID: 21630 RVA: 0x002583D4 File Offset: 0x002565D4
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

		// Token: 0x170012B2 RID: 4786
		// (get) Token: 0x0600547F RID: 21631 RVA: 0x002584A8 File Offset: 0x002566A8
		public Dictionary<int, ListViewRow>.ValueCollection VirtualRows
		{
			get
			{
				return this.O__o.O__..OO.0O..Values;
			}
		}

		// Token: 0x170012B3 RID: 4787
		// (get) Token: 0x06005480 RID: 21632 RVA: 0x002584BA File Offset: 0x002566BA
		public ListViewImageManger Images
		{
			get
			{
				return new ListViewImageManger(this.O__o.O__.);
			}
		}

		// Token: 0x06005481 RID: 21633 RVA: 0x002584C8 File Offset: 0x002566C8
		public void Reset()
		{
			this.O__o.O__..BeginUpdate();
			this.O__o.O__..Columns.Clear();
			this.O__o.O__..Groups.Clear();
			this.O__o.O__..Items.Clear();
			this.Images.Clear();
			this.O__o.O__..EndUpdate();
		}

		// Token: 0x170012B4 RID: 4788
		// (get) Token: 0x06005482 RID: 21634 RVA: 0x00258526 File Offset: 0x00256726
		// (set) Token: 0x06005483 RID: 21635 RVA: 0x00258533 File Offset: 0x00256733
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

		// Token: 0x170012B5 RID: 4789
		// (get) Token: 0x06005484 RID: 21636 RVA: 0x00258541 File Offset: 0x00256741
		// (set) Token: 0x06005485 RID: 21637 RVA: 0x0025854E File Offset: 0x0025674E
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

		// Token: 0x170012B6 RID: 4790
		// (get) Token: 0x06005486 RID: 21638 RVA: 0x0025855C File Offset: 0x0025675C
		// (set) Token: 0x06005487 RID: 21639 RVA: 0x0025856C File Offset: 0x0025676C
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

		// Token: 0x06005488 RID: 21640 RVA: 0x002585D3 File Offset: 0x002567D3
		public void StopRedraw()
		{
			this.O__o.O__..BeginUpdate();
		}

		// Token: 0x06005489 RID: 21641 RVA: 0x002585E0 File Offset: 0x002567E0
		public void ResumeRedraw()
		{
			this.O__o.O__..EndUpdate();
		}

		// Token: 0x0600548A RID: 21642 RVA: 0x002585ED File Offset: 0x002567ED
		public void AutoResizeColumns(ColumnHeaderAutoResizeStyle mode = ColumnHeaderAutoResizeStyle.ColumnContent)
		{
			this.O__o.O__..AutoResizeColumns(mode);
		}

		// Token: 0x170012B7 RID: 4791
		// (get) Token: 0x0600548B RID: 21643 RVA: 0x002585FB File Offset: 0x002567FB
		// (set) Token: 0x0600548C RID: 21644 RVA: 0x00258608 File Offset: 0x00256808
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

		// Token: 0x170012B8 RID: 4792
		// (get) Token: 0x0600548D RID: 21645 RVA: 0x00258616 File Offset: 0x00256816
		// (set) Token: 0x0600548E RID: 21646 RVA: 0x00258623 File Offset: 0x00256823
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

		// Token: 0x170012B9 RID: 4793
		// (get) Token: 0x0600548F RID: 21647 RVA: 0x00258631 File Offset: 0x00256831
		// (set) Token: 0x06005490 RID: 21648 RVA: 0x00258640 File Offset: 0x00256840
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

		// Token: 0x170012BA RID: 4794
		// (get) Token: 0x06005491 RID: 21649 RVA: 0x00258958 File Offset: 0x00256B58
		// (set) Token: 0x06005492 RID: 21650 RVA: 0x00258968 File Offset: 0x00256B68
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

		// Token: 0x170012BB RID: 4795
		// (get) Token: 0x06005493 RID: 21651 RVA: 0x002589BF File Offset: 0x00256BBF
		// (set) Token: 0x06005494 RID: 21652 RVA: 0x002589CC File Offset: 0x00256BCC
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

		// Token: 0x170012BC RID: 4796
		// (get) Token: 0x06005495 RID: 21653 RVA: 0x002589DC File Offset: 0x00256BDC
		// (set) Token: 0x06005496 RID: 21654 RVA: 0x00258AB3 File Offset: 0x00256CB3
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

		// Token: 0x170012BD RID: 4797
		// (get) Token: 0x06005497 RID: 21655 RVA: 0x00258AE8 File Offset: 0x00256CE8
		// (set) Token: 0x06005498 RID: 21656 RVA: 0x00258B0F File Offset: 0x00256D0F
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

		// Token: 0x06005499 RID: 21657 RVA: 0x00258B46 File Offset: 0x00256D46
		public void RetrieveAll()
		{
			if (this.VirtualMode)
			{
				this.O__o.O__..OO.0O..Clear();
				this.O__o.O__..Invalidate();
			}
		}

		// Token: 0x170012BE RID: 4798
		// (get) Token: 0x0600549A RID: 21658 RVA: 0x00258B6B File Offset: 0x00256D6B
		// (set) Token: 0x0600549B RID: 21659 RVA: 0x00258B78 File Offset: 0x00256D78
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

		// Token: 0x170012BF RID: 4799
		// (get) Token: 0x0600549C RID: 21660 RVA: 0x00258B86 File Offset: 0x00256D86
		// (set) Token: 0x0600549D RID: 21661 RVA: 0x00258B93 File Offset: 0x00256D93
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

		// Token: 0x170012C0 RID: 4800
		// (get) Token: 0x0600549E RID: 21662 RVA: 0x00258BA1 File Offset: 0x00256DA1
		// (set) Token: 0x0600549F RID: 21663 RVA: 0x00258BAE File Offset: 0x00256DAE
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

		// Token: 0x170012C1 RID: 4801
		// (get) Token: 0x060054A0 RID: 21664 RVA: 0x00258BBC File Offset: 0x00256DBC
		// (set) Token: 0x060054A1 RID: 21665 RVA: 0x00258BC9 File Offset: 0x00256DC9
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

		// Token: 0x040022BA RID: 8890
		private O0o__o_0O_ <<EMPTY_NAME>>;
	}
}
